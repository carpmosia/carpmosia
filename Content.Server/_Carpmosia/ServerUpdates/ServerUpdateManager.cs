namespace Content.Server.ServerUpdates;

public sealed partial class ServerUpdateManager
{
    public void ScheduleRestart()
    {
        _updateOnRoundEnd = true;
    }
}
