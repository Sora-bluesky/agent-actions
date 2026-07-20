# ADR-0002: 新メニュー露出(R-06)の実装方式 — .NET 8 NativeAOT COM DLL

## ステータス

承認済み(2026-07-20、session-03 計画承認に含む。検証 (a) NO-GO 時の撤退条件付き)

## 文脈

Windows 11 の新コンテキストメニュー(トップレベル)に項目を出すには `IExplorerCommand` 実装が必要(静的 verb は旧メニューのみ — session-02 実測)。実機調査(2026-07-20)で確認した実例:

- **Notepad++(非 MSIX、唯一の完全実例)**: `HKCR\*\shell\ANotepad++64` に `ExplorerCommandHandler={B298D29A-...}` + `CLSID\...\InProcServer32 = NppShell.dll`(ThreadingModel=Apartment、Surrogate なし = **explorer.exe に in-proc ロード**)
- メモ帳: MSIX(`desktop4:FileExplorerContextMenus` + `com:SurrogateServer`)
- 両者の実装 DLL は**いずれも純ネイティブ(非 .NET)** — in-proc に CLR を載せない実態

## 判断

**.NET 8 NativeAOT + `[GeneratedComInterface]`/`[GeneratedComClass]` + `[UnmanagedCallersOnly]` エクスポート**で純ネイティブ COM DLL(AgentActions.Shell.dll)を C# で生成し、Notepad++ 方式のレジストリ登録で新メニューに露出する。

- `EnableComHosting` は不採用: comhost.dll は **CLR をホストする方式**であり、かつ「Self-contained deployments of COM components are not supported」と公式明記 — NativeAOT と非互換([Exposing .NET Core components to COM](https://learn.microsoft.com/en-us/dotnet/core/native-interop/expose-components-to-com))
- `[UnmanagedCallersOnly(EntryPoint=...)]` による C エントリポイント公開は NativeAOT の正規機構([Native code interop with Native AOT](https://learn.microsoft.com/en-us/dotnet/core/deploying/native-aot/interop))
- `[GeneratedComInterface]` は trimming/NativeAOT 対応が明記された唯一の COM interop 経路([ComWrappers source generation](https://learn.microsoft.com/en-us/dotnet/standard/native-interop/comwrappers-source-generation))
- IExplorerCommand の正規 IID は `a08ce4d0-fa25-44ab-b57c-c7b1c323e0b9`([shobjidl_core.h](https://learn.microsoft.com/en-us/windows/win32/api/shobjidl_core/nn-shobjidl_core-iexplorercommand))

## 検討した選択肢

- 選択肢 1: C++ 最小 DLL — 実装は素直だが CLAUDE.md の C# 方針から逸脱。**フォールバック**として保持(検証 (a') で C# のみ失敗した場合、1 セッション上限の調査後に移行判断。対照実験には cjee21/IExplorerCommand-Examples を使用)
- 選択肢 2: sparse MSIX + SurrogateServer + C#(メモ帳方式)— explorer 隔離の利点はあるが MSIX 管理が R トラックに混入。AA トラックとの整合は将来検討
- 選択肢 3(採用): NativeAOT C# — C# 一貫・非 MSIX・install.ps1 統合可

## 影響

- R-06 の実装形が確定。install.ps1 は `C:\Program Files\AgentActions\` 配置 + CLSID 登録に拡張(DLL ロック対策で explorer 再起動運用、DllCanUnloadNow=S_FALSE 固定)
- ExplorerCommandHandler 付き verb は新旧両メニューに出るため、session-02 の静的 verb(SystemFileAssociations)は**置換**する(二重表示回避。拡張子フィルタは GetState へ移動)
- 撤退条件: 検証 (a') で C++ 対照 DLL も新メニューに出ない場合 = OS gating → 旧メニュー出荷を維持し R-06 を v0.2.0 へ戻す(ADR-0003 として記録)
