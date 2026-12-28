# SE Performance Improvements (Torch Port)

Torch server port of Viktor Ferenczi's [se-performance-improvements](https://github.com/viktor-ferenczi/se-performance-improvements), updated from the last official Torch release (`1.11.21`) to upstream **1.24.2** (`92bd46e`) for Space Engineers `1.211.017+`.

> **Upstream credit & license:** Original plugin and performance patches by [Viktor Ferenczi](https://github.com/viktor-ferenczi/se-performance-improvements), licensed under the [MIT License](LICENSE).vofficial Pulsar client and Magnetar server builds are maintained upstream.

## Plugin Details
- **Plugin Name:** `PerformanceImprovementsTorch`
- **Version:** `1.24.2`
- **Torch Manifest GUID:** `3395734c-6926-4e90-8fb6-778a86c4eab6` (new GUID so it does not collide with the unmaintained `1.11.21` TorchAPI listing)
- **Target Framework:** `.NETFramework 4.8` (`net48`, x64)

## What Works on Torch (vs. Upstream 1.24.2)
All `1.24.2` simulation, memory, physics, compile-cache, networking, grid-sleep, and stuck-grid improvements are included:
- Game `1.211.017+` (Warfare 3) compatibility and `EnsureCode` cross-runtime / original-IL hashing (compatible alongside other Harmony/Torch plugins)
- Mod and PB compilation caches (`CompilationCacheRoot`, worker-thread compilation, coalesced PB recompiles)
- JIT method precompilation (`PrecompileMethods`, `PrecompileArrivingGrids`), background grid build (`BackgroundGridInit`, needs restart), off-thread planet compression (`FixVoxelStream`), and deferred state sync (`FixPendingStateSync`)
- Tick and allocation optimizations: solar panel throttling, safe zone loops, DS sound emitter skip, incremental inventory mass, ore detector range, idle landing gear skip, empty thruster flame skip, antenna set caching, lock-free conveyor searches, DS faction tag hash caching, Havok thread sizing (`HavokThreadCountMode`), and planet cluster physics optimizations
- Supported-grid physics sleep (`SleepSupportedGrids`) and stuck-grid / voxel push-out / buried-grid / locked-connector separation
- Bundled `SixLabors.ImageSharp` `2.1.13` loader (`UpgradeImageSharp`) with Torch in-memory / `.zip` plugin discovery

### Known Limitation on Stock Torch
- **`FixScriptCounter` (and worker-thread PB execution / PB time quotas) is inactive on stock Torch:** Upstream uses a Magnetar Mono.Cecil preloader to rewrite `VRage.Library.Compiler.IlInjector` static fields as `[ThreadStatic]` before `VRage.Library.dll` loads. Because `Torch.Server.exe` loads `VRage.Library.dll` before plugins initialize, `ScriptRunner` detects that `IlInjector` is not per-thread and safely keeps Programmable Blocks on the main thread.

## Installation
1. Download the release package (or build from source) and extract the `PerformanceImprovementsTorch` folder into `Torch\Plugins\PerformanceImprovementsTorch\` (or place the `.zip` in `Torch\Plugins\`).
2. Enable `-localplugins` (or `<LocalPlugins>true</LocalPlugins>` in `Torch.cfg`) so Torch loads the local plugin without trying to fetch the custom GUID from TorchAPI.
3. Configure options in Torch's **Plugins -> PerformanceImprovementsTorch** UI tab (saved to `Instance\PerformanceImprovementsTorch.cfg`) or via `!pfi` chat/console commands (`!pfi help`, `!pfi info`, `!pfi enable`, `!pfi disable`, `!pfi fix <name> <on|off>`).

## Building from Source
1. Edit `Edit-and-run-before-opening-solution.bat` to point `Torch` at your local Torch folder (containing `Torch.Server.exe` and `DOedicatedServer64\`) and run it to create the `Torch` directory junction.
2. Restore NuGet packages and build `TorchPlugin\TorchPlugin.csproj` in `Release` using Visual Studio or `MSBuild.exe`:
   ```cmd
   MSBuild.exe TorchPlugin\TorchPlugin.csproj /t:Restore
   MSBuild.exe TorchPlugin\TorchPlugin.csproj /p:Configuration=Release
   ```
   *(Running `Restore` as its own first step ensures `Krafs.Publicizer` targets load cleanly.)*
3. Package a release `.zip`:
   ```cmd
   .\Release.bat 1.24.2
   ```
