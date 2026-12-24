using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace UniversalSensitivity
{
    // Every action slowdown funnels through one field. The state machine stamps StateSensitivity onto the
    // active movement state as you sprint, jump, crouch or go prone, stamina scales it again mid-sprint,
    // and ClampRotation multiplies it into the look delta. Gear and scope sensitivity ride a separate path
    // (Player.GetRotationMultiplier), so pinning the state multiplier removes the action penalties and
    // nothing else. Written every call because nearly every state re-stamps the field on entry.
    internal sealed class StateSensitivityPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(MovementState), nameof(MovementState.ClampRotation));

        [PatchPrefix]
        private static void Prefix(MovementState __instance)
        {
            // Bots and Fika's observed players run their rotation through the same states.
            var ctx = __instance.MovementContext;
            if (ctx == null) return;
            var player = ctx._player;
            if (player == null || !player.IsYourPlayer) return;

            __instance.StateSensitivity = 1f;

            // The jump states also carry a per-frame turn cap stamped from the animator: slow drags fit
            // under it, fast swipes get truncated to it, which reads as sensitivity dropping the harder
            // you flick. 99 is the container default the unclamped states run. Left alone everywhere
            // else — mounting a weapon clamps for a reason.
            if (__instance is JumpPlayerState || __instance is JumpLandingState)
                __instance.RotationSpeedClamp = 99f;
        }
    }

    // Sprinting also lerps the state sensitivity and the turn clamp down as stamina drains. The pin above
    // already eats the sensitivity half every frame; skipping the whole call keeps the clamp from sagging
    // too, so turning mid-sprint feels like turning while standing.
    internal sealed class SprintDrainPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(MovementContext), nameof(MovementContext.UpdateStateValues));

        [PatchPrefix]
        private static bool Prefix(MovementContext __instance)
        {
            var player = __instance._player;
            return player == null || !player.IsYourPlayer;
        }
    }

    // Free look never consults sensitivity at all: Player.Look pushes raw mouse deltas into the head
    // accumulator at a hardwired speed. Scaling the deltas by the multiplier normal look uses brings
    // alt-look in line with everything else, and the 3x on top is what makes it usable — on your
    // sensitivity alone the head crawls. Guarded to your player; bots steer their heads through here too.
    internal sealed class FreeLookPatch : ModulePatch
    {
        private const float Scale = 3f;

        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(Player), nameof(Player.Look));

        [PatchPrefix]
        private static void Prefix(Player __instance, ref float deltaLookY, ref float deltaLookX)
        {
            if (!__instance.IsYourPlayer) return;

            float k = __instance.GetRotationMultiplier() * Scale;
            deltaLookY *= k;
            deltaLookX *= k;
        }
    }

    // Airborne is the one state where the body doesn't take your yaw outright: the jump state's rotation
    // pass chases the camera through a lerp (TRANSFORM_ROTATION_LERP_SPEED), which reads as input lag no
    // matter what the sensitivity says. Snapping the remainder after that pass makes an airborne turn land
    // the same frame it was made. The jump itself — height, takeoff delay, the overweight penalty — runs
    // in the state's motion half and stays untouched. Run and the pose transitions share the same lerp
    // constant but never read as laggy, so only the jump state gets corrected.
    internal sealed class AirTurnPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(JumpPlayerState), nameof(JumpPlayerState.ApplyMovementAndRotation));

        [PatchPostfix]
        private static void Postfix(JumpPlayerState __instance)
        {
            var ctx = __instance.MovementContext;
            if (ctx == null) return;
            var player = ctx._player;
            if (player == null || !player.IsYourPlayer) return;

            ctx.ApplyRotation(Quaternion.AngleAxis(ctx.Yaw, Vector3.up));
        }
    }
}
