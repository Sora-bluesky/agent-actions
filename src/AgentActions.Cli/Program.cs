using System.Diagnostics;
using AgentActions.Core;

// レジストリ入口: AgentActions.Cli.exe <verb> "<path>"
// 例(HKCU\...\shell\...\command): "C:\...\AgentActions.Cli.exe" review "%1"

if (args.Length < 2)
{
    ShowError("引数が不足しています。使い方: AgentActions.Cli.exe <verb> <path>");
    return 2;
}

var verb = args[0].ToLowerInvariant() switch
{
    "review" => ActionVerb.ReviewFile,
    _ => (ActionVerb?)null,
};

if (verb is null)
{
    ShowError($"未対応の verb です: {args[0]}");
    return 2;
}

var targetPath = args[1];
if (!File.Exists(targetPath))
{
    ShowError($"対象ファイルが見つかりません: {targetPath}");
    return 3;
}

var spec = CommandBuilder.Build(new ActionRequest(verb.Value, targetPath));

// セキュリティ: UseShellExecute=true は WorkingDirectory(=右クリック対象のフォルダ)も
// 実行ファイル探索に使うため、裸のコマンド名のままでは対象フォルダに置かれた
// 偽 claude.exe を実行し得る。起動前に PATH から絶対パスへ解決する。
var resolvedExe = ResolveFromSystemPath(spec.FileName);
if (resolvedExe is null)
{
    ShowError($"{spec.FileName} が PATH に見つかりません。Claude Code CLI をインストールしてください。");
    return 4;
}

// UseShellExecute = true: コンソールアプリに新しいコンソール(既定ターミナル)を
// 割り当てるため。false だとレジストリ起動時にコンソール無しで裏起動してしまう。
var psi = new ProcessStartInfo
{
    FileName = resolvedExe,
    WorkingDirectory = spec.WorkingDirectory,
    UseShellExecute = true,
};
foreach (var arg in spec.Arguments)
{
    psi.ArgumentList.Add(arg);
}

try
{
    Process.Start(psi);
    return 0;
}
catch (Exception ex)
{
    ShowError($"エージェントの起動に失敗しました: {ex.Message}");
    return 1;
}

// PATH 環境変数のディレクトリだけを探索して実行ファイルの絶対パスを返す。
// カレントディレクトリ・WorkingDirectory は意図的に探索しない(偽 exe 対策)。
static string? ResolveFromSystemPath(string exeName)
{
    var pathValue = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
    foreach (var dir in pathValue.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
    {
        try
        {
            var candidate = Path.Combine(dir, exeName);
            if (File.Exists(candidate))
            {
                return Path.GetFullPath(candidate);
            }
        }
        catch (ArgumentException)
        {
            // PATH 内の不正なエントリは無視する
        }
    }
    return null;
}

// レジストリ起動ではコンソールが出ない/即閉じるため、エラーは MessageBox で通知する。
// UI フレームワーク依存を避け、最小依存の user32!MessageBoxW を P/Invoke で呼ぶ。
static void ShowError(string message)
{
    Console.Error.WriteLine(message);
    _ = NativeMethods.MessageBoxW(IntPtr.Zero, message, "Agent Actions", NativeMethods.MB_ICONERROR);
}

internal static class NativeMethods
{
    internal const uint MB_ICONERROR = 0x00000010;

    [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
    internal static extern int MessageBoxW(IntPtr hWnd, string text, string caption, uint type);
}
