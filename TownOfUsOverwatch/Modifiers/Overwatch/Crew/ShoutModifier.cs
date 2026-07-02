using TownOfUsOverwatch.Options.Roles;
using TownOfUsOverwatch.Roles.Crew;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TownOfUs.Events.TouEvents;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Game.Universal;
using TownOfUs.Options.Modifiers.Universal;
using TownOfUs.Options.Roles.Impostor;
using TownOfUs.Utilities;
using TownOfUs.Utilities.Appearances;

namespace TownOfUsOverwatch.Modifiers.Overwatch.Crew
{
    internal class ShoutModifier
    {
        public override string ModifierName => "Commanding Shout";
        public override bool HideOnUi => true;

        // Amnesiac shit i think idk
        public override bool Unique => false;

        public override void OnActivate()
        {
            if (Player != null)
            {
                SpeedFactor = OptionGroupSingleton<QueenOptions>.Instance.ShoutSpeed;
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
