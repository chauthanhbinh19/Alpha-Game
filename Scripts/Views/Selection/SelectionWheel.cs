using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class SelectionWheel : MonoBehaviour
{
    public const int MaxInner = 40;
    public const int MaxOuter = 60;

    [Header("Số ô (tổng tối đa 100)")]
    [Range(0, MaxInner)] public int innerCount = MaxInner;
    [Range(0, MaxOuter)] public int outerCount = MaxOuter;

    [Header("Kích thước (px)")]
    [Min(10f)] public float size = 800f;            // width = height
    [Min(1f)] public float outerThickness = 100f;   // bề dày vòng ngoài
    [Min(1f)] public float innerThickness = 100f;   // bề dày vòng trong
    [Min(0f)] public float ringSpacing = 10f;       // khoảng cách 2 vòng
    [Min(0f)] public float gap = 4f;               // khe giữa các ô

    [Header("Màu")]
    public Color backgroundColor = new Color32(50, 50, 50, 255);
    public Color normalColor = Color.white;
    public Color hoverColor = new Color32(215, 215, 215, 255);
    public Color selectedColor = new Color32(0xFD, 0x1F, 0x41, 255); // #FD1F41

    [Header("Chữ")]
    public TMP_FontAsset font;                     // để trống = font mặc định
    [Min(8f)] public float fontSize = 40f;
    public Color textColor = new Color32(50, 50, 50, 255);
    public Color selectedTextColor = Color.white;

    [Header("Sự kiện (trả về số thứ tự, bắt đầu từ 1)")]
    public UnityEvent<int> onSelected = new UnityEvent<int>();

    /// <summary>Số thứ tự ô đang chọn (từ 1). 0 = chưa chọn.</summary>
    public int SelectedNumber { get; private set; }

    private const string ContentName = "WheelContent";
    private readonly List<RingSegmentGraphic> segments = new List<RingSegmentGraphic>();
    private readonly List<TextMeshProUGUI> labels = new List<TextMeshProUGUI>();
    private int hoveredNumber;
    private bool dirty;

    private void Start() => Build();

    private void OnValidate()
    {
        ClampValues();
        dirty = true;
    }

    private void ClampValues()
    {
        innerCount = Mathf.Clamp(innerCount, 0, MaxInner);
        outerCount = Mathf.Clamp(outerCount, 0, MaxOuter);

        float radius = size * 0.5f;
        outerThickness = Mathf.Clamp(outerThickness, 1f, radius);
        ringSpacing = Mathf.Clamp(ringSpacing, 0f, radius - outerThickness);
        innerThickness = Mathf.Clamp(innerThickness, 0f, radius - outerThickness - ringSpacing);
    }

    private void Update()
    {
        // Chỉnh Inspector lúc đang Play thì vòng cập nhật ngay
        if (!dirty) return;
        Build();
    }

    public void SetCounts(int inner, int outer)
    {
        innerCount = inner;
        outerCount = outer;
        Build();
    }

    public void Select(int number)
    {
        if (number < 1 || number > segments.Count) return;
        SelectedNumber = number;
        RefreshColors();
        onSelected.Invoke(number);
    }

    [ContextMenu("Build Preview")]
    public void Build()
    {
        dirty = false;
        ClearContent();
        ClampValues();

        RectTransform root = (RectTransform)transform;
        root.anchorMin = root.anchorMax = new Vector2(0.5f, 0.5f);
        root.sizeDelta = new Vector2(size, size);

        RectTransform content = CreateRect(ContentName, root, size, size);

        Image background = CreateRect("Background", content, size, size)
            .gameObject.AddComponent<Image>();
        background.color = backgroundColor;
        background.raycastTarget = false;

        float radius = size * 0.5f;
        float innerOuterRadius = radius - outerThickness - ringSpacing;

        // Vòng trong: 1..innerCount, vòng ngoài đánh số tiếp theo
        BuildRing(content, innerCount, 1, innerOuterRadius - innerThickness, innerOuterRadius);
        BuildRing(content, outerCount, innerCount + 1, radius - outerThickness, radius);

        if (SelectedNumber > segments.Count) SelectedNumber = 0;
        hoveredNumber = 0;
        RefreshColors();
    }

    private void BuildRing(RectTransform content, int count, int firstNumber,
        float inner, float outer)
    {
        if (count <= 0 || outer - inner <= 0f) return;

        float middle = (outer + inner) * 0.5f;
        float sweep = 360f / count;
        float usedGap = count > 1 ? gap : 0f;

        // Bề rộng khung chữ, thu lại khi có nhiều ô
        float chord = sweep < 180f ? 2f * middle * Mathf.Sin(sweep * 0.5f * Mathf.Deg2Rad) : size;
        float labelWidth = Mathf.Max(1f, Mathf.Min(outer - inner, chord - usedGap) * 0.85f);
        float labelHeight = Mathf.Max(1f, (outer - inner) * 0.85f);

        for (int i = 0; i < count; i++)
        {
            int number = firstNumber + i;
            float start = i * sweep - sweep * 0.5f; // ô đầu của vòng nằm giữa phía trên

            RingSegmentGraphic segment = CreateRect("Segment_" + number, content, size, size)
                .gameObject.AddComponent<RingSegmentGraphic>();
            segment.Setup(start, sweep, inner, outer, usedGap);
            segment.Clicked = () => Select(number);
            segment.HoverChanged = isOver =>
            {
                hoveredNumber = isOver ? number : 0;
                RefreshColors();
            };
            segments.Add(segment);

            RectTransform labelRect = CreateRect("Label", segment.rectTransform, labelWidth, labelHeight);
            labelRect.anchoredPosition = RingSegmentGraphic.Direction(i * sweep) * middle;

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
    }

    private void RefreshColors()
    {
        for (int i = 0; i < segments.Count; i++)
        {
            int number = i + 1;
            bool selected = number == SelectedNumber;

            segments[i].color = selected ? selectedColor
                : number == hoveredNumber ? hoverColor
                : normalColor;
            labels[i].color = selected ? selectedTextColor : textColor;
        }
    }

    private void ClearContent()
    {
        segments.Clear();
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

    private static RectTransform CreateRect(string name, Transform parent, float width, float height)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer;

        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(width, height);
        return rect;
    }
}