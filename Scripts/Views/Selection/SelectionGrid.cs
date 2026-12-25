using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class SelectionGrid : MonoBehaviour
{
    public const int MaxCells = 100;

    [Header("Số ô")]
    [Range(1, MaxCells)] public int cellCount = MaxCells;

    [Header("Kích thước (px)")]
    [Min(100f)] public float width = 1920f;    // chiều ngang
    [Range(1, MaxCells)] public int columns = 20;
    [Min(10f)] public float cellHeight = 100f;
    [Min(0f)] public float gap = 4f;           // khe giữa các ô
    [Min(0f)] public float padding = 10f;      // lề quanh lưới

    [Header("Màu")]
    public Color backgroundColor = new Color32(50, 50, 50, 255);
    public Color normalColor = Color.white;
    public Color selectedColor = new Color32(0xFD, 0x1F, 0x41, 255); // #FD1F41

    [Header("Chữ")]
    public TMP_FontAsset font;                 // để trống = font mặc định
    [Min(8f)] public float fontSize = 40f;
    public Color textColor = new Color32(50, 50, 50, 255);
    public Color selectedTextColor = Color.white;

    [Header("Sự kiện (trả về số thứ tự, bắt đầu từ 1)")]
    public UnityEvent<int> onSelected = new UnityEvent<int>();

    /// <summary>Số thứ tự ô đang chọn (từ 1). 0 = chưa chọn.</summary>
    public int SelectedNumber { get; private set; }

    private const string ContentName = "GridContent";
    private readonly List<Image> cells = new List<Image>();
    private readonly List<TextMeshProUGUI> labels = new List<TextMeshProUGUI>();
    private bool dirty;

    private void Start() => Build();

    private void OnValidate() => dirty = true;

    private void Update()
    {
        // Chỉnh Inspector lúc đang Play thì lưới cập nhật ngay
        if (dirty) Build();
    }

    public void SetCellCount(int count)
    {
        cellCount = count;
        Build();
    }

    public void Select(int number)
    {
        if (number < 1 || number > cells.Count) return;
        SelectedNumber = number;
        RefreshColors();
        onSelected.Invoke(number);
    }

    [ContextMenu("Build Preview")]
    public void Build()
    {
        dirty = false;
        ClearContent();

        cellCount = Mathf.Clamp(cellCount, 1, MaxCells);
        columns = Mathf.Clamp(columns, 1, MaxCells);

        int rows = Mathf.CeilToInt(cellCount / (float)columns);
        float cellWidth = Mathf.Max(1f, (width - padding * 2f - gap * (columns - 1)) / columns);
        float height = padding * 2f + rows * cellHeight + (rows - 1) * gap;

        RectTransform root = (RectTransform)transform;
        root.anchorMin = root.anchorMax = new Vector2(0.5f, 0.5f);
        root.sizeDelta = new Vector2(width, height);

        // Nền, đồng thời là khung chứa các ô
        RectTransform content = CreateRect(ContentName, root);
        content.sizeDelta = new Vector2(width, height);
        content.gameObject.AddComponent<Image>().color = backgroundColor;

        for (int i = 0; i < cellCount; i++)
        {
            int number = i + 1;

            // Xếp từ trái sang phải, từ trên xuống dưới
            RectTransform cell = CreateRect("Cell_" + number, content);
            cell.anchorMin = cell.anchorMax = cell.pivot = new Vector2(0f, 1f);
            cell.sizeDelta = new Vector2(cellWidth, cellHeight);
            cell.anchoredPosition = new Vector2(
                padding + (i % columns) * (cellWidth + gap),
                -(padding + (i / columns) * (cellHeight + gap)));

            Image image = cell.gameObject.AddComponent<Image>();
            cells.Add(image);

            Button button = cell.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.navigation = new Navigation { mode = Navigation.Mode.None };

            ColorBlock tint = button.colors;
            tint.highlightedColor = new Color(0.85f, 0.85f, 0.85f);
            tint.pressedColor = new Color(0.7f, 0.7f, 0.7f);
            tint.selectedColor = Color.white;
            button.colors = tint;
            button.onClick.AddListener(() => Select(number));

            RectTransform labelRect = CreateRect("Label", cell);
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.sizeDelta = new Vector2(-4f, -4f);

            TextMeshProUGUI label = labelRect.gameObject.AddComponent<TextMeshProUGUI>();
            if (font != null) label.font = font;
            label.text = number.ToString();
            label.alignment = TextAlignmentOptions.Center;
            label.fontStyle = FontStyles.Bold;
            label.enableWordWrapping = false;
            label.enableAutoSizing = true;
            label.fontSizeMin = 6f;
            label.fontSizeMax = fontSize;
            label.raycastTarget = false;
            labels.Add(label);
        }

        if (SelectedNumber > cellCount) SelectedNumber = 0;
        RefreshColors();
    }

    private void RefreshColors()
    {
        for (int i = 0; i < cells.Count; i++)
        {
            bool selected = i + 1 == SelectedNumber;
            cells[i].color = selected ? selectedColor : normalColor;
            labels[i].color = selected ? selectedTextColor : textColor;
        }
    }

    private void ClearContent()
    {
        cells.Clear();
        labels.Clear();

        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = transform.GetChild(i).gameObject;
            if (child.name != ContentName) continue;

            child.name = "Removed";
            child.SetActive(false);
            if (Application.isPlaying) Destroy(child);
            else DestroyImmediate(child);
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
}
