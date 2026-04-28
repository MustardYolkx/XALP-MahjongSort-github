using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public enum ButtonType
{
    None,
    OpenUI,
    Close,
    GoBack,
    Restart,
}
public class UtilityButton_OpenUI : MonoBehaviour
{
    

    #region 按钮类型选择
    public ButtonType buttonType;
    // 定义一个字符串数组，包含你想要的选项
    private static readonly string[] AllUIPath = UIPanelPathSet.uiPathArray;

   
    // 使用 [StringInList] 属性，传入你的字符串数组
    // 尽管变量类型是 string，但在 Inspector 中它会显示为下拉菜单
    [StringInList(typeof(UIPanelPathSet),nameof(UIPanelPathSet.uiPathArray))]
    public string uiPath = AllUIPath[0]; // 默认值必须是列表中的一个
    public Dictionary<string, string> _allUIPath = new Dictionary<string, string>();
    #endregion

    public bool canPauseGame = false;
    public bool canContinueGame = false;
    private Button activeButton;
    private bool isOpen;
    private void Start()
    {

        activeButton = UIManager.Instance.GetChildComponent<Button>(transform);
        SetButtonListener();
    }

    private void SetButtonListener()
    {
        if (activeButton != null)
        {
            
            activeButton.onClick.AddListener(() =>
            {
                OnButtonClick();
            });
        }
    }
    private void SwitchButtonState()
    {
        if(isOpen) isOpen = false;
        else if (!isOpen) isOpen = true;
    }

    private void OnButtonClick()
    {
        if (canContinueGame)
        {
            if (MahjongGameManager2D.Instance != null)
            {
                MahjongGameManager2D.Instance.ContinueGame();
            }
        }
        if (canPauseGame)
        {
            if (MahjongGameManager2D.Instance != null)
            {
                MahjongGameManager2D.Instance.PauseGame();
            }
        }
        
        if (buttonType == ButtonType.OpenUI)
        {
            UIManager.Instance.OpenUI<BasePanel>(uiPath);
            //if(gameObject.name == "PauseButton")
            //{
            //    if (!isOpen)
            //    {
            //        UIManager.Instance.OpenUI<BasePanel>(uiPath);
            //    }
            //    else
            //    {
            //        UIManager.Instance.CloseUI(uiPath);
            //        MahjongGameManager2D.Instance.ContinueGame();
            //    }
            //}
            //else
            //{
            //    UIManager.Instance.OpenUI<BasePanel>(uiPath);
            //}

        }
        if (buttonType == ButtonType.GoBack)
        {
            UIManager.Instance.GoBack();
        }
        if (buttonType == ButtonType.Close)
        {
            UIManager.Instance.CloseUI(uiPath);
        }
        if (buttonType == ButtonType.Restart)
        {
            GameManager.Instance.BI.Track("level_end", new Dictionary<string, object>()
        {
            { "level_id", GameManager.Instance.levelIndex },
            { "level_state", "End_Retry" },
            {"level_attempts" ,DataManager.Instance.GetLevelData(GameManager.Instance.levelIndex).triedTimes },
            {"level_track" ,DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.LevelConfigPath) },
            { "level_playTime",MahjongGameManager2D.Instance.GetPlayTimeCounter().ToString("0") },
            { "level_moveTime",MahjongGameManager2D.Instance.GetMoveTimes() },
            {"undo_use_Total" ,DataManager.Instance.GetLevelData(GameManager.Instance.levelIndex).totalUndoUseTime },
            {"undo_use_CurrentTry" ,MahjongGameManager2D.Instance.GetUndoItemUseTime() },
            {"expansionContainer_Number" ,DataManager.Instance.GetLevelData(GameManager.Instance.levelIndex).expandedContainerCount },
        });

            Debug.Log("End_Retry" + MahjongGameManager2D.Instance.GetPlayTimeCounter().ToString("0"));
            GameManager.Instance.RestartLevel();    
        }
        SwitchButtonState();
    }

//#if UNITY_EDITOR
//    public void OnInspectorGUI()
//    {
        
//    }
//#endif
    }