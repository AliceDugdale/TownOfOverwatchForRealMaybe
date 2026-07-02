using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using TownOfUsOverwatch.Roles.Crew;

namespace TownOfUsOverwatch.Options.Roles;

public class KirikoOptions : AbstractOptionGroup<KirikoRole>
{
    public override string GroupName => "Kiriko";

    [ModdedNumberOption("Suzu Cooldown", 5f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float SuzuCooldown { get; set; } = 25f;


}
