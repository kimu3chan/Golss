using UnityEngine;
using System.Collections;

public class CarAccessory : MonoBehaviour
{
    [Tooltip("the name of the bool that triggers the opening/closing")]
    public string trigger = "Open";
    Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    public void ShouldOpen(bool param)
    {
        anim.SetBool(trigger, param);
    }
}
