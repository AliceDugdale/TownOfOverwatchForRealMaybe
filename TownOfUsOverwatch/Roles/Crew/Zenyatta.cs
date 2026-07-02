using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class ZenyattaRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Zenyatta";
    public string RoleLongDescription => "Can transcend to move fast while invincible";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(228, 213, 111, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };
}
