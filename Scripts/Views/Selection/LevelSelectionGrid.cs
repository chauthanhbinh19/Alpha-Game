using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class LevelSelectionGrid : MonoBehaviour
{
    public enum LevelState { Completed, Selected, Available }

    public enum GridConstraint { FixedColumnCount, FixedRowCount }

    public enum ScrollDirection { Vertical, Horizontal, Both }

    public const int MaxLevels = 100;

    [Header("Level")]
    [Range(1, MaxLevels)] public int levelCount = MaxLevels;
    [Range(0, MaxLevels)] public int currentLevel = 4;   // 1..currentLevel có màu xanh

    [Header("Bố cục")]
    public GridConstraint constraint = GridConstraint.FixedColumnCount;
    [Range(1, MaxLevels)] public int constraintCount = 8;  // số cột hoặc số dòng

    public ScrollDirection scrollDirection = ScrollDirection.Vertical;   // hướng được cuộn

    [Header("Kích thước (px)")]
    [Min(200f)] public float width = 1920f;
    [Min(100f)] public float viewHeight = 800f;
    [Min(40f)] public float minCellSize = 90f;    // ô không nhỏ hơn mức này
    [Min(40f)] public float maxCellSize = 200f;   // ô không lớn hơn mức này
    [Min(0f)] public float gap = 20f;
    [Min(0f)] public float padding = 30f;
    [Range(0, 100)] public int cornerRadius = 10;
    [Range(0f, 20f)] public float buttonDepth = 8f;   // độ nổi 3D

    [Header("Màu")]
    public Color backgroundColor = new Color32(50, 50, 50, 255);
    public Color completedColor = new Color32(30, 144, 255, 255);
    public Color selectedColor = new Color32(0xFD, 0x1F, 0x41, 255); // #FD1F41
    public Color availableColor = new Color32(84, 84, 92, 255);
    public Color highlightColor = Color.white;           // viền level hiện tại và level đích

    [Header("Chữ")]
    public TMP_FontAsset font;
    public Color textColor = Color.white;
    [Range(0.2f, 0.6f)] public float numberSizeRatio = 0.4f;   // cỡ chữ so với cạnh ô
    [Range(0.08f, 0.3f)] public float titleSizeRatio = 0.16f;
    public string defaultTitle = "LEVEL";
    public string currentTitle = "CURRENT";
    public List<string> customTitles = new List<string>();     // phần tử 0 = level 1

    [Header("Sự kiện (trả về level được bấm)")]
    public UnityEvent<int> onSelected = new UnityEvent<int>();

    /// <summary>Level đích đang chọn. 0 = chưa chọn.</summary>
    public int SelectedLevel { get; private set; }

    private const string ContentName = "LevelContent";
    private const float ScrollbarWidth = 14f;

    private readonly List<LevelButton> cells = new List<LevelButton>();
    private Sprite fillSprite;
    private Sprite outlineSprite;
    private bool dirty;

    private void Start() => Build();

    private void OnValidate() => dirty = true;

    private void Update()
    {
        if (dirty) Build();
    }

    private void OnDestroy() => ReleaseSprites();

    public LevelState GetState(int level)
    {
        if (level <= currentLevel) return LevelState.Completed;
        if (level <= SelectedLevel) return LevelState.Selected;
        return LevelState.Available;
    }

    public void Select(int level)
    {
        if (level < 1 || level > cells.Count) return;

        // Bấm level đã qua thì bỏ vùng chọn đỏ (vẫn phát sự kiện để chơi lại)
        SelectedLevel = level > currentLevel ? level : 0;
        Refresh();
        onSelected.Invoke(level);
    }

    public LevelButton GetButton(int level) =>
        level >= 1 && level <= cells.Count ? cells[level - 1] : null;

    public void SetTitle(int level, string title)
    {
        if (level < 1 || level > MaxLevels) return;
        while (customTitles.Count < level) customTitles.Add(string.Empty);
        customTitles[level - 1] = title;
        Refresh();
    }

    public void SetCurrentLevel(int level)
    {
        currentLevel = Mathf.Clamp(level, 0, levelCount);
        if (SelectedLevel <= currentLevel) SelectedLevel = 0;
        Refresh();
    }

    [ContextMenu("Build Preview")]
    public void Build()
    {
        dirty = false;
        Clear();
        ReleaseSprites();

        levelCount = Mathf.Clamp(levelCount, 1, MaxLevels);
        currentLevel = Mathf.Clamp(currentLevel, 0, levelCount);
        if (SelectedLevel <= currentLevel || SelectedLevel > levelCount) SelectedLevel = 0;

        RectTransform root = (RectTransform)transform;
        root.anchorMin = root.anchorMax = new Vector2(0.5f, 0.5f);
        root.sizeDelta = new Vector2(width, viewHeight);

        // Nền
        RectTransform panel = CreateRect(ContentName, root);
        Stretch(panel);
        panel.gameObject.AddComponent<Image>().color = backgroundColor;

        // Bố cục giống Grid Layout Group: cố định số cột hoặc số dòng
        maxCellSize = Mathf.Max(minCellSize, maxCellSize);
        constraintCount = Mathf.Clamp(constraintCount, 1, MaxLevels);

        bool byColumn = constraint == GridConstraint.FixedColumnCount;
        int fixedCount = Mathf.Min(constraintCount, levelCount);
        int otherCount = Mathf.CeilToInt(levelCount / (float)fixedCount);
        int columns = byColumn ? fixedCount : otherCount;
        int rows = byColumn ? otherCount : fixedCount;

        float bar = ScrollbarWidth + 8f;
        bool allowVertical = scrollDirection != ScrollDirection.Horizontal;
        bool allowHorizontal = scrollDirection != ScrollDirection.Vertical;
        bool rightBar = allowVertical && byColumn;
        bool bottomBar = allowHorizontal && !byColumn;

        // Cạnh ô vuông tính theo chiều được cố định, rồi giới hạn min / max
        float available = byColumn
            ? width - (rightBar ? bar : 0f)
            : viewHeight - (bottomBar ? bar : 0f);
        float cellSize = (available - padding * 2f - gap * (constraintCount - 1)) / constraintCount;
        cellSize = Mathf.Clamp(cellSize, minCellSize, maxCellSize);

        // Chiều không được cuộn thì ô buộc phải thu lại cho vừa (kể cả nhỏ hơn min)
        if (!allowHorizontal)
        {
            float room = width - (allowVertical ? bar : 0f) - padding * 2f - gap * (columns - 1);
            cellSize = Mathf.Min(cellSize, room / columns);
        }
        if (!allowVertical)
        {
            float room = viewHeight - (allowHorizontal ? bar : 0f) - padding * 2f - gap * (rows - 1);
            cellSize = Mathf.Min(cellSize, room / rows);
        }
        cellSize = Mathf.Max(1f, cellSize);

        // Bo góc không vượt quá nửa ô
        int radius = Mathf.Min(cornerRadius, Mathf.FloorToInt((cellSize - buttonDepth) * 0.5f) - 1);
        radius = Mathf.Max(0, radius);
        fillSprite = CreateRoundedSprite(radius, 0f);
        outlineSprite = CreateRoundedSprite(radius + 6, 5f);

        float gridWidth = columns * cellSize + (columns - 1) * gap;
        float gridHeight = rows * cellSize + (rows - 1) * gap;

        // Nếu chạm min mà vẫn tràn thì bật thêm thanh cuộn chiều còn lại
        if (allowHorizontal && gridWidth + padding * 2f > width - (rightBar ? bar : 0f))
            bottomBar = true;
        if (allowVertical && gridHeight + padding * 2f > viewHeight - (bottomBar ? bar : 0f))
            rightBar = true;

        float viewW = width - (rightBar ? bar : 0f);
        float viewH = viewHeight - (bottomBar ? bar : 0f);
        float contentW = Mathf.Max(viewW, gridWidth + padding * 2f);
        float contentH = Mathf.Max(viewH, gridHeight + padding * 2f);

        RectTransform viewport = CreateRect("Viewport", panel);
        Stretch(viewport);
        viewport.offsetMin = new Vector2(0f, bottomBar ? bar : 0f);
        viewport.offsetMax = new Vector2(rightBar ? -bar : 0f, 0f);
        viewport.gameObject.AddComponent<RectMask2D>();
        viewport.gameObject.AddComponent<Image>().color = Color.clear; // để kéo được ở khe trống

        RectTransform content = CreateRect("Content", viewport);
        content.anchorMin = content.anchorMax = content.pivot = new Vector2(0f, 1f);
        content.sizeDelta = new Vector2(contentW, contentH);

        // Căn giữa theo chiều ngang; chế độ dòng thì căn giữa cả chiều dọc
        float startX = (contentW - gridWidth) * 0.5f;
        float startY = byColumn ? padding : (contentH - gridHeight) * 0.5f;

        for (int i = 0; i < levelCount; i++)
        {
            var center = new Vector2(
                startX + (i % columns) * (cellSize + gap) + cellSize * 0.5f,
                -(startY + (i / columns) * (cellSize + gap) + cellSize * 0.5f));
            cells.Add(CreateCell(content, i + 1, center, cellSize));
        }

        ScrollRect scroll = panel.gameObject.AddComponent<ScrollRect>();
        scroll.viewport = viewport;
        scroll.content = content;
        scroll.horizontal = allowHorizontal && contentW > viewW + 0.5f;
        scroll.vertical = allowVertical && contentH > viewH + 0.5f;
        scroll.movementType = ScrollRect.MovementType.Elastic;
        scroll.scrollSensitivity = 40f;

        if (rightBar)
        {
            scroll.verticalScrollbar = CreateScrollbar(panel, true, bottomBar ? bar : 0f);
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
        }
        if (bottomBar)
        {
            scroll.horizontalScrollbar = CreateScrollbar(panel, false, rightBar ? bar : 0f);
            scroll.horizontalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
        }

        // Mở ra là thấy ngay level hiện tại
        int index = Mathf.Max(0, currentLevel - 1);
        float targetX = startX + (index % columns) * (cellSize + gap) - (viewW - cellSize) * 0.5f;
        float targetY = startY + (index / columns) * (cellSize + gap) - (viewH - cellSize) * 0.5f;
        content.anchoredPosition = new Vector2(
            -Mathf.Clamp(targetX, 0f, contentW - viewW),
            Mathf.Clamp(targetY, 0f, contentH - viewH));

        Refresh();
    }

    private LevelButton CreateCell(RectTransform parent, int level, Vector2 center, float size)
    {
        RectTransform hit = CreateRect("Level_" + level, parent);
        hit.anchorMin = hit.anchorMax = new Vector2(0f, 1f);
        hit.sizeDelta = new Vector2(size, size);   // luôn là hình vuông
        hit.anchoredPosition = center;
        hit.gameObject.AddComponent<Image>().color = Color.clear;

        RectTransform visual = CreateRect("Visual", hit);
        Stretch(visual);

        Image outline = CreateImage("Outline", visual, outlineSprite);
        Stretch(outline.rectTransform);
        outline.rectTransform.offsetMin = new Vector2(-6f, -6f);
        outline.rectTransform.offsetMax = new Vector2(6f, 6f);
        outline.color = highlightColor;

        // Cạnh dưới tối màu tạo cảm giác nút nổi
        Image side = CreateImage("Side", visual, fillSprite);
        Stretch(side.rectTransform);
        side.rectTransform.offsetMax = new Vector2(0f, -buttonDepth);

        RectTransform face = CreateRect("Face", visual);
        Stretch(face);

        Image surface = CreateImage("Surface", face, fillSprite);
        Stretch(surface.rectTransform);
        surface.rectTransform.offsetMin = new Vector2(0f, buttonDepth);

        // numberText chiếm phần trên, titleText phần dưới
        TextMeshProUGUI number = CreateText("NumberText", surface.rectTransform,
            level.ToString(), size * numberSizeRatio);
        number.rectTransform.anchorMin = new Vector2(0.06f, 0.36f);
        number.rectTransform.anchorMax = new Vector2(0.94f, 0.94f);

        TextMeshProUGUI title = CreateText("TitleText", surface.rectTransform,
            defaultTitle, size * titleSizeRatio);
        title.rectTransform.anchorMin = new Vector2(0.06f, 0.08f);
        title.rectTransform.anchorMax = new Vector2(0.94f, 0.36f);

        LevelButton button = hit.gameObject.AddComponent<LevelButton>();
        button.Setup(level, visual, face, surface, side, outline.gameObject,
            number, title, buttonDepth);
        button.Clicked = () => Select(level);
        return button;
    }

    private Scrollbar CreateScrollbar(RectTransform parent, bool vertical, float cornerSpace)
    {
        Image track = CreateImage(vertical ? "ScrollbarV" : "ScrollbarH", parent, null);
        track.raycastTarget = true;
        track.color = new Color(0f, 0f, 0f, 0.3f);

        RectTransform rect = track.rectTransform;
        rect.anchorMin = vertical ? new Vector2(1f, 0f) : Vector2.zero;
        rect.anchorMax = vertical ? Vector2.one : new Vector2(1f, 0f);
        rect.offsetMin = vertical
            ? new Vector2(-ScrollbarWidth - 4f, cornerSpace + 8f)
            : new Vector2(8f, 4f);
        rect.offsetMax = vertical
            ? new Vector2(-4f, -8f)
            : new Vector2(-cornerSpace - 8f, ScrollbarWidth + 4f);

        Image handle = CreateImage("Handle", rect, null);
        handle.raycastTarget = true;
        handle.color = new Color(1f, 1f, 1f, 0.45f);
        Stretch(handle.rectTransform);

        Scrollbar scrollbar = track.gameObject.AddComponent<Scrollbar>();
        scrollbar.handleRect = handle.rectTransform;
        scrollbar.targetGraphic = handle;
        scrollbar.direction = vertical
            ? Scrollbar.Direction.BottomToTop
            : Scrollbar.Direction.LeftToRight;
        return scrollbar;
    }

    private void Refresh()
    {
        for (int i = 0; i < cells.Count; i++)
        {
            int level = i + 1;
            LevelState state = GetState(level);

            Color color = state == LevelState.Completed ? completedColor
                : state == LevelState.Selected ? selectedColor
                : availableColor;

            cells[i].SetStyle(color, level == currentLevel || level == SelectedLevel);

            string title = i < customTitles.Count && !string.IsNullOrEmpty(customTitles[i])
                ? customTitles[i]
                : level == currentLevel ? currentTitle : defaultTitle;
            cells[i].titleText.text = title;
        }
    }

    private Image CreateImage(string name, Transform parent, Sprite sprite)
    {
        Image image = CreateRect(name, parent).gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.type = sprite != null ? Image.Type.Sliced : Image.Type.Simple;
        image.raycastTarget = false;
        return image;
    }

    private TextMeshProUGUI CreateText(string name, Transform parent, string value, float maxSize)
    {
        RectTransform rect = CreateRect(name, parent);
        Stretch(rect);

        TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
        if (font != null) text.font = font;
        text.text = value;
        text.color = textColor;
        text.alignment = TextAlignmentOptions.Center;
        text.fontStyle = FontStyles.Bold;
        text.enableWordWrapping = false;
        text.enableAutoSizing = true;
        text.fontSizeMin = 6f;
        text.fontSizeMax = maxSize;
        text.raycastTarget = false;
        return text;
    }

    // Vẽ sprite bo góc bằng code. thickness = 0 là tô đặc, > 0 là chỉ viền
    private static Sprite CreateRoundedSprite(int radius, float thickness)
    {
        int r = Mathf.Max(radius, Mathf.CeilToInt(thickness) + 1);
        int size = r * 2 + 4;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.DontSave
        };

        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float px = x + 0.5f;
            float py = y + 0.5f;
            float dx = px - Mathf.Clamp(px, r, size - r);
            float dy = py - Mathf.Clamp(py, r, size - r);
            float corner = Mathf.Sqrt(dx * dx + dy * dy);

            // Khoảng cách từ điểm ảnh vào tới mép hình
            float inside = dx != 0f && dy != 0f
                ? r - corner
                : Mathf.Min(px, py, size - px, size - py);

            float alpha = Mathf.Clamp01(inside + 0.5f);
            if (thickness > 0f) alpha *= Mathf.Clamp01(thickness - inside + 0.5f);
            texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
        }

        texture.Apply();

        float border = r + 1;
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect,
            new Vector4(border, border, border, border));
        sprite.hideFlags = HideFlags.DontSave;
        return sprite;
    }

    private void ReleaseSprites()
    {
        Release(fillSprite);
        Release(outlineSprite);
        fillSprite = null;
        outlineSprite = null;
    }

    private static void Release(Sprite sprite)
    {
        if (sprite == null) return;
        Dispose(sprite.texture);
        Dispose(sprite);
    }

    private static void Dispose(Object target)
    {
        if (Application.isPlaying) Destroy(target);
        else DestroyImmediate(target);
    }

    private void Clear()
    {
        cells.Clear();

        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = transform.GetChild(i).gameObject;
            if (child.name != ContentName) continue;

            child.name = "Removed";
            child.SetActive(false);
            Dispose(child);
        }
    }

    private static RectTransform CreateRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer;

        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        return rect;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }
}