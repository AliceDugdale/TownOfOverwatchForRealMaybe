using MiraAPI.Roles;
using TownOfUsOverwatch;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Imposter.Ana;

public class AnaRole : ImposterRole, ICustomRole
{
    public string RoleName => "Ana";
    public string RoleLongDescription => "Put someone nearby to sleep temporarily";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new color32(66, 104, 185, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Imposter;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
