using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class ResetDataButton : MonoBehaviour
{

    public Button resetButton;
    public bool isGoldFinger;
    // Start is called before the first frame update
    void Start()
    {
        
        resetButton.onClick.AddListener(() => {
            
            if (isGoldFinger)
            {
                DataManager.Instance.AddPlayerDefualtData(PlayerDefualtDataType.Item_Undo, 10);
                DataManager.Instance.AddPlayerDefualtData(PlayerDefualtDataType.Item_ExpansionContainer, 10);
            }
            else
            {
                DataManager.Instance.SetPlayerDefualtData(PlayerDefualtDataType.Level, 1);
                DataManager.Instance.SetPlayerDefualtData(PlayerDefualtDataType.LevelConfigPath, 0);
                DataManager.Instance.SetPlayerDefualtData(PlayerDefualtDataType.Item_Undo, 0);
                DataManager.Instance.SetPlayerDefualtData(PlayerDefualtDataType.Item_ExpansionContainer, 0);
                DataManager.Instance.ResetAllLevelData();
                GameManager.Instance.ChangeLevel(1);
                
                UIManager.Instance.CloseAllPanel();
                AdManager.Instance.ResetManager();
                SceneLoader.Instance.LoadScene("InitialScene");
                //MahjongGameManager2D.Instance.ResetLevel();
            }
        });
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnDestroy()
    {
        
    }
}
