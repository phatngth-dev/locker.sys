using LockSys.Cli.Application;
using System.CommandLine;

if (args.Contains("--version", StringComparer.Ordinal))
{
    Console.WriteLine(CliVersion.Display);
    return 0;
}

var application = new LockerHubApplication();
var rootCommand = new RootCommand("lockerhub operator CLI. Status: scaffold.");
rootCommand.SetAction(_ =>
{
    Console.WriteLine(application.RunRoot());
    return 0;
});

return rootCommand.Parse(args).Invoke();
