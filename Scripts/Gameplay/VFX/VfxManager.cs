// VfxManager.cs - bản cài đặt IVfxManager: pool, scale, di chuyển, sát thương
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    public class VfxManager : MonoBehaviour, IVfxManager
    {
        private class Handle : IVfxHandle
        {
            public VfxManager manager;
            public VfxRequest request;
            public GameObject go;
            public bool alive = true, stopping, paused;
            public float WorldSize { get; set; }
            public bool IsAlive => alive;
            public bool Running => alive && !stopping;
            public Transform Instance => go != null ? go.transform : null;
            public float Delta => paused ? 0f : request.useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            public event Action<IVfxHandle> Finished;

            public void SetPaused(bool value)
            {
                paused = value;
                if (go == null) return;
                foreach (var ps in go.GetComponentsInChildren<ParticleSystem>())
                    if (value) ps.Pause(false); else ps.Play(false);
            }

            public void Stop(bool immediate = false)
            {
                stopping = true;
                if (immediate || go == null) manager.Release(this);
            }

            public void RaiseFinished() => Finished?.Invoke(this);
        }

        private readonly Dictionary<GameObject, Stack<GameObject>> pool = new Dictionary<GameObject, Stack<GameObject>>();
        private readonly Dictionary<GameObject, GameObject> prefabOf = new Dictionary<GameObject, GameObject>();
        private readonly HashSet<Handle> active = new HashSet<Handle>();

        // ---------- Pool ----------
        private GameObject Create(GameObject prefab)
        {
            var go = Instantiate(prefab, transform);
            prefabOf[go] = prefab;
            foreach (var ps in go.GetComponentsInChildren<ParticleSystem>(true))
            {
                var main = ps.main;
                main.scalingMode = ParticleSystemScalingMode.Hierarchy; // để scale ăn vào particle
            }
            go.SetActive(false);
            return go;
        }

        public void Prewarm(GameObject prefab, int count)
        {
            if (!pool.TryGetValue(prefab, out var stack)) pool[prefab] = stack = new Stack<GameObject>();
            while (stack.Count < count) stack.Push(Create(prefab));
        }

        private void Release(Handle h)
        {
            if (!h.alive) return;
            h.alive = false;
            active.Remove(h);
            if (h.go != null)
            {
                h.go.SetActive(false);
                Prewarm(prefabOf[h.go], 0);
                pool[prefabOf[h.go]].Push(h.go);
                h.go = null;
            }
            h.RaiseFinished();
        }

        public void StopAll()
        {
            foreach (var h in new List<Handle>(active)) h.Stop(true);
        }

        // ---------- Vòng đời chung ----------
        private Handle Begin(VfxRequest r)
        {
            var h = new Handle { manager = this, request = r };
            active.Add(h);
            return h;
        }

        private IEnumerator Run(Handle h, VfxSize size, IEnumerator body, bool needsInstance = true)
        {
            var r = h.request;
            for (float t = 0; t < r.delay && h.Running; t += h.Delta) yield return null;

            if (h.Running && needsInstance && r.prefab == null)
            {
                Debug.LogError($"{r.GetType().Name}: thiếu prefab", this);
                h.stopping = true;
            }

            if (h.Running)
            {
                float reference = r.referenceSize > 0 ? r.referenceSize : 1f;
                h.WorldSize = size.Resolve(reference);
                if (needsInstance)
                {
                    Prewarm(r.prefab, 1);
                    h.go = pool[r.prefab].Pop();
                    h.go.transform.localScale = r.prefab.transform.localScale * (h.WorldSize / reference);
                }
                yield return body;
            }

            if (h.alive && h.go != null)
            {
                foreach (var ps in h.go.GetComponentsInChildren<ParticleSystem>())
                    ps.Stop(false, ParticleSystemStopBehavior.StopEmitting);
                for (float t = 0; t < r.linger && h.alive; t += h.Delta) yield return null;
            }
            yield return null;
            Release(h);
        }

        private void Show(Handle h, Vector3 position, Quaternion rotation)
        {
            h.go.transform.SetPositionAndRotation(position, rotation);
            h.go.SetActive(true);
            foreach (var trail in h.go.GetComponentsInChildren<TrailRenderer>()) trail.Clear();
            foreach (var ps in h.go.GetComponentsInChildren<ParticleSystem>())
            {
                var main = ps.main;
                main.useUnscaledTime = h.request.useUnscaledTime;
                ps.Clear(false);
                ps.Play(false);
            }
            foreach (var c in h.go.GetComponentsInChildren<IVfxConfigurable>()) c.Configure(h.request, h.WorldSize);
            h.request.onStart?.Invoke(h);
        }

        private static Vector3 Track(VfxLocation loc, Vector3 last) =>
            loc.follow && loc.target != null ? loc.Resolve() : last;

        private static Quaternion Look(Vector3 dir) =>
            dir.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(dir) : Quaternion.identity;

        private static void Deal(CombatVfxRequest r, IDamageable target, Vector3 point, Vector3 dir, float scale = 1f)
        {
            var hit = new VfxHit { point = point, direction = dir.normalized, source = r.owner,
                                   damage = r.damage * scale, knockback = r.knockback * scale };
            target.TakeHit(hit);
            r.onHit?.Invoke(target, hit);
        }

        // ---------- Mũi tên / đạn ----------
        public IVfxHandle PlayProjectile(ProjectileVfx request)
        {
            var r = (ProjectileVfx)request.Clone();
            var h = Begin(r);
            StartCoroutine(Run(h, r.size, Projectile(h, r)));
            return h;
        }

        private IEnumerator Projectile(Handle h, ProjectileVfx r)
        {
            Vector3 start = r.from.Resolve(), end = r.to.Resolve(), pos = start;
            float flight = r.flightTime > 0 ? r.flightTime
                         : Vector3.Distance(start, end) / Mathf.Max(0.01f, r.speed);
            var hitSet = new HashSet<IDamageable>();
            float age = 0;
            bool done = false;
            Show(h, pos, Look(end - start));

            while (!done && h.Running && age < r.maxLifetime)
            {
                yield return null;
                if (!h.Running) break;
                float dt = h.Delta;
                if (dt <= 0) continue;
                age += dt;
                end = Track(r.to, end);

                Vector3 next;
                if (r.trajectory == Trajectory.Homing)
                {
                    next = Vector3.MoveTowards(pos, end, r.speed * dt);
                    done = (next - end).sqrMagnitude < 0.0001f;
                }
                else
                {
                    float t = flight > 0 ? Mathf.Clamp01(age / flight) : 1f;
                    next = Vector3.Lerp(start, end, t);
                    if (r.trajectory == Trajectory.Arc) next += Vector3.up * (4f * r.arcHeight * t * (1f - t));
                    done = t >= 1f;
                }

                Vector3 step = next - pos;
                if (r.hitRadius > 0 && step.sqrMagnitude > 0)
                {
                    var hits = Physics.SphereCastAll(pos, r.hitRadius, step.normalized, step.magnitude,
                                                     r.hitMask, QueryTriggerInteraction.Ignore);
                    Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
                    foreach (var hit in hits)
                    {
                        if (r.owner != null && hit.transform.IsChildOf(r.owner.transform)) continue;
                        var target = hit.collider.GetComponentInParent<IDamageable>();
                        if (target != null && !hitSet.Add(target)) continue;
                        Vector3 point = hit.distance > 0 ? hit.point : hit.collider.ClosestPointOnBounds(pos);
                        if (target != null) Deal(r, target, point, step);
                        if (target == null || hitSet.Count > r.pierce) // tường hoặc hết lượt xuyên
                        {
                            next = point;
                            done = true;
                            break;
                        }
                    }
                }

                if (!h.alive) yield break;
                if (r.orientToVelocity && step.sqrMagnitude > 0) h.go.transform.rotation = Look(step);
                pos = next;
                h.go.transform.position = pos;
            }

            if (!h.Running) yield break;
            r.onArrive?.Invoke(pos);
            if (r.impact != null && r.impact.prefab != null)
            {
                var impact = (ExplosionVfx)r.impact.Clone();
                impact.center = VfxLocation.At(pos);
                impact.owner = r.owner;
                PlayExplosion(impact);
            }
        }

        // ---------- Chém ----------
        public IVfxHandle PlaySlash(SlashVfx request)
        {
            var r = (SlashVfx)request.Clone();
            var h = Begin(r);
            StartCoroutine(Run(h, r.radius, Slash(h, r)));
            return h;
        }

        private IEnumerator Slash(Handle h, SlashVfx r)
        {
            Vector3 origin = r.origin.Resolve();
            Vector3 forward = r.forward.sqrMagnitude > 0 ? r.forward.normalized : Vector3.forward;
            Quaternion rot = Quaternion.LookRotation(forward)
                           * Quaternion.AngleAxis(r.roll + (r.mirror ? 180f : 0f), Vector3.forward);
            Show(h, origin, rot);

            bool hasHit = false;
            for (float t = 0; t < r.duration && h.Running; t += h.Delta)
            {
                origin = Track(r.origin, origin);
                h.go.transform.position = origin;
                if (!hasHit && t >= r.duration * r.hitTime)
                {
                    hasHit = true;
                    float radius = h.WorldSize;
                    Vector3 normal = rot * Vector3.up;
                    foreach (var (target, col) in VfxUtils.Query(origin, radius, r.hitMask, r.owner))
                    {
                        Vector3 near = col.ClosestPointOnBounds(origin);
                        bool Inside(Vector3 p) => VfxUtils.IsInSector(p, origin, forward, normal, radius,
                            radius * r.innerRadiusRatio, r.arcAngle, r.thickness);
                        if (Inside(near) || Inside(col.bounds.center))
                            Deal(r, target, near, col.bounds.center - origin);
                    }
                }
                yield return null;
            }
        }

        // ---------- Nổ ----------
        public IVfxHandle PlayExplosion(ExplosionVfx request)
        {
            var r = (ExplosionVfx)request.Clone();
            var h = Begin(r);
            StartCoroutine(Run(h, r.radius, Explosion(h, r)));
            return h;
        }

        private IEnumerator Explosion(Handle h, ExplosionVfx r)
        {
            Vector3 center = r.center.Resolve();
            float radius = h.WorldSize, t = 0;
            Show(h, center, Quaternion.identity);
            if (r.cameraShake > 0) r.onCameraShake?.Invoke(center, r.cameraShake);

            for (; t < r.damageDelay && h.Running; t += h.Delta) yield return null;
            if (!h.Running) yield break;

            foreach (var (target, col) in VfxUtils.Query(center, radius, r.hitMask, r.owner))
            {
                if (r.requireLineOfSight && Physics.Linecast(center, col.bounds.center, r.obstacleMask,
                                                             QueryTriggerInteraction.Ignore)) continue;
                Vector3 point = col.ClosestPointOnBounds(center);
                float x = Mathf.Clamp01(Vector3.Distance(center, point) / Mathf.Max(0.001f, radius));
                float k = r.falloff != null && r.falloff.length > 0 ? r.falloff.Evaluate(x) : 1f;
                Deal(r, target, point, col.bounds.center - center, k);
            }

            for (; t < r.duration && h.Running; t += h.Delta)
            {
                center = Track(r.center, center);
                h.go.transform.position = center;
                yield return null;
            }
        }

        // ---------- Tia ----------
        public IVfxHandle PlayBeam(BeamVfx request)
        {
            var r = (BeamVfx)request.Clone();
            var h = Begin(r);
            StartCoroutine(Run(h, r.width, Beam(h, r)));
            return h;
        }

        private IEnumerator Beam(Handle h, BeamVfx r)
        {
            Vector3 a = r.from.Resolve(), b = r.to.Resolve();
            Vector3 scale = h.go.transform.localScale;
            float nextTick = 0;
            bool shown = false;

            for (float t = 0; h.Running && (r.duration <= 0 || t < r.duration); t += h.Delta)
            {
                a = Track(r.from, a);
                b = Track(r.to, b);
                h.go.transform.localScale = new Vector3(scale.x, scale.y, Vector3.Distance(a, b));
                if (!shown) { Show(h, a, Look(b - a)); shown = true; }
                else h.go.transform.SetPositionAndRotation(a, Look(b - a));

                if (t >= nextTick && r.damage > 0)
                {
                    nextTick += Mathf.Max(0.02f, r.tickInterval);
                    var seen = new HashSet<IDamageable>();
                    foreach (var c in Physics.OverlapCapsule(a, b, h.WorldSize * 0.5f, r.hitMask,
                                                             QueryTriggerInteraction.Ignore))
                    {
                        if (r.owner != null && c.transform.IsChildOf(r.owner.transform)) continue;
                        var d = c.GetComponentInParent<IDamageable>();
                        if (d != null && seen.Add(d)) Deal(r, d, c.bounds.center, b - a);
                    }
                }
                yield return null;
            }
        }

        // ---------- Vùng tồn tại ----------
        public IVfxHandle PlayArea(AreaVfx request)
        {
            var r = (AreaVfx)request.Clone();
            var h = Begin(r);
            StartCoroutine(Run(h, r.radius, Area(h, r)));
            return h;
        }

        private IEnumerator Area(Handle h, AreaVfx r)
        {
            Vector3 center = r.center.Resolve();
            float nextTick = 0;
            Show(h, center, Quaternion.identity);

            for (float t = 0; h.Running && (r.duration <= 0 || t < r.duration); t += h.Delta)
            {
                center = Track(r.center, center);
                h.go.transform.position = center;
                if (t >= nextTick)
                {
                    nextTick += Mathf.Max(0.02f, r.tickInterval);
                    foreach (var (target, col) in VfxUtils.Query(center, h.WorldSize, r.hitMask, r.owner))
                        Deal(r, target, col.bounds.center, col.bounds.center - center);
                }
                yield return null;
            }
        }

        // ---------- Hào quang ----------
        public IVfxHandle PlayAura(AuraVfx request)
        {
            var r = (AuraVfx)request.Clone();
            var h = Begin(r);
            StartCoroutine(Run(h, r.size, Aura(h, r)));
            return h;
        }

        private IEnumerator Aura(Handle h, AuraVfx r)
        {
            Vector3 pos = r.anchor.Resolve();
            Show(h, pos, Quaternion.identity);
            for (float t = 0; h.Running && (r.duration <= 0 || t < r.duration); t += h.Delta)
            {
                pos = Track(r.anchor, pos);
                h.go.transform.position = pos;
                yield return null;
            }
        }

        // ---------- Cảnh báo ----------
        public IVfxHandle PlayTelegraph(TelegraphVfx request)
        {
            var r = (TelegraphVfx)request.Clone();
            var h = Begin(r);
            StartCoroutine(Run(h, r.radius, Telegraph(h, r)));
            return h;
        }

        private IEnumerator Telegraph(Handle h, TelegraphVfx r)
        {
            Vector3 center = r.center.Resolve();
            Show(h, center, Look(r.forward));
            for (float t = 0; h.Running && t < r.duration; t += h.Delta)
            {
                center = Track(r.center, center);
                h.go.transform.position = center;
                yield return null;
            }
            if (h.Running) r.onFilled?.Invoke();
        }

        // ---------- Sét chuyền ----------
        public IVfxHandle PlayChain(ChainVfx request)
        {
            var r = (ChainVfx)request.Clone();
            var h = Begin(r);
            StartCoroutine(Run(h, r.width, Chain(h, r), needsInstance: false));
            return h;
        }

        private IEnumerator Chain(Handle h, ChainVfx r)
        {
            r.onStart?.Invoke(h);
            for (int i = 1; i < r.points.Count && h.Running; i++)
            {
                PlayBeam(new BeamVfx
                {
                    prefab = r.prefab, referenceSize = r.referenceSize, owner = r.owner, tint = r.tint, theme = r.theme,
                    from = r.points[i - 1], to = r.points[i], width = r.width,
                    duration = r.duration, linger = r.linger, useUnscaledTime = r.useUnscaledTime
                });
                r.onReachPoint?.Invoke(i, r.points[i].Resolve());
                for (float t = 0; t < r.jumpDelay && h.Running; t += h.Delta) yield return null;
            }
        }
    }
}
