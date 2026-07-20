# Session 03: R-06 新メニュー露出(NativeAOT IExplorerCommand)+ UC4(B-01)

## 目的

最重要成果は 2 点: (1) **第三者 COM DLL が 25H2 の新メニューに出るかの GO/NO-GO 判定**(NO-GO も成功 — 記録が成果)(2) **UC4 E2E**(フォルダ右クリック → codex /goal セッション開始)。詳細設計は [docs/session-03-plan.md](../docs/session-03-plan.md) が正。

## 前提(完了済みであること)

- [ ] 管理者権限(HKLM 登録・Program Files 配置で UAC 承認が可能)
- [ ] codex CLI がログイン済み(`codex exec` 小タスクで確認 — `--version` では不可)
- [ ] session-02 の HKLM 登録(SystemFileAssociations 静的 verb)が残っている(T-4 で置換する)

## タスク(順に実行)

### T-1: ADR-0002(実装方式の決定記録)

- 成果物 1: docs/adr/0002-explorercommand-nativeaot.md(NativeAOT + GeneratedComInterface 採択、EnableComHosting 不採用根拠、C++ フォールバック条件、IID 訂正)
- 検証: 一次情報 URL が引用されている

### T-2: AgentActions.Shell スケルトン + SmokeTest

- 成果物 2: src/AgentActions.Shell/(NativeAOT COM DLL)+ SmokeTest console
- 検証: `dotnet publish -r win-x64` 成功、エクスポートに DllGetClassObject / DllCanUnloadNow、SmokeTest で GetTitle 文字列取得

### T-3: 最小登録 → 検証 (a) GO/NO-GO ★最大の未知数

- 成果物 3: install.ps1 拡張(Program Files 配置 + CLSID + `*\shell` 登録 + -RestartExplorer)+ GO/NO-GO 判定記録
- 検証: 新メニューにタイトル表示(GO)、または切り分け(tasklist /m → C++ 対照 DLL)と撤退判断の記録(NO-GO)。**NO-GO 時は T-4/T-6 の Shell 系を中止し、T-5 を旧メニュー静的 verb で出荷**

### T-4: ReviewFileCommand 完成 → 新メニュー UC1 E2E

- 成果物 4: GetState 拡張子フィルタ / GetIcon(claude.ico)/ Invoke → Cli。旧方式キー(SystemFileAssociations)は置換削除
- 検証: 新メニュー UC1 E2E(プロセス証跡)+ .exe で非表示 + 旧メニュー二重表示なし

### T-5: UC4 Core/Cli(Shell と独立、撤退時も実施)

- 成果物 5: ActionVerb.GoalFolder + GoalTemplate + BuildGoalFolder + goal verb(Cli)+ テスト + codex 引数実挙動記録
- 検証: `dotnet test` PASS + `AgentActions.Cli.exe goal <folder>` で codex セッション開始(3 段フォールバック: /goal 初期入力 → 内容直渡し → 誘導文言)

### T-6: GoalFolderCommand + Directory 登録 → UC4 E2E

- 成果物 6: Directory\shell + Directory\Background\shell 登録(codex.ico)
- 検証: フォルダ右クリック(通常・背景)→ goal.md 反映の codex セッション開始

### T-7: uninstall 完全解除 + ドキュメント

- 成果物 7: uninstall.ps1 完全版 + notes-s03-explorercommand.md + handoff-session-03.md + release-plan 反映
- 検証: uninstall → explorer 再起動後メニュー消滅 + `reg query` 残骸ゼロ

### T-8(ストレッチ、未達可): A-05 / A-06 持ち越し分

## クローズ契約

1. 成果物 1〜7 が存在する(T-8 は任意)
2. **検証 (a) の GO/NO-GO が必ず記録されている**(NO-GO も成功条件)
3. スコープ外(R-02 カスケード・UC3・AA トラック)に着手していない
4. handoff-session-03.md に結果サマリ / session-04 持ち越し / 実装後 `/codex:adversarial-review` の結果を記載
