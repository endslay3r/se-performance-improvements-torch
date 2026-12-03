#if !TORCH

using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Shared.Config
{
    public class PluginConfig : IPluginConfig
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private void SetValue<T>(ref T field, T value, [CallerMemberName] string propName = "")
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return;

            field = value;

            OnPropertyChanged(propName);
        }

        private void OnPropertyChanged([CallerMemberName] string propName = "")
        {
            PropertyChangedEventHandler propertyChanged = PropertyChanged;
            if (propertyChanged == null)
                return;

            propertyChanged(this, new PropertyChangedEventArgs(propName));
        }

        private bool enabled = true;
        private bool detectCodeChanges = true;
        private bool fixGridMerge = true;
        private bool fixGridPaste = true;
        private bool fixP2PUpdateStats = true;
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
        private bool fixAccess = true;
        private bool fixBlockLimit = true;
        private bool fixSafeAction = true;
        private bool fixTerminal = true;
        private bool fixTextPanel = true;
        private bool fixConveyor = true;
        private bool fixLogFlooding = true;
        private bool fixWheelTrail = true;
        private bool fixProjection = true;
        //BOOL_OPTION private bool optionName = true;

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

        public bool Enabled
        {
            get => enabled;
            set => SetValue(ref enabled, value);
        }

        public bool DetectCodeChanges
        {
            get => detectCodeChanges;
            set => SetValue(ref detectCodeChanges, value);
        }

        public bool FixGridMerge
        {
            get => fixGridMerge;
            set => SetValue(ref fixGridMerge, value);
        }

        public bool FixGridPaste
        {
            get => fixGridPaste;
            set => SetValue(ref fixGridPaste, value);
        }

        public bool FixP2PUpdateStats
        {
            get => fixP2PUpdateStats;
            set => SetValue(ref fixP2PUpdateStats, value);
        }

        public bool FixGarbageCollection
        {
            get => fixGarbageCollection;
            set => SetValue(ref fixGarbageCollection, value);
        }

        public bool FixGridGroups
        {
            get => fixGridGroups;
            set => SetValue(ref fixGridGroups, value);
        }

        public bool CacheMods
        {
            get => cacheMods;
            set => SetValue(ref cacheMods, value);
        }

        public bool CacheScripts
        {
            get => cacheScripts;
            set => SetValue(ref cacheScripts, value);
        }

        public bool DisableModApiStatistics
        {
            get => disableModApiStatistics;
            set => SetValue(ref disableModApiStatistics, value);
        }

        public bool FixSafeZone
        {
            get => fixSafeZone;
            set => SetValue(ref fixSafeZone, value);
        }

        public bool FixTargeting
        {
            get => fixTargeting;
            set => SetValue(ref fixTargeting, value);
        }

        public bool FixWindTurbine
        {
            get => fixWindTurbine;
            set => SetValue(ref fixWindTurbine, value);
        }

        public bool FixVoxel
        {
            get => fixVoxel;
            set => SetValue(ref fixVoxel, value);
        }

        public bool FixPhysics
        {
            get => fixPhysics;
            set => SetValue(ref fixPhysics, value);
        }

        public bool FixCharacter
        {
            get => fixCharacter;
            set => SetValue(ref fixCharacter, value);
        }

        public bool FixMemory
        {
            get => fixMemory;
            set => SetValue(ref fixMemory, value);
        }

        public bool FixAccess
        {
            get => fixAccess;
            set => SetValue(ref fixAccess, value);
        }

        public bool FixBlockLimit
        {
            get => fixBlockLimit;
            set => SetValue(ref fixBlockLimit, value);
        }

        public bool FixSafeAction
        {
            get => fixSafeAction;
            set => SetValue(ref fixSafeAction, value);
        }

        public bool FixTerminal
        {
            get => fixTerminal;
            set => SetValue(ref fixTerminal, value);
        }

        public bool FixTextPanel
        {
            get => fixTextPanel;
            set => SetValue(ref fixTextPanel, value);
        }

        public bool FixConveyor
        {
            get => fixConveyor;
            set => SetValue(ref fixConveyor, value);
        }

        public bool FixLogFlooding
        {
            get => fixLogFlooding;
            set => SetValue(ref fixLogFlooding, value);
        }

        public bool FixWheelTrail
        {
            get => fixWheelTrail;
            set => SetValue(ref fixWheelTrail, value);
        }

        public bool FixProjection
        {
            get => fixProjection;
            set => SetValue(ref fixProjection, value);
        }

        /*BOOL_OPTION
        public bool OptionName
        {
            get => optionName;
            set => SetValue(ref optionName, value);
        }

        BOOL_OPTION*/

        public bool SeparateStuckGrids
        {
            get => separateStuckGrids;
            set => SetValue(ref separateStuckGrids, value);
        }

        public bool PushGridsOutOfVoxels
        {
            get => pushGridsOutOfVoxels;
            set => SetValue(ref pushGridsOutOfVoxels, value);
        }

        public bool RemoveBuriedGrids
        {
            get => removeBuriedGrids;
            set => SetValue(ref removeBuriedGrids, value);
        }

        public int BuriedGridSweepMinutes
        {
            get => buriedGridSweepMinutes;
            set => SetValue(ref buriedGridSweepMinutes, value);
        }

        public bool CalmConnectedShips
        {
            get => calmConnectedShips;
            set => SetValue(ref calmConnectedShips, value);
        }

        public HavokThreadCountMode HavokThreadCountMode
        {
            get => havokThreadCountMode;
            set => SetValue(ref havokThreadCountMode, value);
        }

        public int HavokThreadCount
        {
            get => havokThreadCount;
            set => SetValue(ref havokThreadCount, value);
        }

        public float ScriptRunLimitMs
        {
            get => scriptRunLimitMs;
            set => SetValue(ref scriptRunLimitMs, value);
        }

        public float ScriptSoftLimitMs
        {
            get => scriptSoftLimitMs;
            set => SetValue(ref scriptSoftLimitMs, value);
        }

        public float ScriptFrameBudgetMs
        {
            get => scriptFrameBudgetMs;
            set => SetValue(ref scriptFrameBudgetMs, value);
        }

        public int ScriptThreadCount
        {
            get => scriptThreadCount;
            set => SetValue(ref scriptThreadCount, value);
        }

        public bool CompileOnWorkerThreads
        {
            get => compileOnWorkerThreads;
            set => SetValue(ref compileOnWorkerThreads, value);
        }

        public int MaxConcurrentCompilations
        {
            get => maxConcurrentCompilations;
            set => SetValue(ref maxConcurrentCompilations, value);
        }

        public ScriptPlayerQuotaMode ScriptPlayerQuota
        {
            get => scriptPlayerQuota;
            set => SetValue(ref scriptPlayerQuota, value);
        }

        public float ScriptPlayerHardLimitMs
        {
            get => scriptPlayerHardLimitMs;
            set => SetValue(ref scriptPlayerHardLimitMs, value);
        }

        public float ScriptPlayerSoftLimitMs
        {
            get => scriptPlayerSoftLimitMs;
            set => SetValue(ref scriptPlayerSoftLimitMs, value);
        }

        public bool ScriptPlayerQuotaExemptAdmins
        {
            get => scriptPlayerQuotaExemptAdmins;
            set => SetValue(ref scriptPlayerQuotaExemptAdmins, value);
        }

        public bool ScriptOffMainSprites
        {
            get => scriptOffMainSprites;
            set => SetValue(ref scriptOffMainSprites, value);
        }

        public bool ScriptOffMainAccess
        {
            get => scriptOffMainAccess;
            set => SetValue(ref scriptOffMainAccess, value);
        }

        public bool ScriptOffMainTerminal
        {
            get => scriptOffMainTerminal;
            set => SetValue(ref scriptOffMainTerminal, value);
        }

        public bool ScriptOffMainDetailedInfo
        {
            get => scriptOffMainDetailedInfo;
            set => SetValue(ref scriptOffMainDetailedInfo, value);
        }

        public bool ScriptOffMainIgc
        {
            get => scriptOffMainIgc;
            set => SetValue(ref scriptOffMainIgc, value);
        }

        public bool ScriptOffMainGravity
        {
            get => scriptOffMainGravity;
            set => SetValue(ref scriptOffMainGravity, value);
        }

        public bool ScriptOffMainSensing
        {
            get => scriptOffMainSensing;
            set => SetValue(ref scriptOffMainSensing, value);
        }

        public bool ScriptOffMainTransfers
        {
            get => scriptOffMainTransfers;
            set => SetValue(ref scriptOffMainTransfers, value);
        }

        public bool ScriptOffMainTryRun
        {
            get => scriptOffMainTryRun;
            set => SetValue(ref scriptOffMainTryRun, value);
        }

        public bool ScriptOffMainInventory
        {
            get => scriptOffMainInventory;
            set => SetValue(ref scriptOffMainInventory, value);
        }

        public bool ScriptLogThreadDecisions
        {
            get => scriptLogThreadDecisions;
            set => SetValue(ref scriptLogThreadDecisions, value);
        }

        public bool CollectStatistics
        {
            get => collectStatistics;
            set => SetValue(ref collectStatistics, value);
        }
    }
}

#endif