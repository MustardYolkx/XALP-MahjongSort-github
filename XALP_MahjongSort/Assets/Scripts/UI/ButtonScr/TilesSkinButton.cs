using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TilesSkinButton : MonoBehaviour
{
    [HideInInspector]public int index;
    public Image previewImage;
    public TextMeshProUGUI moneyValue;
    public Button btn;
    public GameObject lockPanel;
    public GameObject changeSkinPanel;
    public GameObject equippedIcon;

    private bool isSpriteLocked = false;
    private MahjongSpriteConfig spriteConfig;

    public GameObject levelLockPanel;
    public TextMeshProUGUI levelLockHint;
    public TextMeshProUGUI claimText;
    public GameObject lockOff;
    public SkeletonGraphic lockSpineGraphic;

    public GameObject doubleCheckPanelPrefab;

    public GameObject hintFloatText;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void OnSkinButtonInit(int index)
    {
        this.index = index;
         spriteConfig =  GameManager.Instance.GetSpriteConfigByIndex(index);
        previewImage.sprite = spriteConfig.previewImage;
        TileSkinData tileSkinData = DataManager.Instance.GetTileSkinData(index);
        if (tileSkinData != null)
        {
            isSpriteLocked = false;
        }
        else
        {
            isSpriteLocked = true;
        }
        if (spriteConfig.itemGetType == ItemGetType.Defualt)
        {
            isSpriteLocked = false;
        }
        UpdateSpriteLockState();
        if (btn != null) 
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() =>
            {
                OnTileSkinButtonClick();
            });
        }
    }

    public void UpdateSpriteLockState()
    {
        if (isSpriteLocked)
        {
            SpriteLocked();
        }
        else
        {
            OnSpriteUnlocked();
        }
    }

    public void SpriteLocked()
    {
        if (spriteConfig.itemGetType == ItemGetType.Money)
        {
            lockPanel.SetActive(true);
            changeSkinPanel.SetActive(false);
            levelLockPanel.SetActive(false);
            moneyValue.text = spriteConfig.value.ToString();
        }
        else if (spriteConfig.itemGetType == ItemGetType.Level)
        {
            lockPanel.SetActive(false);
            levelLockPanel.SetActive(true);
            changeSkinPanel.SetActive(false);
            levelLockHint.text = $"Unlock in Lv.{spriteConfig.value}";

            if (DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Level) >= spriteConfig.value)
            {
                LockAnimSwitch(true);
                claimText.text = "";
                claimText.gameObject.SetActive(true);
            }
            else
            {
                LockAnimSwitch(false);
                claimText.gameObject.SetActive(false);
            }
        }
    }
    private void LockAnimSwitch(bool turnOn)
    {
        if (lockSpineGraphic != null)
        {
            if (turnOn)
            {
                lockOff.SetActive(false);
                string animName = "Unlocking";
                float spineAnimTime = 0;
                lockSpineGraphic.gameObject.SetActive(true);
                Spine.Animation animation = lockSpineGraphic.SkeletonData.FindAnimation(animName);
                if (animation != null)
                {
                    lockSpineGraphic.AnimationState.SetAnimation(0, animation, true);
                    spineAnimTime = lockSpineGraphic.SkeletonData.FindAnimation(animName).Duration;
                }
            }
            else
            {
                lockOff.SetActive(true);
                lockSpineGraphic.gameObject.SetActive(false);
                lockSpineGraphic.AnimationState.ClearTracks();
                lockSpineGraphic.Skeleton.SetToSetupPose();
            }
        }
        
    }
    public void OnSpriteUnlocked()
    {
        lockPanel.SetActive(false);
        changeSkinPanel.SetActive(true);
        levelLockPanel.SetActive(false);
        if (DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.EquipedTileSkin) == index)
        {
            
            equippedIcon.SetActive(true);
        }
        else
        {
            equippedIcon.SetActive(false);
        }
    }
    public void OnTileSkinButtonClick()
    {
        if (isSpriteLocked)
        {
            BuySkin();
        }
        else
        {
            ChangeSkin();
        }
    }

    public void BuySkin()
    {
        if (spriteConfig.itemGetType == ItemGetType.Money)
        {
            if (DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Money) >= spriteConfig.value)
            {
                GameObject doubleCheckPanelObj = Instantiate(doubleCheckPanelPrefab, GetComponentInParent<ShopPanel>().transform);
                DoubleCheckPanel doubleCheckScr = doubleCheckPanelObj.GetComponent<DoubleCheckPanel>();
                if (doubleCheckScr != null)
                {

                    doubleCheckScr.OnDoubleCheckPanelShow(() =>
                    {
                        DataManager.Instance.AddPlayerDefualtData(PlayerDefualtDataType.Money, -spriteConfig.value);
                        DataManager.Instance.AddSkinDataIndex(index);
                        GameManager.Instance.ShopItemCheckPoint(spriteConfig.name, spriteConfig.value);
                        isSpriteLocked = false;
                        UpdateSpriteLockState();
                    },
                    "Purchase this item?"
                    );

                }

            }
            else
            {
                Debug.Log("none enough money");
                GameObject floatTextObj = Instantiate(hintFloatText, UIManager.Instance.transform);
                FloatText textScr = floatTextObj.GetComponent<FloatText>();
                textScr.OnInit("None enough money");
            }
        }
        else if (spriteConfig.itemGetType == ItemGetType.Level)
        {
            if (DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Level) >= spriteConfig.value)
            {
                DataManager.Instance.AddSkinDataIndex(index);
                isSpriteLocked = false;
                UpdateSpriteLockState();
            }
        }
    }

    public void ChangeSkin()
    {
        GameManager.Instance.SetAllTilesSkin(index);
        DataManager.Instance.SetPlayerDefualtData(PlayerDefualtDataType.EquipedTileSkin, index);
        GameManager.Instance.SkinCheckPoint("tile_skin", spriteConfig.name, spriteConfig.value);
        UpdateSpriteLockState();
        GetComponentInParent<ShopPanel>().UpdateAllSkinButton();
    }

    public void SwitchEquippedTileSkinUpdate()
    {
        equippedIcon.SetActive(false);
    }
}
