using UnityEngine;
using System.Collections;

public class UIAlarmAnim : MonoBehaviour
{
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Quaternion initialRotation;
    public bool shakeOnPlay = true;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>(); // 如果没有可以不加
        initialRotation = rectTransform.localRotation;
    }

    // 当 UI 面板被激活时自动播放
    void OnEnable()
    {
        if (shakeOnPlay)
        {
            StartCoroutine(ShakeUI(1f,15)); // 播放2秒

        }
    }
    public void StartShake(float duration,float angle)
    {
        StartCoroutine(ShakeUI(duration, angle));
    }
    public IEnumerator ShakeUI(float duration,float angle)
    {
        float elapsed = 0f;

        // UI 摇晃通常频率更高才好看
        float speed = 70f;
        float angleAmount = angle;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            // 计算摇晃
            float zAngle = Mathf.Sin(Time.time * speed) * angleAmount;
            rectTransform.localRotation = initialRotation * Quaternion.Euler(0, 0, zAngle);

            // 可选：如果是面板弹出，可以顺便做一个微小的缩放呼吸感
            float scalePulse = 1.0f + Mathf.Sin(Time.time * speed * 0.5f) * 0.05f;
            rectTransform.localScale = new Vector3(scalePulse, scalePulse, 1f);

            yield return null;
        }

        // 恢复原状
        rectTransform.localRotation = initialRotation;
        rectTransform.localScale = Vector3.one;
    }
}