using Celeste;
using Celeste.Mod.AxiomeToolbox.Integration;
using Monocle;

namespace Celeste.Mod.AxiomeToolbox.TASAwake;

public class DirectionCheck {

    private const string LogTag = "AxiomeTB/TASAwake";

    public enum Axis { MoveX, MoveY }

    public Axis   CheckAxis     { get; }
    public int    ForbiddenSign { get; }  // +1 = down/right forbidden, -1 = up/left forbidden
    public string AlertId       { get; }
    public string Name          { get; }

    public DirectionCheck(Axis axis, int forbiddenSign, string alertId, string name) {
        CheckAxis     = axis;
        ForbiddenSign = forbiddenSign;
        AlertId       = alertId;
        Name          = name;
    }

    // Call from the action hook after orig().
    public void OnActionFired() {
        int val = CheckAxis == Axis.MoveX ? Input.MoveX.Value : Input.MoveY.Value;
        Logger.Log(LogLevel.Info, LogTag,
            $"[{Name}] DirectionCheck {CheckAxis}={val} forbiddenSign={ForbiddenSign}");
        if (val * ForbiddenSign > 0)
            NotificationUtils.Show(Dialog.Clean(AlertId));
    }
}
