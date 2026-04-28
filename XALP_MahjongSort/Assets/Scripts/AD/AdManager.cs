using UnityEngine;
using System;
using System.Collections;

/// <summary>
/// 广告管理器 - 集成激励广告、插屏广告和 Banner 循环
/// </summary>
public class AdManager : MonoBehaviour
{
    public static AdManager Instance { get; private set; }

    [Header("测试模式 (勾选后跳过广告播放直接成功)")]
    public bool isTestMode = false;

    [Header("Banner 配置")]
    public float bannerShowDuration = 60f;   // 显示时长
    public float bannerIntervalTime = 30f;   // 隐藏后的间隔时长
    public string bannerPosition = "bottom";

    [Header("插屏(强制)广告配置")]
    public int minLevelInterval = 2;         // 最小间隔关卡
    public int maxLevelInterval = 3;         // 最大间隔关卡


    [Header("时间间隔控制")]
    [SerializeField] private float minTimeInterval = 300f; // 最小时间间隔（秒），5分钟 = 300秒
    private float _lastInterstitialTime = -999f; // 记录上次播放的时间戳

    private int _currentLevelCounter = 0;    // 当前已过关卡计数
    private int _targetInterval = 0;         // 随机的目标间隔
    private Coroutine _bannerCoroutine;      // Banner 协程引用

    private Coroutine _adRetryCoroutine; // 用于记录正在运行的广告重试协程

    private void Awake()
    {
        // 单例初始化
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            ResetInterstitialTarget();

            _lastInterstitialTime = Time.time; // 把“上次播放时间”设为“现在”
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {

    }
    public void OnADInit()
    {
        //ResetManager();
        // 同步测试模式状态
        SetJumpAD(isTestMode);
        //// 游戏启动自动开启 Banner 循环
        //StartBannerLoop();
    }
    // ==================== 核心功能：重置管理器 ====================

    /// <summary>
    /// 重置所有计数、状态和计时器
    /// </summary>
    public void ResetManager()
    {
        Debug.Log("[AdManager] 执行全局重置...");

        // 1. 停止 Banner 逻辑
        if (_bannerCoroutine != null)
        {
            StopCoroutine(_bannerCoroutine);
            _bannerCoroutine = null;
        }

        // 2. 调用 SDK 隐藏当前广告
        //HideBanner();

        // 3. 重置关卡计数器
        _currentLevelCounter = 0;
        ResetInterstitialTarget();

        //// 4. 重新启动逻辑
        //StartBannerLoop();

        Debug.Log($"[AdManager] 重置完成。下次插屏目标关卡: {_targetInterval}");
    }

    // ==================== 1. 激励广告 (Rewarded) ====================

    /// <summary>
    /// 道具/奖励按钮调用此方法
    /// </summary>
    /// <param name="clickPos">埋点位置，例如 "Shop_DoubleGold"</param>
    public void ShowRewardAd(string clickPos, Action onSuccess, Action onFail = null)
    {
        Debug.Log($"[AdManager] 请求激励广告位置: {clickPos}");

        // 调用 SDK 接口
        ShowAD(clickPos, onSuccess, onFail);
    }

    // ==================== 2. 插屏广告 (Interstitial) ====================

    /// <summary>
    /// 每关结束时调用此方法
    /// </summary>
    public void OnLevelCompleted()
    {
        // 1. 基础关卡判定
        if (DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Level) <= 20)
        {
            return;
        }

        _currentLevelCounter++;

        // 逻辑：必须同时满足“关卡数达标”和“冷却时间已过”
        if (_currentLevelCounter >= _targetInterval)
        {
            float currentTime = Time.time;
            float timeSinceLastAd = currentTime - _lastInterstitialTime;

            if (timeSinceLastAd >= minTimeInterval)
            {
                PlayAdRetries();
                // 满足每5分钟一次的条件
                //ShowInterstitial(() => {
                    
                //    _lastInterstitialTime = Time.time; // 播放成功，重置5分钟冷却起点
                //    ResetInterstitialTarget();
                //}, () => {
                //    _lastInterstitialTime = Time.time; // 失败也重置，防止下一关立刻重试
                //    ResetInterstitialTarget();
                //});
            }
            else
            {
                // 时间没到，我们【不重置】_currentLevelCounter
                // 这样玩家下一关结束时，只要时间到了，就会立刻触发
                Debug.Log($"插屏CD中，还剩 {minTimeInterval - timeSinceLastAd}秒");
            }
        }
    }
    private void PlayAdRetries()
    {
        _lastInterstitialTime = Time.time; // 播放成功，重置5分钟冷却起点
        ResetInterstitialTarget();
        Debug.Log("播放插屏广告");
        Invoke(nameof(ForceCloseUI), 10f);
        if (_adRetryCoroutine != null) StopCoroutine(_adRetryCoroutine);
        _adRetryCoroutine = StartCoroutine(TryShowAdWithRetry(10, 0.5f));
    }
    private void ForceCloseUI()
    {
        Debug.LogWarning("[AD] 触发强制物理保险：关闭加载界面");
        var panel = FindObjectOfType<LevelPanel>();
        if (panel != null)
        {
            panel.SwitchADLoadingPanel(false, true, null, true);
        }
    }
    private void ResetInterstitialTarget()
    {

        _currentLevelCounter = 0;
        _targetInterval = UnityEngine.Random.Range(minLevelInterval, maxLevelInterval + 1);
        
    }
    #region Ad play
    /// <summary>
    /// 绑定到 UI 上的“取消加载”按钮
    /// </summary>
    public void OnCancelAdLoading()
    {
        if (_adRetryCoroutine != null)
        {
            StopCoroutine(_adRetryCoroutine);
            _adRetryCoroutine = null;
            Debug.Log("[Ads] 玩家主动取消了广告加载");

            // 如果你有加载动画或转圈，在这里关闭它
            GetComponentInParent<LevelPanel>().SwitchADLoadingPanel(false, true);
        }
    }

    private IEnumerator TryShowAdWithRetry(int maxRetries, float delay)
    {
        int currentTry = 0;
        bool isSuccess = false;

        // 显示等待界面
        if (FindObjectOfType<LevelPanel>() != null)
        {
            FindObjectOfType<LevelPanel>().SwitchADLoadingPanel(true, false, OnCancelAdLoading,false);
        }

        while (currentTry < maxRetries && !isSuccess)
        {
            currentTry++;
            bool waitCallback = true;
            Debug.Log($"尝试拉取插屏广告{currentTry}次");
            // --- 核心改动点：增加超时控制 ---
            float timeout = 4f; // 设置 8 秒超时，根据你的广告加载速度调整
            float timer = 0f;

            try
            {
                AdManager.Instance.ShowInterstitial(
                    onSuccess: () => { isSuccess = true; waitCallback = false; },
                    onFail: () => { waitCallback = false; }
                );
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[AD] 调用SDK发生严重异常: {e.Message}");
                waitCallback = false; // 发生异常也要释放锁，防止卡死
            }

            //// 使用自定义循环等待，结合超时判断
            //while (waitCallback && timer < timeout)
            //{
            //    timer += Time.unscaledDeltaTime; // 使用 unscaledDeltaTime 防止游戏暂停影响计时
            //    yield return null;
            //}

            if (waitCallback)
            {
                Debug.LogWarning($"第 {currentTry} 次尝试：SDK 回调超时，强制跳过等待。");
                waitCallback = false; // 强行结束当前的等待状态
            }
            // ------------------------------

            if (isSuccess) break;

            if (currentTry < maxRetries)
            {
                yield return new WaitForSeconds(delay);
            }
        }

        // 逻辑执行完毕后，执行你的清理逻辑
        HandleFinalUI(isSuccess);
    }

    // 建议将 UI 处理逻辑抽离，确保无论如何都会执行
    private void HandleFinalUI(bool isSuccess)
    {
        if (isSuccess)
        {
            
            if (FindObjectOfType<LevelPanel>() != null)
            {
                FindObjectOfType<LevelPanel>().SwitchADLoadingPanel(false, false);
            }
        }
        else
        {
            Debug.Log("广告拉取失败或超时");
            if (FindObjectOfType<LevelPanel>() != null)
            {
                FindObjectOfType<LevelPanel>().SwitchADLoadingPanel(false, true, null, true);
            }
        }
        _adRetryCoroutine = null;
    }
    #endregion
    // ==================== 3. Banner 广告逻辑 ====================

    private void StartBannerLoop()
    {
        if (_bannerCoroutine != null) StopCoroutine(_bannerCoroutine);
        _bannerCoroutine = StartCoroutine(BannerCycleRoutine());
    }

    private IEnumerator BannerCycleRoutine()
    {
        while (true)
        {
            // 1. 等待间隔时间
            yield return new WaitForSeconds(bannerIntervalTime);

            // 2. 显示 Banner
            ShowBanner(bannerPosition);
            Debug.Log("[AdManager] Banner 正在显示");

            // 3. 等待展示时长
            yield return new WaitForSeconds(bannerShowDuration);

            // 4. 隐藏 Banner
            HideBanner();
            Debug.Log("[AdManager] Banner 已经隐藏");
        }
    }

    // ==================== 模拟 SDK 原始接口 (实际使用请对接你的 SDK 类) ====================
    // 如果这些方法在全局类里，请修改下方的调用方式

    public void SetJumpAD(bool enable)
    {
        GameManager.Instance.BI.SetJumpAD(enable);
    }

    private void ShowAD(string clickPos, Action onSuccess, Action onFail)
    {
        GameManager.Instance.BI.ShowAD(clickPos, onSuccess, onFail);
        //// 测试环境下手动模拟回调：
        //if (isTestMode) onSuccess?.Invoke();
    }

    private void ShowInterstitial(Action onSuccess, Action onFail)
    {
        GameManager.Instance.BI.ShowInterstitial(onSuccess, onFail);
        //if (isTestMode) onSuccess?.Invoke();
    }

    public void ShowBanner(string position)
    {
        GameManager.Instance.BI.ShowBanner(position);
    }

    public void HideBanner()
    {
        GameManager.Instance.BI.HideBanner();
    }

}