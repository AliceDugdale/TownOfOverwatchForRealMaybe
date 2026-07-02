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

namespace TownOfUsOverwatch.Buttons.Crew.Queen;

public class ShoutButton : CustomActionButton
{
    public override string Name => "Commanding Shout";
    public override float Cooldown => OptionGroupSingleton<QueenOptions>.Instance.ShoutCooldown.Value;
    public override float EffectDuration => OptionGroupSingleton<QueenOptions>.Instance.ShoutDuration;  
    public override int MaxUses => OptionGroupSingleton<QueenOptions>.Instance.ShoutMaxUses; 
    public override LoadableAsset<Sprite> Sprite => ExampleAssets.ShoutButton;
    public override Color TextOutlineColor => new Color32(0, 0, 0, 255); // Black outline for better visibility
    //public static bool IsZoom { get; private set; } 
    public override MiraKeybind? Keybind => MiraGlobalKeybinds.PrimaryAbility;

    public override bool Enabled(RoleBehaviour? role)
    {
        return role is QueenRole;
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
        
        var flashRadius = OptionGroupSingleton<QueenOptions>.Instance.FlashRadius;
        var flashedPlayers =
            Helpers.GetClosestPlayers(PlayerControl.LocalPlayer, flashRadius * ShipStatus.Instance.MaxLightRadius);

        foreach (var player in flashedPlayers)
        {
            player.RpcAddModifier<ShoutModifier>(PlayerControl.LocalPlayer);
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