using System.Xml.Linq;
using Xunit;

namespace LockSys.Architecture.Tests;

public sealed class DependencyRuleTests
{
    private static readonly string[] KernelModules =
    [
        "Tenants",
        "Facilities",
        "AssignmentEngine",
        "AccessCredentials",
        "IdentityUsers",
        "PricingPlans",
    ];

    private static readonly string[] CustodyAndSupportModules =
    [
        "Parcels",
        "ItAssets",
        "Evidence",
        "Keys",
        "Rentals",
        "Billing",
        "Maintenance",
        "Notifications",
        "Integrations",
    ];

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Directory.Packages.props")))
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? throw new InvalidOperationException("Repository root not found.");
    }

    private static IReadOnlyList<string> CsprojFiles(string relativeDirectory)
    {
        var directory = Path.Combine(RepoRoot(), relativeDirectory);
        return Directory.Exists(directory)
            ? Directory.GetFiles(directory, "*.csproj", SearchOption.AllDirectories)
                .OrderBy(path => path, StringComparer.Ordinal)
                .ToArray()
            : [];
    }

    private static IReadOnlyList<string> ProjectReferencePaths(string csprojPath)
    {
        var document = XDocument.Load(csprojPath);
        var directory = Path.GetDirectoryName(csprojPath)!;
        return document.Descendants("ProjectReference")
            .Select(element => element.Attribute("Include")?.Value)
            .Where(include => !string.IsNullOrWhiteSpace(include))
            .Select(include => Path.GetFullPath(Path.Combine(directory, include!.Replace('\\', '/'))))
            .ToArray();
    }

    private static string? ModuleNameForProject(string path)
    {
        var file = Path.GetFileNameWithoutExtension(path);
        const string prefix = "LockSys.Modules.";
        if (!file.StartsWith(prefix, StringComparison.Ordinal))
        {
            return null;
        }

        var rest = file[prefix.Length..];
        foreach (var suffix in new[] { ".Contracts", ".Device" })
        {
            if (rest.EndsWith(suffix, StringComparison.Ordinal))
            {
                rest = rest[..^suffix.Length];
            }
        }

        return rest;
    }

    [Fact]
    public void Kernel_projects_reference_zero_custody_or_support_modules()
    {
        var violations = new List<string>();
        foreach (var csproj in CsprojFiles("src/Modules"))
        {
            var module = ModuleNameForProject(csproj);
            if (module is null || !KernelModules.Contains(module, StringComparer.Ordinal))
            {
                continue;
            }

            foreach (var reference in ProjectReferencePaths(csproj))
            {
                var referencedModule = ModuleNameForProject(reference);
                if (referencedModule is not null &&
                    CustodyAndSupportModules.Contains(referencedModule, StringComparer.Ordinal))
                {
                    violations.Add($"{Path.GetFileName(csproj)} -> {Path.GetFileName(reference)}");
                }
            }
        }

        Assert.Empty(violations);
    }

    [Fact]
    public void Custody_and_support_projects_reference_only_kernel_contracts_or_own_module()
    {
        var violations = new List<string>();
        foreach (var csproj in CsprojFiles("src/Modules"))
        {
            var module = ModuleNameForProject(csproj);
            if (module is null || !CustodyAndSupportModules.Contains(module, StringComparer.Ordinal))
            {
                continue;
            }

            foreach (var reference in ProjectReferencePaths(csproj))
            {
                var referencedModule = ModuleNameForProject(reference);
                if (referencedModule is null || referencedModule == module)
                {
                    continue;
                }

                var isKernelContract = KernelModules.Contains(referencedModule, StringComparer.Ordinal) &&
                    Path.GetFileName(reference).EndsWith(".Contracts.csproj", StringComparison.Ordinal);
                if (!isKernelContract)
                {
                    violations.Add($"{Path.GetFileName(csproj)} -> {Path.GetFileName(reference)}");
                }
            }
        }

        Assert.Empty(violations);
    }

    [Fact]
    public void Surface_projects_reference_only_module_contracts()
    {
        var violations = new List<string>();
        foreach (var csproj in CsprojFiles("src/Surfaces"))
        {
            foreach (var reference in ProjectReferencePaths(csproj))
            {
                var relative = Path.GetRelativePath(RepoRoot(), reference).Replace('\\', '/');
                if (relative.StartsWith("src/Modules/", StringComparison.Ordinal))
                {
                    var file = Path.GetFileName(reference);
                    if (!file.EndsWith(".Contracts.csproj", StringComparison.Ordinal))
                    {
                        violations.Add($"{Path.GetFileName(csproj)} -> {relative}");
                    }
                }

                if (relative.StartsWith("src/BuildingBlocks/", StringComparison.Ordinal) &&
                    (relative.Contains(".Persistence/", StringComparison.Ordinal) ||
                     relative.Contains(".Messaging/", StringComparison.Ordinal) ||
                     relative.Contains(".Testing/", StringComparison.Ordinal)))
                {
                    violations.Add($"{Path.GetFileName(csproj)} -> {relative}");
                }
            }
        }

        Assert.Empty(violations);
    }

    [Fact]
    public void Only_device_adapter_projects_reference_mqttnet()
    {
        var violations = new List<string>();
        foreach (var csproj in CsprojFiles("src"))
        {
            var document = XDocument.Load(csproj);
            var referencesMqttnet = document.Descendants("PackageReference")
                .Any(element => string.Equals(element.Attribute("Include")?.Value, "MQTTnet", StringComparison.OrdinalIgnoreCase));
            if (!referencesMqttnet)
            {
                continue;
            }

            if (!Path.GetFileName(csproj).EndsWith(".Device.csproj", StringComparison.Ordinal))
            {
                violations.Add(Path.GetRelativePath(RepoRoot(), csproj).Replace('\\', '/'));
            }
        }

        Assert.Empty(violations);
    }

    [Fact]
    public void Module_reference_graph_is_acyclic()
    {
        var edges = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        var projectPaths = CsprojFiles("src/Modules")
            .ToDictionary(path => path, path => Path.GetFullPath(path), StringComparer.Ordinal);

        foreach (var csproj in projectPaths.Keys)
        {
            var target = Path.GetFullPath(csproj);
            edges[target] = ProjectReferencePaths(csproj)
                .Where(projectPaths.Values.Contains)
                .Select(path => Path.GetFullPath(path))
                .ToHashSet(StringComparer.Ordinal);
        }

        var visiting = new HashSet<string>(StringComparer.Ordinal);
        var visited = new HashSet<string>(StringComparer.Ordinal);
        var cycles = new List<string>();

        void Visit(string node, Stack<string> path)
        {
            if (visited.Contains(node))
            {
                return;
            }

            if (!visiting.Add(node))
            {
                cycles.Add(string.Join(" -> ", path.Append(node).Select(Path.GetFileName)));
                return;
            }

            path.Push(node);
            foreach (var next in edges.GetValueOrDefault(node) ?? [])
            {
                Visit(next, path);
            }

            path.Pop();
            visiting.Remove(node);
            visited.Add(node);
        }

        foreach (var node in edges.Keys)
        {
            Visit(node, new Stack<string>());
        }

        Assert.Empty(cycles);
    }
}
