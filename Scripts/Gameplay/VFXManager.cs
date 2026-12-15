// VFXManager.cs — toàn bộ hệ thống VFX trong 1 file, không cần prefab hay texture.
//
// VFXBase                      (lớp cha: vòng đời, tạo hạt, vẽ đường, nổ, dọn dẹp)
//  ├── ProjectileVFX           (bay từ start đến end rồi va chạm)
//  │     ├── ArrowVFX, FireballVFX, BombVFX, RasenganVFX, BoomerangVFX, SlashWaveVFX
//  ├── MultiProjectileVFX      (nhiều viên cùng lúc)
//  │     ├── HomingMissileVFX, ShurikenVFX, ArrowRainVFX
//  ├── BeamVFX                 (nối thẳng start với end)
//  │     ├── LaserVFX, LightningVFX, DrainVFX
//  ├── AreaVFX                 (xảy ra tại end)
//  │     ├── ExplosionVFX, MeteorVFX, ThunderStrikeVFX, IceSpikesVFX, BlackHoleVFX, HealVFX
//  └── MovementVFX             (di chuyển nhân vật từ start đến end)
//        ├── DashVFX, TeleportVFX
//
// Cách gọi:  VFXManager.Instance.Play(VFXType.Rasengan, start, end, hitPos => { /* trừ máu */ });

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

public enum VFXType
{
    Arrow, Fireball, Bomb, Rasengan, Boomerang, SlashWave,
    HomingMissile, Shuriken, ArrowRain,
    Laser, Lightning, Drain,
    Explosion, Meteor, ThunderStrike, IceSpikes, BlackHole, Heal,
    Dash, Teleport
}

public class VFXManager : MonoBehaviour
{
    static VFXManager instance;
    public static VFXManager Instance
    {
        get
        {
            if (instance == null) instance = FindObjectOfType<VFXManager>();
            if (instance == null) instance = new GameObject("VFXManager").AddComponent<VFXManager>();
            return instance;
        }
    }

    [Header("Material (để trống = tự tạo)")]
    public Material glowMaterial;
    public Material smokeMaterial;

    [Header("Rung camera khi nổ")]
    public bool cameraShake = true;

    [Header("Bảng thử nghiệm")]
    public bool showTestPanel = true;
    public Transform testStart;
    public Transform testEnd;

    readonly Dictionary<VFXBase, Coroutine> running = new Dictionary<VFXBase, Coroutine>();
    float shakePower;
    Vector3 shakeOffset;
    Camera shakenCamera;

    void Awake()
    {
        if (instance == null) instance = this;
        Init();
    }

    public Sprite DotSprite { get; private set; }

    void Init()
    {
        if (DotSprite != null) return;
        Texture2D dot = MakeDotTexture(64);
        if (glowMaterial == null)
        {
            // Built-in dùng additive, URP dùng Sprites/Default
            Shader s = GraphicsSettings.currentRenderPipeline == null ? Shader.Find("Legacy Shaders/Particles/Additive") : null;
            if (s == null) s = Shader.Find("Sprites/Default");
            glowMaterial = new Material(s) { mainTexture = dot };
        }
        if (smokeMaterial == null)
            smokeMaterial = new Material(Shader.Find("Sprites/Default")) { mainTexture = dot };

        LineMaterial = new Material(glowMaterial) { mainTexture = Texture2D.whiteTexture };
        DotSprite = Sprite.Create(dot, new Rect(0, 0, dot.width, dot.height), Vector2.one * 0.5f, dot.width);
    }

    public Material LineMaterial { get; private set; }

    static Texture2D MakeDotTexture(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), Vector2.one * size * 0.5f) / (size * 0.5f);
            float a = Mathf.Clamp01(1f - d);
            tex.SetPixel(x, y, new Color(1, 1, 1, a * a * (3f - 2f * a)));
        }
        tex.Apply();
        return tex;
    }

    // ---------- API chính ----------

    /// <param name="onHit">Gọi mỗi lần trúng đích (hiệu ứng nhiều viên sẽ gọi nhiều lần)</param>
    public VFXBase Play(VFXType type, Vector3 start, Vector3 end, Action<Vector3> onHit = null, Color? color = null, float scale = 1f)
    {
        return Play(Create(type), start, end, onHit, color, scale);
    }

    /// Dùng cho lớp con do bạn tự viết
    public VFXBase Play(VFXBase vfx, Vector3 start, Vector3 end, Action<Vector3> onHit = null, Color? color = null, float scale = 1f)
    {
        Init();
        vfx.Setup(this, start, end, onHit, color, scale);
        running[vfx] = null;
        Coroutine c = StartCoroutine(Run(vfx));
        if (running.ContainsKey(vfx)) running[vfx] = c;
        return vfx;
    }

    public VFXBase Play(VFXType type, Transform from, Transform to, Action<Vector3> onHit = null, Color? color = null, float scale = 1f)
    {
        return Play(type, from.position, to.position, onHit, color, scale);
    }

    public void Stop(VFXBase vfx)
    {
        if (vfx == null || !running.TryGetValue(vfx, out var c)) return;
        if (c != null) StopCoroutine(c);
        running.Remove(vfx);
        vfx.Cleanup();
    }

    public void StopAll()
    {
        foreach (var vfx in new List<VFXBase>(running.Keys)) Stop(vfx);
    }

    public static VFXBase Create(VFXType type)
    {
        switch (type)
        {
            case VFXType.Arrow: return new ArrowVFX();
            case VFXType.Fireball: return new FireballVFX();
            case VFXType.Bomb: return new BombVFX();
            case VFXType.Rasengan: return new RasenganVFX();
            case VFXType.Boomerang: return new BoomerangVFX();
            case VFXType.SlashWave: return new SlashWaveVFX();
            case VFXType.HomingMissile: return new HomingMissileVFX();
            case VFXType.Shuriken: return new ShurikenVFX();
            case VFXType.ArrowRain: return new ArrowRainVFX();
            case VFXType.Laser: return new LaserVFX();
            case VFXType.Lightning: return new LightningVFX();
            case VFXType.Drain: return new DrainVFX();
            case VFXType.Explosion: return new ExplosionVFX();
            case VFXType.Meteor: return new MeteorVFX();
            case VFXType.ThunderStrike: return new ThunderStrikeVFX();
            case VFXType.IceSpikes: return new IceSpikesVFX();
            case VFXType.BlackHole: return new BlackHoleVFX();
            case VFXType.Heal: return new HealVFX();
            case VFXType.Dash: return new DashVFX();
            case VFXType.Teleport: return new TeleportVFX();
            default: throw new ArgumentOutOfRangeException(nameof(type));
        }
    }

    // Chạy các coroutine lồng nhau trong 1 coroutine duy nhất để Stop() dừng được hết
    IEnumerator Run(VFXBase vfx)
    {
        var stack = new Stack<IEnumerator>();
        stack.Push(vfx.Sequence());
        while (stack.Count > 0)
        {
            IEnumerator top = stack.Peek();
            if (!top.MoveNext()) { stack.Pop(); continue; }
            if (top.Current is IEnumerator child) stack.Push(child);
            else yield return top.Current;
        }
        running.Remove(vfx);
        vfx.Cleanup();
    }

    public void Shake(float power)
    {
        if (cameraShake) shakePower = Mathf.Max(shakePower, power);
    }

    void Update()
    {
        if (shakenCamera != null) shakenCamera.transform.position -= shakeOffset;
        shakeOffset = Vector3.zero;
        shakenCamera = null;
    }

    void LateUpdate()
    {
        if (shakePower <= 0.001f || Camera.main == null) return;
        shakenCamera = Camera.main;
        shakeOffset = Random.insideUnitSphere * shakePower;
        shakenCamera.transform.position += shakeOffset;
        shakePower = Mathf.MoveTowards(shakePower, 0f, Time.deltaTime * 0.8f);
    }

    void OnGUI()
    {
        if (!showTestPanel) return;
        Vector3 a = testStart != null ? testStart.position : new Vector3(-4f, 1f, 0f);
        Vector3 b = testEnd != null ? testEnd.position : new Vector3(4f, 0f, 0f);

        var types = (VFXType[])Enum.GetValues(typeof(VFXType));
        for (int i = 0; i < types.Length; i++)
        {
            var rect = new Rect(10 + (i % 2) * 115, 10 + (i / 2) * 30, 110, 26);
            if (GUI.Button(rect, types[i].ToString())) Play(types[i], a, b);
        }
        if (GUI.Button(new Rect(10, 10 + ((types.Length + 1) / 2) * 30, 225, 26), "Dừng tất cả")) StopAll();
    }
}

// =====================================================================
// LỚP CHA
// =====================================================================
public abstract class VFXBase
{
    protected VFXManager manager;
    protected Vector3 start, end;
    protected Color color;
    protected float scale;
    protected Transform root;
    Action<Vector3> onHit;

    /// Màu mặc định của từng hiệu ứng
    protected virtual Color DefaultColor => Color.white;

    public void Setup(VFXManager m, Vector3 from, Vector3 to, Action<Vector3> hit, Color? c, float s)
    {
        manager = m;
        start = from;
        end = to;
        onHit = hit;
        color = c ?? DefaultColor;
        scale = s;
        root = new GameObject(GetType().Name).transform;
    }

    /// Lớp con viết kịch bản hiệu ứng ở đây
    public abstract IEnumerator Sequence();

    public virtual void Cleanup()
    {
        if (root != null) Object.Destroy(root.gameObject);
    }

    protected void Hit(Vector3 pos) => onHit?.Invoke(pos);

    // ---------- Công cụ dùng chung ----------

    protected IEnumerator Tween(float duration, Action<float> step)
    {
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            step(t / duration);
            yield return null;
        }
        step(1f);
    }

    protected IEnumerator Wait(float seconds)
    {
        for (float t = 0f; t < seconds; t += Time.deltaTime) yield return null;
    }

    protected Transform Node(string name, Vector3 pos, Transform parent = null)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent != null ? parent : root, false);
        t.position = pos;
        return t;
    }

    protected ParticleSystem Particles(Transform parent, Vector3 pos, Color c, float size, float life, float speed,
                                       float rate = 0f, float radius = 0.05f, float gravity = 0f, bool smoke = false)
    {
        var t = Node("Particles", pos, parent);
        var ps = t.gameObject.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.startColor = c;
        main.startSize = new ParticleSystem.MinMaxCurve(size * scale * 0.5f, size * scale);
        main.startLifetime = new ParticleSystem.MinMaxCurve(life * 0.6f, life);
        main.startSpeed = new ParticleSystem.MinMaxCurve(speed * scale * 0.4f, speed * scale);
        main.gravityModifier = gravity;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 2000;

        var emission = ps.emission;
        emission.rateOverTime = rate;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = radius * scale;

        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                  new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.7f, 0.5f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;

        var r = t.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = smoke ? manager.smokeMaterial : manager.glowMaterial;

        ps.Play();
        return ps;
    }

    protected void Burst(Vector3 pos, Color c, int count, float size, float life, float speed, float gravity = 0f, bool smoke = false)
    {
        Particles(root, pos, c, size, life, speed, 0f, 0.1f, gravity, smoke).Emit(count);
    }

    /// Một đốm sáng tròn đứng yên, script tự đổi kích thước
    protected Transform Glow(Vector3 pos, Color c, float size, Transform parent = null)
    {
        var t = Node("Glow", pos, parent);
        var sr = t.gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = manager.DotSprite;
        sr.sharedMaterial = manager.glowMaterial;
        sr.color = c;
        t.localScale = Vector3.one * size * scale;
        t.gameObject.AddComponent<VFXBillboard>();
        return t;
    }

    protected LineRenderer Line(Transform parent, Color c, float width, int points = 2, bool world = true)
    {
        var t = Node("Line", parent != null ? parent.position : Vector3.zero, parent);
        if (!world) t.localRotation = Quaternion.identity;
        var l = t.gameObject.AddComponent<LineRenderer>();
        l.sharedMaterial = manager.LineMaterial;
        l.useWorldSpace = world;
        l.positionCount = points;
        l.widthMultiplier = width * scale;
        l.startColor = l.endColor = c;
        l.numCapVertices = 4;
        return l;
    }

    protected LineRenderer Circle(Transform parent, Color c, float radius, float width)
    {
        var l = Line(parent, c, width, 40, false);
        l.loop = true;
        for (int i = 0; i < 40; i++)
        {
            float a = i / 40f * Mathf.PI * 2f;
            l.SetPosition(i, new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * radius * scale);
        }
        return l;
    }

    protected TrailRenderer Trail(Transform parent, Color c, float width, float time)
    {
        var t = Node("Trail", parent.position, parent);
        var tr = t.gameObject.AddComponent<TrailRenderer>();
        tr.sharedMaterial = manager.LineMaterial;
        tr.time = time;
        tr.widthMultiplier = width * scale;
        tr.widthCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);
        tr.startColor = c;
        tr.endColor = new Color(c.r, c.g, c.b, 0f);
        return tr;
    }

    /// Sóng xung kích lan ra trên mặt đất
    protected IEnumerator Shockwave(Vector3 pos, Color c, float radius, float duration)
    {
        var holder = Node("Shockwave", pos);
        var ring = Circle(holder, c, 1f, 0.2f);
        yield return Tween(duration, t =>
        {
            holder.localScale = Vector3.one * Mathf.Lerp(0.1f, radius, 1f - (1f - t) * (1f - t));
            ring.widthMultiplier = 0.25f * scale * (1f - t);
        });
        holder.gameObject.SetActive(false);
    }

    /// Vụ nổ dùng chung: chớp sáng, tia lửa, khói, sóng xung kích, rung màn hình
    protected IEnumerator Explode(Vector3 pos, Color c, float radius)
    {
        var flash = Glow(pos, Color.Lerp(c, Color.white, 0.7f), 0.1f);
        Burst(pos, c, (int)(50 * radius), 0.3f, 0.6f, 6f * radius, 0.6f);
        Burst(pos, Color.Lerp(c, Color.white, 0.5f), (int)(25 * radius), 0.15f, 0.9f, 9f * radius, 1.2f);
        Burst(pos, new Color(0.15f, 0.13f, 0.12f, 0.5f), (int)(15 * radius), 0.9f * radius, 1.2f, 1.5f, -0.05f, true);
        manager.Shake(0.08f * radius * scale);

        var holder = Node("Shockwave", pos);
        var ring = Circle(holder, c, 1f, 0.2f);
        var sr = flash.GetComponent<SpriteRenderer>();
        Color fc = sr.color;
        yield return Tween(0.4f, t =>
        {
            flash.localScale = Vector3.one * scale * radius * Mathf.Lerp(1.5f, 4f, t);
            sr.color = new Color(fc.r, fc.g, fc.b, 1f - t);
            holder.localScale = Vector3.one * Mathf.Lerp(0.2f, radius * 2.2f, Mathf.Sqrt(t));
            ring.widthMultiplier = 0.25f * scale * (1f - t);
        });
        flash.gameObject.SetActive(false);
        holder.gameObject.SetActive(false);
    }

    protected static Vector3 Arc(Vector3 a, Vector3 b, float height, float t)
    {
        return Vector3.Lerp(a, b, t) + Vector3.up * (height * 4f * t * (1f - t));
    }
}

/// Giữ sprite luôn quay mặt về camera
public class VFXBillboard : MonoBehaviour
{
    void LateUpdate()
    {
        if (Camera.main != null) transform.rotation = Camera.main.transform.rotation;
    }
}

// =====================================================================
// NHÓM 1: ĐẠN BAY
// =====================================================================
public abstract class ProjectileVFX : VFXBase
{
    protected virtual float Speed => 14f;
    protected virtual float ArcHeight => 0f;

    protected abstract void BuildProjectile(Transform body);
    protected virtual IEnumerator Charge(Transform body) { yield break; }
    protected virtual void Animate(Transform body, float t) { }
    protected virtual Vector3 Path(float t) => Arc(start, end, ArcHeight, t);
    protected virtual IEnumerator Impact(Transform body)
    {
        body.gameObject.SetActive(false);
        yield return Explode(end, color, 1f);
    }

    public override IEnumerator Sequence()
    {
        var body = Node("Body", start);
        if ((end - start).sqrMagnitude > 0.0001f) body.rotation = Quaternion.LookRotation(end - start);
        BuildProjectile(body);
        yield return Charge(body);

        // Không để trail và hạt kéo vệt từ lúc đang gồng
        foreach (var tr in body.GetComponentsInChildren<TrailRenderer>()) tr.Clear();

        float duration = Mathf.Max(0.1f, Vector3.Distance(start, end) / Speed);
        yield return Tween(duration, t =>
        {
            Vector3 next = Path(t);
            Vector3 dir = next - body.position;
            if (dir.sqrMagnitude > 0.00001f) body.rotation = Quaternion.LookRotation(dir);
            body.position = next;
            Animate(body, t);
        });

        Hit(end);
        foreach (var ps in body.GetComponentsInChildren<ParticleSystem>()) ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        yield return Impact(body);
        yield return Wait(1.2f);   // đợi khói và hạt tan
    }
}

public class ArrowVFX : ProjectileVFX
{
    protected override Color DefaultColor => new Color(1f, 0.85f, 0.45f);
    protected override float Speed => 22f;
    protected override float ArcHeight => 0.5f;

    protected override void BuildProjectile(Transform body)
    {
        var shaft = Line(body, new Color(0.6f, 0.4f, 0.2f), 0.06f, 2, false);
        shaft.SetPosition(0, new Vector3(0, 0, -0.8f) * scale);
        shaft.SetPosition(1, Vector3.zero);

        var head = Line(body, color, 0.22f, 2, false);
        head.SetPosition(0, Vector3.zero);
        head.SetPosition(1, new Vector3(0, 0, 0.25f) * scale);
        head.widthCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);
        head.numCapVertices = 0;

        for (int i = 0; i < 3; i++)
        {
            Vector3 side = Quaternion.Euler(0, 0, i * 120) * Vector3.up * 0.14f;
            var feather = Line(body, Color.white, 0.04f, 2, false);
            feather.SetPosition(0, new Vector3(0, 0, -0.65f) * scale);
            feather.SetPosition(1, (new Vector3(0, 0, -0.85f) + side) * scale);
        }
        Trail(body, color, 0.08f, 0.2f);
    }

    protected override IEnumerator Impact(Transform body)
    {
        Burst(end, color, 20, 0.15f, 0.35f, 5f);   // mũi tên cắm lại, không nổ
        yield return Wait(0.8f);
        body.gameObject.SetActive(false);
    }
}

public class FireballVFX : ProjectileVFX
{
    protected override Color DefaultColor => new Color(1f, 0.45f, 0.05f);
    protected override float Speed => 12f;

    protected override void BuildProjectile(Transform body)
    {
        Glow(body.position, color, 1.4f, body);
        Glow(body.position, new Color(1f, 0.95f, 0.6f), 0.7f, body);
        Particles(body, body.position, color, 0.55f, 0.45f, 0.6f, 90f, 0.2f, -0.1f);
    }

    protected override IEnumerator Impact(Transform body)
    {
        body.gameObject.SetActive(false);
        yield return Explode(end, color, 1.3f);
    }
}

public class BombVFX : ProjectileVFX
{
    protected override Color DefaultColor => new Color(1f, 0.6f, 0.1f);
    protected override float Speed => 8f;
    protected override float ArcHeight => 3f;

    Transform shell, spark;

    protected override void BuildProjectile(Transform body)
    {
        shell = Node("Shell", body.position, body);
        Glow(body.position, new Color(0.1f, 0.1f, 0.12f), 0.7f, shell).GetComponent<SpriteRenderer>().sharedMaterial = manager.smokeMaterial;
        spark = Glow(body.position + Vector3.up * 0.3f * scale, color, 0.35f, shell);
        Particles(spark, spark.position, color, 0.12f, 0.3f, 1.5f, 50f);
    }

    protected override IEnumerator Impact(Transform body)
    {
        // Rơi xuống, nhấp nháy rồi mới nổ
        yield return Tween(0.7f, t => spark.localScale = Vector3.one * scale * (Mathf.Repeat(t * t * 10f, 1f) > 0.5f ? 0.9f : 0.3f));
        body.gameObject.SetActive(false);
        yield return Explode(end, color, 1.8f);
    }
}

public class RasenganVFX : ProjectileVFX
{
    protected override Color DefaultColor => new Color(0.25f, 0.65f, 1f);
    protected override float Speed => 10f;

    Transform ball;
    readonly List<Transform> rings = new List<Transform>();

    protected override void BuildProjectile(Transform body)
    {
        ball = Node("Ball", body.position, body);
        Glow(body.position, color, 1.6f, ball);
        Glow(body.position, Color.white, 0.6f, ball);
        for (int i = 0; i < 6; i++)
        {
            var holder = Node("Ring", body.position, ball);
            holder.rotation = Random.rotation;
            Circle(holder, Color.Lerp(color, Color.white, i / 6f), 0.3f + i * 0.04f, 0.035f);
            rings.Add(holder);
        }
        ball.localScale = Vector3.zero;
    }

    void Spin()
    {
        for (int i = 0; i < rings.Count; i++)
            rings[i].Rotate(new Vector3(1f, 1.7f, 0.6f) * ((i % 2 == 0 ? 1f : -1f) * 600f * Time.deltaTime), Space.Self);
    }

    protected override IEnumerator Charge(Transform body)
    {
        var wind = Particles(body, start, color, 0.2f, 0.35f, -4f, 80f, 1.2f);   // tốc độ âm = hút vào
        yield return Tween(0.8f, t =>
        {
            ball.localScale = Vector3.one * Mathf.SmoothStep(0f, 1f, t);
            Spin();
        });
        wind.Stop();
        Particles(body, start, color, 0.25f, 0.3f, 1f, 60f, 0.3f);
    }

    protected override void Animate(Transform body, float t) => Spin();

    protected override IEnumerator Impact(Transform body)
    {
        // Khoan xoáy tại đích rồi phát nổ
        yield return Tween(0.6f, t =>
        {
            ball.localScale = Vector3.one * (1f + t * 1.2f + Mathf.Sin(t * 50f) * 0.1f);
            body.position = end + Random.insideUnitSphere * 0.08f * scale;
            Spin();
            manager.Shake(0.05f * t * scale);
        });
        body.gameObject.SetActive(false);
        Burst(end, Color.white, 60, 0.2f, 0.7f, 14f);
        yield return Explode(end, color, 2.2f);
    }
}

public class BoomerangVFX : ProjectileVFX
{
    protected override Color DefaultColor => new Color(0.5f, 1f, 0.6f);
    Transform blade;

    protected override void BuildProjectile(Transform body)
    {
        blade = Node("Blade", body.position, body);
        var l = Line(blade, color, 0.14f, 3, false);
        l.SetPosition(0, new Vector3(-0.5f, 0, -0.3f) * scale);
        l.SetPosition(1, new Vector3(0, 0, 0.25f) * scale);
        l.SetPosition(2, new Vector3(0.5f, 0, -0.3f) * scale);
        Trail(blade, color, 0.3f, 0.2f);
    }

    protected override void Animate(Transform body, float t) => blade.Rotate(0, 1400f * Time.deltaTime, 0);

    public override IEnumerator Sequence()
    {
        var body = Node("Body", start);
        BuildProjectile(body);
        Vector3 side = Vector3.Cross(Vector3.up, end - start).normalized * Vector3.Distance(start, end) * 0.3f;
        float duration = Mathf.Max(0.3f, Vector3.Distance(start, end) * 2f / Speed);
        bool hit = false;

        yield return Tween(duration, t =>
        {
            float a = t * Mathf.PI * 2f;
            body.position = Vector3.Lerp(start, end, (1f - Mathf.Cos(a)) * 0.5f) + side * Mathf.Sin(a);
            Animate(body, t);
            if (!hit && t >= 0.5f)
            {
                hit = true;
                Hit(end);
                Burst(end, color, 25, 0.2f, 0.4f, 6f);
            }
        });
        body.gameObject.SetActive(false);
        yield return Wait(0.5f);
    }
}

public class SlashWaveVFX : ProjectileVFX
{
    protected override Color DefaultColor => new Color(0.6f, 0.9f, 1f);
    protected override float Speed => 18f;

    protected override void BuildProjectile(Transform body)
    {
        for (int layer = 0; layer < 2; layer++)
        {
            var l = Line(body, layer == 0 ? color : Color.white, layer == 0 ? 0.45f : 0.15f, 20, false);
            l.widthCurve = new AnimationCurve(new Keyframe(0, 0), new Keyframe(0.5f, 1), new Keyframe(1, 0));
            for (int i = 0; i < 20; i++)
            {
                float a = Mathf.Lerp(-70f, 70f, i / 19f) * Mathf.Deg2Rad;
                l.SetPosition(i, new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a) - 0.6f) * 1.2f * scale);
            }
        }
        Particles(body, body.position, color, 0.15f, 0.35f, 0.5f, 60f, 0.8f);
    }

    protected override IEnumerator Impact(Transform body)
    {
        body.gameObject.SetActive(false);
        Burst(end, color, 45, 0.25f, 0.5f, 9f);
        yield return Shockwave(end, color, 1.5f, 0.3f);
    }
}

// =====================================================================
// NHÓM 2: NHIỀU VIÊN
// =====================================================================
public abstract class MultiProjectileVFX : VFXBase
{
    protected virtual int Count => 5;
    protected virtual float Delay => 0.08f;
    protected virtual float FlightTime => 0.6f;

    protected abstract Transform CreateOne(int i);
    protected abstract Vector3 Path(int i, float t);
    protected virtual void Animate(Transform body, int i) { }
    protected virtual void OnArrive(int i, Vector3 pos)
    {
        Burst(pos, color, 20, 0.25f, 0.4f, 5f);
        manager.Shake(0.03f * scale);
    }

    public override IEnumerator Sequence()
    {
        var bodies = new Transform[Count];
        var done = new bool[Count];
        int left = Count;

        for (float time = 0f; left > 0; time += Time.deltaTime)
        {
            for (int i = 0; i < Count; i++)
            {
                if (done[i] || time < i * Delay) continue;
                float t = Mathf.Clamp01((time - i * Delay) / FlightTime);
                if (bodies[i] == null)
                {
                    bodies[i] = CreateOne(i);
                    bodies[i].position = Path(i, 0f);
                    foreach (var tr in bodies[i].GetComponentsInChildren<TrailRenderer>()) tr.Clear();
                }
                Vector3 next = Path(i, t);
                Vector3 dir = next - bodies[i].position;
                if (dir.sqrMagnitude > 0.00001f) bodies[i].rotation = Quaternion.LookRotation(dir);
                bodies[i].position = next;
                Animate(bodies[i], i);

                if (t >= 1f)
                {
                    done[i] = true;
                    left--;
                    Hit(next);
                    OnArrive(i, next);
                    bodies[i].gameObject.SetActive(false);
                }
            }
            yield return null;
        }
        yield return Wait(1f);
    }
}

public class HomingMissileVFX : MultiProjectileVFX
{
    protected override Color DefaultColor => new Color(1f, 0.3f, 0.7f);
    protected override float FlightTime => 0.9f;
    Vector3[] bend;

    protected override Transform CreateOne(int i)
    {
        var body = Node("Missile", start);
        Glow(start, color, 0.6f, body);
        Trail(body, color, 0.2f, 0.3f);
        return body;
    }

    protected override Vector3 Path(int i, float t)
    {
        if (bend == null)
        {
            bend = new Vector3[Count];
            for (int k = 0; k < Count; k++)
            {
                Vector3 r = Random.onUnitSphere * 4f * scale;
                r.y = Mathf.Abs(r.y);
                bend[k] = start + r;
            }
        }
        float e = t * t * (2f - t);   // bay chậm lúc đầu rồi lao vào
        return Vector3.Lerp(Vector3.Lerp(start, bend[i], e), Vector3.Lerp(bend[i], end, e), e);
    }
}

public class ShurikenVFX : MultiProjectileVFX
{
    protected override Color DefaultColor => new Color(0.8f, 0.85f, 0.95f);
    protected override float Delay => 0.05f;
    protected override float FlightTime => 0.45f;

    protected override Transform CreateOne(int i)
    {
        var body = Node("Shuriken", start);
        var spin = Node("Spin", start, body);
        for (int k = 0; k < 2; k++)
        {
            Vector3 axis = k == 0 ? Vector3.right : Vector3.forward;
            var l = Line(spin, color, 0.12f, 3, false);
            l.widthCurve = new AnimationCurve(new Keyframe(0, 0), new Keyframe(0.5f, 1), new Keyframe(1, 0));
            l.SetPosition(0, -axis * 0.3f * scale);
            l.SetPosition(1, Vector3.zero);
            l.SetPosition(2, axis * 0.3f * scale);
        }
        Trail(body, color, 0.1f, 0.12f);
        return body;
    }

    protected override void Animate(Transform body, int i) => body.GetChild(0).Rotate(0, 1800f * Time.deltaTime, 0);

    protected override Vector3 Path(int i, float t)
    {
        Vector3 side = Vector3.Cross(Vector3.up, end - start).normalized;
        float offset = i - (Count - 1) * 0.5f;
        return Vector3.Lerp(start, end, t) + side * offset * Mathf.Sin(t * Mathf.PI) * 1.2f * scale;
    }
}

public class ArrowRainVFX : MultiProjectileVFX
{
    protected override Color DefaultColor => new Color(1f, 0.8f, 0.3f);
    protected override int Count => 30;
    protected override float Delay => 0.04f;
    protected override float FlightTime => 0.5f;
    Vector3[] targets;

    protected override Transform CreateOne(int i)
    {
        var body = Node("Arrow", Path(i, 0f));
        var l = Line(body, color, 0.07f, 2, false);
        l.SetPosition(0, new Vector3(0, 0, -0.7f) * scale);
        l.SetPosition(1, Vector3.zero);
        Trail(body, color, 0.06f, 0.12f);
        return body;
    }

    protected override Vector3 Path(int i, float t)
    {
        if (targets == null)
        {
            targets = new Vector3[Count];
            for (int k = 0; k < Count; k++)
            {
                Vector2 c = Random.insideUnitCircle * 2.5f * scale;
                targets[k] = end + new Vector3(c.x, 0f, c.y);
            }
        }
        Vector3 from = targets[i] + Vector3.up * 8f + (start - end).normalized * 3f;
        return Vector3.Lerp(from, targets[i], t);
    }

    protected override void OnArrive(int i, Vector3 pos) => Burst(pos, color, 8, 0.12f, 0.3f, 3f);
}

// =====================================================================
// NHÓM 3: TIA
// =====================================================================
public abstract class BeamVFX : VFXBase { }

public class LaserVFX : BeamVFX
{
    protected override Color DefaultColor => new Color(1f, 0.15f, 0.25f);

    public override IEnumerator Sequence()
    {
        var charge = Glow(start, color, 0.1f);
        var sparks = Particles(root, start, color, 0.15f, 0.3f, -3f, 80f, 1f);
        yield return Tween(0.6f, t => charge.localScale = Vector3.one * scale * t * 1.6f);
        sparks.Stop();

        var outer = Line(root, color, 0.6f);
        var inner = Line(root, Color.white, 0.2f);
        foreach (var l in new[] { outer, inner }) { l.SetPosition(0, start); l.SetPosition(1, start); }

        yield return Tween(0.1f, t =>
        {
            Vector3 tip = Vector3.Lerp(start, end, t);
            outer.SetPosition(1, tip);
            inner.SetPosition(1, tip);
        });
        Hit(end);
        var hitFx = Particles(root, end, color, 0.3f, 0.35f, 7f, 120f, 0.1f);
        yield return Tween(0.6f, t =>
        {
            float w = 1f + Mathf.Sin(t * 80f) * 0.15f;
            outer.widthMultiplier = 0.6f * scale * w;
            inner.widthMultiplier = 0.2f * scale * w;
            manager.Shake(0.03f * scale);
        });
        hitFx.Stop();
        yield return Tween(0.2f, t =>
        {
            outer.widthMultiplier = 0.6f * scale * (1f - t);
            inner.widthMultiplier = 0.2f * scale * (1f - t);
            charge.localScale = Vector3.one * scale * 1.6f * (1f - t);
        });
        yield return Wait(0.4f);
    }
}

public class LightningVFX : BeamVFX
{
    protected override Color DefaultColor => new Color(0.45f, 0.65f, 1f);

    public static void Zigzag(LineRenderer l, Vector3 a, Vector3 b, float jitter)
    {
        int n = l.positionCount;
        for (int i = 0; i < n; i++)
        {
            float t = i / (n - 1f);
            Vector3 p = Vector3.Lerp(a, b, t);
            if (i > 0 && i < n - 1) p += Random.insideUnitSphere * jitter;
            l.SetPosition(i, p);
        }
    }

    public override IEnumerator Sequence()
    {
        var bolts = new[]
        {
            Line(root, color, 0.22f, 16), Line(root, Color.white, 0.07f, 16), Line(root, color, 0.06f, 16)
        };
        Hit(end);
        Burst(end, color, 35, 0.2f, 0.4f, 7f);
        for (int k = 0; k < 10; k++)
        {
            Zigzag(bolts[0], start, end, 0.35f * scale);
            for (int i = 0; i < bolts[1].positionCount; i++) bolts[1].SetPosition(i, bolts[0].GetPosition(i));
            Zigzag(bolts[2], start, end, 0.8f * scale);
            Burst(end, color, 4, 0.2f, 0.3f, 4f);
            yield return Wait(0.05f);
        }
        foreach (var b in bolts) b.enabled = false;
        yield return Wait(0.5f);
    }
}

public class DrainVFX : BeamVFX
{
    protected override Color DefaultColor => new Color(1f, 0.1f, 0.3f);

    public override IEnumerator Sequence()
    {
        const int count = 14;
        var orbs = new Transform[count];
        var offsets = new Vector3[count];
        for (int i = 0; i < count; i++)
        {
            orbs[i] = Glow(end, color, 0.4f);
            Trail(orbs[i], color, 0.12f, 0.2f);
            offsets[i] = Random.onUnitSphere * 1.8f * scale;
            orbs[i].gameObject.SetActive(false);
        }

        var done = new bool[count];
        for (float time = 0f; time < count * 0.08f + 0.7f; time += Time.deltaTime)
        {
            for (int i = 0; i < count; i++)
            {
                float t = (time - i * 0.08f) / 0.7f;
                if (t < 0f || done[i]) continue;
                orbs[i].gameObject.SetActive(true);
                // Hút từ mục tiêu (end) về người dùng chiêu (start)
                orbs[i].position = Vector3.Lerp(end, start, t * t) + offsets[i] * Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI);
                if (t >= 1f)
                {
                    done[i] = true;
                    orbs[i].gameObject.SetActive(false);
                    Burst(start, color, 6, 0.2f, 0.3f, 2f);
                    Hit(end);
                }
            }
            yield return null;
        }
        yield return Wait(0.5f);
    }
}

// =====================================================================
// NHÓM 4: VÙNG (tại điểm end)
// =====================================================================
public abstract class AreaVFX : VFXBase { }

public class ExplosionVFX : AreaVFX
{
    protected override Color DefaultColor => new Color(1f, 0.5f, 0.1f);

    public override IEnumerator Sequence()
    {
        Hit(end);
        yield return Explode(end, color, 2f);
        yield return Wait(1.2f);
    }
}

public class MeteorVFX : AreaVFX
{
    protected override Color DefaultColor => new Color(1f, 0.35f, 0.05f);

    public override IEnumerator Sequence()
    {
        var mark = Node("Mark", end);
        Circle(mark, color, 2f, 0.1f);

        var from = end + new Vector3(-6f, 12f, 3f);
        var body = Node("Meteor", from);
        Glow(from, color, 3f, body);
        Glow(from, new Color(1f, 0.9f, 0.5f), 1.5f, body);
        Particles(body, from, color, 1.2f, 0.7f, 1f, 90f, 0.6f);

        yield return Tween(1f, t =>
        {
            body.position = Vector3.Lerp(from, end, t * t);
            mark.Rotate(0, 90f * Time.deltaTime, 0);
        });
        body.gameObject.SetActive(false);
        mark.gameObject.SetActive(false);
        Hit(end);
        Burst(end, new Color(0.4f, 0.25f, 0.15f, 1f), 40, 0.4f, 1.2f, 9f, 2.5f, true);
        yield return Explode(end, color, 3.5f);
        yield return Wait(1.2f);
    }
}

public class ThunderStrikeVFX : AreaVFX
{
    protected override Color DefaultColor => new Color(1f, 0.9f, 0.35f);

    public override IEnumerator Sequence()
    {
        var mark = Node("Mark", end);
        Circle(mark, color, 1f, 0.08f);
        yield return Tween(0.5f, t => mark.localScale = Vector3.one * Mathf.Lerp(2f, 0.6f, t));

        var bolt = Line(root, color, 0.45f, 18);
        var core = Line(root, Color.white, 0.15f, 18);
        Hit(end);
        manager.Shake(0.2f * scale);
        Burst(end, color, 50, 0.25f, 0.6f, 9f, 1f);
        var flash = Glow(end, color, 4f);
        for (int k = 0; k < 6; k++)
        {
            LightningVFX.Zigzag(bolt, end + Vector3.up * 10f, end, 0.6f * scale);
            for (int i = 0; i < core.positionCount; i++) core.SetPosition(i, bolt.GetPosition(i));
            flash.localScale = Vector3.one * scale * Random.Range(2f, 4.5f);
            yield return Wait(0.06f);
        }
        bolt.enabled = core.enabled = false;
        flash.gameObject.SetActive(false);
        mark.gameObject.SetActive(false);
        yield return Shockwave(end, color, 2.5f, 0.35f);
        yield return Wait(0.6f);
    }
}

public class IceSpikesVFX : AreaVFX
{
    protected override Color DefaultColor => new Color(0.55f, 0.85f, 1f);

    public override IEnumerator Sequence()
    {
        // Gai băng mọc lần lượt từ start chạy tới end
        const int count = 14;
        var spikes = new LineRenderer[count];
        var tips = new Vector3[count];
        var bases = new Vector3[count];
        for (int i = 0; i < count; i++)
        {
            float t = (i + 1f) / count;
            Vector2 r = Random.insideUnitCircle * 0.35f * scale;
            bases[i] = Vector3.Lerp(new Vector3(start.x, end.y, start.z), end, t) + new Vector3(r.x, 0f, r.y);
            tips[i] = bases[i] + (Vector3.up + Random.insideUnitSphere * 0.4f) * Mathf.Lerp(0.6f, 2f, t) * scale;
            spikes[i] = Line(root, color, Mathf.Lerp(0.25f, 0.6f, t));
            spikes[i].widthCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);
            spikes[i].numCapVertices = 0;
            spikes[i].SetPosition(0, bases[i]);
            spikes[i].SetPosition(1, bases[i]);

            var s = spikes[i];
            Vector3 b = bases[i], tip = tips[i];
            Burst(b, color, 8, 0.2f, 0.5f, 2f);
            yield return Tween(0.04f, k => s.SetPosition(1, Vector3.Lerp(b, tip, k)));
        }
        Hit(end);
        manager.Shake(0.12f * scale);
        Burst(end, Color.white, 35, 0.2f, 0.8f, 5f, 0.8f);
        yield return Wait(0.8f);
        yield return Tween(0.25f, k =>
        {
            for (int i = 0; i < count; i++) spikes[i].SetPosition(1, Vector3.Lerp(tips[i], bases[i], k));
        });
        foreach (var s in spikes) s.enabled = false;
        yield return Wait(0.5f);
    }
}

public class BlackHoleVFX : AreaVFX
{
    protected override Color DefaultColor => new Color(0.6f, 0.2f, 1f);

    public override IEnumerator Sequence()
    {
        Vector3 c = end + Vector3.up * scale;
        var halo = Glow(c, color, 0.1f);
        var hole = Glow(c, Color.black, 0.1f);
        var holeRenderer = hole.GetComponent<SpriteRenderer>();
        holeRenderer.sharedMaterial = manager.smokeMaterial;
        holeRenderer.sortingOrder = 1;
        var suck = Particles(root, c, color, 0.2f, 0.6f, -5f, 150f, 3f);
        var rings = Node("Rings", c);
        rings.rotation = Quaternion.Euler(20f, 0f, 15f);
        Circle(rings, color, 1.4f, 0.08f);
        Circle(rings, Color.white, 1f, 0.03f);

        float next = 0.3f;
        yield return Tween(2f, t =>
        {
            float grow = Mathf.Clamp01(t * 3f);
            float pulse = 1f + Mathf.Sin(t * 40f) * 0.06f;
            halo.localScale = Vector3.one * scale * 3.5f * grow * pulse;
            hole.localScale = Vector3.one * scale * 1.8f * grow;
            rings.localScale = Vector3.one * grow * pulse;
            rings.Rotate(0, 300f * Time.deltaTime, 0, Space.Self);
            manager.Shake(0.02f * scale);
            if (t * 2f > next) { next += 0.3f; Hit(end); }   // sát thương theo nhịp
        });
        suck.Stop();
        halo.gameObject.SetActive(false);
        hole.gameObject.SetActive(false);
        rings.gameObject.SetActive(false);
        yield return Explode(c, color, 1.8f);
        yield return Wait(1f);
    }
}

public class HealVFX : AreaVFX
{
    protected override Color DefaultColor => new Color(0.35f, 1f, 0.45f);

    public override IEnumerator Sequence()
    {
        var rising = Particles(root, end, color, 0.2f, 1f, 0.2f, 40f, 0.8f, -0.25f);
        var rings = new Transform[3];
        for (int i = 0; i < rings.Length; i++)
        {
            rings[i] = Node("Ring", end);
            Circle(rings[i], color, 1f, 0.07f);
        }
        Hit(end);
        yield return Tween(1.5f, t =>
        {
            for (int i = 0; i < rings.Length; i++)
            {
                float k = Mathf.Repeat(t * 2f + i / 3f, 1f);
                rings[i].position = end + Vector3.up * k * 2f * scale;
                rings[i].localScale = Vector3.one * (1f - k * 0.5f) * Mathf.Sin(t * Mathf.PI);
            }
        });
        rising.Stop();
        foreach (var r in rings) r.gameObject.SetActive(false);
        yield return Wait(1f);
    }
}

// =====================================================================
// NHÓM 5: DI CHUYỂN  (gán Target để VFX kéo nhân vật đi theo)
// =====================================================================
public abstract class MovementVFX : VFXBase
{
    /// Ví dụ: ((MovementVFX)vfx).Target = hero.transform;
    public Transform Target;

    protected void MoveTarget(Vector3 pos)
    {
        if (Target != null) Target.position = pos;
    }
}

public class DashVFX : MovementVFX
{
    protected override Color DefaultColor => new Color(0.4f, 0.9f, 1f);

    public override IEnumerator Sequence()
    {
        var body = Node("Dash", start);
        Glow(start, color, 1.2f, body);
        Trail(body, color, 1f, 0.35f);
        Trail(body, Color.white, 0.3f, 0.25f);
        Burst(start, color, 20, 0.3f, 0.4f, 3f);
        yield return null;

        yield return Tween(0.18f, t =>
        {
            body.position = Vector3.Lerp(start, end, t);
            MoveTarget(body.position);
        });
        Hit(end);
        body.GetChild(0).gameObject.SetActive(false);
        Burst(end, color, 30, 0.25f, 0.4f, 6f);
        yield return Shockwave(end, color, 1.2f, 0.3f);
        yield return Wait(0.3f);
    }
}

public class TeleportVFX : MovementVFX
{
    protected override Color DefaultColor => new Color(0.75f, 0.45f, 1f);

    IEnumerator Pillar(Vector3 pos)
    {
        var l = Line(root, color, 1.4f);
        l.SetPosition(0, pos);
        l.SetPosition(1, pos + Vector3.up * 4f * scale);
        Burst(pos, color, 40, 0.2f, 0.7f, 4f, -0.4f);
        yield return Tween(0.3f, t => l.widthMultiplier = 1.4f * scale * (1f - t));
        l.enabled = false;
    }

    public override IEnumerator Sequence()
    {
        yield return Pillar(start);
        yield return Wait(0.1f);
        MoveTarget(end);
        Hit(end);
        yield return Pillar(end);
        yield return Wait(0.6f);
    }
}