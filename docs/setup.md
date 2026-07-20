# 開発環境セットアップガイド

agent-actions の開発・検証に必要な前提条件と、そのインストール・確認手順。

> 実機での適用実録は [s01-winget-configure-log.md](s01-winget-configure-log.md) を参照(S-01 の成果物)。

## 前提条件一覧

| # | 項目 | 要件 | 理由 |
|---|---|---|---|
| 1 | OS | Windows 11 **25H2 系(OS build 26200 系)** または 24H2 系 | App Actions フレームワーク対応ビルド。26H1 系は別コアのため対象外 |
| 2 | Visual Studio | VS 2022 Community 以上 + 下記ワークロード | Microsoft.AI.Actions のコード生成と MSIX パッケージングに必要 |
| 3 | Developer Mode | 有効 | MSIX 自己署名パッケージのサイドロードに必要 |
| 4 | エージェント CLI | Claude Code / Codex のネイティブ Windows CLI(ログイン済み) | WSL2 は使わない。ネイティブ CLI を直接呼ぶ |

必要な Visual Studio ワークロード / コンポーネント:

- `Microsoft.VisualStudio.Workload.ManagedDesktop`(.NET デスクトップ開発)
- `Microsoft.VisualStudio.Workload.Universal`(Windows アプリケーション開発)
- `Microsoft.VisualStudio.ComponentGroup.MSIX.Packaging`(MSIX Packaging Tools)

## 前提条件の確認コマンド

すべて PowerShell で実行する(検証機 ThinkStation P2 での実測済みコマンド)。

### 1. OS バージョン

```powershell
$cv = Get-ItemProperty "HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion"
"$($cv.DisplayVersion) / Build $($cv.CurrentBuildNumber).$($cv.UBR)"
# 期待値: 25H2 / Build 26200.xxxx(26200 系であること)
```

### 2. Visual Studio とワークロード

```powershell
& "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" `
  -products * -format json | ConvertFrom-Json |
  ForEach-Object { "$($_.displayName) $($_.installationVersion)" }
# 期待値: "Visual Studio Community 2022 17.x" が含まれること
# 注意: "Visual Studio Build Tools 2022" だけでは不足(IDE と MSIX ツールがない)
```

### 3. Developer Mode

```powershell
Get-ItemProperty "HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\AppModelUnlock" |
  Select-Object AllowDevelopmentWithoutDevLicense
# 期待値: 1(値が空 / キーなしは無効)
```

### 4. エージェント CLI

```powershell
claude --version   # 例: 2.1.215 (Claude Code)
codex --version    # 例: codex-cli 0.144.6
```

バージョンが出ることに加え、**事前に対話モードで一度ログインしておく**こと(ヘッドレス実行は未ログインだと失敗する)。

## インストール手順

### 方法 A: winget configure(推奨・公式)

App Actions 公式の構成ファイルで前提 2〜3 を一括セットアップする。

```powershell
winget configure https://raw.githubusercontent.com/microsoft/winget-dsc/refs/heads/main/samples/Configuration%20files/Learn%20tutorials/Windows%20AI/app_actions_cs.winget --accept-configuration-agreements --disable-interactivity
```

この構成が行うこと(導入済みの項目は自動でスキップされる):

- Developer Mode の有効化
- Visual Studio 2022 Community のインストール
- 上記 3 ワークロード / コンポーネントの追加

注意点:

- 全リソースが `securityContext: elevated` のため、**UAC ダイアログが出たら承認が必要**
- VS 本体のダウンロードを含むため **20〜60 分程度** かかる
- 出典: [Get started with App Actions on Windows](https://learn.microsoft.com/en-us/windows/ai/app-actions/actions-get-started)(構成ファイルの実体は [microsoft/winget-dsc](https://github.com/microsoft/winget-dsc) リポジトリ)

### 方法 B: 手動インストール

```powershell
winget install Microsoft.VisualStudio.2022.Community --override `
  "--add Microsoft.VisualStudio.Workload.ManagedDesktop `
   --add Microsoft.VisualStudio.Workload.Universal `
   --add Microsoft.VisualStudio.ComponentGroup.MSIX.Packaging `
   --includeRecommended --passive"
```

Developer Mode は 設定 → システム → 開発者向け → 「開発者モード」を ON にする。

### インストール後

「前提条件の確認コマンド」を再実行し、4 項目すべてが期待値になることを検証してから開発を始める。

## 検証済み環境の記録

| 日付 | マシン | OS | 結果 |
|---|---|---|---|
| 2026-07-20 | ThinkStation P2(RTX4070) | Windows 11 Pro 25H2 / build 26200.8875 | 前提 4 項目すべて検証済み。VS Community 2022 17.14.37502.11 を winget configure で導入([適用ログ](s01-winget-configure-log.md)) |
