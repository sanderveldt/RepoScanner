namespace RepoScanner.Core.Models;

public sealed record ScanRequest
{
    public required string RepoPath { get; init; }
    public required ScanMode Mode { get; init; }
}