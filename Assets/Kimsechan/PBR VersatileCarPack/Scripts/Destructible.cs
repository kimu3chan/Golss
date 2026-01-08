using UnityEngine;
using System.Collections;

public class Destructible : MonoBehaviour
{
    [Tooltip("When checked the broken object will be instantiated at start and stored in memory. Otherwise the object will be instantiated when needed.")]
    public bool shouldCache = true;
    [Tooltip("The broken version of this object")]
    public BrokenObject brokenVersion;
    BrokenObject brokenVersionInstance;

    [Tooltip("When this object's animation is done, you can either delete it, reset it and keep in memory or do nothing")]
    public EnumObjectFate objectFate;
    [Tooltip("How long the object will stay visible")]
    public float life = 2f;

    Transform mTransform;

    void Start()
    {
        mTransform = transform;

        if(shouldCache)
        {
            if (brokenVersion)
            {
                brokenVersionInstance = Instantiate(brokenVersion) as BrokenObject;
                brokenVersionInstance.gameObject.SetActive(false);
            }
            else Debug.LogError("The broken version of this object  is not set.");
        }
    }


    /// <summary>
    /// To break this object, call this method
    /// </summary>
    public void BreakObject()
    {
        gameObject.SetActive(false);
        if (!brokenVersionInstance)
            brokenVersionInstance = Instantiate(brokenVersion) as BrokenObject;
        else
        {
            brokenVersionInstance.gameObject.SetActive(true);
            brokenVersionInstance.transform.parent = transform.parent;
            brokenVersionInstance.transform.position = transform.position;
            brokenVersionInstance.transform.rotation = transform.rotation;
            brokenVersionInstance.transform.localScale = transform.localScale;
            brokenVersionInstance.InitAndTrigger(life, objectFate, mTransform);
        }

    }
}
