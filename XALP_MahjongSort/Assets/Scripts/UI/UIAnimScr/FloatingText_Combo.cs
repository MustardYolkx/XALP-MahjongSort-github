using UnityEngine;
using TMPro;
using DG.Tweening;
using System.Collections; // 推荐使用 DOTween 插件

public class FloatingText_Combo : MonoBehaviour
{
    public TextMeshProUGUI textElement;
    public Color[] colors;

    public void Init(string message, int number)
    {
        textElement.text = message;
        if (number < colors.Length) 
        {
            textElement.color = colors[number];
        }
        else
        {
            textElement.color = colors[colors.Length - 1];
        }
            StartCoroutine(AppearAnim());
        //// 核心动画：向上漂浮并淡出
        //Sequence seq = DOTween.Sequence();
        //RectTransform rectTrans = GetComponent<RectTransform>();
        //// 1. 向上移动
        //seq.Join(rectTrans.DOMoveY(rectTrans.anchoredPosition.y + 100f, 1.0f));
        //// 2. 渐隐消失
        //seq.Join(textElement.DOFade(0, 1.0f));
        //// 3. 动画结束后销毁或回收到对象池
        //seq.OnComplete(() => Destroy(gameObject));
    }

   IEnumerator AppearAnim()
    {
        Vector2 targetScale = new Vector2(1.3f,1.3f);
        transform.localScale = Vector2.zero;
        LeanTween.scale(gameObject,targetScale,0.5f).setEaseOutElastic().setIgnoreTimeScale(true);
        //yield return new WaitForSecondsRealtime(0.3f);
        RectTransform rectTransform = GetComponent<RectTransform>();
        float animTime = 0.7f;
        Vector2 currentPos = rectTransform.localPosition;
        Vector2 targetPos = new Vector2(currentPos.x, currentPos.y + 300);
        LeanTween.move(rectTransform, targetPos, animTime).setEaseOutQuad().setIgnoreTimeScale(true);
        LeanTween.alphaCanvas(GetComponent<CanvasGroup>(), 0.2f, animTime).setEaseOutQuad().setIgnoreTimeScale(true);
        yield return new WaitForSecondsRealtime(animTime);
        Destroy(gameObject);
    }
}