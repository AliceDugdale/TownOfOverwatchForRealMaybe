using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class BaptisteRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Baptiste";
    public string RoleLongDescription => "Throw down a temporary immortality field to protect crewmates";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(41, 91, 108, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
