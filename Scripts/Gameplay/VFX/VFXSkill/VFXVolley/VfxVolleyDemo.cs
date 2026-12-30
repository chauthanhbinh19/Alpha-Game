// VfxVolleyDemo.cs - Space = bắn, mũi tên trái/phải = đổi theme, lên/xuống = thêm/bớt đạn.
using UnityEngine;
using GameVfx;

[RequireComponent(typeof(VfxSystem))]
public class VfxVolleyDemo : MonoBehaviour
{
    [Range(1, 100)] public int bullets = 24;
    [Range(0.02f, 0.2f)] public float interval = 0.06f;
    public VfxThemeId theme = VfxThemeId.Lightning;
    public Vector2Int targetCell = new Vector2Int(6, 0);
    public float pause = 1f;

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
        if (Input.GetKeyDown(KeyCode.UpArrow)) { bullets = Mathf.Min(100, bullets + 6); fire = true; }
        if (Input.GetKeyDown(KeyCode.DownArrow)) { bullets = Mathf.Max(1, bullets - 6); fire = true; }

        if (!fire && Time.time < next) return;
        next = Time.time + bullets * interval + pause;
        VfxSystem.Instance.origin = transform.position; // ô (0,0) là người bắn
        VfxVolley.Fire(Vector2Int.zero, targetCell, theme, bullets, interval);
    }
}
