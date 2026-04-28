using Spine;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameWinPanel : BasePanel
{
    public GameObject perfectIcon;
    public SkeletonGraphic perfectSpineAnim;

    public GameObject contentPanel;
    Vector2 originPerfectIconPosition;
    private TextMeshProUGUI levelIndexText;
    [HideInInspector]public Button nextLevel;

    [HideInInspector] public Button restartLevel;
    private Button backHomeButton;
    private Button confirmButton;
    [HideInInspector] public SkeletonGraphic skeletonGraphic;

    private bool isOpen;
    private string panelPath;

    public GameObject coinClaimPanelPrefab;
    // 滑动条相关属性
    [Header("Gold Reward Settings")]
    public GameObject coinClaimPanel;
    public MultiplierSlider multiplierSlider;
    public Button adCollectButton;
    public Button normalCollectButton;
    public TextMeshProUGUI adRewardText; // 显示“领取 X2500”
    public TextMeshProUGUI normalCollectText;

    [Header("Gold Reward No Ad")]
    public GameObject coinClaimPanel_NoAD;
    public Button normalCollectButton_NoAD;
    public TextMeshProUGUI normalCollectText_NoAD;

    [Header("广告加载等待")]
    public GameObject adLoadingPanel;
    public TextMeshProUGUI adLoadingText;
    public Button adLoadingCancelButton;
    public Coroutine loadingTextCoroutine;

    [Header("Animations")]
    public SkeletonGraphic victoryAnim_spine;
    private int baseLevelGold = 100; // 假设本关基础奖励

    private Coroutine _adRetryCoroutine; // 用于记录正在运行的广告重试协程
    public override void OnInit(AsyncOperationHandle handle)
    {
        base.OnInit(handle);
        string gameWinPanelPath = UIPanelPathSet.GameWinPanel;
        //string gameWinPanelPath = $"{defaultPath}GameWinPanel_{LevelManager.Instance.levelName}.prefab";
        SwitchADLoadingPanel(false);
        panelPath = gameWinPanelPath;

        nextLevel = UIManager.FindDeepChild(transform, "NextLevelButton").gameObject.GetComponent<Button>();
        restartLevel = UIManager.FindDeepChild(transform, "RestartButton").gameObject.GetComponent<Button>();
        confirmButton = UIManager.FindDeepChild(transform, "ConfirmButton").gameObject.GetComponent<Button>();
        //backHomeButton = UIManager.FindDeepChild(transform, "BackHomeButton").gameObject.GetComponent<Button>();
        if(UIManager.FindDeepChild(transform, "LevelIndex") != null)
        {

            levelIndexText = UIManager.FindDeepChild(transform, "LevelIndex").gameObject.GetComponent<TextMeshProUGUI>();
        }
        //skeletonGraphic = UIManager.FindDeepChild(transform, "HamburgerSpineAnim").gameObject.GetComponent<SkeletonGraphic>();
        //originPerfectIconPosition = perfectIcon.GetComponent<RectTransform>().anchoredPosition;
        nextLevel.onClick.AddListener(() =>
        {

            MahjongGameManager2D.Instance.StopAllCoroutines();
            GameManager.Instance.AddLevel(1);
            UIManager.Instance.CloseUI(panelPath);
            MahjongGameManager2D.Instance.ResetLevel();
            AdManager.Instance.OnLevelCompleted();


        });
        restartLevel.onClick.AddListener(() =>
        {
            //GameManager.Instance.AddLevel(-1);
            
            MahjongGameManager2D.Instance.ResetLevel();
            UIManager.Instance.CloseUI(panelPath);
        });
        confirmButton.onClick.AddListener(() =>
        {
            DataManager.Instance.SetPlayerDefualtData(PlayerDefualtDataType.Level, 1);
            DataManager.Instance.SetPlayerDefualtData(PlayerDefualtDataType.LevelConfigPath, 0);
            DataManager.Instance.ResetAllLevelData();
            GameManager.Instance.ChangeLevel(1);
            UIManager.Instance.CloseAllPanel();
            SceneLoader.Instance.LoadScene("InitialScene");
            //MahjongGameManager2D.Instance.ResetLevel();
        });

        CoinRewardClaimButton();
        //backHomeButton.onClick.AddListener(() =>
        //{
        //    MahjongGameManager2D.Instance.StopAllCoroutines();
        //    UIManager.Instance.CloseUI(UIPanelPathSet.PauseButtonPanel);
        //    UIManager.Instance.CloseAllPanel();
        //    SceneLoader.Instance.LoadScene("MainScene");
        //});


    }
    IEnumerator ButtonOnPressedAnim()
    {
        float appearTime = 0.2f;
        Vector2 originScale = transform.localScale;
        Vector2 targetScale = transform.localScale*1.1f;
        //transform.localScale = Vector2.zero;
        LeanTween.scale(gameObject, targetScale, appearTime).setEaseInOutElastic().setIgnoreTimeScale(true);
        yield return new WaitForSecondsRealtime(appearTime);
        
    }
    public void BreathVFX(GameObject obj)
    {
        Vector2 originScale = obj.transform.localScale;
        Vector2 targetScale = originScale * 1.2f;
        float animTime = 1f;
        LeanTween.scale(obj, targetScale, animTime).setLoopPingPong().setIgnoreTimeScale(true);
    }
    IEnumerator CheckIsEmergeAnimComplete()
    {
        perfectIcon.gameObject.SetActive(false);
        perfectSpineAnim.gameObject.SetActive(false);
        //if (LevelManager.Instance.isPerfect)
        //{
        //    perfectIcon.gameObject.SetActive(true);
        //    StartCoroutine(PerfectIconAnim());
        //}
        //else
        //{
        //    perfectSpineAnim.gameObject.SetActive(true);
        //    perfectSpineAnim.AnimationState.SetAnimation(0, "idle", false);
        //}
        //if (GameManager.Instance.levelIndex >= GameManager.Instance.AllLevelNumberCount())
        //{
        //    nextLevel.gameObject.SetActive(false);
        //}
        //else
        //{
        //    nextLevel.gameObject.SetActive(true);
        //}
            Spine.Animation emerge = skeletonGraphic.Skeleton.Data.FindAnimation("emerge");
        TrackEntry track_Emerge = skeletonGraphic.AnimationState.SetAnimation(0, emerge, false);
        //skeletonGraphic.AnimationState.GetCurrent(0);
        Spine.Animation idle= skeletonGraphic.Skeleton.Data.FindAnimation("idle");
        while (!track_Emerge.IsComplete)
        {
            yield return null;
        }
        skeletonGraphic.AnimationState.SetAnimation(0, idle, true);
        


        yield return null;
        //if (GameManager.Instance.levelIndex >= GameManager.Instance.AllLevelNumberCount())
        //{
            
        //    yield return new WaitForSecondsRealtime(1f);
        //    UIManager.FindDeepChild(transform, "ThankYouForPlaying").gameObject.SetActive(true);
        //}
    }
    IEnumerator PerfectIconAnim()
    {
        float animTime = 0.2f;
        perfectIcon.GetComponent<RectTransform>().anchoredPosition = originPerfectIconPosition;
        Vector2 pos = perfectIcon.GetComponent<RectTransform>().anchoredPosition;
        Vector2 targetPos = pos + new Vector2(0, 50);
        Vector2 targetScale = new Vector2(3f, 3f);
        Color originColor = perfectIcon.GetComponent<Image>().color;
        perfectIcon.transform.localScale = Vector2.zero;
        yield return new WaitForSecondsRealtime(0.5f);

        perfectIcon.GetComponent<Image>().color = new Color(originColor.r, originColor.g, originColor.b, 0.5f);
        LeanTween.move(perfectIcon.GetComponent<RectTransform>(), targetPos, animTime).setEaseOutQuad().setIgnoreTimeScale(true);
        LeanTween.scale(perfectIcon, targetScale,animTime).setEaseOutQuad().setIgnoreTimeScale(true);
        yield return new WaitForSecondsRealtime(animTime);
        yield return new WaitForSecondsRealtime(0.15f);
        CameraShakeManager.Shake(0.1f, 1, 1);
        LeanTween.alpha(perfectIcon.GetComponent<RectTransform>(), 1f, 0.1f).setIgnoreTimeScale(true);
            
        LeanTween.scale(perfectIcon, Vector2.one, 0.1f).setEaseInQuart().setIgnoreTimeScale(true);
    }
    public override void OnOpen(params object[] args)
    {
        base.OnOpen(args);
        
        normalCollectButton.interactable = true;
        adCollectButton.interactable = true;
        normalCollectButton_NoAD.interactable = true;
        //restartLevel.gameObject.SetActive(false);
        UIManager.FindDeepChild(transform, "ThankYouForPlaying").gameObject.SetActive(false);
        levelIndexText.text =$"Level {GameManager.Instance.levelIndex}" ;
        SetMutiplierPanelShow();
        SetCoinAmount();
        
        //    StartCoroutine(CheckIsEmergeAnimComplete());
        StartCoroutine(AppearAnim());
        if (GameManager.Instance.levelIndex >= GameManager.Instance.AllLevelNumberCount())
        {
            nextLevel.gameObject.SetActive(false);
        }
        else
        {
            nextLevel.gameObject.SetActive(true);
            StartCoroutine(NextButtonAnim());
        }
        SetBreathObjs();
        //UIManager.Instance.CloseUI(UIPanelPathSet.PauseButtonPanel);

    }
    private void SetBreathObjs()
    {
        LeanTween.cancel(adRewardText.gameObject);
        
        LeanTween.cancel(normalCollectText_NoAD.gameObject);
        adRewardText.transform.localScale = Vector3.one;
        normalCollectText_NoAD.transform.localScale = Vector3.one;
        BreathVFX(adRewardText.gameObject);
        BreathVFX(normalCollectText_NoAD.gameObject);
    }
    private void SetMutiplierPanelShow()
    {
        if (GameManager.Instance.levelIndex >= 10)
        {
            coinClaimPanel.SetActive(true);
            coinClaimPanel_NoAD.SetActive(false);
        }
        else
        {
            coinClaimPanel.SetActive(false);
            coinClaimPanel_NoAD.SetActive(true);
        }
    }
    private void SetCoinAmount()
    {
        if (GameManager.Instance.GetCurrentLevelConfig().levelName == "Special Level")
        {
            baseLevelGold = 200;

        }
        else
        {
            baseLevelGold = 100;
            
        }
        normalCollectText.text = $"+{baseLevelGold}";
        normalCollectText_NoAD.text = $"+{baseLevelGold}";
        if (multiplierSlider != null)
        {
            multiplierSlider.SetupTiers(baseLevelGold);
        }
    }
    IEnumerator NextButtonAnim()
    {
        Vector2 targetScale = new Vector2(1.2f, 1.2f);
        nextLevel.transform.localScale = Vector2.one;
        float animTime = 0.8f;
        LeanTween.scale(nextLevel.gameObject, targetScale, animTime).setEaseInOutQuad().setIgnoreTimeScale(true);
        yield return new WaitForSecondsRealtime(animTime);
        LeanTween.scale(nextLevel.gameObject, Vector2.one, animTime).setEaseInOutQuad().setIgnoreTimeScale(true);
        yield return new WaitForSecondsRealtime(animTime);
        StartCoroutine(NextButtonAnim());
    }
    IEnumerator AppearAnim()
    {
        if (victoryAnim_spine != null)
        {
            victoryAnim_spine.gameObject.SetActive(false);
        }

            float appearTime = 0.7f;
        Vector2 targetScale = contentPanel.transform.localScale;
        contentPanel.transform.localScale = Vector2.zero;
        LeanTween.scale(contentPanel, targetScale, appearTime).setEaseInOutElastic().setIgnoreTimeScale(true);

        
        if( victoryAnim_spine!=null)
        {
            victoryAnim_spine.gameObject.SetActive(true);
            victoryAnim_spine.AnimationState.SetAnimation(0, "animation", false);
            victoryAnim_spine.AnimationState.AddAnimation(0, "title_loop", true, 0);
        }
        yield return new WaitForSecondsRealtime(appearTime / 2);
        yield return new WaitForSecondsRealtime(1.5f);
        if (GameManager.Instance.levelIndex >= GameManager.Instance.AllLevelNumberCount())
        {

            yield return new WaitForSecondsRealtime(1f);
            
            UIManager.FindDeepChild(transform, "ThankYouForPlaying").gameObject.SetActive(true);
        }
        //StartCoroutine(CheckIsEmergeAnimComplete());
    }

    #region Slider Reward
    public void CoinRewardClaimButton()
    {
        normalCollectButton.onClick.RemoveAllListeners();
        adCollectButton.onClick.RemoveAllListeners();
        normalCollectButton_NoAD.onClick.RemoveAllListeners();
        normalCollectButton.onClick.AddListener(() => {
            CollectGold(baseLevelGold);
            normalCollectButton.interactable = false;
            adCollectButton.interactable = false;
            //AdManager.Instance.OnLevelCompleted();
        });

        adCollectButton.onClick.AddListener(() => {

            // 2. 如果没道具，启动带重试的广告协程
            if (_adRetryCoroutine != null) StopCoroutine(_adRetryCoroutine);
            _adRetryCoroutine = StartCoroutine(TryShowAdWithRetry(10, 0.5f));
            normalCollectButton.interactable = false;
            adCollectButton.interactable = false;
            multiplierSlider.StopMoving();
        });

        normalCollectButton_NoAD.onClick.AddListener(() => {
            CollectGold(baseLevelGold);
            normalCollectButton_NoAD.interactable = false;
        });
    }

    // 统一的领取金币并关闭页面方法
    private void CollectGold(int amount)
    {
        
        // TODO: 调用你的 DataManager 增加金币
        // DataManager.Instance.AddGold(amount); 

        //// 领取完后执行原有的 NextLevel 逻辑或关闭 UI
        StartCoroutine(ClaimMoneySequence(amount));
    }
    IEnumerator ClaimMoneySequence(int amount)
    {
        AddMoney(amount);
        yield return new WaitForSeconds(0.1f);
        GameObject coinCliamPanelObj = Instantiate(coinClaimPanelPrefab, UIManager.Instance.transform.Find("Top").transform);
        CoinClaimPanel panelScr = coinCliamPanelObj.GetComponent<CoinClaimPanel>();
        panelScr.OnPanelShow(amount);
        ExcuteNextLevel();
    }
    void AddMoney(int amount)
    {
        DataManager.Instance.AddPlayerDefualtData(PlayerDefualtDataType.Money, amount);
        Debug.Log($"玩家获得了 {amount} 金币");
    }
    public void ExcuteNextLevel()
    {
        MahjongGameManager2D.Instance.StopAllCoroutines();
        GameManager.Instance.AddLevel(1);
        UIManager.Instance.CloseUI(panelPath);
        MahjongGameManager2D.Instance.ResetLevel();
        AdManager.Instance.OnLevelCompleted();
    }
    public void OnCancelAdLoading()
    {
        if (_adRetryCoroutine != null)
        {
            StopCoroutine(_adRetryCoroutine);
            _adRetryCoroutine = null;
            Debug.Log("[Ads] 玩家主动取消了广告加载");
            normalCollectButton.interactable = true;
            adCollectButton.interactable = true;
            multiplierSlider.StartMoving();
            // 如果你有加载动画或转圈，在这里关闭它
            //GetComponentInParent<GameWinPanel>().SwitchADLoadingPanel(false, true);
        }
    }

    private IEnumerator TryShowAdWithRetry(int maxRetries, float delay)
    {
        int currentTry = 0;
        bool isSuccess = false;

        int targetMaxGold = multiplierSlider.GetCurrentMaxGold();
        float multiplier = (float)targetMaxGold / baseLevelGold;
        int finalGold = Mathf.RoundToInt(baseLevelGold * multiplier);

        // 显示等待界面/转圈 UI
        if (GetComponentInParent<GameWinPanel>() != null)
        {

            GetComponentInParent<GameWinPanel>().SwitchADLoadingPanel(true, false, OnCancelAdLoading);
        }

        while (currentTry < maxRetries && !isSuccess)
        {
            currentTry++;
            bool waitCallback = true;

            AdManager.Instance.ShowRewardAd(
                "WinPanel_Multiplier",
                onSuccess: () => {
                    isSuccess = true;
                    waitCallback = false;
                    CollectGold(finalGold);
                },
                onFail: () => {
                    waitCallback = false;
                }
            );

            // 等待 SDK 回调
            yield return new WaitUntil(() => !waitCallback);

            if (isSuccess) break;

            if (currentTry < maxRetries)
            {
                yield return new WaitForSeconds(delay);
            }
        }

        if (!isSuccess)
        {
            Debug.Log("广告加载结束（失败或已达重试上限）");
        }

        // 无论成功还是失败，最后都要清理引用并关闭 UI
        _adRetryCoroutine = null;
        if (GetComponentInParent<GameWinPanel>() != null)
        {
            if (isSuccess)
            {
                GetComponentInParent<GameWinPanel>().SwitchADLoadingPanel(false, false);
            }
            else
            {
                GetComponentInParent<GameWinPanel>().SwitchADLoadingPanel(false, true);
                normalCollectButton.interactable = true;
                adCollectButton.interactable = true;
                multiplierSlider.StartMoving();
            }

        }
    }
    void Update()
    {
        if (multiplierSlider != null && adRewardText != null)
        {
            int targetMaxGold = multiplierSlider.GetCurrentMaxGold();
            float multiplier = (float)targetMaxGold / baseLevelGold;
            //adRewardText.text = $"Collect x{multiplier:F1}"; // 例如显示 "Collect x5.0"
            adRewardText.text = $"+{targetMaxGold}"; // 例如显示 "Collect x5.0"
        }
    }
    #endregion
    public override void OnPause()
    {
        base.OnPause();
    }

    public override void OnResume()
    {
        base.OnResume();
        
    }

    public override void OnClose()
    {
        base.OnClose();
        
        StopAllCoroutines();
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
    }
    #region Animation
    //public int BreathVFX(GameObject obj)
    //{
    //    Vector2 originScale = obj.transform.localScale;
    //    Vector2 targetScale = originScale * 1.2f;
    //    float animTime = 1f;
    //    return LeanTween.scale(obj, targetScale, animTime).setLoopPingPong().setIgnoreTimeScale(true).id;
    //}

    #endregion
    #region AD Loading
    public void SwitchADLoadingPanel(bool turnOn, bool isDelay = false, Action task = null)
    {
        adLoadingCancelButton.onClick.RemoveAllListeners();
        adLoadingCancelButton.onClick.AddListener(() =>
        {
            
                //undoButtonScr.OnCancelAdLoading();
                //expansionButtonScr.OnCancelAdLoading();
                //skipLevelButton.OnCancelAdLoading();
                task?.Invoke();
                SwitchADLoadingPanel(false);
           
        });
        if (!isDelay)
        {
            adLoadingPanel.SetActive(false);
        }
        adLoadingCancelButton.gameObject.SetActive(false);
        if (turnOn == true)
        {
            adLoadingPanel.SetActive(true);
            loadingTextCoroutine = StartCoroutine(LoadingTextSequence());
        }
        else
        {
            if (loadingTextCoroutine != null)
            {
                StopCoroutine(loadingTextCoroutine);
            }
            if (isDelay)
            {

                adLoadingText.text = "Loading Failed!";

                StartCoroutine(LoadingPanelCloseDelay());
            }

        }
    }
    IEnumerator LoadingPanelCloseDelay()
    {
        yield return new WaitForSeconds(0.7f);
        adLoadingPanel.SetActive(false);
    }
    IEnumerator LoadingTextSequence()
    {
        adLoadingText.text = "AD Loading.";
        yield return new WaitForSeconds(0.3f);
        adLoadingText.text = "AD Loading..";
        yield return new WaitForSeconds(0.3f);
        adLoadingText.text = "AD Loading...";
        yield return new WaitForSeconds(0.3f);
        adLoadingCancelButton.gameObject.SetActive(true);
        loadingTextCoroutine = StartCoroutine(LoadingTextSequence());

    }
    #endregion
}
