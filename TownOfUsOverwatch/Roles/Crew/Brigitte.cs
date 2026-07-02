using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class BrigitteRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Brigitte";
    public string RoleLongDescription => "Knock someone back with your whip";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(131, 63, 38, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
 