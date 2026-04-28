using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;


/// <summary>
/// 2D容器类 - 管理一个容器中的所有槽位和麻将块
/// </summary>
public class MahjongContainer2D : MonoBehaviour, IPointerDownHandler
{
    [Header("容器配置")]
    [SerializeField] private int containerIndex;
    [SerializeField] private int capacity; // 容量（槽位数量）
    [SerializeField] private Transform topPostion;
    [Header("预制体引用")]
    [SerializeField] private GameObject tilePrefab; // 麻将块预制体
    [SerializeField] private GameObject slotPrefab; // 空槽预制体（背景）
   
    [Header("布局配置")]
    [SerializeField] private Transform slotsParent; // 槽位父物体
    [SerializeField] private float slotSpacing = 0.1f; // 槽位之间的额外间距
    [SerializeField] private bool autoDetectSlotSize = true; // 自动检测槽位尺寸
    [SerializeField] private Vector2 slotSize = new Vector2(1.5f, 2.0f); // 槽位尺寸（与麻将块一致）

    [Header("容器背景")]
    [SerializeField] private SpriteRenderer containerBackground; // 容器整体背景
    [SerializeField] private SpriteRenderer containerShadow;
    [SerializeField] private SpriteRenderer containerLightVfx;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color selectedColor = Color.yellow;

    [Header("容器锁定")]
    [SerializeField] private GameObject lockOverlay; // 锁定遮罩对象
    [SerializeField] private SpriteRenderer lockImage; // 锁图标
    [SerializeField] private SpriteRenderer unlockTileIcon; // 解锁麻将图标
    [SerializeField] private TMPro.TextMeshPro unlockText; // 解锁提示文字
                                                            // 锁定状态
    [Header("配置引用")]
    [SerializeField] private MahjongSpriteConfig spriteConfig;

    private bool isLocked = false;
    private ContainerLockConfig lockConfig;

    private Coroutine lockDisappearCoroutine;
    private int tweenId_lockOverlay;
    private int tweenId_lockOverlayValue;
    // 完成状态追踪（首次填满同类型）
    private bool hasBeenCompleted = false; // 是否已触发过完成判定

    private bool isAnimation;
    // 槽位GameObject列表（从底部到顶部）
    private List<GameObject> slotObjects = new List<GameObject>();

    // 存储麻将块的列表（从底部到顶部）
    private List<MahjongTile> tiles = new List<MahjongTile>();

    // 存储麻将块GameObject的列表
    private List<GameObject> tileObjects = new List<GameObject>();

    // 是否被选中
    private bool isSelected = false;

    public int ContainerIndex => containerIndex;
    public int Capacity => capacity;
    public int CurrentCount => tiles.Count;
    public bool IsFull => tiles.Count >= capacity;
    public bool IsEmpty => tiles.Count == 0;
    public bool IsSelected => isSelected;
    public Vector2 SlotSize => slotSize;
    public float SlotSpacing => slotSpacing;
    public bool HasBeenCompleted => hasBeenCompleted; // 是否已完成过
    public bool IsLocked => isLocked;
    public bool IsAnimation { get ; set; }
    private void Start()
    {
        
    }
    /// <summary>
    /// 初始化容器
    /// </summary>
    public void Initialize(int index, int containerCapacity)
    {
        
        containerIndex = index;
        capacity = containerCapacity;
        HideLockOverlay();
        tiles.Clear();
        tileObjects.Clear();

        // 清理已有槽位
        ClearSlots();

        // 检测槽位尺寸
        if (autoDetectSlotSize && slotPrefab != null)
        {
            DetectSlotSize();
        }
        if(spriteConfig == null)
        {

            spriteConfig = tilePrefab.GetComponent<MahjongTileVisual2D>().GetSpriteConfig();
         }
        // 生成所有空槽位
        GenerateSlots();

        // 设置容器背景颜色
        if (containerBackground != null)
        {
            //containerBackground.color = normalColor;
        }

        Debug.Log($"[容器{index}] 初始化完成 - 容量:{capacity}, 槽位尺寸:{slotSize}, 已生成{slotObjects.Count}个空槽");
    }

    #region Initialize Func
    public void SetSpriteConfig(MahjongSpriteConfig sprite_Config)
    {
        spriteConfig = sprite_Config;
    }
    public void SetContainerSize()
    {
        // 计算容器高度
        float containerHeight = capacity * (slotSize.y + slotSpacing);
        float containerWidth = slotSize.x;
        // 设置容器背景的尺寸

        if (containerBackground != null)
        {
            // 调整Scale来改变尺寸
            //containerBackground.transform.localScale = new Vector3(
            //    containerWidth,
            //    containerHeight,
            //    1f
            //);
            float adjustSize = 0.5f;
            containerBackground.GetComponent<SpriteRenderer>().size = new Vector2(
                containerWidth+ adjustSize,
                containerHeight+ adjustSize
            );
        }
        if (containerShadow != null)
        {
            float adjustSize =1f;
            containerShadow.GetComponent<SpriteRenderer>().size = new Vector2(
                containerWidth + adjustSize,
                containerHeight + adjustSize
                
            );
            //containerBackground.transform.localPosition = GetSlotPosition(0);
        }
        if (containerLightVfx != null)
        {
            float adjustSize = 1f;
            containerLightVfx.GetComponent<SpriteRenderer>().size = new Vector2(
                containerWidth + adjustSize,
                containerHeight + adjustSize + 0.7f

            );
        }
        topPostion.localPosition = new Vector3(0, containerHeight ,0);
        slotsParent.localPosition = new Vector2(0, -containerHeight / 2 + slotSize.y/2f);


        float adjustColliderSizeX = 1.5f;
        float adjustColliderSizeY = 1f;
        // 调整Collider尺寸
        var boxCollider = GetComponent<BoxCollider2D>();
        if (boxCollider != null)
        {
            boxCollider.size = new Vector2(containerWidth+ adjustColliderSizeX, containerHeight+ adjustColliderSizeY);
            boxCollider.offset = Vector2.zero;
        }

        //// 通知容器更新槽位间距
        //UpdateSlotSpacing(slotHeight);

    }

        /// <summary>
        /// 检测槽位尺寸（从槽位预制体）
        /// </summary>
        private void DetectSlotSize()
        {
            var spriteRenderer = slotPrefab.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null && spriteRenderer.sprite != null)
            {
                Bounds bounds = spriteRenderer.bounds;
                slotSize = new Vector2(bounds.size.x, bounds.size.y);
                Debug.Log($"[容器{containerIndex}] 自动检测槽位尺寸: {slotSize}");
            }
            else
            {
                Debug.LogWarning($"[容器{containerIndex}] 无法自动检测槽位尺寸，使用默认值: {slotSize}");
            }
        }

        /// <summary>
        /// 清理所有槽位
        /// </summary>
        private void ClearSlots()
        {
            foreach (var slot in slotObjects)
            {
                if (slot != null)
                {
                    if (Application.isPlaying)
                        Destroy(slot);
                    else
                        DestroyImmediate(slot);
                }
            }
            slotObjects.Clear();
        }

        /// <summary>
        /// 生成所有空槽位
        /// </summary>
        private void GenerateSlots()
        {
            if (slotPrefab == null)
            {
                Debug.LogError($"[容器{containerIndex}] 槽位预制体未设置！");
                return;
            }

            for (int i = 0; i < capacity; i++)
            {
                // 实例化槽位
                GameObject slotObj = Instantiate(slotPrefab, slotsParent);
                slotObj.name = $"Slot_{i}";

                // 设置槽位位置
                slotObj.transform.localPosition = GetSlotPosition(i);

                slotObjects.Add(slotObj);
            }

            Debug.Log($"[容器{containerIndex}] 生成了 {slotObjects.Count} 个槽位");
        }

        /// <summary>
        /// 获取槽位的位置（基于槽位尺寸）
        /// </summary>
        private Vector3 GetSlotPosition(int slotIndex)
        {
            
            // 槽位向上堆叠，每个槽位占用 slotSize.y + slotSpacing 的高度
            float yOffset = slotIndex * (slotSize.y + slotSpacing)/*+ slotSize.y*0.5f*/;
            return new Vector3(0, yOffset, 0);
        
        }
    
        /// <summary>
        /// 更新槽位间距（由GameManager调用）
        /// </summary>
        public void UpdateSlotSpacing(float spacing)
        {
            slotSpacing = spacing;
            RefreshSlotPositions();
        }

        /// <summary>
        /// 刷新所有槽位的位置
        /// </summary>
        private void RefreshSlotPositions()
        {
            for (int i = 0; i < slotObjects.Count; i++)
            {
                if (slotObjects[i] != null)
                {
                    slotObjects[i].transform.localPosition = GetSlotPosition(i);
                }
            }

            // 同时刷新麻将块位置
            RefreshTilePositions();
        }
    #endregion

    #region Move and Place
    /// <summary>
    /// 刷新所有麻将块的位置
    /// </summary>
    private void RefreshTilePositions()
        {
            for (int i = 0; i < tileObjects.Count; i++)
            {
                if (tileObjects[i] != null)
                {
                    tileObjects[i].transform.localPosition = GetSlotPosition(i);
                }
            }
        }

        /// <summary>
        /// 获取顶层麻将块
        /// </summary>
        public MahjongTile GetTopTile()
        {
            if (tiles.Count == 0) return null;
            return tiles[tiles.Count - 1];
        }

        /// <summary>
        /// 获取顶层的指定类型麻将块数量
        /// </summary>
        public int GetTopTileCount(MahjongType type)
        {
            int count = 0;
            for (int i = tiles.Count - 1; i >= 0; i--)
            {
                if (tiles[i].type == type && tiles[i].isHidden == 0)
                    count++;
                else
                    break; // 遇到不同类型就停止
            }
            return count;
        }

        /// <summary>
        /// 检查是否所有麻将都是同一类型
        /// </summary>
        public bool IsAllSameType()
        {
            if (tiles.Count == 0) return false;

            MahjongType firstType = tiles[0].type;
            foreach (var tile in tiles)
            {
                if (tile.type != firstType)
                    return false;
            }
            return true;
        }

        /// <summary>
        /// 添加麻将到指定槽位（用于初始化）
        /// </summary>
        public void AddTileToSlot(int slotIndex, MahjongTile tile)
        {
            if (slotIndex >= capacity)
            {
                Debug.LogError($"槽位索引 {slotIndex} 超出容量 {capacity}");
                return;
            }

            // 确保列表大小足够
            while (tiles.Count <= slotIndex)
            {
                tiles.Add(null);
                tileObjects.Add(null);
            }

            tiles[slotIndex] = tile;

            // 创建2D精灵对象
            if (tilePrefab != null)
            {
                GameObject tileObj = Instantiate(tilePrefab, slotsParent);
                tileObj.transform.localPosition = GetSlotPosition(slotIndex);

                // 设置麻将块的视觉表现
                var tileVisual = tileObj.GetComponent<MahjongTileVisual2D>();
                if (tileVisual != null)
                {

                    tileVisual.SetSpriteConfig(GameManager.Instance.GetSpriteConfigByIndex(DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.EquipedTileSkin)));

                tileVisual.SetTile(tile);
                }

                tileObjects[slotIndex] = tileObj;
            }
        }

        /// <summary>
        /// 移除顶层的指定数量麻将
        /// </summary>
        public List<MahjongTile> RemoveTopTiles(int count)
        {
            List<MahjongTile> removedTiles = new List<MahjongTile>();

            for (int i = 0; i < count && tiles.Count > 0; i++)
            {
                int lastIndex = tiles.Count - 1;
                removedTiles.Add(tiles[lastIndex]);
                tiles.RemoveAt(lastIndex);

                // 不立即销毁GameObject，等动画结束后处理
                if (tileObjects.Count > lastIndex && tileObjects[lastIndex] != null)
                {
                    tileObjects.RemoveAt(lastIndex);
                }
            }
        // 检查是否需要揭示新的顶部麻将
        CheckAndRevealTopTile();
        return removedTiles;
        }
    /// <summary>
    /// 检查并揭示顶部隐藏的麻将（当上面的麻将被移走后）
    /// </summary>
    private void CheckAndRevealTopTile()
    {
        if (tiles.Count > 0)
        {
            var topTile = tiles[tiles.Count - 1];
            if (topTile.isHidden == 1)
            {
                Debug.Log($"容器{containerIndex}自动揭示顶部隐藏麻将: {topTile.type}");
                RevealTopTile();
            }
        }
    }
    /// <summary>
    /// 添加麻将到顶部
    /// </summary>
    public void AddTiles(List<MahjongTile> tilesToAdd)
        {
            foreach (var tile in tilesToAdd)
            {
                tiles.Add(tile);
            GenerateMahjontTile(tile);
                //// 创建视觉对象
                //if (tilePrefab != null)
                //{
                //    GameObject tileObj = Instantiate(tilePrefab, slotsParent);
                //    tileObj.transform.localPosition = GetSlotPosition(tiles.Count - 1);

            //    var tileVisual = tileObj.GetComponent<MahjongTileVisual2D>();
            //    if (tileVisual != null)
            //    {
            //        tileVisual.SetTile(tile);
            //    }

            //    tileObjects.Add(tileObj);
            //}
            }
        }
    public void GenerateMahjontTile(MahjongTile tile)
    {
        // 创建视觉对象
        if (tilePrefab != null)
        {
            GameObject tileObj = Instantiate(tilePrefab, slotsParent);
            tileObj.transform.localPosition = GetSlotPosition(tiles.Count - 1);

            var tileVisual = tileObj.GetComponent<MahjongTileVisual2D>();
            if (tileVisual != null)
            {
                tileVisual.SetTile(tile, GameManager.Instance.GetSpriteConfigByIndex(DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.EquipedTileSkin)));
            }

            tileObjects.Add(tileObj);
        }
    }
    public void HideOrShowMahjongTileByIndex(int index,bool isHide)
    {
        Color showColor = new Color(Color.white.r, Color.white.g, Color.white.b, 0);
        Color hideColor = new Color(Color.white.r, Color.white.g, Color.white.b, Color.white.a);
        tileObjects[index].GetComponent<SpriteRenderer>().color = isHide ? showColor : hideColor;
    }
    #endregion
    #region Hide Function
    /// <summary>
    /// 检查顶部麻将是否被隐藏
    /// </summary>
    public bool IsTopTileHidden()
    {
        if (tiles.Count == 0) return false;
        var topTile = tiles[tiles.Count - 1];
        return topTile.isHidden ==1;
    }

    /// <summary>
    /// 揭示顶部隐藏的麻将
    /// </summary>
    public void RevealTopTile()
    {
        if (tiles.Count == 0) return;

        var topTile = tiles[tiles.Count - 1];
        if (topTile.isHidden ==1)
        {
            topTile.Reveal();

            // 更新视觉
            if (tileObjects.Count > 0 && tileObjects[tileObjects.Count - 1] != null)
            {
                var visual = tileObjects[tileObjects.Count - 1].GetComponent<MahjongTileVisual2D>();
                if (visual != null)
                {
                    visual.RevealTile();
                }
            }

            Debug.Log($"容器{containerIndex}揭示顶部麻将: {topTile.type}");
        }
    }

    public void RevealAllTile() 
    {
        for (int i =0;i<tiles.Count;i++) 
        {
            if(tiles[i].isHidden == 1)
            {
                tiles[i].Reveal();
                tileObjects[i].GetComponent<MahjongTileVisual2D>().RevealTile();
            }
        }
    }

    #endregion

    #region Container Lock
    /// <summary>
    /// 锁定容器
    /// </summary>
    public void Lock(ContainerLockConfig config)
    {
        isLocked = true;
        lockConfig = config;

        ShowLockOverlay();

        Debug.Log($"容器{containerIndex}已锁定: 需要{(config.unlockCount > 0 ? config.unlockCount.ToString() : "全部")}{MahjongTypeHelper.GetDisplayName(config.unlockType)}");
    }

    /// <summary>
    /// 解锁容器
    /// </summary>
    public void Unlock()
    {
        if (!isLocked)
            return;

        isLocked = false;
        HideLockOverlay(true);

        Debug.Log($"容器{containerIndex}已解锁！");

        // 可以添加解锁特效
        // PlayUnlockEffect();
    }

    /// <summary>
    /// 显示锁定遮罩
    /// </summary>
    private void ShowLockOverlay()
    {
        //StartCoroutine(LockOverlayAppearSequence());
        if (lockDisappearCoroutine != null)
        {
            StopCoroutine(lockDisappearCoroutine);
        }
        if (lockOverlay != null)
        {
            LeanTween.cancel(tweenId_lockOverlay); // 停止位移动画
                                           // 如果你使用了 LeanTween.value，建议也取消掉
            LeanTween.cancel(tweenId_lockOverlayValue);
        }
        //StopAllCoroutines();
        if (lockOverlay != null)
        {
            lockOverlay.SetActive(true);
            lockOverlay.transform.localPosition = Vector3.zero;
            lockImage.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
            unlockTileIcon.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
            lockImage.GetComponent<SpriteRenderer>().size = containerBackground.GetComponent<SpriteRenderer>().size;
            // 更新解锁提示
            if (unlockText != null && lockConfig != null)
            {
                string countText = lockConfig.unlockCount > 0 ?
                    lockConfig.unlockCount.ToString() + "个" : "全部";
                unlockText.text = $"需要{countText}\n{MahjongTypeHelper.GetDisplayName(lockConfig.unlockType)}";
            }

            // TODO: 设置解锁麻将图标
            if (unlockTileIcon != null && spriteConfig != null)
            {
                MahjongSpriteConfig spConfig = GameManager.Instance.GetSpriteConfigByIndex(DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.EquipedTileSkin));
                unlockTileIcon.sprite = spConfig.GetSprite(lockConfig.unlockType);
            }
        }
    }
    public void UpdateLockIcon(MahjongSpriteConfig spConfig)
    {
        // 增加 !isLocked 或 lockConfig == null 的检查
        if (!isLocked || lockConfig == null)
        {
            return;
        }

        if (lockOverlay != null && unlockTileIcon != null)
        {
            // 确保传入的配置不为空
            if (spConfig != null)
            {
                unlockTileIcon.sprite = spConfig.GetSprite(lockConfig.unlockType);
            }
        }
    }
    /// <summary>
    /// 隐藏锁定遮罩
    /// </summary>
    public void HideLockOverlay(bool playAnimation = false)
    {
       
        if (lockOverlay != null)
        {
            if (!playAnimation)
            {
                lockOverlay.SetActive(false);
               //MahjongGameManager2D.Instance.isSavingUndoState = false;
            }
            else
            {
                lockDisappearCoroutine = StartCoroutine(LockOverlayDisappearSequence());
            }
            
        }
    }
    IEnumerator LockOverlayDisappearSequence()
    {
        
        float targetPos = 2f;
        float animTime = 0.7f;
        Color originColor = lockImage.GetComponent<SpriteRenderer>().color;
        tweenId_lockOverlay = LeanTween.moveLocalY(lockOverlay, targetPos, animTime).id;

        tweenId_lockOverlayValue = LeanTween.value(1, 0, animTime).setOnUpdate((float op) => {
            lockImage.GetComponent<SpriteRenderer>().color = new Color(originColor.r, originColor.g, originColor.b, op);
            unlockTileIcon.GetComponent<SpriteRenderer>().color = new Color(originColor.r, originColor.g, originColor.b, op);
        }).id;
        yield return new WaitForSeconds(animTime);
        lockImage.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
        unlockTileIcon.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
        lockOverlay.SetActive(false);
        
        //MahjongGameManager2D.Instance.isSavingUndoState = false;
    }
    /// <summary>
    /// 获取锁定配置
    /// </summary>
    public ContainerLockConfig GetLockConfig()
    {
        return lockConfig;
    }
    #endregion
    #region Select Animation and Effect
    /// <summary>
    /// 设置选中状态
    /// </summary>
    public void SetSelected(bool selected,bool isSameContainer = false)
    {
        isSelected = selected;

        // 改变容器背景颜色
        if (containerBackground != null)
        {
            //containerBackground.color = selected ? selectedColor : normalColor;
        }
        if (containerLightVfx != null) 
        {
            //containerLightVfx.gameObject.SetActive(selected);
        }
        // 顶部麻将的选中效果
        if (tileObjects.Count > 0 && tileObjects[tileObjects.Count - 1] != null)
        {
            var topTileObj = tileObjects[tileObjects.Count - 1];
            var visual = topTileObj.GetComponent<MahjongTileVisual2D>();

            if (visual != null)
            {
                visual.SetHighlight(selected);
            }

            // 选中时：顶部麻将上升
            // 取消选中时：顶部麻将下降回原位
            AnimateTopTile(topTileObj, selected, isSameContainer);
        }
    }
    
    /// <summary>
    /// 顶部麻将的上升/下降动画
    /// </summary>
    private void AnimateTopTile(GameObject tileObj, bool selected,bool isSameContainer = false)
    {
        if (tileObj == null) return;

        // 停止之前的动画
        StopAllCoroutines();

        // 开始新的动画
        StartCoroutine(AnimateTopTileCoroutine(tileObj, selected, isSameContainer));
    }

    /// <summary>
    /// 顶部麻将动画协程
    /// </summary>
    private IEnumerator AnimateTopTileCoroutine(GameObject tileObj, bool selected,bool isSameContainer = false)
    {
        float duration = 0.2f; // 动画时长
        float raiseHeight = 0.5f; // 上升高度

        int topIndex = tileObjects.Count - 1;
        Vector3 normalPos = GetSlotPosition(topIndex); // 正常位置
        //Vector3 raisedPos = normalPos + new Vector3(0, raiseHeight, 0); // 上升位置
        Vector3 raisedPos = topPostion.localPosition; // 上升位置

        Vector3 startPos = tileObj.transform.localPosition;
        Vector3 targetPos = selected ? raisedPos : normalPos;
        //int originSortingOrder = tileObj.GetComponent<SpriteRenderer>().sortingOrder;
        if (selected)
        {
            tileObj.GetComponent<SpriteRenderer>().sortingOrder = 999;
            tileObj.GetComponent<MahjongTileVisual2D>().SetSortingOrder(999);
        }
       
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // 使用缓动函数
            float smoothT = selected ?
                Mathf.Sin(t * Mathf.PI * 0.5f) : // 上升：ease-out
                1f - Mathf.Cos(t * Mathf.PI * 0.5f); // 下降：ease-in

            tileObj.transform.localPosition = Vector3.Lerp(startPos, targetPos, smoothT);

            yield return null;
        }
        if (!selected) 
        { 
            tileObj.GetComponent<SpriteRenderer>().sortingOrder = 0;
            tileObj.GetComponent<MahjongTileVisual2D>().SetSortingOrder(0);
            if (isSameContainer)
            {
                AudioManager.Instance.PlaySFX("PlaceMahjongTile",2.2f);
                MahjongGameManager2D.Instance.PlayPlaceVFX(GetSlotWorldPosition(topIndex) - new Vector3(0, slotSize.y / 2 - 0.3f, 0));
            }
               
        }
        // 确保到达目标位置
        tileObj.transform.localPosition = targetPos;
    }
    public IEnumerator MoveTileToTop(GameObject tileObj)
    {
        float duration = 0.15f; // 动画时长
        

        int topIndex = tileObjects.Count - 1;
        Vector3 normalPos = GetSlotPosition(topIndex); // 正常位置
        //Vector3 raisedPos = normalPos + new Vector3(0, raiseHeight, 0); // 上升位置
        Vector3 raisedPos = topPostion.localPosition; // 上升位置

        Vector3 startPos = tileObj.transform.localPosition;
        Vector3 targetPos = raisedPos;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // 使用缓动函数
            float smoothT = Mathf.Sin(t * Mathf.PI * 0.5f); // 上升：ease-out
                

            tileObj.transform.localPosition = Vector3.Lerp(startPos, targetPos, smoothT);

            yield return null;
        }

        // 确保到达目标位置
        tileObj.transform.localPosition = targetPos;
    }
    #endregion
    #region Get Info
    /// <summary>
    /// 获取剩余空间
    /// </summary>
    public int GetRemainingSpace()
        {
            return capacity - tiles.Count;
        }

        /// <summary>
        /// 获取顶部麻将块的GameObject（用于动画）
        /// </summary>
        public GameObject GetTopTileObject()
        {
            if (tileObjects.Count == 0) return null;
            return tileObjects[tileObjects.Count - 1];
        }

        /// <summary>
        /// 获取顶部指定数量的麻将块GameObject
        /// </summary>
        public List<GameObject> GetTopTileObjects(int count)
        {
            List<GameObject> result = new List<GameObject>();
            int startIndex = Mathf.Max(0, tileObjects.Count - count);

            for (int i = startIndex; i < tileObjects.Count; i++)
            {
                result.Add(tileObjects[i]);
            }

            return result;
        }

        /// <summary>
        /// 获取容器世界位置
        /// </summary>
        public Vector3 GetWorldPosition()
        {
            return transform.position;
        }

        /// <summary>
        /// 获取槽位的世界位置
        /// </summary>
        public Vector3 GetSlotWorldPosition(int slotIndex)
        {
            Vector3 localPos = GetSlotPosition(slotIndex);
            return slotsParent.TransformPoint(localPos);
        }

        public Vector3 GetContainerTopPointWorldPosition()
        {
            return topPostion.position;
        }
    public Vector3 GetContainerTopPointLocalPosition()
    {
        return topPostion.localPosition;
    }
    #endregion
    /// <summary>
    /// 清空容器（用于重置）
    /// </summary>
    public void Clear()
        {
            tiles.Clear();

            foreach (var obj in tileObjects)
            {
                if (obj != null)
                    Destroy(obj);
            }
            tileObjects.Clear();

            isSelected = false;

            if (containerBackground != null)
            {
                //containerBackground.color = normalColor;
            }
        }
    #region Record Function
    /// <summary>
    /// 获取容器中所有麻将（用于快照）
    /// </summary>
    public List<MahjongTile> GetAllTiles()
    {
        return new List<MahjongTile>(tiles);
    }

    public List<GameObject> GetAllTileObject()
    {
        return new List<GameObject>(tileObjects);
    }
    /// <summary>
    /// 清空容器并重新设置麻将（用于恢复快照）
    /// </summary>
    public void RestoreTiles(List<MahjongTile> tilesToRestore)
    {
        // 清空现有麻将
        ClearAllTiles();

        // 重新添加麻将
        for (int i = 0; i < tilesToRestore.Count; i++)
        {
            AddTileToSlot(i, tilesToRestore[i]);
        }
    }

    /// <summary>
    /// 清空所有麻将
    /// </summary>
    public void ClearAllTiles()
    {
        // 销毁所有麻将GameObject
        foreach (var tileObj in tileObjects)
        {
            if (tileObj != null)
            {
                Destroy(tileObj);
            }
        }

        tiles.Clear();
        tileObjects.Clear();
    }
    #endregion

    #region Add Container
    /// <summary>
    /// 更新容器容量（动态添加槽位）
    /// </summary>
    public void UpdateCapacity(int newCapacity)
    {
        if (newCapacity < capacity)
        {
            Debug.LogWarning($"[容器{containerIndex}] 新容量 {newCapacity} 不大于当前容量 {capacity}");
            return;
        }

        int oldCapacity = capacity;
        capacity = newCapacity;

        // 生成新的槽位
        if (slotPrefab == null)
        {
            Debug.LogError($"[容器{containerIndex}] 槽位预制体未设置！");
            return;
        }

        for (int i = oldCapacity; i < newCapacity; i++)
        {
            GameObject slotObj = Instantiate(slotPrefab, slotsParent);
            slotObj.name = $"Slot_{i}";
            slotObj.transform.localPosition = GetSlotPosition(i);
            slotObjects.Add(slotObj);
        }

        // 更新容器尺寸（碰撞体和背景）
        UpdateContainerSize();

        Debug.Log($"[容器{containerIndex}] 容量已更新 {oldCapacity} → {newCapacity}，新增 {newCapacity - oldCapacity} 个槽位");
    }

    /// <summary>
    /// 更新容器尺寸（碰撞体和背景）
    /// </summary>
    private void UpdateContainerSize()
    {
        // 计算容器总高度
        float totalContainerHeight = MahjongGameManager2D.Instance.GetCurrentLevelConfig().slotsPerContainer * (slotSize.y + slotSpacing);
        float currentContainerHeight = capacity * (slotSize.y + slotSpacing);
        
        float containerWidth = slotSize.x;

        float correctionPos = (capacity - 1) * (slotSize.y / 2);
        if (containerBackground != null)
        {
            //// 调整Scale来改变尺寸
            //containerBackground.transform.localScale = new Vector3(
            //    containerWidth,
            //    currentContainerHeight,
            //    1f
            //);
            float adjustSize = 0.5f;
            containerBackground.GetComponent<SpriteRenderer>().size = new Vector2(
                containerWidth + adjustSize,
                currentContainerHeight + adjustSize
            );

            containerBackground.transform.localPosition = new Vector3(0, (-totalContainerHeight / 2 + slotSize.y / 2f )+ correctionPos, 0);
        }
        if (containerShadow != null)
        {
            float adjustSize = 1f;
            containerShadow.GetComponent<SpriteRenderer>().size = new Vector2(
                containerWidth + adjustSize,
                currentContainerHeight + adjustSize

            );
            containerShadow.transform.localPosition = new Vector3(0, (-totalContainerHeight / 2 + slotSize.y / 2f) + correctionPos, 0);
        }
        if (containerLightVfx != null)
        {
            float adjustSize = 1f;
            containerLightVfx.GetComponent<SpriteRenderer>().size = new Vector2(
               containerWidth + adjustSize,
               currentContainerHeight + adjustSize + 0.7f

           );
            containerLightVfx.transform.localPosition = new Vector3(0, (-totalContainerHeight / 2 + slotSize.y / 2f) + correctionPos, 0);
        }

        topPostion.localPosition = new Vector3(0, currentContainerHeight, 0);
        slotsParent.localPosition = new Vector2(0, -totalContainerHeight / 2 + slotSize.y / 2f);

        float adjustColliderSizeX = 1.5f;
        float adjustColliderSizeY = 1f;
        // 调整Collider尺寸
        var boxCollider = GetComponent<BoxCollider2D>();
        if (boxCollider != null)
        {
            boxCollider.size = new Vector2(containerWidth+ adjustColliderSizeX, currentContainerHeight+ adjustColliderSizeY);
            boxCollider.offset = Vector2.zero;
            //// 调整碰撞体位置（底部对齐）
            ////float bottomAlignY = (containerHeight / 2f);
            //boxCollider.offset = new Vector2(0, -totalContainerHeight / 2 + correctionPos);
            boxCollider.offset = new Vector2(0, (-totalContainerHeight / 2 + slotSize.y / 2f) + correctionPos);
        }
    }
    #endregion
    #region Completion State
    /// <summary>
    /// 检查容器是否满且类型一致
    /// </summary>
    public bool IsFullWithSameType()
    {
        if (!IsFull) return false;
        if (tiles.Count == 0) return false;

        MahjongType firstType = tiles[0].type;
        for (int i = 1; i < tiles.Count; i++)
        {
            if (tiles[i].type != firstType)
                return false;
        }

        return true;
    }

    /// <summary>
    /// 获取统一类型（如果所有麻将类型相同）
    /// </summary>
    public MahjongType? GetUniformType()
    {
        if (tiles.Count == 0) return null;

        MahjongType firstType = tiles[0].type;
        for (int i = 1; i < tiles.Count; i++)
        {
            if (tiles[i].type != firstType)
                return null;
        }

        return firstType;
    }
    public void ContainerComplete()
    {
        StartCoroutine(CompleteAnim());
    }
    IEnumerator CompleteAnim()
    {
        IsAnimation = true;
        float animTime = 0.1f;
        Vector3 originScale = tilePrefab.transform.localScale;
        Vector3 targetScale = new Vector3(originScale.x*1.1f, originScale.y*0.9f,1);
        Vector3 originRotation = tilePrefab.transform.localRotation.eulerAngles;
        Vector3 targetRotation = new Vector3(0, 0, 30f);
        for(int i = 0; i < tileObjects.Count; i++)
        {
            GameObject tile = tileObjects[i];
            Vector3 originPos = GetSlotPosition(i);
            Vector3 targetPos = originPos + new Vector3(0, 0.3f, originPos.z);
            //Debug.Log(tile.name+originPos);
            MahjongGameManager2D.Instance.PlayCompleteShapeVFX(GetSlotWorldPosition(i));
            AudioManager.Instance.Vibrate("1");
            LeanTween.rotateZ(tile, Random.Range(-5,5), 0.05f).setEaseInSine();
            //yield return new WaitForSeconds(0.05f);
            LeanTween.moveLocal(tile, targetPos, animTime).setEaseInSine().setOnComplete(() =>
            {
                LeanTween.moveLocal(tile, originPos, animTime / 2);
                //LeanTween.rotateLocal(tile, originRotation, animTime / 2);
            }); ;
             
            LTDescr tweener = LeanTween.scale(tile, targetScale, animTime).setEaseOutQuad().setOnComplete(() => 
            {
                LeanTween.scale(tile, originScale, animTime/2);
                //LeanTween.moveLocal(tile, originPos, animTime/2);
                LeanTween.rotateLocal(tile, originRotation, animTime / 2);
            });
            //AudioManager.Instance.PlaySFX("SlotComplete");
            float pitch = Random.Range(2f, 3f);
            AudioManager.Instance.PlaySFX("SlotComplete",1, pitch);
            yield return new WaitForSeconds(animTime );
            
        }
        
        yield return null;
        AudioManager.Instance.Vibrate("2");
        MahjongGameManager2D.Instance.PlayCompleteVFX(GetSlotWorldPosition(0)- new Vector3(0,slotSize.y/2,0));
        IsAnimation = false;
    }
    #endregion
    #region Click Event
    // 这个方法由 EventSystem 统一调度，UI 挡住它时它根本不会被触发
    public void OnPointerDown(PointerEventData eventData)
    {
        // 1. 教程判定（依然保留，用于处理教程遮罩的特殊逻辑）
        if (TutorialManager.Instance != null && TutorialManager.Instance.IsPlaying)
        {
            if (!TutorialManager.Instance.IsClickAllowed(eventData.position))
            {
                return;
            }
        }

        // 注意：这里不需要再写 IsPointerOverUI 了！
        // 因为如果 UI 挡住了这个物体，EventSystem 会优先把事件发给 UI，
        // 除非 UI 的 "Raycast Target" 没勾，否则这个 OnPointerDown 根本不会执行。

        ExecuteClickLogic();
    }

    private void ExecuteClickLogic()
    {
        Debug.Log($"容器 {containerIndex} 被点击");
        if (IsAnimation) return;

        var gameManager = FindObjectOfType<MahjongGameManager2D>();
        if (gameManager != null)
            gameManager.OnContainerClicked(this);
        else
            Debug.LogError("找不到 MahjongGameManager2D!");
    }
    ///// <summary>
    ///// 处理点击事件（2D）- 使用OnMouseDown
    ///// 注意：需要容器有Collider2D组件，相机有Physics2DRaycaster
    ///// </summary>
    //private void OnMouseDown()
    //{
    //    // 教程进行中：只看点击是否在挖孔内
    //    if (TutorialManager.Instance != null)
    //    {
    //        // 如果教程正在播放，优先受教程的挖孔逻辑控制
    //        if (TutorialManager.Instance.IsPlaying)
    //        {
    //            if (!TutorialManager.Instance.IsClickAllowed(Input.mousePosition))
    //            {
    //                return; // 教程拦截了点击
    //            }
    //            // 如果 IsClickAllowed 返回 true，说明点在了挖孔内，
    //            // 此时通常不需要再查 IsPointerOverGameObject，因为我们就是要穿透点到 UI 或物体上
                
    //        }
    //        else
    //        {
    //            // 没有教程播放：执行常规 UI 遮挡检查（适配移动端）
    //            if (IsPointerOverUI()) return;
    //        }
    //    }
    //    else
    //    {
    //        // 彻底没有教程管理器：执行常规检查
    //        if (IsPointerOverUI()) return;
    //    }
    //    //// 没有教程：保持原有的 UI 遮挡检查
    //    //if (EventSystem.current.IsPointerOverGameObject())
    //    //    return;
    //    Debug.Log($"容器 {containerIndex} 被点击");
    //    if (IsAnimation) return;
    //        // 通知GameManager
    //        var gameManager = FindObjectOfType<MahjongGameManager2D>();
    //        if (gameManager != null)
    //        {
    //            gameManager.OnContainerClicked(this);
    //        }
    //        else
    //        {
    //            Debug.LogError("找不到 MahjongGameManager2D!");
    //        }
    //}
    //public bool IsPointerOverUI()
    //{
    //    if (EventSystem.current == null) return false;

    //    // 1. 兼容 PC 和编辑器模式
    //    if (EventSystem.current.IsPointerOverGameObject()) return true;

    //    // 2. 适配手机端触摸
    //    if (Input.touchCount > 0)
    //    {
    //        Touch touch = Input.GetTouch(0);
    //        // 只有在触摸开始或移动时检查，避免释放帧的残留判定
    //        if (touch.phase == TouchPhase.Began || touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
    //        {
    //            // 必须传入手指 ID
    //            if (EventSystem.current.IsPointerOverGameObject(touch.fingerId))
    //                return true;
    //        }
    //    }
    //    return false;
    //}
    /// <summary>
    /// 鼠标进入时的视觉反馈（可选）
    /// </summary>
    private void OnMouseEnter()
        {
            // 可以添加鼠标悬停效果
            if (containerBackground != null && !isSelected)
            {
                //containerBackground.color = Color.Lerp(normalColor, selectedColor, 0.3f);
            }
        }

        /// <summary>
        /// 鼠标离开时的视觉反馈（可选）
        /// </summary>
        private void OnMouseExit()
        {
            // 恢复正常颜色
            if (containerBackground != null && !isSelected)
            {
                //containerBackground.color = normalColor;
            }
        }
    #endregion
}
