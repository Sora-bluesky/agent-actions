# Session-02 計画: release-plan 再スコープ + UC1 walking skeleton

## Context

session-01(スパイク)で「App Actions は登録・カタログ・URI/COM 発火・結果返却まで動くが、Explorer 右クリック面には露出しない」ことが確定し、ADR-0001(承認済み)で **v0.1.0 の入口をレジストリ右クリック方式に転換、App Actions は並行トラック維持**と決定した。release-plan.md はまだ旧スコープ(5 UC 全部を App Actions で)のままなので、計画文書を改訂し、そのまま新スコープの最初の実装(UC1 の E2E 1 本)まで通す。

ユーザー確認済みの決定:
- **UC2(選択テキスト)/ UC5(要約返却)**: 右クリック出荷から外し、App Actions COM トラックで実装(検証面は Testing Playground 限定と明記)
- **agentInfo 静的登録**(Copilot 等 AI ホスト面への実験露出): v0.1.0 の App Actions トラック MSIX に実験同梱(odr.exe 動的登録は不採用)

## 変更対象ファイル

| ファイル | 変更 |
|---|---|
| [docs/release-plan.md](docs/release-plan.md) | v0.1.0 を全面改訂(下記)。v0.2〜v1.0 は最小調整 |
| [CLAUDE.md](CLAUDE.md) | session-01 の学び 4 点 + 用語 2 点を追記(10 行以内) |
| tasks/session-02-plan-and-skeleton.md | 新規(session-01 と同書式) |
| src/(新規) | AgentActions.Core / AgentActions.Cli / Core.Tests |
| scripts/install.ps1, uninstall.ps1 | 新規(HKCU のみ、管理者権限不要) |

## 1. release-plan.md 改訂の骨子

**ブロック再編**(旧 ID との対応を表内に併記して追跡可能に):

- **A: 基盤(両入口共通)** — A-01 改(ソリューション = Core lib + Cli exe。MSIX は AA へ)、A-04(Dispatcher: レジストリ `%1` / App Actions entity を共通 `ActionRequest` に正規化)、A-05(Terminal 起動ヘルパー)、A-06(エラー共通化。未ログイン検知は `claude -p` fail-fast 実測 5s/exit 1 を利用)
- **R: レジストリ入口(新設)** — R-01 install/uninstall.ps1(HKCU\Software\Classes のみ)、R-02 カスケードメニュー(`MUIVerb` + `SubCommands`)、R-03 対象フィルタ(UC1=`SystemFileAssociations\<ext>`、UC3=perceived type `image`、UC4=`Directory` + `Directory\Background`。旧 B-04 の置換)、R-04 `%1`/`%V` クォート設計(空白・日本語・`#` パス)、R-05 Win11 メニュー階層制約の文書化(**既定では「その他のオプションを確認」側にのみ出る = 仕様**。トップレベル露出は IExplorerCommand + sparse MSIX として v0.2 の新タスク 2-07 へ)
- **B: 起動系ロジック(ID 維持、入口読み替え)** — B-01 UC4 / B-02 UC1 / B-03 UC3。B-04 は廃止 → R-03
- **AA: App Actions 並行トラック(旧 A-02/A-03 + C 統合)** — AA-01 MSIX/Provider Shim(loose registration)、AA-02 actions.json(UC2/5 の COM + **UC1/3/4 の URI 定義も宣言** = 面が開けば自動有効化の実装形)、AA-03〜07(COM ハンドラ / ヘッドレスエンジン / UC5 / UC2 / ストリーミング実験 = 旧 C-01〜05)、AA-08 agentInfo 静的登録実験(新規)、AA-09 切り出し判断点(旧 C-06)
- **D: 出荷** — D-01 を MSIX 手順 → plain exe 配布(dotnet publish + install.ps1)に変更。D-04 検証マトリクスは UC1/3/4 = 実右クリック、UC2/5 = Playground 面と但し書き
- **原則追加**: 「並行トラック(AA)は出荷トラックをブロックしない」。依存図: A → R+B → D がクリティカルパス、AA は並行・非ブロッキング
- **v0.1 の制限として明記**: 複数選択は対象外(レジストリ方式は選択ファイルごとに 1 プロセス起動される。複数選択対応は既存 2-02 の管轄)

## 2. tasks/session-02-plan-and-skeleton.md(新規)

スコープ: **計画反映 + walking skeleton(UC1 E2E 1 本)**。UC3/UC4・カスケード・AA は session-03 以降。

- T-1: release-plan 改訂(上記) / T-2: CLAUDE.md 追記
- T-3: A-01 ソリューション構成(`dotnet build` / `dotnet test` 成功)
- T-4: A-04 Dispatcher 最小(UC1 のみ。空白・日本語パスのユニットテスト PASS)
- T-5: R-01+R-04 最小(`.md` / `.py` の 2 拡張子のみ。install → メニュー表示 / uninstall → `reg query` で残骸なし)
- T-6: B-02 UC1 E2E(**.md 実右クリック → Windows Terminal で claude レビュー開始**。新旧どちらのメニューに出たか記録)
- T-7(ストレッチ): A-05/A-06 整理
- クローズ契約: 成果物 1〜6 + E2E 実機検証 + スコープ外不着手 + handoff-session-02.md

## 3. CLAUDE.md 追記

「環境の前提」直後に「検証で確定した挙動(session-01 実測)」節(4 行): loose registration 証明書不要 / 変更反映 = 再登録 + Playground 再起動 / ログイン確認は `claude -p` fail-fast(`--version` 不可)/ COM サンプルの Assets コピー漏れ。用語節: 「起動系」の入口をレジストリに改訂 + 「出荷トラック / 並行トラック」を 1 行追加。

## 実装手順(承認後このセッションで実施)

1. ブランチ `feat/session-02-plan-and-skeleton` を作成
2. T-1 → T-2 → タスクファイル作成 → コミット
3. **チェックポイント: 改訂した release-plan.md に対して Codex read-only レビューを取得**(計画段階のレビューは timeout で未取得のため、ここで代替。指摘があれば反映)
4. T-3〜T-6 を順に実装・検証(T-6 の右クリック実機確認は computer-use で実施)
5. handoff-session-02.md 作成 → PR → 自己マージ(bootstrap 標準)

## 検証

- `dotnet build` / `dotnet test`(Dispatcher のコマンド組み立て: 空白・日本語・`#` を含むパス)
- install.ps1 → 実右クリック(computer-use でスクショ確認)→ claude 起動の E2E
- uninstall.ps1 → `reg query` でキー残骸ゼロ
- 完了宣言は各タスクの完了条件を満たしてから(CLAUDE.md 原則 1)

## リスクと備え

- Codex 第二意見が計画段階で未取得(15 分 timeout)→ 手順 3 のチェックポイントで取得し、構造指摘があれば release-plan に反映してから実装続行
- レジストリ方式の最大の未知は「メニューがどの階層にどう出るか」→ T-5/T-6 で最初に実機観察し、想定外なら R ブロックの設計を見直してから先へ進む(盲進しない)
