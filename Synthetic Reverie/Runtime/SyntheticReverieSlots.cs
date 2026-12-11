using System;
using System.Collections.Generic;

namespace SyntheticReverie
{
    /// <summary>
    /// Quy ước đặt tên clip:  [Vũ khí]_[Nhóm]_[Tên]   ví dụ  Sword_Attack_01_HorizontalSlash
    /// "Slot" = phần sau tên vũ khí, riêng Attack chỉ lấy "Attack_NN".
    /// Controller gốc chứa các slot này; mỗi vũ khí là 1 AnimatorOverrideController đổi clip theo slot.
    /// </summary>
    public static class SyntheticReverieSlots
    {
        public const string BaseClipPrefix = "Base";

        public static readonly string[] Idle = { "Idle_Neutral", "Idle_Combat", "Idle_Showcase", "Idle_Breathing" };
        public static readonly string[] Move = {
            "Move_Walk","Move_Run","Move_Sprint","Move_Strafe_Left","Move_Strafe_Right","Move_Turn_Left","Move_Turn_Right",
            "Move_Dash","Move_Backstep","Move_Jump","Move_Landing","Move_Stop" };
        public static readonly string[] Attack = {
            "Attack_01","Attack_02","Attack_03","Attack_04","Attack_05","Attack_06","Attack_07","Attack_08" };
        public static readonly string[] Skill = {
            "Skill_Cast","Skill_Channeling","Skill_AoECast","Skill_Dash","Skill_Ultimate","Skill_Buff_Debuff",
            "Skill_Transformation","Skill_ProjectileCast","Skill_Summon","Skill_Teleport" };
        public static readonly string[] React = {
            "React_Block","React_Parry","React_Dodge","React_Evade","React_Hit_Front","React_Hit_Back","React_Hit_Left",
            "React_Hit_Right","React_Stagger","React_Knockback","React_Knockdown","React_GetUp" };
        public static readonly string[] End = {
            "End_Death_Front","End_Death_Back","End_Death_Left","End_Death_Right","End_Death_Explosion","End_Dissolve",
            "End_Victory_Pose","End_Victory_Celebration","End_Defeat_Pose" };

        public static IEnumerable<string> All()
        {
            foreach (var g in new[] { Idle, Move, Attack, Skill, React, End })
                foreach (var s in g) yield return s;
        }

        /// <summary>"Sword_Attack_01_HorizontalSlash" -> "Attack_01";  "Katana_Skill_Cast" -> "Skill_Cast"</summary>
        public static string ToSlot(string clipName)
        {
            if (string.IsNullOrEmpty(clipName)) return null;
            int first = clipName.IndexOf('_');
            if (first < 0) return null;
            string rest = clipName.Substring(first + 1);
            if (rest.StartsWith("Attack_"))
            {
                var p = rest.Split('_');
                if (p.Length >= 2) return p[0] + "_" + p[1];
            }
            return rest;
        }

        /// <summary>"Sword_Attack_01_HorizontalSlash" -> "Sword"</summary>
        public static string ToWeaponId(string clipName)
        {
            if (string.IsNullOrEmpty(clipName)) return null;
            int first = clipName.IndexOf('_');
            return first < 0 ? null : clipName.Substring(0, first);
        }

        public static string BaseClipName(string slot) { return BaseClipPrefix + "_" + slot; }
    }
}
