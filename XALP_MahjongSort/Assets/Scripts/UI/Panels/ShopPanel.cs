using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;

using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

public class ShopPanel : BasePanel
{
    public TextMeshProUGUI moneyValueText;
    public Button tileSkinListButton;
    public Button wallPaperListButton;
    public Button itemButton;

    public GameObject tileSkinContainer;
    public GameObject tileSkinButtonPrefab;

    public GameObject wallPaperContainer;
    public GameObject wallPaperButtonPrefab;

    public GameObject itemContainer;
    public GameObject itemButtonPrefab;

    public Sprite categorySelectImage;
    public Sprite categoryUnselectImage;

    [HideInInspector]public int currentPage;

    [Header("广告加载等待")]
    public GameObject adLoadingPanel;
    public TextMeshProUGUI adLoadingText;
    public Button adLoadingCancelButton;
    public Coroutine loadingTextCoroutine;

    private List<TilesSkinButton> _tileSkinButtonList = new List<TilesSkinButton>();
    private List<WallPaperButton> _wallPaperSkinButtonList = new List<WallPaperButton>();
    private List<ShopItemButton> _shopItemButtonList = new List<ShopItemButton>();
    public override void OnInit(AsyncOperationHandle handle)
    {
        base.OnInit(handle);
        DataManager.Instance.OnPlayerDefualtDataChange += OnMoneyDataChange;
        SwitchADLoadingPanel(false);
        if (tileSkinListButton != null) 
        {
            tileSkinListButton.onClick.AddListener(() =>
            {
                currentPage = 0;
                ChangePage(currentPage);
            });
        }

        if (wallPaperListButton != null)
        {
            wallPaperListButton.onClick.AddListener(() =>
            {
                currentPage = 1;
                ChangePage(currentPage);
            });
        }
        if (itemButton != null)
        {
            itemButton.onClick.AddListener(() =>
            {
                currentPage = 2;
                ChangePage(currentPage);
            });
        }
    }

    private void OnMoneyDataChange(DataManager manager)
    {
        moneyValueText.text = DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Money).ToString();
    }

    public void ChangePage(int pageIndex)
    {
        tileSkinListButton.GetComponent<Image>().sprite = pageIndex == 0? categorySelectImage:categoryUnselectImage;
        wallPaperListButton.GetComponent<Image>().sprite = pageIndex == 1 ? categorySelectImage : categoryUnselectImage;
        itemButton.GetComponent<Image>().sprite = pageIndex == 2 ? categorySelectImage : categoryUnselectImage;
        tileSkinContainer.SetActive(pageIndex == 0);
        wallPaperContainer.SetActive(pageIndex == 1);
        itemContainer.SetActive(pageIndex == 2);
        switch (pageIndex) { 
            case 0:
                ShowTileSkinPage();
                break;
                case 1:
                ShowWallPaperPage();
                break;
            case 2:
                ShowShopItemPage();
                break;

        }
    }

    public void ShowTileSkinPage()
    {
        if (tileSkinContainer.transform.childCount > 0)
        {
            foreach (Transform child in tileSkinContainer.transform)
            {
                Destroy(child.gameObject);
            }
            _tileSkinButtonList.Clear();
        }
        foreach(MahjongSpriteConfig config in GameManager.Instance.GetAllSpriteConfigs())
        {
            GameObject btn = Instantiate(tileSkinButtonPrefab, tileSkinContainer.transform);
            TilesSkinButton btnScr = btn.GetComponent<TilesSkinButton>();
            btnScr.OnSkinButtonInit(config.index);
            _tileSkinButtonList.Add(btnScr);
        }
    }

    public void ShowWallPaperPage()
    {
        if (wallPaperContainer.transform.childCount > 0)
        {
            foreach (Transform child in wallPaperContainer.transform)
            {
                Destroy(child.gameObject);
            }
            _wallPaperSkinButtonList.Clear();
        }
        foreach (WallPaperSO config in GameManager.Instance.GetAllWallPaperSprites())
        {
            GameObject btn = Instantiate(wallPaperButtonPrefab, wallPaperContainer.transform);
            WallPaperButton btnScr = btn.GetComponent<WallPaperButton>();
            if (btnScr != null)
            {

                btnScr.OnSkinButtonInit(config.index);
                //btn.SendMessage("OnSkinButtonInit", config.index, SendMessageOptions.DontRequireReceiver);
            }

            _wallPaperSkinButtonList.Add(btnScr);
        }
    }
    //void ShowWallPaperPage()
    //{
    //    Debug.Log("wallPaperContainer: " + wallPaperContainer);
    //    Debug.Log("wallPaperButtonPrefab: " + wallPaperButtonPrefab);
    //    Debug.Log("GameManager.Instance: " + GameManager.Instance);

    //    var list = GameManager.Instance.GetAllWallPaperSprites();
    //    Debug.Log("list: " + list + " count: " + list?.Count);

    //    foreach (WallPaperSO config in list)
    //    {
    //        if (config == null)
    //        {
    //            Debug.LogWarning("WallPaperSO 列表中存在空元素，已跳过");
    //            continue;
    //        }
    //        Debug.Log("config is null: " + (config == null) + " | config: " + config + " | index: " + config?.index);

    //        GameObject btn = Instantiate(wallPaperButtonPrefab, wallPaperContainer.transform);
    //        Debug.Log("btn: " + btn);

    //        WallPaperButton btnScr = btn.GetComponent<WallPaperButton>();
    //        Debug.Log("btnScr: " + btnScr);

    //        if (btnScr != null)
    //            btnScr.OnSkinButtonInit(config.index);

    //        _wallPaperSkinButtonList.Add(btnScr);
    //    }
    //}
    public void ShowShopItemPage()
    {
        if (itemContainer.transform.childCount > 0)
        {
            foreach (Transform child in itemContainer.transform)
            {
                Destroy(child.gameObject);
            }
            _shopItemButtonList.Clear();
        }
        foreach (ShopItemSO config in GameManager.Instance.GetAllShopItemConfig())
        {
            GameObject btn = Instantiate(itemButtonPrefab, itemContainer.transform);
            ShopItemButton btnScr = btn.GetComponent<ShopItemButton>();
            btnScr.OnSkinButtonInit(config.itemType);
            _shopItemButtonList.Add(btnScr);
        }
    }
    public void UpdateAllSkinButton()
    {
        if(_tileSkinButtonList.Count > 0)
        {
            foreach(TilesSkinButton btn in _tileSkinButtonList)
            {
                if(btn.index!= DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.EquipedTileSkin))
                {
                    btn.SwitchEquippedTileSkinUpdate();
                }                
            }
        }
        if (_wallPaperSkinButtonList.Count > 0)
        {
            foreach (WallPaperButton btn in _wallPaperSkinButtonList)
            {
                if (btn.index != DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.EquipedWallPaper))
                {
                    btn.SwitchEquippedTileSkinUpdate();
                }

            }

        }
    }
    public override void OnOpen(params object[] args)
    {
        base.OnOpen(args);
        moneyValueText.text = DataManager.Instance.GetPlayerDefualtData(PlayerDefualtDataType.Money).ToString();
        currentPage = 0;
        ChangePage(currentPage);
    }

    public override void OnPause()
    {
        base.OnPause();
    }

    public override void OnResume()
    {
        base.OnResume();
    }

    public override void OnClose()
    {
        base.OnClose();
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
    }
    #region AD Loading
    public void SwitchADLoadingPanel(bool turnOn, bool isDelay = false, Action task = null)
    {
        adLoadingCancelButton.onClick.RemoveAllListeners();
        adLoadingCancelButton.onClick.AddListener(() =>
        {
            
                //undoButtonScr.OnCancelAdLoading();
                //expansionButtonScr.OnCancelAdLoading();
                //skipLevelButton.OnCancelAdLoading();
                task?.Invoke();
                SwitchADLoadingPanel(false);
            
        });
        if (!isDelay)
        {
            adLoadingPanel.SetActive(false);
        }
        adLoadingCancelButton.gameObject.SetActive(false);
        if (turnOn == true)
        {
            adLoadingPanel.SetActive(true);
            loadingTextCoroutine = StartCoroutine(LoadingTextSequence());
        }
        else
        {
            if (loadingTextCoroutine != null)
            {
                StopCoroutine(loadingTextCoroutine);
            }
            if (isDelay)
            {

                adLoadingText.text = "Loading Failed!";

                StartCoroutine(LoadingPanelCloseDelay());
            }

        }
    }
    IEnumerator LoadingPanelCloseDelay()
    {
        yield return new WaitForSeconds(0.7f);
        adLoadingPanel.SetActive(false);
    }
    IEnumerator LoadingTextSequence()
    {
        adLoadingText.text = "AD Loading.";
        yield return new WaitForSeconds(0.3f);
        adLoadingText.text = "AD Loading..";
        yield return new WaitForSeconds(0.3f);
        adLoadingText.text = "AD Loading...";
        yield return new WaitForSeconds(0.3f);
        adLoadingCancelButton.gameObject.SetActive(true);
        loadingTextCoroutine = StartCoroutine(LoadingTextSequence());

    }
    #endregion
}
