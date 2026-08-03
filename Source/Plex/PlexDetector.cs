using System;
using Celeste.Mod.AxiomeToolbox.Integration;
using Microsoft.Xna.Framework;
using Monocle;

namespace Celeste.Mod.AxiomeToolbox.PlexDetector;

public static class PlexDetector {

    private enum DetectorState { Idle, WaitingForDemoDash, DemoDashing, ExtensionJumped, WaitingForUpright, Terminated }

    private readonly record struct Variant(int ExtFrame, int UprightMin, int UprightMax);

    private static readonly Variant[] Variants = {
        new(11, 6, 7),    // 2f window
        new(12, 6, 10),   // 5f window
        new(13, 7, 10),   // 4f window
    };

    private static DetectorState _state        = DetectorState.Idle;
    private static int           _rightFrames  = 0;
    private static int           _dashFrame    = 0;
    private static int           _extJumpFrame = 0;
    private static Variant       _variant;
    private static int           _uprightFrame = 0;

    private const int ExtJumpMin     = 11;
    private const int ExtJumpMax     = 13;
    private const int DashTimeout    = 25;
    private const int UprightTimeout = 30;

    public static void Load() {
        On.Monocle.Engine.Update         += OnEngineUpdate;
        On.Celeste.Player.StartDash      += OnPlayerStartDash;
        On.Celeste.Player.SuperJump      += OnPlayerSuperJump;
        On.Celeste.Player.Jump           += OnPlayerJump;
        Everest.Events.Level.OnLoadLevel += OnLoadLevel;
        Everest.Events.Level.OnExit      += OnLevelExit;
    }

    public static void Unload() {
        On.Monocle.Engine.Update         -= OnEngineUpdate;
        On.Celeste.Player.StartDash      -= OnPlayerStartDash;
        On.Celeste.Player.SuperJump      -= OnPlayerSuperJump;
        On.Celeste.Player.Jump           -= OnPlayerJump;
        Everest.Events.Level.OnLoadLevel -= OnLoadLevel;
        Everest.Events.Level.OnExit      -= OnLevelExit;
    }

    public static void Reset() {
        _state        = DetectorState.Idle;
        _rightFrames  = 0;
        _dashFrame    = 0;
        _extJumpFrame = 0;
        _uprightFrame = 0;
        _variant      = default;
    }

    private static void Terminate() {
        _state = DetectorState.Terminated;
    }

    private static void OnLoadLevel(Level level, Player.IntroTypes intro, bool fromLoader) => Reset();
    private static void OnLevelExit(Level level, LevelExit exit, LevelExit.Mode mode,
                                    Session session, HiresSnow snow) => Reset();

    private static bool IsInRoom(Level level) =>
        level.Session.Area.ID == 1 && level.Session.Level == "2";

    private static void OnEngineUpdate(On.Monocle.Engine.orig_Update orig,
                                       Engine self, GameTime gameTime) {
        orig(self, gameTime);

        if (!AxiomeToolboxModule.Settings.Enabled || !AxiomeToolboxModule.Settings.DetectPlex) return;
        if (Engine.Scene is not Level level) return;

        var player = level.Tracker.GetEntity<Player>();
        if (player == null) return;

        switch (_state) {
            case DetectorState.Idle:
                if (IsInRoom(level)) {
                    _rightFrames = 0;
                    _state = DetectorState.WaitingForDemoDash;
                }
                break;

            case DetectorState.WaitingForDemoDash:
                if (!IsInRoom(level)) {
                    Reset();
                    break;
                }
                if (Input.MoveX == 1)
                    _rightFrames++;
                break;

            case DetectorState.DemoDashing:
                _dashFrame++;
                if (_dashFrame > DashTimeout)
                    Terminate();
                break;

            case DetectorState.ExtensionJumped:
                // No counter — waiting for K jump
                break;

            case DetectorState.WaitingForUpright:
                _uprightFrame++;
                if (_uprightFrame > UprightTimeout)
                    Terminate();
                break;

            case DetectorState.Terminated:
                break;
        }
    }

    private static int OnPlayerStartDash(On.Celeste.Player.orig_StartDash orig, Player self) {
        if (!AxiomeToolboxModule.Settings.Enabled || !AxiomeToolboxModule.Settings.DetectPlex)
            return orig(self);

        int  result      = orig(self);

        if (_state == DetectorState.WaitingForDemoDash) {
            if (_rightFrames > 1)
                NotificationUtils.Show(string.Format(Dialog.Get(DialogIds.PlexTooMuchRightId), _rightFrames));

            _rightFrames = 0;
            _dashFrame   = 1;
            _state       = DetectorState.DemoDashing;
        }
        else if (_state == DetectorState.WaitingForUpright) {
            int frame = _uprightFrame;

            if (frame < _variant.UprightMin) {
                NotificationUtils.ShowFrameLoss(DialogIds.PlexUprightEarlyId, DialogIds.PlexUprightEarlyPluralId, _variant.UprightMin - frame);
            } else if (frame > _variant.UprightMax) {
                NotificationUtils.ShowFrameLoss(DialogIds.PlexUprightLateId, DialogIds.PlexUprightLatePluralId, frame - _variant.UprightMax);
            } else {
                NotificationUtils.Show(string.Format(
                    Dialog.Get(DialogIds.PlexUprightGoodId),
                    frame, _extJumpFrame
                ));
            }
            Terminate();
        }

        return result;
    }

    private static void OnPlayerSuperJump(On.Celeste.Player.orig_SuperJump orig, Player self) {
        orig(self);

        if (!AxiomeToolboxModule.Settings.Enabled || !AxiomeToolboxModule.Settings.DetectPlex) return;
        if (_state != DetectorState.DemoDashing) return;

        int frame = _dashFrame;

        if (frame < ExtJumpMin) {
            NotificationUtils.ShowFrameLoss(DialogIds.PlexExtJumpEarlyId, DialogIds.PlexExtJumpEarlyPluralId, ExtJumpMin - frame);
            Terminate();
            return;
        }

        if (frame > ExtJumpMax) {
            NotificationUtils.ShowFrameLoss(DialogIds.PlexExtJumpLateId, DialogIds.PlexExtJumpLatePluralId, frame - ExtJumpMax);
            Terminate();
            return;
        }

        _extJumpFrame = frame;
        _variant      = Array.Find(Variants, v => v.ExtFrame == frame);
        _state        = DetectorState.ExtensionJumped;

        NotificationUtils.Show(string.Format(Dialog.Get(DialogIds.PlexExtJumpOkId), frame));
    }

    private static void OnPlayerJump(On.Celeste.Player.orig_Jump orig, Player self,
                                     bool particles, bool playSfx) {
        orig(self, particles, playSfx);

        if (!AxiomeToolboxModule.Settings.Enabled || !AxiomeToolboxModule.Settings.DetectPlex) return;

        if (_state == DetectorState.DemoDashing) {
            int frame = _dashFrame;
            NotificationUtils.ShowFrameLoss(DialogIds.PlexExtJumpLateId, DialogIds.PlexExtJumpLatePluralId, frame - ExtJumpMax);
            Terminate();
        }
        else if (_state == DetectorState.ExtensionJumped) {
            _uprightFrame = 1;
            _state        = DetectorState.WaitingForUpright;
        }
    }
}