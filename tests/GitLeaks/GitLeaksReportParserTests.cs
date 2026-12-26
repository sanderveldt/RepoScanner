using System.Text.Json;
using RepoScanner.Core.Models;
using RepoScanner.Scanners.GitLeaks;

namespace RepoScanner.Tests.GitLeaks;

public class GitLeaksReportParserTests
{
    [Fact]
    public void ParseReport_WhenValidReport_MapsFindings()
    {
        var repoPath = Path.GetTempPath();
        var json = """
            [
                {
                    "RuleID": "generic-api-key",
                    "Description": "Generic API Key",
                    "File": "src/config.json",
                    "StartLine": 30,
                    "EndLine": 32,
                    "Fingerprint": "example-fingerprint",
                    "Commit": "Test Commit",
                    "Author": "Test Author",
                    "Date": "2026-01-15T12:00:00Z"
                }
            ]
            """;

        var findings = GitLeaksReportParser
            .ParseReport(json, repoPath);
        var finding = findings[0];

        Assert.Single(findings);
        Assert.Equal("generic-api-key", finding.RuleId);
        Assert.Equal("Generic API Key", finding.Description);
        Assert.Equal("src/config.json", finding.FilePath);
        Assert.Equal(30, finding.StartLine);
        Assert.Equal(32, finding.EndLine);
        Assert.Equal("example-fingerprint", finding.Fingerprint);
        Assert.Equal("Test Commit", finding.Commit);
        Assert.Equal("Test Author", finding.Author);
        Assert.Equal("2026-01-15T12:00:00Z", finding.Date);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("[]")]
    [InlineData("null")]
    public void ParseReport_WhenEmptyReport_ReturnsNoFindings(
        string json)
    {
        var repoPath = Path.GetTempPath();

        var findings = GitLeaksReportParser
            .ParseReport(json, repoPath);

        Assert.Empty(findings);
    }

    [Fact]
    public void ParseReport_WhenInvalid_ThrowJsonException()
    {
        var repoPath = Path.GetTempPath();
        var json = "invalid json";

        Action act = () => GitLeaksReportParser
            .ParseReport(json, repoPath);

        Assert.Throws<JsonException>(act);
    }

    [Fact]
    public void ParseReport_WithMultipleFindings_ReturnsAllFindings()
    {
        var repoPath = Path.GetTempPath();
        var json = """
            [
                {
                    "RuleID": "generic-api-key",
                    "File": "src/config.json"
                },
                {
                    "RuleID": "private-key",
                    "File": "src/private.json"
                }
            ]
            """;
        
        var findings = GitLeaksReportParser
            .ParseReport(json, repoPath);
        var finding1 = findings[0];
        var finding2 = findings[1];

        Assert.NotEmpty(findings);
        Assert.Equal("generic-api-key",finding1.RuleId);
        Assert.Equal("src/config.json", finding1.FilePath);
        Assert.Equal("private-key", finding2.RuleId);
        Assert.Equal("src/private.json", finding2.FilePath);
    }

    [Fact]
    public void ParseReport_WhenPathHasBackslashes_NormalizesPath()
    {
        var repoPath = Path.GetTempPath();
        var json = """
            [
                {
                    "File": "src\\settings\\config.json"
                }
            ]
            """;
        
        var findings = GitLeaksReportParser
            .ParseReport(json, repoPath);
        var finding = findings[0];

        Assert.Single(findings);
        Assert.Equal(
            "src/settings/config.json", 
            finding.FilePath); 
    }
}