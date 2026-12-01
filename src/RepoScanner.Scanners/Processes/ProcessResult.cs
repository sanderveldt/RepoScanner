namespace RepoScanner.Scanners.Processes;

public sealed record ProcessResult
{
    // for process timeouts
    public const int KilledExitCode = -32;

    public required int ExitCode { get; init; }
    public string StandardOutput { get; init; } = string.Empty;
    public string StandardError { get; init; } = string.Empty;
    public required bool TimedOut { get; init; }
}