using MiraAPI.Roles;
using TownOfUsOverwatch;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Mauga;

public class MaugaRole : ImpostorRole, ICustomRole
{
    public string RoleName => "Mauga";
    public string RoleLongDescription => "Cage a group of people with no escape";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new color32(232, 122, 31, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
