using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using System.Linq;
using TownOfUs.Modifiers;
using UnityEngine;

namespace TownOfUsOverwatch.Roles.Crew;
public class DvaRole : CrewmateRole, ICustomRole
{
    public string RoleName => "D.va";
    public string RoleLongDescription => "Complete all tasks to retaliate when your killer strikes";
    public string RoleDescription => RoleLongDescription;
    public Color RoleColor => new Color32(255, 193, 245, 255);
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new CustomRoleConfiguration(this)
    {
        OptionsScreenshot = ExampleAssets.Banner,
        MaxRoleCount = 1,
    };

    private static void GetTaskCounts(PlayerControl player, out int completed, out int total)
    {
        completed = 0;
        total = 0;

        if (player == null || player.Data == null)
        {
            return;
        }

        if (player.myTasks != null && player.myTasks.Count > 0)
        {
            var tasks = player.myTasks.ToArray().Where(x => !PlayerTask.TaskIsEmergency(x) && !x.TryCast<ImportantTextTask>());
            foreach (var t in tasks)
            {
                total++;
                var taskInfo = player.Data.FindTaskById(t.Id);
                var isComplete = taskInfo != null ? taskInfo.Complete : t.IsComplete;
                if (isComplete)
                {
                    completed++;
                }
            }

            return;
        }

        foreach (var info in player.Data.Tasks)
        {
            total++;
            if (info.Complete)
            {
                completed++;
            }
        }


        if (total - completed <= 2)
        {
            PlayerControl.LocalPlayer.RpcAddModifier<DvaModifier>();
        }
    }

    private static void BeforeMurderEventHandler(BeforeMurderEvent @event, PlayerControl player, PlayerControl source)
    {
        var target = @event.Target;
        if (target.PlayerId == Player.PlayerId)
        {
            GetTaskCounts(target, out var completed, out var total);
            if (total > 0 && completed >= total)
            {
                PlayerControl.LocalPlayer.RpcCustomMurder(Target, MeetingCheck.OutsideMeeting);
                PlayerControl.LocalPlayer.RpcCustomMurder(PlayerControl.LocalPlayer, MeetingCheck.OutsideMeeting);
            }
            else
            {
                PlayerControl.LocalPlayer.RpcCustomMurder(Target, MeetingCheck.OutsideMeeting);
            }
        }
    }
    
}
