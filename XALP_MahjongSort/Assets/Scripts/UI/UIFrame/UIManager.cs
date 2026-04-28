using DG.Tweening.Plugins.Core.PathCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
public enum UILayer
{
    Bottom = 0, // Bottom Layer
    Common = 100, // Common Layer
    PopUp = 200, // PopUp Layer
    Top = 300, // Top Layer
}
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    
    [Header("Layer Roots")]
    [HideInInspector]public Transform BottomRoot;
    [HideInInspector] public Transform CommonRoot;
    [HideInInspector] public Transform PopUpRoot;
    [HideInInspector] public Transform TopRoot;

    public Canvas canvas;
    public GameObject emptyPanel;

    
    // 已经打开的UI面板的字典
    private Dictionary<string, BasePanel> uiCache = new Dictionary<string, BasePanel>();

    // UI 栈
    private Stack<BasePanel> uiStack = new Stack<BasePanel>();

    public bool IsUISet { get; set; }
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        DontDestroyOnLoad(gameObject);
    } 
    private void Start()
    {
        if(canvas == null)
        {
            canvas = FindAnyObjectByType<Canvas>();
        }
        SceneLoader.Instance.OnSceneLoadComplete += OnSceneLoad;
        GenerateLayerPanel();
        IsUISet = true;
    }

    private void OnSceneLoad(SceneLoader loader)
    {
       if(canvas.worldCamera == null)
        {
            canvas.worldCamera = Camera.main;
        }
    }

    private void GenerateLayerPanel()
    {
        string[] layerName = {"Bottom","Common","PopUp","Top" };
        foreach (string name in layerName) 
        {
            GameObject obj = null;
            if (canvas.transform.Find(name) == null)
            {
                obj = Instantiate(emptyPanel, canvas.transform);
                obj.name = name;
            }
            else
            {
                obj = canvas.transform.Find(name).gameObject;
            }
            if (name == "Bottom")
                BottomRoot = obj.transform;
            if (name == "Common")
            {
                CommonRoot = obj.transform;
                CommonRoot.gameObject.AddComponent<SafeArea>();
            }               
            if (name == "PopUp")
                PopUpRoot = obj.transform;
            if( name =="Top")
                TopRoot = obj.transform;
        }
    }
    /// <summary>
    /// 打开UI
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="path"></param>
    /// <param name="args"></param>
    public void OpenUI<T>(string path, params object[] args) where T : BasePanel
    {
        BasePanel ui = null;

        // 1. 检查字典里是否已经存了这个panel
        if (uiCache.TryGetValue(path, out ui))
        {
            // 如果有就直接打开
            ShowUI(ui, args);
            return;
        }

        // 2. 如果没有就从资源里找到并加载
  
        //GameObject prefab = Resources.Load<GameObject>(path);
        //GameObject prefab = await AssetLoader.InstantiateAsync(path);
        var handle = AssetLoader.LoadAsset<GameObject>(path);
        handle.Completed += (op) => 
        {
            // 加载完成时

            if (op.Status == AsyncOperationStatus.Succeeded)
            {
                // 成功加载
                Debug.Log($"{op.Result}加载成功");
                
                GameObject prefab = handle.Result;
                if (prefab == null)
                {
                    Debug.LogError($"[UIManager] UI Prefab not found: {path}");
                    
                }
                else
                {
                    GameObject go = Instantiate(prefab, canvas.gameObject.transform);
                    ui = go.GetComponent<T>();
                    if (ui == null)
                    {
                        Debug.LogError($"[UIManager] Prefab has no component: {typeof(T)}");

                    }
                    else
                    {
                        //ui.UIName = path;
                        ui.OnInit(handle);

                        // 3. 将UI放入对应Layer里
                        SetParent(ui, go.transform);

                        // 4. 在字典中加入这个UI
                        uiCache.Add(path, ui);
                        ShowUI(ui, args);
                        
                    }
                    
                }
               
            }
            else
            {
                Debug.LogError($"加载失败{op.OperationException}");
            }

            // 释放句柄
            Addressables.Release(op);
        };
       
       
    }
    
    public async Task<T> OpenUIAsync<T>(string path, params object[] args) where T : BasePanel
    {
        BasePanel ui = null;

        
        if (uiCache.TryGetValue(path, out ui))
        {
            
            ShowUI(ui, args);
            return ui as T; 
        }

        
        try
        {
            
            var handle = AssetLoader.LoadAsset<GameObject>(path);

            
            await handle.Task; 

            
            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                GameObject prefab = handle.Result;

                if (prefab == null)
                {
                    Debug.LogError($"[UIManager] UI Prefab not found: {path}");
                    return null;
                }

                
                GameObject go = Instantiate(prefab, canvas.gameObject.transform);
                ui = go.GetComponent<T>();

                if (ui == null)
                {
                    Debug.LogError($"[UIManager] Prefab has no component: {typeof(T)}");
                    return null;
                }

                ui.OnInit(handle);

               
                SetParent(ui, go.transform);

                
                uiCache.Add(path, ui);
                ShowUI(ui, args);

                
                return ui as T;
            }
            else
            {
                Debug.LogError($"����ʧ��: {handle.OperationException}");
                return null;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"UI���ػ�ʵ�����쳣: {ex.Message}");
            return null;
        }
        finally
        {
            
        }
    }



   /// <summary>
   /// 关闭UI
   /// </summary>
   /// <param name="path"></param>
    public void CloseUI(string path)
    {
        if (uiCache.TryGetValue(path, out BasePanel ui))
        {
            ui.OnClose();
            
            if (uiStack.Count > 0 && uiStack.Peek() == ui)
            {
                uiStack.Pop();
               
                if (uiStack.Count > 0)
                {
                    uiStack.Peek().OnResume();
                }
            }
        }
    }

    /// <summary>
    /// 返回
    /// </summary>
    public void GoBack()
    {
        if (uiStack.Count > 0)
        {
            BasePanel topUI = uiStack.Pop();
            topUI.OnClose();

            if (uiStack.Count > 0)
            {
                uiStack.Peek().OnResume();
            }
        }
    }
    public void CloseAllPanel()
    {
        if (uiCache.Count>0)
        {
            foreach(BasePanel ui in uiCache.Values)
            {
                ui.OnClose();
            }
            uiStack.Clear();
            
        }
    }
    private void ShowUI(BasePanel ui, params object[] args)
    {
        
        if (ui.Layer == UILayer.Common)
        {
            if (uiStack.Count > 0)
            {
                BasePanel topUI = uiStack.Peek();
                topUI.OnPause(); 
            }
            uiStack.Push(ui);
        }

        ui.OnOpen(args);
        ui.transform.SetAsLastSibling(); 
    }
    
    private void SetParent(BasePanel ui, Transform uiTransform)
    {
        switch (ui.Layer)
        {
            case UILayer.Bottom: uiTransform.SetParent(BottomRoot, false); break;
            case UILayer.Common: uiTransform.SetParent(CommonRoot, false); break;
            case UILayer.PopUp: uiTransform.SetParent(PopUpRoot, false); break;
            case UILayer.Top: uiTransform.SetParent(TopRoot, false); break;
        }
    }

    #region 一些常用方法
    public BasePanel GetUIFromUICache(string path)
    {
        BasePanel ui = null;
        if(uiCache.TryGetValue(path,out ui))
        {
            return ui;
        }
        return ui;
    }
    public T GetChildComponent<T>(Transform parTrans)
    {
       T comp = parTrans.GetComponentInChildren<T>();
        return comp;
    }
    public T GetChildObj<T>(Transform parTrans, string objName)
    {
        
        if (parTrans == null)
        {
            Debug.LogError($"不存在{parTrans}");
            return default;
        }

       
        Transform childTrans = FindDeepChild(parTrans, objName);

        
        if (childTrans == null)
        {
            
            Debug.LogError($"无法获取{parTrans.gameObject.name}下的{objName}");
            return default;
        }

        
        T comp = childTrans.GetComponent<T>();

        if (comp == null)
        {
            
            Debug.LogError($"无法获取{objName}上的{typeof(T).Name}组件");
            return default; // �Ҳ������Ҳ���� default
        }

        
        return comp;
    }
    public static Transform FindDeepChild(Transform parent, string name)
    {
        //深度查找每一个子物体
        Transform result = parent.Find(name);
        if (result != null)
            return result;

        
        foreach (Transform child in parent)
        {
            result = FindDeepChild(child, name);
            if (result != null)
                return result;
        }

        return null;
    }
    public void OpenScene(string sceneName)
    {
        SceneLoader.Instance.LoadScene(sceneName);
    }
    #endregion
}
