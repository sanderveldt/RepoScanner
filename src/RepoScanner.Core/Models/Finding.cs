namespace RepoScanner.Core.Models;

public sealed record Finding
{
    public required string RuleId { get; init; }
    public required string Description { get; init; }
    public required string FilePath { get; init; }
    public required int StartLine { get; init; }
    public required int EndLine { get; init; }
    public required string Fingerprint { get; init; }
    public string? Commit { get; init; }
    public string? Author { get; init; }
    public string? Date { get; init; }
    public GitIgnoreStatus GitIgnoreStatus { get; init; } 
        = GitIgnoreStatus.NotChecked;
}