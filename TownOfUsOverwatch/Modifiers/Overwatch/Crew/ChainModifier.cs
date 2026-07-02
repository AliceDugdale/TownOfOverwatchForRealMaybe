using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TownOfUs.Events.TouEvents;
using TownOfUs.Extensions;
using TownOfUs.Modifiers;

namespace TownOfUsOverwatch.Modifiers.Overwatch.Crew
{
    internal class ChainModifier
    {
        public override string ModifierName => "Chain";
        public override bool HideOnUi => true;

        // Amnesiac shit i think idk
        public override bool Unique => false;

        public override float chainRadius = OptionGroupSingleton<MizukiOptions>.Instance.ChainRadius;

        

        public override void OnActivate()
        {
            base.OnActivate();
            Vector3 chainCenter = (Vector3)(PlayerControl.LocalPlayer.GetVelocity());
            var distance = Vector3.Distance(currentPos, chainCenter);
        }

        // CLAUDE ASSIST ME
        public override void Update(isActive boolean)
        {
            if (Player == null || !Player.CanMove) return;

            var currentPos = Player.GetTruePosition();

            if (distance <= chainRadius)
            {
                // Push player back out
                var direction = (currentPos - chainCenter).normalized;
                Player.NetTransform.SnapTo(chainCenter + direction * chainRadius);
            }                    
        }
        // I GOT THIS CLAUDE
            

        public override void OnDeactivate()
        {
            base.OnActivate();
        }

        public override void OnDeath(DeathReason reason)
        {
            ModifierComponent!.RemoveModifier(this);
        }
        public override void OnMeetingStart()
        {
            ModifierComponent?.RemoveModifier(this);
        }
    }
}
