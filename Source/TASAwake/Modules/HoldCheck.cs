using Celeste;
using Celeste.Mod.AxiomeToolbox.Integration;
using Monocle;

namespace Celeste.Mod.AxiomeToolbox.TASAwake;

public class HoldCheck {

    private const string LogTag = "AxiomeTB/TASAwake";

    public int    MinFrames  { get; }
    public int    MaxFrames  { get; }
    public string TooShortId { get; }
    public string TooLongId  { get; }
    public string Name       { get; }

    private int _heldFrames = -1;

    public HoldCheck(int minFrames, int maxFrames,
                     string tooShortId, string tooLongId, string name) {
        MinFrames  = minFrames;
        MaxFrames  = maxFrames;
        TooShortId = tooShortId;
        TooLongId  = tooLongId;
        Name       = name;
    }

    // Call from the action hook after orig().
    public void OnActionFired() {
        _heldFrames = 0;
        Logger.Log(LogLevel.Info, LogTag, $"[{Name}] HoldCheck started");
    }

    // Call each frame from post-orig OnEngineUpdate.
    public void UpdateHold(VirtualButton button) {
        if (_heldFrames < 0) return;

        if (button.Released) {
            int n = _heldFrames;
            Logger.Log(LogLevel.Info, LogTag, $"[{Name}] released heldFrames={n} window=[{MinFrames},{MaxFrames}]");
            bool fixed_ = MinFrames == MaxFrames;
            if (n < MinFrames) {
                string suffix = fixed_ ? $" ({n}f)" : $" (-{MinFrames - n}f)";
                NotificationUtils.Show(Dialog.Clean(TooShortId) + suffix);
            } else if (n > MaxFrames) {
                string suffix = fixed_ ? $" ({n}f)" : $" (+{n - MaxFrames}f)";
                NotificationUtils.Show(Dialog.Clean(TooLongId) + suffix);
            }
            _heldFrames = -1;
        } else {
            _heldFrames++;
        }
    }

    public void Reset() {
        _heldFrames = -1;
    }
}
