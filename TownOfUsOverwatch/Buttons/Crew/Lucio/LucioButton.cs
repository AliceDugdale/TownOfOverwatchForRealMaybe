using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Keybinds;
using MiraAPI.Utilities.Assets;
using Reactor.Utilities;
using System.Collections;
using TownOfUs.Modifiers.Impostor;
using TownOfUs.Options.Roles.Impostor;
using TownOfUsOverwatch.Modifiers.Overwatch.Crew;
using TownOfUsOverwatch.Options.Roles;
using UnityEngine;

namespace MiraAPI.Example.Buttons.Crew.Lucio;

public class SoundBarrierButton : CustomActionButton
{
    public override string Name => "SoundBarrier";
    public override float Cooldown => OptionGroupSingleton<LucioOptions>.Instance.SoundBarrierCooldown.Value;
    public override float EffectDuration => OptionGroupSingleton<LucioOptions>.Instance.SoundBarrierDuration;  
    public override int MaxUses => OptionGroupSingleton<LucioOptions>.Instance.SoundBarrierMaxUses; // this is from Options.Roles.Crew.BaptisteOptions.cs, which is the settings changed in the lobby
    public override LoadableAsset<Sprite> Sprite => ExampleAssets.SoundBarrierButton;
    public override Color TextOutlineColor => new Color32(0, 0, 0, 255); // Black outline for better visibility
    //public static bool IsZoom { get; private set; } 
    public override MiraKeybind? Keybind => MiraGlobalKeybinds.PrimaryAbility;

    public override bool Enabled(RoleBehaviour? role)
    {
        return role is LucioRole;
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
        
        var flashRadius = OptionGroupSingleton<LucioOptions>.Instance.FlashRadius;
        var flashedPlayers =
            Helpers.GetClosestPlayers(PlayerControl.LocalPlayer, flashRadius * ShipStatus.Instance.MaxLightRadius);

        foreach (var player in flashedPlayers)
        {
            player.RpcAddModifier<SoundBarrierModifier>(PlayerControl.LocalPlayer);
        }
        
    }

    protected override void Update(PlayerControl playerControl) // Changed to FixedUpdate to ensure buttons work properly
    {
        base.FixedUpdate(playerControl);



        if (!EffectActive) return;

        if (Input.GetKeyDown(KeyCode.Mouse0))   // Switched to GetKeyDown for better and more reliable input handling.
        {
            playerControl.NetTransform.RpcSnapTo(Camera.main.ScreenToWorldPoint(Input.mousePosition));
            ResetCooldownAndOrEffect();
        }
    }
}

/* Sam's Cleanups:
    - Changed FixedUpdate to Update (better responsiveness for button clicking, this is good practise and ill make sure that the same is done on other files)
    - Changed Input.GetKey to Input.GetKeyDown for better input handling (prevents issues with holding down the button and ensures the effect only triggers once per click)
    - Got rid of some duplicate code
    - Added a working cooldown for the ability (afaik i dont know how the town of us works overall but this is better than before)
*/