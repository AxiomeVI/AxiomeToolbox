using System;
using System.Reflection;
using Celeste.Mod.SpeedrunTool.RoomTimer;
using Monocle;
using MonoMod.RuntimeDetour;

namespace Celeste.Mod.AxiomeToolbox.StopTimerWhenPaused;

// Counts only frames the game simulates, so a strat timed with pause buffers reads as if it had
// been played frame by frame without them. Applies to the chapter and file timers and to
// SpeedrunTool's room timer.
public static class StopTimerWhenPausedManager {

    private const string LogTag = "AxiomeTB/StopTimerWhenPaused";

    private static Hook _roomTimerHook;

    private const ulong NoFrame = ulong.MaxValue;

    // Engine.FrameCounter of this frame if its tick was skipped, else NoFrame. FrameCounter
    // increments at the start of Engine.Update, so Level.UpdateTime and SpeedrunTool's Timing (from
    // Scene.AfterUpdate) read the same value on one frame. Cleared on every counted frame because a
    // SpeedrunTool load restores FrameCounter: a stale stamp would zero a live frame once the
    // rewound counter reached it again.
    private static ulong _skippedFrame = NoFrame;

    public static void Load() {
        // Hook: skip the timer tick while the pause menu or its unpause delay is up
        On.Celeste.Level.UpdateTime += OnUpdateTime;
        // Hook: give SpeedrunTool's room timer zero time on the frames skipped above
        _roomTimerHook = TryHookRoomTimer();
    }

    public static void Unload() {
        On.Celeste.Level.UpdateTime -= OnUpdateTime;
        _roomTimerHook?.Dispose();
        _roomTimerHook = null;
    }

    // Decided inside UpdateTime, not after Level.Update: Pause() runs before UpdateTime on the
    // frame Pause is pressed (which simulates nothing), and wasPaused clears before it on the
    // first live frame, so a decision made after orig lands one frame late at both ends.
    // Never writes TimerStopped: the game sets it at chapter end (HeartGem, BadelineBoost, the
    // Farewell ending), and SpeedrunTool's Timing skips its state rule while it is set.
    private static void OnUpdateTime(On.Celeste.Level.orig_UpdateTime orig, Level self) {
        if (AxiomeToolboxModule.Settings.Enabled
            && AxiomeToolboxModule.Settings.StopTimerWhenPaused
            && (self.Paused || self.wasPaused)) {
            _skippedFrame = Engine.FrameCounter;
            return;
        }
        _skippedFrame = NoFrame;
        orig(self);
    }

    // Zero time rather than skipping the call, so Timing still runs its timer-state rule.
    public static void OnRoomTimerTiming(Action<object, Level> orig, object self, Level level) {
        float rawDeltaTime = Engine.RawDeltaTime;
        if (_skippedFrame == Engine.FrameCounter) Engine.RawDeltaTime = 0f;
        try {
            orig(self, level);
        } finally {
            Engine.RawDeltaTime = rawDeltaTime;
        }
    }

    // RoomTimerData is internal to SpeedrunTool, so it is found by name. A missing method leaves
    // the chapter and file timers frozen and the room timer running.
    private static Hook TryHookRoomTimer() {
        const string warning = "SpeedrunTool RoomTimerData.Timing not found — freeze timer while paused will not freeze the room timer.";
        try {
            MethodInfo from = typeof(RoomTimerManager).Assembly
                .GetType("Celeste.Mod.SpeedrunTool.RoomTimer.RoomTimerData")
                ?.GetMethod("Timing", BindingFlags.Public | BindingFlags.Instance, null, [typeof(Level)], null);
            MethodInfo to = typeof(StopTimerWhenPausedManager).GetMethod(nameof(OnRoomTimerTiming));
            if (from != null && to != null) return new Hook(from, to);
            Logger.Log(LogLevel.Warn, LogTag, warning);
        } catch (Exception e) {
            Logger.Log(LogLevel.Warn, LogTag, $"{warning} ({e.GetType().Name}: {e.Message})");
        }
        return null;
    }
}
