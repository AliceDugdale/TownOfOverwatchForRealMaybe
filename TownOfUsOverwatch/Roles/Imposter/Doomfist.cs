using MiraAPI.Roles;
using TownOfUsOverwatch;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Doomfist;

public class DoomfistRole : ImpostorRole, ICustomRole
{
    public string RoleName => "Doomfist";
    public string RoleLongDescription => "Meteor Strike to escape after a small charge up";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new color32(50, 52, 109, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
