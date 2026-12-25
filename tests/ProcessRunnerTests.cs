using RepoScanner.Scanners.Processes;

namespace RepoScanner.Tests;

public class ProcessRunnerTests
{
    [Fact]
    public async Task RunAsync_WhenCalled_ReturnsExpectedProcessResult()
    {
        var processRunner = new ProcessRunner();
        string[] arguments = ["--version"];

        var result = await processRunner
            .RunAsync(
                "git",
                arguments,
                TimeSpan.FromSeconds(10));
        
        Assert.Equal(0, result.ExitCode);
        Assert.False(result.TimedOut);
        Assert.Empty(result.StandardError);
        Assert.StartsWith(
            "git version", 
            result.StandardOutput);
    }

    [Fact]
    public async Task RunAsync_WhenTimedOut_ReturnsTimedOutProcessResult()
    {
        var processRunner = new ProcessRunner();
        string[] arguments = ["--version"];

        var result = await processRunner
            .RunAsync(
                "git",
                arguments,
                TimeSpan.FromMilliseconds(1));
        
        Assert.Empty(result.StandardError);
        Assert.True(result.TimedOut);
        Assert.Equal(
            ProcessResult.KilledExitCode, 
            result.ExitCode);
    }

    [Fact]
    public async Task RunAsync_WhenCancelled_ThrowsOperationCanceledException()
    {
        var processRunner = new ProcessRunner();
        string[] arguments = ["--version"];
        using var tokenSource = new CancellationTokenSource();
        var cancelToken = tokenSource.Token;

        var task = processRunner
            .RunAsync(
                "git",
                arguments,
                TimeSpan.FromSeconds(10),
                cancelToken);
        tokenSource.Cancel();

        Func<Task> act = () => task;

        var exception = await Assert
            .ThrowsAnyAsync<OperationCanceledException>(act);
        Assert.Equal(cancelToken, exception.CancellationToken);
        Assert.True(task.IsCanceled);
    }

}