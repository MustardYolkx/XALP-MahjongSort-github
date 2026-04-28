using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

namespace MahjongSortGame2D
{
    /// <summary>
    /// 容器扩展按钮UI控制器
    /// </summary>
    public class ContainerExpansionButtonUI : MonoBehaviour
    {
        [Header("引用（二选一）")]
        [SerializeField] private ContainerExpansionManager expansionManager; // 方式1: 直接引用
        [SerializeField] private MahjongGameManager2D gameManager; // 方式2: 通过GameManager

        [Header("UI组件")]
        [SerializeField] private Button expansionButton;
        [SerializeField] private TextMeshProUGUI buttonText; // 按钮文字
        [SerializeField] private TextMeshProUGUI progressText; // 进度显示（可选）
        [SerializeField] private TextMeshProUGUI expansionItemCountText;
        [SerializeField] private GameObject adIcon;

        [Header("按钮状态")]
        [SerializeField] private Color enabledColor = Color.white;
        [SerializeField] private Color disabledColor = Color.gray;
        [SerializeField] private Color completedColor = Color.green;

        [Header("文本配置")]
        [SerializeField] private string defaultText = "添加槽位";
        [SerializeField] private string completedText = "容器已完成";

        private Coroutine _adRetryCoroutine; // 用于记录正在运行的广告重试协程
        private void Start()
        {
            //InitializeReferences();

            if (expansionButton == null)
            {
                expansionButton = GetComponent<Button>();
            }

            // 绑定按钮点击事件
            if (expansionButton != null)
            {
                // 先移除再添加，防止重复
                expansionButton.onClick.RemoveListener(OnButtonClicked);
                expansionButton.onClick.AddListener(OnButtonClicked);
            }

            // 订阅事件
            //SubscribeToEvents();

            
        }

        private void OnDestroy()
        {
            UnsubscribeFromEvents();
        }

        /// <summary>
        /// 初始化引用
        /// </summary>
        public void InitializeReferences()
        {
            // 如果两个都没设置，尝试自动查找
            if (expansionManager == null && gameManager == null)
            {
                gameManager = FindObjectOfType<MahjongGameManager2D>();
            }

            // 如果有GameManager但没有ExpansionManager，从GameManager获取
            if (expansionManager == null && gameManager != null)
            {
                expansionManager = gameManager.GetExpansionManager();
            }

            if (expansionManager == null)
            {
                Debug.LogWarning("[ContainerExpansionButtonUI] 未找到ExpansionManager或GameManager引用");
            }
            UpdateButtonState();
            UnsubscribeFromEvents();
            SubscribeToEvents();
        }
        
        /// <summary>
        /// 订阅事件
        /// </summary>
        private void SubscribeToEvents()
        {
            if (expansionManager != null)
            {
                expansionManager.OnSlotAdded.AddListener(OnSlotAdded);
                expansionManager.OnContainerCompleted.AddListener(OnContainerCompleted);
                expansionManager.OnMaximumReached.AddListener(OnMaximumReached);
            }

            if (gameManager != null)
            {
                gameManager.OnLevelStart.AddListener(OnLevelStart);
            }

            DataManager.Instance.OnPlayerDefualtDataChange += OnDataChanged;
        }

        private void OnDataChanged(DataManager manager)
        {
            if (expansionItemCountText != null)
            {
                //int itemNumber = DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Item_ExpansionContainer);
                //expansionItemCountText.text = itemNumber > 0 ? $"{itemNumber}" : "";
                //if (itemNumber <= 0)
                //{
                //    expansionItemCountText.transform.parent.gameObject.SetActive(false);
                //}
                //else
                //{
                //    expansionItemCountText.transform.parent.gameObject.SetActive(true);
                //}
                UpdateButtonState();
            }
        }

        /// <summary>
        /// 取消订阅事件
        /// </summary>
        private void UnsubscribeFromEvents()
        {
            if (expansionManager != null)
            {
                expansionManager.OnSlotAdded.RemoveListener(OnSlotAdded);
                expansionManager.OnContainerCompleted.RemoveListener(OnContainerCompleted);
                expansionManager.OnMaximumReached.RemoveListener(OnMaximumReached);
            }

            if (gameManager != null)
            {
                gameManager.OnLevelStart.RemoveListener(OnLevelStart);
            }
            DataManager.Instance.OnPlayerDefualtDataChange-= OnDataChanged;
        }

        /// <summary>
        /// 按钮点击
        /// </summary>
        private void OnButtonClicked()
        {

            //If no Container Expansion item
            // 1. 如果有道具，直接执行撤销逻辑
            if (DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Item_ExpansionContainer) > 0)
            {
                ExecuteSlotAdd();
                return;
            }
            //AdManager.Instance.ShowRewardAd(
            //    "ContainerExpansion_Item", // 你的统计标识
            //    () => {
            //        // onSuccess: 广告看完后的逻辑
            //        if (gameManager != null)
            //        {
            //            gameManager.AddContainerSlot();
            //        }

            //        //else if (expansionManager != null)
            //        //{
            //        //    expansionManager.AddSlot();
            //        //}
            //        Debug.Log("奖励已发放！");
            //    },
            //    () => {
            //        // onFail: 失败逻辑

            //        Debug.Log("广告没看完，不能领奖励哦");
            //    }
            //);
            if (_adRetryCoroutine != null) StopCoroutine(_adRetryCoroutine);
            _adRetryCoroutine = StartCoroutine(TryShowAdWithRetry(10, 0.5f));
        }
        /// <summary>
        /// 绑定到 UI 上的“取消加载”按钮
        /// </summary>
        public void OnCancelAdLoading()
        {
            if (_adRetryCoroutine != null)
            {
                StopCoroutine(_adRetryCoroutine);
                _adRetryCoroutine = null;
                Debug.Log("[Ads] 玩家主动取消了广告加载");

                // 如果你有加载动画或转圈，在这里关闭它
                GetComponentInParent<LevelPanel>().SwitchADLoadingPanel(false, true);
            }
        }

        private IEnumerator TryShowAdWithRetry(int maxRetries, float delay)
        {
            int currentTry = 0;
            bool isSuccess = false;

            // 显示等待界面/转圈 UI
            if (GetComponentInParent<LevelPanel>() != null)
            {

                GetComponentInParent<LevelPanel>().SwitchADLoadingPanel(true, false, OnCancelAdLoading);
            }

            while (currentTry < maxRetries && !isSuccess)
            {
                currentTry++;
                bool waitCallback = true;

                AdManager.Instance.ShowRewardAd(
                    "ContainerExpansion_Item",
                    onSuccess: () => {
                        isSuccess = true;
                        waitCallback = false;
                        if (gameManager != null)
                        {
                            gameManager.AddContainerSlot();
                        }

                        else if (expansionManager != null)
                        {
                            expansionManager.AddSlot();
                        }
                    },
                    onFail: () => {
                        waitCallback = false;
                    }
                );

                // 等待 SDK 回调
                yield return new WaitUntil(() => !waitCallback);

                if (isSuccess) break;

                if (currentTry < maxRetries)
                {
                    yield return new WaitForSeconds(delay);
                }
            }

            if (!isSuccess)
            {
                Debug.Log("广告加载结束（失败或已达重试上限）");
            }

            // 无论成功还是失败，最后都要清理引用并关闭 UI
            _adRetryCoroutine = null;
            if (GetComponentInParent<LevelPanel>() != null)
            {

                if (isSuccess)
                {
                    GetComponentInParent<LevelPanel>().SwitchADLoadingPanel(false, false);
                }
                else
                {
                    GetComponentInParent<LevelPanel>().SwitchADLoadingPanel(false, true);
                }
            }
        }

        private void ExecuteSlotAdd()
        {
            if (gameManager != null)
            {
                gameManager.AddContainerSlot();
            }

            else if (expansionManager != null)
            {
                expansionManager.AddSlot();
            }

            DataManager.Instance.AddPlayerDefualtData(PlayerDefualtDataType.Item_ExpansionContainer, -1);
        }
        /// <summary>
        /// 槽位添加后更新
        /// </summary>
        private void OnSlotAdded(int currentSlots)
        {
            UpdateButtonState();
            if (MahjongGameManager2D.Instance.CheckIfNoMovesLeft()) 
            {
                
            }
            else
            {
                MahjongGameManager2D.Instance.GetLevelPanel().RestartButtonHighlight(false);
                MahjongGameManager2D.Instance.GetLevelPanel().ShowExpansionFinger(false);
            }
        }

        /// <summary>
        /// 容器完成后更新
        /// </summary>
        private void OnContainerCompleted()
        {
            UpdateButtonState();
        }

        /// <summary>
        /// 达到最大值后更新
        /// </summary>
        private void OnMaximumReached()
        {
            UpdateButtonState();
        }

        /// <summary>
        /// 关卡开始时更新
        /// </summary>
        private void OnLevelStart()
        {
            UpdateButtonState();
        }

        /// <summary>
        /// 更新按钮状态
        /// </summary>
        private void UpdateButtonState()
        {
            if (expansionButton == null)
                return;

            bool canAdd = CanAddSlot();
            bool isCompleted = IsCompleted();

            // 设置按钮可交互性
            expansionButton.interactable = canAdd;
            adIcon.SetActive(DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Item_ExpansionContainer)<=0);
            // 设置按钮颜色
            var colors = expansionButton.colors;
            if (isCompleted)
            {
                colors.normalColor = completedColor;
            }
            else
            {
                colors.normalColor = canAdd ? enabledColor : disabledColor;
            }
            expansionButton.colors = colors;

            // 更新按钮文本
            if (buttonText != null)
            {
                if (isCompleted)
                {
                    buttonText.text = completedText;
                }
                else
                {
                    buttonText.text = defaultText;
                }
            }

            // 更新进度文本
            if (progressText != null)
            {
                int current = GetCurrentSlots();
                int target = GetTargetSlots();
                progressText.text = $"{current}/{target}";
            }

            if (expansionItemCountText != null)
            {
                int itemNumber = DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Item_ExpansionContainer);
                expansionItemCountText.text = itemNumber > 0 ? $"{itemNumber}" : "";
                if (itemNumber < 0)
                {
                    expansionItemCountText.transform.parent.gameObject.SetActive(false);
                }
                else
                {
                    expansionItemCountText.transform.parent.gameObject.SetActive(true);
                }
            }
        }

        /// <summary>
        /// 检查是否可以添加槽位
        /// </summary>
        private bool CanAddSlot()
        {
            if (gameManager != null)
            {
                return gameManager.CanAddSlot();
            }
            else if (expansionManager != null)
            {
                return expansionManager.CanAddSlot();
            }
            return false;
        }

        /// <summary>
        /// 是否已完成
        /// </summary>
        private bool IsCompleted()
        {
            if (expansionManager != null)
            {
                return expansionManager.IsCompleted();
            }
            return false;
        }

        /// <summary>
        /// 获取当前槽位数
        /// </summary>
        private int GetCurrentSlots()
        {
            if (expansionManager != null)
            {
                return expansionManager.GetCurrentSlots();
            }
            return 0;
        }

        /// <summary>
        /// 获取目标槽位数
        /// </summary>
        private int GetTargetSlots()
        {
            if (expansionManager != null)
            {
                return expansionManager.GetTargetSlots();
            }
            return 0;
        }
    }
}