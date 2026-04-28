using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanelInfo 
{
    //// 建议使用字符串常量或枚举来管理 UI 路
    //    public const string MainMenu = "UI/Prefabs/MainMenuPanel";
    //    public const string Settings = "UI/Prefabs/SettingsPanel";
    //    public const string Popup = "UI/Prefabs/CommonPopup";
    private string uiName;
    public string UIName { get => uiName; }
    //private string uiPath = "Asset/GameAssets/UIPanels/";
    //public string UIPath { get => uiPath; }


    public PanelInfo(string ui_path, string ui_name)
    {
        uiName = ui_name;
        //uiPath = ui_path;
    }
}

