using System.Collections.Generic;
using UnityEngine;

namespace MahjongSortGame2D
{
    /// <summary>
    /// 关卡列表信息
    /// 存储所有关卡的索引和名称
    /// </summary>
    [System.Serializable]
    public class LevelInfo
    {
        public int levelIndex;
        public string levelName;
        public LevelConfig levelConfig;

        public LevelInfo(int index, string name, LevelConfig config)
        {
            levelIndex = index;
            levelName = name;
            levelConfig = config;
        }
    }

    /// <summary>
    /// 总的关卡列表
    /// 每次CSV导入都会更新此列表
    /// </summary>
    [CreateAssetMenu(fileName = "LevelList", menuName = "MahjongSort2D/Level List")]
    public class LevelList : ScriptableObject
    {
        [Header("关卡列表")]
        public List<LevelInfo> levels = new List<LevelInfo>();

        [Header("统计信息")]
        [SerializeField] private int totalLevels;
        [SerializeField] private string lastUpdateTime;

        /// <summary>
        /// 添加或更新关卡信息
        /// </summary>
        public void AddOrUpdateLevel(int index, string name, LevelConfig config)
        {
            var existing = levels.Find(l => l.levelIndex == index);

            if (existing != null)
            {
                // 更新已有关卡
                existing.levelName = name;
                existing.levelConfig = config;
            }
            else
            {
                // 添加新关卡
                levels.Add(new LevelInfo(index, name, config));
            }

            // 按索引排序
            levels.Sort((a, b) => a.levelIndex.CompareTo(b.levelIndex));

            UpdateStatistics();
        }

        /// <summary>
        /// 根据索引获取关卡配置
        /// </summary>
        public LevelConfig GetLevelConfig(int index)
        {
            var levelInfo = levels.Find(l => l.levelIndex == index);
            return levelInfo?.levelConfig;
        }

        /// <summary>
        /// 根据索引获取关卡名称
        /// </summary>
        public string GetLevelName(int index)
        {
            var levelInfo = levels.Find(l => l.levelIndex == index);
            return levelInfo?.levelName ?? $"关卡 {index}";
        }

        /// <summary>
        /// 获取总关卡数
        /// </summary>
        public int GetTotalLevels()
        {
            return levels.Count;
        }

        /// <summary>
        /// 清空所有关卡
        /// </summary>
        public void ClearAllLevels()
        {
            levels.Clear();
            UpdateStatistics();
        }

        /// <summary>
        /// 更新统计信息
        /// </summary>
        private void UpdateStatistics()
        {
            totalLevels = levels.Count;
            lastUpdateTime = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        /// <summary>
        /// 验证数据完整性
        /// </summary>
        public bool ValidateData()
        {
            foreach (var level in levels)
            {
                if (level.levelConfig == null)
                {
                    Debug.LogError($"关卡 {level.levelIndex} ({level.levelName}) 的配置为空！");
                    return false;
                }
            }
            return true;
        }

#if UNITY_EDITOR
        /// <summary>
        /// 编辑器专用：获取格式化的关卡列表信息
        /// </summary>
        public string GetFormattedLevelList()
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine($"总关卡数: {totalLevels}");
            sb.AppendLine($"最后更新: {lastUpdateTime}");
            sb.AppendLine("---关卡列表---");

            foreach (var level in levels)
            {
                sb.AppendLine($"[{level.levelIndex}] {level.levelName} - {(level.levelConfig != null ? "?" : "?")}");
            }

            return sb.ToString();
        }
#endif
    }
}