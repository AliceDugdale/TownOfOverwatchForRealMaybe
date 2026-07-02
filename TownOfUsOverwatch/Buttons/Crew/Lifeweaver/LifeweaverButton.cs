using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Keybinds;
using MiraAPI.Utilities.Assets;
using Reactor.Utilities;
using System.Collections;
using TownOfUs.Modifiers.Crewmate;
using TownOfUs.Options.Roles.Crewmate;
using TownOfUsOverwatch.Options.Roles;
using UnityEngine;

namespace MiraAPI.Example.Buttons.Crew.Lifeweaver;


public class LifeweaverButton : CustomActionButton
{
    public override string Name => "Grip";

    public override float Cooldown => OptionGroupSingleton<LifeweaverOptions>.Instance.GripCooldown.Value;
    public override int MaxUses => (int)OptionGroupSingleton<LifeweaverOptions>.Instance.MaxNumGrips;

    public override LoadableAsset<Sprite> Sprite => ExampleAssets.GripButton;
    public override Color TextOutlineColor => new Color32(221, 176, 152, 255); 
    public override MiraKeybind? Keybind => MiraGlobalKeybinds.PrimaryAbility;

    public override bool Enabled(RoleBehaviour? role)
    {
        return role is LifeweaverRole;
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
        Vector3 sourcePos = (Vector3)(PlayerControl.LocalPlayer.GetVelocity()); // get current player position
        Thread.Sleep(1000);
        PlayerControl victim = GetTarget();
        victim.MyPhisics.inputHandler.enabled = false; // disable input for the target player
        Vector3 targetPos = (Vector3)(victim.GetVelocity()); // get target player position

        Vector2 direction = (sourcePos - targetPos).normalized; 
        float distance = Vector3.Distance(sourcePos, targetPos);

        StartCoroutine(MoveVictimToSource(victim, targetPos, sourcePos, 1f));

        OverrideName(TouLocale.Get("TouRoleLifeweaverGripping", "Grippinging"));
    }

    // CLAUDE MAKE ME CODE
    private IEnumerator MoveVictimToSource(PlayerControl victim, Vector3 start, Vector3 end, float speed)
    {
        float elapsed = 0f;
        float totalDistance = Vector3.Distance(start, end);
        while (elapsed < totalDistance)
        {
            float step = Mathf.Min(Time.deltaTime * speed, totalDistance - elapsed);
            victim.transform.position = Vector3.MoveTowards(victim.transform.position, end, step);
            elapsed += step;
            yield return null;
        }
        victim.transform.position = end;
        victim.MyPhisics.inputHandler.enabled = true; // re-enable input after move
    }

    // CLAUDE STOP MAKING ME CODE

    public override void Cleanup()
    {
        base.Cleanup();
        if (GrippablePlayer != null)
        {
            GrippablePlayer.MyPhisics.inputHandler.enabled = true; // re-enable input for the target player
            GrippablePlayer = null;
        }
    }

    // CLAUDE MAKE ME CODE
    public override PlayerControl? GetTarget() // to call this, type: 
    {
        var allPlayers = PlayerControl.AllPlayerControls.ToArray()
            .Where(p => !p.Data.IsDead && p != PlayerControl.LocalPlayer)
            .OrderByDescending(p => Vector2.Distance(PlayerControl.LocalPlayer.transform.position, p.transform.position))
            .ToList();

        foreach (var player in allPlayers)
        {
            if (HasLineOfSight(PlayerControl.LocalPlayer, player))
            {
                GrippablePlayer = player;
                return GrippablePlayer;
            }
        }

        return null;
    }

    private bool HasLineOfSight(PlayerControl from, PlayerControl to)
    {
        Vector2 direction = to.transform.position - from.transform.position;
        RaycastHit2D hit = Physics2D.Raycast(from.transform.position, direction.normalized, direction.magnitude);

        return hit.collider == null || hit.collider.GetComponent<PlayerControl>() == to;
    }
    // CLAUDE STOP MAKING MAKE ME CODE

    public override void OnEffectEnd()
    {
        OverrideName(TouLocale.Get("TouRoleLifeweaverGrip", "Grip"));
        victim.MyPhisics.inputHandler.enabled = true; // disable input for the target player
    }
}