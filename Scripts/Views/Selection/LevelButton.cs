using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Một nút level hình vuông: giữ tham chiếu giao diện và hiệu ứng rê / nhấn.</summary>
public class LevelButton : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
{
    public Action Clicked;

    public int Level { get; private set; }
    public TextMeshProUGUI numberText { get; private set; }   // ở trên
    public TextMeshProUGUI titleText { get; private set; }    // ở dưới

    private RectTransform visual;   // phóng to khi rê chuột
    private RectTransform face;     // lún xuống khi nhấn
    private Image surface;
    private Image side;
    private GameObject outline;
    private float depth;
    private bool isOver;
    private bool isDown;

    public void Setup(int level, RectTransform visualRect, RectTransform faceRect,
        Image surfaceImage, Image sideImage, GameObject outlineObject,
        TextMeshProUGUI number, TextMeshProUGUI title, float buttonDepth)
    {
        Level = level;
        visual = visualRect;
        face = faceRect;
        surface = surfaceImage;
        side = sideImage;
        outline = outlineObject;
        numberText = number;
        titleText = title;
        depth = buttonDepth;
    }

    public void SetStyle(Color color, bool showOutline)
    {
        surface.color = color;
        side.color = Color.Lerp(color, Color.black, 0.4f);
        outline.SetActive(showOutline);
    }

    private void Update()
    {
        if (visual == null || face == null) return;

        float t = 1f - Mathf.Exp(-18f * Time.unscaledDeltaTime);
        float scale = isOver && !isDown ? 1.06f : 1f;
        visual.localScale = Vector3.Lerp(visual.localScale, Vector3.one * scale, t);

        float y = isDown ? -depth * 0.8f : 0f;
        face.anchoredPosition = Vector2.Lerp(face.anchoredPosition, new Vector2(0f, y), t);
    }

    private void OnDisable()
    {
        isOver = false;
        isDown = false;
    }

    public void OnPointerEnter(PointerEventData eventData) => isOver = true;
    public void OnPointerExit(PointerEventData eventData) => isOver = false;
    public void OnPointerDown(PointerEventData eventData) => isDown = true;
    public void OnPointerUp(PointerEventData eventData) => isDown = false;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left) Clicked?.Invoke();
    }
}