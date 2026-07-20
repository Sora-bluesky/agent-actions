# Session 01 引き継ぎ(2026-07-20)

## 各タスクの結果サマリ

- **S-01** ✅: 公式 winget configure で VS Community 2022 + 3 ワークロード導入、vswhere `-requires` で検証済み。ログ: [s01-winget-configure-log.md](s01-winget-configure-log.md)
- **S-02** ✅: DisplayMessageApp をビルド → loose registration(証明書不要)→ Playground で登録・カタログ発見を確認。**右クリック面には全条件で露出せず**(File 入力 action 追加・explorer 再起動後も)。詳細: [notes-s02-build-sideload.md](notes-s02-build-sideload.md)
- **S-03** 🔶: Playground の entity 種別・スキーマ v1/v2/v3 実例・Text entity 受け渡しを記録。**File entity 実データは未検証**(ファイルピッカー = PickerHost が計算機操作の許可対象にできず手動 1 操作が必要)。[notes-entities.md](notes-entities.md)
- **S-04** ✅: URI 発火 Success + **COM 発火 Success・Text entity「You have 1 messages.」のホスト面返却を確認**(返却系の根幹は動く)。[notes-s04-activation.md](notes-s04-activation.md)
- **S-05** ✅: **判断 B → ユーザー承認済み**。採用: 選択肢 2(v0.1.0 の入口はレジストリ右クリック、App Actions は並行トラック維持)。[adr/0001-go-nogo-app-actions.md](adr/0001-go-nogo-app-actions.md)
- **S-06** 🔶: Codex exec は成功(37 秒 / exit 0 / stdout 回収可)。**Claude Code は CLI の OAuth 期限切れで失敗**(fail-fast 5 秒 / exit 1 — 未ログイン時挙動の実測として記録)。`claude login` 後に再検証が必要。[notes-headless.md](notes-headless.md)

## 次セッション(session-02)へ持ち越す注意点

1. **v0.1.0 の再スコープ**(ADR-0001 の影響): release-plan の UC1/UC4 入口をレジストリ方式に読み替える改訂が必要。App Actions provider 登録は並行トラックとして計画に残す
2. **Claude Code ヘッドレス再検証**: ユーザーの `claude login` 後に `claude -p` の成功時挙動(所要時間・stdout 形式・タイムアウト・キャンセル)を計測して notes-headless.md を完成させる
3. **File entity 実データ検証**: Playground の「エンティティの追加」→ ファイル選択だけ手動操作が必要。選択後は `Samples.UriActions.DisplayFilePath`(サイドロード済み)で `${TargetFile.Path}` 展開を確認できる
4. サイドロード済み検証環境: DisplayMessageApp(File 入力 action 改変版)/ MyMessagingApp / Testing Playground が登録済み。クローン: `C:\Users\sorab\Documents\Projects\oss\App-Actions-On-Windows-Samples`
5. `samples/agent-launchers/cs`(公式のエージェント起動サンプル、ODR CLI・`com.microsoft.windows.ai.appAgent` 拡張)は本プロジェクトの直接の先行例。session-02 で精読推奨

## CLAUDE.md へ反映すべき環境固有の学び(提案)

- Developer Mode 有効なら自己署名証明書不要(`Add-AppxPackage -Register <bin>\AppxManifest.xml` の loose registration で足りる)
- Actions.json / registration.json 変更の反映 = 再登録(`-ForceUpdateFromAnyVersion`)+ **Testing Playground 再起動**が必須
- `claude --version` はログイン状態の確認にならない(認証チェックは `claude -p` の fail-fast で行う)
- COM サンプル系は bin に `Assets\registration.json` がコピーされないことがある(手動コピーで解決)
