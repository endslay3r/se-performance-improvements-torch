using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using HarmonyLib;
using Havok;
using Sandbox.Engine.Physics;
using Sandbox.Game.Entities;
using Sandbox.Game.Entities.Cube;
using Sandbox.Game.Multiplayer;
using Shared.Config;
using Shared.Logging;
using Shared.Plugin;
using Shared.Tools;
using VRageMath;

namespace Shared.Patches
{
    // Pushes a grid stuck inside a planet or an asteroid out of it (SE-770).
    //
    // The voxel counterpart of StuckGridsPatch. A ship teleported or rammed into the ground, in
    // a safe zone without damage or with damage, can end up partly inside the voxel. The
    // overlap keeps Havok busy on every step and costs most of the simulation speed for as long
    // as it lasts.
    //
    // Only the server moves the grids, the clients follow through the usual position replication.
    [SuppressMessage("ReSharper", "UnusedType.Global")]
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    [HarmonyPatch(typeof(MyGridPhysics))]
    public static class StuckInVoxelPatch
    {
        private static IPluginConfig Config => Common.Config;
        private static IPluginLogger Log => Common.Logger;

        // Applied only while the option is on, see OptionalPatch
        private static readonly OptionalPatch Optional = new OptionalPatch(
            typeof(StuckInVoxelPatch),
            () => Config.Enabled && Config.PushGridsOutOfVoxels
        );

        private const float TouchDepth = 0.05f;
        private const int ForgetTicks = 60;
        private const int CheckTicks = 10;
        private const int StuckChecks = 3;
        private const int SampledBlocks = 64;
        private const int InsideShare = 20;
        private const double StepMeters = 0.5;
        private const int ApartTicks = 5;
        private const int MaxMoveTicks = 600;

        private struct Touch
        {
            public MyCubeGrid Grid;
            public MyVoxelBase Voxel;
        }

        private sealed class Stuck
        {
            public MyCubeGrid Grid;
            public MyVoxelBase Voxel;
            public long LastTouch;
            public long NextCheck;
            public int InsideChecks;
            public bool Moving;
            public int MoveTicks;
            public Vector3D Step;
        }

        private static readonly Dictionary<long, Stuck> Stucks = new Dictionary<long, Stuck>();

        public static bool ContactPoint(
            MyCubeGrid grid,
            MyVoxelBase voxel,
            Vector3D contact,
            Vector3 normal,
            float depth
        )
        {
            if (!Optional.Prepare())
                return false;

            if (depth <= TouchDepth)
                return false;

            var key = grid.EntityId;
            if (!Stucks.TryGetValue(key, out var stuck))
            {
                stuck = new Stuck { Grid = grid, Voxel = voxel };
                Stucks[key] = stuck;
            }

        public static void Update()
        {
            if (!Optional.Prepare())
            {
                Stucks.Clear();
                return;
            }

            var tick = Common.Plugin.Tick;
            var toRemove = new List<long>();
            foreach (var kv in Stucks)
            {
                var stuck = kv.Value;

                if (tick - stuck.LastTouch > ForgetTicks)
                {
                    toRemove.Add(kv.Key);
                    continue;
                }

                if (!stuck.Moving)
                {
                    if (tick < stuck.NextCheck)
                        continue;

                    stuck.NextCheck = tick + CheckTicks;
                    if (!IsStuck(stuck.Grid, stuck.Voxel))
                    {
                        stuck.InsideChecks = 0;
                        continue;
                    }

                    if (++stuck.InsideChecks < StuckChecks)
                        continue;

                    if (!Start(stuck))
                    {
                        toRemove.Add(kv.Key);
                        continue;
                    }
                }

                var meters = stuck.MoveTicks * StepMeters;
                if (
                    tick - stuck.LastTouch >= ApartTicks
                    && CountInside(stuck.Grid, stuck.Voxel, false).Inside == 0
                )
                {
                    StuckGridsPatch.Stop(stuck.Grid, stuck.Step);
                    Log.Info(
                        $"Pushed grid {StuckGridsPatch.Name(stuck.Grid)} out of {Name(stuck.Voxel)}, moved it {meters:F1} m"
                    );
                    toRemove.Add(kv.Key);
                    continue;
                }

                if (stuck.MoveTicks >= MaxMoveTicks)
                {
                    StuckGridsPatch.Stop(stuck.Grid, stuck.Step);
                    Log.Warning(
                        $"Could not push grid {StuckGridsPatch.Name(stuck.Grid)} out of {Name(stuck.Voxel)}, gave up after moving it {meters:F1} m"
                    );
                    toRemove.Add(kv.Key);
                    continue;
                }

                StuckGridsPatch.Move(stuck.Grid, stuck.Step);
                stuck.MoveTicks++;
            }

            foreach (var key in toRemove)
                Stucks.Remove(key);
        }

        private static bool Start(Stuck stuck)
        {
            var grid = stuck.Grid;
            if (StuckGridsPatch.IsAnchored(grid))
                return false;

        private static bool IsStuck(MyCubeGrid grid, MyVoxelBase voxel)
        {
            var (sampled, inside) = CountInside(grid, voxel, true);
            return inside > 0 && inside * InsideShare >= sampled;
        }

        private static (int Sampled, int Inside) CountInside(
            MyCubeGrid grid,
            MyVoxelBase voxel,
            bool buried
        )
        {
            var matrix = grid.WorldMatrix;
            var half = new Vector3D(grid.GridSize / 2);
            var blocks = grid.GetBlocks();
            var stride = blocks.Count / SampledBlocks + 1;
            int index = 0, sampled = 0, inside = 0;
            foreach (var block in blocks)
            {
                if (index++ % stride != 0)
                    continue;

                block.ComputeWorldCenter(out var point);
                sampled++;
                if (!voxel.IsAnyOfPointInside(point))
                    continue;

                var box = new BoundingBoxD(
                    (Vector3D)block.Min * grid.GridSize - half,
                    (Vector3D)block.Max * grid.GridSize + half
                );
                if (!buried || voxel.AreAllAabbCornersInside(ref matrix, box))
                    inside++;
            }

            return (sampled, inside);
        }

        private static string Name(MyVoxelBase voxel) =>
            $"\"{voxel.StorageName}\" ({voxel.EntityId})";
    }
}
            foreach (var other in Stucks.Values)
            {
                if (other.Moving && MyCubeGridGroups.Static.Physical.HasSameGroup(grid, other.Grid))
                    return false;
            }

            var direction =
                grid.PositionComp.WorldAABB.Center - stuck.Voxel.PositionComp.WorldAABB.Center;
            if (direction.LengthSquared() < 1e-6)
                direction = grid.WorldMatrix.Up;

            stuck.Step = Vector3D.Normalize(direction) * StepMeters;
            stuck.Moving = true;
            Log.Info(
                $"Grid {StuckGridsPatch.Name(grid)} is stuck inside {Name(stuck.Voxel)}, pushing it out"
            );
            return true;
        }
            stuck.LastTouch = Common.Plugin.Tick;
            stuck.Voxel = voxel;
            return false;
        }