using System;
using Celeste.Mod.AxiomeToolbox.Integration;
using Microsoft.Xna.Framework;
using Monocle;

namespace Celeste.Mod.AxiomeToolbox.TASAwake;

public static class TASAwakeDetector {

    private enum TASAwakeState {
        Inactive,
        Room1,
        Room2_WaitBhop, Room2_WaitUltra, Room2_WaitJumpAfterUltra,
        Room2_WaitCB, Room2_WaitDultra, Room2_WaitJumpAfterDultra, Room2_WaitTransition,
        Room3_WaitBhop, Room3_WaitCB, Room3_WaitUltra1,
        Room3_WaitJumpAfterUltra1, Room3_WaitUltra2,
        Room4_WaitCrouchJump, Room4_WaitBhop, Room4_WaitUltra
    }

    // ── Shared ────────────────────────────────────────────────────────────────
    private static TASAwakeState _state = TASAwakeState.Inactive;

    // ── Room 1 ────────────────────────────────────────────────────────────────
    private static int        _r1DashCount = 0;
    private static BufferCheck _r1Dash2;
    private static BufferCheck _r1Dash3;

    // ── Room 2 ────────────────────────────────────────────────────────────────
    private static int  _r2Frame         = 0;
    private static bool _r2UltraWasFrame1 = false;

    private static BufferCheck    _r2Bhop;
    private static DirectionCheck _r2BhopDownCheck;
    private static PositionCheck  _r2Ultra;
    private static InputHeldCheck _r2JumpHeldForUltra;
    private static BufferCheck    _r2JumpAfterUltra;
    private static DirectionCheck _r2JumpAfterUltraDownCheck;
    private static BufferCheck    _r2Cb;
    private static DirectionCheck _r2CbDownCheck;
    private static PositionCheck  _r2Dultra;
    private static InputHeldCheck _r2JumpHeldForDultra;
    private static BufferCheck    _r2JumpAfterDultra;
    private static HoldCheck      _r2JumpAfterDultraHold;
    private static SpeedCheck     _r2Speed;

    // ── Room 3 ────────────────────────────────────────────────────────────────
    private static int _r3Frame = 0;

    private static FrameWindowCheck _r3Bhop;
    private static BufferCheck      _r3Cb;
    private static PositionCheck    _r3Ultra1;
    private static InputHeldCheck   _r3JumpHeldForUltra1;
    private static BufferCheck      _r3JumpAfterUltra1;
    private static DirectionCheck   _r3JumpAfterUltra1DownCheck;
    private static PositionCheck    _r3Ultra2;
    private static InputHeldCheck   _r3JumpHeldForUltra2;

    // ── Room 4 ────────────────────────────────────────────────────────────────
    private static BufferCheck    _r4CrouchJump;
    private static HoldCheck      _r4CrouchJumpHold;
    private static BufferCheck    _r4Bhop;
    private static PositionCheck  _r4Ultra;
    private static InputHeldCheck _r4JumpHeldForUltra;

    private const string LogTag = "AxiomeTB/TASAwake";

    // ── Constants ─────────────────────────────────────────────────────────────
    private const int   AreaId        = 2;

    private const float R1ActivationX = 144f;
    private const float R1ActivationY = 1880f;

    private const float R2UltraF1X      = 300f;
    private const float R2UltraF2X      = 305f;
    private const float R2UltraRefY     = 1867f;
    private const float R2DultraF1X     = 453f;
    private const float R2DultraF2X     = 458f;
    private const float R2DultraRefY    = 1861f;
    private const float R2YTol = 3f;
    private const float R2SpeedThreshold = 403f;

    private const float R3Ultra1F1X     = 736f;
    private const float R3Ultra1F2X     = 742f;
    private const float R3Ultra1RefY    = 1834f;
    private const float R3Ultra2CenterX = 844f;
    private const float R3Ultra2XHalf   = 10f;
    private const float R3Ultra2RefY    = 1855f;
    private const float R3Ultra2YTol    = 4f;
    private const int   R3BhopMinFrame  = 5;
    private const int   R3BhopMaxFrame  = 7;

    private const float R4UltraCenterX      = 1203f;
    private const float R4UltraXHalf        = 5f;
    private const float R4UltraRefY         = 1851f;
    private const float R4UltraYTol         = 5f;
    private const int   R4CrouchJumpHoldMin = 13;
    private const int   R4CrouchJumpHoldMax = 18;

    private const int StandardBufferEnd = 4;

    // ── Lifecycle ─────────────────────────────────────────────────────────────
    public static void Load() {
        _r1Dash2 = new BufferCheck(StandardBufferEnd,
            DialogIds.TASAwakeDash2TooEarlyId, DialogIds.TASAwakeDash2NotBufferedId, "r1Dash2");
        _r1Dash3 = new BufferCheck(StandardBufferEnd,
            DialogIds.TASAwakeDash3TooEarlyId, DialogIds.TASAwakeDash3NotBufferedId, "r1Dash3");

        _r2Bhop = new BufferCheck(2,
            DialogIds.TASAwakeBhopTooEarlyId, DialogIds.TASAwakeBhopNotBufferedId, "r2Bhop");
        _r2BhopDownCheck = new DirectionCheck(
            DirectionCheck.Axis.MoveY, 1, DialogIds.TASAwakeDownHeldBhopId, "r2Bhop");

        _r2Ultra = new PositionCheck(
            new[] {
                new PositionSlot { X = R2UltraF1X, InfoId = DialogIds.TASAwakeUltraFrame1Id },
                new PositionSlot { X = R2UltraF2X, InfoId = null }
            },
            R2UltraRefY, 1f, R2YTol,
            DialogIds.TASAwakeUltraEarlyId, DialogIds.TASAwakeUltraLateId,
            FrictionConfig.Air, "r2Ultra");
        _r2JumpHeldForUltra = new InputHeldCheck(DialogIds.TASAwakeJumpNotHeldUltraId, "r2JumpHeldForUltra");

        _r2JumpAfterUltra = new BufferCheck(StandardBufferEnd,
            DialogIds.TASAwakeJumpAfterUltraTooEarlyId, DialogIds.TASAwakeJumpAfterUltraNotBufferedId, "r2JumpAfterUltra");
        _r2JumpAfterUltraDownCheck = new DirectionCheck(
            DirectionCheck.Axis.MoveY, 1, DialogIds.TASAwakeDownHeldJumpAfterUltraId, "r2JumpAfterUltra");

        _r2Cb = new BufferCheck(StandardBufferEnd,
            DialogIds.TASAwakeCBTooEarlyId, DialogIds.TASAwakeCBNotBufferedId, "r2Cb");
        _r2CbDownCheck = new DirectionCheck(
            DirectionCheck.Axis.MoveY, 1, DialogIds.TASAwakeDownHeldCBId, "r2Cb");

        _r2Dultra = new PositionCheck(
            new[] {
                new PositionSlot { X = R2DultraF1X, InfoId = null },
                new PositionSlot { X = R2DultraF2X, InfoId = DialogIds.TASAwakeDultraFrame2Id }
            },
            R2DultraRefY, 1f, R2YTol,
            DialogIds.TASAwakeDultraEarlyId, DialogIds.TASAwakeDultraLateId,
            FrictionConfig.Air, "r2Dultra");
        _r2JumpHeldForDultra = new InputHeldCheck(DialogIds.TASAwakeJumpNotHeldDultraId, "r2JumpHeldForDultra");

        _r2JumpAfterDultra = new BufferCheck(StandardBufferEnd,
            DialogIds.TASAwakeJumpAfterDultraTooEarlyId, DialogIds.TASAwakeJumpAfterDultraNotBufferedId, "r2JumpAfterDultra");
        _r2JumpAfterDultraHold = new HoldCheck(2, 2,
            DialogIds.TASAwakeJumpAfterDultraTooShortId, DialogIds.TASAwakeJumpAfterDultraTooLongId, "r2JumpAfterDultra");

        _r2Speed = new SpeedCheck(SpeedCheck.SpeedAxis.X, R2SpeedThreshold, null,
            DialogIds.TASAwakeSpeedLowId, null, "r2Speed");

        _r3Bhop = new FrameWindowCheck(R3BhopMinFrame, R3BhopMaxFrame,
            DialogIds.TASAwakeR3BhopTooEarlyId, DialogIds.TASAwakeR3BhopTooLateId, "r3Bhop");

        _r3Cb = new BufferCheck(StandardBufferEnd,
            DialogIds.TASAwakeR3CbTooEarlyId, DialogIds.TASAwakeR3CbNotBufferedId, "r3Cb");

        _r3Ultra1 = new PositionCheck(
            new[] {
                new PositionSlot { X = R3Ultra1F1X, InfoId = null },
                new PositionSlot { X = R3Ultra1F2X, InfoId = null }
            },
            R3Ultra1RefY, 1f, R2YTol,
            DialogIds.TASAwakeR3Ultra1EarlyId, DialogIds.TASAwakeR3Ultra1LateId,
            FrictionConfig.Air, "r3Ultra1");
        _r3JumpHeldForUltra1 = new InputHeldCheck(DialogIds.TASAwakeR3JumpNotHeldUltra1Id, "r3JumpHeldForUltra1");

        _r3JumpAfterUltra1 = new BufferCheck(StandardBufferEnd,
            DialogIds.TASAwakeR3JumpAfterUltra1TooEarlyId, DialogIds.TASAwakeR3JumpAfterUltra1NotBufferedId, "r3JumpAfterUltra1");
        _r3JumpAfterUltra1DownCheck = new DirectionCheck(
            DirectionCheck.Axis.MoveY, 1, DialogIds.TASAwakeR3DownHeldJumpAfterUltra1Id, "r3JumpAfterUltra1");

        _r3Ultra2 = new PositionCheck(
            new[] {
                new PositionSlot { X = R3Ultra2CenterX, InfoId = null }
            },
            R3Ultra2RefY, R3Ultra2XHalf, R3Ultra2YTol,
            DialogIds.TASAwakeR3Ultra2EarlyId, DialogIds.TASAwakeR3Ultra2LateId,
            FrictionConfig.Air, "r3Ultra2");
        _r3JumpHeldForUltra2 = new InputHeldCheck(DialogIds.TASAwakeR3JumpNotHeldUltra2Id, "r3JumpHeldForUltra2");

        _r4CrouchJump = new BufferCheck(StandardBufferEnd,
            DialogIds.TASAwakeR4CrouchJumpTooEarlyId, DialogIds.TASAwakeR4CrouchJumpNotBufferedId, "r4CrouchJump");
        _r4CrouchJumpHold = new HoldCheck(R4CrouchJumpHoldMin, R4CrouchJumpHoldMax,
            DialogIds.TASAwakeR4JumpTooShortId, DialogIds.TASAwakeR4JumpTooLongId, "r4CrouchJump");
        _r4Bhop = new BufferCheck(2,
            DialogIds.TASAwakeR4BhopTooEarlyId, DialogIds.TASAwakeR4BhopNotBufferedId, "r4Bhop");
        _r4Ultra = new PositionCheck(
            new[] { new PositionSlot { X = R4UltraCenterX, InfoId = null } },
            R4UltraRefY, R4UltraXHalf, R4UltraYTol,
            DialogIds.TASAwakeR4UltraEarlyId, DialogIds.TASAwakeR4UltraLateId,
            FrictionConfig.Air, "r4Ultra");
        _r4JumpHeldForUltra = new InputHeldCheck(DialogIds.TASAwakeR4JumpNotHeldUltraId, "r4JumpHeldForUltra");

        On.Monocle.Engine.Update               += OnEngineUpdate;
        On.Celeste.Player.StartDash            += OnPlayerStartDash;
        On.Celeste.Player.Jump                 += OnPlayerJump;
        On.Monocle.VirtualButton.ConsumeBuffer += OnConsumeBuffer;
        On.Monocle.VirtualButton.ConsumePress  += OnConsumePress;
        Everest.Events.Level.OnLoadLevel       += OnLoadLevel;
        Everest.Events.Level.OnExit            += OnLevelExit;
    }

    public static void Unload() {
        On.Monocle.Engine.Update               -= OnEngineUpdate;
        On.Celeste.Player.StartDash            -= OnPlayerStartDash;
        On.Celeste.Player.Jump                 -= OnPlayerJump;
        On.Monocle.VirtualButton.ConsumeBuffer -= OnConsumeBuffer;
        On.Monocle.VirtualButton.ConsumePress  -= OnConsumePress;
        Everest.Events.Level.OnLoadLevel       -= OnLoadLevel;
        Everest.Events.Level.OnExit            -= OnLevelExit;
    }

    public static void Reset() {
        _state       = TASAwakeState.Inactive;
        _r1DashCount = 0;
        _r2Frame          = 0;
        _r2UltraWasFrame1 = false;
        _r3Frame          = 0;

        _r1Dash2?.Reset();
        _r1Dash3?.Reset();
        _r2Bhop?.Reset();
        _r2JumpAfterUltra?.Reset();
        _r2Cb?.Reset();
        _r2JumpAfterDultra?.Reset();
        _r2JumpAfterDultraHold?.Reset();
        _r3Bhop?.Reset();
        _r3Cb?.Reset();
        _r3JumpAfterUltra1?.Reset();
        _r4CrouchJump?.Reset();
        _r4CrouchJumpHold?.Reset();
        _r4Bhop?.Reset();
    }

    public static void OnLoadState(Level level) {
        Reset();
        if (level.Session.Area.ID != AreaId) return;
        if (level.Session.Level == "end_0") {
            _state = TASAwakeState.Room1;
            Logger.Log(LogLevel.Info, LogTag, "[LoadState] → Room1");
        } else if (level.Session.Level == "end_1") {
            _state = TASAwakeState.Room2_WaitBhop;
            Logger.Log(LogLevel.Info, LogTag, "[LoadState] → Room2_WaitBhop");
        } else if (level.Session.Level == "end_2") {
            _state = TASAwakeState.Room3_WaitBhop;
            Logger.Log(LogLevel.Info, LogTag, "[LoadState] → Room3_WaitBhop");
        } else if (level.Session.Level == "end_3") {
            _state = TASAwakeState.Room4_WaitCrouchJump;
            Logger.Log(LogLevel.Info, LogTag, "[LoadState] → Room4_WaitCrouchJump");
        } else {
            Logger.Log(LogLevel.Info, LogTag, $"[LoadState] room={level.Session.Level} → Inactive");
        }
    }

    private static bool IsRoom2State(TASAwakeState s) =>
        s >= TASAwakeState.Room2_WaitBhop && s <= TASAwakeState.Room2_WaitTransition;

    private static bool IsRoom3State(TASAwakeState s) =>
        s >= TASAwakeState.Room3_WaitBhop && s <= TASAwakeState.Room3_WaitUltra2;

    private static bool IsRoom4State(TASAwakeState s) =>
        s >= TASAwakeState.Room4_WaitCrouchJump && s <= TASAwakeState.Room4_WaitUltra;

    // ── Level load / exit ─────────────────────────────────────────────────────
    private static void OnLoadLevel(Level level, Player.IntroTypes intro, bool fromLoader) {
        Logger.Log(LogLevel.Info, LogTag,
            $"[Load] area={level.Session.Area.ID} room={level.Session.Level} intro={intro} fromLoader={fromLoader}");

        if (_state == TASAwakeState.Room2_WaitTransition) {
            var player = level.Tracker.GetEntity<Player>();
            if (player != null) {
                Logger.Log(LogLevel.Info, LogTag,
                    $"[Transition/Load] speedX={player.Speed.X:F2} threshold={R2SpeedThreshold}");
                _r2Speed.Check(player);
            }
        }

        Reset();
        if (level.Session.Area.ID != AreaId) return;
        if (level.Session.Level == "end_0") {
            _state = TASAwakeState.Room1;
            Logger.Log(LogLevel.Info, LogTag, "[Load] → Room1");
        } else if (level.Session.Level == "end_1") {
            _state = TASAwakeState.Room2_WaitBhop;
            Logger.Log(LogLevel.Info, LogTag, "[Load] → Room2_WaitBhop");
        } else if (level.Session.Level == "end_2") {
            _state = TASAwakeState.Room3_WaitBhop;
            Logger.Log(LogLevel.Info, LogTag, "[Load] → Room3_WaitBhop");
        } else if (level.Session.Level == "end_3") {
            _state = TASAwakeState.Room4_WaitCrouchJump;
            Logger.Log(LogLevel.Info, LogTag, "[Load] → Room4_WaitCrouchJump");
        }
    }

    private static void OnLevelExit(Level level, LevelExit exit, LevelExit.Mode mode,
                                    Session session, HiresSnow snow) => Reset();

    // ── Engine.Update ─────────────────────────────────────────────────────────
    private static void OnEngineUpdate(On.Monocle.Engine.orig_Update orig,
                                       Engine self, GameTime gameTime) {
        orig(self, gameTime);

        if (!AxiomeToolboxModule.Settings.Enabled || !AxiomeToolboxModule.Settings.DetectTASAwake) return;
        if (Engine.Scene is not Level lvl) return;

        var player = lvl.Tracker.GetEntity<Player>();
        if (player == null) return;

        if (_state == TASAwakeState.Room1) {
            if (_r1DashCount == 1 || _r1DashCount == 2) {
                bool canDash = player.dashCooldownTimer <= 0f && player.Dashes > 0;
                var check = _r1DashCount == 1 ? _r1Dash2 : _r1Dash3;
                check.UpdateEarly(Input.Dash, canDash);
                check.UpdateLate(canDash);
            }
            return;
        }

        if (!IsRoom2State(_state) && !IsRoom3State(_state) && !IsRoom4State(_state)) return;

        if (IsRoom2State(_state)) {
            _r2Frame++;

            bool canJump2 = player.jumpGraceTimer > 0f;
            switch (_state) {
                case TASAwakeState.Room2_WaitBhop:
                    _r2Bhop.UpdateEarly(Input.Jump, canJump2);
                    _r2Bhop.UpdateLate(canJump2);
                    break;
                case TASAwakeState.Room2_WaitJumpAfterUltra:
                    _r2JumpAfterUltra.UpdateEarly(Input.Jump, canJump2);
                    _r2JumpAfterUltra.UpdateLate(canJump2);
                    break;
                case TASAwakeState.Room2_WaitCB:
                    _r2Cb.UpdateEarly(Input.Jump, canJump2);
                    _r2Cb.UpdateLate(canJump2);
                    break;
                case TASAwakeState.Room2_WaitJumpAfterDultra:
                    _r2JumpAfterDultra.UpdateEarly(Input.Jump, canJump2);
                    _r2JumpAfterDultra.UpdateLate(canJump2);
                    break;
            }

            _r2JumpAfterDultraHold.UpdateHold(Input.Jump);
            return;
        }

        if (IsRoom3State(_state)) {
            if (!lvl.Transitioning) _r3Frame++;

            bool canJump3 = player.jumpGraceTimer > 0f;
            switch (_state) {
                case TASAwakeState.Room3_WaitCB:
                    _r3Cb.UpdateEarly(Input.Jump, canJump3);
                    _r3Cb.UpdateLate(canJump3);
                    break;
                case TASAwakeState.Room3_WaitJumpAfterUltra1:
                    _r3JumpAfterUltra1.UpdateEarly(Input.Jump, canJump3);
                    _r3JumpAfterUltra1.UpdateLate(canJump3);
                    break;
            }
            return;
        }

        // Room 4
        bool canJump4 = player.jumpGraceTimer > 0f;
        switch (_state) {
            case TASAwakeState.Room4_WaitCrouchJump:
                _r4CrouchJump.UpdateEarly(Input.Jump, canJump4);
                _r4CrouchJump.UpdateLate(canJump4);
                break;
            case TASAwakeState.Room4_WaitBhop:
                _r4Bhop.UpdateEarly(Input.Jump, canJump4);
                _r4Bhop.UpdateLate(canJump4);
                _r4CrouchJumpHold.UpdateHold(Input.Jump);
                break;
        }
    }

    // ── VirtualButton consume hooks ───────────────────────────────────────────
    private static void OnConsumeBuffer(On.Monocle.VirtualButton.orig_ConsumeBuffer orig, VirtualButton self) {
        if (self == Input.Jump) {
            _r2Bhop?.Capture(self);
            _r2JumpAfterUltra?.Capture(self);
            _r2Cb?.Capture(self);
            _r2JumpAfterDultra?.Capture(self);
            _r3Cb?.Capture(self);
            _r3JumpAfterUltra1?.Capture(self);
            _r4CrouchJump?.Capture(self);
            _r4Bhop?.Capture(self);
        } else if (self == Input.Dash) {
            _r1Dash2?.Capture(self);
            _r1Dash3?.Capture(self);
        }
        orig(self);
    }

    private static void OnConsumePress(On.Monocle.VirtualButton.orig_ConsumePress orig, VirtualButton self) {
        if (self == Input.Jump) {
            _r2Bhop?.Capture(self);
            _r2JumpAfterUltra?.Capture(self);
            _r2Cb?.Capture(self);
            _r2JumpAfterDultra?.Capture(self);
            _r3Cb?.Capture(self);
            _r3JumpAfterUltra1?.Capture(self);
            _r4CrouchJump?.Capture(self);
            _r4Bhop?.Capture(self);
        } else if (self == Input.Dash) {
            _r1Dash2?.Capture(self);
            _r1Dash3?.Capture(self);
        }
        orig(self);
    }

    // ── Player.Jump ──────────────────────────────────────────────────────────
    private static void OnPlayerJump(On.Celeste.Player.orig_Jump orig,
                                     Player self, bool particles, bool playSfx) {
        orig(self, particles, playSfx);

        if (!AxiomeToolboxModule.Settings.Enabled || !AxiomeToolboxModule.Settings.DetectTASAwake) return;
        if (!IsRoom2State(_state) && !IsRoom3State(_state) && !IsRoom4State(_state)) return;

        switch (_state) {
            case TASAwakeState.Room2_WaitBhop:
                _r2BhopDownCheck.OnActionFired();
                _r2Bhop.OnActionFired();
                _state = TASAwakeState.Room2_WaitUltra;
                Logger.Log(LogLevel.Info, LogTag, "[Jump] r2Bhop → WaitUltra");
                break;

            case TASAwakeState.Room2_WaitJumpAfterUltra:
                _r2JumpAfterUltraDownCheck.OnActionFired();
                _r2JumpAfterUltra.OnActionFired();
                _state = TASAwakeState.Room2_WaitCB;
                Logger.Log(LogLevel.Info, LogTag, "[Jump] r2JumpAfterUltra → WaitCB");
                break;

            case TASAwakeState.Room2_WaitCB:
                _r2CbDownCheck.OnActionFired();
                _r2Cb.OnActionFired();
                _state = TASAwakeState.Room2_WaitDultra;
                Logger.Log(LogLevel.Info, LogTag, "[Jump] r2Cb → WaitDultra");
                break;

            case TASAwakeState.Room2_WaitJumpAfterDultra:
                _r2JumpAfterDultra.OnActionFired();
                _r2JumpAfterDultraHold.OnActionFired();
                _state = TASAwakeState.Room2_WaitTransition;
                Logger.Log(LogLevel.Info, LogTag, "[Jump] r2JumpAfterDultra → WaitTransition");
                break;

            case TASAwakeState.Room3_WaitBhop:
                _r3Bhop.OnActionFired(_r3Frame);
                _state = TASAwakeState.Room3_WaitCB;
                Logger.Log(LogLevel.Info, LogTag, "[Jump] r3Bhop → WaitCB");
                break;

            case TASAwakeState.Room3_WaitCB:
                _r3Cb.OnActionFired();
                _state = TASAwakeState.Room3_WaitUltra1;
                Logger.Log(LogLevel.Info, LogTag, "[Jump] r3Cb → WaitUltra1");
                break;

            case TASAwakeState.Room3_WaitJumpAfterUltra1:
                _r3JumpAfterUltra1DownCheck.OnActionFired();
                _r3JumpAfterUltra1.OnActionFired();
                _state = TASAwakeState.Room3_WaitUltra2;
                Logger.Log(LogLevel.Info, LogTag, "[Jump] r3JumpAfterUltra1 → WaitUltra2");
                break;

            case TASAwakeState.Room4_WaitCrouchJump:
                if (Input.MoveY.Value != 1)
                    NotificationUtils.Show(Dialog.Clean(DialogIds.TASAwakeR4DownNotHeldId));
                _r4CrouchJump.OnActionFired();
                _r4CrouchJumpHold.OnActionFired();
                _state = TASAwakeState.Room4_WaitBhop;
                Logger.Log(LogLevel.Info, LogTag, "[Jump] r4CrouchJump → WaitBhop");
                break;

            case TASAwakeState.Room4_WaitBhop:
                _r4Bhop.OnActionFired();
                _state = TASAwakeState.Room4_WaitUltra;
                Logger.Log(LogLevel.Info, LogTag, "[Jump] r4Bhop → WaitUltra");
                break;
        }
    }

    // ── Player.StartDash ──────────────────────────────────────────────────────
    private static int OnPlayerStartDash(On.Celeste.Player.orig_StartDash orig, Player self) {
        int result = orig(self);

        if (!AxiomeToolboxModule.Settings.Enabled || !AxiomeToolboxModule.Settings.DetectTASAwake) return result;
        if (result == 0) return result;
        if (Engine.Scene is not Level) return result;

        if (_state == TASAwakeState.Room1) {
            if (_r1DashCount == 0) {
                if (Math.Abs(self.Position.X - R1ActivationX) <= 1f &&
                    Math.Abs(self.Position.Y - R1ActivationY) <= 1f) {
                    _r1DashCount = 1;
                    Logger.Log(LogLevel.Info, LogTag,
                        $"[Dash] r1 activation x={self.Position.X:F2} y={self.Position.Y:F2} → dashCount=1");
                }
                return result;
            }

            _r1DashCount++;
            Logger.Log(LogLevel.Info, LogTag, $"[Dash] r1DashCount={_r1DashCount}");
            if (_r1DashCount == 2) _r1Dash2.OnActionFired();
            else if (_r1DashCount == 3) _r1Dash3.OnActionFired();
            return result;
        }

        if (_state == TASAwakeState.Room2_WaitUltra) {
            _r2JumpHeldForUltra.OnActionFired(Input.Jump);
            _r2Ultra.OnActionFired(self);
            _r2UltraWasFrame1 = _r2Ultra.LastHitSlot == 0;

            if (_r2UltraWasFrame1) {
                _r2Dultra.Reconfigure(new[] {
                    new PositionSlot { X = R2DultraF1X, InfoId = null }
                });
            } else {
                _r2Dultra.Reconfigure(new[] {
                    new PositionSlot { X = R2DultraF1X, InfoId = null },
                    new PositionSlot { X = R2DultraF2X, InfoId = DialogIds.TASAwakeDultraFrame2Id }
                });
            }
            Logger.Log(LogLevel.Info, LogTag,
                $"[Dash] r2Ultra lastHitSlot={_r2Ultra.LastHitSlot} ultraWasFrame1={_r2UltraWasFrame1} → WaitJumpAfterUltra");
            _state = TASAwakeState.Room2_WaitJumpAfterUltra;
        } else if (_state == TASAwakeState.Room2_WaitDultra) {
            _r2JumpHeldForDultra.OnActionFired(Input.Jump);
            _r2Dultra.OnActionFired(self);
            Logger.Log(LogLevel.Info, LogTag,
                $"[Dash] r2Dultra lastHitSlot={_r2Dultra.LastHitSlot} → WaitJumpAfterDultra");
            _state = TASAwakeState.Room2_WaitJumpAfterDultra;
        } else if (_state == TASAwakeState.Room3_WaitUltra1) {
            _r3JumpHeldForUltra1.OnActionFired(Input.Jump);
            _r3Ultra1.OnActionFired(self);
            Logger.Log(LogLevel.Info, LogTag,
                $"[Dash] r3Ultra1 lastHitSlot={_r3Ultra1.LastHitSlot} → WaitJumpAfterUltra1");
            _state = TASAwakeState.Room3_WaitJumpAfterUltra1;
        } else if (_state == TASAwakeState.Room3_WaitUltra2) {
            _r3JumpHeldForUltra2.OnActionFired(Input.Jump);
            _r3Ultra2.OnActionFired(self);
            Logger.Log(LogLevel.Info, LogTag,
                $"[Dash] r3Ultra2 x={self.Position.X:F2} → Inactive");
            _state = TASAwakeState.Inactive;
        } else if (_state == TASAwakeState.Room4_WaitUltra) {
            _r4JumpHeldForUltra.OnActionFired(Input.Jump);
            _r4Ultra.OnActionFired(self);
            Logger.Log(LogLevel.Info, LogTag,
                $"[Dash] r4Ultra x={self.Position.X:F2} → Inactive");
            _state = TASAwakeState.Inactive;
        }

        return result;
    }
}
