using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 2D麻将块视觉表现组件
/// 使用SpriteRenderer显示麻将外观
/// 支持通过MahjongSpriteConfig配置精灵和颜色
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class MahjongTileVisual2D : MonoBehaviour
{
    [Header("配置引用")]
    [SerializeField] private MahjongSpriteConfig spriteConfig;

    [Header("隐藏状态配置")]
    [SerializeField] private Sprite hiddenSprite; // 隐藏时显示的贴图（背面或问号）
    [SerializeField] private Color hiddenColor = new Color(0.5f, 0.5f, 0.5f, 1f); // 隐藏时的颜色

    [Header("备用配置（如果没有spriteConfig）")]
    [SerializeField] private Sprite[] typeSprites; // 旧的数组方式（备用）
    [SerializeField] private Color[] typeColors;   // 旧的颜色方式（备用）

    [Header("高亮效果")]
    [SerializeField] private Color highlightColor = new Color(1f, 1f, 0.5f, 1f);
    [SerializeField] private GameObject highlightEffect; // 高亮特效对象（可选）
    [SerializeField] private float highlightScaleMultiplier = 1.1f; // 高亮时的缩放

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private MahjongTile currentTile;
    private bool isHighlighted = false;
    private Vector3 originalScale;

    [SerializeField] private GameObject disappearVFXObj;

   public SpriteDissolveController dissolveController;

   
    
    // 全局精灵配置引用
    private static MahjongSpriteConfig globalSpriteConfig;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalScale = transform.localScale;
    }

    /// <summary>
    /// 设置麻将块数据并更新视觉
    /// </summary>
    public void SetTile(MahjongTile tile)
    {
        currentTile = tile;
        UpdateVisual();
    }
    public void SetTile(MahjongTile tile,MahjongSpriteConfig config)
    {
        
        spriteConfig = config;
        currentTile = tile;
        UpdateVisual();
        
    }
    /// <summary>
    /// 设置精灵配置（可以在运行时设置）
    /// </summary>
    public void SetSpriteConfig(MahjongSpriteConfig config)
    {
        spriteConfig = config;
        if (currentTile != null)
        {
            UpdateVisual();
        }
    }
    public void SetSpriteConfig()
    {
        
        if (currentTile != null)
        {
            UpdateVisual();
        }
    }

    public MahjongSpriteConfig GetSpriteConfig()
    {
        return spriteConfig;
    }
    /// <summary>
    /// 设置全局精灵配置（所有新创建的麻将都会使用）
    /// </summary>
    public static void SetGlobalSpriteConfig(MahjongSpriteConfig config)
    {
        globalSpriteConfig = config;
    }

    private void Start()
    {
        // 如果没有配置且有全局配置，使用全局配置
        if (spriteConfig == null && globalSpriteConfig != null)
        {
            spriteConfig = globalSpriteConfig;
            if (currentTile != null)
            {
                UpdateVisual();
            }
        }

        spriteConfig = GameManager.Instance.GetSpriteConfigByIndex(DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.EquipedTileSkin));
        if (disappearVFXObj != null)
        {
            disappearVFXObj.GetComponent<SpriteRenderer>().sprite = spriteConfig.hiddenSprite;
            disappearVFXObj.gameObject.SetActive(false);
        }
        
        //if (currentTile != null)
        //{
        //    UpdateVisual();
        //}
    }

    public void UpdataVisualFromHidden()
    {
        SpriteDissolveController dissolveCont = GetComponentInChildren<SpriteDissolveController>();
        if(dissolveController != null)
        {
            dissolveController.gameObject.SetActive(true);
            dissolveController.StartDisappear();
        }
        //// 检查是否是隐藏且未揭示的麻将
        //if (!(currentTile.isHidden == 0))
        //{
        //    // 显示隐藏贴图
        //    ShowHiddenVisual();
        //    return;
        //}
        //if (spriteConfig.useSprites)
        //{
        //    // 使用精灵图
        //    Sprite sprite = spriteConfig.GetSprite(currentTile.type);
        //    if (sprite != null)
        //    {
        //        spriteRenderer.sprite = sprite;
        //        originalColor = Color.white;
        //        spriteRenderer.color = originalColor;
        //    }
        //}

    }
    /// <summary>
    /// 更新视觉表现
    /// </summary>
    private void UpdateVisual()
    {
        if (currentTile == null || spriteRenderer == null)
            return;

        // 优先使用 MahjongSpriteConfig
        if (spriteConfig != null)
        {
            UpdateVisualFromConfig();
        }
        // 备用：使用旧的数组方式
        else
        {
            UpdateVisualFromArrays();
        }
    }

    /// <summary>
    /// 使用MahjongSpriteConfig更新视觉
    /// </summary>
    private void UpdateVisualFromConfig()
    {
        // 检查是否是隐藏且未揭示的麻将
        if (!(currentTile.isHidden ==0))
        {
            // 显示隐藏贴图
            ShowHiddenVisual();
            return;
        }
        if (spriteConfig.useSprites)
        {
            // 使用精灵图
            Sprite sprite = spriteConfig.GetSprite(currentTile.type);
            if (sprite != null)
            {
                spriteRenderer.sprite = sprite;
                originalColor = Color.white;
                spriteRenderer.color = originalColor;
            }
            else
            {
                // 如果没有精灵，回退到颜色
                Debug.LogWarning($"未找到 {currentTile.type} 的精灵，使用颜色显示");
                //UseColorDisplay();
            }
        }
        else
        {
            // 使用颜色显示
            //UseColorDisplay();
        }
    }

    #region Color Display
    ///// <summary>
    ///// 使用颜色显示（从config获取）
    ///// </summary>
    //private void UseColorDisplay()
    //{
    //    originalColor = spriteConfig.GetColor(currentTile.type);
    //    spriteRenderer.color = originalColor;

    //    // 如果没有设置精灵，使用一个默认的方块
    //    if (spriteRenderer.sprite == null)
    //    {
    //        // 可以在这里创建一个简单的方块精灵
    //        // 或者确保预制体已经有默认精灵
    //    }
    //}

    /// <summary>
    /// 使用旧的数组方式更新视觉（备用）
    /// </summary>
    private void UpdateVisualFromArrays()
    {
        int typeIndex = (int)currentTile.type - 1;

        // 方式1：使用不同的精灵图片
        if (typeSprites != null && typeSprites.Length > typeIndex && typeIndex >= 0)
        {
            spriteRenderer.sprite = typeSprites[typeIndex];
            originalColor = Color.white;
            spriteRenderer.color = originalColor;
        }
        // 方式2：使用不同的颜色
        else if (typeColors != null && typeColors.Length > typeIndex && typeIndex >= 0)
        {
            originalColor = typeColors[typeIndex];
            spriteRenderer.color = originalColor;
        }
        // 默认：使用花色颜色
        else
        {
            originalColor = GetDefaultColorForSuit(currentTile.type);
            spriteRenderer.color = originalColor;
        }
    }

    /// <summary>
    /// 获取花色的默认颜色
    /// </summary>
    private Color GetDefaultColorForSuit(MahjongType type)
    {
        MahjongSuit suit = MahjongTypeHelper.GetSuit(type);

        switch (suit)
        {
            case MahjongSuit.Wan: return new Color(1f, 0.5f, 0.5f);  // 万 - 红色
            case MahjongSuit.Tong: return new Color(0.5f, 1f, 0.5f); // 筒 - 绿色
            case MahjongSuit.Tiao: return new Color(0.5f, 0.5f, 1f); // 条 - 蓝色
            case MahjongSuit.Feng: return new Color(1f, 1f, 0.5f);   // 风 - 黄色
            case MahjongSuit.Jian: return new Color(1f, 0.5f, 1f);   // 箭 - 紫色
            case MahjongSuit.Simple:
                switch (type)
                {
                    case MahjongType.Type1: return new Color(1f, 0.5f, 0.5f);
                    case MahjongType.Type2: return new Color(0.5f, 1f, 0.5f);
                    case MahjongType.Type3: return new Color(0.5f, 0.5f, 1f);
                    case MahjongType.Type4: return new Color(1f, 1f, 0.5f);
                    case MahjongType.Type5: return new Color(1f, 0.5f, 1f);
                    default: return Color.white;
                }
            default: return Color.white;
        }
    }
    #endregion
    /// <summary>
    /// 设置高亮状态
    /// </summary>
    public void SetHighlight(bool highlight)
    {
        isHighlighted = highlight;

        if (spriteRenderer == null)
            return;

        if (highlight)
        {
            // 应用高亮效果
            //spriteRenderer.color = highlightColor;

            // 缩放效果
            transform.localScale = originalScale * highlightScaleMultiplier;

            // 显示高亮特效对象
            if (highlightEffect != null)
            {
                highlightEffect.SetActive(true);
            }
        }
        else
        {
            // 恢复原始颜色
            //spriteRenderer.color = originalColor;

            // 恢复原始缩放
            transform.localScale = originalScale;

            // 隐藏高亮特效
            if (highlightEffect != null)
            {
                highlightEffect.SetActive(false);
            }
        }
    }

    /// <summary>
    /// 设置排序层级（确保正确的渲染顺序）
    /// </summary>
    public void SetSortingOrder(int order)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.sortingOrder = order;
        }
        if (highlightEffect != null)
        {
            highlightEffect.GetComponent<SpriteRenderer>().sortingOrder = order-1;
        }
    }

    /// <summary>
    /// 设置透明度（用于动画效果）
    /// </summary>
    public void SetAlpha(float alpha)
    {
        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = alpha;
            spriteRenderer.color = color;
        }
    }

    /// <summary>
    /// 显示隐藏状态的视觉效果
    /// </summary>
    private void ShowHiddenVisual()
    {
        if (hiddenSprite != null)
        {
            spriteRenderer.sprite = spriteConfig.GetHiddenSprite();
            originalColor = hiddenColor;
            spriteRenderer.color = originalColor;
        }
        else
        {
            // 如果没有设置隐藏贴图，使用灰色显示
            originalColor = hiddenColor;
            spriteRenderer.color = originalColor;
            Debug.LogWarning("未设置隐藏贴图 (hiddenSprite)，使用默认颜色");
        }
    }
    /// <summary>
    /// 揭示隐藏的麻将
    /// </summary>
    public void RevealTile()
    {
        if (currentTile != null && currentTile.isHidden ==0)
        {
            currentTile.Reveal();
            UpdateVisual();
            UpdataVisualFromHidden();
        }
    }

    /// <summary>
    /// 检查麻将是否可以被移动
    /// </summary>
    public bool CanBeMoved()
    {
        return currentTile != null && currentTile.CanBeMoved();
    }
}