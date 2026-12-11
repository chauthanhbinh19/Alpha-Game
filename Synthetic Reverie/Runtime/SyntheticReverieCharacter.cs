using System;
using System.Collections.Generic;
using UnityEngine;

namespace SyntheticReverie
{
    /// <summary>
    /// Gắn vào GameObject nhân vật. Dựng model từ CharacterSkin, tạo socket từ xương Humanoid,
    /// lắp vũ khí từ WeaponSkin và điều khiển animation bằng tên slot.
    /// </summary>
    public class SyntheticReverieCharacter : MonoBehaviour
    {
        [Header("Nhân vật")]
        public CharacterSkin characterSkin;
        [Tooltip("Nếu không có CharacterSkin: dùng Animator có sẵn trong con của object này.")]
        public Animator animator;

        [Header("Vũ khí ban đầu")]
        public WeaponSkin startingWeapon;

        public WeaponSkin CurrentWeapon { get; private set; }
        public event Action<string, string> ImpactEvent;   // (slot, clipName)

        readonly Dictionary<SocketId, Transform> sockets = new Dictionary<SocketId, Transform>();
        GameObject mainInstance, offInstance;
        GameObject modelInstance;
        SyntheticReverieAnimationEventRelay relay;

        static readonly int pSpeed = Animator.StringToHash("Speed");
        static readonly int pStrafe = Animator.StringToHash("Strafe");
        static readonly int pGrounded = Animator.StringToHash("Grounded");
        static readonly int pBreathing = Animator.StringToHash("Breathing");
        static readonly int pNeutral = Animator.StringToHash("Neutral");
        static readonly int pRevive = Animator.StringToHash("Revive");
        static readonly int pStopChannel = Animator.StringToHash("Skill_Channeling_Stop");

        void Awake() { Build(); }
        void Start() { if (startingWeapon != null) Equip(startingWeapon); }

        // ---------- dựng nhân vật ----------
        public void Build()
        {
            if (characterSkin != null && characterSkin.modelPrefab != null && modelInstance == null)
            {
                modelInstance = Instantiate(characterSkin.modelPrefab, transform);
                modelInstance.name = characterSkin.modelPrefab.name;
                var bp = characterSkin.blueprint;
                modelInstance.transform.localPosition = bp != null ? bp.modelOffset : Vector3.zero;
                modelInstance.transform.localRotation = Quaternion.identity;
                modelInstance.transform.localScale = Vector3.one * (bp != null ? bp.modelScale : 1f);
                animator = modelInstance.GetComponentInChildren<Animator>();
            }
            if (animator == null) animator = GetComponentInChildren<Animator>();
            if (animator == null) { Debug.LogError("[SyntheticReverie] Không tìm thấy Animator Humanoid.", this); return; }

            relay = animator.GetComponent<SyntheticReverieAnimationEventRelay>();
            if (relay == null) relay = animator.gameObject.AddComponent<SyntheticReverieAnimationEventRelay>();
            relay.owner = this;

            if (characterSkin != null && characterSkin.blueprint != null && characterSkin.blueprint.baseController != null)
                animator.runtimeAnimatorController = characterSkin.blueprint.baseController;
            BuildSockets();
        }

        void BuildSockets()
        {
            sockets.Clear();
            Map(SocketId.RightHand, HumanBodyBones.RightHand);
            Map(SocketId.LeftHand, HumanBodyBones.LeftHand);
            Map(SocketId.Back, HumanBodyBones.UpperChest, HumanBodyBones.Chest, HumanBodyBones.Spine);
            Map(SocketId.Spine, HumanBodyBones.Spine);
            Map(SocketId.HipRight, HumanBodyBones.Hips);
            Map(SocketId.HipLeft, HumanBodyBones.Hips);
            Map(SocketId.Head, HumanBodyBones.Head);
        }

        void Map(SocketId id, params HumanBodyBones[] candidates)
        {
            Transform bone = null;
            foreach (var c in candidates) { bone = animator.GetBoneTransform(c); if (bone != null) break; }
            if (bone == null) return;
            string n = "Socket_" + id;
            var existing = bone.Find(n);
            var s = existing != null ? existing : new GameObject(n).transform;
            s.SetParent(bone, false);
            s.localPosition = Vector3.zero; s.localRotation = Quaternion.identity; s.localScale = Vector3.one;
            // mặc định vị trí đeo
            if (id == SocketId.Back) { s.localPosition = new Vector3(0f, 0.05f, -0.18f); }
            if (id == SocketId.HipRight) { s.localPosition = new Vector3(0.22f, 0f, 0f); }
            if (id == SocketId.HipLeft) { s.localPosition = new Vector3(-0.22f, 0f, 0f); }
            if (characterSkin != null && characterSkin.blueprint != null)
            {
                var o = characterSkin.blueprint.FindSocketOffset(id);
                if (o != null) { s.localPosition += o.position; s.localRotation = Quaternion.Euler(o.euler); }
            }
            sockets[id] = s;
        }

        public Transform GetSocket(SocketId id)
        {
            Transform t; return sockets.TryGetValue(id, out t) ? t : null;
        }

        // ---------- vũ khí ----------
        public bool Equip(WeaponSkin skin)
        {
            if (skin == null || skin.blueprint == null) { Debug.LogWarning("[SyntheticReverie] WeaponSkin/Blueprint trống.", this); return false; }
            if (animator == null) Build();
            if (animator == null) return false;
            var cb = characterSkin != null ? characterSkin.blueprint : null;
            if (cb != null && !cb.CanUse(skin.blueprint))
            {
                Debug.LogWarning("[SyntheticReverie] Nhân vật này không dùng được " + skin.blueprint.weaponId, this);
                return false;
            }
            Unequip();
            CurrentWeapon = skin;
            var bp = skin.blueprint;
            float ws = cb != null ? cb.weaponScale : 1f;

            mainInstance = Attach(skin.mainModel, bp.mainHandSocket, skin.ResolveMainGrip(), ws);
            if (skin.offModel != null)
                offInstance = Attach(skin.offModel, bp.offHandSocket, skin.ResolveOffGrip(), ws);

            var set = skin.ResolveAnimationSet();
            if (set != null) animator.runtimeAnimatorController = set;
            animator.speed = bp.animationSpeed <= 0f ? 1f : bp.animationSpeed;
            animator.SetBool(pGrounded, true);
            return true;
        }

        GameObject Attach(GameObject prefab, SocketId socket, GripOffset grip, float scale)
        {
            if (prefab == null) return null;
            var parent = GetSocket(socket);
            if (parent == null) { Debug.LogWarning("[SyntheticReverie] Thiếu socket " + socket, this); return null; }
            var go = Instantiate(prefab, parent);
            var g = grip ?? new GripOffset();
            go.transform.localPosition = g.position;
            go.transform.localRotation = Quaternion.Euler(g.euler);
            go.transform.localScale = Vector3.Scale(g.scale, Vector3.one * scale);
            return go;
        }

        public void Unequip()
        {
            if (mainInstance != null) Destroy(mainInstance);
            if (offInstance != null) Destroy(offInstance);
            mainInstance = offInstance = null;
            CurrentWeapon = null;
        }

        public Transform GetMuzzleOrTip()
        {
            if (mainInstance == null) return GetSocket(SocketId.RightHand);
            string n = CurrentWeapon != null && CurrentWeapon.blueprint != null ? CurrentWeapon.blueprint.muzzleChildName : "Muzzle";
            var t = FindDeep(mainInstance.transform, n);
            return t != null ? t : mainInstance.transform;
        }

        static Transform FindDeep(Transform root, string name)
        {
            if (root.name == name) return root;
            for (int i = 0; i < root.childCount; i++) { var r = FindDeep(root.GetChild(i), name); if (r != null) return r; }
            return null;
        }

        // ---------- điều khiển animation ----------
        public void SetMoveSpeed(float speed) { if (animator) animator.SetFloat(pSpeed, speed); }
        public void SetStrafe(float v) { if (animator) animator.SetFloat(pStrafe, v); }
        public void SetGrounded(bool g) { if (animator) animator.SetBool(pGrounded, g); }
        public void SetBreathingIdle(bool on) { if (animator) animator.SetBool(pBreathing, on); }
        public void SetNeutralIdle(bool on) { if (animator) animator.SetBool(pNeutral, on); }

        /// <summary>Phát bất kỳ slot nào: "Attack_03", "Skill_Ultimate", "React_Block", "End_Death_Front", "Move_Jump"...</summary>
        public void Play(string slot) { if (animator) animator.SetTrigger(slot); }
        public void Attack(int index1to8) { Play("Attack_" + index1to8.ToString("00")); }
        public void Skill(string skillSuffix) { Play("Skill_" + skillSuffix); }
        public void React(string reactSuffix) { Play("React_" + reactSuffix); }
        public void Die(string deathSuffix = "Front") { Play("End_Death_" + deathSuffix); }
        public void StopChanneling() { if (animator) animator.SetTrigger(pStopChannel); }
        public void Revive() { if (animator) animator.SetTrigger(pRevive); }

        // ---------- AnimationEvent ----------
        internal void HandleImpact(string clipName)
        {
            string slot = SyntheticReverieSlots.ToSlot(clipName);
            var skin = CurrentWeapon;
            if (skin != null && slot != null)
            {
                var v = skin.FindVfx(slot);
                if (v != null && v.prefab != null)
                {
                    Transform at = v.atMuzzleOrTip ? GetMuzzleOrTip() : transform;
                    var fx = Instantiate(v.prefab, at.position, at.rotation);
                    if (v.lifetime > 0f) Destroy(fx, v.lifetime);
                }
            }
            if (ImpactEvent != null) ImpactEvent(slot, clipName);
        }
    }
}
