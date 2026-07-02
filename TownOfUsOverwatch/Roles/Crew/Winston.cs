using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class WinstonRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Winston";
    public string RoleLongDescription => "Creates a temporary bubble with full vision";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(149, 147, 168, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
