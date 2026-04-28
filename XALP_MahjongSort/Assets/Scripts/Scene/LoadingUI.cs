using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

public class LoadingUI : BasePanel
{
    [Header("UI Components")]
    
    [SerializeField] private Slider progressSlider;   // 进度条
    [SerializeField] private Text progressText;       // (可选) 进度文字 

    [Header("Settings")]
    [SerializeField] private float fadeDuration = 0.5f; // 淡入淡出时间
    public TextMeshProUGUI loadingText;
    public override UILayer Layer => UILayer.Top;
    private void Awake()
    {
        
    }


    /// <summary>
    /// 更新进度条显示
    /// </summary>
    public void UpdateProgress(float progress)
    {
        if (progressSlider != null) 
        {
            progressSlider.value = progress;
            if (progressText != null)
                progressText.text = $"{Mathf.RoundToInt(progress * 100)}%";
        }
       
    }

    /// <summary>
    /// 淡入（画面变黑，显示加载条）
    /// </summary>
    public IEnumerator FadeIn()
    {
        gameObject.SetActive(true);
        canvasGroup.alpha = 0;
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }
        canvasGroup.blocksRaycasts = true; // 阻挡鼠标点击
        progressSlider.value = 0;

        float timer = 0f;
        LeanTween.value(0, 1, fadeDuration).setOnUpdate((float op) => 
        { 
            canvasGroup.alpha = op; }
        
        );
        yield return new WaitForSeconds( fadeDuration );    
        //while (timer < fadeDuration)
        //{
        //    timer += Time.unscaledDeltaTime;
        //    canvasGroup.alpha = Mathf.Lerp(0, 1, timer / fadeDuration);
        //    yield return null;
        //}
        //canvasGroup.alpha = 1;
    }

    /// <summary>
    /// 淡出（画面恢复，隐藏加载条）
    /// </summary>
    public IEnumerator FadeOut()
    {
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            
            canvasGroup.alpha = Mathf.Lerp(1, 0, timer / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = 0;
        canvasGroup.blocksRaycasts = false; // 恢复交互
        gameObject.SetActive(false);
    }

    public override void OnInit(AsyncOperationHandle handle)
    {
        base.OnInit(handle);
        // 初始化状态：隐藏、不可交互
        canvasGroup.alpha = 0;
        canvasGroup.blocksRaycasts = false;
        gameObject.SetActive(false);
    }
    IEnumerator LoadingTextWaiting()
    {
        if (loadingText != null)
        {
            loadingText.text = "Loading .";
            yield return new WaitForSecondsRealtime(0.3f);
            loadingText.text = "Loading ..";
            yield return new WaitForSecondsRealtime(0.3f);
            loadingText.text = "Loading ...";
            yield return new WaitForSecondsRealtime(0.3f);
        }
        yield return null ;
        StartCoroutine(LoadingTextWaiting());
    }
    public override void OnOpen(params object[] args)
    {
        //base.OnOpen(args);
        //StartCoroutine(LoadingTextWaiting());
    }

    public override void OnClose()
    {
        base.OnClose();
        StopAllCoroutines();

    }

    public override void OnPause()
    {
        base.OnPause();
    }

    public override void OnResume()
    {
        base.OnResume();
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
    }
}
