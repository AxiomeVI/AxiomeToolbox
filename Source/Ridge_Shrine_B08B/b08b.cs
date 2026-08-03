using Celeste.Mod.AxiomeToolbox.Integration;
using Celeste.Mod.AxiomeToolbox.TASAwake;
using Microsoft.Xna.Framework;
using Monocle;

namespace Celeste.Mod.AxiomeToolbox.HCBDetector;

public static class HCBDetector {

    private enum DetectorState {
        Idle,
        WaitingForJump1,
        WaitingForDash1,
        WaitingForSuperWallJump1,
        WaitingForDash2,
        WaitingForSuperWallJump2,
        WaitingForJump2,
        Terminated
    }

    private const string LogTag = "AxiomeTB/HCB";
    private const int StandardBufferEnd = 4;

    private static DetectorState _state = DetectorState.Idle;

    private static BufferCheck _jump1Buffer;
    private static BufferCheck _dash1Buffer;
    private static BufferCheck _swj1Buffer;
    private static BufferCheck _dash2Buffer;
    private static BufferCheck _swj2Buffer;
    private static BufferCheck _jump2Buffer;

    // Right-hold tracking for dash2
    private static bool _rightReleasedBeforeFreeze = false;
    private static int  _framesSinceRelease        = 0;

    public static void Load() {
        _jump1Buffer = new BufferCheck(StandardBufferEnd,
            DialogIds.HCBJump1NotBufferedId, DialogIds.HCBJump1NotBufferedId, "HCB/Jump1");
        _dash1Buffer = new BufferCheck(StandardBufferEnd,
            DialogIds.HCBDash1NotBufferedId, DialogIds.HCBDash1NotBufferedId, "HCB/Dash1");
        _swj1Buffer  = new BufferCheck(StandardBufferEnd,
            DialogIds.HCBSuperWallJump1NotBufferedId, DialogIds.HCBSuperWallJump1NotBufferedId, "HCB/SWJ1");
        _dash2Buffer = new BufferCheck(StandardBufferEnd,
            DialogIds.HCBDash2NotBufferedId, DialogIds.HCBDash2NotBufferedId, "HCB/Dash2");
        _swj2Buffer  = new BufferCheck(StandardBufferEnd,
            DialogIds.HCBSuperWallJump2NotBufferedId, DialogIds.HCBSuperWallJump2NotBufferedId, "HCB/SWJ2");
        _jump2Buffer = new BufferCheck(StandardBufferEnd,
            DialogIds.HCBJump2NotBufferedId, DialogIds.HCBJump2NotBufferedId, "HCB/Jump2");

        On.Monocle.Engine.Update               += OnEngineUpdate;
        On.Celeste.Player.Jump                 += OnPlayerJump;
        On.Celeste.Player.StartDash            += OnPlayerStartDash;
        On.Celeste.Player.SuperWallJump        += OnPlayerSuperWallJump;
        On.Monocle.VirtualButton.ConsumeBuffer += OnConsumeBuffer;
        On.Monocle.VirtualButton.ConsumePress  += OnConsumePress;
        Everest.Events.Level.OnLoadLevel       += OnLoadLevel;
        Everest.Events.Level.OnExit            += OnLevelExit;
    }

    public static void Unload() {
        On.Monocle.Engine.Update               -= OnEngineUpdate;
        On.Celeste.Player.Jump                 -= OnPlayerJump;
        On.Celeste.Player.StartDash            -= OnPlayerStartDash;
        On.Celeste.Player.SuperWallJump        -= OnPlayerSuperWallJump;
        On.Monocle.VirtualButton.ConsumeBuffer -= OnConsumeBuffer;
        On.Monocle.VirtualButton.ConsumePress  -= OnConsumePress;
        Everest.Events.Level.OnLoadLevel       -= OnLoadLevel;
        Everest.Events.Level.OnExit            -= OnLevelExit;
    }

    public static void Reset() {
        _state                     = DetectorState.Idle;
        _rightReleasedBeforeFreeze = false;
        _framesSinceRelease        = 0;
        _jump1Buffer?.Reset();
        _dash1Buffer?.Reset();
        _swj1Buffer?.Reset();
        _dash2Buffer?.Reset();
        _swj2Buffer?.Reset();
        _jump2Buffer?.Reset();
    }

    private static void Terminate() {
        _state = DetectorState.Terminated;
    }

    private static void OnLoadLevel(Level level, Player.IntroTypes intro, bool fromLoader) {
        Logger.Log(LogLevel.Info, LogTag, level.Session.Area.ID.ToString());
        Logger.Log(LogLevel.Info, LogTag, level.Session.Level.ToString());
        Reset();
        if (level.Session.Area.ID == 4 && level.Session.Level == "b-08b")
            _state = DetectorState.WaitingForJump1;
    }

    private static void OnLevelExit(Level level, LevelExit exit, LevelExit.Mode mode,
                                    Session session, HiresSnow snow) => Reset();

    private static void OnEngineUpdate(On.Monocle.Engine.orig_Update orig,
                                       Engine self, GameTime gameTime) {
        orig(self, gameTime);

        if (!AxiomeToolboxModule.Settings.Enabled || !AxiomeToolboxModule.Settings.DetectHCB) return;
        if (Engine.Scene is not Level level) return;

        var player = level.Tracker.GetEntity<Player>();
        if (player == null) return;

        bool canJump = player.jumpGraceTimer > 0f || player.onGround;
        bool canDash = player.dashCooldownTimer <= 0f && player.Dashes > 0;
        bool canWallJump = player.wallBoostTimer > 0f;

        switch (_state) {
            case DetectorState.Idle:
                if (level.Session.Area.ID == 4 && level.Session.Level == "b-08b")
                    _state = DetectorState.WaitingForJump1;
                break;

            case DetectorState.WaitingForJump1:
                _jump1Buffer.UpdateEarly(Input.Jump, canJump);
                _jump1Buffer.UpdateLate(canJump);
                break;

            case DetectorState.WaitingForDash1:
                _dash1Buffer.UpdateEarly(Input.Dash, canDash);
                _dash1Buffer.UpdateLate(canDash);
                break;

            case DetectorState.WaitingForSuperWallJump1:
                _swj1Buffer.UpdateEarly(Input.Jump, canWallJump);
                _swj1Buffer.UpdateLate(canWallJump);
                break;

            case DetectorState.WaitingForDash2:
                _dash2Buffer.UpdateEarly(Input.Dash, canDash);
                _dash2Buffer.UpdateLate(canDash);

                if (!_rightReleasedBeforeFreeze
                    && Input.MoveX != 1
                    && Engine.FreezeTimer <= 0f) {
                    _rightReleasedBeforeFreeze = true;
                    _framesSinceRelease        = 0;
                    Logger.Log(LogLevel.Info, LogTag, "[HCB] right released before freeze");
                } else if (_rightReleasedBeforeFreeze && Engine.FreezeTimer <= 0f) {
                    _framesSinceRelease++;
                }
                break;

            case DetectorState.WaitingForSuperWallJump2:
                _swj2Buffer.UpdateEarly(Input.Jump, canWallJump);
                _swj2Buffer.UpdateLate(canWallJump);
                break;

            case DetectorState.WaitingForJump2:
                _jump2Buffer.UpdateEarly(Input.Jump, canJump);
                _jump2Buffer.UpdateLate(canJump);
                break;

            case DetectorState.Terminated:
                break;
        }
    }

    private static void OnConsumeBuffer(On.Monocle.VirtualButton.orig_ConsumeBuffer orig,
                                        VirtualButton self) {
        if (self == Input.Jump) {
            _jump1Buffer?.Capture(self);
            _swj1Buffer?.Capture(self);
            _swj2Buffer?.Capture(self);
            _jump2Buffer?.Capture(self);
        } else if (self == Input.Dash) {
            _dash1Buffer?.Capture(self);
            _dash2Buffer?.Capture(self);
        }
        orig(self);
    }

    private static void OnConsumePress(On.Monocle.VirtualButton.orig_ConsumePress orig,
                                       VirtualButton self) {
        if (self == Input.Jump) {
            _jump1Buffer?.Capture(self);
            _swj1Buffer?.Capture(self);
            _swj2Buffer?.Capture(self);
            _jump2Buffer?.Capture(self);
        } else if (self == Input.Dash) {
            _dash1Buffer?.Capture(self);
            _dash2Buffer?.Capture(self);
        }
        orig(self);
    }

    private static void OnPlayerJump(On.Celeste.Player.orig_Jump orig, Player self,
                                     bool particles, bool playSfx) {
        orig(self, particles, playSfx);

        if (!AxiomeToolboxModule.Settings.Enabled || !AxiomeToolboxModule.Settings.DetectHCB) return;

        if (_state == DetectorState.WaitingForJump1) {
            _jump1Buffer.OnActionFired();
            _state = DetectorState.WaitingForDash1;
            Logger.Log(LogLevel.Info, LogTag, "[Jump] → WaitingForDash1");
        } else if (_state == DetectorState.WaitingForJump2) {
            _jump2Buffer.OnActionFired();
            Logger.Log(LogLevel.Info, LogTag, "[Jump] → Terminated");
            Terminate();
        }
    }

    private static int OnPlayerStartDash(On.Celeste.Player.orig_StartDash orig, Player self) {
        int result = orig(self);

        if (!AxiomeToolboxModule.Settings.Enabled || !AxiomeToolboxModule.Settings.DetectHCB) return result;

        if (_state == DetectorState.WaitingForDash1) {
            _dash1Buffer.OnActionFired();
            _state = DetectorState.WaitingForSuperWallJump1;
            Logger.Log(LogLevel.Info, LogTag, "[Dash] → WaitingForSuperWallJump1");
        } else if (_state == DetectorState.WaitingForDash2) {
            _dash2Buffer.OnActionFired();

            if (_rightReleasedBeforeFreeze)
                NotificationUtils.Show(
                    string.Format(Dialog.Get(DialogIds.HCBRightReleasedEarlyId), _framesSinceRelease));

            _rightReleasedBeforeFreeze = false;
            _framesSinceRelease        = 0;
            _state = DetectorState.WaitingForSuperWallJump2;
            Logger.Log(LogLevel.Info, LogTag, "[Dash] → WaitingForSuperWallJump2");
        }

        return result;
    }

    private static void OnPlayerSuperWallJump(On.Celeste.Player.orig_SuperWallJump orig,
                                              Player self, int dir) {
        orig(self, dir);

        if (!AxiomeToolboxModule.Settings.Enabled || !AxiomeToolboxModule.Settings.DetectHCB) return;

        if (_state == DetectorState.WaitingForSuperWallJump1) {
            _swj1Buffer.OnActionFired();
            _state = DetectorState.WaitingForDash2;
            Logger.Log(LogLevel.Info, LogTag, "[SWJ] → WaitingForDash2");
        } else if (_state == DetectorState.WaitingForSuperWallJump2) {
            _swj2Buffer.OnActionFired();
            _state = DetectorState.WaitingForJump2;
            Logger.Log(LogLevel.Info, LogTag, "[SWJ] → WaitingForJump2");
        }
    }
}