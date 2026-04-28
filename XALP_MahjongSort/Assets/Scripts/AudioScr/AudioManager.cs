using MoreMountains.NiceVibrations;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 音频管理器 - 单例模式
/// 用于管理背景音乐和音效的播放
/// </summary>
public class AudioManager : MonoBehaviour
{
    private static AudioManager instance;
    public static AudioManager Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("AudioManager");
                instance = go.AddComponent<AudioManager>();
                DontDestroyOnLoad(go);
            }
            return instance;
        }
    }

    [Header("音频源")]
    private AudioSource bgmSource;  // 背景音乐音频源
    private AudioSource sfxSource;  // 音效音频源

    [Header("音频剪辑")]
    public Dictionary<string, AudioClip> bgmClips = new Dictionary<string, AudioClip>();
    public Dictionary<string, AudioClip> sfxClips = new Dictionary<string, AudioClip>();

    [Header("音量设置")]
    [Range(0f, 1f)]
    private float bgmVolume = 1f;
    [Range(0f, 1f)]
    private float sfxVolume = 1f;

    [Header("开关设置")]
    private bool bgmEnabled = true;
    private bool sfxEnabled = true;

    [Header("震动设置")]
    private bool isVibrateOn = true;
    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeAudioSources();
        LoadPlayerPrefs();
    }

    /// <summary>
    /// 初始化音频源
    /// </summary>
    private void InitializeAudioSources()
    {
        // 创建背景音乐音频源
        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
        bgmSource.playOnAwake = false;

        // 创建音效音频源
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
    }

    /// <summary>
    /// 加载保存的设置
    /// </summary>
    private void LoadPlayerPrefs()
    {
        bgmVolume = PlayerPrefs.GetFloat("BGMVolume", 1f);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        bgmEnabled = PlayerPrefs.GetInt("BGMEnabled", 1) == 1;
        sfxEnabled = PlayerPrefs.GetInt("SFXEnabled", 1) == 1;
        isVibrateOn = PlayerPrefs.GetInt("VibrationEnabled", 1) == 1;
        UpdateBGMVolume();
        UpdateSFXVolume();
    }

    /// <summary>
    /// 保存设置
    /// </summary>
    private void SavePlayerPrefs()
    {
        PlayerPrefs.SetFloat("BGMVolume", bgmVolume);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        PlayerPrefs.SetInt("BGMEnabled", bgmEnabled ? 1 : 0);
        PlayerPrefs.SetInt("SFXEnabled", sfxEnabled ? 1 : 0);
        PlayerPrefs.SetInt("VibrationEnabled", isVibrateOn ? 1 : 0);
        PlayerPrefs.Save();
    }

    #region 音频剪辑管理

    /// <summary>
    /// 添加背景音乐
    /// </summary>
    public void AddBGM(string name, AudioClip clip)
    {
        if (!bgmClips.ContainsKey(name))
        {
            bgmClips.Add(name, clip);
        }
    }

    /// <summary>
    /// 添加音效
    /// </summary>
    public void AddSFX(string name, AudioClip clip)
    {
        if (!sfxClips.ContainsKey(name))
        {
            sfxClips.Add(name, clip);
        }
    }

    #endregion

    #region 背景音乐控制

    /// <summary>
    /// 播放背景音乐
    /// </summary>
    public void PlayBGM(string name)
    {
        if (!bgmEnabled) return;

        if (bgmClips.ContainsKey(name))
        {
            if (bgmSource.clip != bgmClips[name])
            {
                bgmSource.clip = bgmClips[name];
                bgmSource.Play();
            }
            else if (!bgmSource.isPlaying)
            {
                bgmSource.Play();
            }
        }
        else
        {
            Debug.LogWarning($"背景音乐 {name} 未找到！");
        }
    }

    /// <summary>
    /// 停止背景音乐
    /// </summary>
    public void StopBGM()
    {
        bgmSource.Stop();
    }

    /// <summary>
    /// 暂停背景音乐
    /// </summary>
    public void PauseBGM()
    {
        bgmSource.Pause();
    }

    /// <summary>
    /// 恢复背景音乐
    /// </summary>
    public void ResumeBGM()
    {
        if (bgmEnabled)
        {
            bgmSource.UnPause();
        }
    }

    /// <summary>
    /// 切换背景音乐（带淡入淡出效果）
    /// </summary>
    public void SwitchBGM(string name, float fadeTime = 1f)
    {
        if (!bgmEnabled) return;

        if (bgmClips.ContainsKey(name))
        {
            StartCoroutine(FadeOutAndSwitchBGM(name, fadeTime));
        }
        else
        {
            Debug.LogWarning($"背景音乐 {name} 未找到！");
        }
    }

    private System.Collections.IEnumerator FadeOutAndSwitchBGM(string name, float fadeTime)
    {
        float startVolume = bgmSource.volume;

        // 淡出
        while (bgmSource.volume > 0)
        {
            bgmSource.volume -= startVolume * Time.deltaTime / fadeTime;
            yield return null;
        }

        bgmSource.Stop();
        bgmSource.clip = bgmClips[name];
        bgmSource.Play();

        // 淡入
        while (bgmSource.volume < startVolume)
        {
            bgmSource.volume += startVolume * Time.deltaTime / fadeTime;
            yield return null;
        }

        bgmSource.volume = startVolume;
    }

    /// <summary>
    /// 设置背景音乐音量
    /// </summary>
    public void SetBGMVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        UpdateBGMVolume();
        SavePlayerPrefs();
    }

    private void UpdateBGMVolume()
    {
        bgmSource.volume = bgmEnabled ? bgmVolume : 0f;
    }

    /// <summary>
    /// 获取背景音乐音量
    /// </summary>
    public float GetBGMVolume()
    {
        return bgmVolume;
    }

    /// <summary>
    /// 设置背景音乐开关
    /// </summary>
    public void SetBGMEnabled(bool enabled)
    {
        bgmEnabled = enabled;
        UpdateBGMVolume();

        if (!enabled)
        {
            bgmSource.Pause();
        }
        else if (bgmSource.clip != null)
        {
            bgmSource.UnPause();
        }

        SavePlayerPrefs();
    }

    /// <summary>
    /// 获取背景音乐开关状态
    /// </summary>
    public bool IsBGMEnabled()
    {
        return bgmEnabled;
    }

    #endregion
    #region Vibrate
    public void SetVibrateSwitch(bool isOn)
    {
        isVibrateOn = isOn;
        SavePlayerPrefs();
    }
    public bool GetCurrentVibrationState()
    {
        return isVibrateOn;
    }
    public void Vibrate(string vibrateStrenth)
    {
        if (!isVibrateOn) return;
        switch (vibrateStrenth)
        {
            case "1":
                // 1. 轻微震动（适用于 UI 点击、小碰撞）
                MMVibrationManager.Haptic(HapticTypes.LightImpact);
                break;
            case "2":
                // 2. 成功/警告/失败反馈（iOS 风格的特定序列）
                MMVibrationManager.Haptic(HapticTypes.Success);
                break;
            case "3":
                // 3. 连续的中等震动
                MMVibrationManager.Haptic(HapticTypes.MediumImpact);
                break;
        }






    }
    #endregion
    #region 音效控制

    /// <summary>
    /// 播放音效
    /// </summary>
    public void PlaySFX(string name)
    {
        if (!sfxEnabled) return;

        if (sfxClips.ContainsKey(name))
        {
            sfxSource.PlayOneShot(sfxClips[name], sfxVolume);
        }
        else
        {
            Debug.LogWarning($"音效 {name} 未找到！");
        }
    }

    /// <summary>
    /// 播放音效（可指定音量）
    /// </summary>
    public void PlaySFX(float volumeScale,string name)
    {
        if (!sfxEnabled) return;

        if (sfxClips.ContainsKey(name))
        {
            sfxSource.PlayOneShot(sfxClips[name], sfxVolume * volumeScale);
        }
        else
        {
            Debug.LogWarning($"音效 {name} 未找到！");
        }
    }
    /// <summary>
    /// 以指定音调播放音效（仅影响本次播放）
    /// 原理：创建一个临时的AudioSource，播放完自动销毁，避免影响主SFX源
    /// </summary>
    /// <param name="name">音效名称</param>
    /// <param name="pitch">音调 (0.5=低沉, 1.0=正常, 2.0=尖锐)</param>
    public void PlaySFX(string name, float pitch)
    {
        if (!sfxEnabled) return;

        if (sfxClips.ContainsKey(name))
        {
            StartCoroutine(PlayTempSFXRoutine(sfxClips[name], sfxVolume, pitch));
        }
        else
        {
            Debug.LogWarning($"音效 {name} 未找到！");
        }
    }

    /// <summary>
    /// 同时控制音量缩放和音调
    /// </summary>
    public void PlaySFX(string name, float volumeScale, float pitch)
    {
        if (!sfxEnabled) return;

        if (sfxClips.ContainsKey(name))
        {
            StartCoroutine(PlayTempSFXRoutine(sfxClips[name], sfxVolume * volumeScale, pitch));
        }
        else
        {
            Debug.LogWarning($"音效 {name} 未找到！");
        }
    }

    /// <summary>
    /// 创建临时音源播放的协程
    /// </summary>
    private System.Collections.IEnumerator PlayTempSFXRoutine(AudioClip clip, float volume, float pitch)
    {
        // 1. 创建一个临时的 GameObject
        GameObject tempGO = new GameObject("TempSFX_" + clip.name);
        tempGO.transform.SetParent(this.transform); // 挂在 AudioManager 下面，保持层级整洁

        // 2. 添加 AudioSource 并配置
        AudioSource tempSource = tempGO.AddComponent<AudioSource>();
        tempSource.clip = clip;
        tempSource.volume = volume;
        tempSource.pitch = pitch;
        tempSource.playOnAwake = false;
        tempSource.spatialBlend = 0f; // 确保是 2D 声音

        // 3. 播放
        tempSource.Play();

        // 4. 等待声音播放完毕 (长度 / 音调 = 实际播放时间)
        // 注意：如果 pitch < 1，时间会变长；pitch > 1，时间会变短
        float destroyDelay = clip.length / Mathf.Abs(pitch);

        // 5. 销毁临时对象
        Destroy(tempGO, destroyDelay + 0.1f); // 多加0.1秒缓冲

        yield return null;
    }
    /// <summary>
    /// 设置音效音量
    /// </summary>
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        UpdateSFXVolume();
        SavePlayerPrefs();
    }

    private void UpdateSFXVolume()
    {
        sfxSource.volume = sfxEnabled ? sfxVolume : 0f;
    }

    /// <summary>
    /// 获取音效音量
    /// </summary>
    public float GetSFXVolume()
    {
        return sfxVolume;
    }

    /// <summary>
    /// 设置音效开关
    /// </summary>
    public void SetSFXEnabled(bool enabled)
    {
        sfxEnabled = enabled;
        UpdateSFXVolume();
        SavePlayerPrefs();
    }

    /// <summary>
    /// 获取音效开关状态
    /// </summary>
    public bool IsSFXEnabled()
    {
        return sfxEnabled;
    }
    public void SetSFXPitch(float pitchValue)
    {
        sfxSource.pitch = pitchValue;
    }
    #endregion
}