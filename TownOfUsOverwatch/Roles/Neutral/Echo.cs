using TownOfUsOverwatch.GameOver;
using MiraAPI.Roles;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Echo;

public class EchoRole : NeutralRole, ICustomRole
{
    public string RoleName => "Echo";
    public string RoleLongDescription => "Remember your role from someone else";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new color32(140, 232, 254, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Custom;

    public CustomRoleConfiguration Configuration => new(this)
    {
        UseVanillaKillButton = true,
        CanGetKilled = true,
        CanUseVent = true,
    };

    // you can reuse role options groups between roles.
    public RoleOptionsGroup RoleOptionsGroup { get; } = new("Echo", RoleColor); // unknown 
    [HideFromIl2Cpp]
    public TeamIntroConfiguration? IntroConfiguration { get; } = new(
        RoleColor,
        "ECHO",
        "Remember your role from someone else");

    public override void SpawnTaskHeader(PlayerControl playerControl)
    {
        // remove existing task header.
    }

    public override bool DidWin(GameOverReason gameOverReason)
    {
        return gameOverReason == CustomGameOver.GameOverReason<NeutralKillerGameOver>();
    }
}