using System.Diagnostics;
using System.ComponentModel;
using System.Text.Json;
using RepoScanner.Core.Abstractions;
using RepoScanner.Core.Models;
using RepoScanner.Scanners.Processes;

namespace RepoScanner.Scanners.GitLeaks;

public sealed class GitLeaksScanner(
    IProcessRunner processRunner,
    GitLeaksOptions options)
    : IScanner
{
    public string Name => "GitLeaks";
    private const int MaxErrorLength = 1000;

    public async Task<ScanResult> ScanAsync(
        ScanRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(processRunner);
        ArgumentNullException.ThrowIfNull(options);

        var stopwatch = Stopwatch.StartNew();

        if (string.IsNullOrWhiteSpace(request.RepoPath))
        {
            return ScanResult.Failed(
                Name,
                "Repo path cannot be empty.",
                stopwatch.Elapsed);
        }

        if (!Directory.Exists(request.RepoPath))
        {
            return ScanResult.Failed(
                Name,
                $"Repo path '{request.RepoPath}' does not exist.",
                stopwatch.Elapsed);
        }

        string command = request.Mode switch
        {
            ScanMode.WorkingDirectory => "dir",
            ScanMode.GitHistory => "git",

            _ => throw new ArgumentException(
                "Invalid scan mode.", 
                nameof(request.Mode))
        };

        string repoPath = Path.GetFullPath(request.RepoPath);

        string[] arguments =
        [
            command,
            "--report-format", "json",
            "--report-path", "-",
            "--exit-code", GitLeaksOptions.ExitCode.ToString(),
            "--no-banner",
            "--redact",
            repoPath
        ];


        ProcessResult result = await processRunner
            .RunAsync(
                options.ExecutablePath,
                arguments,
                options.Timeout,
                cancellationToken);
    
        if (result.TimedOut)
        {
            return ScanResult.Failed(
                Name, 
                "Gitleaks scan timed out.", 
                stopwatch.Elapsed);
        }



    }

    
}