using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Spine.Unity;

public class SpineButtonChangeColor : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public SkeletonGraphic spine; // 拖入你的 Spine 物体
    public Color pressedColor = new Color(0.7f, 0.7f, 0.7f, 1f); // 按下时的颜色（变暗）
    public Color normalColor = Color.white; // 默认颜色

    void Reset()
    {
        // 自动尝试获取组件
        if (spine == null) spine = GetComponentInChildren<SkeletonGraphic>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (spine != null) spine.color = pressedColor;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (spine != null) spine.color = normalColor;
    }
}