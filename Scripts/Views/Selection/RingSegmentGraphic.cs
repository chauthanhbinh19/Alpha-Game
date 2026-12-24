using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Một ô hình vành khuyên, tự vẽ mesh nên không cần sprite.
/// Góc tính bằng độ, 0 = hướng 12 giờ, tăng theo chiều kim đồng hồ.
/// </summary>
[RequireComponent(typeof(CanvasRenderer))]
public class RingSegmentGraphic : MaskableGraphic, ICanvasRaycastFilter,
    IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public Action Clicked;
    public Action<bool> HoverChanged;

    private float startAngle;
    private float sweepAngle;
    private float innerRadius;
    private float outerRadius;
    private float gap;

    public void Setup(float start, float sweep, float inner, float outer, float gapPixels)
    {
        startAngle = start;
        sweepAngle = sweep;
        innerRadius = inner;
        outerRadius = outer;
        gap = gapPixels;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (sweepAngle <= 0f || outerRadius <= 0f) return;

        Vector2 center = rectTransform.rect.center;
        int steps = Mathf.Max(2, Mathf.CeilToInt(sweepAngle / 2f));

        // Góc bù khác nhau ở mép trong/ngoài để khe hở luôn rộng đều
        float outerPad = GapAngle(outerRadius);
        float innerPad = GapAngle(innerRadius);

        for (int i = 0; i <= steps; i++)
        {
            float t = i / (float)steps;
            float outerA = Mathf.Lerp(startAngle + outerPad, startAngle + sweepAngle - outerPad, t);
            float innerA = Mathf.Lerp(startAngle + innerPad, startAngle + sweepAngle - innerPad, t);

            vh.AddVert(center + Direction(outerA) * outerRadius, color, Vector2.zero);
            vh.AddVert(center + Direction(innerA) * innerRadius, color, Vector2.zero);

            if (i == 0) continue;

            int v = i * 2;
            vh.AddTriangle(v - 2, v, v + 1);
            vh.AddTriangle(v - 2, v + 1, v - 1);
        }
    }

    private float GapAngle(float radius)
    {
        if (radius <= 0f) return 0f;
        float angle = Mathf.Asin(Mathf.Clamp01(gap * 0.5f / radius)) * Mathf.Rad2Deg;
        return Mathf.Min(angle, sweepAngle * 0.5f);
    }

    public static Vector2 Direction(float degrees)
    {
        float rad = degrees * Mathf.Deg2Rad;
        return new Vector2(Mathf.Sin(rad), Mathf.Cos(rad));
    }

    // Chỉ nhận chuột đúng trong phần vành của ô này
    public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rectTransform, screenPoint, eventCamera, out Vector2 local))
            return false;

        Vector2 p = local - rectTransform.rect.center;
        float radius = p.magnitude;
        if (radius < innerRadius || radius > outerRadius) return false;

        float angle = Mathf.Atan2(p.x, p.y) * Mathf.Rad2Deg;
        return Mathf.Repeat(angle - startAngle, 360f) <= sweepAngle;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left) Clicked?.Invoke();
    }

    public void OnPointerEnter(PointerEventData eventData) => HoverChanged?.Invoke(true);

    public void OnPointerExit(PointerEventData eventData) => HoverChanged?.Invoke(false);
}
