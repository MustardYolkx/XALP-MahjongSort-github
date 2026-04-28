using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelMapButton : MonoBehaviour
{
    public Button selectButton;
    // Start is called before the first frame update
    void Start()
    {
        selectButton.onClick.AddListener(() =>
        {
            OnSelectButtonClick();
        });
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnSelectButtonClick()
    {
        if (selectButton != null)
        {
            UIManager.Instance.OpenUI<BasePanel>(UIPanelPathSet.LevelSelectPanel);
        }
    }
}
