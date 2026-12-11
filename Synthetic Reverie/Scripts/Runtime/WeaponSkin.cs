using UnityEngine;

namespace SyntheticReverie
{
    /// <summary>
    /// SKIN VŨ KHÍ = model + hiệu ứng cụ thể, gắn vào 1 WeaponBlueprint.
    /// Thêm skin mới: Create > SyntheticReverie > Weapon Skin, chọn blueprint, kéo prefab vào là xong.
    /// </summary>
    [CreateAssetMenu(menuName = "SyntheticReverie/Weapon Skin", fileName = "WeaponSkin_New")]
    public class WeaponSkin : ScriptableObject
    {
        public string skinId;
        public string displayName;
        public Sprite icon;
        public int rarity;

        [Header("Loại vũ khí (blueprint)")]
        public WeaponBlueprint blueprint;

        [Header("Model")]
        public GameObject mainModel;
        [Tooltip("Chỉ cần với song kiếm, vuốt, sách + pháp trượng...")]
        public GameObject offModel;

        [Header("Chỉnh riêng cách cầm (tuỳ chọn, mặc định dùng của blueprint)")]
        public bool overrideGrip;
        public GripOffset mainGripOverride = new GripOffset();
        public GripOffset offGripOverride = new GripOffset();

        [Header("Animation riêng cho skin (tuỳ chọn)")]
        public AnimatorOverrideController animationOverride;

        [Header("Hiệu ứng theo slot (Attack_01, Skill_Ultimate...)")]
        public SlotVfx[] vfx;

        public AnimatorOverrideController ResolveAnimationSet()
        {
            if (animationOverride != null) return animationOverride;
            return blueprint != null ? blueprint.animationSet : null;
        }

        public GripOffset ResolveMainGrip()
        {
            return overrideGrip ? mainGripOverride : (blueprint != null ? blueprint.mainGrip : null);
        }

        public GripOffset ResolveOffGrip()
        {
            return overrideGrip ? offGripOverride : (blueprint != null ? blueprint.offGrip : null);
        }

        public SlotVfx FindVfx(string slot)
        {
            if (vfx == null) return null;
            foreach (var v in vfx) if (v != null && v.slot == slot) return v;
            return null;
        }
    }
}
