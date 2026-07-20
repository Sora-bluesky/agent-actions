# agent-actions リリース計画とタスク分解

「右クリック → エージェント」を Windows で実現する OSS。本書はリリース版ごとの機能スコープと、実装タスクへの分解を定義する。

方針(**ADR-0001 で改訂**、2026-07-20): 現行 25H2 では App Actions が Explorer 右クリック面に露出しないため、**v0.1.0 の入口はレジストリ右クリック方式(UC1/UC3/UC4)**とする。UC2/UC5 は App Actions COM トラックで実装し、検証面は Testing Playground に限定。面が開放され次第 App Actions 側が自動有効化される並行構成を取る。

---

## リリース概観

| 版 | テーマ | 主な内容 |
|---|---|---|
| v0.0.1 ✅ | スパイク(非公開)— 完了、ADR-0001: 判断 B 採択 | 公式サンプル検証、gating 確認、撤退判断 |
| v0.1.0 | レジストリ入口 + App Actions 並行トラック | 起動系 3 UC(plain exe + レジストリ)、COM 返却 2 UC(Playground 面)、agentInfo 静的登録実験 |
| v0.2.0 | 設定駆動化 | カスタムアクション定義、複数選択、エージェント切替、新メニュー露出(IExplorerCommand) |
| v0.3.0 | 面の拡張と配布 | App Actions 面の開放監視と切替、WinGet 配布 |
| v0.4.0 | ローカル AI 前処理 | Foundry Local トリアージ、履歴・ログ |
| v1.0.0 | 安定版 | 署名配布の確立、API 変更追従、ドキュメント完備 |

---

## v0.0.1 — スパイク(開発内部版・リリースしない)

**目的**: フレームワーク現物の挙動確認と、v0.1.0 全体の成立性判断

| ID | タスク | 完了条件(検証) |
|---|---|---|
| S-01 | winget configure で開発環境構築(公式 app_actions_cs.winget) | VS で公式サンプルがビルド成功 |
| S-02 | 公式サンプル Provider をサイドロードし右クリック露出を確認 | Explorer 右クリックにサンプルアクションが表示される |
| S-03 | Testing Playground で entity 受け渡しをログ観察 | File / Text / Photo / Document 各 entity の実データ形式を記録 |
| S-04 | COM / URI 両アクティベーションの発火確認 | 両方式でハンドラが呼ばれることをログで確認 |
| S-05 | **撤退判断**: 現行ビルドで third-party 露出が gating される場合の代替方針決定 | 判断結果を ADR として記録 |
| S-06 | Claude Code / Codex ネイティブ CLI のヘッドレス実行実験(print モード、stdout 回収、未ログイン時挙動) | 要約タスクを非対話で完走し stdout 取得 |

**S-05 の結果**: 判断 B(gating)→ [ADR-0001](adr/0001-go-nogo-app-actions.md) にて v0.1.0 をレジストリ入口に転換(本改訂)。

---

## v0.1.0 — レジストリ入口 + App Actions 並行トラック

**テーマ**: 今日のビルドで動く「右クリック → エージェント」を出しつつ、App Actions の返却系資産を面の開放に備えて温存する

### 収録機能(2 トラック構成)

**出荷トラック(レジストリ入口 / Explorer 右クリック)**

| UC | アクション | 入口 | 受け渡し |
|---|---|---|---|
| 1 | ファイル → Claude Code レビュー起動 | `SystemFileAssociations\<ext>\shell`(コード系拡張子) | `%1` |
| 3 | 画像 → Claude Code でコード/図表生成起動 | `SystemFileAssociations\image\shell`(perceived type) | `%1` |
| 4 | フォルダ → Codex /goal 自律セッション起動 | `Directory\shell` + `Directory\Background\shell` | `%1` / `%V` |

**並行トラック(App Actions / 検証面は Testing Playground 限定)**

| UC | アクション | 方式 | 備考 |
|---|---|---|---|
| 2 | 選択テキスト → 変換 → Text 返却 | COM | Explorer 面には出ない(ADR-0001)。面の開放待ち |
| 5 | ドキュメント → 要約 → Text 返却 | COM | 同上。COM 返却の動作自体は S-04 で実証済み |
| — | agentInfo 静的登録実験 | `com.microsoft.windows.ai.agentInfo` + agentStatic.json | AI ホスト面への露出実験。odr.exe 動的登録は不採用 |

**v0.1.0 の明示的な制限**: 複数選択は対象外(レジストリ方式は選択ファイルごとに 1 プロセス起動される。対応は 2-02)。レジストリ項目は Windows 11 の既定では「その他のオプションを確認」(旧メニュー)側に表示される(R-05)。

### タスク分解

#### ブロック A: 基盤(両入口共通・先行)

| ID | 旧 ID | タスク | 完了条件(検証) |
|---|---|---|---|
| A-01 | A-01 改 | ソリューション構成: `AgentActions.Core`(Dispatcher 共通ライブラリ)+ `AgentActions.Cli`(plain exe、レジストリ入口)+ テスト。MSIX/Provider Shim は AA-01 で追加 | `dotnet build` / `dotnet test` が通り Cli exe が生成される |
| A-04 | A-04 | Dispatcher: レジストリ `%1`/`%V` と App Actions entity を共通 `ActionRequest` に正規化 → エージェント種別・モード別のコマンド組み立て | ユニットテストでコマンド文字列生成を検証(空白・日本語・`#` を含むパス) |
| A-05 | A-05 | エージェント起動ヘルパー(claude.exe を cwd 指定 + 初期プロンプト引数でシェル起動 → OS 既定ターミナルで開く。**wt.exe 経由は不採用** — session-02 実測で claude が実行されない) | 指定フォルダで claude / codex が起動する |
| A-06 | A-06 | エラーハンドリング共通化。未ログイン検知は `claude -p` の fail-fast(実測 約5 秒 / exit 1)を利用 | CLI 不在 / 未ログイン環境で明確なエラーが表示される |

旧 A-02(MSIX マニフェスト)→ AA-01、旧 A-03(actions.json 生成)→ AA-02 へ移管。

#### ブロック R: レジストリ入口(新設)

| ID | 旧 ID | タスク | 完了条件(検証) |
|---|---|---|---|
| R-01 | 新規 | install.ps1 / uninstall.ps1(**`HKLM\Software\Classes`・管理者権限必要**。session-02 実測: 25H2 では HKCU の静的 verb が新旧メニューとも不可視のため) | install → メニュー表示 / uninstall → `reg query` で残骸なし |
| R-02 | 新規 | カスケードメニュー(親「Agent Actions」: `MUIVerb` + `SubCommands`)。子コマンドは `HKLM\...\Explorer\CommandStore\shell` に一意名(`AgentActions.*`)で実装し、ファイル用 `%1` / フォルダ背景用 `%V` の引数契約を子ごとに定義。CommandStore は共有領域のため、登録した子の名前一覧を uninstall の削除許可リストとして管理する | ファイル / フォルダ両方で親→子メニュー表示 + 各子の実起動 + uninstall 後に CommandStore 残骸なし |
| R-03 | B-04 置換 | 対象フィルタ: UC1 = 拡張子リストのループ登録、UC3 = perceived type `image`、UC4 = `Directory` + `Directory\Background` | .exe 等の非対象でメニューが表示されない |
| R-04 | 新規 | `%1` / `%V` → Cli 引数のクォート設計 | 空白・日本語・`#` 等を含むパスで正しく届く(A-04 テストと連動) |
| R-05 | 新規 | Win11 メニュー階層制約の文書化(既定では旧メニュー側にのみ表示 = 仕様) | README に制約と実機スクショを記載。新旧メニューでの表示位置を実機確認 |
| R-06 | 2-07 前倒し | **新メニュー(トップレベル)露出**: IExplorerCommand 実装。第一候補は Notepad++ 方式(`*\shell\<verb>` + `ExplorerCommandHandler` GUID + COM DLL 登録、MSIX 不要)、不可なら sparse MSIX + `desktop4:FileExplorerContextMenus`。**並び順(「Copilot に質問」直下等)の指定は OS 仕様上不可**であることを README に明記。メニューアイコンは ico(PNG 不可。ブランドロゴ ico は商標配慮でリポ非同梱、ローカル変換して -IconPath 指定) | .md 右クリックで新メニューのトップレベルに項目とアイコンが表示され、クリックで claude が起動する |

#### ブロック B: 起動系ロジック(ID 維持、入口をレジストリに読み替え)

| ID | タスク | 完了条件(検証) |
|---|---|---|
| B-01 | UC4: フォルダパス受理 → goal.md テンプレート生成(番号付き成果物・TASK クローズ契約差し込み)→ codex /goal 起動 | フォルダ右クリックから自律セッションが開始し goal.md の内容が反映されている |
| B-02 | UC1: ファイルパス受理 → レビュープロンプト + `@file` 参照で claude 起動 | .py / .rs / .md で右クリック → レビューが始まる |
| B-03 | UC3: 画像パス受理 → 画像パスを添えて claude 起動(スクショ → 実装プロンプト) | .png / .jpg 右クリック → 画像を読んだ応答が返る |
| ~~B-04~~ | 廃止 → R-03(actions.json の where 句は AA-02 の一部として並行トラックに残す) | — |

#### ブロック AA: App Actions 並行トラック(旧 A-02/A-03 + C ブロック統合)

| ID | 旧 ID | タスク | 完了条件(検証) |
|---|---|---|---|
| AA-01 | A-02 | Provider Shim プロジェクト + MSIX マニフェスト(uap3:AppExtension / com2:Extension)。開発中は loose registration(証明書不要、S-02 実証) | Playground 登録タブに Provider が表示される |
| AA-02 | A-03 | actions.json 整備: UC2/UC5 の COM 定義 + **UC1/3/4 の URI 定義も宣言**(面が開けば自動有効化の実装形。URI の受け手は AA-01 のマニフェストでプロトコル登録し、ハンドラは Cli に委譲)。**手書き JSON を正本**とし、スキーマ検証 + ID 参照整合性テストのみ置く(属性からの自動生成は 2-01 でユーザー定義を正本にする際に導入 — Codex レビュー指摘) | カタログ発見 + 再登録手順(`-ForceUpdateFromAnyVersion` + Playground 再起動)がドキュメント化されている |
| AA-03 | C-01 | COM アクティベーションハンドラ(invocation.clsid 一致、ライフサイクル管理) | Playground から発火しログが残る |
| AA-04 | C-02 | ヘッドレス実行エンジン(`claude -p`、タイムアウト、キャンセル。CLI に timeout フラグは無いためプロセス管理で制御 — S-06) | 長文でもキャンセルが効き、プロセスが残留しない |
| AA-05 | C-03 | UC5: Document → 要約 → Text 返却 | Playground 面に要約が表示される(面を明記して記録) |
| AA-06 | C-04 | UC2: Text → 変換(実装 / 翻訳 / humanize プリセット 3 種)→ Text 返却 | Playground で変換結果が返る |
| AA-07 | C-05 | ストリーミング返却の実験(不可なら一括返却フォールバック) | 採用方式を README に明記 |
| AA-08 | 新規 | agentInfo 静的登録実験: `com.microsoft.windows.ai.agentInfo` 拡張 + agentStatic.json(`action_id` → actions.json の action id の二層参照。公式 agent-launchers の実コード準拠 — README には誤記あり) | エラーなくデプロイ・登録される。確認できるホスト面があれば列挙を記録、なければ登録成功ログを成果物とする |
| AA-09 | C-06 | **切り出し判断点**: AA トラックの障害が出荷トラックに波及しそうな場合、AA を v0.1.1 に分離するか ADR で判断 | 判断結果を ADR として記録 |

#### ブロック D: 出荷

| ID | タスク | 完了条件(検証) |
|---|---|---|
| D-01 | plain exe 配布(dotnet publish + install.ps1)の導入手順書。AA トラックの loose registration 手順は実験手順書として分離 | クリーン環境の別マシンで手順書どおりに導入成功 |
| D-02 | README(前提条件・導入・アクションの使い方・既知の制限)。レジストリ方式が主、App Actions は実験節。制限に「旧メニュー階層」「UC2/5 は Playground 限定」を明記 | 第三者レビュー(または別セッションの Claude によるレビュー)で手順再現性を確認 |
| D-03 | GitHub 公開(MIT)、既存手法との差別化説明(単純レジストリ OSS との違い = 共通 Dispatcher・将来の App Actions 自動有効化 / MCP との「向き」の違い) | リポジトリ公開、v0.1.0 タグ |
| D-04 | 統合検証マトリクス: UC1/3/4 = Explorer 実右クリック、UC2/5 = Playground 面(面の但し書き付き) | **出荷トラック(UC1/3/4)の全項目 PASS が出荷条件**。AA 側(UC2/5)は到達点を記録し README に反映(原則 5 と整合 — 出荷をブロックしない) |

---

## v0.2.0 — 設定駆動化と操作性

**テーマ**: ハードコードされた 5 アクションを、ユーザーが増やせる仕組みに

| ID | 機能 | 内容 |
|---|---|---|
| 2-01 | カスタムアクション定義 | ユーザー JSON(プロンプトテンプレート / 対象拡張子 / エージェント / 起動 or 返却)→ **レジストリ登録と actions.json の両方**を再生成する CLI |
| 2-02 | 複数選択対応 | 複数 File entity の一括投入(まとめてレビュー、比較レビュー) |
| 2-03 | エージェント切替 | 同一アクションで Claude Code / Codex を設定で切替。モデル指定オプション |
| 2-04 | goal.md テンプレートのユーザー編集 | テンプレート差し替え、変数展開の文書化 |
| 2-05 | 実行前確認ダイアログ(任意) | 返却系でプロンプト内容をプレビューしてから実行 |
| 2-06 | ログ基盤 | 実行履歴(いつ・どの entity・どのアクション)のローカル記録 |
| ~~2-07~~ | 新コンテキストメニュー露出 | **R-06 として v0.1.0 に前倒し**(2026-07-20 ユーザー要望) |

---

## v0.3.0 — 面の拡張と配布

**テーマ**: 右クリック以外の OS アクション面への露出と、入手しやすさ

| ID | 機能 | 内容 |
|---|---|---|
| 3-01 | App Actions 面の開放監視と切替 | ADR-0001 の再検討条件(将来ビルドでの右クリック露出 / Click to Do・Copilot Actions の third-party 開放 / 公式ドキュメントでの露出条件明記)を監視し、開放時に AA トラックを主入口へ昇格 |
| 3-02 | WinGet 配布 | plain exe 化により署名障壁は低下(portable/zip も選択肢)。方針決定と manifest 提出 |
| 3-03 | PowerToys Command Palette 拡張(コンパニオン) | 同じ Dispatcher を Command Palette からも呼べる別入口 |
| 3-04 | 返却系 UX 改善 | ストリーミング安定化、進捗表示、部分結果コピー |
| 3-05 | 画像系強化 | UC3 の返却版(スクショ → コードを Text entity で返す) |

---

## v0.4.0 — ローカル AI 前処理と運用

**テーマ**: プライバシーと運用品質

| ID | 機能 | 内容 |
|---|---|---|
| 4-01 | Foundry Local 前処理層 | 返却系の前段でローカル SLM が分類・機微判定(OpenAI 互換 API 経由)。機微ファイルはクラウド送信前に警告 |
| 4-02 | オフライン縮退 | ローカルのみで完結する軽量アクション(要約の粗版等)の実験 |
| 4-03 | 監査ログ強化 | 送信内容のハッシュ記録、実行履歴のエクスポート |
| 4-04 | エンタープライズ設定 | 管理者による許可アクション制限(ポリシーファイル)。将来の MXC 連携調査もここに含む |

---

## v1.0.0 — 安定版

| ID | 機能 | 内容 |
|---|---|---|
| 5-01 | App Actions API 変更への追従体制 | フレームワーク GA 版への対応、互換性マトリクス |
| 5-02 | 署名配布の確立 | Store 掲載または恒久的な署名スキーム |
| 5-03 | Provider Shim の Rust 移植評価 | windows-rs での実装可否検証。可なら移植、不可なら ADR で見送り理由を記録 |
| 5-04 | ドキュメント完備 | 英日 README、カスタムアクション作成ガイド、トラブルシューティング |
| 5-05 | テスト自動化 | 検証マトリクスの CI 化(可能な範囲で) |

---

## 横断的な原則

1. **各タスクは完了条件(検証)を満たすまで完了宣言しない**
2. 撤退判断・切り出し判断(S-05、AA-09)は必ず ADR として記録し、後続版の計画に反映する
3. API が実験段階のため、Shim を薄く保ち変更影響を Dispatcher より奥に波及させない
4. Codex の Windows サポートは experimental のため、返却系はまず Claude Code で確立し、Codex は起動系から順に対応する
5. **並行トラック(AA)は出荷トラックをブロックしない**。AA の遅延・障害は v0.1.0 リリースを止めず、到達点を D-02 の README に反映するのみ(判断点は AA-09)

---

## 依存関係とクリティカルパス

```
S(session-01 完了 ✅)→ ADR-0001(判断 B)
         │
         ▼
   A-01 / A-04〜A-06(基盤: Core + Cli + Dispatcher)
         │
   ┌─────┴──────────────────┐
   ▼                        ▼(並行・非ブロッキング)
 R-01〜R-05             AA-01〜AA-09
(レジストリ入口)      (App Actions トラック)
   │
   ▼
 B-01〜B-03(起動系ロジック)
   │
   ▼
 D-01〜D-04(出荷)
```

- クリティカルパス: **A → R+B → D**。最大リスクは R-05(旧メニュー階層の UX 受容)と AA-03/04(COM + ヘッドレス)だが、後者はパス外
- **R と B は工程別でなく UC 縦割り(UC1 → UC4 → UC3)で実装・検証する**(子メニューの引数契約は呼び先の verb 仕様が先に確定していないと書けないため — Codex レビュー指摘。session-02 の UC1 walking skeleton がこの形)
