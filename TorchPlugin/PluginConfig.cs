using System;
using Shared.Config;
using Torch;
using Torch.Views;

namespace TorchPlugin
{
    [Serializable]
    public class PluginConfig : ViewModel, IPluginConfig
    {
        private bool enabled = true;
        private bool detectCodeChanges = true;
        private bool fixMerge = true;
        private bool fixPast = true;
        private bool fixUpdateStat = true;
        private bool fixGarbageCollection = true;
        private bool fixGridGroups = true;
        private bool cacheMods = true;
        private bool cacheScripts = true;
        private bool disableModApiStatistics = true;
        private bool fixSafeZone = true;
        private bool fixTargeting = true;
        private bool fixWindTurbine = true;
        private bool fixVoxel = true;
        private bool fixPhysics = true;
        private bool fixCharacter = true;
        private bool fixMemory = true;
        private bool fixAccess = false;
        private bool fixBlockLimit = true;
        private bool fixSafeAction = true;
        private bool fixTerminal = false;
        private bool fixTextPanel = false;
        private bool fixConveyor = false;
        private bool fixLogFlooding = false;
        private bool fixWheelTrail = false;
        private bool fixProjection = false;
        //BOOL_OPTION private bool optionName = false;

        // ---- New in 1.16.6+ ----
        private bool separateStuckGrids = false;
        private bool pushGridsOutOfVoxels = false;
        private bool removeBuriedGrids = false;
        private int buriedGridSweepMinutes = 5;
        private bool calmConnectedShips = false;
        private HavokThreadCountMode havokThreadCountMode = HavokThreadCountMode.Game;
        private int havokThreadCount = HavokThreads.Auto;
        private float scriptRunLimitMs = 3000f;
        private float scriptSoftLimitMs = 10f;
        private float scriptFrameBudgetMs = 10f;
        private int scriptThreadCount = 1;
        private bool compileOnWorkerThreads = true;
        private int maxConcurrentCompilations = 2;
        private ScriptPlayerQuotaMode scriptPlayerQuota = ScriptPlayerQuotaMode.Off;
        private float scriptPlayerHardLimitMs = 10f;
        private float scriptPlayerSoftLimitMs = 10f;
        private bool scriptPlayerQuotaExemptAdmins = false;
        private bool scriptOffMainSprites = false;
        private bool scriptOffMainAccess = false;
        private bool scriptOffMainTerminal = false;
        private bool scriptOffMainDetailedInfo = false;
        private bool scriptOffMainIgc = false;
        private bool scriptOffMainGravity = false;
        private bool scriptOffMainSensing = false;
        private bool scriptOffMainTransfers = false;
        private bool scriptOffMainTryRun = false;
        private bool scriptOffMainInventory = false;
        private bool scriptLogThreadDecisions = false;
        private bool collectStatistics = true;

        [Display(Order = 1, GroupName = "General", Name = "Enable plugin", Description = "Enable the plugin (all fixes)")]
        public bool Enabled
        {
            get => enabled;
            set => SetValue(ref enabled, value);
        }

        [Display(Order = 2, GroupName = "General", Name = "Detect code changes", Description = "Disable the plugin if any changes to the game code are detected before patching")]
        public bool DetectCodeChanges
        {
            get => detectCodeChanges;
            set => SetValue(ref detectCodeChanges, value);
        }

        [Display(Order = 3, GroupName = "Fixes", Name = "Grid merge", Description = "Disable conveyor updates during grid merge (MyCubeGrid.MergeGridInternal)")]
        public bool FixGridMerge
        {
            get => fixMerge;
            set => SetValue(ref fixMerge, value);
        }

        [Display(Order = 4, GroupName = "Fixes", Name = "Grid paste", Description = "Disable updates during grid paste (MyCubeGrid.PasteBlocksServer)")]
        public bool FixGridPaste
        {
            get => fixPast;
            set => SetValue(ref fixPast, value);
        }

        [Display(Order = 5, GroupName = "Fixes", Name = "P2P stats update", Description = "Eliminate 98% of EOS P2P network statistics updates (VRage.EOS.MyP2PQoSAdapter.UpdateStats)")]
        public bool FixP2PUpdateStats
        {
            get => fixUpdateStat;
            set => SetValue(ref fixUpdateStat, value);
        }

        [Display(Order = 6, GroupName = "Fixes", Name = "Fix garbage collection", Description = "Eliminate long pauses on starting and stopping large worlds by disabling selected GC.Collect calls")]
        public bool FixGarbageCollection
        {
            get => fixGarbageCollection;
            set => SetValue(ref fixGarbageCollection, value);
        }

        // Disabled due to inability to patch generics (methods of MyGroups)
        [Display(Order = 7, GroupName = "Fixes", Name = "Fix grid groups", Description = "Disable resource updates while grids are being moved between groups", Enabled = false)]
        public bool FixGridGroups
        {
            get => fixGridGroups;
            set => SetValue(ref fixGridGroups, value);
        }

        [Display(Order = 8, GroupName = "Fixes", Name = "Cache compiled mods", Description = "Caches compiled mods for faster world load")]
        public bool CacheMods
        {
            get => cacheMods;
            set => SetValue(ref cacheMods, value);
        }

        [Display(Order = 9, GroupName = "Fixes", Name = "Cache compiled scripts", Description = "Caches compiled in-game scripts (PB programs) to reduce lag")]
        public bool CacheScripts
        {
            get => cacheScripts;
            set => SetValue(ref cacheScripts, value);
        }

        [Display(Order = 10, GroupName = "Fixes", Name = "Disable Mod API statistics", Description = "Disable the collection of Mod API call statistics to eliminate the overhead")]
        public bool DisableModApiStatistics
        {
            get => disableModApiStatistics;
            set => SetValue(ref disableModApiStatistics, value);
        }

        [Display(Order = 11, GroupName = "Fixes", Name = "Lower safe zone CPU load", Description = "Caches frequent recalculations in safe zones")]
        public bool FixSafeZone
        {
            get => fixSafeZone;
            set => SetValue(ref fixSafeZone, value);
        }

        [Display(Order = 12, Visible = false, GroupName = "Fixes", Name = "Fix allocations in targeting (needs restart)", Description = "Reduces memory allocations in the turret targeting system (needs restart)")]
        public bool FixTargeting
        {
            get => fixTargeting;
            set => SetValue(ref fixTargeting, value);
        }

        [Display(Order = 13, GroupName = "Fixes", Name = "Fix wind turbine performance", Description = "Caches the result of MyWindTurbine.IsInAtmosphere")]
        public bool FixWindTurbine
        {
            get => fixWindTurbine;
            set => SetValue(ref fixWindTurbine, value);
        }

        [Display(Order = 14, GroupName = "Fixes", Name = "Fix voxel performance", Description = "Reduces memory allocations in IMyStorageExtensions.GetMaterialAt")]
        public bool FixVoxel
        {
            get => fixVoxel;
            set => SetValue(ref fixVoxel, value);
        }

        [Display(Order = 15, GroupName = "Fixes", Name = "Fix physics performance (needs restart)", Description = "Optimizes the MyPhysicsBody.RigidBody getter (needs restart)")]
        public bool FixPhysics
        {
            get => fixPhysics;
            set => SetValue(ref fixPhysics, value);
        }

        [Display(Order = 17, GroupName = "Fixes", Name = "Fix character performance (needs restart)", Description = "Disables character footprint logic on server side (needs restart)")]
        public bool FixCharacter
        {
            get => fixCharacter;
            set => SetValue(ref fixCharacter, value);
        }

        [Display(Order = 18, Visible = false, GroupName = "Fixes", Name = "Fix frequent memory allocations", Description = "Optimizes frequent memory allocations")]
        public bool FixMemory
        {
            get => fixMemory;
            set => SetValue(ref fixMemory, value);
        }

        [Display(Order = 19, GroupName = "Fixes", Name = "Less frequent update of block access rights", Description = "Caches the result of MyCubeBlock.GetUserRelationToOwner and MyTerminalBlock.HasPlayerAccessReason")]
        public bool FixAccess
        {
            get => fixAccess;
            set => SetValue(ref fixAccess, value);
        }

        [Display(Order = 21, GroupName = "Fixes", Name = "Less frequent sync of block counts for limit checking", Description = "Suppresses frequent calls to MyPlayerCollection.SendDirtyBlockLimits")]
        public bool FixBlockLimit
        {
            get => fixBlockLimit;
            set => SetValue(ref fixBlockLimit, value);
        }

        [Display(Order = 22, GroupName = "Fixes", Name = "Cache actions allowed by the safe zone", Description = "Caches the result of MySafeZone.IsActionAllowed and MySessionComponentSafeZones.IsActionAllowedForSafezone for 2 seconds")]
        public bool FixSafeAction
        {
            get => fixSafeAction;
            set => SetValue(ref fixSafeAction, value);
        }

        [Display(Order = 23, GroupName = "Fixes", Name = "Less frequent update of PB access to blocks", Description = "Suppresses frequent calls to MyGridTerminalSystem.UpdateGridBlocksOwnership updating IsAccessibleForProgrammableBlock unnecessarily often")]
        public bool FixTerminal
        {
            get => fixTerminal;
            set => SetValue(ref fixTerminal, value);
        }

        [Display(Order = 24, GroupName = "Fixes", Name = "Text panel performance fixes", Description = "Disables UpdateVisibility of LCD surfaces on multiplayer servers (disable this if LCDs flicker on clients)")]
        public bool FixTextPanel
        {
            get => fixTextPanel;
            set => SetValue(ref fixTextPanel, value);
        }

        [Display(Order = 25, GroupName = "Fixes", Name = "Conveyor network performance fixes", Description = "Caches conveyor network lookups")]
        public bool FixConveyor
        {
            get => fixConveyor;
            set => SetValue(ref fixConveyor, value);
        }

        [Display(Order = 26, GroupName = "Fixes", Name = "Rate limit logs with flooding potential", Description = "Rate limited excessive logging from MyDefinitionManager.GetBlueprintDefinition")]
        public bool FixLogFlooding
        {
            get => fixLogFlooding;
            set => SetValue(ref fixLogFlooding, value);
        }

        [Display(Order = 27, GroupName = "Fixes", Name = "Disable tracking of wheel trails on server", Description = "Disable the tracking of wheel trails on server, where they are not needed at all (trails are only visual elements)")]
        public bool FixWheelTrail
        {
            get => fixWheelTrail;
            set => SetValue(ref fixWheelTrail, value);
        }

        [Display(Order = 28, GroupName = "Fixes", Name = "Disable functional blocks in projected grids (does not affect welding)", Description = "Disable functional blocks in projected grids without affecting the blocks built from the projection")]
        public bool FixProjection
        {
            get => fixProjection;
            set => SetValue(ref fixProjection, value);
        }

        /*BOOL_OPTION
        [Display(Order = 29, GroupName = "Fixes", Name = "Option label", Description = "Option tooltip")]
        public bool OptionName
        {
            get => optionName;
            set => SetValue(ref optionName, value);
        }

        BOOL_OPTION*/

        [Display(Order = 29, GroupName = "Fixes", Name = "Separate stuck grids", Description = "Pushes apart grids stuck inside each other after a collision (server only)")]
        public bool SeparateStuckGrids
        {
            get => separateStuckGrids;
            set => SetValue(ref separateStuckGrids, value);
        }

        [Display(Order = 30, GroupName = "Fixes", Name = "Push grids out of voxels", Description = "Pushes non-static grids out of planets and asteroids they are stuck in (server only)")]
        public bool PushGridsOutOfVoxels
        {
            get => pushGridsOutOfVoxels;
            set => SetValue(ref pushGridsOutOfVoxels, value);
        }

        [Display(Order = 31, GroupName = "Fixes", Name = "Remove buried grids", Description = "Removes dynamic grids lying entirely inside a planet (server only)")]
        public bool RemoveBuriedGrids
        {
            get => removeBuriedGrids;
            set => SetValue(ref removeBuriedGrids, value);
        }

        [Display(Order = 32, GroupName = "Fixes", Name = "Buried grid sweep minutes", Description = "Minutes between two sweeps for buried grids")]
        public int BuriedGridSweepMinutes
        {
            get => buriedGridSweepMinutes;
            set => SetValue(ref buriedGridSweepMinutes, value);
        }

        [Display(Order = 33, GroupName = "Fixes", Name = "Calm connected ships", Description = "Of ships joined by locked connectors, only the strongest not being flown keeps its dampeners and gyros slowing the group down (server only)")]
        public bool CalmConnectedShips
        {
            get => calmConnectedShips;
            set => SetValue(ref calmConnectedShips, value);
        }

        [Display(Order = 34, GroupName = "Fixes", Name = "Havok thread count mode", Description = "How many Havok physics worker threads to use")]
        public HavokThreadCountMode HavokThreadCountMode
        {
            get => havokThreadCountMode;
            set => SetValue(ref havokThreadCountMode, value);
        }

        [Display(Order = 35, GroupName = "Fixes", Name = "Havok thread count", Description = "Number of Havok physics worker threads (Manual mode)")]
        public int HavokThreadCount
        {
            get => havokThreadCount;
            set => SetValue(ref havokThreadCount, value);
        }

        [Display(Order = 36, GroupName = "Fixes", Name = "PB run limit (ms)", Description = "Maximum time a single programmable block script run may take")]
        public float ScriptRunLimitMs
        {
            get => scriptRunLimitMs;
            set => SetValue(ref scriptRunLimitMs, value);
        }

        [Display(Order = 37, GroupName = "Fixes", Name = "PB soft limit (ms)", Description = "Soft limit: runs over this for 3 runs in a row get stopped")]
        public float ScriptSoftLimitMs
        {
            get => scriptSoftLimitMs;
            set => SetValue(ref scriptSoftLimitMs, value);
        }

        [Display(Order = 38, GroupName = "Fixes", Name = "PB frame budget (ms)", Description = "Per-frame time budget for programmable blocks")]
        public float ScriptFrameBudgetMs
        {
            get => scriptFrameBudgetMs;
            set => SetValue(ref scriptFrameBudgetMs, value);
        }

        [Display(Order = 39, GroupName = "Fixes", Name = "PB thread count", Description = "Number of PB worker threads for parallel runs")]
        public int ScriptThreadCount
        {
            get => scriptThreadCount;
            set => SetValue(ref scriptThreadCount, value);
        }

        [Display(Order = 40, GroupName = "Fixes", Name = "Compile on worker threads", Description = "Compile mods and PB scripts on worker threads")]
        public bool CompileOnWorkerThreads
        {
            get => compileOnWorkerThreads;
            set => SetValue(ref compileOnWorkerThreads, value);
        }

        [Display(Order = 41, GroupName = "Fixes", Name = "Max concurrent compilations", Description = "Maximum number of concurrent compilations")]
        public int MaxConcurrentCompilations
        {
            get => maxConcurrentCompilations;
            set => SetValue(ref maxConcurrentCompilations, value);
        }

        [Display(Order = 42, GroupName = "Fixes", Name = "PB player quota", Description = "Per-player programmable block time quota mode")]
        public ScriptPlayerQuotaMode ScriptPlayerQuota
        {
            get => scriptPlayerQuota;
            set => SetValue(ref scriptPlayerQuota, value);
        }

        [Display(Order = 43, GroupName = "Fixes", Name = "PB player hard limit (ms)", Description = "Per-player hard limit per frame (ms)")]
        public float ScriptPlayerHardLimitMs
        {
            get => scriptPlayerHardLimitMs;
            set => SetValue(ref scriptPlayerHardLimitMs, value);
        }

        [Display(Order = 44, GroupName = "Fixes", Name = "PB player soft limit (ms)", Description = "Per-player soft limit per frame (ms)")]
        public float ScriptPlayerSoftLimitMs
        {
            get => scriptPlayerSoftLimitMs;
            set => SetValue(ref scriptPlayerSoftLimitMs, value);
        }

        [Display(Order = 45, GroupName = "Fixes", Name = "PB quota exempt admins", Description = "Exempt admins from per-player quota")]
        public bool ScriptPlayerQuotaExemptAdmins
        {
            get => scriptPlayerQuotaExemptAdmins;
            set => SetValue(ref scriptPlayerQuotaExemptAdmins, value);
        }

        [Display(Order = 46, GroupName = "Fixes", Name = "PB off main: sprites", Description = "Scripts reading LCD sprites may run on a worker thread")]
        public bool ScriptOffMainSprites
        {
            get => scriptOffMainSprites;
            set => SetValue(ref scriptOffMainSprites, value);
        }

        [Display(Order = 47, GroupName = "Fixes", Name = "PB off main: access", Description = "Scripts reading grid terminal access may run on a worker thread")]
        public bool ScriptOffMainAccess
        {
            get => scriptOffMainAccess;
            set => SetValue(ref scriptOffMainAccess, value);
        }

        [Display(Order = 48, GroupName = "Fixes", Name = "PB off main: terminal", Description = "Scripts reading terminal property/action lookups may run on a worker thread")]
        public bool ScriptOffMainTerminal
        {
            get => scriptOffMainTerminal;
            set => SetValue(ref scriptOffMainTerminal, value);
        }

        [Display(Order = 49, GroupName = "Fixes", Name = "PB off main: detailed info", Description = "Scripts reading DetailedInfo of blocks may run on a worker thread")]
        public bool ScriptOffMainDetailedInfo
        {
            get => scriptOffMainDetailedInfo;
            set => SetValue(ref scriptOffMainDetailedInfo, value);
        }

        [Display(Order = 50, GroupName = "Fixes", Name = "PB off main: IGC", Description = "Scripts using IGC may run on a worker thread")]
        public bool ScriptOffMainIgc
        {
            get => scriptOffMainIgc;
            set => SetValue(ref scriptOffMainIgc, value);
        }

        [Display(Order = 51, GroupName = "Fixes", Name = "PB off main: gravity", Description = "Scripts reading gravity may run on a worker thread")]
        public bool ScriptOffMainGravity
        {
            get => scriptOffMainGravity;
            set => SetValue(ref scriptOffMainGravity, value);
        }

        [Display(Order = 52, GroupName = "Fixes", Name = "PB off main: sensing", Description = "Scripts reading turret/sensor targets may run on a worker thread (higher risk)")]
        public bool ScriptOffMainSensing
        {
            get => scriptOffMainSensing;
            set => SetValue(ref scriptOffMainSensing, value);
        }

        [Display(Order = 53, GroupName = "Fixes", Name = "PB off main: transfers", Description = "Scripts moving items between inventories may run on a worker thread (higher risk)")]
        public bool ScriptOffMainTransfers
        {
            get => scriptOffMainTransfers;
            set => SetValue(ref scriptOffMainTransfers, value);
        }

        [Display(Order = 54, GroupName = "Fixes", Name = "PB off main: TryRun", Description = "Scripts running other programmable blocks may run on a worker thread")]
        public bool ScriptOffMainTryRun
        {
            get => scriptOffMainTryRun;
            set => SetValue(ref scriptOffMainTryRun, value);
        }

        [Display(Order = 55, GroupName = "Fixes", Name = "PB off main: inventory", Description = "Scripts using inventory helper methods may run on a worker thread")]
        public bool ScriptOffMainInventory
        {
            get => scriptOffMainInventory;
            set => SetValue(ref scriptOffMainInventory, value);
        }

        [Display(Order = 56, GroupName = "Fixes", Name = "PB log thread decisions", Description = "Logs where each PB script runs and why")]
        public bool ScriptLogThreadDecisions
        {
            get => scriptLogThreadDecisions;
            set => SetValue(ref scriptLogThreadDecisions, value);
        }

        [Display(Order = 57, GroupName = "Fixes", Name = "Collect statistics", Description = "Collects runtime statistics and publishes them")]
        public bool CollectStatistics
        {
            get => collectStatistics;
            set => SetValue(ref collectStatistics, value);
        }
    }
}