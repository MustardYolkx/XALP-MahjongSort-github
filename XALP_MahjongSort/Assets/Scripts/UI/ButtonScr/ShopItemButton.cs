using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class ShopItemButton : MonoBehaviour
{
    private PlayerDefualtDataType itemType;
    public Image previewImage;
    public TextMeshProUGUI moneyValue;
    public TextMeshProUGUI amountText;
    public Button btn;

    private ShopItemSO shopItemSO;

    public GameObject doubleCheckPanelPrefab;

    public GameObject hintFloatText;
    // Start is called before the first frame update
    void Start()
    {

    }

    public void OnSkinButtonInit(PlayerDefualtDataType type)
    {
        itemType = type;
       shopItemSO = GameManager.Instance.GetShopItemByType(type);
        previewImage.sprite = shopItemSO.itemIcon;
        amountText.text = $"x{shopItemSO.itemNumber}";
        UpdateSpriteState();
        if (btn != null)
        {
            btn.onClick.AddListener(() =>
            {
                OnTileSkinButtonClick();
            });
        }
    }

    public void UpdateSpriteState()
    {
        moneyValue.text = shopItemSO.price.ToString();
    }



    public void OnTileSkinButtonClick()
    {
        BuySkin();
        
    }

    public void BuySkin()
    {
        if (DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Money) >= shopItemSO.price)
        {
            GameObject doubleCheckPanelObj = Instantiate(doubleCheckPanelPrefab, GetComponentInParent<ShopPanel>().transform);
            DoubleCheckPanel doubleCheckScr = doubleCheckPanelObj.GetComponent<DoubleCheckPanel>();
            if (doubleCheckScr != null)
            {

                doubleCheckScr.OnDoubleCheckPanelShow(() =>
                {
                    DataManager.Instance.AddPlayerDefualtData(PlayerDefualtDataType.Money, -shopItemSO.price);
                    DataManager.Instance.AddPlayerDefualtData(itemType, shopItemSO.itemNumber);
                    GameManager.Instance.ShopItemCheckPoint(shopItemSO.itemName, shopItemSO.price);


                    UpdateSpriteState();
                },
                "Purchase this item?"
                );

            }

        }
        else
        {
            Debug.Log("none enough money");
            GameObject floatTextObj = Instantiate(hintFloatText,UIManager.Instance.transform);
            FloatText textScr = floatTextObj.GetComponent<FloatText>();
            textScr.OnInit("None enough money");
        }
    }


}
