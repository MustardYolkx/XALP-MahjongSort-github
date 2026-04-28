using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 容器槽位配置 - 用于关卡配置
/// </summary>
[Serializable]
public class SlotConfig
{
    public int containerIndex;  // 容器编号
    public int slotIndex;       // 槽位编号
    public MahjongType tileType; // 麻将类型
    public int tileHidden;       // 麻将值（可选）
    

    public SlotConfig(int containerIndex, int slotIndex, MahjongType tileType, int tileHidden = 0)
    {
        this.containerIndex = containerIndex;
        this.slotIndex = slotIndex;
        this.tileType = tileType;
        this.tileHidden = tileHidden;
        
    }


}
