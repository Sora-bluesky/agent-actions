# Agent Actions - レジストリ右クリック入口の登録(UC1 最小: .md / .py)
#
# HKLM を使用するため管理者権限が必要。
# 理由(2026-07-20 実測、25H2 / build 26200): HKCU\Software\Classes 配下の静的 shell verb は
# 新旧どちらのコンテキストメニューにも表示されない(*\shell / ProgID / SystemFileAssociations
# すべて、explorer 再起動後も不可視)。HKLM 配下なら旧メニューに表示される。
#Requires -RunAsAdministrator
[CmdletBinding()]
param(
    # AgentActions.Cli.exe のフルパス。省略時はリポジトリのビルド出力から探す
    [string]$ExePath,
    # メニューアイコン(.ico / .exe / .dll)。省略時は Cli exe のアイコン。
    # PNG は不可。ブランドロゴの ico は商標配慮によりリポ非同梱 — 各自ローカルで
    # PNG から変換して指定する(docs/notes-s02e2e-registry.md 参照)
    [string]$IconPath
)

$ErrorActionPreference = "Stop"

if (-not $ExePath) {
    $repoRoot = Split-Path $PSScriptRoot -Parent
    $candidates = @(
        Join-Path $repoRoot "src\AgentActions.Cli\bin\Release\net8.0\AgentActions.Cli.exe"
        Join-Path $repoRoot "src\AgentActions.Cli\bin\Debug\net8.0\AgentActions.Cli.exe"
    )
    $ExePath = $candidates | Where-Object { Test-Path $_ } | Select-Object -First 1
    if (-not $ExePath) {
        throw "AgentActions.Cli.exe が見つかりません。dotnet build 後に再実行するか -ExePath を指定してください。"
    }
}
$ExePath = (Resolve-Path $ExePath).Path

$verbKeyName = "AgentActions.Review"
$menuLabel   = "Claude Code でレビュー"
$extensions  = @(".md", ".py")

foreach ($ext in $extensions) {
    $shellKey   = "HKLM:\Software\Classes\SystemFileAssociations\$ext\shell\$verbKeyName"
    $commandKey = "$shellKey\command"

    New-Item -Path $commandKey -Force | Out-Null
    Set-ItemProperty -Path $shellKey -Name "(Default)" -Value $menuLabel
    Set-ItemProperty -Path $shellKey -Name "Icon" -Value $(if ($IconPath) { (Resolve-Path $IconPath).Path } else { $ExePath })
    # %1 は必ず引用符付きで渡す(空白・日本語パス対策は Cli 側の ArgumentList と二段構え)
    Set-ItemProperty -Path $commandKey -Name "(Default)" -Value "`"$ExePath`" review `"%1`""

    Write-Host "registered: $ext -> $shellKey"
}

Write-Host ""
Write-Host "完了。対象拡張子($($extensions -join ', '))のファイルを右クリック →「その他のオプションを確認」内に「$menuLabel」が表示されます。"
