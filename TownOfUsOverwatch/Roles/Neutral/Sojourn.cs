using MiraAPI.Roles;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Sojourn;

public class SojournRole : NeutralRole, ICustomRole
{
    public string RoleName => "Sojourn";
    public string RoleLongDescription => "Overclock to kill in bursts";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new color32(255, 255, 255, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Custom;

    public CustomRoleConfiguration Configuration => new(this)
    {
        UseVanillaKillButton = true,
        CanGetKilled = true,
        CanUseVent = true,
    };

    // you can reuse role options groups between roles.
    public RoleOptionsGroup RoleOptionsGroup { get; } = new("Sojourn", RoleColor); // unknown

    [HideFromIl2Cpp]
    public TeamIntroConfiguration? IntroConfiguration { get; } = new(
        RoleColor,
        "SOJOURN",
        "Overclock to kill in bursts.");

    public override void SpawnTaskHeader(PlayerControl playerControl)
    {
        // remove existing task header.
    }

    public override bool DidWin(GameOverReason gameOverReason)
    {
        return gameOverReason == CustomGameOver.GameOverReason<NeutralKillerGameOver>();
    }
}