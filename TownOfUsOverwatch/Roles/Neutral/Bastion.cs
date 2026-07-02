using MiraAPI.Roles;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Bastion;

public class BastionRole : NeutralRole, ICustomRole
{
    public string RoleName => "Bastion";
    public string RoleLongDescription => "Mortar strike from above";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new color32(181, 180, 158, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Custom;

    public CustomRoleConfiguration Configuration => new(this)
    {
        UseVanillaKillButton = true,
        CanGetKilled = true,
        CanUseVent = true,
    };

    // you can reuse role options groups between roles.
    public RoleOptionsGroup RoleOptionsGroup { get; } = new("Bastion", RoleColor); // unknown

    [HideFromIl2Cpp]
    public TeamIntroConfiguration? IntroConfiguration { get; } = new(
        RoleColor,
        "BASTION",
        "Drone strike everyone");

    public override void SpawnTaskHeader(PlayerControl playerControl)
    {
        // remove existing task header.
    }

    public override bool DidWin(GameOverReason gameOverReason)
    {
        return gameOverReason == CustomGameOver.GameOverReason<NeutralKillerGameOver>();
    }
}