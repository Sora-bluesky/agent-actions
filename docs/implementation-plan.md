# agent-actions 実装プラン

Windows App Actions フレームワーク上に Claude Code / Codex を Action Provider として登録し、「右クリック → エージェントが処理」を OS の正規機構で実現する OSS の実装計画。

作業名(仮): **agent-actions** — Windows-native App Action provider for AI coding agents

---

## 1. ゴールと非ゴール

### ゴール

- Explorer の右クリック(および将来的に Click to Do 等の OS アクション面)から、型付き entity(File / Folder / Text / Photo / Document)を Claude Code / Codex に渡して起動できる
- COM アクティベーションで処理結果(Text entity)をホスト面に返せる
- WSL2 不要。Claude Code / Codex のネイティブ Windows CLI を直接呼ぶ
- OSS として公開可能な構成(MIT 想定)

### 非ゴール(初期スコープ外)

- エージェント実行の隔離・承認・監査(将来 MXC 連携の検討余地はあるが本プランでは扱わない)
- Copilot+ 専用面(Click to Do 等)への最適化 — gating があるため Phase 3 以降の調査項目とする
- macOS / Linux 対応

---

## 2. 前提条件

| 項目 | 要件 | 備考 |
|---|---|---|
| OS | Windows 11 24H2/25H2 系(App Actions 対応ビルド) | 26H1 系は別コアのため対象外 |
| 開発モード | Developer Mode 有効 | winget configure で一括設定可(公式手順) |
| IDE | Visual Studio(.NET desktop + Windows Application Development + MSIX Packaging Tools) | VS Code のみでは MSIX 周りが厳しい |
| SDK | Windows App SDK + Microsoft.AI.Actions NuGet | 属性ベースで actions.json を自動生成 |
| エージェント | Claude Code ネイティブ Windows CLI / Codex ネイティブ Windows 版 | Codex の Windows サポートは experimental 表記に注意 |
| パッケージ | MSIX(パッケージ ID 必須) | 開発中は自己署名証明書でサイドロード |

**環境メモ**: 検証機は ThinkStation P2(RTX4070 / Windows 11)。Copilot+ NPU 依存の面は検証対象から外し、Explorer 右クリック面を主戦場とする。

---

## 3. アーキテクチャ

```
[Explorer 右クリック / OS アクション面]
        │  entity (File/Folder/Text/Photo/Document)
        ▼
[Provider Shim (C# / MSIX)]
  - actions.json で宣言されたアクションを受理
  - entity → ディスパッチ設定の解決
        │
        ▼
[Dispatcher]
  - アクション種別ごとにコマンドを組み立て
  - (a) 起動系: Windows Terminal で claude / codex を起動
  - (b) 返却系: CLI をヘッドレス実行し stdout を回収
        │
        ▼
[Claude Code CLI / Codex CLI (native)]
        │
        ▼ (返却系のみ)
[結果 Text entity → ホスト面へストリーミング返却]
```

### 設計方針

- **Provider Shim は薄く保つ**。エージェント呼び出しロジックは Dispatcher に集約し、Shim はエントリポイントに徹する
- **アクション定義は設定ファイル駆動**(Phase 3)。ユーザーが JSON でカスタムアクション(プロンプトテンプレート、対象拡張子、使用エージェント)を追加できる形を目指す
- 言語選定: **Phase 1〜2 は C#**(Microsoft.AI.Actions のコード生成が C# 前提のため)。Rust(windows-rs)移植は Phase 4 の検討項目

---

## 4. フェーズ計画

### Phase 0: スパイク(公式サンプル動作確認)

**目的**: フレームワークの現物挙動を把握し、以降の見積もり精度を上げる

1. microsoft/App-Actions-On-Windows-Samples をクローンしビルド
2. サンプル Provider をサイドロードし、Explorer 右クリックに表示されることを確認
3. App Actions Testing Playground でアクション登録状態を確認
4. COM アクティベーションと URI アクティベーションの両方の発火を確認
5. entity の実データ(パス、テキスト内容)がどう渡るかログで観察

**検証項目**: サンプルの Text 系アクションが右クリックから発火し、入力 entity の中身が取得できること

**撤退判断ポイント**: 現ビルドで右クリック面への露出が gating されている場合、レジストリ + Command Palette 拡張ルートへの方針転換を検討する(このプラン最大のリスク)

---

### Phase 1: MVP — URI 起動系アクション 2 種

**目的**: 「右クリック → エージェント起動」の最小価値を出す。結果返却なし

**実装アクション**:

1. **フォルダ → Codex /goal 起動**(ユースケース 4)
   - Folder entity を受理
   - goal.md テンプレートを `%TEMP%` に生成(フォルダパス、番号付き成果物、TASK クローズ契約を差し込み)
   - Windows Terminal で `codex` を該当フォルダ cwd で起動し `/goal <path>` を投入
2. **ファイル → Claude Code レビュー起動**(ユースケース 1 の起動版)
   - File entity(単一)を受理
   - Windows Terminal で `claude` を起動し、レビュープロンプト + `@file` 参照を初期入力として渡す

**成果物**:

- MSIX パッケージ(自己署名)
- actions.json(2 アクション定義)
- README(インストール手順、前提条件明記)

**検証項目**:

- .py / .rs / .md ファイルで右クリック → Claude Code が該当ファイルのレビューを開始する
- フォルダ右クリック → Codex が goal.md を読んで自律セッションを開始する
- 非対応 entity(例: .exe)でアクションが表示されないこと(actions.json の where 句で制御)

---

### Phase 2: COM アクティベーション + 結果返却

**目的**: App Actions でしか実現できない「結果が戻る」体験(ユースケース 5)

**実装アクション**:

3. **ドキュメント → 要約を返す**
   - Document entity を受理し、Claude Code をヘッドレス実行(print モード)
   - stdout を Text entity としてストリーミング返却
4. **選択テキスト → 変換して返す**(ユースケース 2 の返却版)
   - Text entity を受理し、変換結果(実装コード、翻訳、humanize)を返却

**技術課題**:

- COM クラス登録(appmanifest の com2:Extension と actions.json の invocation.clsid の一致)
- ヘッドレス実行時のタイムアウト・キャンセル処理
- ストリーミング返却 API の実挙動確認(ドキュメントと現物の差分に注意)

**検証項目**:

- 要約結果がホスト面に表示されること(表示のされ方はホスト依存のため、どの面でどう見えるかを記録)
- 長文ドキュメントでタイムアウトせず、キャンセルが効くこと

---

### Phase 3: 拡張 — 設定駆動化と entity 拡充

1. **設定ファイル駆動のカスタムアクション**: ユーザー定義 JSON(プロンプトテンプレート / 対象拡張子 / エージェント選択 / 起動 or 返却)から actions.json を再生成する CLI ツールを同梱
2. **Photo entity 対応**(ユースケース 3: スクショ → コード)
3. **複数選択対応**(複数 File entity の一括投入)
4. **Click to Do / Copilot Actions 面への露出調査**(gating 条件の実機確認)

---

### Phase 4: 配布と公開

1. WinGet 配布(MSIX 署名の方針決定: Store 経由 or 証明書購入 or サイドロード前提)
2. GitHub 公開(MIT)、README に「レジストリ方式 / MCP との違い(データフローの向き)」を明記 — 既存 OSS 調査結果をそのまま差別化説明に転用
3. (検討)Provider Shim の Rust 移植可否評価
4. (検討)コンテンツ化 — Zenn / Substack で連載素材化

---

## 5. リスクと対策

| リスク | 影響 | 対策 |
|---|---|---|
| App Actions が実験段階で API/挙動が変わる | 高 | Phase 0 で現物確認を先行。Shim を薄くし変更影響を局所化 |
| 右クリック面への露出が gating される | 高 | Phase 0 で撤退判断。代替: Command Palette 拡張ルート |
| MSIX 署名の配布障壁 | 中 | 開発は自己署名。配布方針は Phase 4 で決定 |
| Codex Windows サポートが experimental | 中 | Claude Code を第一対象とし、Codex は起動系のみから |
| ヘッドレス実行の認証(初回ログイン等) | 中 | README に事前ログイン必須と明記。未ログイン検知でエラーメッセージ |
| ストリーミング返却の仕様が薄い | 中 | Phase 2 冒頭で最小実験。不可なら一括返却にフォールバック |

---

## 6. 未確定事項(Phase 0 で解消)

- [ ] 現行 25H2 ビルドで third-party provider が右クリック面に出る条件(Insider 限定か)
- [ ] Text entity の選択テキストがどのアプリから渡るか(ブラウザ選択は Click to Do 経由のみか)
- [ ] COM 返却の結果表示 UI がどのホスト面で提供されるか
- [ ] Microsoft.AI.Actions NuGet の対応 TFM と Windows App SDK バージョン制約

---

## 7. 着手順(最初の 1 セッション)

1. winget configure で開発環境セットアップ(公式の app_actions_cs.winget)
2. 公式サンプルをビルド → サイドロード → 右クリック表示確認
3. Testing Playground で entity 受け渡しをログ観察
4. 結果を本プランの「未確定事項」に反映し、Phase 1 の見積もりを確定
