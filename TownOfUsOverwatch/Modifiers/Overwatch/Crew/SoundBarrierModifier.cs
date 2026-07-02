using TownOfUsOverwatch.Roles.Crew;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TownOfUs.Events.TouEvents;
using TownOfUs.Modifiers;

namespace TownOfUsOverwatch.Modifiers.Overwatch.Crew
{
    internal class SoundBarrierModifier
    {
        public override string ModifierName => "Sound Barrier";
        public override bool HideOnUi => true;

        // Amnesiac shit i think idk
        public override bool Unique => false;

        public override void OnActivate()
        {
            base.OnActivate();
            Player.HasModifier<InvulnerabilityModifier>(false, false, false);
        }

        public override void OnDeactivate()
        {
            base.OnActivate();
            Player.RemoveModifier<InvulnerabilityModifier>(false, false, false);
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
