using UnityEngine;
using System.Collections;

public class PoliceCarLights : CarLight
{
    public float firstEmissionValue = 0;
    public float secondEmissionValue = 0;
    public float blinkSpeed = 4f;

    Transform mTransform;
    PoliceLightsPart[] parts;


    void Awake()
    {
        mTransform = transform;
        Transform parent = mTransform.parent;
        parts = parent.GetComponentsInChildren<PoliceLightsPart>(true);

        anim = GetComponent<Animator>();
    }

    void Start()
    {
        
        material = GetComponent<Renderer>().material;
        material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        material.EnableKeyword("_EMISSION");
        LightsBlinking(true);

        foreach(PoliceLightsPart p in parts)
        {
            Renderer r = p.GetComponent<Renderer>();
            r.material = material;
        }
    }
    void Update()
    {
        anim.speed = blinkSpeed;
        material.SetFloat("_Red",  firstEmissionValue * emissiveIntensity);
        material.SetFloat("_Blue",  secondEmissionValue * emissiveIntensity);

    }

    public override void LightsBlinking(bool shouldBlink)
    {
        if(anim)
            anim.SetBool("Blink", shouldBlink);

    }

    public override void LightsOn(bool shouldBeOn)
    {
        anim.SetBool("Blink", shouldBeOn);

    }
}
