using System;
using Celeste;
using Celeste.Mod.AxiomeToolbox.Integration;
using Monocle;

namespace Celeste.Mod.AxiomeToolbox.TASAwake;

public struct PositionSlot {
    public float  X;
    public string InfoId; // null = silent when landing here
}

public struct FrictionConfig {
    public float Directional;
    public float Neutral;
    public float DirectionalThreshold;
    public bool  IsAirborne;

    public static readonly FrictionConfig Air = new FrictionConfig {
        Directional          = 4.333f,
        Neutral              = 10.833f,
        DirectionalThreshold = 90f,
        IsAirborne           = true
    };
    public static readonly FrictionConfig AirNeutral = new FrictionConfig {
        Directional          = 10.833f,
        Neutral              = 10.833f,
        DirectionalThreshold = 0f,
        IsAirborne           = true
    };
    public static readonly FrictionConfig Ground = new FrictionConfig {
        Directional          = 6.666f,
        Neutral              = 16.666f,
        DirectionalThreshold = 0f,
        IsAirborne           = false
    };
    public static readonly FrictionConfig GroundDown = new FrictionConfig {
        Directional          = 8.333f,
        Neutral              = 16.666f,
        DirectionalThreshold = 0f,
        IsAirborne           = false
    };
}

public class PositionCheck {

    private const string LogTag        = "AxiomeTB/TASAwake";
    private const int    EarlyLateMargin = 3;

    public PositionSlot[] Slots      { get; private set; }
    public float          RefY       { get; }
    public float          YTolerance { get; }
    public float          XHalf      { get; }
    public string         EarlyId    { get; }
    public string         LateId     { get; }
    public FrictionConfig Friction   { get; }
    public string         Name       { get; }

    // Index of the slot the last action landed in; -1 if no slot matched.
    public int LastHitSlot { get; private set; } = -1;

    public PositionCheck(PositionSlot[] slots, float refY, float xHalf, float yTolerance,
                         string earlyId, string lateId, FrictionConfig friction, string name) {
        Slots      = slots;
        RefY       = refY;
        XHalf      = xHalf;
        YTolerance = yTolerance;
        EarlyId    = earlyId;
        LateId     = lateId;
        Friction   = friction;
        Name       = name;
    }

    // Replace slot array at runtime (e.g. dultra after ultra result is known).
    public void Reconfigure(PositionSlot[] slots) {
        Slots = slots ?? throw new ArgumentNullException(nameof(slots));
    }

    // Call from the action hook with the current player.
    public void OnActionFired(Player player) {
        LastHitSlot = -1;

        float dy = Math.Abs(player.Position.Y - RefY);
        Logger.Log(LogLevel.Info, LogTag,
            $"[{Name}] OnActionFired x={player.Position.X:F2} y={player.Position.Y:F2} vx={player.Speed.X:F2} dy={dy:F2}");

        if (dy > YTolerance) {
            Logger.Log(LogLevel.Info, LogTag, $"[{Name}] Y sanity skip (dy={dy:F2} > tol={YTolerance})");
            return;
        }

        float x  = player.Position.X;
        float vx = player.Speed.X;

        // Check each slot zone
        for (int i = 0; i < Slots.Length; i++) {
            if (Math.Abs(x - Slots[i].X) <= XHalf) {
                LastHitSlot = i;
                Logger.Log(LogLevel.Info, LogTag, $"[{Name}] slot={i} x={x:F2} slotX={Slots[i].X}");
                if (Slots[i].InfoId != null)
                    NotificationUtils.Show(Dialog.Clean(Slots[i].InfoId));
                return;
            }
        }

        // Before first slot → too early
        if (x < Slots[0].X - XHalf) {
            int n = SimulateForward(x, vx, Slots[0].X - XHalf);
            Logger.Log(LogLevel.Info, LogTag, $"[{Name}] too early n={n}");
            if (n <= EarlyLateMargin)
                NotificationUtils.Show(Dialog.Clean(EarlyId) + $" (-{n}f)");
            return;
        }

        // After last slot → too late
        float lastEdge = Slots[Slots.Length - 1].X + XHalf;
        if (x > lastEdge) {
            int n = SimulateBackward(x, vx, lastEdge);
            Logger.Log(LogLevel.Info, LogTag, $"[{Name}] too late n={n}");
            if (n <= EarlyLateMargin)
                NotificationUtils.Show(Dialog.Clean(LateId) + $" (+{n}f)");
            return;
        }

        // Between two adjacent slots — classify against nearer edge
        for (int i = 0; i < Slots.Length - 1; i++) {
            float rightEdge = Slots[i].X     + XHalf;
            float leftEdge  = Slots[i + 1].X - XHalf;
            if (x > rightEdge && x < leftEdge) {
                if (x - rightEdge <= leftEdge - x) {
                    int n = SimulateBackward(x, vx, rightEdge);
                    Logger.Log(LogLevel.Info, LogTag, $"[{Name}] between slots → late n={n}");
                    if (n <= EarlyLateMargin)
                        NotificationUtils.Show(Dialog.Clean(LateId) + $" (+{n}f)");
                } else {
                    int n = SimulateForward(x, vx, leftEdge);
                    Logger.Log(LogLevel.Info, LogTag, $"[{Name}] between slots → early n={n}");
                    if (n <= EarlyLateMargin)
                        NotificationUtils.Show(Dialog.Clean(EarlyId) + $" (-{n}f)");
                }
                return;
            }
        }
    }

    // Forward: pos += vel first, then apply friction. Returns frames to reach targetX.
    // Simulation always uses Directional friction — assumes player maintains directional input.
    // Neutral friction (FrictionConfig.Neutral) is not simulated.
    private int SimulateForward(float posX, float velX, float targetX) {
        for (int i = 1; i <= 30; i++) {
            posX += velX;
            float f = (Friction.IsAirborne && velX <= Friction.DirectionalThreshold) ? 0f : Friction.Directional;
            velX -= f;
            if (posX >= targetX) return i;
        }
        return 30;
    }

    // Backward: undo friction first (restore vel), then undo position. Returns frames since targetX.
    private int SimulateBackward(float posX, float velX, float targetX) {
        for (int i = 1; i <= 30; i++) {
            float f = (Friction.IsAirborne && velX <= Friction.DirectionalThreshold) ? 0f : Friction.Directional;
            velX += f;
            posX -= velX;
            if (posX <= targetX) return i;
        }
        return 30;
    }
}
