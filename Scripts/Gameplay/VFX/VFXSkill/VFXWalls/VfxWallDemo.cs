// Di chuyển, xoay, scale object hoặc đổi trong Inspector đều cập nhật ngay. Khi đang Play: Space = dựng/hạ, ← → = theme (VfxConstants), ↑ ↓ = hệ, Tab = dáng. Đổi Left/Right/Up/Down trong Inspector.
using UnityEngine;
using GameVfx;

[RequireComponent(typeof(VfxSystem))]
public class VfxWallDemo : MonoBehaviour
{
    public enum Dang { Paved, Brick, Ruin, Stairs, Fort, Blocks, Pyramid, Palisade, Altar, Graves, Pile, Ridge, Cairn, Boulder, Rubble, Slabs, Arch, Mushroom, Monolith, Henge, Pillars, Basalt, Spikes, Crown, Steps, Organ, Thorns, Claws, Obelisk, Honeycomb }
    public Dang shape = Dang.Paved;
    public WallElement element = WallElement.Fire;
    public VfxThemeId theme = VfxThemeId.Fire;
    [Min(0)] public int left = 2, right = 1, up = 0, down = 0;
    public bool filled = true;

    private VfxWall wall;
    private Vector4 arms;
    private (Dang, WallElement, bool) built;
    private VfxThemeId painted;

    private void Start() => Show();

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (wall != null) { wall.Close(); wall = null; }
            else Show();
        }
        int t = Input.GetKeyDown(KeyCode.RightArrow) ? 1 : Input.GetKeyDown(KeyCode.LeftArrow) ? -1 : 0;
        int e = Input.GetKeyDown(KeyCode.UpArrow) ? 1 : Input.GetKeyDown(KeyCode.DownArrow) ? -1 : 0;
        bool next = Input.GetKeyDown(KeyCode.Tab);
        if (t != 0 || e != 0 || next)
        {
            theme = (VfxThemeId)(((int)theme + t + VfxConstants.Count) % VfxConstants.Count);
            element = (WallElement)(((int)element + e + 20) % 20);
            if (next) shape = (Dang)(((int)shape + 1) % 30);
            Debug.Log($"[VFX] {shape} / {element} / {theme}");
        }
        if (wall != null && built != (shape, element, filled)) { wall.CloseNow(); Show(); }
        if (wall != null && painted != theme) { painted = theme; wall.SetTheme(theme); }
        var now = new Vector4(left, right, up, down);
        if (wall != null && now != arms) { arms = now; wall.SetArms(left, right, up, down); }
    }

    private void Show()
    {
        built = (shape, element, filled);
        painted = theme;
        arms = new Vector4(left, right, up, down);
        var c = Vector2Int.zero;
        switch (shape)
        {
            case Dang.Paved: wall = VfxWallPaved.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Brick: wall = VfxWallBrick.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Ruin: wall = VfxWallRuin.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Stairs: wall = VfxWallStairs.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Fort: wall = VfxWallFort.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Blocks: wall = VfxWallBlocks.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Pyramid: wall = VfxWallPyramid.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Palisade: wall = VfxWallPalisade.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Altar: wall = VfxWallAltar.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Graves: wall = VfxWallGraves.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Pile: wall = VfxWallPile.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Ridge: wall = VfxWallRidge.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Cairn: wall = VfxWallCairn.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Boulder: wall = VfxWallBoulder.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Rubble: wall = VfxWallRubble.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Slabs: wall = VfxWallSlabs.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Arch: wall = VfxWallArch.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Mushroom: wall = VfxWallMushroom.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Monolith: wall = VfxWallMonolith.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Henge: wall = VfxWallHenge.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Pillars: wall = VfxWallPillars.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Basalt: wall = VfxWallBasalt.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Spikes: wall = VfxWallSpikes.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Crown: wall = VfxWallCrown.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Steps: wall = VfxWallSteps.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Organ: wall = VfxWallOrgan.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Thorns: wall = VfxWallThorns.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Claws: wall = VfxWallClaws.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Obelisk: wall = VfxWallObelisk.Raise(c, element, left, right, up, down, theme, filled); break;
            case Dang.Honeycomb: wall = VfxWallHoneycomb.Raise(c, element, left, right, up, down, theme, filled); break;
        }
        wall.Follow(transform);
    }
}
