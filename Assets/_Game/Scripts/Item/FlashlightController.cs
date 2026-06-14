using UnityEngine;
using System.Collections;

/// <summary>
/// 懐中電灯のON/OFF・バッテリー管理・点滅演出を担当
/// </summary>
public class FlashlightController : MonoBehaviour
{
    [Header("バッテリー設定")]
    [SerializeField] private float maxBattery      = 100f; // 最大バッテリー量
    [SerializeField] private float drainRate       = 2f;   // 消費速度（/秒）
    [SerializeField] private float lowBatteryThreshold = 20f; // 残量警告ライン

    [Header("点滅演出設定")]
    [SerializeField] private float flickerInterval = 0.1f; // 点滅間隔（秒）
    [SerializeField] private float fadeOutDuration = 2.0f; // フェードアウト時間

    // 外部参照
    public float BatteryPercent => _currentBattery / maxBattery * 100f;
    public bool  IsLow          => BatteryPercent <= lowBatteryThreshold;
    public bool  IsOn           => _isOn;

    // 内部状態
    private Light _light;
    private float _currentBattery;
    private bool  _isOn            = true;
    private bool  _isDead          = false; // バッテリー切れフラグ
    private float _defaultIntensity;

    // イベント（BatteryUIが購読する）
    public event System.Action<float> OnBatteryChanged;
    public event System.Action        OnBatteryDead;

    // ------------------------------
    // Unity ライフサイクル
    // ------------------------------

    private void Awake()
    {
        _light            = GetComponent<Light>();
        _currentBattery   = maxBattery;
        _defaultIntensity = _light.intensity;
    }

    private void Update()
    {
        if (_isDead) return;

        HandleInput();
        if (_isOn) DrainBattery();
    }

    // ------------------------------
    // 入力処理
    // ------------------------------

    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            Toggle();
        }
    }

    private void Toggle()
    {
        _isOn        = !_isOn;
        _light.enabled = _isOn;
    }

    // ------------------------------
    // バッテリー消費
    // ------------------------------

    private void DrainBattery()
    {
        _currentBattery -= drainRate * Time.deltaTime;
        _currentBattery  = Mathf.Max(_currentBattery, 0f);

        // UIに通知（Observerパターン）
        OnBatteryChanged?.Invoke(BatteryPercent);

        if (_currentBattery <= 0f)
        {
            StartCoroutine(BatteryDeadSequence());
        }
    }

    // ------------------------------
    // バッテリー回復（電池アイテムから呼ばれる）
    // ------------------------------

    public void ChargeBattery(float amount)
    {
        if (_isDead) return;
        _currentBattery = Mathf.Min(_currentBattery + amount, maxBattery);
        OnBatteryChanged?.Invoke(BatteryPercent);
    }

    // ------------------------------
    // 点滅→消灯のホラー演出（コルーチン）
    // ------------------------------

    private IEnumerator BatteryDeadSequence()
    {
        _isDead = true;
        OnBatteryDead?.Invoke();

        // 点滅フェーズ（2秒間）
        float elapsed = 0f;
        while (elapsed < fadeOutDuration)
        {
            // 点滅
            _light.enabled = !_light.enabled;
            yield return new WaitForSeconds(flickerInterval);
            elapsed += flickerInterval;

            // 徐々に暗くなる
            float progress    = elapsed / fadeOutDuration;
            _light.intensity  = Mathf.Lerp(_defaultIntensity, 0f, progress);
        }

        // 完全消灯
        _light.enabled   = false;
        _light.intensity = 0f;
    }
}