#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class IceSummonVFXMenu
{
    const string PrefabPath = "Assets/IceSummonVFX/Prefabs/IceSummon.prefab";

    [MenuItem("Tools/Ice Summon VFX/Add To Scene")]
    static void AddToScene()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        GameObject go = prefab != null
            ? (GameObject)PrefabUtility.InstantiatePrefab(prefab)
            : new GameObject("IceSummon", typeof(IceSummonVFX));
        Undo.RegisterCreatedObjectUndo(go, "Add Ice Summon VFX");
        Selection.activeGameObject = go;
    }

    [MenuItem("Tools/Ice Summon VFX/Recreate Prefab")]
    static void RecreatePrefab()
    {
        if (!AssetDatabase.IsValidFolder("Assets/IceSummonVFX/Prefabs"))
        {
            if (!AssetDatabase.IsValidFolder("Assets/IceSummonVFX"))
                AssetDatabase.CreateFolder("Assets", "IceSummonVFX");
            AssetDatabase.CreateFolder("Assets/IceSummonVFX", "Prefabs");
        }
        var go = new GameObject("IceSummon", typeof(IceSummonVFX));
        PrefabUtility.SaveAsPrefabAsset(go, PrefabPath);
        Object.DestroyImmediate(go);
        AssetDatabase.Refresh();
        EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath));
        Debug.Log("[IceSummonVFX] Prefab saved to " + PrefabPath);
    }
}

[CustomEditor(typeof(IceSummonVFX))]
public class IceSummonVFXEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.Space();
        using (new EditorGUI.DisabledScope(!Application.isPlaying))
        {
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Play")) ((IceSummonVFX)target).Play();
            if (GUILayout.Button("Stop")) ((IceSummonVFX)target).Stop();
            EditorGUILayout.EndHorizontal();
        }
        if (!Application.isPlaying)
            EditorGUILayout.HelpBox("The effect is built at runtime. Press Play to preview. It travels along the blue (+Z) arrow.", MessageType.Info);
    }
}
#endif
