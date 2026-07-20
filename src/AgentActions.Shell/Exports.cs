using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using AgentActions.Shell.Commands;
using static AgentActions.Shell.ComInterop.Hresults;

namespace AgentActions.Shell;

internal static class Exports
{
    internal static readonly StrategyBasedComWrappers Wrappers = new();

    [UnmanagedCallersOnly(EntryPoint = "DllGetClassObject")]
    private static unsafe int DllGetClassObject(Guid* clsid, Guid* iid, nint* ppv)
    {
        *ppv = 0;
        try
        {
            Func<object>? create =
                *clsid == Clsids.ReviewFile ? static () => new ReviewFileCommand() :
                *clsid == Clsids.GoalFolder ? static () => new GoalFolderCommand() : null;
            if (create is null) return CLASS_E_CLASSNOTAVAILABLE;

            var unk = Wrappers.GetOrCreateComInterfaceForObject(new ClassFactory(create), CreateComInterfaceFlags.None);
            var hr = Marshal.QueryInterface(unk, in *iid, out *ppv);
            Marshal.Release(unk);
            return hr;
        }
        catch
        {
            return E_FAIL;
        }
    }

    // NativeAOT ランタイムはアンロード不可のため常に S_FALSE。
    // アンインストール時は explorer 再起動で DLL を解放する運用(install.ps1 -RestartExplorer)。
    [UnmanagedCallersOnly(EntryPoint = "DllCanUnloadNow")]
    private static int DllCanUnloadNow() => S_FALSE;
}
