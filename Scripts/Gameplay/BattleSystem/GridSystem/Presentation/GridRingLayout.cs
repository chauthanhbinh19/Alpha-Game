// GridRingLayout.cs
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class GridRingLayout : MonoBehaviour
{
    public float Spacing = 3f;
    private readonly List<Transform> _children = new List<Transform>();

    private void Update() => Rebuild();
    private void OnTransformChildrenChanged() => Rebuild();
    private void OnValidate() => Rebuild();

    private void Rebuild()
    {
        _children.Clear();
        foreach (Transform child in transform)
            if (child.gameObject.activeSelf) _children.Add(child);

        for (int i = 0; i < _children.Count; i++)
        {
            Vector2Int pos = RingCoordinateCalculator.GetPosition(i);
            _children[i].localPosition = new Vector3(pos.x * Spacing, 0f, pos.y * Spacing);
        }
    }
}

public static class RingCoordinateCalculator
{
    public static Vector2Int GetPosition(int index)
    {
        if (index == 0) return Vector2Int.zero;

        int layer = 1;
        int count = 1;
        while (true)
        {
            int ringCount = layer * 8;
            if (index < count + ringCount)
            {
                int offset = index - count;
                int side = offset / (layer * 2);
                int pos = offset % (layer * 2);
                return side switch
                {
                    0 => new Vector2Int(-layer + pos, -layer),
                    1 => new Vector2Int(layer, -layer + pos),
                    2 => new Vector2Int(layer - pos, layer),
                    _ => new Vector2Int(-layer, layer - pos)
                };
            }
            count += ringCount;
            layer++;
        }
    }
}
