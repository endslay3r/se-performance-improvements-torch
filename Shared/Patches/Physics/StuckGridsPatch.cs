using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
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
    // Pushes apart two grids stuck inside each other after a collision (SE-753).
    //
    // A ship rammed into a station in a safe zone without damage can end up with blocks inside
    // the station. No block breaks, so nothing lets the grids come apart, and Havok keeps
    // solving the penetration on every step, costing most of the simulation speed for as long
    // as it lasts. Large collisions elsewhere can do the same for a while.
    //
    // Only the server moves the grids, the clients follow through the usual position replication.
    [SuppressMessage("ReSharper", "UnusedType.Global")]
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    [HarmonyPatch(typeof(MyGridPhysics))]
    public static class StuckGridsPatch
    {
        private static IPluginConfig Config => Common.Config;
        private static IPluginLogger Log => Common.Logger;

        // Applied only while the option is on, see OptionalPatch
        private static readonly OptionalPatch Optional = new OptionalPatch(
            typeof(StuckGridsPatch),
            () => Config.Enabled && Config.SeparateStuckGrids
        );

        private const float StuckDepth = 0.5f;
        private const float TouchDepth = 0.05f;
        private const int StuckTicks = 60;
        private const int ForgetTicks = 30;
        private const double StepMeters = 0.5;
        private const int ApartTicks = 5;
        private const int MaxMoveTicks = 600;

        private struct Touch
        {
            public MyCubeGrid A;
            public MyCubeGrid B;
            public Vector3D Sum;
            public Vector3 Normals;
            public int Count;
            public float Deepest;
        }

        private sealed class Pair
        {
            public MyCubeGrid A;
            public MyCubeGrid B;
            public int DeepTicks;
            public long LastDeep;
            public long LastTouch;
            public Vector3D Center;
            public Vector3 Normal;
            public bool Separating;
            public int MoveTicks;
            public Vector3D StepA;
            public Vector3D StepB;
        }

        private static readonly Dictionary<long, Pair> Pairs = new Dictionary<long, Pair>();
        private static readonly HashSet<MyCubeGrid> Moving = new HashSet<MyCubeGrid>();

        public static bool ContactPoint(
            MyCubeGrid a,
            MyCubeGrid b,
            Vector3D contact,
            Vector3 normal,
            float depth
        )
        {
            if (!Optional.Prepare())
                return false;

            var key = Key(a, b);
            if (!Pairs.TryGetValue(key, out var pair))
            {
                pair = new Pair { A = a, B = b };
                Pairs[key] = pair;
            }

            if (depth > StuckDepth)
            {
                pair.DeepTicks++;
                pair.LastDeep = Common.Plugin.Tick;
                pair.Sum += contact;
        public static void Update()
        {
            if (!Optional.Prepare())
            {
                Pairs.Clear();
                Moving.Clear();
                return;
            }

            var tick = Common.Plugin.Tick;
            var toRemove = new List<long>();
            foreach (var kv in Pairs)
            {
                var pair = kv.Value;
                if (tick - pair.LastDeep > ForgetTicks && tick - pair.LastTouch > ForgetTicks)
                {
                    toRemove.Add(kv.Key);
                    continue;
                }

                if (pair.DeepTicks >= StuckTicks)
                {
                    var staysA = IsAnchored(pair.A);
                    var staysB = IsAnchored(pair.B);
                    if (staysA && staysB)
                    {
                        toRemove.Add(kv.Key);
                        continue;
                    }

                    if (Moving.Any(other => Moves(other, pair.A) || Moves(other, pair.B)))
                    {
                        toRemove.Add(kv.Key);
                        continue;
                    }

                    var massA = staysA ? 0 : MyGridPhysicalGroupData.GetGroupSharedProperties(pair.A, false).Mass;
                    var massB = staysB ? 0 : MyGridPhysicalGroupData.GetGroupSharedProperties(pair.B, false).Mass;
                    var shareA =
                        staysA ? 0f
                        : staysB ? 1f
                        : massA + massB > 0 ? massB / (massA + massB)
                        : 0.5f;
                    pair.StepA = Away(pair.A, pair.B, pair.Center, pair.Normal) * (StepMeters * shareA);
                    pair.StepB = Away(pair.B, pair.A, pair.Center, -pair.Normal) * (StepMeters * (1 - shareA));
                    pair.Separating = true;
                    Moving.Add(pair.A);
                    Moving.Add(pair.B);
                    Log.Info($"Grids {Name(pair.A)} and {Name(pair.B)} are stuck inside each other, separating them");
                }

                if (pair.Separating)
                {
                    pair.MoveTicks++;
                    if (pair.MoveTicks >= ApartTicks)
                    {
                        if (pair.StepA != Vector3D.Zero)
                            Stop(pair.A, pair.StepA);
                        if (pair.StepB != Vector3D.Zero)
                            Stop(pair.B, pair.StepB);
                        pair.Separating = false;
                        pair.MoveTicks = 0;
                        Moving.Remove(pair.A);
                        Moving.Remove(pair.B);
                        toRemove.Add(kv.Key);
                    }
                    else
                    {
                        Move(pair.A, pair.StepA);
                        Move(pair.B, pair.StepB);
                    }
                }

                if (pair.MoveTicks >= MaxMoveTicks)
                {
                    if (pair.StepA != Vector3D.Zero)
                        Stop(pair.A, pair.StepA);
                    if (pair.StepB != Vector3D.Zero)
                        Stop(pair.B, pair.StepB);
                    pair.Separating = false;
                    pair.MoveTicks = 0;
                    Moving.Remove(pair.A);
                    Moving.Remove(pair.B);
                    toRemove.Add(kv.Key);
                    Log.Warning($"Could not separate grids {Name(pair.A)} and {Name(pair.B)}, gave up");
                }
            }

            foreach (var key in toRemove)
                Pairs.Remove(key);
        }

        private static long Key(MyCubeGrid a, MyCubeGrid b)
        {
            var idA = a.EntityId;
            var idB = b.EntityId;
            return idA < idB ? (idA << 32) | (uint)idB : (idB << 32) | (uint)idA;
        }
                pair.Normals += normal;
                pair.Count++;
        internal static bool IsAnchored(MyCubeGrid grid)
        {
            return grid.IsStatic
                || MyCubeGridGroups.Static.Physical.GetGroup(grid)
                    .Nodes.Any(node => node.NodeData.IsStatic);
        }

        private static bool Moves(Pair pair, MyCubeGrid grid) =>
            pair.StepA != Vector3D.Zero
                && MyCubeGridGroups.Static.Physical.HasSameGroup(pair.A, grid)
            || pair.StepB != Vector3D.Zero
                && MyCubeGridGroups.Static.Physical.HasSameGroup(pair.B, grid);

        private static Vector3D Away(
            MyCubeGrid grid,
            MyCubeGrid other,
            Vector3D center,
            Vector3 normal
        )
        {
            var own = grid.PositionComp.WorldAABB.Center;
            var direction = own - center;
            var near = Math.Min(1, 0.25 * grid.PositionComp.WorldVolume.Radius);
            if (direction.LengthSquared() < near * near)
                direction =
                    normal.LengthSquared() > 0.25f
                        ? (Vector3D)normal
                        : own - other.PositionComp.WorldAABB.Center;
            if (direction.LengthSquared() < 1e-6)
                direction = grid.WorldMatrix.Up;
            return Vector3D.Normalize(direction);
        }

        internal static void Move(MyCubeGrid grid, Vector3D step)
        {
            if (step == Vector3D.Zero)
                return;

            var matrix = grid.WorldMatrix;
            matrix.Translation += step;
            grid.Teleport(matrix);
            Stop(grid, step);
        }

        internal static void Stop(MyCubeGrid grid, Vector3D step)
        {
            if (step == Vector3D.Zero)
                return;

            foreach (var node in MyCubeGridGroups.Static.Physical.GetGroup(grid).Nodes)
            {
                var physics = node.NodeData.Physics;
                if (physics == null)
                    continue;

                physics.LinearVelocity = Vector3.Zero;
                physics.AngularVelocity = Vector3.Zero;
            }
        }

        internal static string Name(MyCubeGrid grid) => $"\"{grid.DisplayName}\" ({grid.EntityId})";
    }
}
                if (pair.DeepTicks == 1)
                    pair.Center = contact;
                else
                    pair.Center = pair.Sum / pair.Count;
            }
            else if (depth > TouchDepth)
            {
                pair.LastTouch = Common.Plugin.Tick;
            }

            return false;
        }