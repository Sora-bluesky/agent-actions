# Session 02 引き継ぎ(2026-07-20)

## 各タスクの結果サマリ

- **T-1** ✅: release-plan を ADR-0001 準拠に全面改訂(A/R/B/AA/D ブロック、旧 ID 対応表付き)。実装中の実測で R-01(HKLM 化)と A-05(wt 不採用)を追い改訂
- **T-2** ✅: CLAUDE.md に「検証で確定した挙動」節 + 用語 2 点を追記
- **T-3** ✅: AgentActions.Core / Cli / Core.Tests ソリューション(`dotnet build` / `dotnet test` 成功)
- **T-4** ✅: Dispatcher 最小実装(ActionRequest → LaunchSpec)。テスト 6/6 PASS(空白・日本語・`#` パス含む)
- **T-5** ✅: install.ps1 / uninstall.ps1(**HKLM 版**)。install → メニュー表示を実機確認
- **T-6** ✅: **UC1 E2E 成功** — .md 右クリック → 旧メニュー「Claude Code でレビュー」→ claude.exe がレビュープロンプト付きで既定ターミナル起動(プロセス証跡で検証)。[notes-s02e2e-registry.md](notes-s02e2e-registry.md)
- **T-7**(ストレッチ): 未着手 → session-03 へ持ち越し(A-05 の共通ヘルパー化と A-06 未ログイン検知)

## セッション中の重要発見(release-plan に反映済み)

1. **25H2 では HKCU の静的 shell verb が新旧メニューとも不可視**(HKLM は旧メニューに出る)→ R-01 は HKLM + 管理者権限必須に変更
2. **wt.exe 経由では claude が実行されない** → claude.exe 直接シェル起動(既定ターミナルで開く)に変更
3. uninstall.ps1 の完全解除は未検証(登録は残置中 — 開発継続のため意図的)

## 事故と対処(再発防止はグローバル rules 側で担保)

- PowerShell レジストリ操作の `-Path "...\*\shell"` ワイルドカード展開で Classes 配下 323 キーに誤書き込み → 全件削除・再スキャン 0 件・空 shell キー掃除まで完了。以後レジストリは `reg.exe` か `-LiteralPath` を使用

## クローズ契約の評価

1. 成果物 1〜6: すべて存在 ✅(T-7 は任意で未着手を明示)
2. T-6 E2E 実機検証済み ✅(claude 応答内容の目視のみユーザー確認待ちと明記)
3. スコープ外不着手 ✅(UC3/UC4・カスケード・AA トラック未着手)
4. 本 handoff 作成 ✅

## Codex チェックポイントレビュー(取得済み・反映済み)

生 `codex exec` は 2 回無応答だったが、**openai-codex プラグイン(codex-rescue エージェント)経由で約 5 分で取得成功**。以後 Codex レビューはプラグイン経由に統一する。指摘 4 件と対応:

1. R-02 の CommandStore 未考慮 → 完了条件を強化(子コマンドの一意名・%1/%V 契約・削除許可リスト)
2. R/B の依存逆転 + D-04 が AA を出荷条件に逆流させる矛盾 → UC 縦割り実装と D-04 の出荷条件を明確化
3. **偽 claude.exe 実行の脆弱性**(UseShellExecute + 裸のコマンド名 + 対象フォルダ cwd)→ Cli に PATH 限定の絶対パス解決を実装(CWD 探索を排除)。未ログイン検知(A-06)と `@file` の空白挙動は既知の持ち越し
4. AA-02 の属性→JSON 自動生成は過剰設計 → 手書き JSON 正本 + 整合性テストに簡素化(生成器は 2-01 で)

## session-03 候補

1. **R-06(新メニュー露出、ユーザー要望で 2-07 から前倒し)**: IExplorerCommand — 第一候補は Notepad++ 方式(ExplorerCommandHandler + COM DLL)。Codex 用メニュー項目は UC4(B-01)実装とセットで同方式・codex.ico 適用
2. T-7 残(A-05 ヘルパー整理 / A-06 未ログイン fail-fast 検知)
3. R-02(カスケードメニュー)+ R-03(拡張子リスト拡充・perceived type)
4. B-01(UC4 フォルダ → codex /goal)/ B-03(UC3 画像)
5. uninstall.ps1 の完全解除検証(検証マトリクスに追加)
6. AA トラック着手は session-04 目安。レビューは `/codex:adversarial-review`(プラグインコマンド)を優先使用
