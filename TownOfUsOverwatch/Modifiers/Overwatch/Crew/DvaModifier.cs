using TownOfUsOverwatch.Roles.Crew;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TownOfUsOverwatch.Modifiers.Overwatch.Crew
{
    internal class DvaModifier
    {
        public override string ModifierName => "SuitedUp";
        public override bool HideOnUi => true;

        // Amnesiac shit i think idk
        public override bool Unique => false;
        public override void OnDeath(DeathReason reason)
        {
            ModifierComponent!.RemoveModifier(this);
        }
    }
}
