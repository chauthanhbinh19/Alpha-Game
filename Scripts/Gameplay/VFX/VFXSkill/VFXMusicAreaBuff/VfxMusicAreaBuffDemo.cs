// VfxMusicAreaBuffDemo.cs - Space = bật/tắt, mũi tên trái/phải = đổi theme. Chỉnh nốt trên Inspector.
using UnityEngine;
using GameVfx;

[RequireComponent(typeof(VfxSystem))]
public class VfxMusicAreaBuffDemo : MonoBehaviour
{
    public VfxThemeId theme = VfxThemeId.Holy;
    public MusicNote notes = MusicNote.All;              // loại nốt được hiện
    public MusicNote heroNote = MusicNote.TrebleClef;    // nốt lớn ở giữa
    public bool colorful = true;
    public Transform from;                               // đạn nhạc: nơi bắn

    private VfxMusicAreaBuff current;

    private void Start() => Show();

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
        if (current != null) { current.Notes = notes; current.HeroNote = heroNote; current.Colorful = colorful; }
    }

    private void Show()
    {
        if (current != null) current.Close();
        var vfx = VfxSystem.Instance;
        vfx.origin = transform.position;
        Vector2Int start = from != null ? vfx.WorldToCell(from.position) : new Vector2Int(-5, 0);
        current = vfx.Play<VfxMusicAreaBuff>(Vector2Int.zero, theme, from: start);
    }
}
