using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class SymmetraRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Symmetra";
    public string RoleLongDescription => "Place two teleporters for anyone to use";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(24, 164, 225, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
