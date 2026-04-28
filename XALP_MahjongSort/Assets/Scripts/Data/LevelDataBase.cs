using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelDataBase 
{
    public int levelIndex;
    public bool isPerfect;
    public bool isComplete;
    public int triedTimes;
    public int levelPathIndex;
    // 该关卡已通过道具扩展的容器数量
    public int expandedContainerCount = 0;

    public int totalUndoUseTime;
}
