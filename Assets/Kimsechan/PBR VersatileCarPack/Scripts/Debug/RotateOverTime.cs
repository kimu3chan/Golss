using UnityEngine;
using System.Collections;

public class RotateOverTime : MonoBehaviour
{
    Transform mTransform;

    void Awake()
    {
        mTransform = transform;
    }

    void Start()
    {

    }

    void Update()
    {
        mTransform.Rotate(new Vector3(0, 1, 0));
    }
}
