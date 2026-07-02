using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class JunoRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Juno";
    public string RoleLongDescription => "Create a speed ring to boost players";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(61, 69, 132, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };

    
}
