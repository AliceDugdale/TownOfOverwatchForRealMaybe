using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using TownOfUsOverwatch.Roles.Crew;

namespace TownOfUsOverwatch.Options.Roles;

public class JunoOptions : AbstractOptionGroup<JunoRole>
{
    public override string GroupName => "Juno";

    [ModdedNumberOption("Speed Ring Duration", 0f, 10f, 1f, MiraNumberSuffixes.Seconds)]
    public float SpeedRingDuration { get; set; } = 5f;

    [ModdedNumberOption("Speed Ring Cooldown", 5f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float SpeedRingCooldown { get; set; } = 30f;


}
