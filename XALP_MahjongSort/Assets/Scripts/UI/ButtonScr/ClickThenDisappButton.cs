using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ClickThenDisappButton : MonoBehaviour
{

    public Button btn;
    // Start is called before the first frame update
    void Start()
    {
        btn = GetComponent<Button>();
    }

    private void OnEnable()
    {
        StartCoroutine(DelayAddListener());
    }
    IEnumerator DelayAddListener()
    {
        yield return new WaitForSecondsRealtime(1f);
        btn.onClick.AddListener(() =>
        {
            if (gameObject.transform.parent != null) 
            {
                gameObject.transform.parent.gameObject.SetActive(false);
            }
            else 
            {
                gameObject.SetActive(false);
            }
            btn.onClick.RemoveAllListeners();
        });
    }

    private void OnDisable()
    {
       
        
    }
}
