// VfxConstellationDemo.cs - bắn 3 viên xoè quạt. Space = bắn, mũi tên trái/phải = đổi theme.
using UnityEngine;
using GameVfx;

[RequireComponent(typeof(VfxSystem))]
public class VfxConstellationDemo : MonoBehaviour
{
    public VfxThemeId theme = VfxThemeId.Starlight;
    public Vector2Int targetCell = new Vector2Int(6, 0);
    public float loopEvery = 1.8f;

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
        if (!fire && Time.time < next) return;
        next = Time.time + loopEvery;
        VfxSystem.Instance.origin = transform.position; // ô (0,0) là người bắn
        for (int i = -1; i <= 1; i++)
            VfxSystem.Instance.Play<VfxConstellation>(targetCell + new Vector2Int(0, i * 2), theme, from: Vector2Int.zero);
    }
}
