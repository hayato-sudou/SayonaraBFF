using UnityEngine;

/// <summary>
/// 怪異（親友の怨霊）のAI
/// 不可視でプレイヤーを追跡し、捕捉でゲームオーバー
/// </summary>
public class GhostAI : MonoBehaviour
{
    [Header("追跡設定")]
    [SerializeField] private float moveSpeed       = 1.5f;  // 移動速度
    [SerializeField] private float catchDistance   = 1.2f;  // 捕捉距離
    [SerializeField] private float activationDelay = 10f;   // 出現までの待機時間（秒）

    [Header("演出設定")]
    [SerializeField] private float nearDistance    = 8f;    // 「近い」と判定する距離
    [SerializeField] private float ambientDistance = 15f;   // 気配を感じる距離

    // 外部参照
    private Transform _playerTransform;
    private GhostEffectController _effectController;

    // 内部状態
    private bool  _isActive    = false;
    private float _activeTimer = 0f;

    // イベント
    public static event System.Action OnPlayerCaught;
    public static event System.Action<float> OnDistanceChanged; // 0〜1の近さ

    private void Start()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            _playerTransform = player.transform;

        _effectController = GetComponent<GhostEffectController>();

        // GameOverManagerを直接取得
        _gameOverManager = FindFirstObjectByType<GameOverManager>();

        transform.position = GetSpawnPosition();
    }

    // フィールドに追加
    private GameOverManager _gameOverManager;

    private void Update()
    {
        // 起動待機
        if (!_isActive)
        {
            _activeTimer += Time.deltaTime;
            if (_activeTimer >= activationDelay)
                _isActive = true;
            return;
        }

        if (_playerTransform == null) return;

        float distance = Vector3.Distance(transform.position, _playerTransform.position);

        // 近さを0〜1で通知（演出に使用）
        float proximity = 1f - Mathf.Clamp01(distance / ambientDistance);
        OnDistanceChanged?.Invoke(proximity);

        // 捕捉判定
        if (distance <= catchDistance)
        {
            Debug.Log("[GhostAI] プレイヤー捕捉！");
            OnPlayerCaught?.Invoke();
            // 直接呼び出しに変更
            _gameOverManager?.TriggerGameOver();
            gameObject.SetActive(false);
            return;
        }

        // プレイヤーに向かって移動
        ChasePlayer();
    }

    private void ChasePlayer()
    {
        Vector3 direction = (_playerTransform.position - transform.position).normalized;
        transform.position += direction * moveSpeed * Time.deltaTime;

        // プレイヤーの方向を向く（Y軸のみ）
        Vector3 lookDir = direction;
        lookDir.y = 0f;
        if (lookDir != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(lookDir);
    }

    // プレイヤーから離れた位置にスポーン
    private Vector3 GetSpawnPosition()
    {
        if (_playerTransform == null) return Vector3.zero;
        Vector3 randomDir = Random.insideUnitSphere;
        randomDir.y = 0f;
        randomDir.Normalize();
        return _playerTransform.position + randomDir * 20f;
    }

    // Sceneビューで捕捉範囲を可視化
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, catchDistance);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, nearDistance);
    }
}