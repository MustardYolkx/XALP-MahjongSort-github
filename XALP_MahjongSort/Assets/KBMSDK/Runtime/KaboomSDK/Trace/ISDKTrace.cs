
public interface ISDKTrace
{
    void Init();

    /// <summary>
    /// 上报开始热更新
    /// </summary>
    void UpdateStart();
    
    /// <summary>
    /// 上报版本验证成功
    /// </summary>
    void VersionCheck();

    /// <summary>
    /// 上报完成热更新
    /// </summary>
    void UpdateEnd();

    /// <summary>
    /// 上报游戏初始化开始
    /// </summary>
    void InitializationStart();

    /// <summary>
    /// 上报游戏初始化结束
    /// </summary>
    void InitializationEnd();

    /// <summary>
    /// 上报成功进入登录界面
    /// </summary>
    void EnterLoginStatus();
    
    void Trace(string evt);
}
