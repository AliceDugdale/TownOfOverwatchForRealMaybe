using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class MeiRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Mei";
    public string RoleLongDescription => "Create a wall to stop people";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(234, 234, 234, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}

// i cba with mei rn