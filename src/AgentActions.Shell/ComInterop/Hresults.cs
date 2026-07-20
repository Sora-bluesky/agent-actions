namespace AgentActions.Shell.ComInterop;

internal static class Hresults
{
    internal const int S_OK = 0;
    internal const int S_FALSE = 1;
    internal const int E_NOTIMPL = unchecked((int)0x80004001);
    internal const int E_FAIL = unchecked((int)0x80004005);
    internal const int CLASS_E_NOAGGREGATION = unchecked((int)0x80040110);
    internal const int CLASS_E_CLASSNOTAVAILABLE = unchecked((int)0x80040111);
}

internal static class ExplorerCommandState
{
    internal const uint ECS_ENABLED = 0x0;
    internal const uint ECS_DISABLED = 0x1;
    internal const uint ECS_HIDDEN = 0x8;
}

internal static class ShellConstants
{
    // IShellItem::GetDisplayName でファイルシステムパスを得る
    internal const uint SIGDN_FILESYSPATH = 0x80058000;
    // IExplorerCommand::GetFlags 既定値
    internal const uint ECF_DEFAULT = 0x0;
}
