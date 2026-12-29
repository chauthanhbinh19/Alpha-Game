// VfxDomeDemo.cs - nổ ngay tại vị trí của GameObject này. Không đụng vào camera.
// Kéo object trong Scene đến đâu thì nổ ở đó. Space = nổ ngay, mũi tên trái/phải = đổi theme.
using UnityEngine;
using GameVfx;

[RequireComponent(typeof(VfxSystem))]
public class VfxDomeDemo : MonoBehaviour
{
    public VfxThemeId theme = VfxThemeId.Inferno;
    [Range(0, 3)] public int range = 1;
    public float loopEvery = 2.5f;
    [Tooltip("Khối đánh dấu vị trí nổ, tắt đi khi đã thấy hiệu ứng")] public bool showMarker = true;

    private float next;

    private void Start()
    {
        if (!showMarker) return;
        var marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
        marker.name = "VFX_Marker";
        Destroy(marker.GetComponent<Collider>());
        marker.transform.position = transform.position;
        marker.transform.localScale = Vector3.one * VfxSystem.Instance.cellSize * 0.5f;
    }

    private void Update()
    {
        int step = Input.GetKeyDown(KeyCode.RightArrow) ? 1 : Input.GetKeyDown(KeyCode.LeftArrow) ? -1 : 0;
        if (step != 0)
        {
            theme = (VfxThemeId)(((int)theme + step + VfxConstants.Count) % VfxConstants.Count);
            next = 0; // nổ ngay với theme mới
        }

        if (Time.unscaledTime >= next || Input.GetKeyDown(KeyCode.Space))
        {
            next = Time.unscaledTime + loopEvery;
            Explode();
        }
    }

    private void Explode()
    {
        var vfx = VfxSystem.Instance;
        vfx.origin = transform.position; // ô (0,0) chính là object này

        Shader shader = Shader.Find("GameVfx/Dome");
        Camera cam = Camera.main;
        string view = cam != null ? cam.WorldToViewportPoint(transform.position).ToString("F2") : "không có Main Camera";
        Debug.Log($"[VFX] {theme} nổ tại {transform.position} | trên màn hình {view} | " +
                  $"shader: {(shader == null ? "KHÔNG TÌM THẤY" : shader.isSupported ? "OK" : "LỖI")} | " +
                  $"timeScale {Time.timeScale} | số VfxSystem {FindObjectsOfType<VfxSystem>().Length}");

        vfx.Play<GridDomeExplosion>(Vector2Int.zero, theme, range, CellShape.Circle);
    }

    private void OnDrawGizmos() // thấy vùng nổ trong Scene kể cả khi chưa Play
    {
        var vfx = GetComponent<VfxSystem>();
        if (vfx == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, vfx.cellSize * (range + 0.5f));
    }
}