using UnityEngine;
using System.Collections;

public class SteeringWheelController : MonoBehaviour
{
    Transform mTransform;
    float CurrentWheelDirection = 0;            //in degrees
    public float DesiredWheelDirection = 50;

    void Awake()
    {
        mTransform = GetComponent<Transform>();
    }

    void Start()
    {
    }
    void LateUpdate()
    {
        CurrentWheelDirection = Mathf.Lerp(CurrentWheelDirection, DesiredWheelDirection, 0.05f);
        mTransform.localRotation = Quaternion.Euler(CurrentWheelDirection, 15, 0);
    }
}
