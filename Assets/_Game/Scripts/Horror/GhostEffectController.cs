using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections;

/// <summary>
/// 怪異の接近に応じた画面演出（ビネットのみ・シンプル版）
/// </summary>
public class GhostEffectController : MonoBehaviour
{
    [Header("ポストプロセス参照")]
    [SerializeField] private Volume _globalVolume;

    private Vignette _vignette;
    private float    _targetIntensity = 0.35f;

    private void Start()
    {
        if (_globalVolume == null)
            _globalVolume = FindFirstObjectByType<Volume>();

        // profileのコピーを作成（元データを保護）
        _globalVolume.profile = Instantiate(_globalVolume.profile);

        _globalVolume.profile.TryGet(out _vignette);

        // 初期値を明示的にリセット
        if (_vignette != null)
            _vignette.intensity.value = 0.35f;

        GhostAI.OnDistanceChanged += UpdateEffects;
        GhostAI.OnPlayerCaught    += OnCaught;
    }

    private void OnDestroy()
    {
        GhostAI.OnDistanceChanged -= UpdateEffects;
        GhostAI.OnPlayerCaught    -= OnCaught;
    }

    private void Update()
    {
        if (_vignette == null) return;

        _vignette.intensity.value = Mathf.Lerp(
            _vignette.intensity.value,
            _targetIntensity,
            Time.deltaTime * 2f
        );
    }

    private void UpdateEffects(float proximity)
    {
        // 近いほどビネットを強く（0.35〜0.7）
        _targetIntensity = Mathf.Lerp(0.35f, 0.7f, proximity);
    }

    private void OnCaught()
    {
        StartCoroutine(CaughtSequence());
    }

    private IEnumerator CaughtSequence()
    {
        // ビネットを最大に
        _targetIntensity = 1.0f;
        yield return new WaitForSeconds(0.5f);
        GameOverManager.Instance?.TriggerGameOver();
    }
}