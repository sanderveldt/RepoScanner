using RepoScanner.Core.Models;
using RepoScanner.Scanners.GitLeaks;
using RepoScanner.Scanners.Processes;

public class GitLeaksScannerTests
{
    [Fact]
    public async Task ExitCodeZeroWithEmptyReportReturnsNoFindings()
    {
        var runner = new StubProcessRunner(new ProcessResult
        {
            ExitCode = 0,
            StandardOutput = "[]",
            TimedOut = false
        });
        var scanner = new GitLeaksScanner(runner, new GitLeaksOptions());

        var result = await scanner.ScanAsync(new ScanRequest
        {
            RepoPath = Path.GetTempPath(),
            Mode = ScanMode.GitHistory
        });

        Assert.True(result.Success);
        Assert.Empty(result.Findings);
    }

    private sealed class StubProcessRunner(ProcessResult result) : IProcessRunner
    {
        public Task<ProcessResult> RunAsync(
            string fileName,
            IReadOnlyList<string> arguments,
            TimeSpan timeout,
            CancellationToken cancellationToken = default)
            => Task.FromResult(result);
    }
}
