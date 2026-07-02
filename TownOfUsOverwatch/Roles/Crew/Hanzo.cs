using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class HanzoRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Hanzo";
    public string RoleLongDescription => "Use Sonar Arrow to see through walls"; // unsure if this is possible
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(55, 79, 125, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
