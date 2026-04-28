
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class AssetLoaderManager : MonoBehaviour
{
    #region Instance
    // 静态实例
    private static AssetLoaderManager _instance;

    // 公共访问属性
    public static AssetLoaderManager Instance
    {
        get
        {
            if (_instance == null)
            {
                // 查找现有实例
                _instance = FindObjectOfType<AssetLoaderManager>();

                // 如果没有则创建新实例
                if (_instance == null)
                {
                    GameObject obj = new GameObject("AssetLoaderManager");
                    _instance = obj.AddComponent<AssetLoaderManager>();
                    DontDestroyOnLoad(obj); // 跨场景保留
                }
            }
            return _instance;
        }
    }
    #endregion
    private List<AsyncOperationHandle> activeHandles = new List<AsyncOperationHandle>();
    // Start is called before the first frame update
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;

        }
        
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddHandleToList(AsyncOperationHandle handle)
    {
        activeHandles.Add(handle);
    }

    public void ClearAllHandles()
    {
        foreach (var handle in activeHandles)
        {
            if (handle.IsValid())
            {
                // 释放句柄，引用计数-1，当引用计数归零时，内存被卸载。
                Addressables.Release(handle);
            }
        }
        activeHandles.Clear();
        Debug.Log("所有 Addressables 资源句柄已清理。");
    }
}
