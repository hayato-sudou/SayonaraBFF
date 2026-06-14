================================================================
プロジェクト引き継ぎメモ
『さよなら、僕の親友』
================================================================

## ゲーム概要
- ジャンル: 3D一人称視点（FPS）短編ホラー（30分〜1時間）
- 舞台: 夏の終わりの夕暮れが続く日本の寂れた離島
- ストーリー: 15年前に喧嘩別れした親友（怨霊）が島で待っている
  絵日記の切れ端を集めて真実を知り「ごめんね」で成仏させる
- 開発環境: Unity 6.3 LTS / C# / URP / VS Code

## 完成済み機能
✅ 環境構築（Unity 6.3 LTS + Visual Studio）
✅ プロジェクト作成（URP・フォルダ構成）
✅ FPSプレイヤー移動・視点操作（WASD+マウス・Shiftで走り）
✅ 懐中電灯＆バッテリー管理（Fキー・点滅演出・電池アイテム）
✅ 夕暮れの離島シーン・ライティング（Skybox・Fog・URP）
✅ 絵日記収集システム（Eキー・ポップアップ・ScriptableObject）
✅ 怪異（親友の怨霊）AI（追跡型・不可視・ゲームオーバー）
✅ マルチエンディング（和解・バッド・真実未到達の3種）
✅ タイトル画面・シーン遷移（フェードイン・ボタン演出）

## 残りタスク（優先順）
⬜ 太陽の白飛び修正（Directional Light Intensity を0.8に）
⬜ マゼンタオブジェクト修正（DiaryItem_01・SecretBaseGoalのマテリアル）
⬜ Ghost > Sphere（テスト用）を削除
⬜ 絵日記を8枚全部配置・ScriptableObject内容入力
⬜ SampleSceneのEventSystem Missing Script修正
⬜ サウンド実装（BGM・SE・足音）
⬜ ゲーム全体のパラメータ調整・バランス調整

## 現在の問題点
- 太陽（Directional Light）が白飛びしている
- DiaryItem_01・SecretBaseGoalがマゼンタ（マテリアル外れ）
- Ghost > Sphere（テスト用球体）が残っている
- SampleScene の EventSystem に Missing Script 警告あり
- DontDestroyOnLoad が残っている（DiaryManagerが原因）

## シーン構成
- TitleScene: タイトル画面（index:0）
- SampleScene: ゲーム本編（index:1）

## 主要スクリプト一覧
Scripts/Player/
  - PlayerController.cs    // 移動・視点・Fキー懐中電灯
Scripts/Item/
  - FlashlightController.cs // 懐中電灯・バッテリー管理
  - BatteryItem.cs          // 電池アイテム
  - DiaryItem.cs            // 絵日記アイテム
Scripts/UI/
  - BatteryUI.cs            // バッテリーゲージUI
  - DiaryPopupUI.cs         // 絵日記ポップアップ
Scripts/Horror/
  - GhostAI.cs              // 怪異追跡AI
  - GhostEffectController.cs // 怪異接近演出
Scripts/System/
  - DiaryManager.cs         // 絵日記収集管理（シングルトン）
  - GameOverManager.cs      // ゲームオーバー管理
  - EndingManager.cs        // エンディング判定・表示
  - SecretBaseTrigger.cs    // 秘密基地到達トリガー
  - TitleManager.cs         // タイトル画面管理
Scripts/Data/
  - DiaryEntryData.cs       // 絵日記ScriptableObject定義
  - EndingData.cs           // エンディングScriptableObject定義

## フォルダ構成
Assets/
├── _Game/
│   ├── Scripts/（Player/Item/UI/Horror/System/Data）
│   ├── Scenes/（TitleScene）
│   ├── Prefabs/
│   ├── ScriptableObjects/（DiaryEntry×1・TrueEnding・BadEnding・NoTruthEnding）
│   ├── Materials/（Ground・SkyboxSunset・NotoSansJP関連）
│   ├── Textures/
│   ├── Audio/
│   └── Animations/
├── Scenes/（SampleScene）
├── TextMesh Pro/
└── ThirdParty/

## 次回の会話で最初に伝えること
「『さよなら、僕の親友』の続きです。
上記の引き継ぎメモを読んで現状を把握してください。
今日は残りタスクの修正から始めます。」
================================================================