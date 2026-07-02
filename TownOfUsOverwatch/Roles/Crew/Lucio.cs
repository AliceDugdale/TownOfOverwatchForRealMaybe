using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class LucioRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Lucio";
    public string RoleLongDescription => "Beat to temporarily protect nearby crewmates";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(136, 215, 36, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };


}
