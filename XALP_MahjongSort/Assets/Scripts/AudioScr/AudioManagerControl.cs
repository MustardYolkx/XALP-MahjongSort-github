using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 音频管理器使用示例
/// </summary>
public class AudioManagerExample : MonoBehaviour
{
    [Header("背景音乐")]
    public AudioClip mainMenuBGM;
    public AudioClip gamePlayBGM;
    

    [Header("音效")]
    public AudioClip buttonClickSFX;
    public AudioClip selectTileSFX;
    public AudioClip placeMahjongTileSFX;
    public AudioClip slotCompleteSFX;
    public AudioClip containerCompleteSFX;
    public AudioClip jetSFX;
    public AudioClip levelCompleteSFX;
    public AudioClip hiddenTileShowSFX;
    public AudioClip timeOutSFX;
    public AudioClip levelFailedSFX;
    public AudioClip levelStartSFX;
    void Start()
    {
        // 添加背景音乐到管理器
        if (mainMenuBGM != null)
            AudioManager.Instance.AddBGM("MainMenu", mainMenuBGM);
        if (gamePlayBGM != null)
            AudioManager.Instance.AddBGM("GamePlay", gamePlayBGM);
        

        // 添加音效到管理器
        if (buttonClickSFX != null)
            AudioManager.Instance.AddSFX("ButtonClick", buttonClickSFX);
        if (placeMahjongTileSFX != null)
            AudioManager.Instance.AddSFX("PlaceMahjongTile", placeMahjongTileSFX);
        if (slotCompleteSFX != null)
            AudioManager.Instance.AddSFX("SlotComplete", slotCompleteSFX);
        if (containerCompleteSFX != null)
            AudioManager.Instance.AddSFX("ContainerComplete", containerCompleteSFX);
        if (selectTileSFX != null)
            AudioManager.Instance.AddSFX("SlectTile", selectTileSFX);
        if (levelCompleteSFX != null)
            AudioManager.Instance.AddSFX("LevelComplete", levelCompleteSFX);
        if (hiddenTileShowSFX != null)
            AudioManager.Instance.AddSFX("HiddenTileShow", hiddenTileShowSFX);
        if (jetSFX != null)
            AudioManager.Instance.AddSFX("Jet", jetSFX);
        if (timeOutSFX != null)
            AudioManager.Instance.AddSFX("TimeOut", timeOutSFX);
        if (levelFailedSFX != null)
            AudioManager.Instance.AddSFX("LevelFailed", levelFailedSFX);
        if (levelStartSFX != null)
            AudioManager.Instance.AddSFX("LevelStart", levelStartSFX);
    }

    void Update()
    {
        // 1. 检测鼠标左键或手指触摸点击
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current == null)
            {
                return;
            }
            // 2. 检查点击的是否是 UI 物体
            GameObject clickedObj = EventSystem.current.currentSelectedGameObject;

            if (clickedObj != null)
            {
                // 3. 检查这个物体（或其父级）是否有 Button 组件
                Button btn = clickedObj.GetComponentInParent<Button>();
                if (btn != null && btn.interactable)
                {
                    OnButtonClick();
                }
            }
        }
    }
    //private void OnMouseDown()
    //{
    //    // 2. 检查点击的是否是 UI 物体
    //    GameObject clickedObj = EventSystem.current.currentSelectedGameObject;

    //    if (clickedObj != null)
    //    {
    //        // 3. 检查这个物体（或其父级）是否有 Button 组件
    //        Button btn = clickedObj.GetComponentInParent<Button>();
    //        if (btn != null && btn.interactable)
    //        {
    //            OnButtonClick();
    //        }
    //    }
    //}
    // UI按钮调用的方法示例
    public void OnButtonClick()
    {
        AudioManager.Instance.PlaySFX("ButtonClick");
    }

    public void OnBGMVolumeChanged(float value)
    {
        AudioManager.Instance.SetBGMVolume(value);
    }

    public void OnSFXVolumeChanged(float value)
    {
        AudioManager.Instance.SetSFXVolume(value);
    }

    public void OnBGMToggle(bool isOn)
    {
        AudioManager.Instance.SetBGMEnabled(isOn);
    }

    public void OnSFXToggle(bool isOn)
    {
        AudioManager.Instance.SetSFXEnabled(isOn);
    }
}