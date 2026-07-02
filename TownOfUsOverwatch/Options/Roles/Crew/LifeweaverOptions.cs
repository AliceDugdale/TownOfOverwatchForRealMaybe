using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using TownOfUsOverwatch.Roles.Crew;

namespace TownOfUsOverwatch.Options.Roles;

public class LifeweaverOptions : AbstractOptionGroup<LifeweaverRole>
{
    public override string GroupName => "Grip";

    [ModdedNumberOption("Grip Cooldown", 5f, 120f, 5f, MiraNumberSuffixes.Seconds)]
    public float ImmortalityCooldown { get; set; } = 30;

    [ModdedNumberOption("TouOptionLifeweaverMaxNumberofGrips", 1f, 15f, 1f, MiraNumberSuffixes.None, "0")]
    public float MaxNumGrips { get; set; } = 5f;

}
