using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteDissolveController : MonoBehaviour
{
    [SerializeField]private Material mat;
    
    public GameObject hiddenTileShowVFX;
    void Start()
    {
        //gameObject.SetActive(false);
        // 获取材质引用
        mat = GetComponent<SpriteRenderer>().material;
    }

    void Update()
    {
        
    }
    public void ShowHiddenTileVFX()
    {
        if (hiddenTileShowVFX != null)
        {
            GameObject vfxOBj = Instantiate(hiddenTileShowVFX, transform.position, Quaternion.identity);
            vfxOBj.transform.localScale *= 1.4f;
        }
    }
    public void StartDisappear()
    {
        StartCoroutine(DissolveSequence());
    }
    IEnumerator DissolveSequence()
    {
        gameObject.SetActive(true);
        ShowHiddenTileVFX();
        //yield return new WaitForSeconds(0.2f);
        AudioManager.Instance.PlaySFX("HiddenTileShow", 0.1f,0.8f);
        //mat.SetFloat("_DissolveAmount", 0);
        //yield return null;
        float animTime = 0.8f;
        LeanTween.value(0, 1, animTime).setEaseOutSine().setOnUpdate((float o) =>
        {
            if (mat == null) { mat = GetComponent<SpriteRenderer>().material; }
            mat.SetFloat("_DissolveAmount", o);
        });
        yield return new WaitForSeconds(animTime);
        gameObject.SetActive(false);
    }
}
