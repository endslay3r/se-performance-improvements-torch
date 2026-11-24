using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Sandbox.Game.GameSystems;
using Shared.Config;
using Shared.Logging;
using Shared.Plugin;

namespace Shared.Patches.Airtightness
{
    public class MyOxygenProportionPatch
    {
        // Cache per grid (grid ID -> cached oxygen proportion)
        private static Dictionary<long, float> proportionCache = new();

        // Optional helper - only applies patch when FixAirtightness option is on
        private static readonly OptionalPatch Optional = new OptionalPatch(
            typeof(MyOxygenProportionPatch),
            () => Config.FixAirtightness
        );

        private static readonly IPluginLogger Logger => Common.Plugin.Log;

        // Assemblers reachable from one assembler, in the game's own filtering
        private sealed class Candidates
        {
            // Cache list of candidate blocks for oxygen proportion
        }

        // Cached oxygen proportion per grid
        private static float GetCachedProportion(long gridId)
        {
            if (proportionCache.TryGetValue(gridId, out var cached))
                return cached;

            // Calculate fresh proportion (original game logic)
            float proportion = CalculateOriginalProportion(gridId);
            proportionCache[gridId] = proportion;
            return proportion;
        }

        private static float CalculateOriginalProportion(long gridId)
        {
            // Would call original game logic here
            // For now, return 0.21f (default atmosphere proportion)
            return 0.21f;
        }

        // Called from plugin update to refresh caches
        public static void UpdateCaches()
        {
            Optional.Update();
        }
    }

    // Harmony patch for MyOxygenProportion
    [HarmonyPatch(typeof(MyOxygenProportion))]
    public static class MyOxygenProportionPatchHarmony
    {
        // Prepare only applies patch when option is on
        public static bool Prepare() => MyOxygenProportionPatch.Optional.Prepare();

        // Postfix to cache the proportion result
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [HarmonyPostfix]
        private static void Postfix(ref float __result, MyCubeGrid grid)
        {
            if (Optional.Optional.active)
            {
                long gridId = grid?.EntityId ?? 0;
                if (gridId != 0)
                {
                    // Cache the proportion for this grid
                    proportionCache[gridId] = __result;
                }
            }
        }
    }
}
