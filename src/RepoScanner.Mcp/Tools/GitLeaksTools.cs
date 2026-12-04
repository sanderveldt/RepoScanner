using System.ComponentModel;
using ModelContextProtocol.Server;
using RepoScanner.Core.Models;
using RepoScanner.Scanners.GitLeaks;

namespace RepoScanner.Mcp.Tools;

[McpServerToolType]
public sealed class GitLeaksTools(
    GitLeaksScanner gitLeaksScanner)
{
    [McpServerTool(Name = "scan_gitLeaks")]
    [Description("Scans a repo for secrets using GitLeaks.")]
    public Task<ScanResult> GitLeaksScanAsync(

        [Description("The path of the repo to scan.")]
        string repoPath,

        [Description("If true, scan the Git history. If False, scan the current directory.")]
        // scans current directory by default
        bool scanGitHistory = false,
        CancellationToken cancellationToken = default)
    {
        var request = new ScanRequest
        {
            RepoPath = repoPath,
            Mode = scanGitHistory 
                ? ScanMode.GitHistory 
                : ScanMode.WorkingDirectory
        };

        return gitLeaksScanner
            .ScanAsync(request, cancellationToken);
    }
}