using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

public class LevelSelectPanel : BasePanel
{
    public GameObject container;
    public GameObject selectButton;
    public override void OnInit(AsyncOperationHandle handle)
    {
        base.OnInit(handle);
        
        
    }
    public void GenerateLevels()
    {
        if (container.transform.childCount > 0)
        {
            foreach (Transform child in container.transform)
            {
                Destroy(child.gameObject);
            }
        }

        //for (int i = 0; i < GameManager.Instance.levelList_SO.levels.Count; i++)
        //{
        //    foreach (MahjongSortGame2D.LevelInfo level in GameManager.Instance.levelList_SO.levels)
        //    {
        //        if (level.levelIndex == i + 1)
        //        {
        //            GameObject selButton = Instantiate(selectButton, container.transform);
        //            selButton.GetComponent<LevelSelectButton>().OnSelectButtonInit(level.levelIndex);
        //            break;
        //        }

        //    }
        //}
        for (int i = 0; i < GameManager.Instance.levelDataDict.Count; i++)
        {
            if (GameManager.Instance.levelDataDict.TryGetValue(i + 1, out LevelConfig config))
            {
                GameObject selButton = Instantiate(selectButton, container.transform);
                selButton.GetComponent<LevelSelectButton>().OnSelectButtonInit(config.levelIndex);
                
            }
           
        }
    }
    public override void OnOpen(params object[] args)
    {
        base.OnOpen(args);
        GenerateLevels();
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
