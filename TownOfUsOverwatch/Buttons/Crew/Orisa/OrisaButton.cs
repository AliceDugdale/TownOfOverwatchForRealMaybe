using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Keybinds;
using MiraAPI.Utilities.Assets;
using Reactor.Utilities;
using System.Collections;
using TownOfUs.Modifiers.Crewmate;
using TownOfUsOverwatch;
using TownOfUsOverwatch.Options.Roles;
using UnityEngine;

namespace TownOfUsOverwatch.Buttons.Crew.Orisa;

public class OrisaButton : CustomActionButton
{
    public override string Name => "Fortify";
    
    public override float Cooldown => OptionGroupSingleton<OrisaOptions>.Instance.FortifyCooldown.Value;
    public override float EffectDuration => OptionGroupSingleton<OrisaOptions>.Instance.FortifyDuration;
    public override int MaxUses => (int)OptionGroupSingleton<OrisaOptions>.Instance.FortifyUses;
    public override LoadableAsset<Sprite> Sprite => ExampleAssets.FortifyButton;
    public override Color TextOutlineColor => new Color32(221, 176, 152, 255); 
    public override MiraKeybind? Keybind => MiraGlobalKeybinds.PrimaryAbility;

    public override bool Enabled(RoleBehaviour? role)
    {
        return role is OrisaRole;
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
        PlayerControl.LocalPlayer.RpcAddModifier<FortifyModifier>();
        OverrideName(TouLocale.Get("TouRoleOrisaFortifying", "Fortifying"));
    }

    public override void OnEffectEnd()
    {
        OverrideName(TouLocale.Get("TouRoleOrisaFortify", "Fortify"));
    }
}