using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// バッテリー残量をUIゲージで表示する
/// </summary>
public class BatteryUI : MonoBehaviour
{
    [Header("UI参照")]
    [SerializeField] private Slider          batterySlider;
    [SerializeField] private Image           fillImage;
    [SerializeField] private FlashlightController flashlight;

    [Header("色設定")]
    [SerializeField] private Color normalColor  = Color.green;
    [SerializeField] private Color lowColor     = Color.red;

    private void Start()
    {
        // Observerパターン：懐中電灯のイベントを購読
        flashlight.OnBatteryChanged += UpdateUI;
        flashlight.OnBatteryDead    += OnBatteryDead;

        UpdateUI(100f); // 初期表示
    }

    private void OnDestroy()
    {
        // メモリリーク防止：イベント購読解除
        flashlight.OnBatteryChanged -= UpdateUI;
        flashlight.OnBatteryDead    -= OnBatteryDead;
    }

    private void UpdateUI(float percent)
    {
        batterySlider.value = percent / 100f;
        fillImage.color     = flashlight.IsLow ? lowColor : normalColor;
    }

    private void OnBatteryDead()
    {
        // ゲージを赤く点滅させるなどの演出をここに追加可能
        fillImage.color = Color.red;
    }
}