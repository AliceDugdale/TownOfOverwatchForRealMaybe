using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class BallRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Wrecking Ball";
    public string RoleLongDescription => "Vent around to traverse the map quickly";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(252, 196, 88, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };

    public override bool? CanVent()
    {
        return true;
    }
}
