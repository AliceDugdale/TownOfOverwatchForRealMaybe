using MiraAPI.Roles;
using TownOfUsOverwatch;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Moira;

public class MoiraRole : ImpostorRole, ICustomRole
{
    public string RoleName => "Moira";
    public string RoleLongDescription => "Fade to travel quickly out of bad situations";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new color32(162, 60, 44, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
