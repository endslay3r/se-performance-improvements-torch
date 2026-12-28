using System;
using System.Xml.Serialization;
using Shared.Config;
using Shared.Tools;
using Torch;
using Torch.Views;

namespace TorchPlugin
{
    [Serializable]
    public class PluginConfig : ViewModel, IPluginConfig
    {
        private bool enabled = true;
        private bool collectStatistics = true;

        private bool fixGridMerge = true;
        private bool fixGridPaste = true;
        private bool fixMemoryStats = true;
        private bool fixGarbageCollection = true;
        private bool fixGridGroups = true;
        private bool cacheMods = true;
        private string compilationCacheRoot = PerformanceStorage.DefaultRoot;
        private bool compileOnWorkerThreads = true;
        private int maxConcurrentCompilations = CompilationLimits.Default;
        private bool disableModApiStatistics = true;
        private bool upgradeImageSharp = true;
        private bool skipVoxelPreload = true;
        private bool fixXmlDeserialization = true;
        private bool precompileMethods = false;
        private bool precompileArrivingGrids = false;
        private bool backgroundGridInit = false;

        private bool sleepSupportedGrids = false;
        private float sleepLinearSpeed = 0.1f;
        private float sleepAngularSpeed = 0.05f;
        private float sleepHoldSeconds = 2f;

        private bool fixSafeZone = true;
        private bool fixSafeZoneLoop = false;
        private bool fixDsSoundEmitters = false;
        private bool fixWindTurbine = true;
        private bool fixLandingGear = false;
        private bool fixSolarPanel = true;
        private float solarPanelThresholdPercent = 1f;
        private bool fixThrusterDamage = false;
        private bool fixVoxel = true;
        private bool fixVoxelStream = false;
        private bool fixOreDetector = false;
        private bool fixMemory = true;
        private bool fixBlockLimit = true;
        private bool fixSafeAction = true;
        private bool fixWheelTrail = true;
        private bool fixInventoryMass = false;
        private bool separateStuckGrids = true;
        private bool pushGridsOutOfVoxels = true;
        private bool removeBuriedGrids = true;
        private int buriedGridSweepMinutes = 5;
        private bool calmConnectedShips = true;
        private bool fixTargetGroups = true;
        private bool fixAntennaRefresh = false;
        private bool fixPendingStateSync = false;
        private int physicsClusterPadding = ClusterPadding.Default;

        private bool fixPhysics = true;
        private bool reservePlanetClusterSpace = false;
        private bool pinHavokThreads = true;
        private HavokThreadCountMode havokThreadCountMode = HavokThreadCountMode.Auto;
        private int havokThreadCount = HavokThreads.ServerDefault;
        private bool fixCharacter = true;
        private bool cacheFactionTagHashes = false;

        private bool fixAccess = false;
        private bool fixTextPanel = false;
        private bool fixConveyor = false;
        private bool fixConveyorSearch = false;
        private bool fixProjection = false;

        private bool cacheScripts = true;
        private bool fixTerminal = true;
        private bool fixScriptCounter = false;
        private float scriptSoftLimitMs = 10f;
        private float scriptRunLimitMs = 100f;
        private float scriptWakeRunLimitMs = 500f;
        private ScriptPlayerQuotaMode scriptPlayerQuota = ScriptPlayerQuotaMode.Off;
        private float scriptPlayerSoftLimitMs = 10f;
        private float scriptPlayerHardLimitMs = 100f;
        private bool scriptPlayerQuotaExemptAdmins = false;
        private bool fixScriptProxies = false;
        private bool fixScriptScheduler = false;
        private float scriptFrameBudgetMs = 10f;
        private ScriptThreadCountMode scriptThreadCountMode = ScriptThreadCountMode.Auto;
        private int scriptThreadCount = ScriptThreads.ServerDefault;

        private bool scriptOffMainSprites = true;
        private bool scriptOffMainAccess = true;
        private bool scriptOffMainTerminal = true;
        private bool scriptOffMainDetailedInfo = true;
        private bool scriptOffMainIgc = true;
        private bool scriptOffMainGravity = true;
        private bool scriptOffMainSensing = false;
        private bool scriptOffMainTransfers = false;
        private bool scriptOffMainTryRun = true;
        private bool scriptOffMainInventory = true;
        private bool scriptLogThreadDecisions = false;

        // ---- General ----

        [Display(Order = 1, GroupName = "General", Name = "Enable plugin", Description = "Enable the plugin (all fixes)")]
        public bool Enabled { get => enabled; set => SetValue(ref enabled, value); }

        [Display(Order = 2, GroupName = "General", Name = "Collect statistics", Description = "Collect runtime statistics (cache hit rates, conveyor call counts)")]
        public bool CollectStatistics { get => collectStatistics; set => SetValue(ref collectStatistics, value); }

        // ---- World load & networking ----

        [Display(Order = 10, GroupName = "World Load & Networking", Name = "Fix grid merge", Description = "Disable conveyor updates during grid merge (MyCubeGrid.MergeGridInternal)")]
        public bool FixGridMerge { get => fixGridMerge; set => SetValue(ref fixGridMerge, value); }

        [Display(Order = 11, GroupName = "World Load & Networking", Name = "Fix grid paste", Description = "Disable updates during grid paste (MyCubeGrid.PasteBlocksServer)")]
        public bool FixGridPaste { get => fixGridPaste; set => SetValue(ref fixGridPaste, value); }

        [Display(Order = 12, GroupName = "World Load & Networking", Name = "Fix memory stats", Description = "Read process memory size once per second instead of every frame")]
        public bool FixMemoryStats { get => fixMemoryStats; set => SetValue(ref fixMemoryStats, value); }

        [Display(Order = 13, GroupName = "World Load & Networking", Name = "Fix garbage collection", Description = "Eliminate long pauses on starting and stopping large worlds by disabling selected GC.Collect calls")]
        public bool FixGarbageCollection { get => fixGarbageCollection; set => SetValue(ref fixGarbageCollection, value); }

        [Display(Order = 14, GroupName = "World Load & Networking", Name = "Fix grid groups", Description = "Disable resource updates while grids are being moved between groups")]
        public bool FixGridGroups { get => fixGridGroups; set => SetValue(ref fixGridGroups, value); }

        [Display(Order = 15, GroupName = "World Load & Networking", Name = "Cache compiled mods", Description = "Cache compiled mods for faster world load")]
        public bool CacheMods { get => cacheMods; set => SetValue(ref cacheMods, value); }

        [Display(Order = 16, GroupName = "World Load & Networking", Name = "Compile on worker threads", Description = "Run mod and programmable block compilation on worker threads")]
        public bool CompileOnWorkerThreads { get => compileOnWorkerThreads; set => SetValue(ref compileOnWorkerThreads, value); }

        [Display(Order = 17, GroupName = "World Load & Networking", Name = "Max concurrent compilations", Description = "Maximum concurrent mod and programmable block compilations (1-16)")]
        public int MaxConcurrentCompilations { get => maxConcurrentCompilations; set => SetValue(ref maxConcurrentCompilations, CompilationLimits.Clamp(value)); }

        [Display(Order = 18, GroupName = "World Load & Networking", Name = "Disable Mod API statistics", Description = "Disable collection of Mod API call statistics")]
        public bool DisableModApiStatistics { get => disableModApiStatistics; set => SetValue(ref disableModApiStatistics, value); }

        [Display(Order = 19, GroupName = "World Load & Networking", Name = "Upgrade ImageSharp", Description = "Decode planet maps and PNG textures with a newer ImageSharp")]
        public bool UpgradeImageSharp { get => upgradeImageSharp; set => SetValue(ref upgradeImageSharp, value); }

        [Display(Order = 20, GroupName = "World Load & Networking", Name = "Skip voxel preload", Description = "Skip loading vanilla asteroid voxel files on server start (needs restart)")]
        public bool SkipVoxelPreload { get => skipVoxelPreload; set => SetValue(ref skipVoxelPreload, value); }

        [Display(Order = 21, GroupName = "World Load & Networking", Name = "Fix XML deserialization", Description = "Load worlds, blueprints and definitions from XML faster")]
        public bool FixXmlDeserialization { get => fixXmlDeserialization; set => SetValue(ref fixXmlDeserialization, value); }

        [Display(Order = 22, GroupName = "World Load & Networking", Name = "Precompile methods", Description = "Precompile learned game methods on a worker thread after world load")]
        public bool PrecompileMethods { get => precompileMethods; set => SetValue(ref precompileMethods, value); }

        [Display(Order = 23, GroupName = "World Load & Networking", Name = "Precompile arriving grids", Description = "Precompile code of new blocks on a worker thread while grids are spawned/pasted")]
        public bool PrecompileArrivingGrids { get => precompileArrivingGrids; set => SetValue(ref precompileArrivingGrids, value); }

        [Display(Order = 24, GroupName = "World Load & Networking", Name = "Background grid init (needs restart)", Description = "Build pasted and spawned grids on a background thread (needs restart)")]
        public bool BackgroundGridInit { get => backgroundGridInit; set => SetValue(ref backgroundGridInit, value); }

        // ---- Simulation ----

        [Display(Order = 30, GroupName = "Simulation", Name = "Sleep supported grids", Description = "Put stopped, supported grids to sleep")]
        public bool SleepSupportedGrids { get => sleepSupportedGrids; set => SetValue(ref sleepSupportedGrids, value); }

        [Display(Order = 31, GroupName = "Simulation", Name = "Sleep linear speed (m/s)", Description = "Maximum linear speed for sleep (m/s)")]
        public float SleepLinearSpeed { get => sleepLinearSpeed; set => SetValue(ref sleepLinearSpeed, value); }

        [Display(Order = 32, GroupName = "Simulation", Name = "Sleep angular speed (rad/s)", Description = "Maximum angular speed for sleep (rad/s)")]
        public float SleepAngularSpeed { get => sleepAngularSpeed; set => SetValue(ref sleepAngularSpeed, value); }

        [Display(Order = 33, GroupName = "Simulation", Name = "Sleep hold seconds", Description = "Time the group must remain still (simulation seconds)")]
        public float SleepHoldSeconds { get => sleepHoldSeconds; set => SetValue(ref sleepHoldSeconds, value); }

        [Display(Order = 34, GroupName = "Simulation", Name = "Fix safe zone", Description = "Cache frequent recalculations in safe zones")]
        public bool FixSafeZone { get => fixSafeZone; set => SetValue(ref fixSafeZone, value); }

        [Display(Order = 35, GroupName = "Simulation", Name = "Fix safe zone loop", Description = "Safe zones iterate resolved entities instead of looking up by ID every tick")]
        public bool FixSafeZoneLoop { get => fixSafeZoneLoop; set => SetValue(ref fixSafeZoneLoop, value); }

        [Display(Order = 36, GroupName = "Simulation", Name = "Skip DS sound emitters", Description = "Skip block sound emitter updates on dedicated server")]
        public bool FixDsSoundEmitters { get => fixDsSoundEmitters; set => SetValue(ref fixDsSoundEmitters, value); }

        [Display(Order = 37, GroupName = "Simulation", Name = "Fix wind turbine", Description = "Cache MyWindTurbine.IsInAtmosphere")]
        public bool FixWindTurbine { get => fixWindTurbine; set => SetValue(ref fixWindTurbine, value); }

        [Display(Order = 38, GroupName = "Simulation", Name = "Fix landing gear", Description = "Skip landing gear lock searches while nothing lockable is nearby")]
        public bool FixLandingGear { get => fixLandingGear; set => SetValue(ref fixLandingGear, value); }

        [Display(Order = 39, GroupName = "Simulation", Name = "Fix solar panel", Description = "Drop solar panel output changes smaller than threshold")]
        public bool FixSolarPanel { get => fixSolarPanel; set => SetValue(ref fixSolarPanel, value); }

        [Display(Order = 40, GroupName = "Simulation", Name = "Solar panel threshold (%)", Description = "Smallest change of solar panel output passed to the power network")]
        public float SolarPanelThresholdPercent { get => solarPanelThresholdPercent; set => SetValue(ref solarPanelThresholdPercent, value); }

        [Display(Order = 41, GroupName = "Simulation", Name = "Fix thruster damage", Description = "Skip thruster flame damage physics query while nothing damageable is in flame")]
        public bool FixThrusterDamage { get => fixThrusterDamage; set => SetValue(ref fixThrusterDamage, value); }

        [Display(Order = 42, GroupName = "Simulation", Name = "Fix voxel", Description = "Reduce memory allocations in IMyStorageExtensions.GetMaterialAt")]
        public bool FixVoxel { get => fixVoxel; set => SetValue(ref fixVoxel, value); }

        [Display(Order = 43, GroupName = "Simulation", Name = "Fix voxel stream (needs restart)", Description = "Compress planets off the game thread when sending them to clients (needs restart)")]
        public bool FixVoxelStream { get => fixVoxelStream; set => SetValue(ref fixVoxelStream, value); }

        [Display(Order = 44, GroupName = "Simulation", Name = "Fix ore detector", Description = "Ore detectors read only voxel cells within their range")]
        public bool FixOreDetector { get => fixOreDetector; set => SetValue(ref fixOreDetector, value); }

        [Display(Order = 45, GroupName = "Simulation", Name = "Fix memory allocations", Description = "Optimize frequent memory allocations in hot paths")]
        public bool FixMemory { get => fixMemory; set => SetValue(ref fixMemory, value); }

        [Display(Order = 46, GroupName = "Simulation", Name = "Fix block limit sync", Description = "Suppress frequent calls to MyPlayerCollection.SendDirtyBlockLimits")]
        public bool FixBlockLimit { get => fixBlockLimit; set => SetValue(ref fixBlockLimit, value); }

        [Display(Order = 47, GroupName = "Simulation", Name = "Fix safe action cache", Description = "Cache safe zone IsActionAllowed results for 2 seconds")]
        public bool FixSafeAction { get => fixSafeAction; set => SetValue(ref fixSafeAction, value); }

        [Display(Order = 48, GroupName = "Simulation", Name = "Fix wheel trail", Description = "Disable tracking of wheel trails on the server")]
        public bool FixWheelTrail { get => fixWheelTrail; set => SetValue(ref fixWheelTrail, value); }

        [Display(Order = 49, GroupName = "Simulation", Name = "Fix inventory mass", Description = "Recompute mass only for blocks whose inventory changed")]
        public bool FixInventoryMass { get => fixInventoryMass; set => SetValue(ref fixInventoryMass, value); }

        [Display(Order = 50, GroupName = "Simulation", Name = "Separate stuck grids", Description = "Push apart two grids stuck inside each other after a collision")]
        public bool SeparateStuckGrids { get => separateStuckGrids; set => SetValue(ref separateStuckGrids, value); }

        [Display(Order = 51, GroupName = "Simulation", Name = "Push grids out of voxels", Description = "Push dynamic grids stuck inside a planet or asteroid out of it")]
        public bool PushGridsOutOfVoxels { get => pushGridsOutOfVoxels; set => SetValue(ref pushGridsOutOfVoxels, value); }

        [Display(Order = 52, GroupName = "Simulation", Name = "Remove buried grids", Description = "Remove dynamic grids lying entirely inside a planet")]
        public bool RemoveBuriedGrids { get => removeBuriedGrids; set => SetValue(ref removeBuriedGrids, value); }

        [Display(Order = 53, GroupName = "Simulation", Name = "Buried grid sweep (minutes)", Description = "Minutes between two sweeps for buried grids")]
        public int BuriedGridSweepMinutes { get => buriedGridSweepMinutes; set => SetValue(ref buriedGridSweepMinutes, value); }

        [Display(Order = 54, GroupName = "Simulation", Name = "Calm connected ships", Description = "Prevent ships joined by locked connectors from fighting each other")]
        public bool CalmConnectedShips { get => calmConnectedShips; set => SetValue(ref calmConnectedShips, value); }

        [Display(Order = 55, GroupName = "Simulation", Name = "Fix target groups", Description = "Refresh turret target groups in linear time")]
        public bool FixTargetGroups { get => fixTargetGroups; set => SetValue(ref fixTargetGroups, value); }

        [Display(Order = 56, GroupName = "Simulation", Name = "Fix antenna refresh", Description = "Refresh antenna broadcaster/receiver sets only when changed")]
        public bool FixAntennaRefresh { get => fixAntennaRefresh; set => SetValue(ref fixAntennaRefresh, value); }

        [Display(Order = 57, GroupName = "Simulation", Name = "Fix pending state sync", Description = "Set aside state sync for objects a client is still loading")]
        public bool FixPendingStateSync { get => fixPendingStateSync; set => SetValue(ref fixPendingStateSync, value); }

        [Display(Order = 58, GroupName = "Simulation", Name = "Physics cluster padding (m)", Description = "Padding in meters around bodies when rebuilding physics clusters")]
        public int PhysicsClusterPadding { get => physicsClusterPadding; set => SetValue(ref physicsClusterPadding, value); }

        // ---- Requires server restart ----

        [Display(Order = 60, GroupName = "Requires Restart", Name = "Compilation cache root", Description = "Folder for compiled mods and PBs (absolute or relative to Storage)")]
        public string CompilationCacheRoot { get => compilationCacheRoot; set => SetValue(ref compilationCacheRoot, value); }

        [Display(Order = 61, GroupName = "Requires Restart", Name = "Fix physics cluster reorder", Description = "Faster MyClusterTree.ReorderClusters (needs restart)")]
        public bool FixPhysics { get => fixPhysics; set => SetValue(ref fixPhysics, value); }

        [Display(Order = 62, GroupName = "Requires Restart", Name = "Reserve planet cluster space", Description = "Reserve next terrain tile after planet physics world expands (needs restart)")]
        public bool ReservePlanetClusterSpace { get => reservePlanetClusterSpace; set => SetValue(ref reservePlanetClusterSpace, value); }

        [Display(Order = 63, GroupName = "Requires Restart", Name = "Pin Havok threads", Description = "Pin Havok/PB threads on cluster nodes when CLUSTER_NODE_ID is set (needs restart)")]
        public bool PinHavokThreads { get => pinHavokThreads; set => SetValue(ref pinHavokThreads, value); }

        [Display(Order = 64, GroupName = "Requires Restart", Name = "Havok thread count mode", Description = "Auto, Manual, or Game (needs restart)")]
        public HavokThreadCountMode HavokThreadCountMode { get => havokThreadCountMode; set => SetValue(ref havokThreadCountMode, value); }

        [Display(Order = 65, GroupName = "Requires Restart", Name = "Havok thread count", Description = "Number of Havok worker threads in Manual mode (needs restart)")]
        public int HavokThreadCount { get => havokThreadCount; set => SetValue(ref havokThreadCount, value); }

        [Display(Order = 66, GroupName = "Requires Restart", Name = "Fix character footprints", Description = "Disable character footprint logic on server side (needs restart)")]
        public bool FixCharacter { get => fixCharacter; set => SetValue(ref fixCharacter, value); }

        [Display(Order = 67, GroupName = "Requires Restart", Name = "Cache faction tag hashes", Description = "Reuse faction tag hashes during radio relay and ownership checks (needs restart)")]
        public bool CacheFactionTagHashes { get => cacheFactionTagHashes; set => SetValue(ref cacheFactionTagHashes, value); }

        // ---- Optional (off by default) ----

        [Display(Order = 70, GroupName = "Optional", Name = "Fix block access cache", Description = "Cache GetUserRelationToOwner and HasPlayerAccessReason")]
        public bool FixAccess { get => fixAccess; set => SetValue(ref fixAccess, value); }

        [Display(Order = 71, GroupName = "Optional", Name = "Fix text panel visibility", Description = "Disable UpdateVisibility of LCD surfaces on multiplayer servers")]
        public bool FixTextPanel { get => fixTextPanel; set => SetValue(ref fixTextPanel, value); }

        [Display(Order = 72, GroupName = "Optional", Name = "Fix conveyor cache", Description = "Cache conveyor network lookups")]
        public bool FixConveyor { get => fixConveyor; set => SetValue(ref fixConveyor, value); }

        [Display(Order = 73, GroupName = "Optional", Name = "Fix conveyor search", Description = "Lock-free per-thread visited sets during conveyor searches")]
        public bool FixConveyorSearch { get => fixConveyorSearch; set => SetValue(ref fixConveyorSearch, value); }

        [Display(Order = 74, GroupName = "Optional", Name = "Fix projection functional blocks", Description = "Disable functional blocks in projected grids without affecting welded blocks")]
        public bool FixProjection { get => fixProjection; set => SetValue(ref fixProjection, value); }

        [XmlIgnore]
        [Display(Order = 75, Visible = false, GroupName = "Optional", Name = "Fix toolbar (client only)", Description = "Client only")]
        public bool FixToolbar { get => false; set { } }

        // ---- Programmable blocks ----

        [Display(Order = 80, GroupName = "Programmable Blocks", Name = "Cache compiled scripts", Description = "Cache compiled in-game scripts (PB programs)")]
        public bool CacheScripts { get => cacheScripts; set => SetValue(ref cacheScripts, value); }

        [Display(Order = 81, GroupName = "Programmable Blocks", Name = "Fix terminal ownership walk", Description = "Skip UpdateGridBlocksOwnership before PB runs when unchanged")]
        public bool FixTerminal { get => fixTerminal; set => SetValue(ref fixTerminal, value); }

        [Display(Order = 82, GroupName = "Programmable Blocks", Name = "Per-thread PB counter (requires preloader)", Description = "Requires pre-patching VRage.Library.dll before startup; inactive on stock Torch")]
        public bool FixScriptCounter { get => fixScriptCounter; set => SetValue(ref fixScriptCounter, value); }

        [Display(Order = 83, GroupName = "Programmable Blocks", Name = "PB soft limit (ms)", Description = "Stop PB if slow 3 runs in a row (requires per-thread counter)")]
        public float ScriptSoftLimitMs { get => scriptSoftLimitMs; set => SetValue(ref scriptSoftLimitMs, value); }

        [Display(Order = 84, GroupName = "Programmable Blocks", Name = "PB hard run limit (ms)", Description = "Longest time a single PB run may take (requires per-thread counter)")]
        public float ScriptRunLimitMs { get => scriptRunLimitMs; set => SetValue(ref scriptRunLimitMs, value); }

        [Display(Order = 85, GroupName = "Programmable Blocks", Name = "PB wake grace limit (ms)", Description = "Run limit for first 10 runs after load/wake/paste (requires per-thread counter)")]
        public float ScriptWakeRunLimitMs { get => scriptWakeRunLimitMs; set => SetValue(ref scriptWakeRunLimitMs, value); }

        [Display(Order = 86, GroupName = "Programmable Blocks", Name = "PB player quota mode", Description = "Per-player PB frame time quota (requires per-thread counter)")]
        public ScriptPlayerQuotaMode ScriptPlayerQuota { get => scriptPlayerQuota; set => SetValue(ref scriptPlayerQuota, value); }

        [Display(Order = 87, GroupName = "Programmable Blocks", Name = "PB player soft limit (ms)", Description = "Per-player PB time per frame for 3 frames in a row")]
        public float ScriptPlayerSoftLimitMs { get => scriptPlayerSoftLimitMs; set => SetValue(ref scriptPlayerSoftLimitMs, value); }

        [Display(Order = 88, GroupName = "Programmable Blocks", Name = "PB player hard limit (ms)", Description = "Per-player PB time per frame hard limit")]
        public float ScriptPlayerHardLimitMs { get => scriptPlayerHardLimitMs; set => SetValue(ref scriptPlayerHardLimitMs, value); }

        [Display(Order = 89, GroupName = "Programmable Blocks", Name = "Exempt admins from PB quota", Description = "Admins are not limited by per-player PB quota")]
        public bool ScriptPlayerQuotaExemptAdmins { get => scriptPlayerQuotaExemptAdmins; set => SetValue(ref scriptPlayerQuotaExemptAdmins, value); }

        [Display(Order = 90, GroupName = "Programmable Blocks", Name = "Fix script proxies", Description = "Use proxy objects for worker-thread eligible PB scripts")]
        public bool FixScriptProxies { get => fixScriptProxies; set => SetValue(ref fixScriptProxies, value); }

        [Display(Order = 91, GroupName = "Programmable Blocks", Name = "Fix script scheduler", Description = "Schedule PB runs within frame budget (requires per-thread counter)")]
        public bool FixScriptScheduler { get => fixScriptScheduler; set => SetValue(ref fixScriptScheduler, value); }

        [Display(Order = 92, GroupName = "Programmable Blocks", Name = "PB frame budget (ms)", Description = "PB time budget per frame")]
        public float ScriptFrameBudgetMs { get => scriptFrameBudgetMs; set => SetValue(ref scriptFrameBudgetMs, value); }

        [Display(Order = 93, GroupName = "Programmable Blocks", Name = "PB thread count mode", Description = "Auto or Manual")]
        public ScriptThreadCountMode ScriptThreadCountMode { get => scriptThreadCountMode; set => SetValue(ref scriptThreadCountMode, value); }

        [Display(Order = 94, GroupName = "Programmable Blocks", Name = "PB thread count", Description = "Number of PB threads in Manual mode")]
        public int ScriptThreadCount { get => scriptThreadCount; set => SetValue(ref scriptThreadCount, value); }

        // ---- PB on worker thread ----

        [Display(Order = 100, GroupName = "PB on Worker Thread", Name = "Allow sprites off main thread", Description = "Allow DrawFrame sprites on worker thread")]
        public bool ScriptOffMainSprites { get => scriptOffMainSprites; set => SetValue(ref scriptOffMainSprites, value); }

        [Display(Order = 101, GroupName = "PB on Worker Thread", Name = "Allow access checks off main thread", Description = "Allow CanAccess checks on worker thread")]
        public bool ScriptOffMainAccess { get => scriptOffMainAccess; set => SetValue(ref scriptOffMainAccess, value); }

        [Display(Order = 102, GroupName = "PB on Worker Thread", Name = "Allow terminal actions off main thread", Description = "Allow GetProperty/GetAction/SetValue/ApplyAction on worker thread")]
        public bool ScriptOffMainTerminal { get => scriptOffMainTerminal; set => SetValue(ref scriptOffMainTerminal, value); }

        [Display(Order = 103, GroupName = "PB on Worker Thread", Name = "Allow DetailedInfo off main thread", Description = "Allow reading block DetailedInfo on worker thread")]
        public bool ScriptOffMainDetailedInfo { get => scriptOffMainDetailedInfo; set => SetValue(ref scriptOffMainDetailedInfo, value); }

        [Display(Order = 104, GroupName = "PB on Worker Thread", Name = "Allow IGC off main thread", Description = "Allow IGC listeners and sends on worker thread")]
        public bool ScriptOffMainIgc { get => scriptOffMainIgc; set => SetValue(ref scriptOffMainIgc, value); }

        [Display(Order = 105, GroupName = "PB on Worker Thread", Name = "Allow gravity reads off main thread", Description = "Allow reading gravity on worker thread")]
        public bool ScriptOffMainGravity { get => scriptOffMainGravity; set => SetValue(ref scriptOffMainGravity, value); }

        [Display(Order = 106, GroupName = "PB on Worker Thread", Name = "Allow sensing off main thread", Description = "Allow sensor/turret/raycast reads on worker thread (higher risk)")]
        public bool ScriptOffMainSensing { get => scriptOffMainSensing; set => SetValue(ref scriptOffMainSensing, value); }

        [Display(Order = 107, GroupName = "PB on Worker Thread", Name = "Allow inventory transfers off main thread", Description = "Allow inventory transfer/connection checks on worker thread (higher risk)")]
        public bool ScriptOffMainTransfers { get => scriptOffMainTransfers; set => SetValue(ref scriptOffMainTransfers, value); }

        [Display(Order = 108, GroupName = "PB on Worker Thread", Name = "Allow TryRun off main thread", Description = "Allow TryRun on worker thread")]
        public bool ScriptOffMainTryRun { get => scriptOffMainTryRun; set => SetValue(ref scriptOffMainTryRun, value); }

        [Display(Order = 109, GroupName = "PB on Worker Thread", Name = "Allow inventory helpers off main thread", Description = "Allow HasInventory/GetInventory helpers on worker thread")]
        public bool ScriptOffMainInventory { get => scriptOffMainInventory; set => SetValue(ref scriptOffMainInventory, value); }

        [Display(Order = 110, GroupName = "PB on Worker Thread", Name = "Log PB thread decisions", Description = "Log whether each PB runs on main or worker thread and why")]
        public bool ScriptLogThreadDecisions { get => scriptLogThreadDecisions; set => SetValue(ref scriptLogThreadDecisions, value); }
    }
}
