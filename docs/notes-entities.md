# S-03: entity 受け渡しの観察メモ(成果物3 — 一部未検証)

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
- File: `${TargetFile.Path}`(自作テスト action で定義。**実行は未検証** — ピッカー手動操作が必要)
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

## 未検証(次セッションまたは手動確認)

- [ ] File entity の実データ(Path がどう渡るか)— ピッカー 1 操作で検証可能
- [ ] Photo / Document / リモート ファイル / 表 / 連絡先 の実データ形式
- [ ] COM 経由での entity 受け渡し(IActionProvider 側での受信ログ)
