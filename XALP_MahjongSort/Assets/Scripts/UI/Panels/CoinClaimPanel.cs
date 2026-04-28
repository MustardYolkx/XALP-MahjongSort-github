using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

public class CoinClaimPanel : MonoBehaviour
{
   

    public GameObject coinObj;
    public SkeletonGraphic coinGraphic;
    
    public MoneyShowUI moneyShowUI;

    private Vector2 originMoneyPanelPos;
    
    public void OnPanelShow(int amount)
    {
        originMoneyPanelPos = moneyShowUI.GetComponent<RectTransform>().anchoredPosition;
        StartCoroutine(CoinAnimationSequence( amount));
    }
    IEnumerator CoinAnimationSequence( int amount)
    {
        moneyShowUI.Init(amount);

        MoneyPanelAppearAnim();
        int completeSequence = 0;
        int targetSequenceNumber = 1;
        coinObj.gameObject.SetActive(true);
        coinObj.transform.localScale = Vector3.zero;
        Vector3 targetScale = Vector3.one;
        float animTime = 0.2f;
        LeanTween.scale(coinObj, targetScale, animTime).setEaseInOutBounce();
        yield return new WaitForSeconds(animTime);
        SetMoneyShowPanel(amount, () => { completeSequence++; });
        if (coinGraphic != null)
        {
            string animName = "idle";
            float spineAnimTime = 0;
            Spine.Animation animation = coinGraphic.SkeletonData.FindAnimation(animName);
            if (animation != null) 
            {
                coinGraphic.AnimationState.SetAnimation(0, animation, false);
                spineAnimTime = coinGraphic.SkeletonData.FindAnimation(animName).Duration;
            }
            yield return new WaitForSeconds(spineAnimTime);
            coinObj.gameObject.SetActive(false);
            targetSequenceNumber++;
            completeSequence++;
        }
        while (completeSequence < targetSequenceNumber)
        {
            yield return null;
        }

        RectTransform moneyPanelRect = moneyShowUI.GetComponent<RectTransform>();
        //moneyPanelRect.anchoredPosition = originMoneyPanelPos;
        LeanTween.move(moneyPanelRect, originMoneyPanelPos + new Vector2(400, 0), 0.7f).setEaseOutSine();
        yield return new WaitForSeconds(0.7f);
        Destroy(gameObject);
    }

    private void MoneyPanelAppearAnim()
    {
        RectTransform moneyPanelRect = moneyShowUI.GetComponent<RectTransform>();
        moneyPanelRect.anchoredPosition = originMoneyPanelPos + new Vector2(400, 0);
        LeanTween.move(moneyPanelRect, originMoneyPanelPos, 0.7f).setEaseInOutElastic();
    }

   private void SetMoneyShowPanel(int amount,Action onChangeComplete)
    {
        moneyShowUI.AddMoney(amount, onChangeComplete);
    }
}
