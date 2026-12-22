// Grid3DLayout.cs
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class Grid3DLayout : MonoBehaviour
{
    public int Columns = 12;
    public float SpacingX = 1f;
    public float SpacingZ = 1f;
    public bool Center = true;

    private readonly List<Transform> _children = new List<Transform>();

    private void Update() => Rebuild();
    private void OnTransformChildrenChanged() => Rebuild();
    private void OnValidate() => Rebuild();

    private void Rebuild()
    {
        _children.Clear();
        foreach (Transform child in transform)
            if (child.gameObject.activeSelf) _children.Add(child);

        int count = _children.Count;
        if (count == 0 || Columns <= 0) return;

        int rows = Mathf.CeilToInt((float)count / Columns);
        float offsetX = Center ? (Columns - 1) * SpacingX / 2f : 0f;
        float offsetZ = Center ? (rows - 1) * SpacingZ / 2f : 0f;

        for (int i = 0; i < count; i++)
        {
            int row = i / Columns;
            int col = i % Columns;
            _children[i].localPosition = new Vector3(col * SpacingX - offsetX, 0f, -row * SpacingZ + offsetZ);
        }
    }
}
