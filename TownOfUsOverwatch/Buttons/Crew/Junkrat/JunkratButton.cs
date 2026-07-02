using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TownOfUs.Assets;
using TownOfUsOverwatch.Options.Roles.Crew;
using TownOfUsOverwatch.Roles.Crew;

namespace TownOfUsOverwatch.Buttons.Crew.Junkrat;

public sealed class JunkratButton : TownOfUsRoleButton<JunkratRole>
{
    public override string Name => TouLocale.GetParsed("TouRoleJunkratTrap", "Trap");
    public override BaseKeybind Keybind => Keybinds.SecondaryAction;
    public override Color TextOutlineColor => TownOfUsColors.Junkrat;
    public override float Cooldown => Math.Clamp(OptionGroupSingleton<JunkratOptions>.Instance.TrapCooldown + MapCooldown, 5f, 120f);
    public override int MaxUses => (int)OptionGroupSingleton<JunkratOptions>.Instance.MaxTraps;
    public override LoadableAsset<Sprite> Sprite => TouCrewAssets.TrapSprite;
    public int ExtraUses { get; set; }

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
        var role = PlayerControl.LocalPlayer.GetRole<JunkratRole>();

        if (role == null)
        {
            return;
        }

        var pos = PlayerControl.LocalPlayer.transform.position;
        pos.z += 0.001f;

        Trap.CreateTrap(role, pos);

        TouAudio.PlaySound(TouAudio.TrapperPlaceSound);
    }
}