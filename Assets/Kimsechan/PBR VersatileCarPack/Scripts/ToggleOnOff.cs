///<summary>
///This very simple class enables/disables targeted objects
///</summary>

using UnityEngine;
using System.Collections;

public class ToggleOnOff : MonoBehaviour
{
    public GameObject target;
    bool state = true;

    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Space))
            target.SetActive(state=!state);
    }
}
