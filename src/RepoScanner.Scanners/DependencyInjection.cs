using Microsoft.Extensions.DependencyInjection;
using RepoScanner.Core.Abstractions;
using RepoScanner.Scanners.Processes;
using RepoScanner.Scanners.GitLeaks;

namespace RepoScanner.Scanners;

public static class DependencyInjection
{
    public static IServiceCollection AddScanners(
        this IServiceCollection services,
        GitLeaksOptions gitLeaksOptions)
    {
        services.AddSingleton<IProcessRunner, ProcessRunner>();
        services.AddSingleton<GitLeaksOptions>(gitLeaksOptions);
        services.AddTransient<IScanner, GitLeaksScanner>();

        using var provider = services.BuildServiceProvider();

        var scanner = provider.GetRequiredService<IScanner>();

        return services;    
    }
}