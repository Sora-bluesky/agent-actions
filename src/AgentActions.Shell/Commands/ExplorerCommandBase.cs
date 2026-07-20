using System.Diagnostics;
using AgentActions.Shell.ComInterop;
using static AgentActions.Shell.ComInterop.Hresults;
using static AgentActions.Shell.ComInterop.ShellConstants;

namespace AgentActions.Shell.Commands;

/// <summary>
/// IExplorerCommand 実装の共通骨子。explorer.exe に in-proc ロードされるため、
/// 例外を ABI 越えに漏らさない(全メソッド PreserveSig + try/catch)ことと、
/// GetState で I/O をしないことが絶対条件。
/// </summary>
internal abstract class ExplorerCommandBase : IExplorerCommand, IObjectWithSite
{
    // 診断ログ(%TEMP%\agent-actions-shell.log)。存在フラグファイルがある時のみ書く —
    // explorer 常駐コードのため通常運転では I/O ゼロを維持する
    private static readonly bool DiagEnabled =
        File.Exists(Path.Combine(Path.GetTempPath(), "agent-actions-shell-diag.on"));

    protected static void Diag(string message)
    {
        if (!DiagEnabled) return;
        try
        {
            File.AppendAllText(
                Path.Combine(Path.GetTempPath(), "agent-actions-shell.log"),
                $"{DateTime.Now:HH:mm:ss.fff} [{Environment.ProcessId}] {message}{Environment.NewLine}");
        }
        catch { }
    }

    protected abstract string Title { get; }
    protected abstract string IconFileName { get; }
    protected abstract Guid CanonicalGuid { get; }
    protected abstract string CliVerb { get; }

    public int GetTitle(IShellItemArray? psiItemArray, out string? ppszName)
    {
        Diag($"GetTitle({GetType().Name}) array={(psiItemArray is null ? "null" : "set")}");
        ppszName = Title;
        return S_OK;
    }

    public int GetIcon(IShellItemArray? psiItemArray, out string? ppszIcon)
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, IconFileName);
            if (File.Exists(path))
            {
                Diag($"GetIcon({GetType().Name}) -> {path}");
                ppszIcon = path;
                return S_OK;
            }
        }
        catch { }
        Diag($"GetIcon({GetType().Name}) -> E_NOTIMPL");
        ppszIcon = null;
        return E_NOTIMPL;
    }

    public int GetToolTip(IShellItemArray? psiItemArray, out string? ppszInfotip)
    {
        Diag("GetToolTip");
        ppszInfotip = null;
        return E_NOTIMPL;
    }

    public int GetCanonicalName(out Guid pguidCommandName)
    {
        Diag("GetCanonicalName");
        pguidCommandName = CanonicalGuid;
        return S_OK;
    }

    public int SetSite(nint pUnkSite)
    {
        Diag("SetSite");
        return S_OK;
    }

    public int GetSite(in Guid riid, out nint ppvSite)
    {
        Diag("GetSite");
        ppvSite = 0;
        return E_FAIL;
    }

    public virtual int GetState(IShellItemArray? psiItemArray, bool fOkToBeSlow, out uint pCmdState)
    {
        pCmdState = ExplorerCommandState.ECS_ENABLED;
        Diag($"GetState({GetType().Name}) base -> ENABLED");
        return S_OK;
    }

    public int Invoke(IShellItemArray? psiItemArray, nint pbc)
    {
        try
        {
            if (TryGetFirstPath(psiItemArray, out var path))
            {
                // Shell はロジックを持たない: 同ディレクトリの Cli.exe に委譲するだけ
                var cli = Path.Combine(AppContext.BaseDirectory, "AgentActions.Cli.exe");
                var psi = new ProcessStartInfo
                {
                    FileName = cli,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                };
                psi.ArgumentList.Add(CliVerb);
                psi.ArgumentList.Add(path);
                Process.Start(psi);
            }
        }
        catch
        {
            // explorer を巻き込まない。失敗通知は Cli 側 MessageBox の責務
        }
        return S_OK;
    }

    public int GetFlags(out uint pFlags)
    {
        Diag("GetFlags");
        pFlags = ECF_DEFAULT;
        return S_OK;
    }

    public int EnumSubCommands(out nint ppEnum)
    {
        Diag("EnumSubCommands");
        ppEnum = 0;
        return E_NOTIMPL;
    }

    protected static bool TryGetFirstPath(IShellItemArray? array, out string path)
    {
        path = string.Empty;
        try
        {
            if (array is null) { Diag("TryGetFirstPath: array=null"); return false; }
            var hrCount = array.GetCount(out var count);
            if (hrCount != S_OK || count == 0) { Diag($"TryGetFirstPath: GetCount hr=0x{hrCount:X8} count={count}"); return false; }
            var hrItem = array.GetItemAt(0, out var item);
            if (hrItem != S_OK || item is null) { Diag($"TryGetFirstPath: GetItemAt hr=0x{hrItem:X8}"); return false; }
            var hrName = item.GetDisplayName(SIGDN_FILESYSPATH, out var name);
            if (hrName != S_OK || string.IsNullOrEmpty(name)) { Diag($"TryGetFirstPath: GetDisplayName hr=0x{hrName:X8}"); return false; }
            Diag($"TryGetFirstPath: OK {name}");
            path = name;
            return true;
        }
        catch (Exception ex)
        {
            Diag($"TryGetFirstPath: EX {ex.GetType().Name} {ex.Message}");
            return false;
        }
    }
}
