using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;
using Sandbox.Engine.Physics;
using Sandbox.Game.Entities;
using Sandbox.Game.Entities.Cube;
using Sandbox.Game.EntityComponents;
using Sandbox.Game.GameSystems;
using Sandbox.Game.Multiplayer;
using Sandbox.Game.World;
using Sandbox.ModAPI.Ingame;
using Shared.Config;
using Shared.Plugin;
using Shared.Tools;
using VRageMath;

namespace Shared.Patches
{
    // Keeps ships joined by a locked connector from fighting each other (SE-798): of the ships
    // that are not flown, only the strongest keeps slowing the group down.
    //
    // Nothing here changes a ship's settings. Every second the rule is worked out from what is
    // connected and flown at that moment, and the two sets below only change how the thrust and
    // gyro code reads those settings. Only the server runs the rule.
    [SuppressMessage("ReSharper", "UnusedType.Global")]
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    [SuppressMessage("ReSharper", "InconsistentNaming")]
    [HarmonyPatch]
    public static class ConnectedShipsPatch
    {
        private static IPluginConfig Config => Common.Config;

        private const int UpdateTicks = 60;
        private const float RestSpeed = 1f;
        private const float RestSpin = 0.05f;
        private const float LiftMargin = 1.5f;

        private static readonly HashSet<MyShipConnector> Links = new HashSet<MyShipConnector>();
        private static bool dirty;
        private static HashSet<MyCubeGrid> quietThrusters = new HashSet<MyCubeGrid>();
        private static HashSet<MyCubeGrid> quietGyros = new HashSet<MyCubeGrid>();

        public static bool IsThrustQuiet(MyCubeGrid grid) => quietThrusters.Contains(grid);
        public static bool IsGyroQuiet(MyCubeGrid grid) => quietGyros.Contains(grid);

        private static readonly OptionalPatch Patch = new OptionalPatch(
            typeof(ConnectedShipsPatch),
            () => Config.Enabled && Config.CalmConnectedShips
        );

        public static void Configure() => Patch.Update();

        public static void Update()
        {
            Patch.Update();

            if (!Config.Enabled || !Config.CalmConnectedShips || !Sync.IsServer)
            {
                quietThrusters = new HashSet<MyCubeGrid>();
                quietGyros = new HashSet<MyCubeGrid>();
                return;
            }

            var tick = Common.Plugin.Tick;
            if (tick % UpdateTicks != 0)
                return;

            dirty = false;
            Recompute();
        }
        private static void Recompute()
        {
            Links.Clear();
            foreach (var connector in MyEntities.GetEntities().OfType<MyShipConnector>())
            {
                if (connector.IsConnected && connector.IsLocked)
                    Links.Add(connector);
            }

            var visited = new HashSet<MyCubeGrid>();
            var groups = new List<List<MyCubeGrid>>();
            foreach (var grid in MyEntities.GetEntities().OfType<MyCubeGrid>())
            {
                if (visited.Contains(grid))
                    continue;

                var group = new List<MyCubeGrid>();
                CollectGroup(grid, group, visited);
                if (group.Count > 0)
                    groups.Add(group);
            }

            quietThrusters = new HashSet<MyCubeGrid>();
            quietGyros = new HashSet<MyCubeGrid>();
            foreach (var group in groups)
            {
                if (group.Count <= 1)
                    continue;

                var notFlown = group.Where(g => !IsFlown(g)).ToList();
                if (notFlown.Count == 0)
                    continue;

                var strongest = notFlown.OrderByDescending(TotalThrust).First();
                if (TotalThrust(strongest) < LiftMargin)
                    continue;

                foreach (var grid in notFlown)
                {
                    if (grid == strongest)
                        continue;
                    quietThrusters.Add(grid);
                    quietGyros.Add(grid);
                }
            }
        }

        private static void CollectGroup(MyCubeGrid grid, List<MyCubeGrid> group, HashSet<MyCubeGrid> visited)
        {
            if (visited.Contains(grid))
                return;
            visited.Add(grid);
            group.Add(grid);

            foreach (var connector in grid.Components.Get<MyShipConnector>())
            {
                if (connector.IsConnected && connector.IsLocked)
                {
                    var other = connector.OtherConnector;
                    if (other != null && other.CubeGrid != grid)
                        CollectGroup(other.CubeGrid, group, visited);
                }
            }
        }

        private static bool IsFlown(MyCubeGrid grid)
        {
            var controller = grid.Components.Get<MyShipController>();
            return controller != null && controller.IsPilotPresent;
        }

        private static float TotalThrust(MyCubeGrid grid)
        {
            var thrust = grid.Components.Get<MyEntityThrustComponent>();
            return thrust?.MaxTotalThrust ?? 0f;
        }
        private static bool DampenersActive(MyEntityThrustComponent thrusters)
        {
            return thrusters.DampenersEnabled
                && !(thrusters.Entity is MyCubeGrid grid && IsThrustQuiet(grid));
        }

        private static IEnumerable<CodeInstruction> ReadDampenersActive(
            IEnumerable<CodeInstruction> instructions
        )
        {
            var getter = AccessTools.PropertyGetter(
                typeof(MyEntityThrustComponent),
                nameof(MyEntityThrustComponent.DampenersEnabled)
            );
            var replacement = AccessTools.DeclaredMethod(
                typeof(ConnectedShipsPatch),
                nameof(DampenersActive)
            );
            var replaced = 0;
            foreach (var instruction in instructions)
            {
                if (instruction.Calls(getter))
                {
                    instruction.opcode = OpCodes.Call;
                    instruction.operand = replacement;
                    replaced++;
                }
                yield return instruction;
            }

            if (replaced == 0)
                throw new InvalidOperationException("No DampenersEnabled read found");
        }

        [HarmonyPatch]
        private static class HotPaths
        {
            public static readonly OptionalPatch Optional = new OptionalPatch(
                typeof(HotPaths),
                () => Config.Enabled && Config.CalmConnectedShips
            );

            private static bool Prepare() => Optional.Prepare();

            [HarmonyTranspiler]
            [HarmonyPatch(typeof(MyEntityThrustComponent), "ComputeBaseThrust")]
            [EnsureCode("bc342d2d")]
            private static IEnumerable<CodeInstruction> ComputeBaseThrustTranspiler(
                IEnumerable<CodeInstruction> instructions
            ) => ReadDampenersActive(instructions);

            [HarmonyTranspiler]
            [HarmonyPatch(typeof(MyThrusterBlockThrustComponent), "CalculateMass")]
            [EnsureCode("0e541b01")]
            private static IEnumerable<CodeInstruction> CalculateMassTranspiler(
                IEnumerable<CodeInstruction> instructions
            ) => ReadDampenersActive(instructions);

            [HarmonyPrefix]
            [HarmonyPatch(typeof(MyGridGyroSystem), "UpdateGyros")]
            [EnsureCode("47215809")]
            private static bool UpdateGyrosPrefix(MyGridGyroSystem __instance)
            {
                var grid = __instance.Grid;
                var physics = grid.Physics;
                if (
                    !IsGyroQuiet(grid)
                    || physics == null
                    || Vector3.IsZero(physics.AngularVelocity, 0.001f)
                    || !Vector3.IsZero(__instance.ControlTorque, 0.001f)
                )
                    return true;

                __instance.SlowdownTorque = Vector3.Zero;
                __instance.Torque = Vector3.Zero;
                return false;
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(MyShipConnector), "WeldInternal")]
        [EnsureCode("182d4293")]
        private static void WeldInternalPostfix(MyShipConnector __instance)
        {
            Links.Add(__instance);
            dirty = true;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(MyShipConnector), "RemoveLinks")]
        [EnsureCode("c290f6ca")]
        private static void RemoveLinksPostfix() => dirty = true;
    }
}