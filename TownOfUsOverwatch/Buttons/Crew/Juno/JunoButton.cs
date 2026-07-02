using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Keybinds;
using MiraAPI.Utilities.Assets;
using Reactor.Utilities;
using System.Collections;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Crewmate;
using TownOfUsOverwatch.Modifiers.Overwatch.Crew;
using TownOfUsOverwatch.Options.Roles;
using UnityEngine;

namespace TownOfUsOverwatch.Buttons.Crew.Juno;

public class JunoButton : CustomActionButton
{
    public override string Name => "Speed Ring";

    public override float Cooldown => OptionGroupSingleton<JunoOptions>.Instance.SpeedRingCooldown.Value;

    public override float EffectDuration => OptionGroupSingleton<JunoOptions>.Instance.SpeedRingDuration;


    public override LoadableAsset<Sprite> Sprite => ExampleAssets.SpeedRingButton; // here here
    public override Color TextOutlineColor => new Color32(221, 176, 152, 255); 
    public override MiraKeybind? Keybind => MiraGlobalKeybinds.PrimaryAbility;

    public override bool Enabled(RoleBehaviour? role)
    {
        return role is JunoRole;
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
        Coroutines.Start(SpeedRingCoroutine());

        PlayerControl.LocalPlayer.RpcAddModifier<SpeedRingModifier>(); // fix here this
        OverrideName(TouLocale.Get("TouRoleJunoSpeeding", "Speeding"));
    }

    public override void OnEffectEnd()
    {
        OverrideName(TouLocale.Get("TouRoleJunoSpeed", "Speed"));
    }

    private static IEnumerator SpeedRingCoroutine()
    {
        // Create a new GameObject to hold the circle visual
        GameObject ringVisual = new GameObject("SpeedRingCircle");

        /// place the ring in front of the player
        ringVisual.transform.position = (Vector3)(PlayerControl.LocalPlayer.GetVelocity() * 2.5f);

        // uses the ring sprite and rotates it based on the player's velocity
        Vector2 velocity = PlayerControl.LocalPlayer.GetVelocity();
        SpriteRenderer spriteRenderer = circleVisual.AddComponent<SpriteRenderer>();

        float absX = Mathf.Abs(velocity.x);
        float absY = Mathf.Abs(velocity.y);

        if (absX > absY)
        {
            spriteRenderer.sprite = velocity.x > 0 ? ExampleAssets.East : ExampleAssets.West;
        }
        else if (absY > absX)
        {
            spriteRenderer.sprite = velocity.y > 0 ? ExampleAssets.North : ExampleAssets.South;
        }
        else if (velocity.x > 0 && velocity.y > 0)
        {
            spriteRenderer.sprite = ExampleAssets.NorthEast;
        }
        else if (velocity.x < 0 && velocity.y > 0)
        {
            spriteRenderer.sprite = ExampleAssets.NorthWest;
        }
        else if (velocity.x > 0 && velocity.y < 0)
        {
            spriteRenderer.sprite = ExampleAssets.SouthEast;
        }
        else
        {
            spriteRenderer.sprite = ExampleAssets.SouthWest;
        }



        // Wait for the effect duration
        yield return new WaitForSeconds(EffectDuration);

        // Destroy the circle visual when the effect ends
        Object.Destroy(ringVisual);

        while (EffectDuration > 0.1)
        {
            // anyone that walks into the circle gets the immortality effect
            foreach (PlayerControl player in PlayerControl.AllPlayerControls)
            {
                float distance = Vector2.Distance(player.transform.position, ringVisual.transform.position);
                if (distance < 0.1)  // Assuming a radius of 2 units for the circle
                {
                    Player.HasModifier<SpeedRingModifier>(player);
                    break;
                    // This is where you would implement the logic to make the player immortal
                    // For example, you could set a flag on the player or modify their health behavior
                }
            }
            yield return null; // Wait for the next frame
        }
    }
}