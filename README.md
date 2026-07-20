# agent-actions

Windows-native App Action provider for AI coding agents (Claude Code / Codex).

Explorer の右クリック(および OS のアクション面)から、ファイル・フォルダ・テキスト・画像を型付き entity として Claude Code / Codex に渡す。WSL2 不要。

> **Status**: pre-v0.0.1(スパイク未実施)。動くものはまだない。

## なぜ App Actions か

| 方式 | 向き | 渡せるもの | 結果返却 |
|---|---|---|---|
| レジストリ右クリック(既存 OSS) | OS → agent | パス文字列のみ | 不可 |
| MCP(Desktop Commander 等) | agent → OS | — | チャット内 |
| **App Actions(本プロジェクト)** | **OS → agent** | **型付き entity(File/Folder/Text/Photo/Document)** | **可(COM)** |

## ドキュメント

- 開発に参加する / Claude Code に引き継ぐ → まず `CLAUDE.md`
- 計画: `docs/implementation-plan.md` / `docs/release-plan.md`

## ライセンス

MIT(予定)
