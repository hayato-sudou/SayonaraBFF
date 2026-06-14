using UnityEngine;

/// <summary>
/// 秘密基地エリアに入るとエンディングを発動する
/// </summary>
public class SecretBaseTrigger : MonoBehaviour
{
    private bool _triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (_triggered) return;
        if (!other.CompareTag("Player")) return;

        _triggered = true;
        Debug.Log("[SecretBaseTrigger] エンディング発動！");
        EndingManager.Instance?.TriggerEnding();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, transform.localScale);
    }
}