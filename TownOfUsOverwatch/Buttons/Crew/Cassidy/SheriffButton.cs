using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Keybinds;
using MiraAPI.Modifiers;
using MiraAPI.Utilities;
using MiraAPI.Utilities.Assets;
using TownOfUsOverwatch.Options.Roles;
using UnityEngine;

namespace TownOfUsOverwatch.Buttons.Crew.Cassidy;

public class SheriffButton : CustomActionButton<PlayerControl>
{
    public override string Name => "Sheriff";

    public override float Cooldown => OptionGroupSingleton<SheriffOptions>.Instance.SheriffCooldown;

    public override LoadableAsset<Sprite> Sprite => ExampleAssets.SheriffShootSprite;
    public override MiraKeybind? Keybind => MiraGlobalKeybinds.PrimaryAbility;
    public static bool Usable =>
        OptionGroupSingleton<SheriffOptions>.Instance.FirstRoundUse || TutorialManager.InstanceExists || DeathEventHandlers.CurrentRound > 1;

    public bool FailedShot { get; set; }

    public override bool CanUse()
    {
        return base.CanUse() && Usable && !FailedShot;
    }

    private void Misfire()
    {
        if (Target == null)
        {
            Error("Misfire: Target is null");
            return;
        }

        var missType = OptionGroupSingleton<CassidyOptions>.Instance.MisfireType;
        CassidyRole.RpcSheriffMisfire(PlayerControl.LocalPlayer);

        PlayerControl.LocalPlayer.RpcCustomMurder(PlayerControl.LocalPlayer, MeetingCheck.OutsideMeeting);
        
        FailedShot = true;
    }

    protected override void OnClick()
    {
        if (Target == null)
        {
            Error("Sheriff Shoot: Target is null");
            return;
        }

        if (Target.HasModifier<FirstDeadShield>())
        {
            return;
        }

        if (Target.HasModifier<BaseShieldModifier>())
        {
            return;
        }

        var targetTeam = Target.Data.Role.GetRoleTeam();
        var alignment = Target.Data.Role.GetRoleAlignment();
        var options = OptionGroupSingleton<CassidyOptions>.Instance;


        if (targetTeam == Crew || (targetTeam == Neutral && alignment != NeutralKilling))
        {
            Misfire();
        }
        else
        {
            PlayerControl.LocalPlayer.RpcCustomMurder(Target, MeetingCheck.OutsideMeeting);
        }
    }


    public override PlayerControl? GetTarget()
    {
        return PlayerControl.LocalPlayer.GetClosestPlayer(true, Distance);
    }

    public override void SetOutline(bool active)
    {
        Target?.cosmetics.SetOutline(active, new Il2CppSystem.Nullable<Color>(Palette.Blue));
    }

    public override bool IsTargetValid(PlayerControl? target)
    {
        return true;
    }

    public override bool Enabled(RoleBehaviour? role)
    {
        return role is CassidyRole;
    }
}
