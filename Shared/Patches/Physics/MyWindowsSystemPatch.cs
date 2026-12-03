using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using HarmonyLib;
using Shared.Config;
using Shared.Plugin;
using Shared.Tools;
using VRage.Platform.Windows.Sys;

namespace Shared.Patches
{
    // Decides how many worker threads the Havok physics job pool gets.
    //
    // MyPhysics.LoadData sizes the pool from the platform's advice:
    //
    //     int? optimalHavokThreadCount = MyVRage.Platform.System.OptimalHavokThreadCount;
    //     m_threadPool = optimalHavokThreadCount.HasValue
    //         ? new HkJobThreadPool(optimalHavokThreadCount.Value)
    //         : new HkJobThreadPool();
    //
    // MyWindowsSystem answers a hard `=> null`, so the parameterless constructor runs and
    // Havok sizes the pool from the machine on its own terms. That property is the game's
    // own extension point for the answer and MyPhysics.LoadData is the only place it is
    // read, so a postfix on it is the whole fix.
    //
    // MINIMUM OF 2, NOT 1. A pool of one is not single threaded physics: the Havok worlds
    // are still created and initialized for multithreading, so one worker keeps every bit of
    // the job dispatch and waiting and has nothing to overlap it with.
    [HarmonyPatch(typeof(MyWindowsSystem))]
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    [SuppressMessage("ReSharper", "InconsistentNaming")]
    public static class MyWindowsSystemPatch
    {
        private static IPluginConfig Config => Common.Config;

        private static int threadCount;
        private static bool subscribed;

        public static void Configure()
        {
            var config = Config;
            if (config == null)
                return;

            if (!subscribed)
            {
                config.PropertyChanged += OnConfigChanged;
                subscribed = true;
            }

            if (!config.Enabled || config.HavokThreadCountMode == HavokThreadCountMode.Game)
            {
                threadCount = 0;
                return;
            }

            threadCount =
                config.HavokThreadCountMode == HavokThreadCountMode.Auto
                    ? HavokThreads.Auto
                    : Math.Max(
                        HavokThreads.Min,
                        Math.Min(HavokThreads.Max, config.HavokThreadCount)
                    );

            if (config.HavokThreadCount != threadCount)
                config.HavokThreadCount = threadCount;
        }

        private static void OnConfigChanged(object sender, PropertyChangedEventArgs e)
        {
            Configure();
        }

        [HarmonyPostfix]
        [HarmonyPatch(nameof(MyWindowsSystem.OptimalHavokThreadCount), MethodType.Getter)]
        [EnsureCode("fb445ec2")]
        private static void OptimalHavokThreadCountGetterPostfix(ref int? __result)
        {
            if (threadCount <= 0)
                return;

            __result = threadCount;

            Common.Logger.Debug(
                $"Havok physics thread count: {threadCount} ({Config.HavokThreadCountMode}); the pool may end up smaller, the shipped Havok build caps it"
            );
        }
    }
}