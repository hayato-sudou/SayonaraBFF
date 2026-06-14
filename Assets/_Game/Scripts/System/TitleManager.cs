using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

/// <summary>
/// タイトル画面の演出・ボタン処理を管理
/// </summary>
public class TitleManager : MonoBehaviour
{
    [Header("UI参照")]
    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private TextMeshProUGUI _subTitleText;
    [SerializeField] private CanvasGroup     _buttonGroup;
    [SerializeField] private Image           _background;

    [Header("アニメーション設定")]
    [SerializeField] private float _fadeInDuration  = 2.0f;
    [SerializeField] private float _titleFloatSpeed = 1.0f;
    [SerializeField] private float _titleFloatRange = 10.0f;

    private Vector3 _titleStartPos;
    private bool    _isReady = false;

    private void Start()
    {
        _titleStartPos = _titleText.rectTransform.anchoredPosition;

        // 最初は全部非表示
        SetAlpha(_titleText,    0f);
        SetAlpha(_subTitleText, 0f);
        _buttonGroup.alpha = 0f;

        StartCoroutine(TitleSequence());
    }

    private void Update()
    {
        if (!_isReady) return;

        // タイトルをゆっくり上下に揺らす
        float offsetY = Mathf.Sin(Time.time * _titleFloatSpeed) 
                        * _titleFloatRange;
        _titleText.rectTransform.anchoredPosition = 
            _titleStartPos + new Vector3(0f, offsetY, 0f);
    }

    // ------------------------------
    // タイトル演出シーケンス
    // ------------------------------

    private IEnumerator TitleSequence()
    {
        yield return new WaitForSeconds(0.5f);

        // タイトルフェードイン
        yield return StartCoroutine(
            FadeIn(_titleText, _fadeInDuration));

        yield return new WaitForSeconds(0.5f);

        // サブタイトルフェードイン
        yield return StartCoroutine(
            FadeIn(_subTitleText, _fadeInDuration * 0.7f));

        yield return new WaitForSeconds(0.5f);

        // ボタンフェードイン
        while (_buttonGroup.alpha < 1f)
        {
            _buttonGroup.alpha += Time.deltaTime / _fadeInDuration;
            yield return null;
        }

        _isReady = true;
    }

    private IEnumerator FadeIn(TextMeshProUGUI text, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            SetAlpha(text, elapsed / duration);
            yield return null;
        }
        SetAlpha(text, 1f);
    }

    private void SetAlpha(TextMeshProUGUI text, float alpha)
    {
        Color c = text.color;
        c.a = alpha;
        text.color = c;
    }

    // ------------------------------
    // ボタン処理
    // ------------------------------

    public void OnStartButton()
    {
        StartCoroutine(StartGame());
    }

    public void OnQuitButton()
    {
        Application.Quit();
        // エディタ上での確認用
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    private IEnumerator StartGame()
    {
        // フェードアウト
        float elapsed = 0f;
        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime;
            _buttonGroup.alpha = 1f - elapsed;
            yield return null;
        }

        // SampleScene（index:1）をロード
        SceneManager.LoadScene(1);
    }
}