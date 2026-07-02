using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class VentureRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Venture";
    public string RoleLongDescription => "Complete tasks to fix the ships systems";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(221, 182, 80, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
