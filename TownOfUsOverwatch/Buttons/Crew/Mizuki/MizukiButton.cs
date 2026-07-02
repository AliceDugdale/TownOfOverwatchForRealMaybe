using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Keybinds;
using MiraAPI.Utilities.Assets;
using Reactor.Utilities;
using System.Collections;
using TownOfUs.Assets;
using TownOfUs.Modifiers.Impostor;
using TownOfUs.Modifiers.Neutral;
using TownOfUs.Modules.Localization;
using TownOfUs.Options.Roles.Crewmate;
using TownOfUs.Options.Roles.Impostor;
using TownOfUs.Options.Roles.Neutral;
using TownOfUsOverwatch;
using TownOfUsOverwatch.Options.Roles;
using UnityEngine;

namespace MiraAPI.Example.Buttons.Crew.Mizuki;

public class ChainButton : CustomActionButton
{
    public override string Name => "Chain";
    public override float Cooldown => OptionGroupSingleton<MizukiOptions>.Instance.ChainCooldown.Value;
    public override float EffectDuration => OptionGroupSingleton<MizukiOptions>.Instance.ChainDuration;  
    public override int MaxUses => OptionGroupSingleton<MizukiOptions>.Instance.ChainMaxUses; // this is from Options.Roles.Crew.BaptisteOptions.cs, which is the settings changed in the lobby
    public override LoadableAsset<Sprite> Sprite => ExampleAssets.ChainButton;
    public override Color TextOutlineColor => new Color32(0, 0, 0, 255); // Black outline for better visibility
    //public static bool IsZoom { get; private set; } 
    public override MiraKeybind? Keybind => MiraGlobalKeybinds.PrimaryAbility;

    public override bool Enabled(RoleBehaviour? role)
    {
        return role is MizukiRole;
    }

    protected override void OnClick()
    {
        if (!EffectActive)
        {
            if (!OptionGroupSingleton<MizukiOptions>.Instance.MoveWithMenu)
            {
                PlayerControl.LocalPlayer.NetTransform.Halt();
            }

            var playerMenu = CustomPlayerMenu.Create(); // opens the phone to select target
            playerMenu.transform.FindChild("PhoneUI").GetChild(0).GetComponent<SpriteRenderer>().material =
                PlayerControl.LocalPlayer.cosmetics.currentBodySprite.BodySprite.material;
            playerMenu.transform.FindChild("PhoneUI").GetChild(1).GetComponent<SpriteRenderer>().material =
                PlayerControl.LocalPlayer.cosmetics.currentBodySprite.BodySprite.material;
            playerMenu.Begin(
                plr => (!plr.HasDied() ||
                        Object.FindObjectsOfType<DeadBody>().FirstOrDefault(x => x.ParentId == plr.PlayerId) ||
                        FakePlayer.FakePlayers.FirstOrDefault(x => x?.body?.name == $"Fake {plr.gameObject.name}")
                            ?.body) && !plr.AmOwner,
                plr =>
                {
                    playerMenu.ForceClose();

                    if (plr != null)
                    {
                        PlayerControl.LocalPlayer.RpcAddModifier<ChainModifier>(plr);
                    }
                });
            foreach (var panel in playerMenu.potentialVictims)
            {
                panel.PlayerIcon.cosmetics.SetPhantomRoleAlpha(1f);
                if (panel.NameText.text != PlayerControl.LocalPlayer.Data.PlayerName)
                {
                    panel.NameText.color = Color.white;
                }
            }
        }
        else
        {
            PlayerControl.LocalPlayer.RpcRemoveModifier<GChainModifier>();
            OverrideName(TouLocale.Get("MizukiChain", "Chain"));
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