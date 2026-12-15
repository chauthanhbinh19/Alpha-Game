// Chuot phai vao thu muc sprite da cat > "Build Character Skin"
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class BuildCharacterSkin
{
    [MenuItem("Assets/Build Character Skin")]
    static void Run()
    {
        string folder = AssetDatabase.GetAssetPath(Selection.activeObject);
        if (!AssetDatabase.IsValidFolder(folder)) { Debug.LogError("Hay chon thu muc sprite."); return; }

        string skinPath = folder + "_Skin.asset";
        var skin = AssetDatabase.LoadAssetAtPath<CharacterSkin>(skinPath);
        if (skin == null)
        {
            skin = ScriptableObject.CreateInstance<CharacterSkin>();
            AssetDatabase.CreateAsset(skin, skinPath);
        }

        foreach (CharacterAction action in Enum.GetValues(typeof(CharacterAction)))
        {
            Sprite[] frames = AssetDatabase.FindAssets("t:Texture2D", new[] { folder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => System.IO.Path.GetFileNameWithoutExtension(p).Replace("_", "") == action.ToString())
                .SelectMany(p => AssetDatabase.LoadAllAssetsAtPath(p).OfType<Sprite>())
                .OrderBy(s => s.name, StringComparer.Ordinal)
                .ToArray();

            if (frames.Length == 0) { Debug.LogWarning($"Thieu sprite cho {action}"); continue; }

            var clip = skin.Get(action);
            if (clip == null)
            {
                clip = new CharacterSkin.Clip { action = action };
                skin.clips.Add(clip);
            }
            clip.frames = frames; // giu nguyen impactTime da chinh tay
        }

        EditorUtility.SetDirty(skin);
        AssetDatabase.SaveAssets();
        Debug.Log($"Da tao {skinPath}: {skin.clips.Count} hanh dong.");
    }
}
