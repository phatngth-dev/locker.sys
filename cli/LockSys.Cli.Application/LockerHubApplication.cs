namespace LockSys.Cli.Application;

/// <summary>
/// Business logic for the <c>lockerhub</c> operator CLI. The CLI host owns
/// argument parsing and console output only; command behavior lives here so
/// it can be unit tested without a console.
/// </summary>
public sealed class LockerHubApplication
{
    /// <summary>
    /// Command groups planned for the first CLI slice. Each maps one-to-one
    /// to documented platform API routes; none opens a door directly.
    /// </summary>
    public static IReadOnlyList<string> PlannedCommands { get; } =
    [
        "status",
        "devices",
        "lockers",
        "commands",
        "audit",
    ];

    public string RunRoot()
    {
        return "lockerhub scaffold: command catalog lands with the CLI implementation plan.";
    }
}
