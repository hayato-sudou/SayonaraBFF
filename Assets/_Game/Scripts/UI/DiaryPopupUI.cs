using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// 絵日記を拾ったとき画面中央にポップアップ表示
/// </summary>
public class DiaryPopupUI : MonoBehaviour
{
    [Header("ポップアップUI")]
    [SerializeField] private GameObject _popupPanel;    // パネル全体
    [SerializeField] private TextMeshProUGUI _titleText;  // タイトル
    [SerializeField] private TextMeshProUGUI _bodyText;   // 本文
    [SerializeField] private TextMeshProUGUI _promptText; // 「Eキーで拾う」表示

    [Header("フェード設定")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private float _fadeSpeed = 2.0f;

    private void OnEnable()
    {
        DiaryItem.OnDiaryCollected += ShowPopup;
        DiaryItem.OnRangeChanged   += ShowPrompt;
    }

    private void OnDisable()
    {
        DiaryItem.OnDiaryCollected -= ShowPopup;
        DiaryItem.OnRangeChanged   -= ShowPrompt;
    }

    private void Start()
    {
        _popupPanel.SetActive(false);
        _promptText.gameObject.SetActive(false);
    }

    // 「Eキーで拾う」プロンプト表示
    private void ShowPrompt(bool show)
    {
        _promptText.gameObject.SetActive(show);
    }

    // ポップアップ表示
    private void ShowPopup(DiaryEntryData data)
    {
        StopAllCoroutines();
        StartCoroutine(PopupCoroutine(data));
    }

    private IEnumerator PopupCoroutine(DiaryEntryData data)
    {
        // 内容をセット
        _titleText.text = data.title;
        _bodyText.text  = data.bodyText;
        _popupPanel.SetActive(true);

        // フェードイン
        _canvasGroup.alpha = 0f;
        while (_canvasGroup.alpha < 1f)
        {
            _canvasGroup.alpha += Time.deltaTime * _fadeSpeed;
            yield return null;
        }

        // 表示キープ
        yield return new WaitForSeconds(data.displayDuration);

        // フェードアウト
        while (_canvasGroup.alpha > 0f)
        {
            _canvasGroup.alpha -= Time.deltaTime * _fadeSpeed;
            yield return null;
        }

        _popupPanel.SetActive(false);
    }
}