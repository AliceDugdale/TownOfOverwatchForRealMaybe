using MiraAPI.Roles;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.JPC;

public class JPCRole : NeutralRole, ICustomRole
{
    public string RoleName => "Jetpack Cat";
    public string RoleLongDescription => "Drag around others against their will";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new color32(244, 196, 141, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Custom;

    public CustomRoleConfiguration Configuration => new(this)
    {
        UseVanillaKillButton = true,
        CanGetKilled = true,
        CanUseVent = true,
    };

    // you can reuse role options groups between roles.
    public RoleOptionsGroup RoleOptionsGroup { get; } = new("Jetpack Cat", RoleColor); // unknown

    [HideFromIl2Cpp]
    public TeamIntroConfiguration? IntroConfiguration { get; } = new(
        RoleColor,
        "JETPACK CAT",
        "Win with the crew in the most annoying way possible.");

    public override void SpawnTaskHeader(PlayerControl playerControl)
    {
        // remove existing task header.
    }

    public override bool DidWin(GameOverReason gameOverReason)
    {
        return gameOverReason == CustomGameOver.GameOverReason<NeutralKillerGameOver>();
    }
}