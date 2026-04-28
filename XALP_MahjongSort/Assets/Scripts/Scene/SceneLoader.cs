using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    [Header("Dependencies")]
    [SerializeField] private LoadingUI loadingUI; // 拖入上面的 LoadingUI

    public Action<SceneLoader> OnSceneLoadComplete;

    private void Awake()
    {
        // 单例模式初始化
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 切换场景时不销毁
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 外部调用的唯一接口
    /// </summary>
    /// <param name="sceneName">场景名称</param>
    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadSceneAsyncProcess(sceneName));
    }
    private async Task GetLoadPanel()
    {
        loadingUI = await UIManager.Instance.OpenUIAsync<LoadingUI>(UIPanelPathSet.Loading);
        
    }
    private IEnumerator LoadSceneAsyncProcess(string sceneName)
    {

        //yield return GetLoadPanel();
        // 1. 启动异步任务
        Task<LoadingUI> getPanelTask = UIManager.Instance.OpenUIAsync<LoadingUI>(UIPanelPathSet.Loading);

        // 2. 【核心修改】手动等待 Task 完成
        // 只要 Task 没跑完，协程就每帧回来检查一次，不往下走
        while (!getPanelTask.IsCompleted)
        {
            yield return null;
        }

        // 3. 任务完成后，提取结果赋值给成员变量
        if (getPanelTask.Status == TaskStatus.RanToCompletion)
        {
            loadingUI = getPanelTask.Result;
        }
        else
        {
            Debug.LogError("加载 Loading 面板失败！");
            yield break; // 终止协程
        }
        //UIManager.Instance.OpenUI<BasePanel>(UIPanelPathSet.Loading);
        //while (loadingUI==null)
        //{
        //    LoadingUI panel = (LoadingUI)UIManager.Instance.GetUIFromUICache(UIPanelPathSet.Loading);
        //    loadingUI = panel;
        //    yield return null;
        //}
        // 1. 淡入 Loading 界面
        yield return loadingUI.FadeIn();

        // 2. 开始异步加载
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        // 禁止加载完成后自动切换场景（为了演示进度条走到100%）
        operation.allowSceneActivation = false;

        // 3. 循环更新进度
        while (!operation.isDone)
        {
            // Unity的加载进度在 0.9 的时候就实际上完成了
            // 我们把 0~0.9 映射到 0~1 显示给玩家
            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            loadingUI.UpdateProgress(progress);

            // 当加载进度达到0.9 (即加载完毕)
            if (operation.progress >= 0.9f)
            {
                // 这里可以加一个"按任意键继续"，或者直接自动跳转
                // 为了平滑，我们稍微停顿一下让进度条显示满
                loadingUI.UpdateProgress(1f);
                
                yield return new WaitForSecondsRealtime(0.1f);

                // 允许切换场景
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
        OnSceneLoadComplete?.Invoke(this);
        //yield return new WaitForSecondsRealtime(0.2f);
        //// 4. 加载完成，淡出 Loading 界面
        yield return loadingUI.FadeOut();
        
    }
}
