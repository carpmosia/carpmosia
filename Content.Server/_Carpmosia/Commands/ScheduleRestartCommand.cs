using Content.Server.Administration;
using Content.Server.ServerUpdates;
using Content.Shared.Administration;
using Robust.Shared.Console;

namespace Content.Server.Commands;

[AdminCommand(AdminFlags.Debug)]
public sealed partial class ScheduleRestartCommand : LocalizedCommands
{
    [Dependency] private ServerUpdateManager _updateManager = default!;

    public override string Command => "schedulerestart";

    public override void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        _updateManager.ScheduleRestart();
    }
}
