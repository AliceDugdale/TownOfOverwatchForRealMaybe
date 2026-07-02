using MiraAPI.Roles;
using TownOfUsOverwatch;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Hazard;

public class HazardRole : ImpostorRole, ICustomRole
{
    public string RoleName => "Hazard";
    public string RoleLongDescription => "Use your wall to bloke pathways";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new color32(50, 52, 109, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
