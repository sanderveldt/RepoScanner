using System.Text.Json;
using RepoScanner.Core.Models;

namespace RepoScanner.Scanners.GitLeaks;

internal static class GitLeaksReportParser
{
    public static IReadOnlyList<Finding> ParseReport(
        string json,
        string repoRoot)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        var items = JsonSerializer
            .Deserialize<List<GitLeaksReportItem>>(json)
            ?? [];
        
        return items.Select(item => 
            MapToFinding(item, repoRoot)).ToList();
    }

    private static Finding MapToFinding(
        GitLeaksReportItem item,
        string repoRoot) 
        => new()
        {
            RuleId = item.RuleID,
            Description = item.Description,
            FilePath = ToRelativePath(item.FilePath, repoRoot),
            StartLine = item.StartLine,
            EndLine = item.EndLine,
            Match = item.Match,
            Fingerprint = item.Fingerprint,
            Commit = item.Commit,
            Author = item.Author,
            Date = item.Date
        };
    
    private static string ToRelativePath(
        string filePath, 
        string repoRoot)
    {
        string path = filePath;

        if (Path.IsPathRooted(path))
        {
            path = Path.GetRelativePath(repoRoot, path);
        }

        return path.Replace('\\', '/');
    }

}