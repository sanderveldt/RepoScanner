using RepoScanner.Core.Models;

namespace RepoScanner.Core.Abstractions;

public interface IScanner
{
    string Name { get; }

    Task<ScanResult> ScanAsync(
        ScanRequest request,
        CancellationToken cancellationToken = default);
}