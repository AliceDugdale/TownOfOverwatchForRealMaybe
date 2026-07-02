using TownOfUsOverwatch.Roles.Crew;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TownOfUs.Events.TouEvents;

namespace TownOfUsOverwatch.Modifiers.Overwatch.Crew
{
    internal class DeflectModifier
    {
        public override string ModifierName => "Deflect";
        public override bool HideOnUi => true;

        // Amnesiac shit i think idk
        public override bool Unique => false;

        public override void OnActivate()
        {
            base.OnActivate();
            var touAbilityEvent = new TouAbilityEvent(AbilityType.GenjiDeflect, Player);
            MiraEventManager.InvokeEvent(touAbilityEvent);

        }

        public override void OnDeactivate()
        {
            base.OnActivate();

            // This gets applied after alerting isn't possible, incase vet is left with one use in a 1v1 scenario
            if (Player.Data.Role is GenjiRole gen)
            {
                gen.Deflects--;
            }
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
