# S-02: 公式サンプルのビルドとサイドロード実録(成果物2)

- 実施日: 2026-07-20 / 検証機: ThinkStation P2(Windows 11 Pro 25H2 / build 26200.8875)
- 対象: microsoft/App-Actions-On-Windows-Samples(クローン先: `C:\Users\sorab\Documents\Projects\oss\App-Actions-On-Windows-Samples`)

## サンプル構成の事前調査(重要な発見)

| サンプル | 方式 | 入力 entity | 備考 |
|---|---|---|---|
| uri/cs/DisplayMessageApp | URI(v1 スキーマ) | Text のみ | action 2 種(allowedAppInvokers 無し / Playground 限定) |
| com/cs/MyMessagingApp | COM(v1 スキーマ) | Text のみ | allowedAppInvokers は Playground 限定 |
| experimental/ExperimentalProviderApp | COM(v3 スキーマ) | Table / Contact / Uri / Text / Text[] | StreamingText 出力の実例あり |
| agent-launchers/cs/SampleAgentLauncher | URI(v3 スキーマ) | Text(agentName / prompt) | **エージェント起動の公式先行例**。ODR CLI による動的登録、`com.microsoft.windows.ai.appAgent` 拡張 |

**公式サンプルには File / Folder / Photo / Document を入力に取る action が 1 つも無い**(1st-party の OneDrive provider は Document 入力 + `where` 句を実装済み — Playground の登録タブで確認)。

## ビルド実録

```
"C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" `
  DisplayMessageApp.sln /restore /p:Configuration=Debug /p:Platform=x64
```

- 結果: 成功(restore 28 秒 + ビルド)。警告 1 件のみ(NETSDK1198 publish profile 不在 — 無害)
- 生成物: `bin\x64\Debug\net8.0-windows10.0.26100.0\` に AppxManifest.xml + exe + Assets\Actions.json

## サイドロード実録

タスク上は「自己署名でサイドロード」だったが、**Developer Mode 有効なら証明書不要の loose registration で足りる**(実挙動を正として記録):

```powershell
Add-AppxPackage -Register <bin>\AppxManifest.xml
# 再登録(Actions.json 変更後)は -ForceUpdateFromAnyVersion 付きで同コマンド
```

- 結果: `DisplayMessageApp_1.0.0.0_x64__s9y1p3hwd5qda` として登録成功

## App Actions Testing Playground

- 未導入だったため導入: `winget install --id 9PLSWV2GR8B4 --source msstore`(表示名「アプリ アクション テスト プレイグラウンド」)
- 登録タブのプロバイダ一覧に "Actions for the DisplayMessageApp" が出現 = 登録機構は機能
- 既存 1st-party プロバイダ: OneDrive ActionsServer / Microsoft Teams / Photos / Paint / DescribeImage / M365 Copilot Agents / Office ActionsServer / Web App Action Host App

## 発見可能性(allowedAppInvokers)の実挙動

- `allowedAppInvokers` 省略の action → カタログに**出ない**(ドキュメント記述どおり)
- Playground 限定指定の action → カタログに出る
- `["*"]` 指定の action → カタログに出る
- **Actions.json 変更の反映には再登録 + Playground 再起動が必要**(再登録だけでは Playground の表示が古いまま)

## URI 発火確認(S-04 前倒し分)

- Playground から `DisplayMessageWithAllowedAppInvokersField` を実行 → **結果: Success**、DisplayMessageApp プロセスが発火時刻に起動(URI activation 動作確認)
- 出力 entity なし(定義どおり)

## Explorer 右クリック露出の検証(本セッションの核心)

`Samples.UriActions.DisplayFilePath`(File 入力、allowedAppInvokers "*"、URI 起動)を Actions.json に追加して再登録した上で検証:

| 条件 | 結果 |
|---|---|
| 素のサンプル(Text 入力のみ)/ デスクトップ右クリック(.md) | App Actions 項目**なし** |
| File 入力 action 追加後 / デスクトップ右クリック(.md) | **なし** |
| File 入力 action 追加後 / Explorer ウィンドウ内右クリック(.md) | **なし** |
| explorer.exe 再起動後 / デスクトップ右クリック(.md) | **なし** |
| 1st-party(OneDrive の Document action 等) | 右クリックには**出ていない** |

観察されたメニュー項目: 開く / プログラムから開く / My Phone に送信 / 共有 / 圧縮 / パスのコピー / プロパティ / Copilot に質問 / ESET / エディタ類 — いずれも従来型拡張。

**結論(S-05 への入力)**: 現行 25H2(26200.8875)では、third-party App Actions provider は Explorer 右クリック面に露出しない。登録・カタログ発見・URI 発火は完全に動作しており、gating は「呼び出し面」側にある。

## 未検証(できたことにしない)

- Playground での File entity 実行(ファイルピッカーが PickerHost 別プロセスで、計算機操作の許可制約により自動化不可。手動 1 操作で検証可能)
- ~~COM アクティベーションの発火~~ → S-04 で検証済み([notes-s04-activation.md](notes-s04-activation.md))
- DisplayMessageApp ウィンドウ上の message 表示確認(マルチモニタ環境でウィンドウ位置が特定できず。URI 発火自体はプロセス起動時刻で確認済み)
- 「設定 > アプリ > アクション」ページの状態(設定ウィンドウの表示位置問題で未確認)
