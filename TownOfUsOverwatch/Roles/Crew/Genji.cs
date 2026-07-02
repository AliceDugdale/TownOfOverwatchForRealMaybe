using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Example.Options.Roles;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class GenjiRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Genji";
    public int Deflects { get; set; }
    public string RoleLongDescription => "Deflect anything to the caster";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(125, 227, 0, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };

    public override void Initialize(PlayerControl player)
    {
        RoleBehaviourStubs.Initialize(this, player);
        Deflects = (int)OptionGroupSingleton<GenjiOptions>.Instance.DeflectUses;
    }
}
