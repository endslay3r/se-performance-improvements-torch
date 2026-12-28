using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Runtime.InteropServices;
using Shared.Config;
using Shared.Logging;
using Shared.Patches;

namespace TorchPlugin.Physics;

internal sealed class HavokAffinity(IPluginLogger log)
{
    private readonly ConcurrentStack<Action> restore = new();

    internal void Apply(PluginConfig config)
    {
        if (
            !config.Enabled
            || !config.PinHavokThreads
            || config.HavokThreadCountMode == HavokThreadCountMode.Game
        )
            return;
        var id = Environment.GetEnvironmentVariable("CLUSTER_NODE_ID");
        var localIndex = Environment.GetEnvironmentVariable("CLUSTER_NODE_LOCAL_INDEX");
        if (
            HavokPlacement.NodeIndex(id, localIndex) is not int index
            || Environment.GetEnvironmentVariable("CLUSTER_NODE_ROLE") == "WA"
            || !RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
        )
            return;
        try
        {
            int main = WindowsCpu.GetCurrentThreadId();
            var workers = WindowsCpu.Workers().OrderBy(x => x).ToList();
            if (workers.Count != config.HavokThreadCount)
            {
                log.Info(
                    $"Skipping CPU placement for {id}: found {workers.Count} named Havok workers, expected {config.HavokThreadCount}"
                );
                return;
            }
            var threads = new[] { main }.Concat(workers).ToArray();
            var topology = WindowsCpu.Read();
            var cpus = HavokPlacement.Select(topology, index, workers.Count);
            if (cpus.Length == 0)
                return;
            foreach (var pair in threads.Zip(cpus, (thread, cpu) => (thread, cpu)))
            {
                var old = WindowsCpu.Set(pair.thread, 1UL << pair.cpu);
                restore.Push(() => WindowsCpu.Set(pair.thread, old));
                if ((old & (1UL << pair.cpu)) == 0)
                    throw new InvalidOperationException("CPU outside existing affinity");
            }
            var pool = ScriptScheduler.Workers;
            pool.ConfigureWorker = i =>
            {
                try
                {
                    if (i < cpus.Length)
                    {
                        var thread = WindowsCpu.GetCurrentThreadId();
                        var old = WindowsCpu.Set(thread, 1UL << cpus[i]);
                        if ((old & (1UL << cpus[i])) == 0)
                            WindowsCpu.Set(thread, old);
                        else
                            restore.Push(() => WindowsCpu.Set(thread, old));
                    }
                }
                catch (Exception ex)
                {
                    log.Error(ex, $"Could not place PB worker {i}");
                }
            };
            restore.Push(() => pool.ConfigureWorker = null);
            log.Info(
                $"CPU placement for {id} (index {index}): game thread {main} and Havok workers {string.Join(",", workers)} on CPUs {string.Join(",", cpus.Take(threads.Length))}"
            );
        }
        catch (Exception ex)
        {
            Restore();
            log.Error(ex, "Could not place Havok threads");
        }
    }

    internal void Restore()
    {
        while (restore.TryPop(out var reset))
        {
            try
            {
                reset();
            }
            catch (Exception ex)
            {
                log.Error(ex, "Could not restore CPU affinity");
            }
        }
    }
}
