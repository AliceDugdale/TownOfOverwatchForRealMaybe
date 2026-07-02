using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class SoldierRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Soldier";
    public string RoleLongDescription => "Your legs have enabled you to sprint";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(78, 95, 174, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
