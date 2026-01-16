using UnityEngine;

public class Skill_2 : Skill_Base
{
    public GameObject effect;
    public AudioClip skillSound;

    private AudioSource audioSource;
    private ParticleSystem ps;

    public Skill_2Damage skilldamage;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (effect != null)
            ps = effect.GetComponent<ParticleSystem>();

        skilldamage.Init(skillDamage);
    }

    protected override void OnSkillStart()
    {
        if (audioSource != null && skillSound != null)
            audioSource.PlayOneShot(skillSound);
        
        effect.transform.position = transform.position;
        effect.transform.rotation = Quaternion.LookRotation(transform.forward);
        effect.SetActive(true);

        if (ps != null)
            ps.Play();
    }
}