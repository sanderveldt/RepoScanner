namespace RepoScanner.Scanners.GitLeaks;

internal sealed record GitLeaksReportItem
{
    // named RuleID because it needs to match GitLeaks JSON report property name
    public string RuleID { get; init; } = string.Empty; 
    public string Description { get; init; } = string.Empty;
    public string File { get; init; } = string.Empty;
    public int StartLine { get; init; }
    public int EndLine { get; init; }
    public string Fingerprint { get; init; } = string.Empty;

    public string? Commit { get; init; }
    public string? Author { get; init; }
    public string? Date { get; init; }
}