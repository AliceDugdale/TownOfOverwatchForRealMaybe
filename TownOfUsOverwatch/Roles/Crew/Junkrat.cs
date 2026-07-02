using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;

public class JunkratRole : CrewmateRole, ICustomRole
{
    public string RoleName => "Junkrat";
    public string RoleLongDescription => "Place a trap and to reveal roles which have passed over it";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(111, 96, 27, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };

    public void Report()
    {
        // Error($"JunkratRole.Report");
        if (!Player.AmOwner)
        {
            return;
        }

        var minAmountOfPlayersInTrap = OptionGroupSingleton<JunkratOptions>.Instance.MinAmountOfPlayersInTrap;
        var msg = TouLocale.GetParsed("TouRoleJunkratNoPlayers");

        if (JunkratPlayers.Count < minAmountOfPlayersInTrap)
        {
            msg = TouLocale.GetParsed("TouRoleJunkratNotEnoughPLayers");
        }
        else if (JunkratPlayers.Count != 0)
        {
            var message = new StringBuilder($"{TouLocale.GetParsed("TouRoleJunkratRolesCaught")}\n");

            JunkratPlayers.Shuffle();

            foreach (var role in TrappedPlayers)
            {
                message.Append(TownOfUsPlugin.Culture, $"{MiscUtils.GetHyperlinkText(role)}, ");
            }

            message = message.Remove(message.Length - 2, 2);

            var finalMessage = message.ToString();

            if (string.IsNullOrWhiteSpace(finalMessage))
            {
                return;
            }

            msg = finalMessage;
        }

        var title = $"<color=#{TownOfUsColors.Junkrat.ToHtmlStringRGBA()}>{TouLocale.Get("TouRoleJunkratMessageTitle")}</color>";
        MiscUtils.AddFakeChat(Player.Data, title, msg, false, true);
        TrappedPlayers.Clear();
    }
}
