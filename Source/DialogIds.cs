namespace Celeste.Mod.AxiomeToolbox;
public static class DialogIds {
    // Menu
    public const string AxiomeToolboxId = "AT_MOD";
    public const string EnabledId = "AT_ENABLED";
    public const string StopTimerWhenPausedId = "AT_STOP_TIMER_WHEN_PAUSED";
    public const string ClearCheckpointId = "AT_CLEAR_CHECKPOINT";
    public const string PlaceCheckpointId = "AT_PLACE_CHECKPOINT";
    public const string KeybindComboSubId  = "AT_KEYBIND_COMBO_SUB";
    public const string CheckpointColorId = "AT_CHECKPOINT_COLOR";
    public const string CheckpointColorSubTextId = "AT_CHECKPOINT_COLOR_SUB";
    public const string KeybindConfigId = "AT_KEYBIND_CONFIG";

    // Vanilla Celeste keybind UI keys (used in KeybindConfigUi)
    public const string KeyConfigTitle      = "KEY_CONFIG_TITLE";
    public const string BtnConfigTitle      = "BTN_CONFIG_TITLE";
    public const string KeyConfigChanging   = "KEY_CONFIG_CHANGING";
    public const string BtnConfigChanging   = "BTN_CONFIG_CHANGING";
    public const string BtnConfigNoController = "BTN_CONFIG_NOCONTROLLER";

    // Settings — detectors
    public const string DetectionRulesId        = "AT_DETECTION_RULES";
    public const string DetectBadCornerBoostId  = "AT_DETECT_BAD_CORNER_BOOST";
    public const string DetectLostDeathFramesId = "AT_DETECT_LOST_DEATH_FRAMES";
    public const string DetectMenuTimingLossId  = "AT_DETECT_MENU_TIMING_LOSS";
    public const string DetectFailedWaterBoostId = "AT_DETECT_FAILED_WATER_BOOST";

    // Timeline
    public const string TimelineSubmenuId    = "AT_TIMELINE";
    public const string TimelineEnabledId    = "AT_TIMELINE_ENABLED";
    public const string TimelinePositionId   = "AT_TIMELINE_POSITION";
    public const string TimelineWindowSizeId = "AT_TIMELINE_WINDOW_SIZE";
    public const string TimelineInspectId    = "AT_TIMELINE_INSPECT";

    // Bad Corner Boost
    public const string BadCBDetectedId = "AT_BAD_CB_DETECTED";

    // Death Confirm
    public const string LostDeathFramesId       = "AT_LOST_DEATH_FRAMES";
    public const string LostDeathFramesPluralId = "AT_LOST_DEATH_FRAMES_PLURAL";

    // Menu Timing
    public const string LostMenuFramesId       = "AT_LOST_MENU_FRAMES";
    public const string LostMenuFramesPluralId = "AT_LOST_MENU_FRAMES_PLURAL";

    // Water Boost
    public const string FailedWaterBoostId       = "AT_FAILED_WATER_BOOST";
    public const string FailedWaterBoostPluralId = "AT_FAILED_WATER_BOOST_PLURAL";

    // Second Blockless
    public const string DetectSecondBlocklessId       = "AT_DETECT_2ND_BLOCKLESS";
    public const string TwoBLBadPositionId            = "AT_2BL_BAD_POSITION";
    public const string TwoBLFirstJumpEarlyId         = "AT_2BL_FIRST_JUMP_EARLY";
    public const string TwoBLFirstJumpEarlyPluralId   = "AT_2BL_FIRST_JUMP_EARLY_PLURAL";
    public const string TwoBLFirstJumpLateId          = "AT_2BL_FIRST_JUMP_LATE";
    public const string TwoBLFirstJumpLatePluralId    = "AT_2BL_FIRST_JUMP_LATE_PLURAL";
    public const string TwoBLSecondJumpEarlyId        = "AT_2BL_SECOND_JUMP_EARLY";
    public const string TwoBLSecondJumpEarlyPluralId  = "AT_2BL_SECOND_JUMP_EARLY_PLURAL";
    public const string TwoBLSecondJumpLateId         = "AT_2BL_SECOND_JUMP_LATE";
    public const string TwoBLSecondJumpLatePluralId   = "AT_2BL_SECOND_JUMP_LATE_PLURAL";
    public const string TwoBLJumpHeldId               = "AT_2BL_JUMP_HELD";
    public const string TwoBLJumpHeldPluralId         = "AT_2BL_JUMP_HELD_PLURAL";
    
    // Plex
    public const string DetectPlexId             = "AT_DETECT_PLEX";
    public const string PlexTooMuchRightId        = "AT_PLEX_TOO_MUCH_RIGHT";
    public const string PlexExtJumpEarlyId        = "AT_PLEX_EXT_JUMP_EARLY";
    public const string PlexExtJumpEarlyPluralId  = "AT_PLEX_EXT_JUMP_EARLY_PLURAL";
    public const string PlexExtJumpLateId         = "AT_PLEX_EXT_JUMP_LATE";
    public const string PlexExtJumpLatePluralId   = "AT_PLEX_EXT_JUMP_LATE_PLURAL";
    public const string PlexExtJumpOkId           = "AT_PLEX_EXT_JUMP_OK";
    public const string PlexUprightEarlyId        = "AT_PLEX_UPRIGHT_EARLY";
    public const string PlexUprightEarlyPluralId  = "AT_PLEX_UPRIGHT_EARLY_PLURAL";
    public const string PlexUprightLateId         = "AT_PLEX_UPRIGHT_LATE";
    public const string PlexUprightLatePluralId   = "AT_PLEX_UPRIGHT_LATE_PLURAL";
    public const string PlexUprightGoodId         = "AT_PLEX_UPRIGHT_GOOD";

    // TAS Awake — settings
    public const string DetectTASAwakeId           = "AT_DETECT_TAS_AWAKE";

    // TAS Awake — Room 1
    public const string TASAwakeDash2NotBufferedId = "AT_TAS_AWAKE_DASH2_NOT_BUFFERED";
    public const string TASAwakeDash3NotBufferedId = "AT_TAS_AWAKE_DASH3_NOT_BUFFERED";
    public const string TASAwakeDash2TooEarlyId    = "AT_TAS_AWAKE_DASH2_TOO_EARLY";
    public const string TASAwakeDash3TooEarlyId    = "AT_TAS_AWAKE_DASH3_TOO_EARLY";

    // TAS Awake — Room 2
    // Vocabulary: bhop → ultra (1st downright) → jump after ultra → cb (CB jump) → dultra (2nd downright) → jump after dultra
    public const string TASAwakeBhopTooEarlyId                  = "AT_TAS_AWAKE_BHOP_TOO_EARLY";
    public const string TASAwakeBhopNotBufferedId               = "AT_TAS_AWAKE_BHOP_NOT_BUFFERED";
    public const string TASAwakeJumpNotHeldUltraId              = "AT_TAS_AWAKE_JUMP_NOT_HELD_ULTRA";
    public const string TASAwakeUltraFrame1Id                   = "AT_TAS_AWAKE_ULTRA_FRAME1";
    public const string TASAwakeUltraFrame2Id                   = "AT_TAS_AWAKE_ULTRA_FRAME2";
    public const string TASAwakeUltraEarlyId                    = "AT_TAS_AWAKE_ULTRA_EARLY";
    public const string TASAwakeUltraLateId                     = "AT_TAS_AWAKE_ULTRA_LATE";
    public const string TASAwakeJumpAfterUltraNotBufferedId     = "AT_TAS_AWAKE_JUMP_AFTER_ULTRA_NOT_BUFFERED";
    public const string TASAwakeJumpAfterUltraTooEarlyId        = "AT_TAS_AWAKE_JUMP_AFTER_ULTRA_TOO_EARLY";
    public const string TASAwakeCBNotBufferedId                 = "AT_TAS_AWAKE_CB_NOT_BUFFERED";
    public const string TASAwakeCBTooEarlyId                    = "AT_TAS_AWAKE_CB_TOO_EARLY";
    public const string TASAwakeJumpNotHeldDultraId             = "AT_TAS_AWAKE_JUMP_NOT_HELD_DULTRA";
    public const string TASAwakeDultraFrame2Id                  = "AT_TAS_AWAKE_DULTRA_FRAME2";
    public const string TASAwakeDultraEarlyId                   = "AT_TAS_AWAKE_DULTRA_EARLY";
    public const string TASAwakeDultraLateId                    = "AT_TAS_AWAKE_DULTRA_LATE";
    public const string TASAwakeJumpAfterDultraNotBufferedId    = "AT_TAS_AWAKE_JUMP_AFTER_DULTRA_NOT_BUFFERED";
    public const string TASAwakeJumpAfterDultraTooEarlyId       = "AT_TAS_AWAKE_JUMP_AFTER_DULTRA_TOO_EARLY";
    public const string TASAwakeJumpAfterDultraTooShortId       = "AT_TAS_AWAKE_JUMP_AFTER_DULTRA_TOO_SHORT";
    public const string TASAwakeJumpAfterDultraTooLongId        = "AT_TAS_AWAKE_JUMP_AFTER_DULTRA_TOO_LONG";
    public const string TASAwakeSpeedLowId                      = "AT_TAS_AWAKE_SPEED_LOW";
    public const string TASAwakeDownHeldBhopId                  = "AT_TAS_AWAKE_DOWN_HELD_BHOP";
    public const string TASAwakeDownHeldJumpAfterUltraId        = "AT_TAS_AWAKE_DOWN_HELD_JUMP_AFTER_ULTRA";
    public const string TASAwakeDownHeldCBId                    = "AT_TAS_AWAKE_DOWN_HELD_CB";

    // TAS Awake — Room 3
    // Vocabulary: bhop → cb → ultra1 → jump after ultra1 → ultra2
    public const string TASAwakeR3BhopTooEarlyId               = "AT_TAS_AWAKE_R3_BHOP_TOO_EARLY";
    public const string TASAwakeR3BhopTooLateId                = "AT_TAS_AWAKE_R3_BHOP_TOO_LATE";
    public const string TASAwakeR3CbTooEarlyId                 = "AT_TAS_AWAKE_R3_CB_TOO_EARLY";
    public const string TASAwakeR3CbNotBufferedId              = "AT_TAS_AWAKE_R3_CB_NOT_BUFFERED";
    public const string TASAwakeR3Ultra1EarlyId                = "AT_TAS_AWAKE_R3_ULTRA1_EARLY";
    public const string TASAwakeR3Ultra1LateId                 = "AT_TAS_AWAKE_R3_ULTRA1_LATE";
    public const string TASAwakeR3JumpNotHeldUltra1Id          = "AT_TAS_AWAKE_R3_JUMP_NOT_HELD_ULTRA1";
    public const string TASAwakeR3JumpAfterUltra1TooEarlyId    = "AT_TAS_AWAKE_R3_JUMP_AFTER_ULTRA1_TOO_EARLY";
    public const string TASAwakeR3JumpAfterUltra1NotBufferedId = "AT_TAS_AWAKE_R3_JUMP_AFTER_ULTRA1_NOT_BUFFERED";
    public const string TASAwakeR3DownHeldJumpAfterUltra1Id    = "AT_TAS_AWAKE_R3_DOWN_HELD_JUMP_AFTER_ULTRA1";
    public const string TASAwakeR3Ultra2EarlyId                = "AT_TAS_AWAKE_R3_ULTRA2_EARLY";
    public const string TASAwakeR3Ultra2LateId                 = "AT_TAS_AWAKE_R3_ULTRA2_LATE";
    public const string TASAwakeR3JumpNotHeldUltra2Id          = "AT_TAS_AWAKE_R3_JUMP_NOT_HELD_ULTRA2";

    // TAS Awake — Room 4
    // Vocabulary: crouch jump (downright) → bhop → ultra
    public const string TASAwakeR4DownNotHeldId              = "AT_TAS_AWAKE_R4_DOWN_NOT_HELD";
    public const string TASAwakeR4CrouchJumpTooEarlyId       = "AT_TAS_AWAKE_R4_CROUCH_JUMP_TOO_EARLY";
    public const string TASAwakeR4CrouchJumpNotBufferedId    = "AT_TAS_AWAKE_R4_CROUCH_JUMP_NOT_BUFFERED";
    public const string TASAwakeR4JumpTooShortId             = "AT_TAS_AWAKE_R4_JUMP_TOO_SHORT";
    public const string TASAwakeR4JumpTooLongId              = "AT_TAS_AWAKE_R4_JUMP_TOO_LONG";
    public const string TASAwakeR4BhopTooEarlyId             = "AT_TAS_AWAKE_R4_BHOP_TOO_EARLY";
    public const string TASAwakeR4BhopNotBufferedId          = "AT_TAS_AWAKE_R4_BHOP_NOT_BUFFERED";
    public const string TASAwakeR4JumpNotHeldUltraId         = "AT_TAS_AWAKE_R4_JUMP_NOT_HELD_ULTRA";
    public const string TASAwakeR4UltraEarlyId               = "AT_TAS_AWAKE_R4_ULTRA_EARLY";
    public const string TASAwakeR4UltraLateId                = "AT_TAS_AWAKE_R4_ULTRA_LATE";

    // HCB
    public const string DetectHCBId                      = "AT_DETECT_HCB";
    public const string HCBJump1NotBufferedId             = "AT_HCB_JUMP1_NOT_BUFFERED";
    public const string HCBDash1NotBufferedId             = "AT_HCB_DASH1_NOT_BUFFERED";
    public const string HCBSuperWallJump1NotBufferedId    = "AT_HCB_SWJ1_NOT_BUFFERED";
    public const string HCBDash2NotBufferedId             = "AT_HCB_DASH2_NOT_BUFFERED";
    public const string HCBRightReleasedEarlyId           = "AT_HCB_RIGHT_RELEASED_EARLY";
    public const string HCBSuperWallJump2NotBufferedId    = "AT_HCB_SWJ2_NOT_BUFFERED";
    public const string HCBJump2NotBufferedId             = "AT_HCB_JUMP2_NOT_BUFFERED";
}
