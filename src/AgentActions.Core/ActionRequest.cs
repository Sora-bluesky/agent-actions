namespace AgentActions.Core;

/// <summary>
/// 入口(レジストリ %1 / 将来の App Actions entity)によらない正規化済みリクエスト。
/// </summary>
public sealed record ActionRequest(ActionVerb Verb, string TargetPath);

public enum ActionVerb
{
    /// <summary>UC1: ファイルを Claude Code でレビュー起動</summary>
    ReviewFile,
}
