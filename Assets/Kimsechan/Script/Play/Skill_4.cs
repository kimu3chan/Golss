using System.Collections;
using UnityEngine;

public class Skill_4 : Skill_Base
{
    public GameObject effect;
    public AudioClip skillSound;
    private AudioSource audioSource;
    private ParticleSystem ps;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (effect != null) ps = effect.GetComponent<ParticleSystem>();
    }

    protected override void OnSkillStart()
    {
        if (audioSource != null && skillSound != null) audioSource.PlayOneShot(skillSound);
        
        if (effect != null)
        {
            effect.SetActive(true);
            if (ps != null) ps.Play();
        }
    }
}