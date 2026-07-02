using MiraAPI.Roles;
using TownOfUsOverwatch;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Sombra;

public class SombraRole : ImpostorRole, ICustomRole
{
    public string RoleName => "Sombra";
    public string RoleLongDescription => "Place a translocator and teleport to it at will";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new color32(94, 76, 130, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
