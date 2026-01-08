using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform lookAtTarget;
    public Transform positionTarget;
    public float smoothing = 5f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.position = Vector3.Slerp(transform.position, positionTarget.position, Time.deltaTime * smoothing);
        //transform.position = positionTarget.position;
        transform.LookAt(lookAtTarget);
    }
}
