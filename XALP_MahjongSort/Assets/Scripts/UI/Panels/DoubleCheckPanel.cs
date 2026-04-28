using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

public class DoubleCheckPanel : MonoBehaviour
{
    public Button confirmButton;
    public Button cancelButton;

    public TextMeshProUGUI showText;
    public void OnDoubleCheckPanelShow(Action task,string text)
    {
        showText.text = text;

        confirmButton.onClick.AddListener(() =>
        {
            task.Invoke();
            Destroy(gameObject);
        });
        cancelButton.onClick.AddListener(() =>
        {
            Destroy(gameObject);
        });

    }
  

}
