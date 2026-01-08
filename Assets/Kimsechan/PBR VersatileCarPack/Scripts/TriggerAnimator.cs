using UnityEngine;
using System.Collections;

public class TriggerAnimator : MonoBehaviour
{
    public string animBool;
    Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
            anim.SetBool(animBool, true);
    }
}
