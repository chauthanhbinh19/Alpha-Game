// VfxBloodBoilDemo.cs - Space = bật/tắt, mũi tên trái/phải = đổi theme.
using UnityEngine;
using GameVfx;

[RequireComponent(typeof(VfxSystem))]
public class VfxBloodBoilDemo : MonoBehaviour
{
    public VfxThemeId theme = VfxThemeId.RedLightning;
    public Transform target; // để trống sẽ tạo hình nộm

    private VfxBloodBoil current;

    private void Start()
    {
        VfxSystem.Instance.origin = transform.position;
        if (target == null)
        {
            float cell = VfxSystem.Instance.cellSize;
            var dummy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            dummy.transform.position = transform.position + Vector3.up * cell * 0.5f;
            dummy.transform.localScale = Vector3.one * cell * 0.5f;
            target = dummy.transform;
        }
        Show();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (current != null) { current.Close(); current = null; }
            else Show();
        }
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
        current = vfx.Play<VfxBloodBoil>(vfx.WorldToCell(target.position), theme);
        current.Target = target;
        current.Duration = 0f;
    }
}
