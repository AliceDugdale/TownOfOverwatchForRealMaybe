using MiraAPI.Roles;
using TownOfUsOverwatch;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Reaper;

public class ReaperRole : ImpostorRole, ICustomRole
{
    public string RoleName => "Reaper";
    public string RoleLongDescription => "area:cleared";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new color32(94, 96, 95, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
