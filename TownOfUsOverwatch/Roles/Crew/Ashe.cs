using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using MiraAPI.Utilities;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class AsheRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Ashe";
    public string RoleLongDescription => "B.O.B. will protect you with his life";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(225, 48, 42, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;
    public bool HasBob => true; // add an alert at meeting

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
    public void OnActivate()
    {
        Player.AddModifier<InvulnerabilityModifier>();
    }
    // If bob is dead 
    public void BeforeMurderEventHandler(BeforeMurderEvent @event, PlayerControl player, PlayerControl source)
    {
        //var source = @event.Source;
        var target = @event.Target;
        if (HasBob && source != null && target != null && target.PlayerId == Player.PlayerId)
        {
            @event.Cancel();
            source.SetKillTimer(PlayerControl.GameOptions.KillCooldown);
            Player.RemoveModifier<InvulnerabilityModifier>();
        }
        else
        {
            PlayerControl.LocalPlayer.RpcCustomMurder(target, MeetingCheck.OutsideMeeting);
        }
    }
}
