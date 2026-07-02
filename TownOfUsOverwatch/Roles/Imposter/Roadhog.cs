using MiraAPI.Roles;
using TownOfUsOverwatch;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Roadhog;

public class RoadhogRole : ImpostorRole, ICustomRole
{
    public string RoleName => "Roadhog";
    public string RoleLongDescription => "Pull your target in to make the kill easier";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new color32(216, 134, 110, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
