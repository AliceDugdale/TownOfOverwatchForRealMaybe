using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using TownOfUsOverwatch.Roles.Crew;

namespace TownOfUsOverwatch.Options.Roles;

public class SheriffOptions : AbstractOptionGroup<CassidyRole>
{
    public override string GroupName => "Sheriff";

    [ModdedNumberOption("Sheriff Duration", 10f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float SheriffDuration { get; set; } = 27.5f;
}
