# Agent Actions - アンインストール(install.ps1 の対)
# HKLM 操作 + Program Files 削除のため管理者権限必須。
#Requires -RunAsAdministrator
[CmdletBinding()]
param(
    [switch]$RestartExplorer
)

$ErrorActionPreference = "Stop"

$ClsidReview = "{B0BC165E-754C-42C6-BDDD-53ED69275F71}"
$ClsidGoal   = "{BBDBC63C-4EB6-4D21-B4DB-BC2F752CC616}"
$installDir  = "C:\Program Files\AgentActions"

# verb(新方式)
$keys = @(
    'HKLM\Software\Classes\*\shell\AgentActions.Review'
    'HKLM\Software\Classes\Directory\shell\AgentActions.Goal'
    'HKLM\Software\Classes\Directory\Background\shell\AgentActions.Goal'
    "HKLM\Software\Classes\CLSID\$ClsidReview"
    "HKLM\Software\Classes\CLSID\$ClsidGoal"
)
# 旧方式(session-02)の残骸も常に掃除
foreach ($ext in @(".md", ".py")) { $keys += "HKLM\Software\Classes\SystemFileAssociations\$ext\shell\AgentActions.Review" }

foreach ($k in $keys) {
    reg.exe delete "$k" /f 2>$null | Out-Null
    Write-Host "removed (if existed): $k"
}

# explorer が DLL をロックしているため、先に再起動してからファイル削除
if ($RestartExplorer -or (Test-Path $installDir)) {
    Stop-Process -Name explorer -Force
    Start-Sleep -Seconds 3
    Write-Host "explorer restarted"
}
if (Test-Path $installDir) {
    Remove-Item -LiteralPath $installDir -Recurse -Force
    Write-Host "removed: $installDir"
}

Write-Host ""
Write-Host "完了。残骸確認:"
Write-Host '  reg query "HKLM\Software\Classes\*\shell\AgentActions.Review"'
Write-Host '  reg query "HKLM\Software\Classes\Directory\shell\AgentActions.Goal"'
