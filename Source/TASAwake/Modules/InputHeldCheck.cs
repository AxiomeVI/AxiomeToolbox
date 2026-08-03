using Celeste;
using Celeste.Mod.AxiomeToolbox.Integration;
using Monocle;

namespace Celeste.Mod.AxiomeToolbox.TASAwake;

public class InputHeldCheck {

    private const string LogTag = "AxiomeTB/TASAwake";

    public string NotHeldId { get; }
    public string Name      { get; }

    public InputHeldCheck(string notHeldId, string name) {
        NotHeldId = notHeldId;
        Name      = name;
    }

    // Call from the subsequent action hook after orig().
    public void OnActionFired(VirtualButton button) {
        Logger.Log(LogLevel.Info, LogTag,
            $"[{Name}] InputHeldCheck check={button.Check} released={button.Released}");
        if (!button.Check && !button.Released)
            NotificationUtils.Show(Dialog.Clean(NotHeldId));
    }
}
