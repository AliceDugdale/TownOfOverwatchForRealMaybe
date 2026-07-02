using MiraAPI.Example.Options.Roles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TownOfUs.Assets;
using TownOfUs.Modifiers.Crewmate;
using TownOfUs.Modules.Cosmetics;
using TownOfUs.Modules.Localization;
using TownOfUs.Options.Roles.Crewmate;
using TownOfUs.Utilities;
using MiraAPI.Example.Modifiers.Overwatch.Crew;
using MiraAPI.Example.Options.Roles.Crew;

namespace MiraAPI.Example.Buttons.Crew.Kiriko
{
    internal class KirikoButton
    {
        public override string Name => "Speed Ring";
        public override float Cooldown => OptionGroupSingleton<KirikoOptions>.Instance.SuzuCooldown.Value;
        public override float EffectDuration => 0.1f;
        public override LoadableAsset<Sprite> Sprite => ExampleAssets.SuzuSprite; // here here
        public override Color TextOutlineColor => new Color32(221, 176, 152, 255);
        public override MiraKeybind? Keybind => MiraGlobalKeybinds.PrimaryAbility;

        public override PlayerControl? GetTarget()
        {
            return PlayerControl.LocalPlayer.GetClosestLivingPlayer(true, Distance);
        }

        public override void ClickHandler()
        {
            if (!CanClick())
            {
                return;
            }

            OnClick();
        }

        protected override void OnClick()
        {
            if (Target == null)
            {
                Error($"{Name}: Target is null");
                return;
            }

            if (Target.HasModifier<CleanseModifier>())
            {
                Target.RpcRemoveModifier<CleanseModifier>();
            }


            if (!Target.Data.IsDead && !MarkedTargets.Contains(Target))
            {
                Target.RpcAddModifier<CleanseModifier>(PlayerControl.LocalPlayer);
            }

            Coroutines.Start(CoMarkForCleanse(Target));

        }

        public List<PlayerControl> MarkedTargets = new();

        public IEnumerator CoMarkForCleanse(PlayerControl player)
        {
            MarkedTargets.Add(player);
            yield return new WaitForSeconds(1f);
            MarkedTargets.Remove(player);
        }
    }
}
