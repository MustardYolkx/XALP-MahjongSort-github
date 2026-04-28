using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FloatText : MonoBehaviour
{
    public TextMeshProUGUI text;
    // Start is called before the first frame update
    public void OnInit(string content)
    {
        text.text = content;
        StartCoroutine(AnimSequence());
    }

    IEnumerator AnimSequence()
    {
        float animTime = 0.5f;
        Vector2 fromPos = new Vector2(0, -200);
        Vector2 currentPos = GetComponent<RectTransform>().anchoredPosition;
        GetComponent<RectTransform>().anchoredPosition = currentPos + fromPos;
        LeanTween.move(GetComponent<RectTransform>(), currentPos, animTime);
        LeanTween.value(0, 1, animTime).setOnUpdate((float op) => { GetComponent<CanvasGroup>().alpha = op; });
        yield return new WaitForSeconds(1.5f);
        Vector2 targetPos = new Vector2 (0, 200);
        
        LeanTween.move(GetComponent<RectTransform>(), currentPos+ targetPos,animTime);
        LeanTween.value(1, 0, animTime).setOnUpdate((float op) => { GetComponent<CanvasGroup>().alpha = op; });
        yield return new WaitForSeconds(animTime);
        Destroy(gameObject);
    }
}
