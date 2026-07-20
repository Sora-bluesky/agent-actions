namespace AgentActions.Core;

/// <summary>
/// プロセス起動仕様。Arguments は個別要素で保持し、クォートは Process 側
/// (ProcessStartInfo.ArgumentList)に委ねる — 手動エスケープをしないための設計。
/// </summary>
public sealed record LaunchSpec(
    string FileName,
    IReadOnlyList<string> Arguments,
    string WorkingDirectory);
