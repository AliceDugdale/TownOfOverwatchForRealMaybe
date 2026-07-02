using TownOfUsOverwatch.Roles.Crew;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TownOfUs.Modifiers.Game;
using TownOfUs.Modules.Localization;
using TownOfUs.Utilities;

namespace TownOfUsOverwatch.Modifiers.Overwatch.Crew;

public class SpeedRingModifier(PlayerControl player) : UniversalGameModifier
{
    public float SpeedMultiplier { get; set; } = 1.5f;
    private float duration;
    public PlayerControl Juno { get; } = player;

    public override void OnActivate()
    {
        base.OnActivate();
        
        HalfDuration = duration / 2f;

    }

    public override void OnTimerComplete() 
    {
        base.OnTimerComplete();
        HasFinished = true;
        SpeedMultiplier = 1f;
    }

    public override void OnMeetingStart() 
    {
        if (Juno.HasDied())
        {
            ModifierComponent?.RemoveModifier(this);
            return;
        }

        if (Alerted)
        {
            if (TimerActive)
            {
                PauseTimer();
            }
            return;
        }

        Alerted = true;
        if (Duration <= 1f)
        {
            HasFinished = true;
        }

        if (!Player.AmOwner)
        {
            return;
        }

        var title = $"<color=#{color32(61, 69, 132, 255)}>{TouLocale.Get("TouRoleChefMessageTitle")}</color>";

        MiscUtils.AddFakeChat(Player.Data, title, TouLocale.Get("TouRoleChefCustomerMessage"), false, true);
    }
}