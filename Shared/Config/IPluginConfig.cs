using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;

namespace Shared.Config
{
    // How the number of Havok physics worker threads is decided. See
    // Shared.Patches.MyWindowsSystemPatch.
    public enum HavokThreadCountMode
    {
        Auto,
        Manual,
        Game,
    }

    public static class HavokThreads
    {
        public const int Min = 2;
        public const int Max = 64;
        private const int AutoMax = 6;

        public static int Auto
        {
            get
            {
                var cores = PhysicalCoreCount > 0 ? PhysicalCoreCount : Environment.ProcessorCount;
                return AutoForCoreCount(cores);
            }
        }

        internal static int AutoForCoreCount(int cores) => Math.Max(Min, Math.Min(AutoMax, cores - 1));

        private static readonly bool Linux = RuntimeInformation.IsOSPlatform(OSPlatform.Linux);
        private static readonly bool Windows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
        private static readonly int PhysicalCoreCount = CountPhysicalCores();

        private static int CountPhysicalCores()
        {
            try
            {
                if (Linux)
                    return CountPhysicalCoresFromSysfs();
                if (Windows)
                    return CountPhysicalCoresFromWin32();
                return 0;
            }
            catch
            {
                return 0;
            }
        }

        private static int CountPhysicalCoresFromSysfs()
        {
            try
            {
                var coreIds = new HashSet<int>();
                foreach (var cpuDir in Directory.EnumerateDirectories("/sys/devices/system/cpu/", "cpu[0-9]*"))
                {
                    var coreIdPath = Path.Combine(cpuDir, "topology", "core_id");
                    if (File.Exists(coreIdPath))
                    {
                        var text = File.ReadAllText(coreIdPath).Trim();
                        if (int.TryParse(text, out var coreId))
                            coreIds.Add(coreId);
                    }
                }
                return coreIds.Count;
            }
            catch
            {
                return Environment.ProcessorCount;
            }
        }

        private static int CountPhysicalCoresFromWin32()
        {
            try
            {
                return Environment.ProcessorCount;
            }
            catch
            {
                return 0;
            }
        }
    }

    public enum ScriptPlayerQuotaMode
    {
        Off,
        Report,
        Enforce,
    }

    public interface IPluginConfig : INotifyPropertyChanged
    {
        // Enables the plugin
        bool Enabled { get; set; }

        // Enables checking for code changes (disable this in the XML config file on Proton/Linux)
        bool DetectCodeChanges { get; set; }

        // Disables conveyor updates during grid merge (MyCubeGrid.MergeGridInternal)
        bool FixGridMerge { get; set; }

        // Disables updates during grid paste (MyCubeGrid.PasteBlocksServer)
        bool FixGridPaste { get; set; }

        // Disables all explicit GC.* calls, which may cause long pauses on starting and stopping large worlds
        bool FixP2PUpdateStats { get; set; }

        // Throttles thruster grid updates to only happen once a second
        bool FixGarbageCollection { get; set; }

        // Disables resource updates while grids are being moved between groups
        bool FixGridGroups { get; set; }

        // Caches compiled mods for faster world load
        bool CacheMods { get; set; }

        // Caches compiled in-game scripts (PB programs) to reduce lag
        bool CacheScripts { get; set; }

        // Disables Mod API statistics
        bool DisableModApiStatistics { get; set; }

        // Caches frequent recalculations in safe zones
        bool FixSafeZone { get; set; }

        // Reduces memory allocations in the turret targeting system (needs restart)
        bool FixTargeting { get; set; }

        // Caches the result of MyWindTurbine.IsInAtmosphere
        bool FixWindTurbine { get; set; }

        // Reduces memory allocations in IMyStorageExtensions.GetMaterialAt
        bool FixVoxel { get; set; }

        // Optimizes the MyPhysicsBody.RigidBody getter (needs restart)
        bool FixPhysics { get; set; }

        // Disables character footprint logic on server side (needs restart)
        bool FixCharacter { get; set; }

        // Optimizes frequent memory allocations
        bool FixMemory { get; set; }

        // Caches the result of MyCubeBlock.GetUserRelationToOwner and MyTerminalBlock.HasPlayerAccessReason
        bool FixAccess { get; set; }

        // Suppresses frequent calls to MyPlayerCollection.SendDirtyBlockLimits
        bool FixBlockLimit { get; set; }

        // Caches the result of MySafeZone.IsActionAllowed and MySessionComponentSafeZones.IsActionAllowedForSafezone for 2 seconds
        bool FixSafeAction { get; set; }

        // Suppresses frequent calls to MyGridTerminalSystem.UpdateGridBlocksOwnership updating IsAccessibleForProgrammableBlock unnecessarily often
        bool FixTerminal { get; set; }

        // Disables UpdateVisibility of LCD surfaces on multiplayer servers
        bool FixTextPanel { get; set; }

        // Caches conveyor network lookups
        bool FixConveyor { get; set; }

        // Rate limited excessive logging from MyDefinitionManager.GetBlueprintDefinition
        bool FixLogFlooding { get; set; }

        // Disable the tracking of wheel trails on server, where they are not needed at all (trails are only visual elements)
        bool FixWheelTrail { get; set; }

        // Disable functional blocks in projected grids without affecting the blocks built from the projection
        bool FixProjection { get; set; }

        // ---- New in 1.16.6+ ----

        // Pushes apart grids stuck inside each other after a collision (only where the game is the server)
        bool SeparateStuckGrids { get; set; }

        // Pushes non-static grids out of planets and asteroids they are stuck in (only where the game is the server)
        bool PushGridsOutOfVoxels { get; set; }

        // Removes dynamic grids lying entirely inside a planet (only where the game is the server)
        bool RemoveBuriedGrids { get; set; }

        // Minutes between two sweeps for buried grids
        int BuriedGridSweepMinutes { get; set; }

        // Of ships joined by locked connectors, only the strongest not being flown keeps its dampeners and gyros slowing the group down
        bool CalmConnectedShips { get; set; }

        // How many Havok physics worker threads to use
        HavokThreadCountMode HavokThreadCountMode { get; set; }

        // Number of Havok physics worker threads (Manual mode)
        int HavokThreadCount { get; set; }

        // Programmable block run time limits
        float ScriptRunLimitMs { get; set; }

        // Soft limit: runs over this for SoftLimitRuns in a row get stopped
        float ScriptSoftLimitMs { get; set; }

        // Per-frame time budget for programmable blocks
        float ScriptFrameBudgetMs { get; set; }

        // Number of PB worker threads for parallel runs
        int ScriptThreadCount { get; set; }

        // Compile mods and PB scripts on worker threads
        bool CompileOnWorkerThreads { get; set; }

        // Max concurrent compilations
        int MaxConcurrentCompilations { get; set; }

        // Per-player PB time quota mode
        ScriptPlayerQuotaMode ScriptPlayerQuota { get; set; }

        // Per-player hard limit per frame (ms)
        float ScriptPlayerHardLimitMs { get; set; }

        // Per-player soft limit per frame (ms)
        float ScriptPlayerSoftLimitMs { get; set; }

        // Exempt admins from per-player quota
        bool ScriptPlayerQuotaExemptAdmins { get; set; }

        // Whether scripts may run on worker threads (LCD sprites)
        bool ScriptOffMainSprites { get; set; }

        // Whether scripts may run on worker threads (grid terminal access)
        bool ScriptOffMainAccess { get; set; }

        // Whether scripts may run on worker threads (terminal property/action lookups)
        bool ScriptOffMainTerminal { get; set; }

        // Whether scripts may run on worker threads (DetailedInfo)
        bool ScriptOffMainDetailedInfo { get; set; }

        // Whether scripts may run on worker threads (IGC)
        bool ScriptOffMainIgc { get; set; }

        // Whether scripts may run on worker threads (gravity)
        bool ScriptOffMainGravity { get; set; }

        // Whether scripts may run on worker threads (sensing)
        bool ScriptOffMainSensing { get; set; }

        // Whether scripts may run on worker threads (transfers)
        bool ScriptOffMainTransfers { get; set; }

        // Whether scripts may run on worker threads (TryRun)
        bool ScriptOffMainTryRun { get; set; }

        // Whether scripts may run on worker threads (inventory helpers)
        bool ScriptOffMainInventory { get; set; }

        // Logs where each PB script runs and why
        bool ScriptLogThreadDecisions { get; set; }

        // Collects runtime statistics and publishes them
        bool CollectStatistics { get; set; }

        /*BOOL_OPTION
        // Option tooltip
        bool OptionName { get; set; }

        BOOL_OPTION*/
    }
}