// VfxKunaiDemo.cs - ném từ vị trí GameObject này đến ô đích.
// Space = ném, mũi tên trái/phải = đổi theme, phím 1/2 = một / ba kunai.
using UnityEngine;
using GameVfx;

[RequireComponent(typeof(VfxSystem))]
public class VfxKunaiDemo : MonoBehaviour
{
    public VfxThemeId theme = VfxThemeId.Lightning;
    public bool fan;
    [Tooltip("Không bắt buộc: model của bạn, mũi hướng +Z, dài 1 đơn vị")] public GameObject kunaiModel;
    [Tooltip("Ô đích tính từ object này")] public Vector2Int targetCell = new Vector2Int(3, 3);
    [Tooltip("Nếu gán, kunai bay đến object này")] public Transform target;
    public float loopEvery = 2f;

    private float next;

    private void Update()
    {
        bool fire = Input.GetKeyDown(KeyCode.Space);

        int step = Input.GetKeyDown(KeyCode.RightArrow) ? 1 : Input.GetKeyDown(KeyCode.LeftArrow) ? -1 : 0;
        if (step != 0)
        {
            theme = (VfxThemeId)(((int)theme + step + VfxConstants.Count) % VfxConstants.Count);
            Debug.Log($"[VFX] theme: {theme}");
            fire = true;
        }
        if (Input.GetKeyDown(KeyCode.Alpha1)) { fan = false; fire = true; }
        if (Input.GetKeyDown(KeyCode.Alpha2)) { fan = true; fire = true; }

        if (!fire && Time.unscaledTime < next) return;
        next = Time.unscaledTime + loopEvery;

        var vfx = VfxSystem.Instance;
        vfx.origin = transform.position; // ô (0,0) là người ném
        Vector2Int cell = target != null ? vfx.WorldToCell(target.position) : targetCell;
        VfxKunai.CustomModel = kunaiModel;

        if (fan) vfx.Play<VfxKunaiFan>(cell, theme, from: Vector2Int.zero);
        else vfx.Play<VfxKunai>(cell, theme, from: Vector2Int.zero);
    }
}
