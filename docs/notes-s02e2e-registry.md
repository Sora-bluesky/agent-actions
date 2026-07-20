# Session-02: レジストリ入口 UC1 E2E 実録(成果物6)

- 実施日: 2026-07-20 / ThinkStation P2(25H2 / build 26200.8875)

## E2E 結果(成功)

デスクトップの `Claudeへの指示.md` を右クリック → **「その他のオプションを確認」(旧メニュー)内に「Claude Code でレビュー」がアイコン付きで表示** → クリック → プロセス証跡:

```
claude.exe "@Claudeへの指示.md をレビューしてください。観点: バグ・設計・可読性。重要な指摘から順に。"
└─ conhost.exe → OpenConsole.exe / WindowsTerminal.exe(既定ターミナルの新ウィンドウ)
```

起動時刻がクリック時刻と一致し、cwd はファイルの親フォルダ、プロンプトに `@ファイル名` 参照が入っていることを確認。

## メニュー階層の観察(R-05)

- 新メニュー(Windows 11 既定): 表示**されない**(想定どおり = 仕様。トップレベル露出は 2-07 の IExplorerCommand + sparse MSIX で対応予定)
- 旧メニュー(「その他のオプションを確認」/ Shift+F10): 「開く」直下に表示される

## 最重要発見 1: HKCU の静的 verb は 25H2 で不可視

| 登録先 | 結果 |
|---|---|
| `HKCU\Software\Classes\SystemFileAssociations\.md\shell` | 出ない |
| `HKCU\Software\Classes\md_auto_file\shell`(ProgID) | 出ない |
| `HKCU\Software\Classes\*\shell`(全ファイル) | 出ない(explorer 再起動後も) |
| `HKLM\Software\Classes\*\shell`(対照実験) | **旧メニューに出る** |
| `HKLM\Software\Classes\SystemFileAssociations\.md\shell` | **旧メニューに出る**(本採用) |

既存ソフトとの突き合わせ: 表示されている Send with Tailscale は HKLM 静的 verb、Notepad++/Code/メモ帳は `ExplorerCommandHandler`(IExplorerCommand)による新メニュー項目。
→ **install.ps1 は HKLM ベース・管理者権限必須に設計変更**(R-01 改訂済み)。

## 最重要発見 2: wt.exe 経由では claude が実行されない

- `wt.exe -d <dir> claude "<prompt>"`(ProcessStartInfo.ArgumentList 経由)では WindowsTerminal は開くが **claude プロセスが生成されない**
- `claude.exe` を直接シェル起動(UseShellExecute=true、WorkingDirectory 指定、プロンプトを引数)すると、OS 既定ターミナル(Windows Terminal)の新ウィンドウで開く — こちらを採用(A-05 改訂済み)

## その他の実測メモ

- 初回のシェル起動時に `smartscreen.exe` が発火する(未署名 exe)。ブロックダイアログは出なかったが、配布時(D-01)の考慮点として記録
- `.ps1` に日本語コメントを書く場合は UTF-8 **BOM 付き**必須(PowerShell 5.1 の cp932 誤読でパースが無音破壊される — グローバル rules 既知の罠を本リポでも踏襲)
- PowerShell のレジストリ操作で `*` を含むパスは `-LiteralPath` 必須。`-Path` だとワイルドカード展開され **Classes 配下 323 キーへの誤書き込み事故**が起きた(即時全ロールバック済み・残骸ゼロ確認済み)。インストーラでは `reg.exe` または `-LiteralPath` を使う

## メニューアイコン(2026-07-20 追記)

- verb の `Icon` 値は **PNG 不可**(ico / exe / dll のみ)。ブランド PNG は System.Drawing で 16/32/48 マルチサイズ ico に変換して指定(実機で Claude Code ロゴの表示を確認済み)
- ico はローカル生成(`C:\Users\sorab\Desktop\logos\claudecode.ico` 等)。**商標配慮でリポには同梱しない** — install.ps1 の `-IconPath` で各自指定する設計
- 旧メニューでは「Claude Code でレビュー」が「Copilot に質問」の直上に表示された(並び順は OS 決定であり位置指定 API は無い — 新メニューでも同様)

## 未検証

- [ ] claude 側のレビュー応答内容(ターミナル画面の目視はユーザー確認待ち。起動とプロンプト受領はプロセス証跡で確認済み)
- [ ] `.py` での同フロー(レジストリ登録済み、クリック検証は .md のみ実施)
- [ ] スペース・日本語・`#` 入りパスの実右クリック(ユニットテストでは PASS、実機は通常パスのみ)
