using System.Text.Json;
using Json.Schema;
using Xunit;

namespace LockSys.Contract.Tests;

public sealed class SchemaValidationTests
{
    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Directory.Packages.props")))
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? throw new InvalidOperationException("Repository root not found.");
    }

    private static EvaluationResults Validate(string schemaPath, string payloadJson)
    {
        var schema = JsonSchema.FromText(File.ReadAllText(Path.Combine(RepoRoot(), schemaPath)));
        using var doc = JsonDocument.Parse(payloadJson);
        return schema.Evaluate(doc.RootElement, new EvaluationOptions { OutputFormat = OutputFormat.List });
    }

    [Fact]
    public void Command_schema_rejects_missing_commandId()
    {
        var result = Validate(
            "contracts/mqtt/command.schema.json",
            """{"commandType":"CMD-01","tenantId":"t1","facilityId":"f1","lockerId":"l1","schemaVersion":1}""");
        Assert.False(result.IsValid);
    }

    [Fact]
    public void Ack_schema_accepts_rejected_with_reason()
    {
        var result = Validate(
            "contracts/mqtt/ack.schema.json",
            """{"eventId":"e1","eventType":"EVT-01","commandId":"c1","correlationId":"cor1","tenantId":"t1","facilityId":"f1","lockerId":"l1","outcome":"rejected","reason":"expired","schemaVersion":1}""");
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Event_envelope_requires_all_core_fields()
    {
        var result = Validate(
            "contracts/events/event-envelope.schema.json",
            """{"eventId":"e1","eventType":"EVT-01"}""");
        Assert.False(result.IsValid);
    }
}
