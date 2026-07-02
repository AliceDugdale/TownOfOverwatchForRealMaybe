using MiraAPI.Roles;
using TownOfUsOverwatch;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Sierra;

public class SierraRole : ImpostorRole, ICustomRole
{
    public string RoleName => "Sierra";
    public string RoleLongDescription => "Drone strike those that apose you";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new color32(61, 136, 79, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
