using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;


[RequireComponent(typeof(CanvasGroup))]
public class BasePanel:MonoBehaviour
{

    [HideInInspector]public string panelName;
    
    protected CanvasGroup canvasGroup;
    private AsyncOperationHandle _handle;

 

    // 定义该面板属于哪个层级，子类可重写
    public virtual UILayer Layer => UILayer.Common;

    //public BasePanel(PanelInfo panel_info)
    //{
        
    //}
    // 初始化（只执行一次）
    public virtual void OnInit(AsyncOperationHandle handle)
    {
        if (GetComponent<CanvasGroup>() == null)
        {
            Debug.LogError($"{panelName}没有CanvasGroup");
        }
        canvasGroup = GetComponent<CanvasGroup>();
        _handle = handle;
    }

    // 每次打开时调用
    public virtual void OnOpen(params object[] args)
    {
        gameObject.SetActive(true);
        Debug.Log($"{panelName}开始工作");
        // 处理 CanvasGroup 交互
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1;
            canvasGroup.blocksRaycasts = true;
        }
    }

    // 每次关闭时调用
    public virtual void OnClose()
    {
        // 处理 CanvasGroup 交互
        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = false;
        }
        gameObject.SetActive(false);
    }

    // 当被上层 UI 覆盖（暂停）时调用
    public virtual void OnPause()
    {
        if (canvasGroup != null) canvasGroup.blocksRaycasts = false;
    }

    // 当上层 UI 关闭，恢复该界面时调用
    public virtual void OnResume()
    {
        if (canvasGroup != null) canvasGroup.blocksRaycasts = true;
    }

    public virtual void OnDestroy()
    {
        if (_handle.IsValid())
        {
            Addressables.Release(_handle); // 自动引用计数 -1
        }
    }
}
