using System;
using Celeste;
using Celeste.Mod.AxiomeToolbox.Integration;
using Monocle;

namespace Celeste.Mod.AxiomeToolbox.TASAwake;

public class BufferCheck {

    private const string LogTag = "AxiomeTB/TASAwake";

    private struct EarlyTracker {
        public bool  active;
        public float bc;
        public bool  expired;
        public int   frames;
        public void Reset() { active = false; bc = 0f; expired = false; frames = 0; }
    }

    private struct LateTracker {
        public bool active;
        public int  frames;
        public bool prevCanAct;
        public void Reset() { active = false; frames = 0; prevCanAct = false; }
    }

    private const int StandardBufferEnd = 4;
    private const int EarlyLateMargin   = 3;

    public int    WindowEnd  { get; }
    public string TooEarlyId { get; }
    public string TooLateId  { get; }
    public string Name       { get; }

    private float        _bcAtConsume        = -1f;
    private float        _btAtConsume        = -1f;
    private bool         _capturedLateActive = false;
    private int          _capturedLateFrames = 0;
    private EarlyTracker _early;
    private LateTracker  _late;

    public BufferCheck(int windowEnd, string tooEarlyId, string tooLateId, string name) {
        WindowEnd  = windowEnd;
        TooEarlyId = tooEarlyId;
        TooLateId  = tooLateId;
        Name       = name;
    }

    // Call from OnConsumeBuffer and OnConsumePress before orig().
    public void Capture(VirtualButton self) {
        _bcAtConsume        = self.bufferCounter;
        _btAtConsume        = self.BufferTime;
        _capturedLateActive = _late.active;
        _capturedLateFrames = _late.frames;
        _early.Reset();
        bool savedPrev = _late.prevCanAct;
        _late.Reset();
        _late.prevCanAct = savedPrev;
        Logger.Log(LogLevel.Info, LogTag,
            $"[{Name}] Capture bc={_bcAtConsume:F3} bt={_btAtConsume:F3} lateActive={_capturedLateActive} lateFrames={_capturedLateFrames}");
    }

    // Call from the action hook after orig().
    public void OnActionFired() {
        float bc = _bcAtConsume >= 0f ? _bcAtConsume : 0f;
        float bt = _btAtConsume >= 0f ? _btAtConsume : 0.08f;
        _bcAtConsume = -1f;
        _btAtConsume = -1f;

        bool lateWasActive  = _capturedLateActive;
        int  lateFrames     = _capturedLateFrames;
        _capturedLateActive = false;
        _capturedLateFrames = 0;

        if (bc <= 0f) return;

        int gap = Math.Max(0, (int)Math.Round((bt - bc) / Engine.DeltaTime));
        Logger.Log(LogLevel.Info, LogTag, $"[{Name}] OnActionFired gap={gap} lateActive={lateWasActive} lateFrames={lateFrames}");

        // Late: fresh press (gap=0) while LateTracker was counting
        if (gap == 0 && lateWasActive) {
            if (lateFrames >= 1 && lateFrames <= EarlyLateMargin)
                NotificationUtils.Show(Dialog.Clean(TooLateId) + $" (+{lateFrames}f)");
            return;
        }

        // In-window too early: branch is only reachable when WindowEnd < StandardBufferEnd (e.g. bhop WindowEnd=2).
        // When WindowEnd == StandardBufferEnd the range is empty and the condition is always false.
        if (gap > WindowEnd && gap <= StandardBufferEnd) {
            int n = gap - WindowEnd;
            if (n <= EarlyLateMargin)
                NotificationUtils.Show(Dialog.Clean(TooEarlyId) + $" (-{n}f)");
        }
    }

    // Call each frame from post-orig OnEngineUpdate.
    public void UpdateEarly(VirtualButton button, bool canAct) {
        float bc = button.bufferCounter;
        float bt = button.BufferTime;

        if (!_early.active && bc == bt && bt > 0f && !canAct) {
            _early.active = true;
            _early.bc     = bc;
            Logger.Log(LogLevel.Info, LogTag, $"[{Name}] EarlyTracker activated bc={bc:F3}");
        }

        if (!_early.active) return;

        _early.bc -= Engine.DeltaTime;
        if (!_early.expired && _early.bc <= 0f)
            _early.expired = true;

        if (!_early.expired) return;

        if (canAct) {
            // N relative to WindowEnd (not StandardBufferEnd).
            // No +1: canAct becomes true in post-orig one frame before the action actually fires,
            // so _early.frames is already 1 higher than the true window-overshoot.
            int n = _early.frames + (StandardBufferEnd - WindowEnd);
            if (n > 0 && n <= EarlyLateMargin)
                NotificationUtils.Show(Dialog.Clean(TooEarlyId) + $" (-{n}f)");
            else
                Logger.Log(LogLevel.Info, LogTag, $"[{Name}] EarlyTracker n={n} (silent)");
            _early.Reset();
        } else if (_early.frames < EarlyLateMargin) {
            _early.frames++;
        } else {
            _early.Reset();
        }
    }

    // Call each frame from post-orig OnEngineUpdate.
    public void UpdateLate(bool canAct) {
        if (!canAct) {
            _late.Reset();
            return;
        }

        if (!_late.prevCanAct) {
            // First frame canAct is true — frame 1 of availability window
            _late.active = true;
            _late.frames = 1;
        } else if (_late.active) {
            if (_late.frames < EarlyLateMargin)
                _late.frames++;
            else
                _late.active = false;
        }

        _late.prevCanAct = true;
    }

    public void Reset() {
        _bcAtConsume        = -1f;
        _btAtConsume        = -1f;
        _capturedLateActive = false;
        _capturedLateFrames = 0;
        _early.Reset();
        _late.Reset();
    }
}
