using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class ZaryaRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Zarya";
    public string RoleLongDescription => "Put a protective barrier on someone";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(210, 72, 180, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
