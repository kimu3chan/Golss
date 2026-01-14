using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem; 
using UnityEngine.SceneManagement; 

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager instance;
    
    public HitGolbalVolume hitGolbalVolume;

    [Header("플레이어 데이터 에셋")]
    public PlayerAmound playerData;

    [Header("상태 확인용")]
    public bool isDead = false;
    public float currentHp, currentErg, currentMana;

    [Header("죽은 다음 씬")] public string die;

    private Animator _animator;
    private bar hpbar, manabar, ergbar;
    private Coroutine ergReloadCoroutine;

    // 프로퍼티 로직: 값을 수정하면 UI가 자동으로 갱신됩니다.
    public float Mana
    {
        get => currentMana; 
        set 
        { 
            if (isDead) return; currentMana = Mathf.Clamp(value, 0, playerData.maxmana);
            if (manabar != null) manabar.DecreaseHp(currentMana, playerData.maxmana);
        }
    }
    public float Hp { get => currentHp; set { if (isDead) return; currentHp = Mathf.Clamp(value, 0, playerData.maxhp); if (hpbar != null) hpbar.DecreaseHp(currentHp, playerData.maxhp); if (currentHp <= 0) Die(); } }
    public float Erg { get => currentErg; set { float prev = currentErg; currentErg = Mathf.Clamp(value, 0, playerData.maxerg); if (ergbar != null) ergbar.DecreaseHp(currentErg, playerData.maxerg); if (currentErg < prev) { if (ergReloadCoroutine != null) StopCoroutine(ergReloadCoroutine); ergReloadCoroutine = StartCoroutine(ReloadErg()); } } }

    void Awake() { if (instance == null) instance = this; else Destroy(gameObject); }

    void Start()
    {
        _animator = GetComponent<Animator>();

        // 1. UI 바(Bar) 참조 찾기
        hpbar = GameObject.FindGameObjectWithTag("Hp")?.GetComponent<bar>();
        manabar = GameObject.FindGameObjectWithTag("Mana")?.GetComponent<bar>();
        ergbar = GameObject.FindGameObjectWithTag("Erg")?.GetComponent<bar>();

        // 2. 초기 값 설정 (시작 시 모든 수치 풀 충전)
        Hp = playerData.maxhp; 
        Erg = playerData.maxerg; 
        Mana = playerData.maxmana; // 🔥 마나가 꽉 찬 상태로 시작

        var controller = GetComponent<StarterAssets.ThirdPersonController>();
        if (controller != null) { controller.MoveSpeed = playerData.speed; controller.SprintSpeed = playerData.runspeed; }
    }

    void Update()
    {
        // 🔥 Z키 테스트: HP, Erg, Mana가 모두 10씩 감소합니다.
        if (Keyboard.current != null && Keyboard.current.zKey.wasPressedThisFrame && !isDead)
        {
            TakeDamage(10f);
            Erg -= 10f;  // 추가됨
            Mana -= 10f; // 추가됨
            
            Debug.Log($"[Test] 수치 감소 - HP: {currentHp}, Erg: {currentErg}, Mana: {currentMana}");
        }
    }

    public void TakeDamage(float damage)
    {
        Hp -= damage;
        hitGolbalVolume.OnHitGolbalVolume();
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;
        if (_animator != null) _animator.SetTrigger("Die");
        StartCoroutine(LoadDeathSceneAfterDelay(5f));
    }

    IEnumerator LoadDeathSceneAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(die); 
    }

    // 스태미나(Erg) 자동 회복 로직
    IEnumerator ReloadErg()
    {
        yield return new WaitForSeconds(playerData.ergtime);
        while (currentErg < playerData.maxerg && !isDead)
        {
            // 속성(Erg)을 거치지 않고 직접 변수를 수정하여 무한 루프 방지
            currentErg = Mathf.MoveTowards(currentErg, playerData.maxerg, Time.deltaTime * 15f);
            if (ergbar != null) ergbar.DecreaseHp(currentErg, playerData.maxerg);
            yield return null;
        }
        ergReloadCoroutine = null;
    }
}