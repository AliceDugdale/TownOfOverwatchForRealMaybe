using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using TownOfUsOverwatch.Buttons.Crew.Cassidy;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using TownOfUs.Modifiers.Game;
using TownOfUs.Modules;
using TownOfUs.Roles;
using TownOfUs.Roles.Crewmate;

namespace TownOfUsOverwatch.Events.Overwatch;

public static class SheriffEvents
{
    [RegisterEvent]
    public static void RoundStartHandler(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            CustomButtonSingleton<SheriffButton>.Instance.FailedShot = false;
        }
    }

    [RegisterEvent]
    public static void AfterMurderEventHandler(AfterMurderEvent @event)
    {
        var source = @event.Source;

        if (source.Data.Role is not CassidyRole)
        {
            return;
        }

        if (source.TryGetModifier<AllianceGameModifier>(out var allyMod2) && !allyMod2.GetsPunished) 
        {
            return;
        }

        var target = @event.Target;
        var options = OptionGroupSingleton<CassidyOptions>.Instance;

        if (GameHistory.PlayerStats.TryGetValue(source.PlayerId, out var stats))
        {
            if (target.IsImpostor() ||
                (target.IsCrewmate() && target.TryGetModifier<AllianceGameModifier>(out var allyMod) &&
                 !allyMod.GetsPunished) ||
                (target.Is(RoleAlignment.NeutralOutlier) && options.ShootNeutralOutlier.Value) ||
                (target.Is(RoleAlignment.NeutralEvil) && options.ShootNeutralEvil.Value) ||
                (target.Is(RoleAlignment.NeutralKilling) && options.ShootNeutralKiller.Value) ||
                (target.Is(RoleAlignment.NeutralBenign) && options.ShootNeutralBenign.Value))
            {
                stats.CorrectKills += 1;
            }
            else
            {
                stats.IncorrectKills += 1;
            }
        }
    }
}