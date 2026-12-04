using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RepoScanner.Scanners;
using RepoScanner.Scanners.GitLeaks;


var builder = Host.CreateApplicationBuilder(args);

// Keeps only MCP messages in stdout for the client, sends all log output to stderr
builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});

builder.Services
    .AddScanners(new GitLeaksOptions());

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();
