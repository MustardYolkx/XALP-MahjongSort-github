using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class AssetManager : MonoBehaviour
{
    public static AssetManager Instance { get; private set; }

    public bool animalInFarmAssetComplete = false;
    public bool farmBackgroundAssetLoadComplete = false;
    public bool questDataLoadComplete = false;

    //农场相关数据
    public Dictionary<string,GameObject> assets_AnimalInFarm = new Dictionary<string,GameObject>();
    public Dictionary<string,GameObject> assets_FarmBackground = new Dictionary<string,GameObject>();


    public Action<AssetManager> OnAssetLoadComplete;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this.gameObject);
        

    }
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(AssetLoadSequence());
        GenerateInFarmAniamDictAsync();
        GenerateFarmBackgroundDict();

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator AssetLoadSequence()
    {
        while (animalInFarmAssetComplete == false)
        {
            yield return null;  
        }
        yield return null;
        while (farmBackgroundAssetLoadComplete == false)
        {
            yield return null;
        }
        while (questDataLoadComplete == false)
        {
            yield return null;
        }
        OnAssetLoadComplete?.Invoke(this);
    }
    #region 农场动物
    public void GenerateInFarmAniamDictAsync()
    {
        assets_AnimalInFarm.Clear();

       
        
        AsyncOperationHandle<IList<GameObject>> handle = AssetLoader.GenerateTargetList<GameObject>("FarmAnimals");

        handle.Completed += (op) =>
        {
            foreach (GameObject obj in handle.Result)
            {
                assets_AnimalInFarm.Add(obj.name, obj);
            }
            animalInFarmAssetComplete = true;
        };
    }

    public GameObject GetInFarmAnimal(string animalID)
    {
        GameObject animalPref = assets_AnimalInFarm[animalID];
        return animalPref;
    }
    #endregion
    #region 农场背景
    public void GenerateFarmBackgroundDict()
    {
        assets_FarmBackground.Clear();

        
        AsyncOperationHandle<IList<GameObject>> handle = AssetLoader.GenerateTargetList<GameObject>("FarmBackground");
        handle.Completed += (op) =>
        {
            foreach (GameObject obj in handle.Result)
            {
                assets_FarmBackground.Add(obj.name, obj);
            }
            
            farmBackgroundAssetLoadComplete = true;
        };
    }

    public GameObject GetFarmBackground(string backgroundID)
    {
        GameObject backgroundPref = assets_FarmBackground[backgroundID];
        
        return backgroundPref;
    }
    #endregion

   
}
