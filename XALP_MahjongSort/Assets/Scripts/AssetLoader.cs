using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public static class AssetLoader
{

    /// <summary>
    /// 异步加载某个资源
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="path"></param>
    /// <returns></returns>
    public static async Task<T> LoadAsync<T>(string path) where T : Object
    {
        
        var handle = Addressables.LoadAssetAsync<T>(path);

        
        T result = await handle.Task;

        //直接返回资源
        return result;
    }
    /// <summary>
    /// 加载一个特定路径的资源
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="path"></param>
    /// <returns></returns>
    public static AsyncOperationHandle<T> LoadAsset<T>(string path)
    {

        var handle = Addressables.LoadAssetAsync<T>(path);
        return handle;
    }
/// <summary>
/// 用Label加载某个文件夹下的所有资源
/// </summary>
/// <typeparam name="T"></typeparam>
/// <param name="label"></param>
/// <returns></returns>
    public static AsyncOperationHandle<IList<T>> LoadAssetsByLabelAsync<T>(string label) where T : Object
    {
        
        var handle = Addressables.LoadAssetsAsync<T>(label,null/*, Addressables.MergeMode.Union*/);
        
       
        return handle;
    }

    public static AsyncOperationHandle<IList<T>> GenerateTargetList<T>(string label) where T : Object
    {
        var handle = AssetLoader.LoadAssetsByLabelAsync<T>(label);

        //把句柄加入AssetLoadManager
        AssetLoaderManager.Instance.AddHandleToList(handle);
        
        //await handle.Task;
        
        
        return handle;
    }
    /// <summary>
    /// 异步加载某个物品
    /// </summary>
    /// <param name="path"></param>
    /// <returns></returns>
    public static async Task<GameObject> InstantiateAsync(string path)
    {
        var prefab = await LoadAsync<GameObject>(path);
        if (prefab != null)
        {
            return Object.Instantiate(prefab);
        }
        return null;
    }
}