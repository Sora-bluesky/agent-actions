# S-06: ヘッドレス実行の挙動メモ(成果物6 — Claude Code 側は再ログイン待ち)

- 実施日: 2026-07-20 / 検証機: ThinkStation P2

## Claude Code(print モード)

```powershell
claude -p "README.ja.md を読んで、このプロジェクトの目的を日本語1文で要約して"
```

- 結果: **失敗** — `Failed to authenticate: OAuth session expired and could not be refreshed`
- 挙動の観察(これ自体が検証項目「未ログイン時の挙動」の実測):
  - **fail-fast**: 約 5 秒で終了(ハング・タイムアウト待ちなし)
  - exit code: 1
  - エラーメッセージは 1 行で明確 → Dispatcher 側での未ログイン検知は「exit 1 + この文言」で実装可能
- 切り分け済み: Claude Code セッション内からのネスト実行が原因ではない(`CLAUDE*` / `ANTHROPIC*` 環境変数を全除去した子プロセスでも同一エラー)。CLI 単体の OAuth セッションが実際に期限切れ
- `claude --version` は認証不要で成功するため、**バージョン確認はログイン状態の確認にならない**(前提チェックの落とし穴として記録)
- 再検証条件: ユーザーが対話ターミナルで `claude login` 後、同コマンドを再実行

## Codex(exec モード)

```powershell
codex exec --sandbox read-only "Read README.ja.md and summarize ..."
```

- 結果: **成功** — exit 0、約 37 秒、24,529 tokens
- stdout の構造: hook ログ・進捗行・ERROR 行(`codex_models_manager` の cache TTL 警告 — 動作に影響なし)が混在し、**最終ブロックが回答本文**。機械処理では最終行(または `codex` マーカー以降)の抽出が必要
- ヘッドレス回収の実用性: 高。read-only サンドボックス指定で安全に実行可能

## Dispatcher 設計への示唆

1. 未ログイン検知は容易(fail-fast + exit code)。ユーザー向けエラーメッセージに「`claude login` を実行してください」を含める
2. Codex の stdout はログ混在前提でパースする(`--json` 等の構造化出力オプションの調査を Phase 2 で)
3. タイムアウト・キャンセルの実測は Claude Code 再ログイン後に実施(未検証)

## 未検証

- [ ] Claude Code ヘッドレス成功時の所要時間・stdout 形式(再ログイン待ち)
- [ ] 長文ドキュメントでのタイムアウト挙動・キャンセル
