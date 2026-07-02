using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class SigmaRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Sigma";
    public string RoleLongDescription => "You are schizophrenic";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(61, 167, 136, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
