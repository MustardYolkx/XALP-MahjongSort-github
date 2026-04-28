using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialPanel : MonoBehaviour
{

    public GameObject slidePanel;
    public GameObject tapPanel;
    public GameObject fingerIcon;
    public GameObject tapFingerIcon;
    // Start is called before the first frame update
    void Start()
    {
        //slidePanel.SetActive(false);
        //tapPanel.SetActive(false);
        //LevelManager.Instance.OnTutorialStateChange += OnTutorialPhaseChange;
        //LevelManager.Instance.LeaveTutorial(true,false, false);
        //StartCoroutine(TutorialSequenceDelay(slidePanel));
    }

    private void OnTutorialPhaseChange()
    {
        //if (!LevelManager.Instance.isInTutorial_Slide && LevelManager.Instance.isInTutorial_Tap )
        //{
        //    //slidePanel.SetActive(false);
        //    StartCoroutine(PanelDisappear(slidePanel));
        //    StartCoroutine(TutorialSequenceDelay(tapPanel));
            

        //}
        //else if (!LevelManager.Instance.isInTutorial)
        //{
        //    //tapPanel.SetActive(false);
            
        //    StartCoroutine(PanelDisappear(tapPanel));
            
        //}
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnMouseDown()
    {
        
    }
    IEnumerator PanelDisappear(GameObject disappearObj)
    {
        float animTime = 0.6f;
        LeanTween.value(disappearObj, 1, 0, animTime).setOnUpdate((float val) => { disappearObj.GetComponent<CanvasGroup>().alpha = val; });
        yield return new WaitForSeconds(animTime);
        if(disappearObj == tapPanel)
        {
            StopAllCoroutines();
            Destroy(gameObject);
        }
    }
    IEnumerator FingerSlideAnim()
    {
        float animTime = 1f;
        Vector2 targetPos = fingerIcon.GetComponent<RectTransform>().anchoredPosition + new Vector2(400, 0);
        LeanTween.move(fingerIcon.GetComponent<RectTransform>(), targetPos, animTime).setLoopPingPong();
        yield return null;
    }
    IEnumerator FingerTapAnim()
    {
        float animTime = 0.4f;
        Vector2 origionPos = tapFingerIcon.GetComponent<RectTransform>().anchoredPosition;
        Vector2 targetPos = origionPos + new Vector2(20, -40);
        LeanTween.move(tapFingerIcon.GetComponent<RectTransform>(), targetPos, animTime).setEaseInOutQuad();
        yield return new WaitForSeconds(animTime);
        yield return new WaitForSeconds(0.3f);
        tapFingerIcon.GetComponent<RectTransform>().anchoredPosition = origionPos;
        StartCoroutine(FingerTapAnim());
    }
    IEnumerator TutorialSequenceDelay(GameObject obj)
    {
        float time = 3f;
        if (obj == slidePanel)
        {
            
        }
        else
        {
            
            time = 1f;
        }
        yield return new WaitForSeconds(time);
        
        obj.SetActive(true);
        if(obj == slidePanel)
        {
           StartCoroutine(FingerSlideAnim());
            //LevelManager.Instance.LeaveTutorial(true, true, false);
        }
        else
        {
            StartCoroutine(FingerTapAnim());
        }
        
    }

        
}
