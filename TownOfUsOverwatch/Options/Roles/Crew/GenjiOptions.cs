using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using TownOfUsOverwatch.Roles.Crew;

namespace TownOfUsOverwatch.Options.Roles;

public class GenjiOptions : AbstractOptionGroup<GenjiRole>
{
    public override string GroupName => "Deflect";


    [ModdedNumberOption("Defect Cooldown", 0f, 30f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float DefectCooldown { get; set; } = 10f;

    [ModdedNumberOption("Defect Duration", 2.5f, 15f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float DefectDuration { get; set; } = 5f;

    [ModdedNumberOption("Defect Uses", 1f, 10f, 1f, MiraNumberSuffixes.None)]
    public float DefectUses { get; set; } = 5f;

    [ModdedToggleOption("TouOptionFortifyGetMoreUsesFromCompletingTasks")]
    public bool TaskUses { get; set; } = true;
}
