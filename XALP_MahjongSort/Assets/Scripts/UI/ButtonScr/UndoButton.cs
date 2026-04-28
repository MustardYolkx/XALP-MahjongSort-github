using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;

namespace MahjongSortGame2D
{
    /// <summary>
    /// 撤回按钮UI控制器
    /// 支持两种工作模式：
    /// 1. 直接使用 UndoManager
    /// 2. 通过 GameManager 间接使用
    /// </summary>
    public class UndoButton : MonoBehaviour
    {
        [Header("引用（二选一）")]
        [SerializeField] private UndoManager undoManager; // 方式1: 直接引用UndoManager
        [SerializeField] private MahjongGameManager2D gameManager; // 方式2: 通过GameManager

        [Header("UI组件")]
        [SerializeField] private Button undoButton;
        [SerializeField] private TextMeshProUGUI undoCountText; // 显示可撤回次数（可选）
        [SerializeField] private TextMeshProUGUI undoItemCountText;
        [SerializeField] private GameObject adIcon;

        [Header("按钮状态")]
        [SerializeField] private Color enabledColor = Color.white;
        [SerializeField] private Color disabledColor = Color.gray;

        private Coroutine _adRetryCoroutine; // 用于记录正在运行的广告重试协程
        private void Start()
        {
            // 初始化UndoManager引用
            //InitializeReferences();

            if (undoButton == null)
            {
                undoButton = GetComponent<Button>();
            }

            // 绑定按钮点击事件
            if (undoButton != null)
            {
                undoButton.onClick.AddListener(OnUndoButtonClicked);
            }

            //// 订阅事件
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

            //// 如果两个都没设置，尝试自动查找
            if (undoManager == null && gameManager == null)
            {
                gameManager = FindObjectOfType<MahjongGameManager2D>();
            }

            // 如果有GameManager但没有UndoManager，从GameManager获取
            if (undoManager == null && gameManager != null)
            {
                undoManager = FindObjectOfType<UndoManager>();
            }

            if (undoManager == null)
            {
                Debug.LogWarning("[UndoButtonUI] 未找到UndoManager或GameManager引用");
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
            if (undoManager != null)
            {
                undoManager.OnUndoPerformed.AddListener(OnUndoPerformed);
                undoManager.OnStateSaved.AddListener(OnStateSaved);
            }

            if (gameManager != null)
            {
                gameManager.OnMoveCompleted.AddListener(OnMoveCompleted);
                gameManager.OnLevelStart.AddListener(OnLevelStart);
            }

            DataManager.Instance.OnPlayerDefualtDataChange += OnDataChanged;

        }

        private void OnDataChanged(DataManager manager)
        {
            if (undoItemCountText != null)
            {
                //int undoCount = DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Item_Undo);
                //undoItemCountText.text = undoCount > 0 ? $"{undoCount}" : "";
                //if(undoCount <= 0)
                //{
                //    undoItemCountText.transform.parent.gameObject.SetActive(false);
                //}
                //else
                //{
                //    undoItemCountText.transform.parent.gameObject.SetActive(true);
                //}
                UpdateButtonState();
            }
        }

        /// <summary>
        /// 取消订阅事件
        /// </summary>
        private void UnsubscribeFromEvents()
        {
            if (undoManager != null)
            {
                undoManager.OnUndoPerformed.RemoveListener(OnUndoPerformed);
                undoManager.OnStateSaved.RemoveListener(OnStateSaved);
            }

            if (gameManager != null)
            {
                gameManager.OnMoveCompleted.RemoveListener(OnMoveCompleted);
                gameManager.OnLevelStart.RemoveListener(OnLevelStart);
            }

            DataManager.Instance.OnPlayerDefualtDataChange -= OnDataChanged;
        }

        /// <summary>
        /// 撤回按钮点击
        /// </summary>
        private void OnUndoButtonClicked()
        {
            // 1. 如果有道具，直接执行撤销逻辑
            if (DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Item_Undo) > 0)
            {
                ExecuteUndoLogic();
                return;
            }

            // 2. 如果没道具，启动带重试的广告协程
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
                    "Undo_Item",
                    onSuccess: () => {
                        isSuccess = true;
                        waitCallback = false;
                        DataManager.Instance.AddPlayerDefualtData(PlayerDefualtDataType.Item_Undo, 5);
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
        // 提取原有的撤销逻辑，避免代码冗余
        private void ExecuteUndoLogic()
        {
            if (gameManager.isSavingUndoState) return;

            if (gameManager != null)
                gameManager.Undo();
            else if (undoManager != null)
                undoManager.Undo();

            DataManager.Instance.AddPlayerDefualtData(PlayerDefualtDataType.Item_Undo, -1);
        }
        /// <summary>
        /// 移动完成后更新按钮
        /// </summary>
        private void OnMoveCompleted(int count)
        {
            UpdateButtonState();
        }

        /// <summary>
        /// 状态保存后更新按钮
        /// </summary>
        private void OnStateSaved(int moveCount)
        {
            UpdateButtonState();
        }

        /// <summary>
        /// 撤回执行后更新按钮
        /// </summary>
        private void OnUndoPerformed(int remainingUndos)
        {
            UpdateButtonState();
            MahjongGameManager2D.Instance.GetLevelPanel().RestartButtonHighlight(false);
            MahjongGameManager2D.Instance.GetLevelPanel().ShowExpansionFinger(false);
        }

        /// <summary>
        /// 关卡开始时更新按钮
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
            if (undoButton == null)
                return;

            bool canUndo = CanUndo();

            // 设置按钮可交互性
            undoButton.interactable = canUndo;
            
            // 设置按钮颜色
            var colors = undoButton.colors;
            colors.normalColor = canUndo ? enabledColor : disabledColor;
            undoButton.colors = colors;

            // 更新文本显示
            if (undoCountText != null)
            {
                int undoCount = GetUndoCount();
                undoCountText.text = undoCount > 0 ? $"撤回 ({undoCount})" : "撤回";
            }
            if (undoItemCountText != null)
            {
                int undoCount = DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Item_Undo);
                adIcon.SetActive(undoCount<=0);
                undoItemCountText.text = undoCount > 0 ? $"{undoCount}" : "";
                if (undoCount < 0)
                {
                    undoItemCountText.transform.parent.gameObject.SetActive(false);
                }
                else
                {
                    undoItemCountText.transform.parent.gameObject.SetActive(true);
                }
            }
           
        }

        /// <summary>
        /// 检查是否可以撤回
        /// </summary>
        private bool CanUndo()
        {
            if (gameManager != null)
            {
                return gameManager.CanUndo();
            }
            else if (undoManager != null)
            {
                return undoManager.CanUndo();
            }
            return false;
        }

        /// <summary>
        /// 获取可撤回次数
        /// </summary>
        private int GetUndoCount()
        {
            if (gameManager != null)
            {
                return gameManager.GetUndoCount();
            }
            else if (undoManager != null)
            {
                return undoManager.GetUndoCount();
            }
            return 0;
        }

        /// <summary>
        /// 每帧更新（可选，用于实时显示）
        /// </summary>
        private void Update()
        {
            //// 可以添加快捷键支持
            //if (Input.GetKeyDown(KeyCode.Z) && (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)))
            //{
            //    OnUndoButtonClicked();
            //}
        }
    }
}