using LockSys.LockerSim.VirtualController;
using Xunit;

namespace LockSys.Unit.Tests.Simulator;

public sealed class CompartmentStateMachineTests
{
    [Fact]
    public void Valid_unlock_moves_closed_empty_to_command_pending_then_open_empty_on_door_report()
    {
        var sm = new CompartmentStateMachine();
        Assert.Equal(CompartmentState.ClosedEmpty, sm.State);
        Assert.True(sm.AcceptUnlockCommand("cmd-1"));
        Assert.Equal(CompartmentState.CommandPending, sm.State);
        sm.ReportDoorOpened();
        Assert.Equal(CompartmentState.OpenEmpty, sm.State);
    }

    [Fact]
    public void Duplicate_command_id_actuates_once()
    {
        var sm = new CompartmentStateMachine();
        Assert.True(sm.AcceptUnlockCommand("cmd-1"));
        sm.ReportDoorOpened();
        sm.ReportDoorClosed(occupied: false);
        Assert.False(sm.AcceptUnlockCommand("cmd-1"));
        Assert.Equal(CompartmentState.ClosedEmpty, sm.State);
    }
}
