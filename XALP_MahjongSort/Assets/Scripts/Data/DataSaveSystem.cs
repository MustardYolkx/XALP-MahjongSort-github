using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
public class DataSaveSystem : MonoBehaviour
{
    #region Instance
    // ----------------------------------------
    // 1. 静态字段 (Static Field)
    // 这是获取唯一实例的“入口”。
    // 外部脚本将通过 SaveSystem.Instance 来访问这个类。
    public static DataSaveSystem Instance { get; private set; }
    // private set 保证了外部不能随意设置这个 Instance
    // ----------------------------------------
    #endregion

    // 定义一个密钥，随便写，越长越复杂越好
    private const string ENCRYPTION_KEY = "MySecretKey_Unity_123456";

    public PlayerDefualtData player_defualtData;
 

    private void Awake()
    {
        #region Instance
        // 检查是否已经存在一个实例
        if (Instance != null && Instance != this)
        {
            // 如果已经有了，就销毁掉这个“多余的自己”
            Debug.LogWarning("场景中发现多余的 SaveSystem 实例，已销毁。");
            Destroy(this.gameObject);
            return;
        }

        // 如果不存在，就将自己设置为唯一的实例
        Instance = this;

        //  防止在切换场景时被销毁
        // 这是实现“跨场景”的关键，数据管理器必须持久存在
        DontDestroyOnLoad(this.gameObject);

        ////  首次加载时尝试读取存档
        //LoadData();
        #endregion
    }
    // 保存数据
    public void SaveData<T>(T data)
    {
        string fileName = typeof(T).Name;
        string path = Path.Combine(Application.persistentDataPath, fileName + ".sav");

       
        try
        {
            // 1. 把类转换成 JSON 字符串
            string json = JsonConvert.SerializeObject(data);

            // 【新增步骤】加密 JSON 字符串
            string encryptedJson = EncryptDecrypt(json);
            //// 2. 拼接保存路径
            //string path = Path.Combine(Application.persistentDataPath, "savefile.json");

            // 3. 写入文件
            File.WriteAllText(path, encryptedJson);

            Debug.Log("保存成功: " + path);
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveSystem] 保存失败 {fileName}: {e.Message}");
        }
    }

    // 读取数据
    public T LoadData<T>() where T : BaseData, new()
    {
        // 1. 获取类名作为文件名
        string fileName = typeof(T).Name;
        string path = Path.Combine(Application.persistentDataPath, fileName + ".sav");

        if (!File.Exists(path))
        {
            Debug.LogWarning($"[SaveSystem] 存档文件未找到: {fileName}。返回新的默认实例。");
            // 如果文件不存在，则返回一个新的默认对象 (这得益于 where T : new() 约束)
            return new T();
        }
        try
        {
            // 1. 读取文件内容
            string fileContent = File.ReadAllText(path);

            // 【新增步骤】解密成可读的 JSON
            string json = EncryptDecrypt(fileContent);
            // 2. 把 JSON 字符串还原成类
           
            T data = JsonConvert.DeserializeObject<T>(json);
            // 核心步骤：检查版本并执行升级
            data.VersionUpgrade(); // <-- 在数据返回给游戏前，执行升级逻辑
            //if (data is PlayerDeviceData playerData)
            //{
            //    Debug.Log($"[SaveSystem Load] 成功读取 Level: {playerData.cornSheller_Level}");
            //}
            Debug.Log($"[SaveSystem] 成功读取数据: {fileName}");
            return data;
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveSystem] 读取或反序列化失败 {fileName}. 返回新的默认实例。错误: {e.Message}");
            // 存档损坏或结构不兼容时，返回一个新的默认对象
            return new T();
        }

    }
    #region 具体数据操作
    #endregion
   
    
    #region 加密相关内容
    // 这个函数既用来加密，也用来解密
    private string EncryptDecrypt(string textToProcess)
    {
        StringBuilder input = new StringBuilder(textToProcess);
        StringBuilder output = new StringBuilder(textToProcess.Length);

        for (int i = 0; i < textToProcess.Length; i++)
        {
            // 将字符与密钥的对应字符进行异或运算
            char character = input[i];
            char keyChar = ENCRYPTION_KEY[i % ENCRYPTION_KEY.Length];
            character = (char)(character ^ keyChar);

            output.Append(character);
        }

        return output.ToString();
    }


    #endregion
}
