using TownOfUsOverwatch.Modifiers.Overwatch.Crew;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Keybinds;
using MiraAPI.Utilities.Assets;
using Reactor.Utilities;
using System.Collections;
using TownOfUs.Modifiers.Crewmate;
using TownOfUsOverwatch.Options.Roles;
using UnityEngine;

namespace TownOfUsOverwatch.Buttons.Crew.Genji;

public class GenjiButton : CustomActionButton
{
    public override string Name => "Deflect";

    public override float Cooldown => OptionGroupSingleton<GenjiOptions>.Instance.DeflectCooldown.Value;
    public override float EffectDuration => OptionGroupSingleton<GenjiOptions>.Instance.DeflectDuration;
    public override int MaxUses => (int)OptionGroupSingleton<GenjiOptions>.Instance.DeflectUses;
    public override LoadableAsset<Sprite> Sprite => ExampleAssets.DeflectButton;
    public override Color TextOutlineColor => new Color32(221, 176, 152, 255); 
    public override MiraKeybind? Keybind => MiraGlobalKeybinds.PrimaryAbility;

    public override bool Enabled(RoleBehaviour? role)
    {
        return role is GenjiRole;
    }

    public override void ClickHandler()
    {
        if (!CanClick())
        {
            return;
        }

        OnClick();
    }

    protected override void OnClick()
    {
        PlayerControl.LocalPlayer.RpcAddModifier<DeflectModifier>();
        OverrideName(TouLocale.Get("TouRoleGenjiDeflecting", "Deflecting"));
    }

    public override void OnEffectEnd()
    {
        OverrideName(TouLocale.Get("TouRoleGenjiDeflect", "Deflect"));
    }
}