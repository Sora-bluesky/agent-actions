using System.Runtime.InteropServices.Marshalling;
using AgentActions.Shell.ComInterop;
using static AgentActions.Shell.ComInterop.Hresults;

namespace AgentActions.Shell.Commands;

[GeneratedComClass]
internal sealed partial class ReviewFileCommand : ExplorerCommandBase
{
    // `*\shell` 登録は全ファイルに露出するため、対象拡張子はここで絞る(旧 R-03 の where 句相当)
    private static readonly string[] SupportedExtensions =
        [".md", ".py", ".rs", ".ts", ".tsx", ".js", ".cs", ".ps1", ".json", ".yaml", ".yml", ".toml", ".txt"];

    protected override string Title => "Claude Code でレビュー";
    protected override string IconFileName => "claude.ico";
    protected override Guid CanonicalGuid => Clsids.ReviewFile;
    protected override string CliVerb => "review";

    public override int GetState(IShellItemArray? psiItemArray, bool fOkToBeSlow, out uint pCmdState)
    {
        // fOkToBeSlow=false でも即答できる文字列判定のみ(I/O 禁止)
        pCmdState = ExplorerCommandState.ECS_HIDDEN;
        try
        {
            if (TryGetFirstPath(psiItemArray, out var path))
            {
                var ext = Path.GetExtension(path);
                if (SupportedExtensions.Contains(ext, StringComparer.OrdinalIgnoreCase))
                {
                    pCmdState = ExplorerCommandState.ECS_ENABLED;
                }
            }
        }
        catch { }
        Diag($"GetState(Review) -> {pCmdState}");
        return S_OK;
    }
}
