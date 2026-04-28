using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

public class PausePanel_UIPanel : BasePanel
{
    private static string uiName = "PausePanel";
    private Button backButton;
    private Button restartButton;

    private TextMeshProUGUI levelIndexText;
    
    public override void OnClose()
    {
        base.OnClose();
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
    }

    public override void OnInit(AsyncOperationHandle handle)
    {
        base.OnInit(handle);
        backButton = UIManager.Instance.GetChildObj<Button>(this.transform, "BackButton");
        levelIndexText = UIManager.FindDeepChild(transform, "LevelIndex").gameObject.GetComponent<TextMeshProUGUI>();
        
        backButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            MahjongGameManager2D.Instance.StopAllCoroutines();
            //UIManager.Instance.CloseUI(UIPanelPathSet.PauseButtonPanel);
            UIManager.Instance.CloseAllPanel();
            SceneLoader.Instance.LoadScene("MainScene");

        });
        restartButton = UIManager.Instance.GetChildObj<Button>(this.transform, "RestartButton");
        restartButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            MahjongGameManager2D.Instance.ResetLevel();
        });
    }

    public override void OnOpen(params object[] args)
    {
        base.OnOpen(args);
        
        levelIndexText.text = $"Level {GameManager.Instance.levelIndex}";
        if (DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Level) <= 1)
        {
            backButton.gameObject.SetActive(false);
        }
    }

    public override void OnPause()
    {
        base.OnPause();
    }

    public override void OnResume()
    {
        base.OnResume();
    }

    // Start is called before the first frame update
   

}
