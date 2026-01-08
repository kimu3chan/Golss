using UnityEngine;
using System.Collections;

public class BrokenGlass : BrokenObject
{
    [Tooltip("The name of the variable that triggers the animation")]
    public string animationVariable = "Break";

    //[Tooltip("Position offset if needed")]
    //public Vector3 positionOffset;
    //[Tooltip("Rotation offset if needed")]
    //public Vector3 rotationOffset;

    EnumObjectFate objectFate = EnumObjectFate.DoNothing;
    float life = 5f;

    Transform mTransform;

    Animator animator;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        if (!animator) Debug.Log("Failed to get the animator");
        mTransform = transform;
    }

    /// <summary>
    /// Triggers this object's animation
    /// </summary>
    public override void InitAndTrigger(float life, EnumObjectFate fate, Transform origin)
    {
        //Debug.Log("EulerAngles = " + mTransform.rotation.eulerAngles);
        life = this.life;
        objectFate = fate;
        //mTransform = origin;
        mTransform.position = origin.position;
        mTransform.rotation = origin.rotation;
        mTransform.parent = origin.parent;

        
        //mTransform.position += positionOffset;
        //mTransform.rotation *= Quaternion.Euler(rotationOffset);
        //Debug.Log("new offset position = " + mTransform.position);

        animator.SetBool(animationVariable, true);

        switch (objectFate)
        {
            case EnumObjectFate.DestroyWhenDone:    Destroy(gameObject, life);
                                                    break;
            case EnumObjectFate.ResetAndHide:       StartCoroutine(IEnumResetObject(life));
                                                    break;
            case EnumObjectFate.DoNothing: 
                                                    break;
            default:                                Debug.LogWarning("Unknown branch");
                                                    break;
        }
    }


    /// <summary>
    /// Resets the object after t seconds
    /// </summary>
    IEnumerator IEnumResetObject(float t)
    {
        yield return new WaitForSeconds(t);
        Debug.Log("Resetting object.");
        animator.SetBool(animationVariable, false);
    }

}
