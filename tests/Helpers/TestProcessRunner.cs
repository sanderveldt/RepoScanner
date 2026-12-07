using RepoScanner.Scanners.Processes;

namespace RepoScanner.Tests.Helpers;

internal sealed class TestProcessRunner(
    ProcessResult result) 
    : IProcessRunner
{
    public IReadOnlyList<string>? LastArguments { get; private set; } = Array.Empty<string>();

    public Task<ProcessResult> RunAsync(
        string fileName,
        IReadOnlyList<string> arguments,
        TimeSpan timeout,
        CancellationToken cancellationToken = default)
    {
        LastArguments = arguments;

        return Task.FromResult(result);
    }
}
