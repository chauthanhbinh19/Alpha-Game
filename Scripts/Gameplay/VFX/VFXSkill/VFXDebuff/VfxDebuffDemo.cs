// VfxDebuffDemo.cs - debuff tại vị trí GameObject này.
// Space = bật / tắt, S = đổi hình, mũi tên trái/phải = đổi theme.
using UnityEngine;
using GameVfx;

[RequireComponent(typeof(VfxSystem))]
public class VfxDebuffDemo : MonoBehaviour
{
    public AuraShape shape = AuraShape.Hexagon;
    public VfxThemeId theme = VfxThemeId.Curse;
    [Range(0, 3)] public int range;

    private VfxDebuff current;

    private void Start() => Show();

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (current != null) { current.Close(); current = null; }
            else Show();
        }
        if (Input.GetKeyDown(KeyCode.S)) { shape = (AuraShape)(((int)shape + 1) % 3); Show(); }

        int step = Input.GetKeyDown(KeyCode.RightArrow) ? 1 : Input.GetKeyDown(KeyCode.LeftArrow) ? -1 : 0;
        if (step != 0)
        {
            theme = (VfxThemeId)(((int)theme + step + VfxConstants.Count) % VfxConstants.Count);
            Debug.Log($"[VFX] theme: {theme}");
            Show();
        }
    }

    private void Show()
    {
        if (current != null) current.Close();
        var vfx = VfxSystem.Instance;
        vfx.origin = transform.position;
        current = vfx.Play<VfxDebuff>(Vector2Int.zero, theme, range);
        current.Shape = shape;
        current.Duration = 0f;
    }

    private void OnDrawGizmos()
    {
        var vfx = GetComponent<VfxSystem>();
        if (vfx == null) return;
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, vfx.cellSize * (range + 0.5f));
    }
}
