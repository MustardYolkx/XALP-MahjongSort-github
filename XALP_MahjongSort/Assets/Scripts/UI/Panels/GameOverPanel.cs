using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

public class GameOverPanel : BasePanel
{
    [HideInInspector] public Button nextLevel;
    [HideInInspector] public Button restartLevel;
    private TextMeshProUGUI levelIndexText;
    private Button backHomeButton;
    //[HideInInspector] public SkeletonGraphic skeletonGraphic;
    private string panelPath;
    private bool isOpen;
    private Vector2 originRetryButtonScale;
    public override void OnInit(AsyncOperationHandle handle)
    {
        base.OnInit(handle);
        //string defaultPath = UIPanelPathSet.DefaultPath;
        //string gameWinPanelPath = $"{defaultPath}GameOverPanel_{LevelManager.Instance.levelName}.prefab";

        //panelPath = gameWinPanelPath;

        //levelIndexText = UIManager.FindDeepChild(transform, "LevelIndex").gameObject.GetComponent<TextMeshProUGUI>();

        //restartLevel = UIManager.FindDeepChild(transform, "RestartButton").gameObject.GetComponent<Button>();
        //backHomeButton = UIManager.FindDeepChild(transform, "BackHomeButton").gameObject.GetComponent<Button>();

        ////skeletonGraphic = UIManager.FindDeepChild(transform, "HamburgerSpineAnim").gameObject.GetComponent<SkeletonGraphic>();
        //originRetryButtonScale = restartLevel.transform.localScale;
        //restartLevel.onClick.AddListener(() =>
        //{
        //    LevelManager.Instance.RestartGame();

        //    UIManager.Instance.CloseUI(panelPath);
        //});
       
        //backHomeButton.onClick.AddListener(() =>
        //{
        //    LevelManager.Instance.StopAllCoroutines();
        //    UIManager.Instance.CloseUI(UIPanelPathSet.PauseButtonPanel);
        //    UIManager.Instance.CloseAllPanel();
        //    SceneLoader.Instance.LoadScene("MainScene");
        //});


    }
    IEnumerator ButtonOnPressedAnim()
    {
        float appearTime = 0.2f;
        Vector2 originScale = transform.localScale;
        Vector2 targetScale = transform.localScale * 1.1f;
        //transform.localScale = Vector2.zero;
        LeanTween.scale(gameObject, targetScale, appearTime).setEaseInOutElastic().setIgnoreTimeScale(true);
        yield return new WaitForSecondsRealtime(appearTime);

    }
    //IEnumerator CheckIsEmergeAnimComplete()
    //{

    //    Spine.Animation emerge = skeletonGraphic.Skeleton.Data.FindAnimation("emerge");
    //    TrackEntry track_Emerge = skeletonGraphic.AnimationState.SetAnimation(0, emerge, false);
    //    //skeletonGraphic.AnimationState.GetCurrent(0);
    //    Spine.Animation idle = skeletonGraphic.Skeleton.Data.FindAnimation("idle");
    //    while (!track_Emerge.IsComplete)
    //    {
    //        yield return null;
    //    }
    //    skeletonGraphic.AnimationState.SetAnimation(0, idle, true);
    //}
    public override void OnOpen(params object[] args)
    {
        base.OnOpen(args);
        
            restartLevel.gameObject.SetActive(true);
        levelIndexText.text = $"Level {GameManager.Instance.levelIndex}";
        
        //if (GameManager.Instance.levelIndex == GameManager.Instance.AllLevelNumberCount())
        //{
        //    nextLevel.gameObject.SetActive(false);
        //}
        //StartCoroutine(CheckIsEmergeAnimComplete());

            isOpen = true;
            AudioManager.Instance.PlaySFX("LevelFailed");
            StartCoroutine(AppearAnim());
        

    }
    public void BreathVFX(Vector2 origin_Scale, GameObject obj)
    {
        Vector2 originScale = obj.transform.localScale;
        Vector2 targetScale = originScale * 1.2f;
        float animTime = 1f;
        LeanTween.scale(obj, targetScale, animTime).setLoopPingPong().setIgnoreTimeScale(true);
    }
    IEnumerator AppearAnim()
    {
        float appearTime = 0.7f;
        Vector2 targetScale = transform.localScale;
        transform.localScale = Vector2.zero;
        LeanTween.scale(gameObject, targetScale, appearTime).setEaseInOutElastic().setIgnoreTimeScale(true);
        yield return new WaitForSecondsRealtime(appearTime);
        BreathVFX(originRetryButtonScale,restartLevel.gameObject);
        //StartCoroutine(CheckIsEmergeAnimComplete());
    }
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
       
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
    }
}
