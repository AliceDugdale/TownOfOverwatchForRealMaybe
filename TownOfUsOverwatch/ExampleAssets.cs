using MiraAPI.Utilities.Assets;
using TownOfUs.Assets;

namespace TownOfUsOverwatch;

public static class ExampleAssets
{
    public static LoadableResourceAsset ExampleButton { get; } = new("MiraAPI.Example.Resources.ExampleButton.png");
    public static LoadableResourceAsset CallMeetingButton { get; } = new("MiraAPI.Example.Resources.CallMeeting.png");

    // Credit to EpicHorrors for the teleport button asset.
    public static LoadableResourceAsset TeleportButton { get; } = new("MiraAPI.Example.Resources.TeleportButton.png");
    public static LoadableResourceAsset Banner { get; } = new("MiraAPI.Example.Resources.FortniteBanner.jpeg");

    // Custom Assets
    public static LoadableResourceAsset ImmortalityButton { get; } = new("MiraAPI.Example.Resources.Assets.BapField.png");

    // Assets From Bundles
    public static LoadableAsset<Sprite> SheriffShootSprite { get; } =
    new LoadableBundleAsset<Sprite>("SheriffShootButton", TouAssets.MainBundle);
}
