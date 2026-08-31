using FishyClient.Core;
using FishyClient.Localization;
using MelonLoader;

[assembly: MelonInfo(typeof(FishyClient.FishyClientMod), FishyClient.BuildInfo.Name, FishyClient.BuildInfo.Version, FishyClient.BuildInfo.Author)]
[assembly: MelonGame("Dazed Games", "How to Fish")]

namespace FishyClient
{
    public sealed class FishyClientMod : MelonMod
    {
        private ModRuntime _runtime;

        public override void OnInitializeMelon()
        {
            _runtime = new ModRuntime(LoggerInstance);
            _runtime.Initialize();
            LoggerInstance.Msg(Strings.Get("mod.loaded"));
        }

        public override void OnUpdate()
        {
            _runtime.Tick();
        }

        public override void OnGUI()
        {
            _runtime.Draw();
        }

        public override void OnApplicationQuit()
        {
            _runtime.Shutdown();
        }
    }
}
