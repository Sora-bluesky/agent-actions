# Agent Actions - レジストリ右クリック入口の解除(install.ps1 の対)
# HKLM を操作するため管理者権限が必要(install.ps1 冒頭の理由コメント参照)。
#Requires -RunAsAdministrator
[CmdletBinding()]
param()

$ErrorActionPreference = "Stop"

$verbKeyName = "AgentActions.Review"
$extensions  = @(".md", ".py")

foreach ($ext in $extensions) {
    $shellKey = "HKLM:\Software\Classes\SystemFileAssociations\$ext\shell\$verbKeyName"
    if (Test-Path $shellKey) {
        Remove-Item -Path $shellKey -Recurse -Force -Confirm:$false
        Write-Host "removed: $shellKey"
    } else {
        Write-Host "not found (skip): $shellKey"
    }

    # 自分が作った verb キーだけを消す。shell / SystemFileAssociations\<ext> 親キーは
    # 他ソフトの設定と共有され得るため触れない。
}

Write-Host ""
Write-Host "完了。reg query で残骸が無いことを確認してください:"
Write-Host "  reg query HKLM\Software\Classes\SystemFileAssociations\.md\shell"
