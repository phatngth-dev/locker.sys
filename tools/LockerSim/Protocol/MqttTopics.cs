namespace LockSys.LockerSim.Protocol;

public static class MqttTopics
{
    public const string Root = "locksys";

    public static string Telemetry(string tenantId, string facilityId, string lockerId) =>
        $"{Root}/{tenantId}/{facilityId}/{lockerId}/telemetry";

    public static string State(string tenantId, string facilityId, string lockerId) =>
        $"{Root}/{tenantId}/{facilityId}/{lockerId}/state";

    public static string Command(string tenantId, string facilityId, string lockerId) =>
        $"{Root}/{tenantId}/{facilityId}/{lockerId}/command";

    public static string Ack(string tenantId, string facilityId, string lockerId) =>
        $"{Root}/{tenantId}/{facilityId}/{lockerId}/ack";
}
