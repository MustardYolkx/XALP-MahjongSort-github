using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "List_ShopItem", menuName = "MahjongSort2D/Shop Item List")]
public class SO_ShopItemList : ScriptableObject
{
    [SerializeField] public List<ShopItemSO> _shopItems;
    public ShopItemSO GetShopItemConfig(PlayerDefualtDataType itemType)
    {
        foreach (ShopItemSO shopItem in _shopItems)
        {
            if (shopItem.itemType == itemType)
            {
                return shopItem;
            }
        }
        return null;
    }

    public List<ShopItemSO> GetAllShopItems()
    {
        return new List<ShopItemSO>(_shopItems);
    }
}

[System.Serializable]
public class ShopItemSO
{
    public PlayerDefualtDataType itemType;
    public string itemName;
    public int itemNumber;
    public int price;
    public Sprite itemIcon;
}
