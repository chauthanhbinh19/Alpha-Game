using UnityEngine;

public class DamagePopupSpawner
{
    public void Spawn(CardBase target, GridCell cell, Transform fallbackParent, double amount, DamageTextType type, bool healing, float factor)
    {
        if (target == null || amount == 0) return;

        GameObject prefab = UIManager.Instance?.Get("FlyTextPrefab");
        if (prefab == null)
        {
            Debug.LogWarning("[DamagePopupSpawner] FlyTextPrefab not found.");
            return;
        }

        Transform parent = cell != null
            ? (cell.DamagePopupAnchor != null ? cell.DamagePopupAnchor : cell.transform)
            : fallbackParent;

        GameObject obj = Object.Instantiate(prefab, parent);
        if (obj.TryGetComponent(out FlyDamageText popup))
            popup.Init(amount, type, healing, factor);
        else
            Debug.LogWarning("[DamagePopupSpawner] FlyTextPrefab missing FlyDamageText.");
    }
}
