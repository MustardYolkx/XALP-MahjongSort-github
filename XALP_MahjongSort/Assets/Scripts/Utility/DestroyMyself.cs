using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyMyself : MonoBehaviour
{
    public float destroyTime = 1;
    SkeletonAnimation skeletonAnimation;
    public string animName;
    // Start is called before the first frame update
    void Start()
    {
        skeletonAnimation = GetComponent<SkeletonAnimation>();
        if(skeletonAnimation != null)
        {
            StartCoroutine(SpineAnimSequence());
        }
        else
        {
            Invoke("DestroyMe", destroyTime);
        }
            
    }
    IEnumerator SpineAnimSequence()
    {
        Spine.Animation myAnim = skeletonAnimation.Skeleton.Data.FindAnimation(animName);
        if (myAnim != null) 
        {
            skeletonAnimation.AnimationState.SetAnimation(0, myAnim, false);
            float time = skeletonAnimation.AnimationState.GetCurrent(0).Animation.Duration;
            yield return new WaitForSeconds(time);
            Destroy(gameObject);
        }
        yield return null;
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    public void DestroyMe()
    {
        Destroy(gameObject);
    }
}
