using UnityEngine;
using System.Collections;

public class RotateAroundTarget : MonoBehaviour
{


    public Transform target;
    public float speed = 1f;
    Transform mTransform;


    // Use this for initialization
    void Start()
    {
        mTransform = transform;
    }

    // Update is called once per frame
    void Update()
    {
        mTransform.LookAt(target);
        mTransform.Translate(Vector3.right * Time.deltaTime * speed);
        //mTransform.Rotate(Vector3.up * speed * Time.deltaTime);

    }
}
