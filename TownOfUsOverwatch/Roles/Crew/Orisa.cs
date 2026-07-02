using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class OrisaRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Orisa";
    public int Fortifies { get; set; }
    public string RoleLongDescription => "Put a shield on yourself in scary situations";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(245, 236, 54, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };

    public override void Initialize(PlayerControl player)
    {
        RoleBehaviourStubs.Initialize(this, player);
        Fortifies = (int)OptionGroupSingleton<OrisaOptions>.Instance.FortifyUses;
    }

}
