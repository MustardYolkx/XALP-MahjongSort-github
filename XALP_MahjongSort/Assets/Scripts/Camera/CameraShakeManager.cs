using System.Collections;
using Unity.VisualScripting;
using UnityEngine;


public class CameraShakeManager : MonoBehaviour
{
    // 静态实例，方便全局访问
    public static CameraShakeManager Instance { get; private set; }

    // 震动发生时，要操作的对象的原始位置（通常是主摄像机）
    private Vector3 originalPosition;
    private Transform cameraTransform;

    // 当前正在进行的震动Coroutine
    private Coroutine shakeCoroutine;
    private bool isShaking = false;

    // 默认设置
    [Header("Default Shake Settings")]
    public float defaultDuration = 0.5f;
    public float defaultMagnitude = 0.1f;
    public float defaultFrequency = 10f;

    void Awake()
    {
        // 实现单例模式
        if (Instance == null)
        {
            Instance = this;
            // 确保在场景切换时不被销毁，如果希望Manager在整个游戏生命周期内都存在
            // DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // 默认操作主摄像机
        cameraTransform = Camera.main.transform;
        if (cameraTransform == null)
        {
            Debug.LogError("CameraShakeManager requires a main camera to operate.");
        }

        // 记录摄像机的初始位置
        originalPosition = cameraTransform.localPosition;
    }
    public void SetOriginPos(Vector3 originPos)
    {
        originalPosition = originPos;
    }
    /// <summary>
    /// 开始一个屏幕震动。
    /// </summary>
    /// <param name="duration">震动持续时间（秒）。</param>
    /// <param name="magnitude">震动强度（位移最大值）。</param>
    /// <param name="frequency">震动频率（每秒循环次数）。</param>
    public static void Shake(float duration, float magnitude, float frequency)
    {
        if (Instance != null && Instance.cameraTransform != null)
        {
            // 如果已经在震动，先停止当前的震动
            if (Instance.isShaking)
            {
                StopShake();
            }
            // 启动新的震动
            Instance.shakeCoroutine = Instance.StartCoroutine(Instance.DoShake(duration, magnitude, frequency));
        }
    }

    /// <summary>
    /// 使用默认设置开始屏幕震动。
    /// </summary>
    public static void Shake()
    {
        if (Instance != null)
        {
            Shake(Instance.defaultDuration, Instance.defaultMagnitude, Instance.defaultFrequency);
        }
    }

    /// <summary>
    /// 立即停止当前的屏幕震动，并将摄像机复位。
    /// </summary>
    public static void StopShake()
    {
        if (Instance != null && Instance.isShaking)
        {
            Instance.isShaking = false;
            if (Instance.shakeCoroutine != null)
            {
                Instance.StopCoroutine(Instance.shakeCoroutine);
            }

            // 立即将位置重置回原始位置
            Instance.cameraTransform.localPosition = Instance.originalPosition;
        }
    }

    /// <summary>
    /// 内部协程，实现屏幕震动逻辑。
    /// </summary>
    private IEnumerator DoShake(float duration, float magnitude, float frequency)
    {
        isShaking = true;
        float elapsed = 0f;
        RectTransform uiContainer = UIManager.FindDeepChild(FindObjectOfType<Canvas>().transform,"Common").GetComponent<RectTransform>();
        
        Vector2 uiPos = uiContainer != null ? uiContainer.anchoredPosition : Vector2.zero;
        // 记录震动的起始时间，用于计算Sin波的相位
        float startTime = Time.time;

        while (elapsed < duration)
        {
            // 使用Perlin Noise来生成平滑且随机的震动值
            // Perlin Noise的输入需要持续变化（这里使用Time.time），以确保每次调用Noise都得到不同的值
            // 通过乘以频率来控制震动的速度
            float xOffset = (Mathf.PerlinNoise((Time.time - startTime) * frequency, 0f) * 2 - 1) * magnitude;
            float yOffset = (Mathf.PerlinNoise(0f, (Time.time - startTime) * frequency) * 2 - 1) * magnitude;

           
            // 也可以使用简单的随机数，但Perlin Noise效果更自然
            // float xOffset = Random.Range(-1f, 1f) * magnitude;
            // float yOffset = Random.Range(-1f, 1f) * magnitude;
            // UI 容器震动 (UI 强度通常需要稍微大一点才明显)

            // 将计算出的位移应用到摄像机的本地位置上
            cameraTransform.localPosition = originalPosition + new Vector3(xOffset, yOffset, 0f);
            if (uiContainer != null)
            {
                uiContainer.anchoredPosition = uiPos + new Vector2(xOffset * 100f, yOffset * 100f);
            }
            elapsed += Time.deltaTime;

            // 平滑地将震动强度降为零 (可选，但推荐)
            // magnitude = Mathf.Lerp(magnitude, 0f, Time.deltaTime / (duration - elapsed));

            yield return null; // 等待下一帧
        }

        if (uiContainer != null) uiContainer.anchoredPosition = Vector2.zero;
        // 震动结束
        isShaking = false;
        // 确保最终位置回到原始位置
        cameraTransform.localPosition = originalPosition;
    }

    /// <summary>
    /// 返回当前是否正在进行屏幕震动。
    /// </summary>
    public static bool IsShaking()
    {
        return Instance != null && Instance.isShaking;
    }

    // 在对象销毁时，清理静态引用
    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}