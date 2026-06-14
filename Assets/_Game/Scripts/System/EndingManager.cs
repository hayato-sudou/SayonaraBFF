using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

/// <summary>
/// エンディング条件を判定して適切なエンドを表示する
/// </summary>
public class EndingManager : MonoBehaviour
{
    public static EndingManager Instance { get; private set; }

    [Header("エンディングデータ")]
    [SerializeField] private EndingData _trueEnding;    // 和解エンド
    [SerializeField] private EndingData _badEnding;     // バッドエンド
    [SerializeField] private EndingData _noTruthEnding; // 真実未到達エンド

    [Header("UI参照")]
    [SerializeField] private GameObject  _endingPanel;
    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private TextMeshProUGUI _endingText;
    [SerializeField] private Image       _backgroundImage;
    [SerializeField] private CanvasGroup _canvasGroup;

    [Header("エンディング発動条件")]
    [SerializeField] private int _totalKeyDiaries = 5; // 重要日記の総数

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        _endingPanel.SetActive(false);
    }

    /// <summary>
    /// 秘密基地に到達したときに呼ばれる（トリガーから呼び出し）
    /// </summary>
    public void TriggerEnding()
    {
        var ending = JudgeEnding();
        StartCoroutine(PlayEnding(ending));
    }

    /// <summary>
    /// 収集状況からエンディングを判定
    /// </summary>
    private EndingData JudgeEnding()
    {
        if (DiaryManager.Instance == null) 
            return _noTruthEnding;

        int collected = DiaryManager.Instance.CollectedCount;
        bool hasAllKey = DiaryManager.Instance.HasAllKeyDiaries();

        Debug.Log($"[EndingManager] 収集数:{collected} 重要日記ALL:{hasAllKey}");

        // 判定ロジック
        if (collected == 0)
            return _noTruthEnding;   // 1枚も集めていない
        else if (hasAllKey)
            return _trueEnding;      // 重要日記を全部集めた
        else
            return _badEnding;       // 途中まで集めた
    }

    private IEnumerator PlayEnding(EndingData ending)
    {
        _endingPanel.SetActive(true);
        _canvasGroup.alpha = 0f;

        // 背景色を設定
        _backgroundImage.color = ending.backgroundColor;

        // テキストを設定
        _titleText.text  = ending.endingTitle;
        _endingText.text = ending.endingText;

        // カーソル解放
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;

        // フェードイン
        while (_canvasGroup.alpha < 1f)
        {
            _canvasGroup.alpha += Time.deltaTime * ending.textFadeInSpeed;
            yield return null;
        }

        // 10秒後にタイトルへ（後でタイトルシーンに変更）
        yield return new WaitForSeconds(10f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}