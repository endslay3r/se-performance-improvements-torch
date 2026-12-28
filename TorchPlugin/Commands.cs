using Shared.Config;
using Shared.Plugin;
using Torch.Commands;
using Torch.Commands.Permissions;
using VRage.Game.ModAPI;

namespace TorchPlugin
{
    public class Commands : CommandModule
    {
        private static PluginConfig Config => Plugin.Instance?.Config as PluginConfig;

        private void Respond(string message)
        {
            Context?.Respond(message);
        }

        private void RespondWithHelp()
        {
            Respond("Performance Improvements commands:");
            Respond("  !pfi help");
            Respond("  !pfi info");
            Respond("    Prints the current configuration settings.");
            Respond("  !pfi enable");
            Respond("    Enables the plugin");
            Respond("  !pfi disable");
            Respond("    Disables the plugin");
            Respond("  !pfi fix <name> <value>");
            Respond("    Enables or disables a specific fix");
            RespondWithListOfFixes();
            Respond("Valid bool values:");
            Respond("  False: 0 off no n false f");
            Respond("  True: 1 on yes y true t");
        }

        private void RespondWithListOfFixes()
        {
            Respond("Supported fixes:");
            Respond("  grid_merge: Fix grid merge");
            Respond("  grid_paste: Fix grid paste");
            Respond("  gc: Fix garbage collection");
            Respond("  cache_mods: Cache compiled mods");
            Respond("  cache_scripts: Cache compiled scripts");
            Respond("  api_stats: Disable Mod API statistics");
            Respond("  safe_zone: Fix safe zone lag");
            Respond("  safe_zone_loop: Safe zone entity loop cache");
            Respond("  ds_sound: Skip DS sound emitter updates");
            Respond("  wind_turbine: Fix wind turbine performance");
            Respond("  solar_panel: Fix solar panel output updates");
            Respond("  landing_gear: Skip idle landing gear lock searches");
            Respond("  thruster_damage: Skip empty thruster flame damage checks");
            Respond("  voxel: Fix voxel performance");
            Respond("  ore_detector: Ore detector range optimization");
            Respond("  physics: Fix physics performance (needs restart)");
            Respond("  character: Fix character performance (needs restart)");
            Respond("  memory: Fix frequent memory allocations");
            Respond("  access: Cache block access rights");
            Respond("  block_limit: Suppress frequent dirty block limits sync");
            Respond("  safe_action: Cache safe zone allowed actions");
            Respond("  terminal: Skip unchanged PB ownership walks");
            Respond("  text_panel: Text panel visibility fix");
            Respond("  conveyor: Conveyor network lookup cache");
            Respond("  conveyor_search: Lock-free conveyor searches");
            Respond("  wheel_trail: Disable wheel trails on server");
            Respond("  inventory_mass: Incremental inventory mass updates");
            Respond("  stuck_grids: Separate stuck colliding grids");
            Respond("  stuck_voxel: Push grids out of voxels");
            Respond("  buried_grids: Remove buried dynamic grids");
            Respond("  calm_ships: Calm locked-connector ships");
            Respond("  sleep_grids: Sleep stopped supported grids");
            Respond("  antenna_refresh: Refresh antennas only on change");
            Respond("  pending_sync: Defer state sync while client loads");
            Respond("  projection: Disable functional blocks in projected grids");
            Respond("  target_groups: Linear turret target group refresh");
        }

        private void RespondWithInfo()
        {
            var config = Config;
            Respond($"{Plugin.PluginName} {Common.PluginVersion} enabled: {Format(config.Enabled)}");
            Respond($"grid_merge: {Format(config.FixGridMerge)}");
            Respond($"grid_paste: {Format(config.FixGridPaste)}");
            Respond($"gc: {Format(config.FixGarbageCollection)}");
            Respond($"cache_mods: {Format(config.CacheMods)}");
            Respond($"cache_scripts: {Format(config.CacheScripts)}");
            Respond($"api_stats: {Format(config.DisableModApiStatistics)}");
            Respond($"safe_zone: {Format(config.FixSafeZone)}");
            Respond($"safe_zone_loop: {Format(config.FixSafeZoneLoop)}");
            Respond($"ds_sound: {Format(config.FixDsSoundEmitters)}");
            Respond($"wind_turbine: {Format(config.FixWindTurbine)}");
            Respond($"solar_panel: {Format(config.FixSolarPanel)}");
            Respond($"landing_gear: {Format(config.FixLandingGear)}");
            Respond($"thruster_damage: {Format(config.FixThrusterDamage)}");
            Respond($"voxel: {Format(config.FixVoxel)}");
            Respond($"ore_detector: {Format(config.FixOreDetector)}");
            Respond($"physics: {Format(config.FixPhysics)}");
            Respond($"character: {Format(config.FixCharacter)}");
            Respond($"memory: {Format(config.FixMemory)}");
            Respond($"access: {Format(config.FixAccess)}");
            Respond($"block_limit: {Format(config.FixBlockLimit)}");
            Respond($"safe_action: {Format(config.FixSafeAction)}");
            Respond($"terminal: {Format(config.FixTerminal)}");
            Respond($"text_panel: {Format(config.FixTextPanel)}");
            Respond($"conveyor: {Format(config.FixConveyor)}");
            Respond($"conveyor_search: {Format(config.FixConveyorSearch)}");
            Respond($"wheel_trail: {Format(config.FixWheelTrail)}");
            Respond($"inventory_mass: {Format(config.FixInventoryMass)}");
            Respond($"stuck_grids: {Format(config.SeparateStuckGrids)}");
            Respond($"stuck_voxel: {Format(config.PushGridsOutOfVoxels)}");
            Respond($"buried_grids: {Format(config.RemoveBuriedGrids)}");
            Respond($"calm_ships: {Format(config.CalmConnectedShips)}");
            Respond($"sleep_grids: {Format(config.SleepSupportedGrids)}");
            Respond($"antenna_refresh: {Format(config.FixAntennaRefresh)}");
            Respond($"pending_sync: {Format(config.FixPendingStateSync)}");
            Respond($"projection: {Format(config.FixProjection)}");
            Respond($"target_groups: {Format(config.FixTargetGroups)}");
        }

        private static string Format(bool value) => value ? "Yes" : "No";

        private static bool TryParseBool(string text, out bool result)
        {
            switch (text.ToLowerInvariant())
            {
                case "1":
                case "on":
                case "yes":
                case "y":
                case "true":
                case "t":
                    result = true;
                    return true;

                case "0":
                case "off":
                case "no":
                case "n":
                case "false":
                case "f":
                    result = false;
                    return true;
            }

            result = false;
            return false;
        }

        [Command("pfi help", "Performance Improvements: Help")]
        [Permission(MyPromoteLevel.None)]
        public void Help() => RespondWithHelp();

        [Command("pfi info", "Performance Improvements: Prints the current settings")]
        [Permission(MyPromoteLevel.None)]
        public void Info() => RespondWithInfo();

        [Command("pfi enable", "Performance Improvements: Enables the plugin")]
        [Permission(MyPromoteLevel.Admin)]
        public void Enable()
        {
            Config.Enabled = true;
            RespondWithInfo();
        }

        [Command("pfi disable", "Performance Improvements: Disables the plugin")]
        [Permission(MyPromoteLevel.Admin)]
        public void Disable()
        {
            Config.Enabled = false;
            RespondWithInfo();
        }

        [Command("pfi fix", "Performance Improvements: Enables or disables a specific fix")]
        [Permission(MyPromoteLevel.Admin)]
        public void Fix(string name, string flag)
        {
            if (!TryParseBool(flag, out var parsedFlag))
            {
                Respond($"Invalid boolean value: {flag}");
                return;
            }

            switch (name)
            {
                case "grid_merge": Config.FixGridMerge = parsedFlag; break;
                case "grid_paste": Config.FixGridPaste = parsedFlag; break;
                case "gc": Config.FixGarbageCollection = parsedFlag; break;
                case "cache_mods": Config.CacheMods = parsedFlag; break;
                case "cache_scripts": Config.CacheScripts = parsedFlag; break;
                case "api_stats": Config.DisableModApiStatistics = parsedFlag; break;
                case "safe_zone": Config.FixSafeZone = parsedFlag; break;
                case "safe_zone_loop": Config.FixSafeZoneLoop = parsedFlag; break;
                case "ds_sound": Config.FixDsSoundEmitters = parsedFlag; break;
                case "wind_turbine": Config.FixWindTurbine = parsedFlag; break;
                case "solar_panel": Config.FixSolarPanel = parsedFlag; break;
                case "landing_gear": Config.FixLandingGear = parsedFlag; break;
                case "thruster_damage": Config.FixThrusterDamage = parsedFlag; break;
                case "voxel": Config.FixVoxel = parsedFlag; break;
                case "ore_detector": Config.FixOreDetector = parsedFlag; break;
                case "physics": Config.FixPhysics = parsedFlag; break;
                case "character": Config.FixCharacter = parsedFlag; break;
                case "memory": Config.FixMemory = parsedFlag; break;
                case "access": Config.FixAccess = parsedFlag; break;
                case "block_limit": Config.FixBlockLimit = parsedFlag; break;
                case "safe_action": Config.FixSafeAction = parsedFlag; break;
                case "terminal": Config.FixTerminal = parsedFlag; break;
                case "text_panel": Config.FixTextPanel = parsedFlag; break;
                case "conveyor": Config.FixConveyor = parsedFlag; break;
                case "conveyor_search": Config.FixConveyorSearch = parsedFlag; break;
                case "wheel_trail": Config.FixWheelTrail = parsedFlag; break;
                case "inventory_mass": Config.FixInventoryMass = parsedFlag; break;
                case "stuck_grids": Config.SeparateStuckGrids = parsedFlag; break;
                case "stuck_voxel": Config.PushGridsOutOfVoxels = parsedFlag; break;
                case "buried_grids": Config.RemoveBuriedGrids = parsedFlag; break;
                case "calm_ships": Config.CalmConnectedShips = parsedFlag; break;
                case "sleep_grids": Config.SleepSupportedGrids = parsedFlag; break;
                case "antenna_refresh": Config.FixAntennaRefresh = parsedFlag; break;
                case "pending_sync": Config.FixPendingStateSync = parsedFlag; break;
                case "projection": Config.FixProjection = parsedFlag; break;
                case "target_groups": Config.FixTargetGroups = parsedFlag; break;
                default:
                    Respond($"Unknown fix: {name}");
                    RespondWithListOfFixes();
                    return;
            }

            RespondWithInfo();
        }
    }
}
