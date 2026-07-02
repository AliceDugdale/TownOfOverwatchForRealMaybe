using Cpp2IL.Core.Utils;
using HarmonyLib;
using MiraAPI.Events;
using MiraAPI.Events.Mira;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Player;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using TownOfUs.Modifiers;
using TownOfUsOverwatch.Roles.Crew;
namespace TownOfUsOverwatch.Events.Overwatch;

public static class DeflectEvents
{

    [RegisterEvent]
    public static void CompleteTaskEvent(CompleteTaskEvent @event)
    {
        if (@event.Player.Data.Role is GenjiRole genRole &&
            OptionGroupSingleton<GenjiOptions>.Instance.TaskUses)
        {
            if (@event.Player.AmOwner)
            {
                var button = CustomButtonSingleton<GenjiButton>.Instance;
                ++button.UsesLeft;
                ++button.ExtraUses;
                button.SetUses(button.UsesLeft);
            }

            ++genRole.Deflects;
        }
    }

    public static void MiraButtonClickEventHandler(MiraButtonClickEvent @event)
    {
        var button = @event.Button as CustomActionButton<PlayerControl>;
        var source = PlayerControl.LocalPlayer;
        var target = button?.Target;

        if (target == null || button == null || !button.CanClick())
        {
            return;
        }

        if(button is IKillButton)
        {
            CheckForDeflect(@event, source, target, button is IKillButton, true);
        }
        // For non-kill buttons, the Harmony patch below will handle deflect automatically
    }

    [HarmonyPatch(typeof(ModifierComponent), nameof(ModifierComponent.AddModifier))]
    public static class ModifierApplicationPatch
    {
        public static bool Prefix(PlayerControl target, BaseModifier modifier)
        {
            var source = PlayerControl.LocalPlayer;
            
            // If target has deflect, apply modifier to attacker instead
            if (target.HasModifier<DeflectModifier>())
            {
                source.RpcAddModifier(modifier);
                return false; // Prevent modifier from being applied to target
            }

            return true; // Allow normal modifier application
        }
    }

    public static void CheckForDeflect(MiraButtonClickEvent @event, PlayerControl source, PlayerControl target, bool isKillButton, bool isLocal = false)
    {
        if (MeetingHud.Instance || ExileController.Instance)
        {
            return;
        }

        var preventAttack = source.TryGetModifier<IndirectAttackerModifier>(out var indirectMod);

        if (target.HasModifier<DeflectModifier>() && (source != target) && isKillButton)
        {
            if (source.HasModifier<InvulnerabilityModifier>())
            {
                // stops pestilence from softlocking the game when attacking vet
                return;
            }

            if ((TutorialManager.InstanceExists || source.AmOwner) && !preventAttack)
            {
                target.RpcCustomMurder(source, MeetingCheck.OutsideMeeting);
            }
            MiscUtils.LogInfo(TownOfUsEventHandlers.LogLevel.Error, $"{target.Data.PlayerName} has a veteran alert, attacking {source.Data.PlayerName}!");
        }

        if (!isKillButton)
        {
            getRole(source); 
            source.RpcAddModifier<>(target.PlayerID);
        }
    }

    

    [RegisterEvent(1)]
    public static void BeforeMurderEventHandler(BeforeMurderEvent @event)
    {
        var source = @event.Source;
        var target = @event.Target;

        CheckForVeteranAlert(@event, source, target, true);
    }

    [RegisterEvent]
    public static void AfterMurderEventHandler(AfterMurderEvent @event)
    {
        var source = @event.Source;

        if (source.Data.Role is not GenjiRole)
        {
            return;
        }

        if (source.TryGetModifier<AllianceGameModifier>(out var allyMod) && !allyMod.GetsPunished)
        {
            return;
        }

        var target = @event.Target;

        if (GameHistory.PlayerStats.TryGetValue(source.PlayerId, out var stats))
        {
            if (!target.IsCrewmate() ||
                (target.TryGetModifier<AllianceGameModifier>(out var allyMod2) && !allyMod2.GetsPunished))
            {
                stats.CorrectKills += 1;
            }
            else if (source != target)
            {
                stats.IncorrectKills += 1;
            }
        }
    }
}