using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Danh sách cuộn tái sử dụng ô, dùng cùng GridLayoutGroup trên Content.
/// GridLayoutGroup vẫn bật và tự xếp ô; script chỉ tăng padding để thay chỗ cho các hàng không được tạo.
/// Cuộn dọc: Start Corner = Upper Left, Start Axis = Horizontal, Constraint = Flexible hoặc Fixed Column Count.
/// Cuộn ngang: Start Corner = Upper Left, Start Axis = Vertical, Constraint = Flexible hoặc Fixed Row Count.
/// bindItem phải gán lại toàn bộ nội dung của ô (kể cả xóa ảnh cũ).
/// </summary>
public class RecyclingScrollList : MonoBehaviour
{
    private ScrollRect scroll;
    private RectTransform viewport, content;
    private GridLayoutGroup grid;
    private GameObject prefab;
    private bool vertical;
    private int baseLeft, baseRight, baseTop, baseBottom; // padding gốc trong prefab

    private readonly List<GameObject> pool = new List<GameObject>();
    private readonly Vector3[] corners = new Vector3[4];

    private int count;
    private Action<GameObject, int> bind;
    private int perLine = 1;      // số cột (cuộn dọc) hoặc số dòng (cuộn ngang)
    private int poolLines = 1;    // số hàng được tạo thật
    private int firstLine = -1;
    private Vector2 lastViewSize;

    private float Step => vertical ? grid.cellSize.y + grid.spacing.y : grid.cellSize.x + grid.spacing.x;
    private int TotalLines => Mathf.CeilToInt(count / (float)perLine);

    public void Initialize(ScrollRect scrollRect, GameObject itemPrefab)
    {
        scroll = scrollRect;
        prefab = itemPrefab;
        content = scroll.content;
        viewport = scroll.viewport != null ? scroll.viewport : (RectTransform)scroll.transform;
        vertical = scroll.vertical || !scroll.horizontal;

        if (!content.TryGetComponent(out grid))
        {
            Debug.LogError($"RecyclingScrollList cần GridLayoutGroup trên: {content.name}");
            return;
        }

        var axis = vertical ? GridLayoutGroup.Axis.Horizontal : GridLayoutGroup.Axis.Vertical;
        var wrongConstraint = vertical
            ? GridLayoutGroup.Constraint.FixedRowCount
            : GridLayoutGroup.Constraint.FixedColumnCount;
        if (grid.startCorner != GridLayoutGroup.Corner.UpperLeft || grid.startAxis != axis || grid.constraint == wrongConstraint)
            Debug.LogWarning($"RecyclingScrollList: thiết lập GridLayoutGroup chưa được hỗ trợ trên {content.name}");

        baseLeft = grid.padding.left;
        baseRight = grid.padding.right;
        baseTop = grid.padding.top;
        baseBottom = grid.padding.bottom;

        // Ô mẫu có sẵn trong Content sẽ chiếm chỗ trong grid nên phải ẩn đi
        foreach (Transform child in content) child.gameObject.SetActive(false);

        scroll.onValueChanged.AddListener(_ => Refresh(false));
    }

    /// <summary>Hiển thị danh sách mới và cuộn về đầu.</summary>
    public void Show(int itemCount, Action<GameObject, int> bindItem)
    {
        if (grid == null) return;

        count = Mathf.Max(0, itemCount);
        bind = bindItem;
        scroll.StopMovement();
        Canvas.ForceUpdateCanvases();
        Layout();

        if (vertical) scroll.verticalNormalizedPosition = 1f;
        else scroll.horizontalNormalizedPosition = 0f;
        Refresh(true);
    }

    public void Clear()
    {
        if (grid == null) return;

        count = 0;
        bind = null;
        firstLine = -1;
        foreach (GameObject item in pool) item.SetActive(false);
        ApplyPadding(0, 0);
    }

    private void LateUpdate()
    {
        // Khung nhìn đổi kích thước (xoay màn hình, layout chạy trễ) thì tính lại
        if (grid != null && count > 0 && viewport.rect.size != lastViewSize) Layout();
    }

    private void Layout()
    {
        lastViewSize = viewport.rect.size;
        perLine = CountPerLine();

        float viewLength = vertical ? lastViewSize.y : lastViewSize.x;
        poolLines = Mathf.CeilToInt(viewLength / Mathf.Max(1f, Step)) + 2;

        int needed = Mathf.Min(count, poolLines * perLine);
        while (pool.Count < needed)
        {
            GameObject item = Instantiate(prefab, content);
            item.SetActive(false);
            pool.Add(item);
        }

        Refresh(true);
    }

    // Cùng cách tính số cột/dòng với GridLayoutGroup
    private int CountPerLine()
    {
        var fixedConstraint = vertical
            ? GridLayoutGroup.Constraint.FixedColumnCount
            : GridLayoutGroup.Constraint.FixedRowCount;
        if (grid.constraint == fixedConstraint) return Mathf.Max(1, grid.constraintCount);

        float space = vertical
            ? content.rect.width - baseLeft - baseRight
            : content.rect.height - baseTop - baseBottom;
        float gap = vertical ? grid.spacing.x : grid.spacing.y;
        float size = vertical ? grid.cellSize.x : grid.cellSize.y;
        return Mathf.Max(1, Mathf.FloorToInt((space + gap + 0.001f) / Mathf.Max(1f, size + gap)));
    }

    // Số hàng đã cuộn qua, tính theo vị trí thật nên không phụ thuộc anchor/pivot của Content
    private int LineAtViewStart()
    {
        content.GetWorldCorners(corners);
        Vector3 topLeft = viewport.InverseTransformPoint(corners[1]);
        float offset = vertical
            ? topLeft.y - viewport.rect.yMax - baseTop
            : viewport.rect.xMin - topLeft.x - baseLeft;

        int line = Mathf.FloorToInt(offset / Mathf.Max(1f, Step));
        return Mathf.Clamp(line, 0, Mathf.Max(0, TotalLines - poolLines));
    }

    private void Refresh(bool force)
    {
        if (grid == null || bind == null) return;

        int line = LineAtViewStart();
        if (!force && line == firstLine) return;
        firstLine = line;

        int first = line * perLine;
        int visible = Mathf.Clamp(count - first, 0, Mathf.Min(pool.Count, poolLines * perLine));

        for (int slot = 0; slot < pool.Count; slot++)
        {
            bool active = slot < visible;
            pool[slot].SetActive(active);
            if (active) bind(pool[slot], first + slot);
        }

        int shownLines = Mathf.CeilToInt(visible / (float)perLine);
        ApplyPadding(line, Mathf.Max(0, TotalLines - line - shownLines));
    }

    // Padding trước/sau = chỗ của các hàng không được tạo, nên tổng chiều dài giống danh sách đầy đủ
    private void ApplyPadding(int linesBefore, int linesAfter)
    {
        int before = Mathf.RoundToInt(linesBefore * Step);
        int after = Mathf.RoundToInt(linesAfter * Step);

        grid.padding = vertical
            ? new RectOffset(baseLeft, baseRight, baseTop + before, baseBottom + after)
            : new RectOffset(baseLeft + before, baseRight + after, baseTop, baseBottom);

        LayoutRebuilder.ForceRebuildLayoutImmediate(content);

        // Không có ContentSizeFitter thì tự đặt chiều dài Content để cuộn được
        bool fitted = content.TryGetComponent(out ContentSizeFitter fitter) && fitter.enabled
            && (vertical ? fitter.verticalFit : fitter.horizontalFit) != ContentSizeFitter.FitMode.Unconstrained;
        if (fitted) return;

        var axis = vertical ? RectTransform.Axis.Vertical : RectTransform.Axis.Horizontal;
        content.SetSizeWithCurrentAnchors(axis, LayoutUtility.GetPreferredSize(content, (int)axis));
        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
    }

    // Đổi loại ô: hủy các ô cũ để tạo lại bằng prefab mới
    public void SetPrefab(GameObject itemPrefab)
    {
        if (prefab == itemPrefab) return;

        Clear();
        foreach (GameObject item in pool) Destroy(item);
        pool.Clear();
        prefab = itemPrefab;
    }

    // Gán lại dữ liệu cho các ô đang hiện, không cuộn về đầu
    public void RefreshItems() => Refresh(true);
}