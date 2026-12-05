namespace RepoScanner.Core.Models;

public enum GitIgnoreStatus
{
    NotChecked = 0,
    NotIgnored = 1,
    Ignored = 2,
    CouldNotCheck = 3
}