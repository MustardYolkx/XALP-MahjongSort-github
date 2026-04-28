using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "List_MahjongSpriteConfig", menuName = "MahjongSort2D/Mahjong Sprite Config List")]
public class SO_MahjongSpriteConfigList : ScriptableObject
{
   
   [SerializeReference] public List<MahjongSpriteConfig> configList;

    public MahjongSpriteConfig GetConfigByIndex(int index)
    {
        foreach (MahjongSpriteConfig config in configList) 
        {
            if(config.index == index)
            {
                return config;
            }
        }
        return null;
    }

    public List<MahjongSpriteConfig> GetAllConfigs()
    {
        return new List<MahjongSpriteConfig>(configList);
    }
}
