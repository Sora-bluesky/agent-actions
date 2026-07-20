# Session-03 計画: R-06 新メニュー実装(NativeAOT IExplorerCommand)+ UC4 Codex 項目

## Context

ユーザー要望により、新コンテキストメニュー(「Copilot に質問」と同じトップレベル面)への露出(R-06)と、UC4(フォルダ → codex /goal)+ Codex メニュー項目を session-03 で実装する。実機調査で確定した唯一の非 MSIX 実例 = Notepad++ 方式(`HKLM\...\*\shell\<key>` に `ExplorerCommandHandler={CLSID}` + `CLSID\InProcServer32` に COM DLL)をテンプレとする。DLL は explorer.exe に in-proc ロードされるため(実例 2 件とも純ネイティブ)、C# 方針と両立する **.NET 8 NativeAOT + `[GeneratedComInterface]`/`[GeneratedComClass]` + `[UnmanagedCallersOnly]` エクスポート**で純ネイティブ DLL を生成する(`EnableComHosting` は CLR ホスト方式かつ self-contained 非対応のため不採用 — MS Learn で裏取り済み)。

- IExplorerCommand の正規 IID は `a08ce4d0-fa25-44ab-b57c-c7b1c323e0b9`
- 最大の未知数 = **第三者 DLL が 25H2 の新メニューに出るか**。段階検証 + C++ 対照実験(cjee21/IExplorerCommand-Examples のビルド済み DLL)で GO/NO-GO を判定し、NO-GO なら旧メニュー出荷維持 + R-06 を v0.2 に戻す(ADR 記録)

## 主要ファイル

- 新規 `src/AgentActions.Shell/`(NativeAOT COM DLL): ComInterop(IExplorerCommand / IShellItem / IShellItemArray / IClassFactory を vtable 順・全メソッド・PreserveSig で定義)、Commands(ReviewFileCommand / GoalFolderCommand — Invoke は同ディレクトリの Cli.exe を起動するだけの薄い実装)、Exports(DllGetClassObject / DllCanUnloadNow=S_FALSE)、SmokeTest console
- `src/AgentActions.Core/`: `ActionVerb.GoalFolder` + `GoalTemplate.Render`(純粋関数)+ `CommandBuilder.BuildGoalFolder`
- `src/AgentActions.Cli/Program.cs`: `goal` verb(%TEMP% に goal.md 書き出し → codex 起動)。PATH 解決を複数候補(codex.exe / codex.cmd)に一般化
- `scripts/install.ps1` / `uninstall.ps1`: `C:\Program Files\AgentActions\` へ DLL/Cli/ico をコピーして登録(explorer の DLL ロック対策)、CLSID 2 件 + `*\shell` / `Directory\shell` / `Directory\Background\shell`、**旧方式キーは置換**(ExplorerCommandHandler 付き verb は新旧両メニューに出るため二重表示回避。拡張子フィルタは Shell の GetState へ移動)、`-RestartExplorer`。`*` を含むパスは reg.exe / -LiteralPath(session-02 事故の再発防止)

## タスク(T-1〜T-8)

1. T-1: ADR-0002(方式決定の記録、一次情報 URL 引用)
2. T-2: Shell スケルトン + publish + SmokeTest(explorer 抜きで DllGetClassObject → GetTitle 検証)
3. T-3: 最小登録 → **検証 (a) 新メニュー表示の GO/NO-GO**(出なければ tasklist /m でロード有無 → C++ 対照 DLL → 撤退判断。NO-GO も成功条件として記録)
4. T-4: ReviewFileCommand 完成(GetState 拡張子フィルタ / ico / Invoke)→ 新メニュー UC1 E2E(プロセス証跡)
5. T-5: UC4 Core/Cli + テスト + codex 引数実挙動確認(`/goal` 初期入力 → 内容直渡し → 誘導文言の 3 段フォールバック)— T-2〜4 と並行可、撤退時も実施(旧メニュー静的 verb で出荷)
6. T-6: GoalFolderCommand + Directory/Background 登録 → UC4 E2E(codex.ico 表示込み)
7. T-7: uninstall 完全解除検証(session-02 持ち越し消化)+ notes-s03 / handoff-session-03 / release-plan 反映
8. T-8(ストレッチ): A-05/A-06 持ち越し分

タスクファイル: tasks/session-03-explorercommand-uc4.md(session-02 と同書式、クローズ契約に「(a) の GO/NO-GO が記録されていること」を含む)

## 検証

- SmokeTest(LoadLibrary → GetTitle)/ dumpbin /exports で 2 エクスポート確認
- 新メニュー表示・クリック → claude / codex 起動をプロセス証跡(CommandLine + 実行パス)で検証
- `dotnet test`(GoalTemplate / BuildGoalFolder の空白・日本語パス)
- uninstall → explorer 再起動 → メニュー消滅 + `reg query` 残骸ゼロ
- チェックポイントレビュー: 実装後に `/codex:adversarial-review`(プラグイン経由)

## リスク

- 新メニュー非表示(最大): C++ 対照実験で OS gating か実装問題かを峻別、撤退基準事前定義済み
- explorer クラッシュ: PreserveSig + try/catch + GetState で I/O 禁止 + Invoke 即 return
- DLL ロック: Program Files 固定 + explorer 再起動運用
- codex 引数仕様: 実挙動確認タスク + 3 段フォールバック
