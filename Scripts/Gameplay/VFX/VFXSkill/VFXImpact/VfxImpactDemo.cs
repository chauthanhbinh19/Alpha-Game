// VfxImpactDemo.cs - đánh vào "target" (để trống sẽ tạo hình nộm tại object này).
// Space = đánh, phím 1/2 = thường/chém, mũi tên trái/phải = đổi theme, lên/xuống = đổi hệ.
using UnityEngine;
using GameVfx;

[RequireComponent(typeof(VfxSystem))]
public class VfxImpactDemo : MonoBehaviour
{
    public enum Kind { Normal, Slash }
    public Kind kind = Kind.Slash;
    public VfxThemeId theme = VfxThemeId.Fire;
    public Transform target;
    public float loopEvery = 1.2f;

    private float next;

    private void Start()
    {
        VfxSystem.Instance.origin = transform.position;
        if (target != null) return;
        float cell = VfxSystem.Instance.cellSize;
        var dummy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        dummy.name = "VFX_Dummy";
        dummy.transform.position = transform.position + Vector3.up * cell * 0.5f;
        dummy.transform.localScale = Vector3.one * cell * 0.5f;
        target = dummy.transform;
    }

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
        int jump = Input.GetKeyDown(KeyCode.UpArrow) ? 10 : Input.GetKeyDown(KeyCode.DownArrow) ? -10 : 0;
        if (jump != 0)
        {
            theme = (VfxThemeId)(((int)theme + jump + VfxConstants.Count) % VfxConstants.Count);
            Debug.Log($"[VFX] theme: {theme}");
            fire = true;
        }
        for (int i = 0; i <= 1; i++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) { kind = (Kind)i; fire = true; }

        if (!fire && Time.unscaledTime < next) return;
        next = Time.unscaledTime + loopEvery;

        Vector3 attacker = target.position - Vector3.right * VfxSystem.Instance.cellSize * 2f;
        if (kind == Kind.Normal) VfxImpact.On<VfxImpact>(target, theme, attacker);
        else VfxImpact.On<VfxImpactSlash>(target, theme, attacker);
    }
}
