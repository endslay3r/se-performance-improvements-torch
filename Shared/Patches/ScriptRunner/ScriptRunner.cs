// Adapted ScriptRunner for latest SE without IlInjectorPrepatch
// The per-thread counter is NOT applied (IlInjectorPrepatch not ran), but limits still fire
// using the game's shared counter. Limits are less effective but provide some protection.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using HarmonyLib;
using Sandbox;
using Sandbox.Game.Entities.Blocks;
using Sandbox.Game.Localization;
using Sandbox.ModAPI.Ingame;
using Shared.Config;
using Shared.Plugin;
using Shared.Tools;
using VRage;
using VRage.Library.Compiler;
using VRage.Scripting;

namespace Shared.Patches
{
    // Adapted: runs without IlInjectorPrepatch. Counter is shared (not per-thread).
    // Limits still apply but are less effective.
    [HarmonyPatch]
    [SuppressMessage("ReSharper", "InconsistentNaming")]
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    [SuppressMessage("ReSharper", "UnusedType.Global")]
    public static class ScriptRunner
    {
        private static IPluginConfig Config => Common.Config;

        public const int VanillaRunLimitMs = 3000;
        public const float MinLimitMs = 0.1f;
        public const int SoftLimitRuns = 3;

        // Always false: no IlInjectorPrepatch was run, so counter is shared
        public static readonly bool CounterPerThread = false;

        private static readonly MyLocalizationPackage Texts =
            typeof(MyTexts)
                .GetField("m_package", BindingFlags.NonPublic | BindingFlags.Static)
                ?.GetValue(null) as MyLocalizationPackage;

        [ThreadStatic]
        private static bool offMain;

        [ThreadStatic]
        private static long scriptTicks;

        private static float appliedLimitMs = VanillaRunLimitMs;

        private static readonly ConditionalWeakTable<MyProgrammableBlock, SlowRuns> SlowRunsOf =
            new ConditionalWeakTable<MyProgrammableBlock, SlowRuns>();

        private static int gen2Collections;

        static ScriptRunner()
        {
            Common.Logger.Debug("ScriptRunner: adapted version without IlInjectorPrepatch");
        }

        public static void Execute(MyProgrammableBlock pb, object argument, UpdateType updateSource, out string response)
        {
            response = string.Empty;
            offMain = true;
            try
            {
                pb.ExecuteCode(argument, updateSource, out response);
            }
            finally
            {
                offMain = false;
            }
        }

        private static void CheckLimits(MyProgrammableBlock __instance, ref MyProgrammableBlock.ScriptTerminationReason __result, ref string response)
        {
            if (Config.ScriptSoftLimitMs <= 0f) return;
            var slowRuns = SlowRunsOf.GetOrCreateValue(__instance);
            if (scriptTicks < 0) return;
            var limitMs = Math.Max(MinLimitMs, Config.ScriptSoftLimitMs);
            // Use game's frequency
            if (scriptTicks * 1000.0 <= limitMs * (double)Stopwatch.Frequency) { slowRuns.Count = 0; return; }
            if (++slowRuns.Count < SoftLimitRuns) return;
            slowRuns.Count = 0;
            Terminate(__instance, MyProgrammableBlock.ScriptTerminationReason.InstructionOverflow);
            var text = $"Script execution terminated, script ran longer than this server's {Ms(limitMs)} ms limit in {SoftLimitRuns} runs in a row.";
            response = string.IsNullOrEmpty(response) ? text : response + "\n" + text;
            __result = MyProgrammableBlock.ScriptTerminationReason.InstructionOverflow;
        }

        private static void Terminate(MyProgrammableBlock __instance, MyProgrammableBlock.ScriptTerminationReason reason)
        {
            __instance.m_terminationReason = reason;
            __instance.m_scriptComponent?.TerminateScript();
        }

        private static string Ms(float ms) => $"{(int)ms} ms";

        [HarmonyPatch]
        private static class SoftLimitPatch
        {
            private static bool Prepare() => true; // Always prepare (no IlInjector check)

            [HarmonyPrefix]
            [HarmonyPatch(typeof(MyProgrammableBlock), "ExecuteCode")]
            private static void ExecuteCodePrefix() => scriptTicks = -1;

            [HarmonyPrefix]
            [HarmonyPatch(typeof(MyProgrammableBlock), "RunSandboxedProgramActionCore")]
            private static void RunCorePrefix(out long __state) => __state = Stopwatch.GetTimestamp();

            [HarmonyFinalizer]
            [HarmonyPatch(typeof(MyProgrammableBlock), "RunSandboxedProgramActionCore")]
            private static void RunCoreFinalizer(long __state) => scriptTicks = Stopwatch.GetTimestamp() - __state;

            [HarmonyPostfix]
            [HarmonyPatch(typeof(MyProgrammableBlock), "ExecuteCode")]
            private static void ExecuteCodePostfix(MyProgrammableBlock __instance, ref MyProgrammableBlock.ScriptTerminationReason __result, ref string response)
            {
                if (__result != MyProgrammableBlock.ScriptTerminationReason.None || scriptTicks < 0) return;
                CheckLimits(__instance, ref __result, ref response);
            }
        }
    }
}
