using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using TownOfUsOverwatch.Roles.Crew;

namespace TownOfUsOverwatch.Options.Roles;

public class OrisaOptions : AbstractOptionGroup<OrisaRole>
{
    public override string GroupName => "Fortify";


    [ModdedNumberOption("Fortify Cooldown", 0f, 30f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float FortifyCooldown { get; set; } = 10f;

    [ModdedNumberOption("Fortify Duration", 2.5f, 15f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float FortifyDuration { get; set; } = 5f;

    [ModdedNumberOption("Fortify Uses", 1f, 10f, 1f, MiraNumberSuffixes.None)]
    public float FortifyUses { get; set; } = 5f;

    [ModdedToggleOption("TouOptionFortifyGetMoreUsesFromCompletingTasks")]
    public bool TaskUses { get; set; } = true;
}
