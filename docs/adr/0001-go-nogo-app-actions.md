# ADR-0001: App Actions 右クリック面の Go/No-Go 判断(S-05)

## ステータス

承認済み(2026-07-20、ユーザー承認。採用案は選択肢 2: レジストリ右クリック + App Actions 並行トラック)

## 文脈

2026-07-20、検証機 ThinkStation P2(Windows 11 Pro 25H2 / OS build 26200.8875)で S-01〜S-03 + S-04 の URI 側 + S-06 の一部を実施した。観察された事実(詳細: [notes-s02-build-sideload.md](../notes-s02-build-sideload.md)):

**動作が確認できたもの:**

- サンプル provider のビルド・loose registration サイドロード(Developer Mode、証明書不要)
- システムへのアクション登録(Testing Playground の登録タブに表示)
- アクションカタログでの発見(`allowedAppInvokers` の制御もドキュメントどおり動作)
- URI アクティベーションの発火(Playground から実行 → Success、プロバイダアプリのプロトコル起動を確認)

**動作が確認できなかったもの(本判断の根拠):**

- **Explorer 右クリック面への App Actions の露出**。以下すべての条件で App Actions 由来の項目は出現しなかった:
  - Text 入力のみの素サンプル / File 入力 action(`allowedAppInvokers: ["*"]`)を追加した改変版
  - デスクトップ右クリック / Explorer ウィンドウ内右クリック(対象 .md ファイル)
  - explorer.exe 再起動後
- 1st-party provider(OneDrive の Document action 等、登録済みを確認)ですら右クリックメニューに出ていない — 露出の gating は third-party 差別ではなく**「呼び出し面」自体が現行ビルドで開いていない**ことを示唆する(推測。事実は「出ない」まで)

**未検証(判断には影響しないが記録):** COM アクティベーション発火(S-04 残)、File entity の実データ形式、Claude Code ヘッドレス成功時挙動(CLI 再ログイン待ち)。

## 判断

**判断 B**: 現行 25H2 ビルドでは third-party provider の右クリック面露出が確認できないため、v0.1.0 の主戦場を「Explorer 右クリック = レジストリ方式」に切り替え、App Actions は「登録は実装するが露出は面の開放待ち」の並行トラックに降格することを提案する。

## 検討した選択肢

- **選択肢 1: App Actions 一本で続行(判断 A 相当)**
  - 利点: 型付き entity・結果返却という本来の差別化を維持
  - 欠点: 現行ビルドでユーザーに見える入口が Testing Playground しかなく、v0.1.0 の「右クリック → エージェント」の最小価値が出せない
- **選択肢 2: レジストリ右クリック + App Actions 併用(推奨)**
  - 概要: 起動系 2 アクション(Phase 1)の入口をレジストリ(`shell` 拡張)で実装し、同一 Dispatcher を App Actions provider としても登録しておく
  - 利点: 今日のビルドで動く価値を出しつつ、面が開放され次第 App Actions 側が自動的に有効化。COM 返却系(Phase 2)の技術検証も継続できる
  - 欠点: 二重登録の保守コスト。レジストリ方式はパス文字列しか渡せない(既存 OSS と同じ制約)
- **選択肢 3: Command Palette 拡張ルートへ全面転換**
  - 利点: PowerToys Command Palette は拡張 API が公開されており露出が確実
  - 欠点: 「右クリック」という当初 UX から離れる。PowerToys 依存が増える

## 影響

- release-plan の v0.1.0 スコープ変更(UC1/UC4 の入口をレジストリ方式に読み替え)。C-06 等の後続判断ポイントに波及
- App Actions の調査タスク(COM 返却、entity 実データ)は Phase 2 相当として継続(S-04 残課題)
- 再検討条件: (a) Insider / 将来ビルドで右クリック面に App Actions が露出したとき (b) Click to Do / Copilot Actions 面に third-party 招待が開いたとき (c) 公式ドキュメントに露出条件が明記されたとき
