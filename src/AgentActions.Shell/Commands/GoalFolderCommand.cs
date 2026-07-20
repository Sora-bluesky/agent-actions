using System.Runtime.InteropServices.Marshalling;

namespace AgentActions.Shell.Commands;

[GeneratedComClass]
internal sealed partial class GoalFolderCommand : ExplorerCommandBase
{
    // Directory / Directory\Background キーのみに登録されるため拡張子フィルタ不要
    protected override string Title => "Codex /goal セッション";
    protected override string IconFileName => "codex.ico";
    protected override Guid CanonicalGuid => Clsids.GoalFolder;
    protected override string CliVerb => "goal";
}
