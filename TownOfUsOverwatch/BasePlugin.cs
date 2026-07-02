using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using Epic.OnlineServices;
using HarmonyLib;
using Reactor;
using Reactor.Networking;
using Reactor.Networking.Attributes;

[BepInAutoPlugin("mira.example", "MiraExampleMod")]
[BepInProcess("Among Us.exe")]
[BepInDependency(ReactorPlugin.Id)]
//[BepInDependency(MiraApiPlugin.Id)]
[ReactorModFlags(ModFlags.RequireOnAllClients)]
public partial class ExamplePlugin : BasePlugin//, IMiraPlugin
{
    public Harmony Harmony { get; } = new(Id); // https://docs.reactor.gg/guides/bepinex_guide
    public string OptionsTitleText => "Mira API\nExample Mod";
    public ConfigFile GetConfigFile() => Config;
    public override void Load()
    {
        Harmony.PatchAll();
    }
} 
