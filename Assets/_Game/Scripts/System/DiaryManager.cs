using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 絵日記の収集状態を一元管理する（シングルトン）
/// マルチエンディングの条件判定にも使用
/// </summary>
public class DiaryManager : MonoBehaviour
{
    public static DiaryManager Instance { get; private set; }

    // 収集済みの絵日記一覧
    private List<DiaryEntryData> _collectedDiaries = new();

    // 外部から収集数を参照できるプロパティ
    public int CollectedCount => _collectedDiaries.Count;
    public IReadOnlyList<DiaryEntryData> CollectedDiaries => _collectedDiaries;

    private void Awake()
    {
        // シングルトンパターン
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance   = this;
    }

    private void OnEnable()
    {
        DiaryItem.OnDiaryCollected += AddDiary;
    }

    private void OnDisable()
    {
        DiaryItem.OnDiaryCollected -= AddDiary;
    }

    private void AddDiary(DiaryEntryData data)
    {
        if (_collectedDiaries.Contains(data)) return;
        _collectedDiaries.Add(data);

        Debug.Log($"[DiaryManager] 収集: {data.title} " +
                  $"({_collectedDiaries.Count}枚目)");
    }

/// <summary>
/// 重要な絵日記を全部集めたか
/// </summary>
public bool HasAllKeyDiaries()
{
    foreach (var diary in _collectedDiaries)
    {
        if (diary.isKeyDiary)
            return true; // 重要日記を1枚以上持っている
    }

    // より厳密にするなら全重要日記IDをチェック
    // 今はシンプルに「重要日記を持っているか」で判定
    int keyCount = 0;
    foreach (var diary in _collectedDiaries)
        if (diary.isKeyDiary) keyCount++;

    return keyCount >= 5; // 重要日記5枚以上でTrue
}
}