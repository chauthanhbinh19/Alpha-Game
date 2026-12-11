using UnityEngine;

namespace SyntheticReverie
{
    /// <summary>
    /// BLUEPRINT VŨ KHÍ = định nghĩa LOẠI vũ khí (Sword, Katana, Bow...) — không chứa model.
    /// Chứa: bộ animation, cách cầm, socket, anchor. Skin (WeaponSkin) chỉ cần trỏ vào blueprint
    /// là dùng được toàn bộ animation + cách cầm, không phải làm lại.
    /// </summary>
    [CreateAssetMenu(menuName = "SyntheticReverie/Weapon Blueprint", fileName = "WeaponBlueprint_New")]
    public class WeaponBlueprint : ScriptableObject
    {
        [Header("Định danh (weaponId = tiền tố tên clip, ví dụ Sword)")]
        public string weaponId;
        public string displayNameEN;
        public string displayNameVI;
        public WeaponCategory category;
        public GripType grip;

        [Header("Socket gắn vũ khí")]
        public SocketId mainHandSocket = SocketId.RightHand;
        public SocketId offHandSocket = SocketId.LeftHand;
        public bool usesOffHandModel;
        public SocketId sheathSocket = SocketId.Back;

        [Header("Căn chỉnh cách cầm (áp cho MỌI skin của loại này)")]
        public GripOffset mainGrip = new GripOffset();
        public GripOffset offGrip = new GripOffset();

        [Header("Animation")]
        public AnimatorOverrideController animationSet;
        public float animationSpeed = 1f;
        public int attackCount = 8;

        [Header("Gameplay")]
        [Tooltip("Tên child trong model dùng làm đầu nòng/mũi vũ khí (spawn VFX/đạn). Mặc định: Muzzle")]
        public string muzzleChildName = "Muzzle";
        public float baseRange = 1.5f;

        public AnimatorOverrideController GetAnimationSet() { return animationSet; }
    }
}
