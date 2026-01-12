using UnityEngine;

public class EffecktEnd : MonoBehaviour
{
    private void OnParticleSystemStopped()
    {
        OnEffectEnd();
    }

    void OnEffectEnd()
    {
        gameObject.SetActive(false);
    }
}