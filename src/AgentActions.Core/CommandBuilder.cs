namespace AgentActions.Core;

/// <summary>
/// ActionRequest から Windows Terminal 経由のエージェント起動仕様を組み立てる純粋関数層。
/// I/O(存在確認・プロセス起動)は呼び出し側(Cli)の責務。
/// </summary>
public static class CommandBuilder
{
    /// <summary>
    /// UC1 のレビュープロンプト。cwd を対象ファイルのフォルダにするため @ 参照はファイル名のみでよい。
    /// </summary>
    internal static string BuildReviewPrompt(string fileName) =>
        $"@{fileName} をレビューしてください。観点: バグ・設計・可読性。重要な指摘から順に。";

    public static LaunchSpec Build(ActionRequest request)
    {
        return request.Verb switch
        {
            ActionVerb.ReviewFile => BuildReviewFile(request.TargetPath),
            _ => throw new ArgumentOutOfRangeException(nameof(request), request.Verb, "unsupported verb"),
        };
    }

    private static LaunchSpec BuildReviewFile(string targetPath)
    {
        var fullPath = Path.GetFullPath(targetPath);
        var directory = Path.GetDirectoryName(fullPath)
            ?? throw new ArgumentException($"target has no parent directory: {targetPath}", nameof(targetPath));
        var fileName = Path.GetFileName(fullPath);

        // claude.exe を直接起動する。コンソールアプリのシェル起動は OS 既定ターミナル
        // (Windows Terminal)の新ウィンドウで開く。wt.exe 経由は 25H2 実機で
        // claude が実行されない挙動を確認したため採用しない(session-02 実測)。
        return new LaunchSpec(
            FileName: "claude.exe",
            Arguments: [BuildReviewPrompt(fileName)],
            WorkingDirectory: directory);
    }
}
