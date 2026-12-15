using System;
using System.Collections.Generic;
using UnityEngine;

// DUNG CHUNG cho moi nhan vat: moi hanh dong keo dai bao lau, co lap khong
[CreateAssetMenu(menuName = "Character/Animation Timings")]
public class AnimationTimings : ScriptableObject
{
    [Serializable]
    public class Timing
    {
        public CharacterAction action;
        public float duration = 1f;
        public bool loop;
    }

    public List<Timing> timings = new List<Timing>
    {
        New(CharacterAction.Idle, 2.0f, true),
        New(CharacterAction.Walk, 1.2f, true),
        New(CharacterAction.Run, 0.7f, true),
        New(CharacterAction.Dash, 0.5f),
        New(CharacterAction.Jump, 1.0f),
        New(CharacterAction.Parry, 0.8f),
        New(CharacterAction.Hit, 0.6f),
        New(CharacterAction.Knockback, 1.8f),
        New(CharacterAction.Defeat, 2.5f),
        New(CharacterAction.PhysicalBasicAttack, 0.9f),
        New(CharacterAction.PhysicalSkillAttack, 1.8f),
        New(CharacterAction.MagicalBasicAttack, 1.3f),
        New(CharacterAction.MagicalSkillAttack, 2.2f),
    };

    static Timing New(CharacterAction a, float d, bool loop = false)
    {
        return new Timing { action = a, duration = d, loop = loop };
    }

    public Timing Get(CharacterAction action)
    {
        return timings.Find(t => t.action == action);
    }
}
