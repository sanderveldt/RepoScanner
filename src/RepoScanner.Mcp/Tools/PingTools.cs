using System.ComponentModel;
using ModelContextProtocol.Server;

namespace RepoScanner.Mcp.Tools;

[McpServerToolType]
public static class PingTools
{
    [McpServerTool(Name = "ping")]
    [Description("Checks if the RepoScanner services is running.")]
    public static string Ping() => "pong";
}