using System.Collections.Generic;
using UnityEngine;

public interface IGridLayoutStrategy
{
    void ApplyLayout(Transform parent, IReadOnlyList<Transform> children);
}
