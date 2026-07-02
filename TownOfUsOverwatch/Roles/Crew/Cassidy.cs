using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using Reactor.Networking.Attributes;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class CassidyRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Cassidy"; 
    public string RoleLongDescription => "Shoot the imposter to save the crewmates";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(195, 78, 69, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;
    public bool HasMisfired { get; set; }

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };

    [MethodRpc((uint)TownOfUsRpc.SheriffMisfire)]
    public static void RpcSheriffMisfire(PlayerControl sheriff)
    {
        if (LobbyBehaviour.Instance)
        {
            MiscUtils.RunAnticheatWarning(sheriff);
            return;
        }
        if (sheriff.Data.Role is not CassidyRole role)
        {
            Error("RpcSheriffMisfire - Invalid sheriff");
            return;
        }

        role.HasMisfired = true;

        if (GameHistory.PlayerStats.TryGetValue(sheriff.PlayerId, out var stats))
        {
            stats.IncorrectKills += 1;
        }
    }
}