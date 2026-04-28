using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MoneyShowUI : MonoBehaviour
{
    public TextMeshProUGUI moneyShowText;
    private int currentMoneyStartAmount;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddMoney(int addAmount,Action onChangeComplete)
    {
        StartCoroutine(AddMoneySequence(addAmount,onChangeComplete));

    }
    public void Init(int addAmount)
    {
        int playerData = DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Money);

        currentMoneyStartAmount = playerData - addAmount;
        moneyShowText.text = currentMoneyStartAmount.ToString();
        
    }
    IEnumerator AddMoneySequence(int moneyAmount, Action onChangeComplete)
    {
        //Init(moneyAmount);
        int targetAmount = currentMoneyStartAmount + moneyAmount;
        int amountInterval = 10;
        float animTime = 0.8f;
        LeanTween.value(currentMoneyStartAmount, targetAmount, animTime).setEaseOutSine().setOnUpdate((float op) =>
        {
            UpdateText(((int)op));
        });
        //while (currentMoneyStartAmount < targetAmount)
        //{
        //    if (currentMoneyStartAmount + amountInterval < targetAmount)
        //    {
        //        currentMoneyStartAmount += 100;
        //    }
        //    else
        //    {
        //        currentMoneyStartAmount = targetAmount;
        //    }
        //    UpdateText(currentMoneyStartAmount);
        //    yield return new WaitForSeconds(0.05f);
        //}
        yield return new WaitForSeconds(animTime);
        currentMoneyStartAmount = DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Money);
        UpdateText(currentMoneyStartAmount);
        yield return new WaitForSeconds(0.3f);
        onChangeComplete.Invoke();
    }
    
    private void UpdateText(int amount)
    {
        moneyShowText.text = amount.ToString();
    }
}
