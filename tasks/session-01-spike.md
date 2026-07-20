# Session 01: v0.0.1 スパイク(S-01〜S-06)

## 目的

App Actions フレームワークの現物挙動を確認し、v0.1.0 全体の成立性を判断する。
このセッションの最重要成果は **S-05(撤退判断)の ADR** である。コードの完成度は問わない。

## 前提(人間側で完了済みであること)

- [ ] Windows 11 25H2 系の検証機で作業している
- [ ] Visual Studio(.NET desktop + Windows Application Development + MSIX Packaging Tools)導入済み
- [ ] Developer Mode 有効
- [ ] Claude Code / Codex のネイティブ CLI がログイン済みで動作する

未完了の前提があれば、作業を始めずにその旨を報告して停止すること。

## タスク(順に実行)

### S-01: 開発環境の最終確認

公式の winget 構成を適用し、不足コンポーネントを解消する。

```
winget configure <公式 app_actions_cs.winget の URL>
```

- 成果物 1: 適用結果ログ(スキップされた項目含む)

### S-02: 公式サンプルのビルドとサイドロード

microsoft/App-Actions-On-Windows-Samples をクローンし、C# サンプルをビルド、自己署名でサイドロードする。

- 成果物 2: ビルド〜サイドロード手順の実録(詰まった点と解決策を含む)
- 検証: Explorer 右クリックにサンプルアクションが表示されるか。**表示されない場合、その事実と試した条件(ファイル種別、再起動有無、Settings > Apps > Actions の状態)を詳細に記録**

### S-03: entity 受け渡しの観察

Testing Playground とログ出力で、File / Text / Photo / Document 各 entity の実データ形式を確認する。

- 成果物 3: entity 別の実データ形式メモ(`docs/notes-entities.md` として保存)

### S-04: 両アクティベーション方式の発火確認

COM / URI 双方でハンドラが呼ばれることをログで確認する。

- 成果物 4: 発火確認結果(方式別の挙動差分メモ)

### S-05: 撤退判断(ADR 必須)

S-02〜S-04 の結果に基づき、以下を判断して ADR を書く。

- 判断 A: 現行ビルドで third-party provider が右クリック面に露出する → **v0.1.0 続行**
- 判断 B: 露出が gating されている(Insider 限定等)→ 代替案(レジストリ + Command Palette 拡張)への転換を提案し、**人間の承認を待つ**

- 成果物 5: `docs/adr/0001-go-nogo-app-actions.md`

### S-06: ヘッドレス実行実験

Claude Code CLI の print モード(非対話)で要約タスクを実行し、stdout 回収・タイムアウト・未ログイン時の挙動を確認する。Codex 側も同様に試すが、失敗しても S-06 自体は Claude Code の結果で判定してよい(Codex の結果は参考情報として記録)。

- 成果物 6: ヘッドレス実行の挙動メモ(`docs/notes-headless.md`)

## クローズ契約

以下すべてを満たした場合のみ、このセッションを完了と宣言できる。

1. 成果物 1〜6 がすべて存在する
2. S-05 の ADR に判断(A or B)と根拠が明記されている
3. 判断 B の場合、人間の承認前に v0.1.0 の実装に着手していない
4. 未検証・未解決の項目が「未検証」と明示されている(できたことにしない)

## 引き継ぎ

セッション終了時、`docs/handoff-session-01.md` に以下を書く:

- 各タスクの結果サマリ(3 行以内 / タスク)
- 次セッション(session-02: ブロック A)へ持ち越す注意点
- CLAUDE.md に反映すべき環境固有の学び(あれば提案として)
