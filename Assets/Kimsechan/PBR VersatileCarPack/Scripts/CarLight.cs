using UnityEngine;
using System.Collections;

public class CarLight : MonoBehaviour
{
    public float emissiveIntensity = 0;
    [HideInInspector]
    public Material material;
    [HideInInspector]
    public Animator anim;
    [HideInInspector]
    public bool isOn = false,
                isBlinking = false;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    void Start()
    {
        material = GetComponent<Renderer>().material;
        material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        material.EnableKeyword("_EMISSION");
    }

    void Update()
    {
        material.SetColor("_EmissionColor", Color.white * emissiveIntensity);

    }

    public virtual void LightsOn(bool shouldBeOn)
    {
        isOn = shouldBeOn;
        anim.SetBool("On", shouldBeOn);
        anim.SetBool("Blink", false);
    }


    public virtual void LightsBlinking(bool shouldBlink)
    {
        
        isBlinking = shouldBlink;
        anim.SetBool("Blink", isBlinking);
        anim.SetBool("On", false);
        
    }
}
