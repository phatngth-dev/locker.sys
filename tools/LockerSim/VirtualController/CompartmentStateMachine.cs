namespace LockSys.LockerSim.VirtualController;

public enum CompartmentState
{
    ClosedEmpty,
    ClosedOccupied,
    OpenEmpty,
    OpenOccupied,
    CommandPending,
    DoorFault,
}

public sealed class CompartmentStateMachine
{
    private readonly HashSet<string> _seenCommandIds = new(StringComparer.Ordinal);

    public CompartmentState State { get; private set; } = CompartmentState.ClosedEmpty;

    public bool AcceptUnlockCommand(string commandId)
    {
        if (!_seenCommandIds.Add(commandId))
        {
            return false;
        }

        State = CompartmentState.CommandPending;
        return true;
    }

    public void ReportDoorOpened()
    {
        if (State != CompartmentState.CommandPending)
        {
            return;
        }

        State = CompartmentState.OpenEmpty;
    }

    public void ReportDoorClosed(bool occupied)
    {
        if (State is not (CompartmentState.OpenEmpty or CompartmentState.OpenOccupied or CompartmentState.CommandPending))
        {
            return;
        }

        State = occupied ? CompartmentState.ClosedOccupied : CompartmentState.ClosedEmpty;
    }

    public void ReportFault() => State = CompartmentState.DoorFault;
}
