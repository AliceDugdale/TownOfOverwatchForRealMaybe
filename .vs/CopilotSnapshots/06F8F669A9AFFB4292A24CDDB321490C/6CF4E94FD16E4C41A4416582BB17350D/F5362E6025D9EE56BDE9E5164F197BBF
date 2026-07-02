using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Keybinds;
using MiraAPI.Utilities.Assets;
using Reactor.Utilities;
using System.Collections;
using TownOfUs.Modifiers;
using TownOfUsOverwatch.Options.Roles;
using TownOfUsOverwatch.Options.Roles.Crew;
using TownOfUsOverwatch.Roles.Crew;
using UnityEngine;

namespace TownOfUsOverwatch.Buttons.Crew.Baptiste;

public class BaptisteButton : CustomActionButton
{
    public override string Name => "Immortality";

    public override float Cooldown => OptionGroupSingleton<BaptisteOptions>.Instance.ImmortalityCooldown.Value;

    public override float EffectDuration => OptionGroupSingleton<BaptisteOptions>.Instance.ImmortalityDuration;  // Where is the original reference for this?
    public override int MaxUses => 3; // this is from Options.Roles.Crew.BaptisteOptions.cs, which is the settings changed in the lobby
    public override LoadableAsset<Sprite> Sprite => ExampleAssets.ImmortalityButton;
    public override Color TextOutlineColor => new Color32(0, 0, 0, 255); // Black outline for better visibility
    //public static bool IsZoom { get; private set; } 
    public override MiraKeybind? Keybind => MiraGlobalKeybinds.PrimaryAbility;

    public override bool Enabled(RoleBehaviour? role)
    {
        return role is BaptisteRole;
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
        Coroutines.Start(ImmortalityFieldCoroutine());
    }

    protected override void FixedUpdate(PlayerControl playerControl) // Changed to FixedUpdate to ensure buttons work properly
    {
        base.FixedUpdate(playerControl);



        if (!EffectActive) return;

        if (Input.GetKeyDown(KeyCode.Mouse0))   // Switched to GetKeyDown for better and more reliable input handling.
        {
            playerControl.NetTransform.RpcSnapTo(Camera.main.ScreenToWorldPoint(Input.mousePosition));
            ResetCooldownAndOrEffect();
        }
    }

    private static IEnumerator ImmortalityFieldCoroutine()
    {
        // Create a new GameObject to hold the circle visual
        GameObject circleVisual = new GameObject("ImmortalityFieldCircle");

        // Add a SpriteRenderer component to display the circle sprite
        SpriteRenderer spriteRenderer = circleVisual.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = ExampleAssets.BapField; // Your circle sprite asset

        // Position the circle at the target's current location
        circleVisual.transform.position = PlayerControl.LocalPlayer.transform.position;

        float currentEffectDuration = OptionGroupSingleton<BaptisteOptions>.Instance.ImmortalityDuration;

        while (currentEffectDuration > 0)
        {
            currentEffectDuration -= Time.deltaTime;

            // anyone that walks into the circle gets the immortality effect
            foreach (PlayerControl player in PlayerControl.AllPlayerControls)
            {
                float distance = Vector2.Distance(player.transform.position, circleVisual.transform.position);
                if (distance <= 2f)  // Assuming a radius of 2 units for the circle
                {
                    if (!player.HasModifier<InvulnerabilityModifier>())
                    {
                        player.RpcAddModifier<InvulnerabilityModifier>();
                    }
                }
                else if (distance > 2f && distance <= 2.25f)
                {
                    if (player.HasModifier<InvulnerabilityModifier>())
                    {
                        player.RpcRemoveModifier<InvulnerabilityModifier>();
                    }
                }
            }
            yield return null; // Wait for the next frame
        }

        Object.Destroy(circleVisual); // Deletes the lamp after the ability duration is over
    }
}

/* Sam's Cleanups:
    - Changed FixedUpdate to Update (better responsiveness for button clicking, this is good practise and ill make sure that the same is done on other files)
    - Changed Input.GetKey to Input.GetKeyDown for better input handling (prevents issues with holding down the button and ensures the effect only triggers once per click)
    - Got rid of some duplicate code
    - Added a working cooldown for the ability (afaik i dont know how the town of us works overall but this is better than before)
*/
// I have no idea how the duration shit works, cause there's no timer in the original one anywhere so i'm assuming most of it is backend,
// but i think that is a good idea when it's adding objects into the environment