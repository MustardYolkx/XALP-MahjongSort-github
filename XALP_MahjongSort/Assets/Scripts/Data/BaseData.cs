using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseData
{
    // 存储在存档文件中的版本号
    public int SaveVersion { get; set; } = 1;

    // 抽象方法：所有子类必须实现具体的升级逻辑
    public abstract void VersionUpgrade();

    public abstract void OnInit();
}

