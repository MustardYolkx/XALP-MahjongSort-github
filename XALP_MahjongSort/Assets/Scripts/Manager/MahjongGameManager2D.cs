using MahjongSortGame2D;
using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;


/// <summary>
/// 2D游戏管理器 - 控制游戏整体流程和逻辑
/// </summary>
public class MahjongGameManager2D : MonoBehaviour
{
    #region Instance
    private static MahjongGameManager2D instance;
    public static MahjongGameManager2D Instance
    {
        get { return instance; }
    }
    #endregion
    [Header("关卡配置")]
    [SerializeField] private LevelConfig currentLevel;

    [Header("麻将贴图配置")]
    [SerializeField] private MahjongSpriteConfig spriteConfig;  // 麻将精灵配置
    [SerializeField] private Image wallPaper;

    [Header("容器设置")]
    [SerializeField] private GameObject containerPrefab;
    [SerializeField] private Transform containersParent;
    [SerializeField] private float containerSpacing = 2f; // 容器横向间距
    [SerializeField] private float rowSpacing = 2f; // 行间距
    [SerializeField] private int maxContainersPerRow = 4; // 每排最大容器数

    [Header("容器尺寸设置")]
    [SerializeField] private GameObject slotPrefab;
    //[SerializeField] private float containerWidth = 1.5f; // 容器固定宽度
    //[SerializeField] private float slotHeight = 0.8f; // 每个槽位的高度
    //[SerializeField] private float containerPadding = 0.5f; // 容器顶部和底部的padding

    [Header("相机自适应")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float cameraPaddingPercent = 0.1f; // 相机边距（屏幕的百分比）
    [SerializeField] private float camPosCorrection = 0;
    [SerializeField] private bool autoAdjustCamera = true; // 是否自动调整相机

    [Header("动画设置")]
    [SerializeField] private float fallingAnimationDuration = 0.4f;
    [SerializeField] private float tileMovementDelay = 0.05f; // 每个麻将移动的间隔
    [SerializeField] private GameObject placeVFX ;
    [SerializeField] private GameObject completeVFX;
    [SerializeField] private GameObject completeShapeVFX;
    [SerializeField] private GameObject levelCompleteVFX;
    [SerializeField] private GameObject levelCompleteBigVFX;
    

    [Header("Tutorial")]
    [SerializeField] private GameObject pointFingerPrefab;
    [SerializeField] private GameObject pointFingerUIPanel;
    [SerializeField] private GameObject pointFingerObj;
    [SerializeField] private GameObject level2Hint;
    [SerializeField] private GameObject lockContainerGuide;

    [SerializeField] private GameObject checkMark;
    [SerializeField] private GameObject cross;
    private List<GameObject> hintObj = new List<GameObject>();
    //[SerializeField] private AnimationCurve moveHeightCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    //[SerializeField] private float moveHeight = 3f; // 移动时的抛物线高度

    [Header("游戏事件")]
    public UnityEvent OnLevelStart;
    public UnityEvent OnLevelComplete;
    public UnityEvent<int> OnMoveCompleted; // 参数：移动的麻将数量
    public UnityEvent OnInvalidMove; // 无效移动
    public UnityEvent<int, MahjongType> OnContainerCompleted; // 参数：容器索引、麻将类型（首次填满同类型）

    [SerializeField] private UndoManager undoManager;
    [Header("容器扩展系统")]
    [SerializeField] private ContainerExpansionManager expansionManager; // 容器扩展管理器

    //打点事件变量
    private int undoItemUseTimeInThisTry; //本次尝试的撤回道具使用次数
    private float levelPlayTimeCounter;
    private int moveTime;
    public void Undo() => undoManager?.Undo();
    public bool CanUndo() => undoManager?.CanUndo() ?? false;
    public int GetUndoCount() => undoManager?.GetUndoCount() ?? 0;
    public int GetMoveCount() => undoManager?.GetMoveCount() ?? 0;
    public UndoManager GetUndoManager() => undoManager;

    // 容器列表
    private List<MahjongContainer2D> containers = new List<MahjongContainer2D>();

    // 当前选中的容器
    private MahjongContainer2D selectedContainer = null;

    // 游戏状态
    private bool isAnimating = false;
    public bool IsAnimating {  get { return isAnimating; } }
    public bool isSavingUndoState = false;
   
    private bool isGameActive = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;

        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        spriteConfig = GameManager.Instance.GetSpriteConfigByIndex(DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.EquipedTileSkin));
        // 设置全局麻将精灵配置
        if (spriteConfig != null)
        {
            MahjongTileVisual2D.SetGlobalSpriteConfig(spriteConfig);
        }
        if (AdManager.Instance != null)
        {
            StartCoroutine(StartAD());
           //AdManager.Instance.OnADInit();
        }
        //Initialize wall paper
        SetWallPaper(DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.EquipedWallPaper));
        // 初始化撤回管理器
        InitializeUndoManager();

        // 初始化容器扩展管理器
        InitializeExpansionManager();
        //if (currentLevel != null)
        //{
        //    StartLevel(currentLevel);
        //}
    }
    IEnumerator StartAD()
    {
        yield return new WaitForSeconds(0.1f);
        AdManager.Instance.OnADInit();
       
    }
    public void SetWallPaper(int index)
    {
        wallPaper.sprite = GameManager.Instance.GetWallPaperConfigByIndex(index).wallPaper;
    }
    #region Unity生命周期
    private void Update()
    {
        if (isGameActive)
        {
            levelPlayTimeCounter += Time.deltaTime;
            //Debug.Log(levelPlayTimeCounter.ToString("0"));
        }
        
    }
    #endregion
    #region Tutorial
    public void Tutorial()
    {
        
        level2Hint.SetActive(currentLevel.levelIndex == 2);

        lockContainerGuide.SetActive(currentLevel.levelIndex == 28&& DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.LevelConfigPath)==2
            || currentLevel.levelIndex == 20 && DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.LevelConfigPath) == 1);

        if (!GameManager.Instance.isLevelAutoGenerated) { TutorialManager.Instance.StopTutorial(); return; }
        if (currentLevel.levelIndex == 1)
        {
            UIManager.Instance.CloseUI(UIPanelPathSet.Loading);
            TutorialManager.Instance.PlaySequence(new TutorialStep[]
{
             new TutorialStep
            {
                holeSource   = TutorialStep.HoleSourceType.WorldObject,
                worldTarget  = containers[0].transform,
                 delayBeforeNextStep = 0.2f,
                 tipOffset = new Vector2(100,-600),
                 overlayColor = new Color(0, 0, 0, 0f),
                tipText      = "Click To Select the Tiles",
                onEnter     = () =>
                {
                    pointFingerUIPanel.SetActive(true);
                    pointFingerUIPanel.GetComponent<RectTransform>().anchoredPosition = new Vector2(-20,-99);
                    // 在这里播放这一步的动画
                    //GameObject pointer= Instantiate(pointFingerPrefab,containers[0].transform.position,Quaternion.identity);
                    //pointFingerObj = pointer;
                    //pointFingerObj.transform.position = containers[0].transform.position + new Vector3(0.7f,-1,0);
                },
                //onComplete = () =>
                //{
                //    Destroy(pointFingerObj);
                //},
                //anyClickToAdvance = true,
            },
            new TutorialStep
            {
                holeSource   = TutorialStep.HoleSourceType.WorldObject,
                worldTarget  = containers[1].transform,
                tipOffset = new Vector2(-100,-600),
                overlayColor = new Color(0, 0, 0, 0f),
                tipText      = "Click To Move The Tiles",
                onEnter     = () =>
                {
                    //pointFingerObj.transform.position = containers[1].transform.position + new Vector3(0.7f,-1,0);
                     pointFingerUIPanel.SetActive(true);
                    pointFingerUIPanel.GetComponent<RectTransform>().anchoredPosition = new Vector2(300,-99);
                },
                onComplete = () =>
                {
                    pointFingerUIPanel.SetActive(false);
                    //Destroy(pointFingerObj);
                },
            },

        }, onComplete: () => Debug.Log("教程完成"));
        }
        else if (currentLevel.levelIndex == 20)
        {
            if(DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.LevelConfigPath) == 1)
            {
                TutorialManager.Instance.PlaySequence(new TutorialStep[]
{
                         new TutorialStep
                        {
                            holeSource   = TutorialStep.HoleSourceType.None,
                           overlayColor = new Color(0, 0, 0, 0f),
                             delayBeforeNextStep = 0.2f,
                             
                        },
                        
                }, onComplete: () => lockContainerGuide.SetActive(false));
            }
            else
            {
                TutorialManager.Instance.StopTutorial();
            }
        }
        else if (currentLevel.levelIndex == 28)
        {
            if (DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.LevelConfigPath) == 2)
            {
                TutorialManager.Instance.PlaySequence(new TutorialStep[]
{
                         new TutorialStep
                        {
                            holeSource   = TutorialStep.HoleSourceType.None,
                            overlayColor = new Color(0, 0, 0, 0f),
                             delayBeforeNextStep = 0.2f,

                        },

                }, onComplete: () => lockContainerGuide.SetActive(false));
            }
            else
            {
                TutorialManager.Instance.StopTutorial();
            }
        }
        else
        {
            TutorialManager.Instance.StopTutorial();
        }
    }
    #endregion

    #region Initialize Manager


    /// <summary>
    /// 初始化撤回管理器
    /// </summary>
    private void InitializeUndoManager()
    {
        if (undoManager == null)
        {
            // 尝试在子对象中查找
            undoManager = GetComponentInChildren<UndoManager>();

            // 如果还是没有，则创建一个
            if (undoManager == null)
            {
                GameObject undoManagerObj = new GameObject("UndoManager");
                undoManagerObj.transform.SetParent(transform);
                undoManager = undoManagerObj.AddComponent<UndoManager>();
                Debug.Log("自动创建了UndoManager");
            }
        }

        // 设置锁定配置提供者
        undoManager.SetLockConfigProvider((containerIndex) => {
            if (currentLevel != null)
            {
                return currentLevel.GetContainerLockConfig(containerIndex);
            }
            return null;
        });
    }
    /// <summary>
    /// 初始化容器扩展管理器
    /// </summary>
    private void InitializeExpansionManager()
    {
        if (expansionManager == null)
        {
            // 尝试在子对象中查找
            expansionManager = GetComponentInChildren<ContainerExpansionManager>();

            // 如果还是没有，则创建一个
            if (expansionManager == null)
            {
                GameObject expansionManagerObj = new GameObject("ContainerExpansionManager");
                expansionManagerObj.transform.SetParent(transform);
                expansionManager = expansionManagerObj.AddComponent<ContainerExpansionManager>();
                Debug.Log("自动创建了ContainerExpansionManager");
            }
        }
        
    }
        #endregion
        /// <summary>
        /// 开始关卡
        /// </summary>
    public void StartLevel(LevelConfig level)
    {
        if (level == null) return;
        currentLevel = level;
        LevelSet();


    }
    public void StartLevel()
    {
        if (currentLevel == null) return;

        LevelSet();
    }
    /// <summary>
    /// 当LevelConfig设置完成后执行；
    /// </summary>
    public void LevelSet()
    {
        
        if (!currentLevel.ValidateConfig())
        {
            Debug.LogError("关卡配置无效！");
            return;
        }

        //重置打点用数据
        moveTime = 0;
        levelPlayTimeCounter = 0;
        AdManager.Instance.ShowBanner("bottom");
        ResetUndoItemUseTime();
        //SDKTrace.Trace($"level_{GameManager.Instance.levelIndex}_start");
        DataManager.Instance.AddLevelTriesTime(GameManager.Instance.levelIndex);
        //SDKTrace.Trace($"track_{DataManager.Instance.GetLevelData(GameManager.Instance.levelIndex).levelPathIndex}_level_{GameManager.Instance.levelIndex}_start");
        GameManager.Instance.BI.Track("level_start", new Dictionary<string, object>()
        {
            { "level_id", GameManager.Instance.levelIndex },
            {"level_attempts" ,DataManager.Instance.GetLevelData(GameManager.Instance.levelIndex).triedTimes },
            {"level_track" ,DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.LevelConfigPath) },
        });
        
        ClearLevel();
        InitializeContainers();
        PlaceInitialTiles();
        ApplyContainerLocks(); // 应用容器锁定
        OpenLevelUI();          // 初始化撤回系统
                                // 重置所有容器的完成状态
                                // 2. 恢复已扩展的槽位
        
        
        if (undoManager != null)
        {
            undoManager.Initialize(containers);
            undoManager.SaveState(); // 保存初始状态
        }
        // 初始化容器扩展系统
        if (expansionManager != null)
        {
            expansionManager.Initialize(this, currentLevel);
        }
        //AdjustCameraToFitAllContainers();
        isGameActive = true;
        OnLevelStart?.Invoke();
        Tutorial();
    }
    /// <summary>
    /// 清空关卡
    /// </summary>
    private void ClearLevel()
    {
        foreach (var container in containers)
        {
            if (container != null)
                Destroy(container.gameObject);
        }
        containers.Clear();
        selectedContainer = null;
    }

    #region Initialize Function
        #region Set UI
    public void OpenLevelUI()
    {
            
        if (GetLevelPanel() != null)
        {
            GetLevelPanel().SetPanelInteractable(true);

            GetLevelPanel().RestartButtonHighlight(false);
            GetLevelPanel().ShowExpansionFinger(false);

            GetLevelPanel().HideSkipLevelButton();

        }
            
             UIManager.Instance.OpenUI<BasePanel>(UIPanelPathSet.LevelPanel);
    }
    #endregion

        #region Set Container
    /// <summary>
    /// 初始化容器 - 支持多排布局和自适应尺寸
    /// </summary>
    private void InitializeContainers()
    {
        int totalContainers = currentLevel.containerCount;

        // 检查是否使用手动容器位置
        bool useManualPositions = currentLevel.ShouldUseManualContainerPositions();

        if (useManualPositions)
        {
            Debug.Log($"使用手动容器位置配置，总容器数: {totalContainers}");
            InitializeContainersWithManualPositions();
        }
        else
        {
            Debug.Log($"使用自动布局，总容器数: {totalContainers}");
            InitializeContainersWithAutoLayout();
        }
        // 所有容器创建完成后，调整摄像机
        if (autoAdjustCamera && mainCamera != null)
        {
            AdjustCameraToFitAllContainers();
        }
    }
    /// <summary>
    /// 使用手动位置初始化容器
    /// </summary>
    private void InitializeContainersWithManualPositions()
    {
        int totalContainers = currentLevel.containerCount;

        for (int i = 0; i < totalContainers; i++)
        {
            // 获取手动配置的位置，如果没有配置则使用默认位置
            Vector2? manualPos = currentLevel.GetContainerPosition(i);
            Vector3 position;

            if (manualPos.HasValue)
            {
                position = new Vector3(manualPos.Value.x, manualPos.Value.y, 0);
                Debug.Log($"容器 {i} 使用手动位置: {position}");
            }
            else
            {
                // 如果没有配置位置，使用简单的横向排列作为默认
                float defaultX = (i - totalContainers / 2f) * containerSpacing;
                position = new Vector3(defaultX, 0, 0);
                Debug.LogWarning($"容器 {i} 未配置位置，使用默认位置: {position}");
            }

            CreateContainer(i, position);
        }
    }

    /// <summary>
    /// 使用自动布局初始化容器
    /// </summary>
    private void InitializeContainersWithAutoLayout()
    {
        int totalContainers = currentLevel.containerCount;
        float rowSpaceingAdjust = rowSpacing;
        if (currentLevel.slotsPerContainer < 6)
        {
            if (totalContainers >= 13)
            {
                maxContainersPerRow = 5;
                //rowSpaceingAdjust = 2 * rowSpacing;

            }
            else if (totalContainers >= 11)
            {
                maxContainersPerRow = 4;
                //rowSpaceingAdjust = 2 * rowSpacing;

            }
            else if (totalContainers >= 9)
            {
                maxContainersPerRow = 5;
                rowSpaceingAdjust = 2 * rowSpacing;

            }
            else if (totalContainers == 5 || totalContainers == 6)
                maxContainersPerRow = 3;

            else
                maxContainersPerRow = 4;
            
        }
        else if(currentLevel.slotsPerContainer < 8)
        {
            if (totalContainers <=6)
            {
                maxContainersPerRow = 6;
                

            }
            else if(totalContainers <= 8)
            {
                maxContainersPerRow = 4;
            }
        }
        else
        {
            if (totalContainers <= 6)
            {
                maxContainersPerRow = 6;


            }
            else if (totalContainers <= 8)
            {
                maxContainersPerRow = 4;
            }
        }

            int rows = Mathf.CeilToInt((float)totalContainers / maxContainersPerRow);

        

        Debug.Log($"容器布局: 总数{totalContainers}, 每排{maxContainersPerRow}个, 共{rows}排");

        int containerIndex = 0;

        for (int row = 0; row < rows; row++)
        {
            // 计算这一排有多少个容器
            int containersInThisRow = Mathf.Min(maxContainersPerRow, totalContainers - containerIndex);

            // 计算这一排的起始X坐标（居中）
            float rowWidth = (containersInThisRow - 1) * containerSpacing;
            float startX = -rowWidth / 2f;

            Bounds bounds = slotPrefab.transform.GetComponent<SpriteRenderer>().bounds;
            float containerHeight = bounds.size.y * currentLevel.slotsPerContainer;
            // 计算Y坐标（从上往下排列）
            float yPos = -row *( containerHeight+ rowSpaceingAdjust);

            for (int col = 0; col < containersInThisRow; col++)
            {
                // 计算容器位置
                float xPos = startX + col * containerSpacing;
                Vector3 position = new Vector3(xPos, yPos, 0);

                CreateContainer(containerIndex, position);
                containerIndex++;
            }
        }

        //// 自动调整相机
        //if (autoAdjustCamera && mainCamera != null)
        //{
        //    AdjustCameraToFitContainers(rows, maxContainersPerRow);
        //}
    }
    
    /// <summary>
    /// 创建单个容器
    /// </summary>
    private void CreateContainer(int containerIndex, Vector3 position)
    {
        // 创建容器
        GameObject containerObj = Instantiate(containerPrefab, containersParent);
        containerObj.transform.position = position;
        containerObj.name = $"Container_{containerIndex}";

        MahjongContainer2D container = containerObj.GetComponent<MahjongContainer2D>();
        if (container == null)
        {
            Debug.LogError("容器预制体缺少 MahjongContainer2D 组件！");
            return;
        }

        // 初始化容器（传入容器尺寸参数）
        container.Initialize(containerIndex, currentLevel.slotsPerContainer);

        // 设置容器尺寸
        SetContainerSize(container, currentLevel.slotsPerContainer);

        containers.Add(container);



    }

        

    /// <summary>
    /// 设置容器的视觉尺寸（根据容量自适应）
    /// </summary>
    private void SetContainerSize(MahjongContainer2D container, int capacity)
    {
        container.SetContainerSize();

    }
    /// <summary>
    /// 放置初始麻将
    /// </summary>
    private void PlaceInitialTiles()
    {
        List<SlotConfig> placements = currentLevel.GetInitialPlacement();

        foreach (var config in placements)
        {
            if (config.containerIndex < containers.Count)
            {
                MahjongContainer2D container = containers[config.containerIndex];

                // 根据配置设置隐藏状态
                bool isHidden = config.tileHidden == 1;
                MahjongTile tile = new MahjongTile(config.tileType, config.tileHidden);

                container.AddTileToSlot(config.slotIndex, tile);

                if (isHidden)
                {
                    Debug.Log($"放置隐藏麻将: 容器{config.containerIndex} 槽位{config.slotIndex} 类型{config.tileType}");
                }

            }
        }
    }
    #endregion
        #region CameraAdjust
    /// <summary>
    /// 自动调整相机以适配所有容器
    /// </summary>
    private void AdjustCameraToFitContainers(int rows, int maxCols)
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                Debug.LogWarning("找不到主相机，无法自动调整");
                return;
            }
        }
        Bounds slotBound = slotPrefab.GetComponent<SpriteRenderer>().bounds;
        Vector2 slotSize = new Vector2(slotBound.size.x, slotBound.size.y);
        // 计算容器区域的总宽度和总高度
        float totalWidth = (maxCols - 1) * containerSpacing + slotSize.x;
        float maxContainerHeight = currentLevel.slotsPerContainer * slotSize.y /*+ containerPadding * 2*/;
        float totalHeight = (rows - 1) * rowSpacing + maxContainerHeight;

        // 获取屏幕宽高比
        float screenAspect = (float)Screen.width / (float)Screen.height;

        // 计算需要的相机尺寸（Orthographic Size是高度的一半）
        float requiredHeightSize = totalHeight / 2f;
        float requiredWidthSize = totalWidth / (2f * screenAspect);

        // 选择较大的尺寸，确保所有内容都能显示
        float cameraSize = Mathf.Max(requiredHeightSize, requiredWidthSize);

        // 添加padding
        cameraSize *= (1f + cameraPaddingPercent);

        // 设置相机尺寸
        mainCamera.orthographicSize = cameraSize;

        // 调整相机位置，使容器区域居中
        float centerY = -(rows - 1) * rowSpacing / 2f;
        mainCamera.transform.position = new Vector3(0, centerY, -10);

        Debug.Log($"相机自适应: Size={cameraSize:F2}, 屏幕比例={screenAspect:F2}, 容器区域={totalWidth:F1}x{totalHeight:F1}");
    }


    /// <summary>
    /// 智能调整相机以适配所有容器（支持手动位置）
    /// </summary>
    private void AdjustCameraToFitAllContainers()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                Debug.LogWarning("找不到主相机，无法自动调整");
                return;
            }
        }

        if (containers.Count == 0)
        {
            Debug.LogWarning("没有容器，无法调整相机");
            return;
        }

        // 计算所有容器的边界
        Bounds totalBounds = CalculateContainersBounds();

        // 容器区域的宽度和高度
        float totalWidth = totalBounds.size.x;
        float totalHeight = totalBounds.size.y;

        Debug.Log($"容器总边界: 中心{totalBounds.center}, 尺寸{totalBounds.size}");

        // 获取屏幕宽高比
        float screenAspect = (float)Screen.width / (float)Screen.height;

        // 计算需要的相机尺寸（Orthographic Size是高度的一半）
        float requiredHeightSize = totalHeight / 2f;
        float requiredWidthSize = totalWidth / (2f * screenAspect);

        // 选择较大的尺寸，确保所有内容都能显示
        float cameraSize = Mathf.Max(requiredHeightSize, requiredWidthSize);


            // 添加padding
         cameraSize *= (1f + cameraPaddingPercent);

        float postionCorrection = camPosCorrection;
        if (currentLevel.slotsPerContainer < 6)
        {
            if(currentLevel.containerCount <= 2)
            {
                cameraSize *= 1.3f;
            }
            else if (currentLevel.containerCount <= 3)
            {
                cameraSize *= 1.1f;
            }
            else if (currentLevel.containerCount <= 4)
            {
                cameraSize *= 0.9f;
            }
            else if (currentLevel.containerCount <= 6)
            {
                cameraSize *= 1.1f;
            }
            else if (currentLevel.slotsPerContainer < 5 && maxContainersPerRow == 5 && currentLevel.containerCount <= 10)
            {
                cameraSize *= 0.85f;
            }
            else if (currentLevel.slotsPerContainer < 5 && maxContainersPerRow == 5 && currentLevel.containerCount >= 12)
            {
                cameraSize *= 0.9f;
            }
            
        }
        else if(currentLevel.slotsPerContainer < 8)
        {
            if (currentLevel.containerCount <= 6)
            {
                cameraSize *= 0.85f;
            }
            else
            {
                cameraSize *= 1.05f;
            }

            postionCorrection = 0f;
        }
        else
        {
            
            if (currentLevel.containerCount <= 6)
            {
                cameraSize *= 0.85f;
            }
            else if (currentLevel.containerCount <= 8)
            {
                cameraSize *= 1.05f;
            }
        }
            // 设置相机尺寸
            mainCamera.orthographicSize = cameraSize;

        // 调整相机位置，使容器区域居中
        Vector3 cameraPos = new Vector3(totalBounds.center.x, totalBounds.center.y+ postionCorrection, -10);
        mainCamera.transform.position = cameraPos;
        CameraShakeManager.Instance.SetOriginPos(cameraPos);
        Debug.Log($"相机自适应完成: Size={cameraSize:F2}, 位置={cameraPos}, 屏幕比例={screenAspect:F2}");
    }

    /// <summary>
    /// 计算所有容器的边界（包括容器高度）
    /// </summary>
    private Bounds CalculateContainersBounds()
    {
        if (containers.Count == 0)
        {
            return new Bounds(Vector3.zero, Vector3.zero);
        }
        Bounds slotBound = slotPrefab.GetComponent<SpriteRenderer>().bounds;
        Vector2 slotSize = new Vector2(slotBound.size.x, slotBound.size.y);
        // 计算单个容器的高度
        float containerHeight = currentLevel.slotsPerContainer * slotSize.y /*+ containerPadding * 2*/;
        float halfWidth = slotSize.x / 2f;
        float halfHeight = containerHeight / 2f;

        // 初始化边界为第一个容器
        Vector3 firstPos = containers[0].transform.position;
        float minX = firstPos.x - halfWidth;
        float maxX = firstPos.x + halfWidth;
        float minY = firstPos.y - halfHeight;
        float maxY = firstPos.y + halfHeight;

        // 遍历所有容器，扩展边界
        foreach (var container in containers)
        {
            Vector3 pos = container.transform.position;

            minX = Mathf.Min(minX, pos.x - halfWidth);
            maxX = Mathf.Max(maxX, pos.x + halfWidth);
            minY = Mathf.Min(minY, pos.y - halfHeight);
            maxY = Mathf.Max(maxY, pos.y + halfHeight);
        }

        // 计算中心和尺寸
        Vector3 center = new Vector3((minX + maxX) / 2f, (minY + maxY) / 2f, 0);
        Vector3 size = new Vector3(maxX - minX, maxY - minY, 0);

        return new Bounds(center, size);
    }
    #endregion

    #endregion

    #region Click Container
    /// <summary>
    /// 容器被点击时的处理（由容器调用）
    /// </summary>
    public void OnContainerClicked(MahjongContainer2D clickedContainer)
    {
        Debug.Log($"GameManager收到点击: 容器{clickedContainer.ContainerIndex}, 是否为空:{clickedContainer.IsEmpty}, 是否动画中:{isAnimating}, 游戏是否激活:{isGameActive}");

        // 基本检查
        if (!isGameActive || isAnimating)
        {
            if (!isGameActive) Debug.LogWarning("游戏未激活");
            if (isAnimating) Debug.LogWarning("动画进行中");
            return;
        }
        // 检查锁定状态
        if (clickedContainer.IsLocked)
        {
            Debug.LogWarning($"容器{clickedContainer.ContainerIndex}被锁定，无法交互");
            // TODO: 显示提示UI
            return;
        }

        // 如果没有选中的容器
        if (selectedContainer == null)
        {
            // 只有在选择第一个容器时才检查是否为空
            if (clickedContainer.IsEmpty)
            {
                Debug.LogWarning("不能选择空容器作为起点");
                return;
            }

            Debug.Log($"选中容器 {clickedContainer.ContainerIndex}");
            SelectContainer(clickedContainer);
        }
        // 如果点击的是已选中的容器
        else if (selectedContainer == clickedContainer)
        {
            Debug.Log($"取消选中容器 {clickedContainer.ContainerIndex}");
            
            DeselectContainer(true);
        }
        // 如果点击的是另一个容器（包括空容器）
        else
        {
            Debug.Log($"尝试从容器{selectedContainer.ContainerIndex}移动到容器{clickedContainer.ContainerIndex}");
            HandleContainerInteraction(selectedContainer, clickedContainer);
        }
    }

    /// <summary>
    /// 选中容器
    /// </summary>
    private void SelectContainer(MahjongContainer2D container)
    {
        if (GameManager.Instance.levelIndex == 2)
        {
            CheckCanMoveContainerAndHint(container);
        }
        selectedContainer = container;
        AudioManager.Instance.PlaySFX("SlectTile");
        container.SetSelected(true);
        
    }

    /// <summary>
    /// 取消选中容器
    /// </summary>
    private void DeselectContainer(bool isSameContainer = false)
    {
        if (selectedContainer != null)
        {
            ClearHintObjs();
            selectedContainer.SetSelected(false, isSameContainer);
            selectedContainer = null;
            //AudioManager.Instance.PlaySFX("PlaceMahjongTile");
        }
    }

    /// <summary>
    /// 处理两个容器之间的交互
    /// </summary>
    private void HandleContainerInteraction(MahjongContainer2D fromContainer, MahjongContainer2D toContainer)
    {
        MahjongTile fromTopTile = fromContainer.GetTopTile();
        MahjongTile toTopTile = toContainer.GetTopTile();

        Debug.Log($"[交互检查] 源容器{fromContainer.ContainerIndex}顶部类型: {(fromTopTile != null ? fromTopTile.type.ToString() : "null")}");
        Debug.Log($"[交互检查] 目标容器{toContainer.ContainerIndex}顶部类型: {(toTopTile != null ? toTopTile.type.ToString() : "null(空容器)")}");

        // 如果目标容器为空或顶部麻将类型相同
        if (toTopTile == null || fromTopTile.IsSameType(toTopTile))
        {
            
            // 计算可以移动的麻将数量
            int availableToMove = fromContainer.GetTopTileCount(fromTopTile.type);
            int spaceAvailable = toContainer.GetRemainingSpace();
            int moveCount = Mathf.Min(availableToMove, spaceAvailable);

            Debug.Log($"[移动计算] 可移动数量: {availableToMove}, 目标剩余空间: {spaceAvailable}, 实际移动: {moveCount}");

            if (moveCount > 0)
            {
                Debug.Log($"? 开始移动 {moveCount} 个麻将");
                // 执行移动动画
                StartCoroutine(MoveTilesAnimation(fromContainer, toContainer, moveCount));
            }
            else
            {
                Debug.LogWarning("? 容器已满或没有可移动的麻将");
                // 容器已满，无效移动
                OnInvalidMove?.Invoke();
                DeselectContainer();
                SelectContainer(toContainer);
            }
        }
        // 如果顶部麻将类型不同，切换选择
        else
        {
            Debug.Log($"? 类型不同，切换选择到容器{toContainer.ContainerIndex}");
            
            DeselectContainer();
            SelectContainer(toContainer);
        }
    }

    /// <summary>
    /// 移动麻将的动画协程（2D版本）
    /// </summary>
    private IEnumerator MoveTilesAnimation(MahjongContainer2D fromContainer, MahjongContainer2D toContainer, int count)
    {
        isAnimating = true;
        isSavingUndoState = true;
        //保存移动前目标容器是否为空
        bool wasTargetEmpty = toContainer.IsEmpty;

        // 获取要移动的麻将对象（从顶部开始）
        List<GameObject> tileObjects = fromContainer.GetTopTileObjects(count);

        // 从原容器移除麻将数据
        List<MahjongTile> tilesToMove = fromContainer.RemoveTopTiles(count);

        
        // 反转列表，从最上面的麻将开始移动
        // RemoveTopTiles 返回的顺序是从上到下，我们需要保持这个顺序
        // 但要先移动列表中的最后一个（最上面的那个）
        for (int i = tileObjects.Count - 1; i >= 0; i--)
        {
            GameObject tileObj = tileObjects[i];
            MahjongTile tile = tilesToMove[i];
            fromContainer.IsAnimation = true;
            toContainer.IsAnimation = true;
            if (tileObj != null)
            {
                // 计算目标位置
                int targetSlotIndex = toContainer.CurrentCount;
                Vector3 startPos = tileObj.transform.position;
                Vector3 endPos = toContainer.GetSlotWorldPosition(targetSlotIndex);
                Vector3 waitPos = toContainer.GetContainerTopPointWorldPosition();
                // 2D抛物线动画
                StartCoroutine(MoveTileWithArc(tileObj, startPos, waitPos, endPos, toContainer, targetSlotIndex,i,count,wasTargetEmpty));
                //yield return new WaitForSeconds(0.5f);
                //// 将麻将添加到目标容器（数据层面）
                toContainer.AddTiles(new List<MahjongTile> { tile });
                //toContainer.GenerateMahjontTile(tile);
                toContainer.HideOrShowMahjongTileByIndex(targetSlotIndex, true);
                //// 销毁旧的GameObject（因为AddTiles会创建新的）
                //Destroy(tileObj);

                // 小延迟，让动画更有层次感（除了最后一个）
                if (i > 0)
                {
                    yield return new WaitForSeconds(tileMovementDelay);
                }
            }
        }

        // 取消选中
        DeselectContainer();
        fromContainer.IsAnimation = false;
        isAnimating = false;


        

        // 检查解锁条件
        //CheckUnlockConditions();

        //// 检查胜利条件
        //CheckVictoryCondition();
      
    }
    public void MoveAnimComplete(int count, MahjongContainer2D toContainer ,bool wasTargetEmpty)
    {
        // 触发移动完成事件
        OnMoveCompleted?.Invoke(count);

        // ?? 检查完成条件：移动前不为空 且 移动后满且同类型
        if (!wasTargetEmpty && toContainer.IsFullWithSameType())
        {
            CheckContainerCompletion(toContainer);
        }
    }
    /// <summary>
    /// 单个麻将的抛物线移动动画
    /// /// <param name="tileObj">传入的麻将块物体。</param>
    /// <param name="startPos">起始位置</param>
    /// <param name="waitPosition">下落前的等待位置</param>
    /// <param name="endPos">目标位置</param>
    /// <param name="toContainer">目标容器</param>
    /// <param name="index">目标容器的槽位序号</param>
    /// <param name="i">移动的目标块是否为最后一个，用于结束动画判定</param>
    /// <param name="count">移动的麻将数量</param>
    /// <param name="wasTargetEmpty">判断移动前该容器中是否为空</param>
    /// </summary>
    private IEnumerator MoveTileWithArc(GameObject tileObj, Vector3 startPos,Vector3 waitPosition, Vector3 endPos, MahjongContainer2D toContainer, int index,int i,int count,bool wasTargetEmpty)
    {
        float elapsed = 0f;
        float slideTime = 0.1f;
        float fallingTime = fallingAnimationDuration - slideTime;
        // 设置较高的排序层级，确保在移动时显示在最上层
        var visual = tileObj.GetComponent<MahjongTileVisual2D>();
        if (visual != null)
        {
            visual.SetSortingOrder(100);
        }
        if (i != count-1)
        {
            yield return StartCoroutine(tileObj.GetComponentInParent<MahjongContainer2D>().MoveTileToTop(tileObj));
        }
        //移动到容器上方
        LeanTween.move(tileObj, waitPosition, slideTime).setEaseOutSine();

        //LeanTween.move(tileObj, waitPosition, slideTime).setEaseOutCubic();
        yield return new WaitForSeconds(slideTime);

        Vector3 originScale = tileObj.transform.localScale;
        Vector3 targetScale = new Vector3(originScale.x * 0.8f, originScale.y * 1.2f, originScale.z);
        tileObj.transform.localScale = targetScale;
        //下落到指定位置
        LeanTween.scale(tileObj, originScale, slideTime / 2);
        LeanTween.move(tileObj, endPos, fallingTime).setEaseInQuad();

        float pitch = 1+0.4f * index;
        pitch = Mathf.Clamp(pitch, 1.2f, 2.4f);

       AudioManager.Instance.PlaySFX("PlaceMahjongTile", pitch);
        yield return new WaitForSeconds(fallingTime);
        PlayPlaceVFX(endPos-new Vector3(0,0.7f,0));
        AudioManager.Instance.Vibrate("1");
        if (i == 0)
        {
            MoveAnimComplete(count, toContainer, wasTargetEmpty);

        }
        // 恢复正常排序层级
        if (visual != null)
        {
            visual.SetSortingOrder(0);
        }
        yield return new WaitForSeconds(0.1f);
        if (i == 0) {
            toContainer.IsAnimation = false;
            CheckUnlockConditions();
            if (isGameActive)
            {
                // 检查胜利条件
                CheckVictoryCondition();
            }
            // 保存游戏状态（用于撤回）
            if (undoManager != null)
            {
                undoManager.IncrementMoveCounter();
                undoManager.SaveState();
            }
            isSavingUndoState = false;

            // 执行死局判定
            if (CheckIfNoMovesLeft())
            {
                OnGameOverNoMoves();
            }
            else
            {
                GetLevelPanel().RestartButtonHighlight(false);
                GetLevelPanel().ShowExpansionFinger(false);
            }

            //打点用数据，记录玩家操作次数
            moveTime++;
            //Debug.Log(moveTime);
        }
        toContainer.HideOrShowMahjongTileByIndex(index, false);
        Destroy(tileObj);
    }
    public void PlayPlaceVFX(Vector3 place)
    {
        if (placeVFX != null)
        {
            Vector3 initPlace = new Vector3(place.x, place.y, -9);
            Instantiate(placeVFX, initPlace, Quaternion.identity);
        }
    }
    public void PlayCompleteVFX(Vector3 place)
    {
        if (completeVFX != null)
        {
            AudioManager.Instance.PlaySFX("Jet");
            //AudioManager.Instance.PlaySFX("ContainerComplete",0.5f,UnityEngine.Random.Range(0.4f,0.5f));
            Vector3 initPlace = new Vector3(place.x, place.y, -5);
            GameObject obj = Instantiate(completeVFX, initPlace, Quaternion.Euler(-90,0,0));
            obj.transform.localScale *= 1.5f;
        }
    }
    public void PlayCompleteShapeVFX(Vector3 place)
    {
        if (completeShapeVFX != null)
        {
            //AudioManager.Instance.PlaySFX("Jet");
            Vector3 initPlace = new Vector3(place.x, place.y, -9);
            GameObject obj = Instantiate(completeShapeVFX, initPlace, Quaternion.identity);
            obj.transform.localScale *= 1f;
        }
    }
    public void PlayLevelCompleteVFX(Vector3 place)
    {
        if (levelCompleteVFX != null)
        {
            AudioManager.Instance.PlaySFX("ContainerComplete", 0.3f, UnityEngine.Random.Range(0.5f, 0.8f));
            Vector3 initPlace = new Vector3(place.x, place.y, -9);
            GameObject obj = Instantiate(levelCompleteVFX, initPlace, Quaternion.identity);
            obj.transform.localScale *= 1.4f;
        }
    }
    public void PlayLevelCompleteVFX(Vector3 place,float pitch)
    {
        if (levelCompleteVFX != null)
        {
            AudioManager.Instance.PlaySFX("ContainerComplete", 0.3f, pitch);
            Vector3 initPlace = new Vector3(place.x, place.y, -9);
            GameObject obj = Instantiate(levelCompleteVFX, initPlace, Quaternion.identity);
            obj.transform.localScale *= 1.4f;
        }
    }
    public void PlayLevelCompleteBigVFX(Vector3 place)
    {
        if (levelCompleteBigVFX != null)
        {
            AudioManager.Instance.PlaySFX("Jet");
            Vector3 initPlace = new Vector3(place.x, place.y, -9);
            GameObject obj = Instantiate(levelCompleteBigVFX, initPlace, Quaternion.identity);
            obj.transform.localScale *= 2f;
        }
    }
    
    #endregion
    #region Check Container Complete
    /// <summary>
    /// 检查容器是否满足完成条件（首次填满同类型）
    /// </summary>
    private void CheckContainerCompletion(MahjongContainer2D container)
    {
        // 检查容器是否满且类型一致
        if (!container.IsFullWithSameType())
            return;
        if (container.Capacity < GetCurrentLevelConfig().slotsPerContainer) return;
        
        // 获取麻将类型
        MahjongType? tileType = container.GetUniformType();
        if (!tileType.HasValue)
            return;

        Debug.Log($"[容器完成] 容器{container.ContainerIndex} 填满 {tileType.Value}");

        // 触发容器完成事件
        OnContainerCompleted?.Invoke(container.ContainerIndex, tileType.Value);
        container.RevealAllTile();
        // 在这里添加特效、动画、音效
        AudioManager.Instance.Vibrate("3");
        
        
        container.ContainerComplete();
        //CameraShakeManager.Shake(0.2f, 1, 1);
    }
    #endregion
    #region Check If No Move Left
    /// <summary>
    /// 检查是否已经进入死局（没有可操作的合法移动）
    /// 判定条件：
    /// 1. 没有空的容器（如果有空容器，任何非空容器的顶层都能移过去）
    /// 2. 且 任意两个顶层类型相同的容器 A 和 B，A顶部的【连续相同牌】都无法放进 B 的【剩余空间】
    /// </summary>
    public bool CheckIfNoMovesLeft()
    {
        // 1. 首先检查是否有空容器。
        // 如果存在任何一个未锁定的空容器，玩家总能把某组牌移过去，因此不算死局。
        foreach (var container in containers)
        {
            if (container.IsEmpty && !container.IsLocked)
            {
                return false; // 还有空位，不是死局
            }
        }

        // 2. 检查顶层牌相同的容器之间是否还能互挪
        // 遍历所有容器作为“源(Source)”
        for (int i = 0; i < containers.Count; i++)
        {
            var source = containers[i];
            if (source.IsEmpty || source.IsLocked) continue;

            MahjongTile sourceTop = source.GetTopTile();
            if (sourceTop == null) continue;

            // 获取源容器顶部有多少个连续的同类型麻将（这些是会被一起挪动的）
            int sourceCount = source.GetTopTileCount(sourceTop.type);

            // 遍历其他容器作为“目标(Target)”
            for (int j = 0; j < containers.Count; j++)
            {
                if (i == j) continue; // 跳过自身

                var target = containers[j];
                if (target.IsLocked || target.IsFull) continue;

                MahjongTile targetTop = target.GetTopTile();

                // 只有当目标容器顶层类型与源容器一致时，才尝试判断
                if (targetTop != null && targetTop.type == sourceTop.type)
                {
                    int remainingSpace = target.Capacity - target.CurrentCount;

                    // 核心改动：判断目标容器剩下的坑位是否装得下源容器顶部的这组牌
                    if (remainingSpace >= sourceCount)
                    {
                        return false; // 找到一个合法的移动路径，不是死局
                    }
                }
            }
        }

        // 如果遍历完所有组合都没有找到能挪动的地方，且没有空位，则是死局
        return true;
    }

    /// <summary>
    /// 当判定没有可移动麻将时执行的内容
    /// </summary>
    private void OnGameOverNoMoves()
    {
        Debug.Log("<color=red>判定成功：当前已无可用移动步数！</color>");
        
        if (GetLevelPanel() != null)
        {
            //GetLevelPanel().RestartButtonHighlight(true);
            //GetLevelPanel().ShowExpansionFinger(true);
            GetLevelPanel().ShowDieHint(true);
            if (DataManager.Instance.GetLevelData(GameManager.Instance.levelIndex).triedTimes > 10)
            {
                GetLevelPanel().ShowSkipLevelButton();
            }

        }
    }
    #endregion
    #region Contianer Lock Func
    /// <summary>
    /// 应用容器锁定配置
    /// </summary>
    private void ApplyContainerLocks()
    {
        if (currentLevel == null || currentLevel.containerLockConfigs == null)
            return;

        foreach (var lockConfig in currentLevel.containerLockConfigs)
        {
           
            if (lockConfig.isLocked && lockConfig.containerIndex < containers.Count)
            {
                containers[lockConfig.containerIndex].Lock(lockConfig);
            }

            
        }

        Debug.Log($"应用了 {currentLevel.containerLockConfigs.Count} 个容器锁定配置");
    }

    /// <summary>
    /// 检查解锁条件
    /// </summary>
    private void CheckUnlockConditions()
    {
        // 遍历所有锁定的容器
        foreach (var container in containers)
        {
            if (!container.IsLocked)
                continue;

            var lockConfig = container.GetLockConfig();
            if (lockConfig == null)
                continue;

            // 计算需要的数量
            int requiredCount = lockConfig.unlockCount;
            if (requiredCount == 0)
            {
                // 0表示需要全部该类型
                requiredCount = CountTotalTilesOfType(lockConfig.unlockType);
            }

            // 检查是否有容器收集了足够的解锁麻将
            foreach (var checkContainer in containers)
            {
                if (checkContainer.IsLocked)
                    continue; // 跳过锁定的容器

                int collectedCount = checkContainer.GetTopTileCount(lockConfig.unlockType);

                if (collectedCount >= requiredCount)
                {
                    // 解锁！
                    container.Unlock();
                    Debug.Log($"? 容器{container.ContainerIndex}已解锁！(收集了{collectedCount}个{MahjongTypeHelper.GetDisplayName(lockConfig.unlockType)})");

                    // 触发解锁事件
                    // OnContainerUnlocked?.Invoke(container);

                    break;
                }
            }
        }
    }

    /// <summary>
    /// 计算关卡中某类型麻将的总数
    /// </summary>
    private int CountTotalTilesOfType(MahjongType type)
    {
        int total = 0;

        if (currentLevel.useRandomPlacement)
        {
            // 随机模式：从配置中计算
            if (currentLevel.randomTileTypes.Contains(type))
            {
                total = currentLevel.tilesPerType;
            }
        }
        else
        {
            // 手动模式：从配置中计数
            foreach (var slotConfig in currentLevel.manualSlotConfigs)
            {
                if (slotConfig.tileType == type)
                {
                    total++;
                }
            }
        }

        return total;
    }
    #endregion

    #region Add Container
    /// <summary>
    /// 添加容器槽位（委托给ExpansionManager）
    /// </summary>
    public bool AddContainerSlot()
    {
        if (expansionManager != null && !isAnimating)
        {
            return expansionManager.AddSlot();
        }
        return false;
    }

    /// <summary>
    /// 检查是否可以添加槽位
    /// </summary>
    public bool CanAddSlot()
    {
        return expansionManager != null && expansionManager.CanAddSlot();
    }

    /// <summary>
    /// 获取容器扩展管理器引用
    /// </summary>
    public ContainerExpansionManager GetExpansionManager()
    {
        return expansionManager;
    }

    /// <summary>
    /// 获取容器列表（供ExpansionManager使用）
    /// </summary>
    public List<MahjongContainer2D> GetContainers()
    {
        return containers;
    }

    /// <summary>
    /// 获取容器间距（供ExpansionManager使用）
    /// </summary>
    public float GetContainerSpacing()
    {
        return containerSpacing;
    }

    /// <summary>
    /// 创建容器（供ExpansionManager使用）
    /// </summary>
    public MahjongContainer2D CreateContainer(int index, int capacity)
    {
        if (containerPrefab == null)
        {
            Debug.LogError("容器预制体未设置！");
            return null;
        }

        GameObject containerObj = Instantiate(containerPrefab, containersParent);
        MahjongContainer2D container = containerObj.GetComponent<MahjongContainer2D>();

        if (container != null)
        {
            container.Initialize(index, capacity);

            // 设置精灵配置
            if (spriteConfig != null)
            {
                container.SetSpriteConfig(spriteConfig);
            }
        }

        return container;
    }

#endregion
#region Win and Lose
/// <summary>
/// 检查胜利条件
/// </summary>
private void CheckVictoryCondition()
    {
        bool allFull = true;
        bool allSameType = true;

        foreach (var container in containers)
        {
            if (!container.IsEmpty)
            {
                if (!container.IsFull)
                {
                    allFull = false;
                    break;
                }

                if (!container.IsAllSameType())
                {
                    allSameType = false;
                    break;
                }
            }
            
        }

        if (allFull && allSameType)
        {

                isGameActive = false;
                OnLevelComplete?.Invoke();
                GameWin();
                
                Debug.Log("关卡完成！");
            
           
        }
    }
    IEnumerator GameWinSequence()
    {
        //AdManager.Instance.HideBanner();
        FaceBookLevelMonitor();
        UIManager.Instance.CloseUI(UIPanelPathSet.Settings);
        LevelPanel panel = (LevelPanel)UIManager.Instance.GetUIFromUICache(UIPanelPathSet.LevelPanel);
        if (panel != null)
        {
            panel.SetPanelInteractable(false);
        }
        yield return new WaitForSeconds(0.5f);
        // 计算所有容器的边界
        Bounds totalBounds = CalculateContainersBounds();

        // 容器区域的宽度和高度
        float totalWidth = totalBounds.size.x;
        float totalHeight = totalBounds.size.y;
        float adjustPosX = 1f;
        float adjustPosY = 1f;
        PlayLevelCompleteBigVFX(new Vector3((totalWidth / 2)* adjustPosX, (totalHeight / 2) * adjustPosY, 0));
        PlayLevelCompleteBigVFX(new Vector3((totalWidth / 2) * -adjustPosX, (totalHeight / 2) * adjustPosY, 0));
        PlayLevelCompleteBigVFX(new Vector3((totalWidth / 2) * adjustPosX, (totalHeight / 2) * -adjustPosY, 0));
        PlayLevelCompleteBigVFX(new Vector3((totalWidth / 2) * -adjustPosX, (totalHeight / 2) * -adjustPosY, 0));
        AudioManager.Instance.PlaySFX("ContainerComplete", 0.5f, UnityEngine.Random.Range(0.4f, 0.5f));
        for (int c = 0; c < 2; c++)
        {
            AudioManager.Instance.Vibrate("1");
            yield return new WaitForSeconds(0.1f);
        }
        for (int c = 0; c < 2; c++)
        {
            AudioManager.Instance.Vibrate("2");
            yield return new WaitForSeconds(0.1f);
        }
        for (int c = 0; c < 2; c++)
        {
            AudioManager.Instance.Vibrate("3");
            yield return new WaitForSeconds(0.1f);
        }
        //yield return new WaitForSeconds(1f);
        int i = 0;
        foreach (var container in containers)
        {
            
            if (container.CurrentCount > 0)
            {
                PlayLevelCompleteVFX(container.GetSlotWorldPosition(container.CurrentCount - 1) + new Vector3(0, 1, 0),0.3f+ i * 0.5f);
                //PlayLevelCompleteVFX(container.GetSlotWorldPosition(container.CurrentCount-1) + new Vector3(0, 1, 0));
            }
            i++;
            yield return new WaitForSeconds(0.05f);
        }
        yield return new WaitForSeconds(1f);
        //SDKTrace.Trace($"track_{DataManager.Instance.GetLevelData(GameManager.Instance.levelIndex).levelPathIndex}_level_{GameManager.Instance.levelIndex}_end");
        DataManager.Instance.AddPlayerDefualtData(PlayerDefualtDataType.Level, 1);
        DataManager.Instance.SetLevelPathIndex(GameManager.Instance.levelIndex, DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.LevelConfigPath));
        UIManager.Instance.OpenUI<BasePanel>(UIPanelPathSet.GameWinPanel);
    }
    public void GameWin()
    {
        GameManager.Instance.BI.Track("level_end", new Dictionary<string, object>()
        {
            { "level_id", GameManager.Instance.levelIndex },
            { "level_state", "End_Complete" },
            {"level_attempts" ,DataManager.Instance.GetLevelData(GameManager.Instance.levelIndex).triedTimes },
            {"level_track" ,DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.LevelConfigPath) },
            { "level_timeCounter", levelPlayTimeCounter.ToString("0") },
            { "level_moveTime", moveTime },
            {"undo_use_Total" ,DataManager.Instance.GetLevelData(GameManager.Instance.levelIndex).totalUndoUseTime },
            {"undo_use_CurrentTry" ,GetUndoItemUseTime() },
            {"expansionContainer_Number" ,DataManager.Instance.GetLevelData(GameManager.Instance.levelIndex).expandedContainerCount },
        });

        StartCoroutine(GameWinSequence());
        
    }

    private void FaceBookLevelMonitor()
    {
        if(GameManager.Instance.levelIndex == 10|| GameManager.Instance.levelIndex == 20)
        {
            
            SDKAPI.LogFacebookAchieveLevel(GameManager.Instance.levelIndex);
        }


    }
    #endregion

    #region Level Control
    /// <summary>
    /// 开始关卡
    /// </summary>
    public void ContinueGame()
    {

    }

    /// <summary>
    /// 暂停关卡
    /// </summary>
    public void PauseGame()
    {

    }

    /// <summary>
    /// 重置关卡
    /// </summary>
    public void ResetLevel()
    {

        
        if (GameManager.Instance.usePlayerData)
        {
            currentLevel = GameManager.Instance.GetCurrentLevelConfig();
        }
        if (currentLevel != null)
        {
            StartLevel(currentLevel);
        }
    }
    #endregion
    #region 打点数据追踪
    public void AddUndoItemUseTime()
    {
        undoItemUseTimeInThisTry++;
    }
    public void ResetUndoItemUseTime()
    {
        undoItemUseTimeInThisTry=0;
    }
    public int GetUndoItemUseTime()
    {
       return undoItemUseTimeInThisTry;
    }
    public float GetPlayTimeCounter()
    {
        return levelPlayTimeCounter;
    }
    public float GetMoveTimes()
    {
        return moveTime;
    }
    #endregion
    #region GetInfo
    public LevelConfig GetCurrentLevelConfig()
    {
        return currentLevel;
    }

    public LevelPanel GetLevelPanel()
    {
        LevelPanel panel = (LevelPanel)UIManager.Instance.GetUIFromUICache(UIPanelPathSet.LevelPanel);
        return panel;
    }

    #endregion
    #region CheckMarkHint
    private void CheckCanMoveContainerAndHint(MahjongContainer2D currentContainer)
    {
        ClearHintObjs();
        foreach (MahjongContainer2D container in containers)
        {
            if(container != currentContainer)
            {
                Vector3 posOffset = new Vector2(0, 1);
                Vector2 targetPos = container.GetContainerTopPointWorldPosition() + posOffset;
                if (container.IsEmpty)
                {
                    GameObject obj = Instantiate(checkMark, targetPos, Quaternion.identity);
                    hintObj.Add(obj);
                    continue;
                }
                if (container.GetTopTile().type == currentContainer.GetTopTile().type&&!container.IsFull)
                {
                    GameObject obj = Instantiate(checkMark, targetPos, Quaternion.identity);
                    hintObj.Add(obj);
                }
                else
                {
                    GameObject obj = Instantiate(cross, targetPos, Quaternion.identity);
                    hintObj.Add(obj);
                }
            }
           
        }
    }
    private void ClearHintObjs()
    {
        if (hintObj.Count > 0)
        {
            foreach (var item in hintObj)
            {
                Destroy(item);
            }
            hintObj.Clear();

        }
    }
    #endregion
    ///// <summary>
    ///// 获取当前移动步数（可选功能）
    ///// </summary>
    //public int GetMoveCount()
    //{
    //    // 可以添加步数统计功能
    //    return 0;
    //}
}

