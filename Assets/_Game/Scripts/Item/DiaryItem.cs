using UnityEngine;

/// <summary>
/// フィールドに置く絵日記アイテム
/// プレイヤーが近づいてEキーで拾得
/// </summary>
public class DiaryItem : MonoBehaviour
{
    [SerializeField] private DiaryEntryData _data;        // 絵日記データ
    [SerializeField] private float          _interactRange = 2.0f; // 拾える距離

    private Transform _playerTransform;
    private bool      _isCollected = false;
    private bool      _isInRange   = false;

    // UIに通知するイベント
    public static event System.Action<DiaryEntryData> OnDiaryCollected;
    public static event System.Action<bool>           OnRangeChanged; // 近づいた/離れた

    private void Start()
    {
        // Playerタグからプレイヤーを取得
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            _playerTransform = player.transform;
    }

    private void Update()
    {
        if (_isCollected || _playerTransform == null) return;

        float distance = Vector3.Distance(transform.position, _playerTransform.position);
        bool  inRange  = distance <= _interactRange;

        // 範囲の出入りを検知してUIに通知
        if (inRange != _isInRange)
        {
            _isInRange = inRange;
            OnRangeChanged?.Invoke(_isInRange);
        }

        // 範囲内でEキーを押したら拾得
        if (_isInRange && Input.GetKeyDown(KeyCode.E))
        {
            Collect();
        }
    }

    private void Collect()
    {
        _isCollected = true;
        OnRangeChanged?.Invoke(false); // プロンプトを消す
        OnDiaryCollected?.Invoke(_data);

        // アイテムを非表示（Destroyより安全）
        gameObject.SetActive(false);
    }

    // Sceneビューで拾える範囲を可視化
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _interactRange);
    }
}