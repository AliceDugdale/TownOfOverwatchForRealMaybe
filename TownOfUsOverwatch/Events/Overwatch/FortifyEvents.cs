using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Game;
using TownOfUs.Modifiers.Game.Crewmate;
using TownOfUs.Modifiers.Neutral;
using TownOfUs.Modules;
using TownOfUs.Roles;
using TownOfUs.Roles.Crewmate;
using TownOfUs.Utilities;

namespace TownOfUsOverwatch.Events.Overwatch;

public static class FortifyEvents
{

    [RegisterEvent]
    public static void CompleteTaskEvent(CompleteTaskEvent @event)
    {
        if (@event.Player.Data.Role is OrisaRole genRole &&
            OptionGroupSingleton<OrisaOptions>.Instance.TaskUses)
        {
            if (@event.Player.AmOwner)
            {
                var button = CustomButtonSingleton<OrisaButton>.Instance;
                ++button.UsesLeft;
                ++button.ExtraUses;
                button.SetUses(button.UsesLeft);
            }

            ++genRole.Fortifies;
        }
    }
}