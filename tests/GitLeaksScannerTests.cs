using RepoScanner.Core.Models;
using RepoScanner.Scanners.GitLeaks;
using RepoScanner.Scanners.Processes;
using RepoScanner.Tests.Helpers;

public class GitLeaksScannerTests
{
    [Fact]
    public async Task WorkingDirectoryModeReturnsCorrectArguments()
    {
        var repoPath = Path.GetTempPath();
        var runner = new TestProcessRunner(
            new ProcessResult
            {
                ExitCode = 0,
                StandardOutput = "[]",
                TimedOut = false
            });

        var scanner = new GitLeaksScanner(
            runner,
            new GitLeaksOptions());
        
        var result = await scanner
            .ScanAsync(new ScanRequest
            {
                RepoPath = repoPath,
                Mode = ScanMode.WorkingDirectory
            });
        
        string[] expectedArguments =
        [
            "dir",
            "--report-format", "json",
            "--report-path", "-",
            "--exit-code", GitLeaksOptions.ExitCode.ToString(),
            "--no-banner",
            "--redact",
            repoPath
        ];

        Assert.NotNull(runner.LastArguments);
        Assert.Equal(
            expectedArguments, 
            runner.LastArguments);
    }

    [Fact]
    public async Task GitHistoryModeReturnsCorrectArguments()
    {
        var repoPath = Path.GetTempPath();
        var runner = new TestProcessRunner(
            new ProcessResult
            {
                ExitCode = 0,
                StandardOutput = "[]",
                TimedOut = false
            });

        var scanner = new GitLeaksScanner(
            runner,
            new GitLeaksOptions());
        
        var result = await scanner
            .ScanAsync(new ScanRequest
            {
                RepoPath = repoPath,
                Mode = ScanMode.GitHistory
            });
        
        string[] expectedArguments =
        [
            "git",
            "--report-format", "json",
            "--report-path", "-",
            "--exit-code", GitLeaksOptions.ExitCode.ToString(),
            "--no-banner",
            "--redact",
            repoPath
        ];

        Assert.NotNull(runner.LastArguments);
        Assert.Equal(
            expectedArguments, 
            runner.LastArguments);
    }

    [Fact]
    public async Task ExitCodeZeroWithEmptyReportReturnsNoFindings()
    {
        var runner = new TestProcessRunner(
            new ProcessResult
        {
            ExitCode = 0,
            StandardOutput = "[]",
            TimedOut = false
        });

        var scanner = new GitLeaksScanner(
            runner, 
            new GitLeaksOptions());

        var result = await scanner
            .ScanAsync(new ScanRequest
        {
            RepoPath = Path.GetTempPath(),
            Mode = ScanMode.GitHistory
        });

        Assert.True(result.Success);
        Assert.Empty(result.Findings);
    }

    [Fact]
    public async Task KilledExitCodeReturnsFailedResult()
    {
        var runner = new TestProcessRunner(
            new ProcessResult
            {
                ExitCode = ProcessResult.KilledExitCode,
                StandardOutput = "[]",
                TimedOut = true
            });

        var scanner = new GitLeaksScanner(
            runner,
            new GitLeaksOptions());
        
        var result = await scanner
            .ScanAsync(new ScanRequest
            {
                RepoPath = Path.GetTempPath(),
                Mode = ScanMode.GitHistory
            });

        Assert.False(result.Success);
        Assert.Equal(
            "Gitleaks scan timed out.", 
            result.Error);
    }






}