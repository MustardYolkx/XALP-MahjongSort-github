using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

public class MainGameScenePanel : BasePanel
{

    public Button levelButton;
    public TextMeshProUGUI levelNumber;
    public SkeletonGraphic skeletonAnim;

    private int level_Index;
    public GameObject levelButtonPanel;
    public override void OnInit(AsyncOperationHandle handle)
    {
        base.OnInit(handle);
        DataManager.Instance.OnDataLoad += OnPlayerDataLoad;
        levelButton = UIManager.FindDeepChild(transform, "LevelButton").GetComponent<Button>();
        levelNumber = UIManager.FindDeepChild(transform, "LevelNumber").GetComponent<TextMeshProUGUI>();
        levelButton.onClick.AddListener(() =>
        {
            //GameManager.Instance.levelIndex = level_Index;
            //UIManager.Instance.CloseUI(UIPanelPathSet.MainScenePanel);
            //GameManager.Instance.StartGame();

            UIManager.Instance.OpenUI<BasePanel>(UIPanelPathSet.LevelPanel);
        });
        StartCoroutine(LevelButtonBreathAnim());
    }
    IEnumerator LoadSceneSequence()
    {
        PlaySkeletonAnim("open");
        yield return new WaitForSeconds(2f);
        SceneLoader.Instance.LoadScene("AutoGenerateScene");
        UIManager.Instance.CloseUI(UIPanelPathSet.MainScenePanel);
    }
    private void Start()
    {
         //PlaySkeletonAnim("idle");
        StartCoroutine(LevelButtonBreathAnim());
    }

    IEnumerator LevelButtonBreathAnim()
    {
        Vector2 targetScaleMax = new Vector2(1.1f, 1.1f);
        Vector2 targetScaleMin = new Vector2(1f,1f);
        LeanTween.scale(levelButtonPanel, targetScaleMax, 1f).setEaseOutQuad();
        yield return new WaitForSeconds(1f);
        LeanTween.scale(levelButtonPanel, targetScaleMin, 1f).setEaseInOutSine();
        yield return new WaitForSeconds(1f);
        StartCoroutine(LevelButtonBreathAnim());
    }
    public void PlaySkeletonAnim(string anim_Name)
    {
        //Spine.Animation animName = skeletonAnim.Data.FindAnimation(anim_Name);

            if(anim_Name == "idle")
            {
                skeletonAnim.AnimationState.SetAnimation(0, anim_Name, true);

            }
            else
            {
                skeletonAnim.AnimationState.SetAnimation(0, anim_Name, false);
            }
        
    }
    private void OnPlayerDataLoad()
    {
        //SetLevelText();
    }

    public override void OnOpen(params object[] args)
    {
        base.OnOpen(args);
        SetLevelText();


    }
    public void SetLevelText()
    {
        string levelIndex = DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Level).ToString();
        level_Index = DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Level);
        //if (!GameManager.Instance.usePlayerData)
        //{
        //    levelIndex = GameManager.Instance.levelIndex.ToString();
        //    level_Index = GameManager.Instance.levelIndex;
        //}
        
        levelNumber.text = $"Level {levelIndex}";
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
        StopAllCoroutines();
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
    }

}
