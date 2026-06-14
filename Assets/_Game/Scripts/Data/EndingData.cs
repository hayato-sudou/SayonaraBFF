using UnityEngine;

/// <summary>
/// エンディング1種類分のデータ定義
/// </summary>
[CreateAssetMenu(fileName = "EndingData", 
                 menuName = "SayonaraBFF/EndingData")]
public class EndingData : ScriptableObject
{
    [Header("エンディング情報")]
    public string endingTitle;      // 例：「さよなら、僕の親友」

    [TextArea(3, 6)]
    public string endingText;       // 画面に表示するテキスト

    [Header("演出")]
    public Color  backgroundColor;  // 背景色
    public float  textFadeInSpeed = 0.5f;
}