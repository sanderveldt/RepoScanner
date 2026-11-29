using System.Diagnostics.CodeAnalysis;

namespace RepoScanner.Core.Models;

public sealed class ScanResult
{
    public string ScannerName { get; }

    [MemberNotNullWhen(false, nameof(Error))]
    public bool Success { get; }

    public IReadOnlyList<Finding> Findings { get; }
    public TimeSpan Duration { get; }
    public string? Error { get; }

    public bool HasFindings => Findings.Count > 0;

    private ScanResult(
        string scannerName,
        bool success,
        IReadOnlyList<Finding> findings,
        TimeSpan duration,
        string? error)
    {
        ScannerName = scannerName;
        Success = success;
        Findings = findings;
        Duration = duration;
        Error = error;
    }

    public static ScanResult Succeeded(
        string scannerName,
        IReadOnlyList<Finding> findings,
        TimeSpan duration)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(scannerName);
        ArgumentNullException.ThrowIfNull(findings);

        return new ScanResult(
            scannerName,
            success: true,
            findings,
            duration,
            error: null);
    }

    public static ScanResult Failed(
        string scannerName,
        string error,
        TimeSpan duration)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(scannerName);
        ArgumentException.ThrowIfNullOrWhiteSpace(error);

        return new ScanResult(
            scannerName,
            success: false,
            findings: [],
            duration,
            error);
    }
    



}