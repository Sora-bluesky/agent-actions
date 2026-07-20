# S-03: entity 受け渡しの観察メモ(成果物3)

- 実施日: 2026-07-20 / Testing Playground + サンプル action 定義の実地観察

## Playground が生成できる entity 種別(実機 UI)

「エンティティの追加」ダイアログの種別ドロップダウン(日本語 UI 表記):

1. テキスト(自由入力 + 「マークダウン」チェックボックス)
2. 写真
3. ファイル(ファイルピッカーで実ファイルを指定)
4. ドキュメント
5. リモート ファイル ← ドキュメント未記載の種別。今後の調査対象
6. 表
7. 連絡先

Folder が UI に無い点に注意(actions.json スキーマ上は存在)。

## URI テンプレートの変数展開(定義ファイルからの観察)

- Text: `${Message.Text}` / `${Message.ShortText}`(Playground の入力組み合わせ表示で ShortText 使用を確認)
- **File: `${TargetFile.Path}` の実行を検証済み**(2026-07-20)。実測: `Claudeへの指示.md`(デスクトップ)を File entity として渡すと、プロトコル起動されたプロセスのコマンドラインは

  ```
  display-message-app://displayMessage?message=C%3A%5CUsers%5Csorab%5CDesktop%5CClaude%E3%81%B8%E3%81%AE%E6%8C%87%E7%A4%BA.md
  ```

  つまり **Path = Win32 フルパス、URI 埋め込み時に UTF-8 パーセントエンコード**される(日本語ファイル名・`\` も安全に通る)。受信側(Dispatcher)はデコード必須
- v3 スキーマの例(agent-launchers): `sampleagentlauncher://processAgentPrompt?agentName=${agentName}&prompt=${prompt}`(`.Text` サフィックスなしの書式)

## スキーマバージョンの併存(実例)

| version | 実例 | 特記 |
|---|---|---|
| 1 | DisplayMessageApp / MyMessagingApp | `instantiationDescription` 使用 |
| 2 | OneDrive ActionsServer(登録タブで観察) | `displaysUI` / `disclaimer: "UsesAI"` / `isAvailable` / `where` 句(StorageProviderId・Size・Extension 条件)/ StreamingText 出力 |
| 3 | experimental / agent-launchers | `usesGenerativeAI` / `allowedAppInvokers` / Table・Contact・Uri・Text[] 入力 |

- v1 の Actions.json に v3 由来のフィールド(`allowedAppInvokers`)とプレーン文字列 description を追記しても登録は通る(DisplayFilePath で確認)

## Text entity の受け渡し(検証済み)

- Playground の「サンプル テキスト エンティティ」→ URI action 実行 → Success、プロバイダアプリがプロトコル起動される
- 出力 entity 未定義の action は「アクションから出力が返されませんでした」と表示

## File entity 検証時の運用メモ

- Playground で追加した entity は**ウィンドウ(インスタンス)ローカル**に保持される。別ウィンドウで action を実行しても entity は見えない — 追加と実行は同一ウィンドウで行うこと
- URI 発火の実データ確認は、受信アプリの UI より `Get-CimInstance Win32_Process` の CommandLine を見るのが確実

## 未検証(次セッション以降)

- [ ] Photo / Document / リモート ファイル / 表 / 連絡先 の実データ形式
- [ ] COM 経由での entity 受け渡し(IActionProvider 側での受信ログ。COM 発火自体は S-04 で確認済み)
