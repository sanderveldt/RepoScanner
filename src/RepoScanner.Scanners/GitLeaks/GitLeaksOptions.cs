namespace RepoScanner.Scanners.GitLeaks;

public sealed record GitLeaksOptions
{
    public string ExecutablePath { get; init; } = "gitleaks";
    public TimeSpan Timeout { get; init; } = TimeSpan.FromMinutes(5);
    
    // Gitleaks returns 1 for both leaks found and errors by default
    // Custom exit code to be passed via --exit-code so leaks get separated
    // dont change this to 0, 1 or 126+
    public const int ExitCode = 32;
}