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

        ProcessResult result;
        try
        {
            result = await processRunner
                .RunAsync(
                    options.ExecutablePath,
                    arguments,
                    options.Timeout,
                    cancellationToken); 
        }
        catch (Win32Exception ex)
        {
            return ScanResult.Failed(
                Name,
                $"Gitleaks scan failed to start: {ex.Message}", 
                stopwatch.Elapsed);
        }
        
        if (result.TimedOut)
        {
            return ScanResult.Failed(
                Name, 
                "Gitleaks scan timed out.", 
                stopwatch.Elapsed);
        }

        if (result.ExitCode is not (0 or GitLeaksOptions.ExitCode))
        {
            string detail = result.StandardError.Trim();

            if (detail.Length > MaxErrorLength)
            {
                detail = detail[..MaxErrorLength] + "...";
            }

            string errorMessage = "Gitleaks scan failed with exit code " +
                                 $"'{result.ExitCode}'. {detail}";
            
            return ScanResult.Failed(
                Name, 
                errorMessage, 
                stopwatch.Elapsed); 
        }

        if (string.IsNullOrWhiteSpace(result.StandardOutput))
        {
            return ScanResult.Failed(
                Name, 
                "Gitleaks scan returned no report.", 
                stopwatch.Elapsed);
        }

        try
        {
            var findings = GitLeaksReportParser
                .ParseReport(result.StandardOutput, repoPath);
            
            if (result.ExitCode == GitLeaksOptions.ExitCode 
                && findings.Count == 0)
            {
                return ScanResult.Failed(
                    Name, 
                    "Gitleaks scan found leaks but returned no findings.", 
                    stopwatch.Elapsed);
            }

            if (request.Mode == ScanMode.WorkingDirectory)
            {
                var updatedFindings = new List<Finding>();

                foreach (var finding in findings)
                {
                    GitIgnoreStatus ignoreStatus = GitIgnoreStatus.CouldNotCheck;

                    try
                    {
                        var ignoreResult = await processRunner
                            .RunAsync(
                                "git",
                                ["-C", repoPath, "check-ignore", "-q", "--", finding.FilePath],
                                TimeSpan.FromSeconds(10),
                                cancellationToken);
                        
                        if (ignoreResult.ExitCode == 0)
                        {
                            ignoreStatus = GitIgnoreStatus.Ignored;
                        }

                        if (ignoreResult.ExitCode == 1)
                        {
                            ignoreStatus = GitIgnoreStatus.NotIgnored;
                        }
                    }
                    catch (Win32Exception)
                    {
                        // Could not check, so keeps ignoreStatus as CouldNotCheck
                    }

                    updatedFindings.Add(
                        finding with 
                    { 
                        GitIgnoreStatus = ignoreStatus 
                    });
                }

                findings = updatedFindings;
            }

            return ScanResult.Succeeded(
                Name, 
                findings, 
                stopwatch.Elapsed);
        }
        catch (JsonException)
        {
            return ScanResult.Failed(
                Name, "Gitleaks returned invalid JSON.", stopwatch.Elapsed);
        } 
    }
}