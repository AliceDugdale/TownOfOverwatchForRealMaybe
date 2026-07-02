using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class KirikoRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Kiriko";
    public string RoleLongDescription => "Cleanse negative effects off others";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(189, 70, 76, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;
    public RoleAlignment RoleAlignment => RoleAlignment.CrewmateProtective; // add this line to every hero

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
