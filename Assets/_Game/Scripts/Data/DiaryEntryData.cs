using UnityEngine;

/// <summary>
/// 絵日記1枚分のデータ定義（ScriptableObject）
/// Inspectorから内容を編集できる
/// </summary>
[CreateAssetMenu(fileName = "DiaryEntry", menuName = "SayonaraBFF/DiaryEntry")]
public class DiaryEntryData : ScriptableObject
{
    [Header("基本情報")]
    public int    id;           // 絵日記のID（1〜10）
    public string title;        // タイトル（例：「7月24日」）

    [Header("本文")]
    [TextArea(4, 8)]
    public string bodyText;     // 絵日記の本文

    [Header("演出")]
    public float  displayDuration = 5f; // 表示時間（秒）
    public bool   isKeyDiary;           // 謎解きの重要ページかどうか
}