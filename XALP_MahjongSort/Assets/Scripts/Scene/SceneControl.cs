using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneControl:MonoBehaviour
{

    private static SceneControl instance;
    public static SceneControl Instance
    {
        get { return instance; }
    }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        SceneLoader.Instance.OnSceneLoadComplete += OnSceneActionStart;
        Invoke("StartSceneAction", 0.1f);
        //StartSceneAction();
    }

    private void OnSceneActionStart(SceneLoader loader)
    {
        StartSceneAction();
    }

    public void StartSceneAction()
    {
        if(SceneManager.GetActiveScene().name == "MainScene")
        {
            
                UIManager.Instance.OpenUI<BasePanel>(UIPanelPathSet.MainScenePanel);
                // ≤•∑≈÷˜≤Àµ•±≥æ∞“Ù¿÷
                AudioManager.Instance.PlayBGM("MainMenu");
                Time.timeScale = 1.0f;
            
           
        }
        if (SceneManager.GetActiveScene().name == "InitialScene")
        {

            if (DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Level) <= 1)
            {
                StartCoroutine(LoadDelay());
                return;
            }
            SceneLoader.Instance.LoadScene("LevelScene");                
            
        }
        if (SceneManager.GetActiveScene().name == "LevelScene")
        {
            
            AudioManager.Instance.PlayBGM("GamePlay");
            
        }
    }

    IEnumerator LoadDelay()
    {
        yield return new WaitForSecondsRealtime(1f);
        
        GameManager.Instance.levelIndex = 1;
        SceneLoader.Instance.LoadScene("LevelScene");
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
