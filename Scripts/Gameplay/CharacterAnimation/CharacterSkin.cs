using System;
using System.Collections.Generic;
using UnityEngine;

// RIENG cho tung nhan vat
public class CharacterSkin : ScriptableObject
{
    [Serializable]
    public class Clip
    {
        public CharacterAction action;
        public Sprite[] frames;
        [Range(0f, 1f)] public float impactTime = 0.5f; // thoi diem don danh trung (0 = dau, 1 = cuoi)
    }

    public List<Clip> clips = new List<Clip>();

    public Clip Get(CharacterAction action)
    {
        return clips.Find(c => c.action == action);
    }
}
