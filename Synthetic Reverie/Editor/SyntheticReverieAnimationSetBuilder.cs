#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace SyntheticReverie.EditorTools
{
    /// <summary>
    /// Menu: SyntheticReverie > Animation
    ///  - Build / Update All Override Controllers : quét Assets/SyntheticReverie/Animations/Humanoid/*, ghép clip vào slot theo tên.
    ///  - Validate Weapon Clip Sets : báo weapon nào thiếu slot.
    ///  - Link Override Controllers To Blueprints : gán animationSet vào WeaponBlueprint tương ứng.
    ///
    /// THÊM VŨ KHÍ MỚI: tạo thư mục Assets/SyntheticReverie/Animations/Humanoid/[WeaponId]/ , đặt clip tên [WeaponId]_[Slot]...
    /// rồi chạy "Build / Update All Override Controllers".
    /// </summary>
    public static class SyntheticReverieAnimationSetBuilder
    {
        public const string Root = "Assets/Synthetic Reverie";
        public const string ClipRoot = Root + "/Animations/Humanoid";
        public const string BaseClipFolder = ClipRoot + "/_Base";
        public const string BaseControllerPath = Root + "/Controllers/SyntheticReverie_Humanoid_Base.controller";
        public const string OverrideFolder = Root + "/Controllers/Weapons";

        [MenuItem("Synthetic Reverie/Animation/Build or Update All Override Controllers")]
        public static void BuildAll()
        {
            var baseCtrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(BaseControllerPath);
            if (baseCtrl == null) { Debug.LogError("[SyntheticReverie] Không thấy " + BaseControllerPath); return; }
            Directory.CreateDirectory(OverrideFolder);

            var baseClips = LoadBaseClips();
            int count = 0;
            foreach (var dir in AssetDatabase.GetSubFolders(ClipRoot))
            {
                string weaponId = Path.GetFileName(dir);
                if (weaponId.StartsWith("_")) continue;
                BuildOne(weaponId, dir, baseCtrl, baseClips);
                count++;
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[SyntheticReverie] Đã build/cập nhật " + count + " override controller.");
        }

        static Dictionary<string, AnimationClip> LoadBaseClips()
        {
            var d = new Dictionary<string, AnimationClip>();
            foreach (var g in AssetDatabase.FindAssets("t:AnimationClip", new[] { BaseClipFolder }))
            {
                var c = AssetDatabase.LoadAssetAtPath<AnimationClip>(AssetDatabase.GUIDToAssetPath(g));
                if (c != null) d[c.name] = c;
            }
            return d;
        }

        static void BuildOne(string weaponId, string dir, RuntimeAnimatorController baseCtrl, Dictionary<string, AnimationClip> baseClips)
        {
            string path = OverrideFolder + "/" + weaponId + "_Override.overrideController";
            var oc = AssetDatabase.LoadAssetAtPath<AnimatorOverrideController>(path);
            if (oc == null)
            {
                oc = new AnimatorOverrideController(baseCtrl);
                AssetDatabase.CreateAsset(oc, path);
            }
            oc.runtimeAnimatorController = baseCtrl;

            var bySlot = new Dictionary<string, AnimationClip>();
            foreach (var g in AssetDatabase.FindAssets("t:AnimationClip", new[] { dir }))
            {
                var c = AssetDatabase.LoadAssetAtPath<AnimationClip>(AssetDatabase.GUIDToAssetPath(g));
                if (c == null) continue;
                if (SyntheticReverieSlots.ToWeaponId(c.name) != weaponId) continue;
                string slot = SyntheticReverieSlots.ToSlot(c.name);
                if (slot != null) bySlot[slot] = c;
            }

            var overrides = new List<KeyValuePair<AnimationClip, AnimationClip>>();
            oc.GetOverrides(overrides);
            for (int i = 0; i < overrides.Count; i++)
            {
                var original = overrides[i].Key;
                string slot = original.name.StartsWith(SyntheticReverieSlots.BaseClipPrefix + "_")
                    ? original.name.Substring(SyntheticReverieSlots.BaseClipPrefix.Length + 1) : original.name;
                AnimationClip repl;
                overrides[i] = new KeyValuePair<AnimationClip, AnimationClip>(original, bySlot.TryGetValue(slot, out repl) ? repl : null);
            }
            oc.ApplyOverrides(overrides);
            EditorUtility.SetDirty(oc);
        }

        [MenuItem("Synthetic Reverie/Animation/Link Override Controllers To Blueprints")]
        public static void LinkToBlueprints()
        {
            int n = 0;
            foreach (var g in AssetDatabase.FindAssets("t:WeaponBlueprint"))
            {
                var bp = AssetDatabase.LoadAssetAtPath<WeaponBlueprint>(AssetDatabase.GUIDToAssetPath(g));
                if (bp == null || string.IsNullOrEmpty(bp.weaponId)) continue;
                var oc = AssetDatabase.LoadAssetAtPath<AnimatorOverrideController>(OverrideFolder + "/" + bp.weaponId + "_Override.overrideController");
                if (oc == null) continue;
                bp.animationSet = oc; EditorUtility.SetDirty(bp); n++;
            }
            AssetDatabase.SaveAssets();
            Debug.Log("[SyntheticReverie] Đã liên kết " + n + " blueprint với override controller.");
        }

        [MenuItem("Synthetic Reverie/Animation/Validate Weapon Clip Sets")]
        public static void Validate()
        {
            var sb = new StringBuilder();
            int missingTotal = 0;
            foreach (var dir in AssetDatabase.GetSubFolders(ClipRoot))
            {
                string weaponId = Path.GetFileName(dir);
                if (weaponId.StartsWith("_")) continue;
                var have = new HashSet<string>();
                foreach (var g in AssetDatabase.FindAssets("t:AnimationClip", new[] { dir }))
                {
                    var c = AssetDatabase.LoadAssetAtPath<AnimationClip>(AssetDatabase.GUIDToAssetPath(g));
                    if (c != null && SyntheticReverieSlots.ToWeaponId(c.name) == weaponId) have.Add(SyntheticReverieSlots.ToSlot(c.name));
                }
                var missing = new List<string>();
                foreach (var s in SyntheticReverieSlots.All())
                    if (!have.Contains(s) && s != "Idle_Neutral" && !s.StartsWith("Skill_")) missing.Add(s);
                if (missing.Count > 0) { sb.AppendLine(weaponId + " thiếu: " + string.Join(", ", missing.ToArray())); missingTotal += missing.Count; }
            }
            if (missingTotal == 0) Debug.Log("[SyntheticReverie] Tất cả vũ khí đủ slot bắt buộc (Idle/Move/Attack/React/End).");
            else Debug.LogWarning("[SyntheticReverie] Slot còn thiếu:\n" + sb);
        }
    }
}
#endif
