# agent-actions

Windows App Actions フレームワーク上に Claude Code / Codex を Action Provider として登録し、「右クリック → エージェントが処理」を OS の正規機構で実現する OSS。

## このリポジトリの読み方

- 全体像・アーキテクチャ: `docs/implementation-plan.md`
- リリース計画とタスク一覧: `docs/release-plan.md`(タスク ID はここが正)
- セッションで実行するタスク: `tasks/session-XX-*.md` を指定されたものだけ実行する
- 設計判断の記録: `docs/adr/`(テンプレート: `docs/adr/template.md`)

## 環境の前提(重要)

- **Windows Native。WSL2 は使わない。使用を提案しない**
- 検証機: Windows 11 25H2 系(26H1 系は対象外)
- Provider Shim / Dispatcher は **C#**(Microsoft.AI.Actions のコード生成が C# 前提のため)。Rust 移植は v1.0.0 で評価する — 今は提案しない
- Claude Code / Codex はネイティブ Windows CLI を直接呼ぶ
- パスは Windows 形式(`C:\...`)で扱う

## 検証で確定した挙動(session-01 実測)

- Developer Mode 有効なら自己署名証明書は不要(`Add-AppxPackage -Register <bin>\AppxManifest.xml` の loose registration で足りる)
- actions.json / registration.json の変更反映 = 再登録(`-ForceUpdateFromAnyVersion`)+ Testing Playground 再起動が必須
- CLI のログイン確認は `claude --version` では不可。`claude -p` の fail-fast(約 5 秒 / exit 1)で判定する
- COM 系サンプルは bin に `Assets\registration.json` がコピーされないことがある(手動コピーで解決)

## 作業の原則

1. **完了条件(検証)を満たすまで完了を宣言しない**。検証できない場合は「未検証」と明記する
2. タスクファイルに書かれた番号付き成果物をすべて出すまでタスクを閉じない
3. 判断が必要な分岐(S-05、C-06 など)は必ず `docs/adr/` に ADR を書いてから先へ進む
4. App Actions フレームワークは実験段階。公式ドキュメントと実挙動が食い違ったら、**実挙動を正として記録**し、ドキュメントとの差分を ADR またはタスクログに残す
5. スコープ外の作業(リファクタ、別機能の先行実装)を勝手に始めない。気づきは `docs/notes.md` に追記して提案に留める

## 技術リファレンス(一次情報)

- App Actions 概要: https://learn.microsoft.com/en-us/windows/ai/app-actions/
- Get started(winget configure 含む): https://learn.microsoft.com/en-us/windows/ai/app-actions/actions-get-started
- actions.json スキーマ: https://learn.microsoft.com/en-us/windows/ai/app-actions/actions-json
- 公式サンプル: https://github.com/microsoft/App-Actions-On-Windows-Samples
- マニフェスト要点: uap3:AppExtension の Name は `com.microsoft.windows.ai.actions`。COM 起動は com2:Extension の CLSID と actions.json の invocation.clsid を一致させる

## 用語

- **entity**: App Actions の入出力型(File / Folder / Text / Photo / Document)
- **起動系**: エージェントをターミナルで起動して終わり。結果は返さない。v0.1.0 の入口はレジストリ右クリック(将来 App Actions URI が併走)
- **返却系(COM)**: ヘッドレス実行し、結果を Text entity でホスト面へ返す
- **出荷トラック / 並行トラック(AA)**: v0.1.0 のレジストリ入口 / App Actions 側(検証面は Testing Playground 限定)。`docs/release-plan.md` 参照
- **UC1〜UC5**: `docs/release-plan.md` のユースケース番号
