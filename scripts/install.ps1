# Agent Actions - インストール(R-06: ExplorerCommandHandler 方式)
#
# 内容:
#   1. C:\Program Files\AgentActions\ へ Shell DLL / Cli 一式 / アイコンを配置
#      (explorer.exe が DLL をロックするため、ビルド出力を直接登録しない)
#   2. HKLM に CLSID(InProcServer32)と ExplorerCommandHandler 付き verb を登録
#      → Windows 11 の新メニュー(トップレベル)と旧メニューの両方に表示される
#   3. session-02 の旧方式キー(SystemFileAssociations 静的 verb)を置換削除(二重表示回避)
#
# HKLM のため管理者権限必須(25H2 実測: HKCU 静的 verb は不可視 — docs/notes-s02e2e-registry.md)
#Requires -RunAsAdministrator
[CmdletBinding()]
param(
    # ビルド出力の場所。省略時はリポジトリ既定
    [string]$ShellDll,
    [string]$CliDir,
    # メニューアイコン(.ico)。ブランドロゴは商標配慮でリポ非同梱 — ローカルの ico を指定
    [string]$ClaudeIcon = "C:\Users\sorab\Desktop\logos\claudecode.ico",
    [string]$CodexIcon  = "C:\Users\sorab\Desktop\logos\codex.ico",
    # 登録後に explorer を再起動して即反映する
    [switch]$RestartExplorer
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path $PSScriptRoot -Parent

if (-not $ShellDll) { $ShellDll = Join-Path $repoRoot "src\AgentActions.Shell\bin\Release\net8.0-windows\win-x64\publish\AgentActions.Shell.dll" }
if (-not $CliDir)   { $CliDir   = Join-Path $repoRoot "src\AgentActions.Cli\bin\Release\net8.0" }
if (-not (Test-Path $ShellDll)) { throw "Shell DLL がありません。dotnet publish src/AgentActions.Shell -c Release -r win-x64 を先に実行: $ShellDll" }
if (-not (Test-Path (Join-Path $CliDir "AgentActions.Cli.exe"))) { throw "Cli ビルド出力がありません。dotnet build src/AgentActions.Cli -c Release を先に実行: $CliDir" }

# CLSID は src/AgentActions.Shell/Clsids.cs と一致させること
$ClsidReview = "{B0BC165E-754C-42C6-BDDD-53ED69275F71}"
$ClsidGoal   = "{BBDBC63C-4EB6-4D21-B4DB-BC2F752CC616}"
$installDir  = "C:\Program Files\AgentActions"

# --- 1. ファイル配置 ---------------------------------------------------------
New-Item -ItemType Directory -Path $installDir -Force | Out-Null
Copy-Item -LiteralPath $ShellDll -Destination $installDir -Force
Copy-Item -Path (Join-Path $CliDir "*") -Destination $installDir -Force -Recurse
if (Test-Path $ClaudeIcon) { Copy-Item -LiteralPath $ClaudeIcon -Destination (Join-Path $installDir "claude.ico") -Force }
if (Test-Path $CodexIcon)  { Copy-Item -LiteralPath $CodexIcon  -Destination (Join-Path $installDir "codex.ico")  -Force }
Write-Host "files -> $installDir"

$dll = Join-Path $installDir "AgentActions.Shell.dll"

# --- 2. CLSID 登録 -----------------------------------------------------------
foreach ($pair in @(@($ClsidReview, "AgentActions Review Command"), @($ClsidGoal, "AgentActions Goal Command"))) {
    $clsid = $pair[0]; $name = $pair[1]
    reg.exe add "HKLM\Software\Classes\CLSID\$clsid" /ve /d "$name" /f | Out-Null
    reg.exe add "HKLM\Software\Classes\CLSID\$clsid\InProcServer32" /ve /d "$dll" /f | Out-Null
    reg.exe add "HKLM\Software\Classes\CLSID\$clsid\InProcServer32" /v ThreadingModel /d "Apartment" /f | Out-Null
    Write-Host "clsid registered: $clsid"
}

# --- 3. verb 登録(reg.exe 使用: `*` を含むパスの PowerShell ワイルドカード事故防止)---
# ファイル用(対象拡張子の絞り込みは Shell 側 GetState が行う)
$reviewKey = 'HKLM\Software\Classes\*\shell\AgentActions.Review'
reg.exe add "$reviewKey" /ve /d "Claude Code でレビュー" /f | Out-Null
reg.exe add "$reviewKey" /v ExplorerCommandHandler /d "$ClsidReview" /f | Out-Null
reg.exe add "$reviewKey" /v NeverDefault /d "" /f | Out-Null
if (Test-Path (Join-Path $installDir "claude.ico")) { reg.exe add "$reviewKey" /v Icon /d "$installDir\claude.ico" /f | Out-Null }
Write-Host "verb registered: $reviewKey"

# フォルダ用(通常 + 背景)
foreach ($base in @('HKLM\Software\Classes\Directory\shell', 'HKLM\Software\Classes\Directory\Background\shell')) {
    $goalKey = "$base\AgentActions.Goal"
    reg.exe add "$goalKey" /ve /d "Codex /goal セッション" /f | Out-Null
    reg.exe add "$goalKey" /v ExplorerCommandHandler /d "$ClsidGoal" /f | Out-Null
    reg.exe add "$goalKey" /v NeverDefault /d "" /f | Out-Null
    if (Test-Path (Join-Path $installDir "codex.ico")) { reg.exe add "$goalKey" /v Icon /d "$installDir\codex.ico" /f | Out-Null }
    Write-Host "verb registered: $goalKey"
}

# --- 4. 旧方式キーの置換削除(session-02 の静的 verb。二重表示回避)---------
foreach ($ext in @(".md", ".py")) {
    reg.exe delete "HKLM\Software\Classes\SystemFileAssociations\$ext\shell\AgentActions.Review" /f 2>$null | Out-Null
}
Write-Host "legacy static verbs removed"

# --- 5. 反映 -----------------------------------------------------------------
if ($RestartExplorer) {
    Stop-Process -Name explorer -Force
    Write-Host "explorer restarted"
} else {
    Write-Host "反映には explorer の再起動が必要です(-RestartExplorer または手動)"
}
Write-Host "完了"
