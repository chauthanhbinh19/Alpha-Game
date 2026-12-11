#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace SyntheticReverie.EditorTools
{
    /// <summary>Chuột phải WeaponBlueprint > SyntheticReverie > Create Skin From This Blueprint.</summary>
    public static class SyntheticReverieCreateSkinMenu
    {
        [MenuItem("Assets/Synthetic Reverie/Create Weapon Skin From This Blueprint")]
        static void CreateSkin()
        {
            var bp = Selection.activeObject as WeaponBlueprint;
            if (bp == null) return;
            var skin = ScriptableObject.CreateInstance<WeaponSkin>();
            skin.blueprint = bp;
            skin.skinId = bp.weaponId + "_NewSkin";
            skin.displayName = bp.displayNameEN + " - New Skin";
            string folder = "Assets/Synthetic Reverie/Blueprints/Skins";
            if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets/Synthetic Reverie/Blueprints", "Skins");
            string path = AssetDatabase.GenerateUniqueAssetPath(folder + "/WeaponSkin_" + bp.weaponId + "_NewSkin.asset");
            AssetDatabase.CreateAsset(skin, path);
            AssetDatabase.SaveAssets();
            Selection.activeObject = skin;
        }

        [MenuItem("Assets/Synthetic Reverie/Create Weapon Skin From This Blueprint", true)]
        static bool Validate() { return Selection.activeObject is WeaponBlueprint; }

        [MenuItem("Assets/Synthetic Reverie/Create Character Skin From This Blueprint")]
        static void CreateCharSkin()
        {
            var bp = Selection.activeObject as CharacterBlueprint;
            if (bp == null) return;
            var skin = ScriptableObject.CreateInstance<CharacterSkin>();
            skin.blueprint = bp;
            skin.skinId = bp.characterId + "_NewSkin";
            skin.displayName = bp.displayName + " - New Skin";
            string folder = "Assets/Synthetic Reverie/Blueprints/Skins";
            if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets/Synthetic Reverie/Blueprints", "Skins");
            string path = AssetDatabase.GenerateUniqueAssetPath(folder + "/CharacterSkin_" + bp.characterId + "_NewSkin.asset");
            AssetDatabase.CreateAsset(skin, path);
            AssetDatabase.SaveAssets();
            Selection.activeObject = skin;
        }

        [MenuItem("Assets/Synthetic Reverie/Create Character Skin From This Blueprint", true)]
        static bool ValidateChar() { return Selection.activeObject is CharacterBlueprint; }
    }
}
#endif
