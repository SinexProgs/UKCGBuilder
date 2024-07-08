using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HSVRect : MonoBehaviour, IDragHandler
{
    public Image hsvRect;
    public RectTransform handle;
    [Space]
    public UnityEvent<float, float> onValuesChanged = new UnityEvent<float, float>();
    public float saturation { get => m_Saturation; set { if (value == m_Saturation) return; m_Saturation = value; DataUpdated(); } }
    [Space, SerializeField]
    private float m_Saturation = 1f;
    public float brightness { get => m_Brightness; set { if (value == m_Brightness) return; m_Brightness = value; DataUpdated(); } }
    [Space, SerializeField]
    private float m_Brightness = 1f;

    private RectTransform rectTransform;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void SetHue(float hue)
    {
        hsvRect.color = new Color(0f, 0f, 0f, hue);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Rect rect = rectTransform.rect;
        Vector2 localPos = GetLocalMousePosition(eventData);
        localPos.x = Mathf.Clamp(localPos.x, -rect.size.x / 2f, rect.size.x / 2f);
        localPos.y = Mathf.Clamp(localPos.y, -rect.size.y / 2f, rect.size.y / 2f);
        handle.localPosition = localPos;
        Vector2 normPos = Rect.PointToNormalized(rectTransform.rect, localPos);
        saturation = normPos.x;
        brightness = normPos.y;
        onValuesChanged.Invoke(saturation, brightness);
    }

    void DataUpdated()
    {
        UpdateHandlePos();
        onValuesChanged.Invoke(saturation, brightness);
    }
    void UpdateHandlePos()
    {
        Vector2 pos = Rect.NormalizedToPoint(rectTransform.rect, new Vector2(saturation, brightness));
        handle.localPosition = pos;
    }

    public void SetValuesWithoutNotify(float s, float v)
    {
        m_Saturation = s;
        m_Brightness = v;
        UpdateHandlePos();
    }

    private Vector2 GetLocalMousePosition(PointerEventData pointerEventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, pointerEventData.position, pointerEventData.pressEventCamera, out var localPosition);
        return localPosition;
    }
}
