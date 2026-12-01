using Dalamud.Game.ClientState.Conditions;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
using Dalamud.Bindings.ImGui;
using SimpleTweaksPlugin.Events;
using SimpleTweaksPlugin.TweakSystem;

namespace SimpleTweaksPlugin.Tweaks;

[TweakName("Combat Movement Type Control")]
[TweakDescription("Set movement type between Standard and Legacy when in/out of combat or when weapon is drawn/sheathed.")]
[TweakAutoConfig]
public unsafe class CombatMovementControl : Tweak {
    public enum MoveModeType {
        Ignore = -1,
        Standard,
        Legacy,
    }

    public class Configs : TweakConfig {
        public MoveModeType InCombat = MoveModeType.Ignore;
        public MoveModeType OutOfCombat = MoveModeType.Ignore;
        public MoveModeType WeaponDrawn = MoveModeType.Ignore;
        public MoveModeType WeaponSheathed = MoveModeType.Ignore;
    }

    public Configs Config { get; private set; }

    protected void DrawConfig() {
        void ShowOption(string label, ref MoveModeType c) {
            if (ImGui.BeginCombo(label, MoveModeName(c))) {
                if (ImGui.Selectable(TwLoc.WithId(MoveModeName(MoveModeType.Ignore), nameof(MoveModeType.Ignore)), c == MoveModeType.Ignore)) c = MoveModeType.Ignore;
                if (ImGui.Selectable(TwLoc.WithId(MoveModeName(MoveModeType.Standard), nameof(MoveModeType.Standard)), c == MoveModeType.Standard)) c = MoveModeType.Standard;
                if (ImGui.Selectable(TwLoc.WithId(MoveModeName(MoveModeType.Legacy), nameof(MoveModeType.Legacy)), c == MoveModeType.Standard)) c = MoveModeType.Legacy;
                ImGui.EndCombo();
            }
        }

        ShowOption(TwLoc.T("Out of Combat"), ref Config.OutOfCombat);
        ShowOption(TwLoc.T("In Combat"), ref Config.InCombat);
        ShowOption(TwLoc.T("Weapon Drawn"), ref Config.WeaponDrawn);
        ShowOption(TwLoc.T("Weapon Sheathed"), ref Config.WeaponSheathed);
    }

    protected override void Enable() {
        Service.Condition.ConditionChange += OnConditionChange;
    }

    private bool? previousUnsheathedState;

    [FrameworkUpdate]
    private void OnFrameworkUpdate() {
        var unsheathedState = UIState.Instance()->WeaponState.IsUnsheathed;
        if (previousUnsheathedState == null) {
            previousUnsheathedState = unsheathedState;
            return;
        }

        if (unsheathedState != previousUnsheathedState) {
            previousUnsheathedState = unsheathedState;
            var v = unsheathedState ? Config.WeaponDrawn : Config.WeaponSheathed;
            if (v == MoveModeType.Ignore) return;
            Service.GameConfig.UiControl.Set("MoveMode", (uint)v);
        }
    }

    private void OnConditionChange(ConditionFlag flag, bool value) {
        if (flag == ConditionFlag.InCombat) {
            var v = value ? Config.InCombat : Config.OutOfCombat;
            if (v == MoveModeType.Ignore) return;
            Service.GameConfig.UiControl.Set("MoveMode", (uint)v);
        }
    }

    protected override void Disable() {
        Service.Condition.ConditionChange -= OnConditionChange;
    }

    private static string MoveModeName(MoveModeType value) => value switch {
        MoveModeType.Ignore => TwLoc.T("Ignore"),
        MoveModeType.Standard => TwLoc.T("Standard"),
        MoveModeType.Legacy => TwLoc.T("Legacy"),
        _ => value.ToString(),
    };
}
