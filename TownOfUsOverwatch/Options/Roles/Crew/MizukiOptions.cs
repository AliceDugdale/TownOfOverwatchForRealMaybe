using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using TownOfUsOverwatch.Roles.Crew;

namespace TownOfUsOverwatch.Options.Roles;

public class MizukiOptions : AbstractOptionGroup<MizukiRole>
{
    public override string GroupName => "Mizuki";

    [ModdedNumberOption("ChainDuration", 1f, 5f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float ChainDuration { get; set; } = 2.5f;

    [ModdedNumberOption("ChainCooldown", 15f, 90f, 5f, MiraNumberSuffixes.Seconds)]
    public float ChainCooldown { get; set; } = 45f;

    [ModdedNumberOption("ChainMaxUses", 1f, 5f, 1f, MiraNumberSuffixes.None)]
    public float ChainMaxUses { get; set; } = 3f;

    [ModdedNumberOption("ChainRange", 0.25f, 2.5f, 0.25f, MiraNumberSuffixes.Multiplier, "0.00")]
    public float ChainRadius { get; set; } = 0.5f;

    [ModdedToggleOption("ChainMoveInMenu")]
    public bool MoveWithMenu { get; set; } = true;

}
