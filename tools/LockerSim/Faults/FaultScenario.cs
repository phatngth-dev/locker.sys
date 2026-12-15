namespace LockSys.LockerSim.Faults;

public enum FaultType
{
    DropAck,
    DropReport,
    DelayAck,
    DuplicateCommand,
    DuplicateAck,
    WrongCompartment,
    Jam,
    Tamper,
    OccupancyMismatch,
    ExpiredCommand,
    ClockSkew,
    Disconnect,
    PowerLoss,
    ReconnectStorm,
}

public sealed record FaultScenario(string ScenarioId, string TargetLockerId, FaultType Fault, int DelayMilliseconds = 0, int? Seed = null);
