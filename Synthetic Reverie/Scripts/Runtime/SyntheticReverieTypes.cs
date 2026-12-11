using System;
using UnityEngine;

namespace SyntheticReverie
{
    public enum WeaponCategory { Melee, Ranged, Magic, Unarmed }

    public enum GripType
    {
        OneHanded, TwoHanded, DualWield, Unarmed, ShieldOnly,
        Bow, TwoHandedRanged, OffHandBook, TwoHandedFloating
    }

    /// <summary>Điểm gắn trên nhân vật (tự tạo từ xương Humanoid).</summary>
    public enum SocketId { RightHand, LeftHand, Back, HipRight, HipLeft, Spine, Head }

    /// <summary>Độ lệch gắn vũ khí vào tay. Áp dụng cho MỌI skin cùng loại vũ khí.</summary>
    [Serializable]
    public class GripOffset
    {
        public Vector3 position = Vector3.zero;
        public Vector3 euler = Vector3.zero;
        public Vector3 scale = Vector3.one;
    }

    /// <summary>Hiệu ứng gắn theo slot animation (ví dụ "Attack_03", "Skill_Ultimate").
    /// Hai skin dùng cùng animation nhưng VFX khác nhau.</summary>
    [Serializable]
    public class SlotVfx
    {
        public string slot;
        public GameObject prefab;
        public bool atMuzzleOrTip = true;
        public float lifetime = 3f;
    }

    [Serializable]
    public class SocketOffset
    {
        public SocketId socket;
        public Vector3 position;
        public Vector3 euler;
    }
}
