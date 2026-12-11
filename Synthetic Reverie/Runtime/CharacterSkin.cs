using UnityEngine;

namespace SyntheticReverie
{
    /// <summary>SKIN NHÂN VẬT = model Humanoid cụ thể gắn vào 1 CharacterBlueprint.</summary>
    [CreateAssetMenu(menuName = "SyntheticReverie/Character Skin", fileName = "CharacterSkin_New")]
    public class CharacterSkin : ScriptableObject
    {
        public string skinId;
        public string displayName;
        public Sprite icon;
        public CharacterBlueprint blueprint;

        [Tooltip("Prefab model có Animator + Avatar kiểu Humanoid.")]
        public GameObject modelPrefab;
    }
}
