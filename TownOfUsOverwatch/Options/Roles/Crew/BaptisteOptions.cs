using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using TownOfUsOverwatch.Roles.Crew;

namespace TownOfUsOverwatch.Options.Roles;

public class BaptisteOptions : AbstractOptionGroup<BaptisteRole>
{
    public override string GroupName => "Immortality";

    [ModdedNumberOption("Immortality Field Cooldown", 5f, 120f, 5f, MiraNumberSuffixes.Seconds)]
    public float ImmortalityCooldown { get; set; } = 30;

    // BELOW IS GOOD
    [ModdedNumberOption("Immortality Duration", 2.5f, 10f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float ImmortalityDuration { get; set; } = 5;

}
