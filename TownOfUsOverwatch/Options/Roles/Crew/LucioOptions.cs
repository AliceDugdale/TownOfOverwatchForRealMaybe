using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using TownOfUsOverwatch.Roles.Crew;

namespace TownOfUsOverwatch.Options.Roles;

public class LucioOptions : AbstractOptionGroup<LucioRole>
{
    public override string GroupName => "Lucio";

    [ModdedNumberOption("Sound Barrier Duration", 1f, 5f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float SoundBarrierDuration { get; set; } = 2.5f;

    [ModdedNumberOption("Sound Barrier Cooldown", 15f, 90f, 5f, MiraNumberSuffixes.Seconds)]
    public float SoundBarrierCooldown { get; set; } = 45f;

    [ModdedNumberOption("Sound Barrier Max Uses", 1f, 5f, 1f, MiraNumberSuffixes.None)]
    public float SoundBarrierMaxUses { get; set; } = 3f;

    [ModdedNumberOption("Sound Barrier Range", 0.25f, 5f, 0.25f, MiraNumberSuffixes.Multiplier, "0.00")]
    public float SoundBarrierRadius { get; set; } = 1f;


}
