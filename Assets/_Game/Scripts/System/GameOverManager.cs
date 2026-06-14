using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance { get; private set; }

    [Header("UI参照")]
    [SerializeField] private GameObject      _gameOverPanel;
    [SerializeField] private TextMeshProUGUI _gameOverText;
    [SerializeField] private CanvasGroup     _canvasGroup;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        // null チェック付きで非表示
        if (_gameOverPanel != null)
            _gameOverPanel.SetActive(false);
        else
            Debug.LogError("[GameOverManager] GameOverPanelが未設定です！");
    }

    public void TriggerGameOver()
    {
        Debug.Log("[GameOverManager] ゲームオーバー発動！");
        StartCoroutine(GameOverSequence());
    }

    private IEnumerator GameOverSequence()
    {
        if (_gameOverPanel == null)
        {
            Debug.LogError("[GameOverManager] Panelがnullです");
            yield break;
        }

        _gameOverPanel.SetActive(true);
        _canvasGroup.alpha = 0f;

        // フェードイン
        while (_canvasGroup.alpha < 1f)
        {
            _canvasGroup.alpha += Time.deltaTime * 0.5f;
            yield return null;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;

        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}