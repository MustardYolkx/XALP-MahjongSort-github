using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

public class SettingPanel : BasePanel
{
    private static string uiName = "SettingPanel";
    private Button backButton;
    public Slider bgmVolume;
    public Slider sfxVolume;
    public Toggle isMusicOn;
    public Toggle isVibrationOn;
    public Toggle adTest;

    public GameObject musicLine;
    public GameObject musicPoint;

    public GameObject vibrateLine;
    public GameObject vibratePoint;
    //public override UILayer Layer =>  UILayer.PopUp;
    public override void OnClose()
    {
        base.OnClose();
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
    }

    public override void OnInit(AsyncOperationHandle handle)
    {
        base.OnInit(handle);
        bgmVolume.value = AudioManager.Instance.GetBGMVolume();
        sfxVolume.value = AudioManager.Instance.GetSFXVolume();
        isMusicOn.enabled = AudioManager.Instance.IsBGMEnabled();
        
        MusicTurnOn(isMusicOn.enabled);
        
        isVibrationOn.enabled = AudioManager.Instance.GetCurrentVibrationState();
        VibrateTurnOn(isVibrationOn.enabled);
        if (adTest != null)
        {
            adTest.onValueChanged.AddListener((bool isOn) =>
            {
                AdManager.Instance.isTestMode = isOn;
                AdManager.Instance.SetJumpAD(AdManager.Instance.isTestMode);

            });
        }
        
        isVibrationOn.onValueChanged.AddListener((bool isOn) =>
        {
            AudioManager.Instance.SetVibrateSwitch(isOn);
            VibrateTurnOn(isOn);
            
        });
        isMusicOn.onValueChanged.AddListener((bool isOn) =>
        {
            AudioManager.Instance.SetBGMEnabled(isOn);
            AudioManager.Instance.SetSFXEnabled(isOn);
            MusicTurnOn(isOn);
        });

        bgmVolume.onValueChanged.AddListener((float volume) =>
        {
            AudioManager.Instance.SetBGMVolume(volume);
        });
        sfxVolume.onValueChanged.AddListener((float volume) =>
        {
            AudioManager.Instance.SetSFXVolume(volume);
        });
    }
    public void MusicTurnOn(bool turnOn)
    {
        musicLine.SetActive(!turnOn);
        musicPoint.SetActive(turnOn);
    }
    public void VibrateTurnOn(bool turnOn)
    {
        vibrateLine.SetActive(!turnOn);
        vibratePoint.SetActive(turnOn);
    }

    public override void OnOpen(params object[] args)
    {
        base.OnOpen(args);

    }

    public override void OnPause()
    {
        base.OnPause();
    }

    public override void OnResume()
    {
        base.OnResume();
    }

    // Start is called before the first frame update
    public void ResetSkinData()
    {
         DataManager.Instance.ResetAllTileSkinData();
        DataManager.Instance.ResetAllWallPaperSkinData();
        GameManager.Instance.SetAllTilesSkin(0);
        MahjongGameManager2D.Instance.SetWallPaper(0);
    }
    public void ResetDaliyADTimeCounter()
    {
        PlayerPrefs.DeleteKey("LastClaimTimestamp_DailyADAward_Money");
        PlayerPrefs.DeleteKey("TodayClaimCount_DailyADAward_Money");
    }

    public void AddMoney()
    {
        DataManager.Instance.AddPlayerDefualtData(PlayerDefualtDataType.Money, 1000);
    }
}
