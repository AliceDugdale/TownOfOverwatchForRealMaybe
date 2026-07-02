using MiraAPI.Roles;
using TownOfUsOverwatch;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Mercy;

public class MercyRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Mercy";
    public string RoleLongDescription => "Protect your target at all costs";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new color32(240, 216, 164, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Custom;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
