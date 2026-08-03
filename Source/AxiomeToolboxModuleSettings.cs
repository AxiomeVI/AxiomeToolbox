using Microsoft.Xna.Framework.Input;
using Celeste.Mod.AxiomeToolbox.Timeline;

namespace Celeste.Mod.AxiomeToolbox;
[SettingName(DialogIds.AxiomeToolboxId)]
public class AxiomeToolboxModuleSettings : EverestModuleSettings {

    public bool Enabled { get; set; } = true;
    public bool StopTimerWhenPaused { get; set; } = false;

    [SettingName(DialogIds.PlaceCheckpointId)]
    [SettingSubText(DialogIds.KeybindComboSubId)]
    [DefaultButtonBinding(0, Keys.None)]
    public ButtonBinding PlaceCheckpoint { get; set; }

    [SettingName(DialogIds.ClearCheckpointId)]
    [SettingSubText(DialogIds.KeybindComboSubId)]
    [DefaultButtonBinding(0, Keys.None)]
    public ButtonBinding ClearCheckpoints { get; set; }

    [SettingName(DialogIds.CheckpointColorId)]
    [SettingSubText(DialogIds.CheckpointColorSubTextId)]
    public string CheckpointColor { get; set; } = "00FFFF";  // Cyan

    [SettingName(DialogIds.DetectBadCornerBoostId)]
    public bool DetectBadCornerBoost { get; set; } = false;

    [SettingName(DialogIds.DetectLostDeathFramesId)]
    public bool DetectLostDeathFrames { get; set; } = true;

    [SettingName(DialogIds.DetectMenuTimingLossId)]
    public bool DetectMenuTimingLoss { get; set; } = true;

    [SettingName(DialogIds.DetectFailedWaterBoostId)]
    public bool DetectFailedWaterBoost { get; set; } = false;

    [SettingName(DialogIds.DetectSecondBlocklessId)]
    public bool DetectSecondBlockless { get; set; } = false;
    
    [SettingName(DialogIds.DetectPlexId)]
    public bool DetectPlex { get; set; } = false;

    [SettingName(DialogIds.DetectHCBId)]
    public bool DetectHCB { get; set; } = false;

    [SettingName(DialogIds.DetectTASAwakeId)]
    public bool DetectTASAwake { get; set; } = false;

    [SettingName(DialogIds.TimelineEnabledId)]
    [SettingIgnore]
    public bool TimelineEnabled { get; set; } = false;

    [SettingName(DialogIds.TimelinePositionId)]
    [SettingIgnore]
    public HudCorner TimelinePosition { get; set; } = HudCorner.BottomRight;

    [SettingName(DialogIds.TimelineWindowSizeId)]
    [SettingIgnore]
    public int TimelineWindowSize { get; set; } = 120;

    [SettingName(DialogIds.TimelineInspectId)]
    [SettingSubText(DialogIds.KeybindComboSubId)]
    [DefaultButtonBinding(0, Keys.None)]
    public ButtonBinding TimelineInspect { get; set; }
}
