#define USE_HARMONY

using System;
using System.IO;
using System.Threading;
using System.Windows.Controls;
using HarmonyLib;
using Sandbox.Game;
using Shared.Config;
using Shared.Logging;
using Shared.Patches;
using Shared.Plugin;
using Torch;
using Torch.API;
using Torch.API.Managers;
using Torch.API.Plugins;
using Torch.API.Session;
using Torch.Session;
using TorchPlugin.Patches;
using TorchPlugin.Physics;
using VRage;
using VRage.Game;

namespace TorchPlugin
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public class Plugin : TorchPluginBase, IWpfPlugin, ICommonPlugin
    {
        public const string PluginName = "PerformanceImprovementsTorch";
        public static Plugin Instance { get; private set; }

        public long Tick { get; private set; }

        public IPluginLogger Log => Logger;
        private static readonly IPluginLogger Logger = new PluginLogger(PluginName);

        public IPluginConfig Config => config?.Data;
        private PersistentConfig<PluginConfig> config;
        private static readonly string ConfigFileName = $"{PluginName}.cfg";

        // ReSharper disable once UnusedMember.Global
        public UserControl GetControl() => control ?? (control = new ConfigView());
        private ConfigView control;

        private TorchSessionManager sessionManager;
        private readonly HavokAffinity affinity = new HavokAffinity(Logger);

        private bool initialized;
        private bool failed;
        private bool forcedSleepFailed;

        // ReSharper disable once UnusedMember.Local
        private readonly Commands commands = new Commands();

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        public override void Init(ITorchBase torch)
        {
            base.Init(torch);

#if DEBUG
            // Allow the debugger some time to connect once the plugin assembly is loaded
            Thread.Sleep(100);
#endif

            Instance = this;

            Log.Info("Init");

#if DEBUG
            Log.Debug($"OptimalHavokThreadCount = {MyVRage.Platform.System.OptimalHavokThreadCount ?? -1}");
#endif

            var configPath = Path.Combine(StoragePath, ConfigFileName);
            config = PersistentConfig<PluginConfig>.Load(Log, configPath);

            Common.SetPlugin(this, GetGameVersion(), StoragePath);

#if USE_HARMONY
            _ = typeof(VRage.Scripting.MyScriptCompiler);

            var harmony = new Harmony(Name);
            PatchHelpers.HarmonyPatchCategory(Log, harmony, PatchHelpers.EarlyCategory);

            if (!PatchHelpers.HarmonyPatchUncategorized(Log, harmony))
            {
                failed = true;
                return;
            }

            FactionTagPatch.InstallExistingDefinitions();

            if (!PatchHelpers.HarmonyPatchCategory(Log, harmony, PatchHelpers.LateCategory))
            {
                failed = true;
                return;
            }
#endif

            sessionManager = (TorchSessionManager)torch.Managers.GetManager(typeof(TorchSessionManager));
            sessionManager.SessionStateChanged += SessionStateChanged;

            initialized = true;
        }

        private static string GetGameVersion()
        {
            try
            {
                var version = MyFinalBuildConstants.APP_VERSION_STRING_DOTS?.ToString();
                if (!string.IsNullOrEmpty(version))
                {
                    var serverBuildNumber = MyPerGameSettings.BasicGameInfo.ServerBuildNumber.GetValueOrDefault();
                    return $"{version} b{serverBuildNumber}";
                }
            }
            catch
            {
                // MyFinalBuildConstants.APP_VERSION may not be initialized yet during Torch Plugin.Init
            }

            var gameVersionNumber = MyPerGameSettings.BasicGameInfo.GameVersion ?? 0;
            var fallback = VRage.Utils.MyBuildNumbers.ConvertBuildNumberFromIntToString(gameVersionNumber);
            var buildNumber = MyPerGameSettings.BasicGameInfo.ServerBuildNumber;
            return buildNumber.HasValue ? $"{fallback} b{buildNumber.Value}" : fallback;
        }

        private void SessionStateChanged(ITorchSession session, TorchSessionState newstate)
        {
            switch (newstate)
            {
                case TorchSessionState.Loading:
                    Log.Debug("Loading");
                    break;

                case TorchSessionState.Loaded:
                    Log.Debug("Loaded");
                    break;

                case TorchSessionState.Unloading:
                    Log.Debug("Unloading");
                    break;

                case TorchSessionState.Unloaded:
                    Log.Debug("Unloaded");
                    break;
            }
        }

        public override void Dispose()
        {
            affinity.Restore();

            if (initialized)
            {
                Log.Debug("Disposing");

                try
                {
                    ForcedSleepService.Stop();
                    PhysicsClusterSettings.Dispose();
                }
                catch (Exception ex)
                {
                    Log.Critical(ex, "Dispose cleanup failed");
                }

                if (sessionManager != null)
                {
                    sessionManager.SessionStateChanged -= SessionStateChanged;
                    sessionManager = null;
                }

                config?.Dispose();

                Log.Debug("Disposed");
            }

            Instance = null;

            base.Dispose();
        }

        public override void Update()
        {
            if (failed)
                return;

            try
            {
                CustomUpdate();
                Tick++;
            }
            catch (Exception e)
            {
                Log.Critical(e, "Update failed");
                failed = true;
            }
        }

        private void CustomUpdate()
        {
            if (Tick == 120)
                affinity.Apply(config?.Data);

            PatchHelpers.PatchUpdates();
            MyLcdSurfaceComponentPatch.Update();
            MyWheelPatch.Update();
            StuckGridsPatch.Update();
            StuckInVoxelPatch.Update();
            BuriedGridSweeper.Update();
            ConnectedShipsPatch.Update();

            if (Tick % 15 == 0 && !forcedSleepFailed)
            {
                try
                {
                    ForcedSleepService.Update(config?.Data);
                }
                catch (Exception e)
                {
                    forcedSleepFailed = true;
                    Log.Error(e, "Supported-grid sleep failed and is off until restart");
                    ForcedSleepService.Stop();
                }
            }
        }
    }
}



