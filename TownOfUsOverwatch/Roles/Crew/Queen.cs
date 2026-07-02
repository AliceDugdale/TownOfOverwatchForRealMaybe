using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class QueenRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Junker Queen";
    public string RoleLongDescription => "Gives a speed boost to nearby players";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(73, 106, 140, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };


}
