using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 一键创建 UGUI 示例界面，适配 18:9 竖屏移动端；按 Tab 分模块，避免重叠。
/// </summary>
public static class KBMSDKExamplesMenu
{
    private const float RefWidth = 720f;
    private const float RefHeight = 1440f;
    private const float ButtonHeight = 52f;
    private const float ButtonSpacing = 14f;
    private const float Padding = 24f;
    private const int ButtonFontSize = 18;
    private const int SectionTitleFontSize = 17;
    private const float TabBarHeight = 100f;
    private const int TabFontSize = 19;

    [MenuItem("KBMSDK/Examples/Create UGUI Demo", false, 1000)]
    public static void CreateUGUIDemo()
    {
        var canvasGO = new GameObject("KBMSDK_UGUI_Demo_Canvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(RefWidth, RefHeight);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        canvasGO.AddComponent<GraphicRaycaster>();

        if (UnityEngine.Object.FindObjectOfType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

#if UNITY_ANDROID
        var initGO = new GameObject("Init");
        initGO.transform.SetParent(canvasGO.transform, false);
        AddComponentByTypeName(initGO, "AndroidCallbackMessage");
#endif

        var root = new GameObject("Root");
        root.transform.SetParent(canvasGO.transform, false);
        var rootRect = root.AddComponent<RectTransform>();
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;
        var rootLayout = root.AddComponent<VerticalLayoutGroup>();
        rootLayout.spacing = 0;
        rootLayout.padding = new RectOffset(0, 0, 0, 0);
        rootLayout.childControlHeight = false;
        rootLayout.childForceExpandHeight = false;
        rootLayout.childControlWidth = true;
        rootLayout.childForceExpandWidth = true;

        var tabBar = CreateTabBar(root.transform);
        var contentArea = CreateContentArea(root.transform);

#if UNITY_ANDROID
        var panelAccount = CreatePanel(contentArea.transform, "Panel_Account");
        CreateSection<LoginExample>(panelAccount.transform, "账号", new (string, string)[]
        {
            ("Login Guest", nameof(LoginExample.LoginGuest)),
            ("Login Google", nameof(LoginExample.LoginGoogle)),
            ("Login Facebook", nameof(LoginExample.LoginFacebook)),
        });
        var panelBilling = CreatePanel(contentArea.transform, "Panel_Billing");
        CreateSection<BillingExample>(panelBilling.transform, "付费", new (string, string)[]
        {
            ("Query Product", nameof(BillingExample.QueryProduct)),
            ("Purchase", nameof(BillingExample.Purchase)),
            ("Check Orders", nameof(BillingExample.CheckOrders)),
            ("Update Recent Purchase", nameof(BillingExample.UpdateRecentPurchase)),
        });
        var panelAds = CreatePanel(contentArea.transform, "Panel_Ads");
        CreateSection<AdsExample>(panelAds.transform, "广告", new (string, string)[]
        {
            ("激励视频", nameof(AdsExample.ShowRewardedAd)),
            ("Banner 底部", nameof(AdsExample.ShowBannerBottom)),
            ("Banner 顶部", nameof(AdsExample.ShowBannerTop)),
            ("隐藏 Banner", nameof(AdsExample.HideBanner)),
            ("销毁 Banner", nameof(AdsExample.DestroyBanner)),
            ("插屏", nameof(AdsExample.ShowInterstitial)),
            ("Get IDs", nameof(AdsExample.GetIds)),
        });
        var panelAnalytics = CreatePanel(contentArea.transform, "Panel_Analytics");
        CreateSection<AnalyticsExample>(panelAnalytics.transform, "埋点", new (string, string)[]
        {
            ("Track Example", nameof(AnalyticsExample.TrackExample)),
            ("Enable AutoTrack", nameof(AnalyticsExample.EnableAutoTrack)),
        });

        AddComponentByTypeName(root, "KBMSDKExampleInit");
        var binderType = Type.GetType("DemoBinder, Assembly-CSharp") ?? Type.GetType("DemoBinder");
        if (binderType != null)
            root.AddComponent(binderType); // 运行时绑定按钮点击，解决 Edit 模式 AddListener 不序列化问题
        var tabs = root.AddComponent<KBMSDKExampleTabs>();
        tabs.tabButtons = new Button[] { GetTabButton(tabBar.transform, 0), GetTabButton(tabBar.transform, 1), GetTabButton(tabBar.transform, 2), GetTabButton(tabBar.transform, 3) };
        tabs.panels = new GameObject[] { panelAccount, panelBilling, panelAds, panelAnalytics };
#else
        var hintPanel = CreatePanel(contentArea.transform, "Panel_Hint");
        var hint = new GameObject("Hint");
        hint.transform.SetParent(hintPanel.transform, false);
        var hintLe = hint.AddComponent<LayoutElement>();
        hintLe.preferredHeight = 80;
        hintLe.flexibleWidth = 1;
        var hintText = hint.AddComponent<Text>();
        hintText.text = "KBMSDK 示例需将 Build Target 设为 Android：\nFile → Build Settings → Android → Switch Platform";
        hintText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        hintText.fontSize = 18;
        hintText.alignment = TextAnchor.MiddleCenter;
#endif

        Selection.activeGameObject = canvasGO;
    }

    private static void AddComponentByTypeName(GameObject go, string typeName)
    {
        if (go == null || string.IsNullOrEmpty(typeName)) return;
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            var t = asm.GetType(typeName);
            if (t == null) continue;
            if (!typeof(Component).IsAssignableFrom(t)) continue;
            go.AddComponent(t);
            return;
        }
        Debug.LogWarning($"[KBMSDK Examples] 未找到类型 {typeName}，请确认当前为 Android 构建目标。");
    }

    private static GameObject CreateTabBar(Transform parent)
    {
        var tabBar = new GameObject("TabBar");
        tabBar.transform.SetParent(parent, false);
        var le = tabBar.AddComponent<LayoutElement>();
        le.preferredHeight = TabBarHeight;
        le.flexibleHeight = 0;
        le.flexibleWidth = 1;
        var layout = tabBar.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 2;
        layout.padding = new RectOffset(2, 2, 2, 2);
        layout.childControlWidth = true;
        layout.childForceExpandWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandHeight = true;
        var normalColor = new Color(0.4f, 0.4f, 0.45f, 1f);
        var selectedColor = new Color(0.2f, 0.5f, 0.9f, 1f);
        string[] labels = { "账号", "付费", "广告", "埋点" };
        for (int i = 0; i < labels.Length; i++)
        {
            var btn = CreateTabButton(tabBar.transform, labels[i], i == 0 ? selectedColor : normalColor);
            btn.name = "Tab_" + i;
        }
        return tabBar;
    }

    private static Button GetTabButton(Transform tabBar, int index)
    {
        return tabBar.GetChild(index).GetComponent<Button>();
    }

    private static Button CreateTabButton(Transform parent, string label, Color color)
    {
        var go = new GameObject("Tab_" + label);
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = color;
        var btn = go.AddComponent<Button>();
        var txtGo = new GameObject("Text");
        txtGo.transform.SetParent(go.transform, false);
        var txt = txtGo.AddComponent<Text>();
        txt.text = label;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = TabFontSize;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;
        txt.raycastTarget = false;
        var txtRt = txtGo.GetComponent<RectTransform>();
        txtRt.anchorMin = Vector2.zero;
        txtRt.anchorMax = Vector2.one;
        txtRt.offsetMin = Vector2.zero;
        txtRt.offsetMax = Vector2.zero;
        return btn;
    }

    private static GameObject CreateContentArea(Transform parent)
    {
        var content = new GameObject("ContentArea");
        content.transform.SetParent(parent, false);
        var le = content.AddComponent<LayoutElement>();
        le.flexibleHeight = 1;
        le.flexibleWidth = 1;
        var layout = content.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 0;
        layout.padding = new RectOffset((int)Padding, (int)Padding, (int)Padding, (int)Padding);
        layout.childControlHeight = true;
        layout.childForceExpandHeight = false;
        layout.childControlWidth = true;
        layout.childForceExpandWidth = true;
        return content;
    }

    private static GameObject CreatePanel(Transform parent, string name)
    {
        var panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        var le = panel.AddComponent<LayoutElement>();
        le.flexibleHeight = 1;
        le.flexibleWidth = 1;
        var layout = panel.AddComponent<VerticalLayoutGroup>();
        layout.spacing = ButtonSpacing;
        layout.padding = new RectOffset(0, 0, 0, 0);
        layout.childControlHeight = false;
        layout.childForceExpandHeight = false;
        layout.childControlWidth = true;
        layout.childForceExpandWidth = true;
        return panel;
    }

#if UNITY_ANDROID
    private static void CreateSection<T>(Transform parent, string sectionTitle, (string title, string method)[] buttons) where T : Component
    {
        var section = new GameObject(typeof(T).Name);
        section.transform.SetParent(parent, false);
        var sectionLayout = section.AddComponent<VerticalLayoutGroup>();
        sectionLayout.spacing = ButtonSpacing;
        sectionLayout.padding = new RectOffset(0, 6, 0, 6);
        sectionLayout.childControlHeight = false;
        sectionLayout.childForceExpandHeight = false;
        sectionLayout.childControlWidth = true;
        sectionLayout.childForceExpandWidth = true;

        // Holder 先建以便拿到 target，不参与布局，最后移到最后保证布局顺序为 标题→按钮
        var holder = new GameObject("_Holder");
        holder.transform.SetParent(section.transform, false);
        var holderRect = holder.AddComponent<RectTransform>();
        holderRect.sizeDelta = Vector2.zero;
        holderRect.anchorMin = Vector2.zero;
        holderRect.anchorMax = Vector2.zero;
        var holderLe = holder.AddComponent<LayoutElement>();
        holderLe.ignoreLayout = true;
        var target = holder.AddComponent<T>();

        var titleGo = new GameObject("Title");
        titleGo.transform.SetParent(section.transform, false);
        var titleLe = titleGo.AddComponent<LayoutElement>();
        titleLe.preferredHeight = 28f;
        titleLe.flexibleWidth = 1;
        var titleText = titleGo.AddComponent<Text>();
        titleText.text = sectionTitle;
        titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        titleText.fontSize = SectionTitleFontSize;
        titleText.fontStyle = FontStyle.Bold;
        titleText.color = new Color(0.3f, 0.3f, 0.3f, 1f);

        foreach (var (title, method) in buttons)
        {
            var buttonText = string.IsNullOrEmpty(title) ? method : title;
            // 用可序列化的 DemoButtonAction 存类型名和方法名，Play 时由 DemoBinder 绑定 onClick（Edit 模式加的 AddListener 不会序列化）
            CreateButton(section.transform, buttonText, typeof(T).Name, method);
        }

        holder.transform.SetAsLastSibling();
    }
#endif

    private static void CreateButton(Transform parent, string text, string componentTypeName, string methodName)
    {
        if (string.IsNullOrEmpty(text)) text = "?";
        var go = new GameObject("Button_" + text);
        go.transform.SetParent(parent, false);
        var le = go.AddComponent<LayoutElement>();
        le.minHeight = ButtonHeight;
        le.preferredHeight = ButtonHeight;
        le.flexibleWidth = 1;
        var image = go.AddComponent<Image>();
        image.color = new Color(0.2f, 0.5f, 0.9f, 1f);
        image.raycastTarget = true;

        var btn = go.AddComponent<Button>();
        var actionType = Type.GetType("DemoButtonAction, Assembly-CSharp") ?? Type.GetType("DemoButtonAction");
        if (actionType != null)
        {
            var action = go.AddComponent(actionType);
            actionType.GetField("componentTypeName", BindingFlags.Public | BindingFlags.Instance)?.SetValue(action, componentTypeName);
            actionType.GetField("methodName", BindingFlags.Public | BindingFlags.Instance)?.SetValue(action, methodName);
        }

        var labelGO = new GameObject("Text");
        labelGO.transform.SetParent(go.transform, false);
        var txt = labelGO.AddComponent<Text>();
        txt.text = text;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = ButtonFontSize;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;
        txt.raycastTarget = false;
        var txtRt = labelGO.GetComponent<RectTransform>();
        txtRt.anchorMin = Vector2.zero;
        txtRt.anchorMax = Vector2.one;
        txtRt.offsetMin = Vector2.zero;
        txtRt.offsetMax = Vector2.zero;
    }
}

