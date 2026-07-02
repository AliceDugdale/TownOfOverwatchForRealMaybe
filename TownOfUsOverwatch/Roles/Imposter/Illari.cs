using MiraAPI.Roles;
using TownOfUsOverwatch;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Illari;

public class IllariRole : ImpostorRole, ICustomRole
{
    public string RoleName => "Illari";
    public string RoleLongDescription => "Slice your sword killing through walls";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new color32(175, 151, 102, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
