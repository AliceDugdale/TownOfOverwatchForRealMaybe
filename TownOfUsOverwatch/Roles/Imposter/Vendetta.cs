using MiraAPI.Roles;
using TownOfUsOverwatch;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Vendetta;

public class VendettaRole : ImpostorRole, ICustomRole
{
    public string RoleName => "Vendetta";
    public string RoleLongDescription => "Slice your sword killing through walls";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new color32(183, 40, 40, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
