using UnityEngine;

public class RollNoEnemy : MonoBehaviour
{
    [Header("레이어 설정")]
    public string playerLayerName = "Player";
    public string bossLayerName = "Boss";

    private int _playerLayer;
    private int _bossLayer;

    void Awake()
    {
        _playerLayer = LayerMask.NameToLayer(playerLayerName);
        _bossLayer = LayerMask.NameToLayer(bossLayerName);
    }

    // 애니메이션 이벤트: StartRollCollision
    public void StartRollCollision()
    {
        if (_playerLayer == -1 || _bossLayer == -1) return;

        // Player와 Boss 레이어 간의 물리적 충돌만 무시 (보스를 통과함)
        Physics.IgnoreLayerCollision(_playerLayer, _bossLayer, true);
    }

    // 애니메이션 이벤트: EndRollCollision
    public void EndRollCollision()
    {
        if (_playerLayer == -1 || _bossLayer == -1) return;

        // 다시 충돌하도록 설정
        Physics.IgnoreLayerCollision(_playerLayer, _bossLayer, false);
    }
}