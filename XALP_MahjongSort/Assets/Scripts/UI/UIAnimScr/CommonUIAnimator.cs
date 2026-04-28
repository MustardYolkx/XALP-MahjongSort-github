using UnityEngine;
using DG.Tweening;
using System;

[RequireComponent(typeof(RectTransform))]
public class UIAnimatorHelper : MonoBehaviour
{
    public enum AnimRole { In, Out } // 标记是入场还是出场
    public enum AnimationType { Fade, Slide, Scale, Shake }
    public enum SlideDirection { Left, Right, Top, Bottom }

    [Header("核心配置")]
    public AnimRole role = AnimRole.In;
    public AnimationType animType = AnimationType.Scale;
    public bool playOnEnable = true;
    public float duration = 0.5f;
    public float delay = 0f;
    public Ease easeCurve = Ease.OutBack;

    [Header("位移设置 (Slide 专用)")]
    public SlideDirection slideFrom = SlideDirection.Bottom;
    public float slideDistance = 1000f;

    [Header("摇晃设置 (Shake 专用)")]
    public float shakeStrength = 20f;
    public int shakeVibrato = 10;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Vector2 originalPos;
    private Vector3 originalScale;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null && animType == AnimationType.Fade)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        originalPos = rectTransform.anchoredPosition;
        originalScale = rectTransform.localScale;
    }

    void OnEnable()
    {
        if (playOnEnable) Play();
    }

    public void Play(Action onComplete = null)
    {
        rectTransform.DOKill(); // 确保安全，停止之前的动画

        if (role == AnimRole.In)
            RunInAnimation(onComplete);
        else
            RunOutAnimation(onComplete);
    }

    private void RunInAnimation(Action onComplete)
    {
        // 1. 准备初始状态
        PrepareState(true);

        // 2. 执行进入动画
        switch (animType)
        {
            case AnimationType.Scale:
                rectTransform.DOScale(originalScale, duration).SetEase(easeCurve).SetDelay(delay).OnComplete(() => onComplete?.Invoke());
                break;
            case AnimationType.Fade:
                canvasGroup.DOFade(1f, duration).SetEase(Ease.Linear).SetDelay(delay).OnComplete(() => onComplete?.Invoke());
                break;
            case AnimationType.Slide:
                rectTransform.DOAnchorPos(originalPos, duration).SetEase(easeCurve).SetDelay(delay).OnComplete(() => onComplete?.Invoke());
                break;
            case AnimationType.Shake:
                // 摇晃通常在物体已经显示后调用，先恢复缩放/透明
                rectTransform.localScale = originalScale;
                rectTransform.DOShakeRotation(duration, new Vector3(0, 0, shakeStrength), shakeVibrato).SetDelay(delay).OnComplete(() => onComplete?.Invoke());
                break;
        }
    }

    private void RunOutAnimation(Action onComplete)
    {
        // 执行退出动画
        switch (animType)
        {
            case AnimationType.Scale:
                rectTransform.DOScale(Vector3.zero, duration).SetEase(Ease.InBack).SetDelay(delay).OnComplete(() => onComplete?.Invoke());
                break;
            case AnimationType.Fade:
                canvasGroup.DOFade(0f, duration).SetEase(Ease.Linear).SetDelay(delay).OnComplete(() => onComplete?.Invoke());
                break;
            case AnimationType.Slide:
                rectTransform.DOAnchorPos(GetOffsetPosition(), duration).SetEase(Ease.InBack).SetDelay(delay).OnComplete(() => onComplete?.Invoke());
                break;
        }
    }

    private void PrepareState(bool isIn)
    {
        if (isIn)
        {
            if (animType == AnimationType.Scale) rectTransform.localScale = Vector3.zero;
            if (animType == AnimationType.Fade) canvasGroup.alpha = 0f;
            if (animType == AnimationType.Slide) rectTransform.anchoredPosition = GetOffsetPosition();
        }
    }

    private Vector2 GetOffsetPosition()
    {
        return slideFrom switch
        {
            SlideDirection.Left => originalPos + new Vector2(-slideDistance, 0),
            SlideDirection.Right => originalPos + new Vector2(slideDistance, 0),
            SlideDirection.Top => originalPos + new Vector2(0, slideDistance),
            SlideDirection.Bottom => originalPos + new Vector2(0, -slideDistance),
            _ => originalPos
        };
    }
}