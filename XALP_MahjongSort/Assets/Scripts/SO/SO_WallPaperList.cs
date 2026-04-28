using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "List_WallPaper", menuName = "MahjongSort2D/Wall Paper List")]
public class SO_WallPaperList : ScriptableObject
{
    [SerializeReference] public List<WallPaperSO> _wallPaperSprites;
    public WallPaperSO GetSpriteByIndex(int index)
    {
        foreach(WallPaperSO sprite in _wallPaperSprites)
        {
            if(sprite.index == index) 
                return sprite;
        }
        return null;
    }
    //public WallPaperSO GetSpriteByIndex(int index)
    //{
    //    // 这种写法能精准捕捉是哪个环节断了
    //    if (_wallPaperSprites == null)
    //    {
    //        Debug.LogError("<color=red>[FATAL]</color> _wallPaperSprites List 竟然是 null！");
    //        return null;
    //    }

    //    int count = _wallPaperSprites.Count;
    //    Debug.Log($"<color=green>[DEBUG]</color> 正在尝试访问 Index: {index}, 当前列表总长度: {count}");

    //    if (index < 0 || index >= count)
    //    {
    //        Debug.LogError($"<color=red>[ERROR]</color> 索引越界！你想拿第 {index} 个，但列表只有 {count} 个元素。");
    //        return null;
    //    }

    //    var result = _wallPaperSprites[index];
    //    if (result == null)
    //    {
    //        Debug.LogError($"<color=red>[ERROR]</color> 列表第 {index} 位的数据是空的(Missing)！");
    //    }
    //    return result;
    //}
    public List<WallPaperSO> GetAllSprites()
    {
        return new List<WallPaperSO>(_wallPaperSprites);
    }
}


