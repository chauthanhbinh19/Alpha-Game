using UnityEngine;

namespace SyntheticReverie
{
    /// <summary>
    /// BLUEPRINT NHÂN VẬT = khung chung cho nhiều skin nhân vật Humanoid:
    /// controller gốc, vũ khí được phép dùng, độ lệch socket, tỉ lệ.
    /// </summary>
    [CreateAssetMenu(menuName = "SyntheticReverie/Character Blueprint", fileName = "CharacterBlueprint_New")]
    public class CharacterBlueprint : ScriptableObject
    {
        public string characterId;
        public string displayName;

        [Tooltip("Controller gốc SyntheticReverie_Humanoid_Base (có đủ state & parameter).")]
        public RuntimeAnimatorController baseController;

        [Tooltip("Để trống = dùng được mọi vũ khí")]
        public WeaponBlueprint[] allowedWeapons;

        [Header("Tỉ lệ & vị trí")]
        public float modelScale = 1f;
        public Vector3 modelOffset = Vector3.zero;
        public float weaponScale = 1f;

        [Header("Chỉnh socket riêng cho nhân vật này (tuỳ chọn)")]
        public SocketOffset[] socketOffsets;

        public bool CanUse(WeaponBlueprint w)
        {
            if (w == null) return false;
            if (allowedWeapons == null || allowedWeapons.Length == 0) return true;
            foreach (var a in allowedWeapons) if (a == w) return true;
            return false;
        }

        public SocketOffset FindSocketOffset(SocketId id)
        {
            if (socketOffsets == null) return null;
            foreach (var s in socketOffsets) if (s != null && s.socket == id) return s;
            return null;
        }
    }
}
