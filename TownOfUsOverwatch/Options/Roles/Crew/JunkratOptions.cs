using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TownOfUsOverwatch.Roles.Crew;

namespace TownOfUsOverwatch.Options.Roles.Crew;
public sealed class JunkratOptions : AbstractOptionGroup<JunkratRole>
{
    public override string GroupName => TouLocale.Get("TouRoleJunkrat", "Junkrat");

    [ModdedNumberOption("TouOptionJunkratTrapCooldown", 1f, 30f, 1f, MiraNumberSuffixes.Seconds)]
    public float TrapCooldown { get; set; } = 20f;

    [ModdedNumberOption("TouOptionJunkratMinAmountOfTimeInTrap", 0f, 15f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float MinAmountOfTimeInTrap { get; set; } = 5f;

    [ModdedNumberOption("TouOptionJunkratMaxNumberOfTraps", 1f, 15f, 1f, MiraNumberSuffixes.None, "0")]
    public float MaxTraps { get; set; } = 5f;

    [ModdedNumberOption("TouOptionJunkratTrapSize", 0.05f, 1f, 0.05f, MiraNumberSuffixes.Multiplier, "0.00")]
    public float TrapSize { get; set; } = 0.25f;

    [ModdedToggleOption("TouOptionJunkratTrapsRemovedAfterRound")]
    public bool TrapsRemoveOnNewRound { get; set; } = true;

    public ModdedToggleOption TaskUses { get; } = new("TouOptionJunkratGetUsesFromTasks", false)
    {
        Visible = () => !OptionGroupSingleton<JunkratOptions>.Instance.TrapsRemoveOnNewRound
    };

    [ModdedNumberOption("TouOptionJunkratMinimumNumberOfRoles", 1f, 15f)]
    public float MinAmountOfPlayersInTrap { get; set; } = 3f;
}