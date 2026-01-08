/// <Summary>
/// Replace this controller with your own controller.
/// Whenever you want to break a Destructible object, call its BreakObject() method.
/// </Summary>

using UnityEngine;
using System.Collections;

public class BrokenGlassDemoController : MonoBehaviour
{
    Destructible destructibleInstance;

	void Start()
    {
        destructibleInstance = GetComponent<Destructible>();
	}


	void Update()
    {
	    if(Input.GetKeyDown(KeyCode.B))
        {
            if(destructibleInstance)
            {
                destructibleInstance.BreakObject();
            }
        }
	}
}
