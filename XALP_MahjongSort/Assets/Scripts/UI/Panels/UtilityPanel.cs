using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

public class UtilityPanel : BasePanel
{
    private GameObject failUIPanel;
    private GameObject failReason_OutOfTime;
    private GameObject failReason_OutOfBall;

    private GameObject currentActivePanel;

    private GameObject wavePanel;
    private TextMeshProUGUI waveText;

    private GameObject levelPanel;
    private TextMeshProUGUI levelText;

    public GameObject floatingTextPrefab;
    public RectTransform floatingPos;
    private GameObject currentFloatingIcon;

    public GameObject tutorialPanel;
    public SkeletonGraphic stampSpineAnim;
    public GameObject stampPanel;
    private Vector2 stampOriginPos;
    public override void OnClose()
    {
        base.OnClose();
        if(currentFloatingIcon != null)
        {
            Destroy(currentFloatingIcon);
        }
        StopAllCoroutines();
        //LevelManager.Instance.OnBulletCountChange -= OnBulletTextChange;
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
    }

    public override void OnInit(AsyncOperationHandle handle)
    {
        base.OnInit(handle);
        //LevelManager.Instance.OnPerfectLost += OnStampAnimShow;
        failUIPanel = UIManager.FindDeepChild(transform, "FailUIPanel").gameObject;
        failReason_OutOfBall = UIManager.FindDeepChild(transform, "OutOfBallPanel").gameObject;
        failReason_OutOfTime = UIManager.FindDeepChild(transform, "OutOfTimePanel").gameObject;
        CloseFailPanel();

        wavePanel = UIManager.FindDeepChild(transform, "WavePanel").gameObject;
        waveText = UIManager.FindDeepChild(transform, "WaveText").GetComponent<TextMeshProUGUI>();
        wavePanel.SetActive(false);

        levelPanel = UIManager.FindDeepChild(transform, "LevelPanel").gameObject;
        levelText = UIManager.FindDeepChild(transform, "LevelText").GetComponent<TextMeshProUGUI>();
        levelPanel.SetActive(false);
        stampOriginPos = stampSpineAnim.GetComponent<RectTransform>().anchoredPosition;
        GenerateTutorialPanel();
    }

    public void OnStampAnimShow()
    {
        StartCoroutine(StampShowAnim());
    }
    IEnumerator StampShowAnim()
    {
        stampSpineAnim.AnimationState.SetAnimation(0, "defualt", false);
        stampPanel.GetComponent<CanvasGroup>().alpha = 1;
        //Vector2 originPos = stampSpineAnim.GetComponent<RectTransform>().anchoredPosition;
        Vector2 hidePos = stampOriginPos - new Vector2(500, 0);
        stampSpineAnim.GetComponent<RectTransform>().anchoredPosition = hidePos;
        float moveTime = 1f;
        LeanTween.move(stampSpineAnim.GetComponent<RectTransform>(), stampOriginPos, moveTime).setEaseInOutElastic().setIgnoreTimeScale(true);
        yield return new WaitForSecondsRealtime(moveTime-0.2f);
        stampSpineAnim.AnimationState.SetAnimation(0, "idle", false);
        float time = stampSpineAnim.AnimationState.GetCurrent(0).AnimationTime;
        yield return new WaitForSecondsRealtime(time+0.4f);
        //Disappear
        LeanTween.value(stampPanel, 1, 0, 1f).setOnUpdate((float val) => { stampPanel.GetComponent<CanvasGroup>().alpha = val; });
        LeanTween.move(stampSpineAnim.GetComponent<RectTransform>(), hidePos, moveTime).setEaseInOutElastic().setIgnoreTimeScale(true);

    }
    public void GenerateTutorialPanel()
    {
        if (DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Level) <= 1)
        {
            GameObject tutorialPanelObj = Instantiate(tutorialPanel, transform);

        }
    }
    public void ChangeBullet(string arg1, Color color)
    {
        GameObject floating = Instantiate(floatingTextPrefab, floatingPos);
        currentFloatingIcon = floating;
        floating.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        FloatingText floatingScr = floating.GetComponent<FloatingText>();
        floatingScr.Init(arg1, color);
    }
    private void OnBulletTextChange(string arg1, Color color)
    {
        GameObject floating = Instantiate(floatingTextPrefab, floatingPos);
        floating.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        FloatingText floatingScr = floating.GetComponent<FloatingText>();
        floatingScr.Init(arg1,color);
    }

    public override void OnOpen(params object[] args)
    {
        base.OnOpen(args);
        
        if (currentFloatingIcon != null)
        {
            Destroy(currentFloatingIcon);
        }
        GetComponent<CanvasGroup>().blocksRaycasts = false;
        stampPanel.GetComponent<CanvasGroup>().alpha = 0;
        //LevelManager.Instance.OnBulletCountChange += OnBulletTextChange;
    }

    public override void OnPause()
    {
        base.OnPause();
    }

    public override void OnResume()
    {
        base.OnResume();
        GetComponent<CanvasGroup>().blocksRaycasts = false;
    }
    #region WavePanel
    
    public void OpenWavePanel(int waveNumber)
    {
        string t = "WAVE";
        waveText.text =$"{t} {waveNumber.ToString()}";
        if(waveNumber == 1)
        {
            StartCoroutine(WavePanelSequence(waveNumber));

        }
        else
        {
            OpenPanel(wavePanel);

        }
    }
    IEnumerator WavePanelSequence(int waveNumber)
    {
        string t = "LEVEL";
        levelText.text = $"{t} {GameManager.Instance.levelIndex.ToString()}";
        float openTime = 0.8f;
        OpenPanel(levelPanel, openTime,true);
        yield return new WaitForSecondsRealtime(openTime+0.4f);       
        OpenPanel(wavePanel);
    }
    #endregion

    #region PopOutAnim
    public void OpenPanel(GameObject obj)
    {
        float animTime = 0.6f;
        StartCoroutine(PopOutPanelAnim(obj, animTime,false));
    }
    public void OpenPanel(GameObject obj,float animTime)
    {
        StartCoroutine(PopOutPanelAnim(obj, animTime,false));
    }
    public void OpenPanel(GameObject obj, float animTime,bool isSlideOn)
    {
        StartCoroutine(PopOutPanelAnim(obj, animTime, isSlideOn));
    }
    IEnumerator PopOutPanelAnim(GameObject obj, float animTime,bool isSlideOn)
    {
        obj.SetActive(true);
        Vector2 targetScale = new Vector2(1.1f, 1.1f);
        
        obj.transform.localScale = Vector2.zero;
        LeanTween.scale(obj, targetScale, animTime).setEaseOutElastic().setIgnoreTimeScale(true);
        SkeletonAnimation skeletonAnim = obj.GetComponent<SkeletonAnimation>();
        if (skeletonAnim != null) 
        {
            skeletonAnim.gameObject.SetActive(false);
        }
        //²¥·Å¶¯»­
        //Play Slide In Anim
        if (isSlideOn)
        {
            TextMeshProUGUI textObj = obj.GetComponentInChildren<TextMeshProUGUI>();
            textObj.rectTransform.localPosition = Vector2.zero;
            if (textObj != null)
            {
                textObj.rectTransform.localPosition = new Vector2(1000, 0);
                LeanTween.move(textObj.rectTransform, new Vector2(0, 0), 0.3f).setEaseOutSine().setIgnoreTimeScale(true);
            }
        }
        
        yield return new WaitForSecondsRealtime(animTime);
       
        if (skeletonAnim != null)
        {
            skeletonAnim.gameObject.SetActive(true);
            Spine.Animation anim = skeletonAnim.skeleton.Data.FindAnimation("idle");
            if (anim != null)
            {
                skeletonAnim.AnimationState.SetAnimation(0, anim, false);
            }
        }
        StartCoroutine(ClosePopOutPanelAnim(obj,isSlideOn));
    }
    IEnumerator ClosePopOutPanelAnim(GameObject obj,bool isSlideOn)
    {
        Vector2 targetScale = new Vector2(0f, 0f);
        float animTime = 0.6f;
        //Play Slide In Anim
        if (isSlideOn)
        {
            TextMeshProUGUI textObj = obj.GetComponentInChildren<TextMeshProUGUI>();
            if (textObj != null)
            {
                //obj.GetComponent<TextMeshProUGUI>().rectTransform.localPosition = new Vector2(1000, 0);
                LeanTween.move(textObj.rectTransform, new Vector2(-1000, 0), 0.2f).setEaseOutSine().setIgnoreTimeScale(true);
            }
        }
        
        yield return new WaitForSecondsRealtime(0.2f);
        LeanTween.scale(obj, targetScale, animTime).setEaseOutElastic().setIgnoreTimeScale(true);
        yield return new WaitForSecondsRealtime(animTime);
        obj.SetActive(false);
    }
    #endregion
    public void OpenFailPanel(string failReason)
    {
        failUIPanel.SetActive(true);
        if (failReason == "Ball") 
        {
            failReason_OutOfBall.SetActive(true);
        }
        else if(failReason == "Time")
        {
            failReason_OutOfTime.SetActive(true);

            AudioManager.Instance.PlaySFX("TimeOut");
        }
        StartCoroutine(OpenFailPanelSequence());
    }
    IEnumerator OpenFailPanelSequence()
    {
        Vector2 targetScale = new Vector2(1f, 1f);
        float animTime = 1.2f;
        if (failReason_OutOfTime.activeInHierarchy)
        {
            currentActivePanel = failReason_OutOfTime;
            
        }
        else if(failReason_OutOfBall.activeInHierarchy)
        {
            currentActivePanel = failReason_OutOfBall;            
        }
        currentActivePanel.transform.localScale = Vector2.zero;
        LeanTween.scale(currentActivePanel, targetScale, animTime).setEaseOutElastic().setIgnoreTimeScale(true);
        yield return new WaitForSecondsRealtime(animTime);
        StartCoroutine(CloseFailPanelSequence());
    }
    public void CloseFailPanel()
    {
        failUIPanel.SetActive(false);
        failReason_OutOfBall.SetActive(false);
        failReason_OutOfTime.SetActive(false);
    }
    IEnumerator CloseFailPanelSequence()
    {
        Vector2 targetScale = new Vector2(0f, 0f);
        float animTime = 0.6f;
        //currentActivePanel.transform.localScale = Vector2.zero;
        LeanTween.scale(currentActivePanel, targetScale, animTime).setEaseOutElastic().setIgnoreTimeScale(true);
        yield return new WaitForSecondsRealtime(animTime);
        CloseFailPanel();
    }
}
