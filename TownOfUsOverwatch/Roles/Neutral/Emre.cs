using MiraAPI.Roles;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Emre;

public class EmreRole : NeutralRole, ICustomRole
{
    public string RoleName => "Emre";
    public string RoleLongDescription => "The program orders you to kill everyone";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new color32(182, 62, 43, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Custom;

    public CustomRoleConfiguration Configuration => new(this)
    {
        UseVanillaKillButton = true,
        CanGetKilled = true,
        CanUseVent = true,
    };

    // you can reuse role options groups between roles.
    public RoleOptionsGroup RoleOptionsGroup { get; } = new("Emre", RoleColor); // unknown

    [HideFromIl2Cpp]
    public TeamIntroConfiguration? IntroConfiguration { get; } = new(
        RoleColor,
        "EMRE",
        "You are alone, kill everyone.");

    public override void SpawnTaskHeader(PlayerControl playerControl)
    {
        // remove existing task header.
    }

    public override bool DidWin(GameOverReason gameOverReason)
    {
        return gameOverReason == CustomGameOver.GameOverReason<NeutralKillerGameOver>();
    }
}