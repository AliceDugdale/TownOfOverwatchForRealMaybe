using TownOfUsOverwatch.GameOver;
using MiraAPI.Roles;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Anran;

public class AnranRole : NeutralRole, ICustomRole
{
    public string RoleName => "Anran";
    public string RoleLongDescription => "Ignite everyone to win";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new color32(240, 118, 68, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Custom;

    public CustomRoleConfiguration Configuration => new(this)
    {
        UseVanillaKillButton = true,
        CanGetKilled = true,
        CanUseVent = true,
    };

    // you can reuse role options groups between roles.
    public RoleOptionsGroup RoleOptionsGroup { get; } = new("Anran", RoleColor); // unknown

    [HideFromIl2Cpp]
    public TeamIntroConfiguration? IntroConfiguration { get; } = new(
        RoleColor,
        "ANRAN",
        "Set the world ablaze.");

    public override void SpawnTaskHeader(PlayerControl playerControl)
    {
        // remove existing task header.
    }

    public override bool DidWin(GameOverReason gameOverReason)
    {
        return gameOverReason == CustomGameOver.GameOverReason<NeutralKillerGameOver>();
    }
}