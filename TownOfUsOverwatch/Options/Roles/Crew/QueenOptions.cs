using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using TownOfUsOverwatch.Roles.Crew;

namespace TownOfUsOverwatch.Options.Roles;

public class QueenOptions : AbstractOptionGroup<QueenRole>
{
    public override string GroupName => "Queen";

    [ModdedNumberOption("Commanding Shout Duration", 1f, 5f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float ShoutDuration { get; set; } = 2.5f;

    [ModdedNumberOption("Commanding Shout Cooldown", 15f, 90f, 5f, MiraNumberSuffixes.Seconds)]
    public float ShoutCooldown { get; set; } = 45f;

    [ModdedNumberOption("Commanding Shout Max Uses", 1f, 5f, 1f, MiraNumberSuffixes.None)]
    public float ShoutMaxUses { get; set; } = 3f;

    [ModdedNumberOption("Commanding Shout Range", 0.25f, 5f, 0.25f, MiraNumberSuffixes.Multiplier, "0.00")]
    public float ShoutRadius { get; set; } = 1f;

    [ModdedNumberOption("Commanding Shout Speed", 1.05f, 2.5f, 0.05f, MiraNumberSuffixes.Multiplier, "0.00")]
    public float ShoutSpeed { get; set; } = 1.5f;


}
