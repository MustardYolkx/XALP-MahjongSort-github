using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 麻将块类型枚举
/// 包含传统麻将的主要类型和数字
/// </summary>
public enum MahjongType
{
    None = 0,

    // 万字牌 (1-9)
    Wan1 = 11,  // 一万
    Wan2 = 12,  // 二万
    Wan3 = 13,  // 三万
    Wan4 = 14,  // 四万
    Wan5 = 15,  // 五万
    Wan6 = 16,  // 六万
    Wan7 = 17,  // 七万
    Wan8 = 18,  // 八万
    Wan9 = 19,  // 九万

    // 筒字牌 (1-9)
    Tong1 = 21, // 一筒
    Tong2 = 22, // 二筒
    Tong3 = 23, // 三筒
    Tong4 = 24, // 四筒
    Tong5 = 25, // 五筒
    Tong6 = 26, // 六筒
    Tong7 = 27, // 七筒
    Tong8 = 28, // 八筒
    Tong9 = 29, // 九筒

    // 条字牌 (1-9)
    Tiao1 = 31, // 一条
    Tiao2 = 32, // 二条
    Tiao3 = 33, // 三条
    Tiao4 = 34, // 四条
    Tiao5 = 35, // 五条
    Tiao6 = 36, // 六条
    Tiao7 = 37, // 七条
    Tiao8 = 38, // 八条
    Tiao9 = 39, // 九条

    // 风牌
    Feng_Dong = 41,  // 东风
    Feng_Nan = 42,   // 南风
    Feng_Xi = 43,    // 西风
    Feng_Bei = 44,   // 北风

    // 箭牌
    Jian_Zhong = 51, // 红中
    Jian_Fa = 52,    // 发财
    Jian_Bai = 53,   // 白板

    // 简化类型（用于简单游戏）
    Type1 = 101,
    Type2 = 102,
    Type3 = 103,
    Type4 = 104,
    Type5 = 105,
}

/// <summary>
/// 麻将花色分类
/// </summary>
public enum MahjongSuit
{
    None = 0,
    Wan = 1,    // 万
    Tong = 2,   // 筒
    Tiao = 3,   // 条
    Feng = 4,   // 风
    Jian = 5,   // 箭
    Simple = 10 // 简化类型
}

/// <summary>
/// 麻将辅助工具类
/// </summary>
public static class MahjongTypeHelper
{
    /// <summary>
    /// 获取麻将的花色
    /// </summary>
    public static MahjongSuit GetSuit(MahjongType type)
    {
        int value = (int)type;

        if (value >= 11 && value <= 19) return MahjongSuit.Wan;
        if (value >= 21 && value <= 29) return MahjongSuit.Tong;
        if (value >= 31 && value <= 39) return MahjongSuit.Tiao;
        if (value >= 41 && value <= 44) return MahjongSuit.Feng;
        if (value >= 51 && value <= 53) return MahjongSuit.Jian;
        if (value >= 101 && value <= 105) return MahjongSuit.Simple;

        return MahjongSuit.None;
    }

    /// <summary>
    /// 获取麻将的数字（万筒条为1-9，其他返回0）
    /// </summary>
    public static int GetNumber(MahjongType type)
    {
        int value = (int)type;
        return value % 10;
    }

    /// <summary>
    /// 获取麻将的显示名称
    /// </summary>
    public static string GetDisplayName(MahjongType type)
    {
        switch (type)
        {
            // 万
            case MahjongType.Wan1: return "一万";
            case MahjongType.Wan2: return "二万";
            case MahjongType.Wan3: return "三万";
            case MahjongType.Wan4: return "四万";
            case MahjongType.Wan5: return "五万";
            case MahjongType.Wan6: return "六万";
            case MahjongType.Wan7: return "七万";
            case MahjongType.Wan8: return "八万";
            case MahjongType.Wan9: return "九万";

            // 筒
            case MahjongType.Tong1: return "一筒";
            case MahjongType.Tong2: return "二筒";
            case MahjongType.Tong3: return "三筒";
            case MahjongType.Tong4: return "四筒";
            case MahjongType.Tong5: return "五筒";
            case MahjongType.Tong6: return "六筒";
            case MahjongType.Tong7: return "七筒";
            case MahjongType.Tong8: return "八筒";
            case MahjongType.Tong9: return "九筒";

            // 条
            case MahjongType.Tiao1: return "一条";
            case MahjongType.Tiao2: return "二条";
            case MahjongType.Tiao3: return "三条";
            case MahjongType.Tiao4: return "四条";
            case MahjongType.Tiao5: return "五条";
            case MahjongType.Tiao6: return "六条";
            case MahjongType.Tiao7: return "七条";
            case MahjongType.Tiao8: return "八条";
            case MahjongType.Tiao9: return "九条";

            // 风
            case MahjongType.Feng_Dong: return "东风";
            case MahjongType.Feng_Nan: return "南风";
            case MahjongType.Feng_Xi: return "西风";
            case MahjongType.Feng_Bei: return "北风";

            // 箭
            case MahjongType.Jian_Zhong: return "红中";
            case MahjongType.Jian_Fa: return "发财";
            case MahjongType.Jian_Bai: return "白板";

            default: return type.ToString();
        }
    }

    /// <summary>
    /// 从花色和数字创建麻将类型
    /// </summary>
    public static MahjongType CreateType(MahjongSuit suit, int number)
    {
        if (number < 1 || number > 9) return MahjongType.None;

        switch (suit)
        {
            case MahjongSuit.Wan: return (MahjongType)(10 + number);
            case MahjongSuit.Tong: return (MahjongType)(20 + number);
            case MahjongSuit.Tiao: return (MahjongType)(30 + number);
            default: return MahjongType.None;
        }
    }
}

/// <summary>
/// 单个麻将块数据
/// </summary>
[Serializable]
public class MahjongTile
{
    public MahjongType type;
    public int isHidden;
    

    public MahjongTile(MahjongType type, int isHide = 0)
    {
        this.type = type;
        this.isHidden = isHide;
        
    }
    public MahjongTile Clone()
    {
        return new MahjongTile(this.type, this.isHidden);
    }
    public bool IsSameType(MahjongTile other)
    {
        return other != null && this.type == other.type;
    }
    /// <summary>
    /// 是否可以被移动（隐藏且未揭示的麻将不能被移动）
    /// </summary>
    public bool CanBeMoved()
    {
        return isHidden == 0;
    }

    /// <summary>
    /// 揭示隐藏的麻将
    /// </summary>
    public void Reveal()
    {
        if (isHidden == 1)
        {
            isHidden = 0;
        }
    }
}
