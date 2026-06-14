using UnityEngine;

/// <summary>
/// フィールドに置く電池アイテム
/// プレイヤーが触れると自動で拾得
/// </summary>
public class BatteryItem : MonoBehaviour
{
    [SerializeField] private float chargeAmount = 40f; // 回復量（%）

    private void OnTriggerEnter(Collider other)
    {
        // Playerタグのオブジェクトが触れたら
        if (!other.CompareTag("Player")) return;

        // 懐中電灯を探してチャージ
        var flashlight = other.GetComponentInChildren<FlashlightController>();
        if (flashlight == null) return;

        flashlight.ChargeBattery(chargeAmount);

        // アイテムを消す（後でパーティクル演出追加可能）
        Destroy(gameObject);
    }
}