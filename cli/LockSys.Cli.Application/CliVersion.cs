namespace LockSys.Cli.Application;

/// <summary>
/// Single source for the operator CLI product name and scaffold version.
/// The CLI host prints <see cref="Display"/> for <c>--version</c>.
/// </summary>
public static class CliVersion
{
    public const string ProductName = "lockerhub";

    public const string Version = "0.0.0-scaffold";

    public static string Display => $"{ProductName} {Version}";
}
