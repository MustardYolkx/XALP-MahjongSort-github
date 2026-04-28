using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 麻将贴图配置 - ScriptableObject
/// 提供清晰直观的贴图配置方式
/// </summary>
[CreateAssetMenu(fileName = "MahjongSpriteConfig", menuName = "MahjongSort2D/Mahjong Sprite Config")]
public class MahjongSpriteConfig : ScriptableObject
{
    [Header("配置模式")]
    public bool isDefualt;

    public int index;
    public string itemName;
    public Sprite previewImage;
    public ItemGetType itemGetType;
    public int value;
    [Tooltip("使用精灵图还是纯色")]
    public bool useSprites = true;

    [Header("万字牌 (1-9万)")]
    public Sprite wan1;
    public Sprite wan2;
    public Sprite wan3;
    public Sprite wan4;
    public Sprite wan5;
    public Sprite wan6;
    public Sprite wan7;
    public Sprite wan8;
    public Sprite wan9;

    [Header("筒字牌 (1-9筒)")]
    public Sprite tong1;
    public Sprite tong2;
    public Sprite tong3;
    public Sprite tong4;
    public Sprite tong5;
    public Sprite tong6;
    public Sprite tong7;
    public Sprite tong8;
    public Sprite tong9;

    [Header("条字牌 (1-9条)")]
    public Sprite tiao1;
    public Sprite tiao2;
    public Sprite tiao3;
    public Sprite tiao4;
    public Sprite tiao5;
    public Sprite tiao6;
    public Sprite tiao7;
    public Sprite tiao8;
    public Sprite tiao9;

    [Header("风牌")]
    public Sprite fengDong;  // 东风
    public Sprite fengNan;   // 南风
    public Sprite fengXi;    // 西风
    public Sprite fengBei;   // 北风

    [Header("箭牌")]
    public Sprite jianZhong; // 红中
    public Sprite jianFa;    // 发财
    public Sprite jianBai;   // 白板

    //[Header("简化类型（可选）")]
    //public Sprite type1;
    //public Sprite type2;
    //public Sprite type3;
    //public Sprite type4;
    //public Sprite type5;

    //[Header("颜色配置（当不使用精灵时）")]
    //public Color wanColor = new Color(1f, 0.5f, 0.5f);    // 万 - 红色
    //public Color tongColor = new Color(0.5f, 1f, 0.5f);   // 筒 - 绿色
    //public Color tiaoColor = new Color(0.5f, 0.5f, 1f);   // 条 - 蓝色
    //public Color fengColor = new Color(1f, 1f, 0.5f);     // 风 - 黄色
    //public Color jianColor = new Color(1f, 0.5f, 1f);     // 箭 - 紫色
    //public Color simpleColor1 = new Color(1f, 0.5f, 0.5f);
    //public Color simpleColor2 = new Color(0.5f, 1f, 0.5f);
    //public Color simpleColor3 = new Color(0.5f, 0.5f, 1f);
    //public Color simpleColor4 = new Color(1f, 1f, 0.5f);
    //public Color simpleColor5 = new Color(1f, 0.5f, 1f);

    public Sprite hiddenSprite;
    /// <summary>
    /// 根据麻将类型获取精灵
    /// </summary>
    public Sprite GetSprite(MahjongType type)
    {
        switch (type)
        {
            // 万
            case MahjongType.Wan1: return wan1;
            case MahjongType.Wan2: return wan2;
            case MahjongType.Wan3: return wan3;
            case MahjongType.Wan4: return wan4;
            case MahjongType.Wan5: return wan5;
            case MahjongType.Wan6: return wan6;
            case MahjongType.Wan7: return wan7;
            case MahjongType.Wan8: return wan8;
            case MahjongType.Wan9: return wan9;

            // 筒
            case MahjongType.Tong1: return tong1;
            case MahjongType.Tong2: return tong2;
            case MahjongType.Tong3: return tong3;
            case MahjongType.Tong4: return tong4;
            case MahjongType.Tong5: return tong5;
            case MahjongType.Tong6: return tong6;
            case MahjongType.Tong7: return tong7;
            case MahjongType.Tong8: return tong8;
            case MahjongType.Tong9: return tong9;

            // 条
            case MahjongType.Tiao1: return tiao1;
            case MahjongType.Tiao2: return tiao2;
            case MahjongType.Tiao3: return tiao3;
            case MahjongType.Tiao4: return tiao4;
            case MahjongType.Tiao5: return tiao5;
            case MahjongType.Tiao6: return tiao6;
            case MahjongType.Tiao7: return tiao7;
            case MahjongType.Tiao8: return tiao8;
            case MahjongType.Tiao9: return tiao9;

            // 风
            case MahjongType.Feng_Dong: return fengDong;
            case MahjongType.Feng_Nan: return fengNan;
            case MahjongType.Feng_Xi: return fengXi;
            case MahjongType.Feng_Bei: return fengBei;

            // 箭
            case MahjongType.Jian_Zhong: return jianZhong;
            case MahjongType.Jian_Fa: return jianFa;
            case MahjongType.Jian_Bai: return jianBai;

            //// 简化类型
            //case MahjongType.Type1: return type1;
            //case MahjongType.Type2: return type2;
            //case MahjongType.Type3: return type3;
            //case MahjongType.Type4: return type4;
            //case MahjongType.Type5: return type5;

            default: return null;
        }
    }

    public Sprite GetHiddenSprite()
    {
        return hiddenSprite;
    }
    /// <summary>
    /// 根据麻将类型获取颜色
    /// </summary>
    //public Color GetColor(MahjongType type)
    //{
    //    MahjongSuit suit = MahjongTypeHelper.GetSuit(type);

    //    switch (suit)
    //    {
    //        case MahjongSuit.Wan: return wanColor;
    //        case MahjongSuit.Tong: return tongColor;
    //        case MahjongSuit.Tiao: return tiaoColor;
    //        case MahjongSuit.Feng: return fengColor;
    //        case MahjongSuit.Jian: return jianColor;
    //        case MahjongSuit.Simple:
    //            switch (type)
    //            {
    //                case MahjongType.Type1: return simpleColor1;
    //                case MahjongType.Type2: return simpleColor2;
    //                case MahjongType.Type3: return simpleColor3;
    //                case MahjongType.Type4: return simpleColor4;
    //                case MahjongType.Type5: return simpleColor5;
    //            }
    //            break;
    //    }

    //    return Color.white;
    //}
}