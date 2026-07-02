using TownOfUsOverwatch.GameOver;
using MiraAPI.Roles;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Freja;

public class FrejaRole : NeutralRole, ICustomRole
{
    public string RoleName => "Freja";
    public string RoleLongDescription => "Take down your bounties to win";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new color32(82, 130, 144, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Custom;

    

    public CustomRoleConfiguration Configuration => new(this)
    {
        UseVanillaKillButton = true,
        CanGetKilled = true,
        CanUseVent = true,
    };

    // you can reuse role options groups between roles.
    public RoleOptionsGroup RoleOptionsGroup { get; } = new("Freja", RoleColor); // unknown

    [HideFromIl2Cpp]
    public TeamIntroConfiguration? IntroConfiguration { get; } = new(
        RoleColor,
        "FREJA",
        "Eliminate your targets to win.");

    public override void SpawnTaskHeader(PlayerControl playerControl)
    {
        // remove existing task header.
    }

    public override bool DidWin(GameOverReason gameOverReason)
    {
        return gameOverReason == CustomGameOver.GameOverReason<NeutralKillerGameOver>();
    }
}