using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class TorbjornRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Torbjorn";
    public string RoleLongDescription => "Place a turret that points to the nearest player";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(150, 52, 42, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
