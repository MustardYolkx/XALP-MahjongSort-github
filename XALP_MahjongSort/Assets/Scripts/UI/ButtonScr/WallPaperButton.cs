using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Scripting;
using UnityEngine.UI;

[Preserve]
public class WallPaperButton : MonoBehaviour
{
    [HideInInspector] public int index;
    public Image previewImage;
    public TextMeshProUGUI moneyValue;
    public Button btn;
    public GameObject lockPanel;
    public GameObject changeSkinPanel;
    public GameObject equippedIcon;

    public GameObject levelLockPanel;
    public TextMeshProUGUI levelLockHint;
    public TextMeshProUGUI claimText;
    public GameObject lockOff;
    public SkeletonGraphic lockSpineGraphic;

    private bool isSpriteLocked = false;

    [HideInInspector]public WallPaperSO wallPaperConfig;

    public GameObject doubleCheckPanelPrefab;

    public GameObject hintFloatText;
    // Start is called before the first frame update
    void Start()
    {

    }
    [Preserve]
    public void OnSkinButtonInit(int index)
    {
        this.index = index;
        wallPaperConfig = GameManager.Instance.GetWallPaperConfigByIndex(index);
        previewImage.sprite = wallPaperConfig.previewImage;
        WallPaperData wallPaperData = DataManager.Instance.GetWallPaperSkinData(index);
        if (wallPaperData != null)
        {
            isSpriteLocked = false;
        }
        else
        {
            isSpriteLocked = true;
        }
        if (wallPaperConfig.itemGetType == ItemGetType.Defualt)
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
        //if (wallPaperConfig == null) return;
        if (wallPaperConfig.itemGetType == ItemGetType.Money)
        {
            lockPanel.SetActive(true);
            levelLockPanel.SetActive(false);
            changeSkinPanel.SetActive(false);
            moneyValue.text = wallPaperConfig.value.ToString();
        }
        else if (wallPaperConfig.itemGetType == ItemGetType.Level)
        {
            lockPanel.SetActive(false);
            levelLockPanel.SetActive(true);
            changeSkinPanel.SetActive(false);
            levelLockHint.text = $"Lv.{ wallPaperConfig.value}";
            
            if(DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Level)>= wallPaperConfig.value)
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
        if (DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.EquipedWallPaper) == index)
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
        if(wallPaperConfig.itemGetType == ItemGetType.Money)
        {
            if (DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Money) >= wallPaperConfig.value)
            {
                GameObject doubleCheckPanelObj = Instantiate(doubleCheckPanelPrefab, GetComponentInParent<ShopPanel>().transform);
                DoubleCheckPanel doubleCheckScr = doubleCheckPanelObj.GetComponent<DoubleCheckPanel>();
                if (doubleCheckScr != null)
                {

                    doubleCheckScr.OnDoubleCheckPanelShow(() =>
                    {
                        DataManager.Instance.AddPlayerDefualtData(PlayerDefualtDataType.Money, -wallPaperConfig.value);
                        DataManager.Instance.AddWallPaperDataIndex(index);
                        GameManager.Instance.ShopItemCheckPoint(wallPaperConfig.name, wallPaperConfig.value);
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
        else if(wallPaperConfig.itemGetType == ItemGetType.Level)
        {
            if (DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Level) >= wallPaperConfig.value)
            {
                DataManager.Instance.AddWallPaperDataIndex(index);
                isSpriteLocked = false;
                UpdateSpriteLockState();
            }
        }
    }

    public void ChangeSkin()
    {
        MahjongGameManager2D.Instance.SetWallPaper(index);
        DataManager.Instance.SetPlayerDefualtData(PlayerDefualtDataType.EquipedWallPaper, index);
        GameManager.Instance.SkinCheckPoint("wall_Paper", wallPaperConfig.name, wallPaperConfig.value);
        UpdateSpriteLockState();
        GetComponentInParent<ShopPanel>().UpdateAllSkinButton();
    }

    public void SwitchEquippedTileSkinUpdate()
    {
        equippedIcon.SetActive(false);
    }
}
