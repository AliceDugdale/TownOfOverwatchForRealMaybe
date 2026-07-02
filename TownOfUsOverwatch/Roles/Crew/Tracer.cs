using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class TracerRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Tracer";
    public string RoleLongDescription => "Blink forward to cover more ground, and recall to your previous location";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(251, 171, 43, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
