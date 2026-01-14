using System;
using UnityEngine;

public class ParticleDestroy : MonoBehaviour
{
    private void OnParticleSystemStopped()
    {
        Destroy(gameObject);
    }
}
