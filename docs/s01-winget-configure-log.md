# S-01: winget configure 適用結果ログ

- 実行日時: 2026-07-20 17:03〜17:16(約 13 分)
- 実行機: ThinkStation P2(Windows 11 Pro 25H2 / build 26200.8875)
- コマンド:

```
winget configure https://raw.githubusercontent.com/microsoft/winget-dsc/refs/heads/main/samples/Configuration%20files/Learn%20tutorials/Windows%20AI/app_actions_cs.winget --accept-configuration-agreements --disable-interactivity
```

## 結果サマリ

| リソース | 結果 | 備考 |
|---|---|---|
| WindowsSettings(Developer Mode) | 正常に適用 | 事前に有効化済みのため実質スキップ |
| WinGetPackage(VS 2022 Community) | 正常に適用 | 新規インストール(17.14.37502.11) |
| VSComponents(ManagedDesktop / MSIX Packaging / Universal) | 正常に適用 | 新規インストール |

終了コード 0、「構成が正常に適用されました。」で完了。スキップ扱いで報告された項目はなし(Developer Mode は DSC 上「適用成功」表記だが、事前有効化済みのため実変更なし)。

## 適用後の再検証

```
vswhere -products * -requires Microsoft.VisualStudio.Workload.ManagedDesktop Microsoft.VisualStudio.Workload.Universal Microsoft.VisualStudio.ComponentGroup.MSIX.Packaging
→ MATCH: Visual Studio Community 2022 17.14.37502.11
```

必要 3 コンポーネントすべての導入を確認済み。

## 生ログ

```text
WindowsSettings🛡
  Enable Developer Mode
  モジュール: Microsoft Corporation [PSGallery] による Microsoft.Windows.Settings
    DSC Resource for Windows Settings
  設定:
    DeveloperMode: true
WinGetPackage🛡  [Visual Studio]
  Install Visual Studio 2022 Community
  モジュール: Microsoft Corporation [PSGallery] による Microsoft.WinGet.DSC
    PowerShell Module with DSC resources related to WinGet configurations
  設定:
    id: Microsoft.VisualStudio.2022.Community
    source: winget
VSComponents🛡  [Workloads ManagedDesktop]
  Install required VS Workloads (ManagedDesktop, Windows App SDK)
  モジュール: Visual Studio Setup Team [PSGallery] による Microsoft.VisualStudio.DSC
    DSC resources to simplify state management of installed Visual Studio instances
  依存関係: Visual Studio
  設定:
    productId: Microsoft.VisualStudio.Product.Community
    channelId: VisualStudio.17.Release
    components:
      - Microsoft.VisualStudio.Workload.ManagedDesktop
      - Microsoft.VisualStudio.ComponentGroup.MSIX.Packaging
      - Microsoft.VisualStudio.Workload.Universal
(winget の免責文言は省略)
WindowsSettings🛡
  ユニットが正常に適用されました。
WinGetPackage🛡  [Visual Studio]
  ユニットが正常に適用されました。
VSComponents🛡  [Workloads ManagedDesktop]
  ユニットが正常に適用されました。
構成が正常に適用されました。
```
