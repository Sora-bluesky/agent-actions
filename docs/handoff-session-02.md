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

## Codex チェックポイントレビュー

計画段階・実装段階の 2 回とも codex exec が長時間無応答(15 分超)で打ち切り。**セカンドオピニオン未取得**のまま実機検証を根拠に確定した。session-03 冒頭で改めて release-plan + Core 実装の Codex レビューを取ることを推奨(コンテキストが軽い新セッションで)。

## session-03 候補

1. T-7 残(A-05 ヘルパー整理 / A-06 未ログイン fail-fast 検知)
2. R-02(カスケードメニュー)+ R-03(拡張子リスト拡充・perceived type)
3. B-01(UC4 フォルダ → codex /goal)/ B-03(UC3 画像)
4. uninstall.ps1 の完全解除検証(検証マトリクスに追加)
5. AA トラック着手は session-04 目安
