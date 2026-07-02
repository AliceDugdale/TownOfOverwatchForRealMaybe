using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class MizukiRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Mizuki";
    public string RoleLongDescription => "Contain a player to a small area";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(58, 175, 172, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
