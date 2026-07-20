# Session 02: 計画改訂の反映 + 基盤スケルトン(A-01/A-04 + R-01/R-04 + B-02 最小)

## 目的

ADR-0001 の決定を計画文書に反映し、レジストリ入口 → Dispatcher → claude 起動の E2E を UC1 で 1 本通す。このセッションの最重要成果は **「.md ファイル右クリック → Claude レビューが始まる」実機動作**。

## 前提(完了済みであること)

- [ ] ADR-0001 承認済み(2026-07-20 承認済み)
- [ ] Claude Code ネイティブ CLI がログイン済み(確認は `claude -p` の fail-fast で行う — `--version` では不可)
- [ ] .NET SDK / VS が session-01 の環境のまま利用可能

## タスク(順に実行)

### T-1: release-plan.md 改訂

承認済み計画([session-02-plan.md](../docs/session-02-plan.md))の骨子に従い改訂。旧 ID との対応を表内に残す。

- 成果物 1: 改訂済み docs/release-plan.md
- 検証: 全タスクに完了条件が付いている / 旧 B-04・C-01〜06 の行き先が明記されている

### T-2: CLAUDE.md 追記

handoff-session-01 の学び 4 点を「検証で確定した挙動」節として追加。用語節の「起動系」定義とトラック用語を反映。

- 成果物 2: 改訂済み CLAUDE.md(追加 10 行以内、簡潔さ維持)
- 検証: 4 点すべてが 1 行ずつで反映されている

### T-3: A-01 ソリューション構成

`src/AgentActions.Core`(class lib)+ `src/AgentActions.Cli`(exe)+ `src/AgentActions.Core.Tests`。

- 成果物 3: ビルドの通るソリューション
- 検証: `dotnet build` / `dotnet test` 成功

### T-4: A-04 Dispatcher 最小実装

`%1` パス → ActionRequest 正規化 → claude 起動コマンド組み立て(UC1 のみ)。

- 成果物 4: Dispatcher + ユニットテスト
- 検証: 空白・日本語・`#` を含むパスのテストケースが PASS

### T-5: R-01 + R-04 最小レジストリ登録

UC1 単体(`SystemFileAssociations` の `.md` / `.py` のみ)の install.ps1 / uninstall.ps1。HKCU のみ・管理者権限不要。

- 成果物 5: scripts/install.ps1, scripts/uninstall.ps1
- 検証: install → 右クリック(「その他のオプションを確認」内)に表示 / uninstall → 消滅 + `reg query` で残骸なし

### T-6: B-02 UC1 E2E(walking skeleton)

右クリック → Cli → Dispatcher → Windows Terminal で claude 起動 → レビュー開始。

- 成果物 6: E2E 動作の実録メモ(表示されたメニュー階層の記録含む)
- 検証: .md ファイルの実右クリックからレビューが始まる。新メニュー / 旧メニューどちらに出たかを必ず記録(R-05 の先行観察)。**新メニューに出ないのは仕様であり失敗ではない**

### T-7(ストレッチ、未達可): A-05 / A-06

Terminal ヘルパーの整理と未ログイン fail-fast 検知。未着手なら session-03 へ明示的に持ち越す。

## クローズ契約

1. 成果物 1〜6 がすべて存在する(T-7 は任意)
2. T-6 の E2E が実機で検証済み。未達なら「未検証」と明記し原因を記録
3. スコープ外(UC3/UC4、カスケードメニュー、AA トラック)に着手していない
4. docs/handoff-session-02.md に結果サマリ / session-03 への持ち越し / CLAUDE.md 反映提案を記載

## 引き継ぎ

session-03 候補: R-02/R-03(カスケード + フィルタ)+ B-01/B-03(UC4/UC3)。AA トラック着手は session-04 目安。
