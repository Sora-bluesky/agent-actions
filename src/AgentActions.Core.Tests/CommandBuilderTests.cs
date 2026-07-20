using AgentActions.Core;

namespace AgentActions.Core.Tests;

public class CommandBuilderTests
{
    [Theory]
    [InlineData(@"C:\work\sample.md", @"C:\work", "sample.md")]
    [InlineData(@"C:\my docs\read me.md", @"C:\my docs", "read me.md")]                // 空白
    [InlineData(@"C:\プロジェクト\指示書.md", @"C:\プロジェクト", "指示書.md")]         // 日本語
    [InlineData(@"C:\notes\memo #1.md", @"C:\notes", "memo #1.md")]                    // #(URI なら要エンコードだがレジストリ経路では素通し)
    public void Build_ReviewFile_SetsCwdToParentAndReferencesFileName(
        string targetPath, string expectedDir, string expectedFileName)
    {
        var spec = CommandBuilder.Build(new ActionRequest(ActionVerb.ReviewFile, targetPath));

        Assert.Equal("claude.exe", spec.FileName);
        Assert.Equal(expectedDir, spec.WorkingDirectory);
        Assert.Equal([CommandBuilder.BuildReviewPrompt(expectedFileName)], spec.Arguments);
    }

    [Fact]
    public void Build_ReviewFile_PromptContainsAtReference()
    {
        var spec = CommandBuilder.Build(new ActionRequest(ActionVerb.ReviewFile, @"C:\work\sample.md"));

        var prompt = spec.Arguments[^1];
        Assert.StartsWith("@sample.md", prompt);
    }

    [Fact]
    public void Build_RelativePath_IsNormalizedToFullPath()
    {
        var spec = CommandBuilder.Build(new ActionRequest(ActionVerb.ReviewFile, "sample.md"));

        Assert.True(Path.IsPathRooted(spec.WorkingDirectory));
    }
}
