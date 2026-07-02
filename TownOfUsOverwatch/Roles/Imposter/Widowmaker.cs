using MiraAPI.Roles;
using TownOfUsOverwatch;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Widowmaker;

public class WidowmakerRole : ImpostorRole, ICustomRole
{
    public string RoleName => "Widowmaker";
    public string RoleLongDescription => "Use your sniper for long range kills";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new color32(175, 175, 214, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
