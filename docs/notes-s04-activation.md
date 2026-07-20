# S-04: URI / COM 両アクティベーション方式の発火確認(成果物4)

- 実施日: 2026-07-20 / いずれも Testing Playground から実行して確認

## 結果サマリ

| 方式 | サンプル | 発火 | 結果返却 | 観察 |
|---|---|---|---|---|
| URI | DisplayMessageApp(`DisplayMessageWithAllowedAppInvokersField`) | ✅ Success | なし(定義どおり) | プロトコル起動でプロバイダアプリのプロセスが新規起動(発火時刻とプロセス StartTime が一致) |
| COM | MyMessagingApp(`SendMessage`) | ✅ Success | ✅ **Text entity「You have 1 messages.」がホスト面(Playground)に表示** | ExeServer(WinUI アプリ)が起動し、COM 経由で action メソッドが実行され出力が返った |

**Phase 2(返却系)の技術的根幹 — COM 経由で出力 entity がホストに返る — は現行ビルドで動作する。**

## 方式別の挙動差分

- **URI**: fire-and-forget。プロバイダアプリが前面起動する(ユーザーの視界にアプリが出る)。出力 entity は定義できない
- **COM**: ExeServer が起動して処理し、出力 entity がホスト UI に表示される。サンプル実装では COM サーバ = WinUI アプリ本体のため、実行時にアプリウィンドウも起動した(ヘッドレスにしたい場合はウィンドウ非表示の設計が必要 — 本プロジェクトの Dispatcher 設計に影響)
- 実行〜結果表示まで数秒程度(サンプルの処理は軽量)

## 詰まった点と解決(公式サンプルの落とし穴)

1. **MyMessagingApp のビルド出力に `Assets\registration.json` がコピーされない**(csproj の Content 設定不備)。loose registration 後、Playground の登録タブで「登録ファイルを検出できません: パブリック フォルダーを検出できません」エラーになり、カタログにも出ない
   - 解決: ソースの `Assets\` を bin へ手動コピー → `Add-AppxPackage -Register ... -ForceUpdateFromAnyVersion` で再登録
2. **登録変更の反映には Playground の再起動が必要**(プロセス kill → 再起動。表示キャッシュが古いまま残る)
3. DisplayMessageApp(URI)は Actions.json が正しくコピーされる — サンプル間で csproj の品質差がある

## 未検証

- [ ] COM のストリーミング返却(StreamingText)— experimental サンプルに実例あり、Phase 2 で検証
- [ ] ヘッドレス実行時のタイムアウト・キャンセル(ホスト側 API からの制御)
