using Celeste;
using Celeste.Mod.AxiomeToolbox.Integration;
using Monocle;

namespace Celeste.Mod.AxiomeToolbox.TASAwake;

public class FrameWindowCheck {

    private const string LogTag = "AxiomeTB/TASAwake";

    public int    MinFrame   { get; }
    public int    MaxFrame   { get; }
    public string TooEarlyId { get; }
    public string TooLateId  { get; }
    public string Name       { get; }

    public FrameWindowCheck(int minFrame, int maxFrame,
                            string tooEarlyId, string tooLateId, string name) {
        MinFrame   = minFrame;
        MaxFrame   = maxFrame;
        TooEarlyId = tooEarlyId;
        TooLateId  = tooLateId;
        Name       = name;
    }

    // Call from the action hook after orig(), passing the current frame counter.
    public void OnActionFired(int frame) {
        Logger.Log(LogLevel.Info, LogTag,
            $"[{Name}] FrameWindowCheck frame={frame} window=[{MinFrame},{MaxFrame}]");
        if (frame < MinFrame)
            NotificationUtils.Show(Dialog.Clean(TooEarlyId) + $" (-{MinFrame - frame}f)");
        else if (frame > MaxFrame)
            NotificationUtils.Show(Dialog.Clean(TooLateId) + $" (+{frame - MaxFrame}f)");
    }

    public void Reset() { }
}
