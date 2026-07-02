using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class LifeweaverRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Lifeweaver";
    public string RoleLongDescription => "Pull someone towards you";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(240, 113, 140, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
