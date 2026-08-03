using Celeste;
using Celeste.Mod.AxiomeToolbox.Integration;
using Monocle;

namespace Celeste.Mod.AxiomeToolbox.TASAwake;

public class SpeedCheck {

    private const string LogTag = "AxiomeTB/TASAwake";

    public enum SpeedAxis { X, Y }

    public SpeedAxis CheckAxis { get; }
    public float?    MinSpeed  { get; }
    public float?    MaxSpeed  { get; }
    public string    TooLowId  { get; }
    public string    TooHighId { get; }
    public string    Name      { get; }

    public SpeedCheck(SpeedAxis axis, float? minSpeed, float? maxSpeed,
                      string tooLowId, string tooHighId, string name) {
        CheckAxis = axis;
        MinSpeed  = minSpeed;
        MaxSpeed  = maxSpeed;
        TooLowId  = tooLowId;
        TooHighId = tooHighId;
        Name      = name;
    }

    // Call once at the appropriate frame from OnEngineUpdate.
    public void Check(Player player) {
        float speed = CheckAxis == SpeedAxis.X ? player.Speed.X : player.Speed.Y;
        Check(speed);
    }

    public void Check(float speed) {
        Logger.Log(LogLevel.Info, LogTag,
            $"[{Name}] speed{CheckAxis}={speed:F2} min={MinSpeed} max={MaxSpeed}");
        if (MinSpeed.HasValue && speed < MinSpeed.Value)
            NotificationUtils.Show(Dialog.Clean(TooLowId));
        else if (MaxSpeed.HasValue && speed > MaxSpeed.Value)
            NotificationUtils.Show(Dialog.Clean(TooHighId));
    }
}
