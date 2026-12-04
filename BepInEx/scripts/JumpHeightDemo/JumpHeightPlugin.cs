using System;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using EHS;
using HarmonyLib;

namespace FihJumpHeightDemo;

[BepInPlugin(PluginId, "FIH Jump Height Demo", "1.0.0")]
public sealed class JumpHeightPlugin : BasePlugin
{
    private const string PluginId = "local.fih.jumpheightdemo";

    // Change this value and rebuild while the game is running.
    private const float VerticalForceMultiplier = 1f;

    private static ManualLogSource? _jumpLog;
    private Harmony? _harmony;

    public override void Load()
    {
        _jumpLog = Log;
        _harmony = new Harmony(PluginId);
        _harmony.CreateClassProcessor(typeof(JumpPatch)).Patch();
        Log.LogInfo($"Jump demo active at {VerticalForceMultiplier:0.00}x vertical force.");
    }

    public override bool Unload()
    {
        _harmony?.UnpatchSelf();
        _harmony = null;
        _jumpLog = null;
        return true;
    }

    [HarmonyPatch(typeof(PlayerMovementJump), "ActivateJump")]
    private static class JumpPatch
    {
        private static void Prefix(PlayerMovementJump __instance, out JumpState? __state)
        {
            __state = null;
            var localPlayer = PlayerRef.LocalPlayer;
            if (localPlayer == null || localPlayer.MovementJump != __instance)
                return;

            var settings = __instance.settings;
            if (settings == null)
                return;

            __state = new JumpState(settings, __instance.LastJumpTime);
            try
            {
                settings.jumpVerticalForce = __state.VerticalForce * VerticalForceMultiplier;
                settings.jumpNoInputVerticalForce = __state.NoInputForce * VerticalForceMultiplier;
            }
            catch
            {
                __state.Restore();
                throw;
            }
        }

        private static Exception? Finalizer(PlayerMovementJump __instance, JumpState? __state, Exception? __exception)
        {
            if (__state == null)
                return __exception;

            __state.Restore();
            if (__exception == null && __instance.LastJumpTime != __state.PriorJumpTime)
            {
                _jumpLog?.LogInfo(
                    $"Local jump at {VerticalForceMultiplier:0.00}x. " +
                    $"Vertical force {__state.VerticalForce:0.##} -> {__state.VerticalForce * VerticalForceMultiplier:0.##}; " +
                    $"standing jump {__state.NoInputForce:0.##} -> {__state.NoInputForce * VerticalForceMultiplier:0.##}.");
            }

            return __exception;
        }
    }

    private sealed class JumpState
    {
        private readonly PlayerSettingsSO _settings;

        public JumpState(PlayerSettingsSO settings, float priorJumpTime)
        {
            _settings = settings;
            VerticalForce = settings.jumpVerticalForce;
            NoInputForce = settings.jumpNoInputVerticalForce;
            PriorJumpTime = priorJumpTime;
        }

        public float VerticalForce { get; }
        public float NoInputForce { get; }
        public float PriorJumpTime { get; }

        public void Restore()
        {
            _settings.jumpVerticalForce = VerticalForce;
            _settings.jumpNoInputVerticalForce = NoInputForce;
        }
    }
}
