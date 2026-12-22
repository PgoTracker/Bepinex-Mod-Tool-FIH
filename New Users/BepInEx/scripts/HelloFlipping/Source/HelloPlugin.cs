// In these comments, "Mod Loader" means BepInEx. The code still uses the
// real library names so C# can find them.
//
// "using" lets us write a short name like Exception instead of System.Exception.
// Each using line ends with a semicolon. A semicolon usually marks the end of
// an instruction. Lines beginning with // are notes for people reading the code.

using System;                 // Lets us use Exception, C#'s way to describe an error.
using BepInEx;                 // Gives us the label that tells the Mod Loader about our mod.
using BepInEx.Unity.IL2CPP;    // Gives us BasePlugin, the starting point for our mod.
using EHS;                    // Gives us types from Flipping is Hard, like PlayerRef.
using HarmonyLib;             // Gives us Harmony, which hooks into the game's jump code.

// A namespace is a named group. The braces below show what belongs to it.
namespace HelloFlipping
{
    // Square brackets add a note that another tool can read. Here the Mod
    // Loader reads the mod ID, display name, and version from left to right.
    // The commas separate those values. Quotation marks surround text.

    [BepInPlugin(ModId, "Hello Flipping", "1.2.1")]

    // A class groups values and instructions that belong together. The colon
    // means our class starts with the tools in BasePlugin. public lets the Mod Loader see this
    // class. sealed stops other classes from
    // building on top of HelloPlugin.

    public sealed class HelloPlugin : BasePlugin
    {
        // Start here. Try changing 2.50f to 1.10f and rebuilding.
        // float is a type of number that can have a decimal part. The f at the
        // end tells C# this number is a float. const means the value is fixed
        // in this build. 2.50 means 150% more upward force. 1.0 uses the game's
        // original force. The game's physics still decides how high you go.

        private const float JumpForceMultiplier = 2.50f;

        // string means text. Keep the ID the same across builds so the loader
        // still recognizes this as the same mod.

        private const string ModId = "fih.examples.helloflipping";

        // A field is a value the class keeps around. private means only code
        // inside this class can access it directly. The _ in _harmony is a
        // naming habit that helps us spot a private field. It has no special
        // meaning to C# here. We keep Harmony so Unload can undo its changes.

        private Harmony _harmony;
        private ActiveLabel _activeLabel;

        // A method is a named set of instructions. ScriptEngine calls Load
        // when the mod starts. override lets us write what Load does for this mod.
        // void means it sends no answer back. The empty () means the caller
        // does not have to pass any values in.

        public override void Load()
        {
            // new creates a Harmony object. ModId tells Harmony who owns the
            // changes it makes. A single = stores the value on its right.

            _harmony = new Harmony(ModId);

            // A dot reaches something on the value to its left. typeof picks out
            // the class itself so Harmony can read the square-bracket label on
            // JumpPatch. Patch() then hooks our methods into the game.

            _harmony.CreateClassProcessor(typeof(JumpPatch)).Patch();

            _activeLabel = new ActiveLabel();
            _activeLabel.Show($"Hello Flipping active ({JumpForceMultiplier:0.00}× jump force)");

            // The $ lets us put a value inside a string with { }. The :0.00
            // displays the number with two decimal places, such as 2.50.

            Log.LogMessage($"Hello Flipping loaded at {JumpForceMultiplier:0.00}x upward force.");
        }

        // ScriptEngine calls Unload before switching the mod off or replacing it.
        // bool means the answer is either true or false. true means we handled cleanup.

        public override bool Unload()
        {
            // ?. only calls UnpatchSelf when _harmony exists. null means this
            // field no longer points at an object.

            _activeLabel?.Hide();
            _activeLabel = null;
            _harmony?.UnpatchSelf();
            _harmony = null;
            return true;
        }

        // This label tells Harmony where to run our code. The game's
        // PlayerMovementJump class calls ActivateJump to try starting a jump.

        [HarmonyPatch(typeof(PlayerMovementJump), "ActivateJump")]

        // static means Harmony can use these instructions without creating a
        // JumpPatch object. The saved settings below belong to one jump.

        private static class JumpPatch
        {
            // Prefix runs before the game uses the jump settings. __instance
            // is the jump controller for this call. Unlike _harmony, the two
            // underscores in __instance and __state matter. Harmony looks for
            // those exact names. out lets us pass saved settings back to Harmony,
            // which can then hand them to Finalizer.

            private static void Prefix(PlayerMovementJump __instance, out JumpSettings __state)
            {
                // Start with nothing saved. If there is no jump to change, Finalizer
                // will have nothing to restore.
                __state = null;

                // var means C# works out the type from the right side. player
                // is a local variable, so it only exists inside this method.

                var player = PlayerRef.LocalPlayer;

                // if asks a question. == checks whether two values match,
                // and != checks whether they differ. || means "or". C# checks
                // the left side first and skips the right side if the left
                // is already true. That means we never try to look up MovementJump
                // when there is no local player. return leaves Prefix early.

                if (player == null || player.MovementJump != __instance)
                    return;

                // settings points to the game object's settings. It does not
                // make a copy. The braces below try a change to that object,
                // so we save the original numbers before writing to it.

                var settings = __instance.settings;
                if (settings == null)
                    return;

                // new makes one small object to hold the original numbers.
                // The game has one upward force for a moving jump and another
                // for a jump with no movement input. Change both so either works.

                var original = new JumpSettings(settings);
                try
                {
                    // * means multiply. C# works out the right-hand side
                    // first and stores the result back in the game setting.

                    settings.jumpVerticalForce = settings.jumpVerticalForce * JumpForceMultiplier;
                    settings.jumpNoInputVerticalForce = settings.jumpNoInputVerticalForce * JumpForceMultiplier;
                    __state = original;
                }
                catch
                {
                    // If a line in try fails, catch runs. Restore both settings
                    // in case the first write succeeded. throw passes the same
                    // error along so it can still be reported.

                    original.Restore();
                    throw;
                }
            }

            // Finalizer runs after the game's method, even if the game hits an
            // error. The game has used the higher values by now. Putting the
            // originals back means the next jump starts from the normal settings.
            // We return __exception unchanged so Harmony keeps the game's error
            // if there was one. If no error happened, that value is null.

            private static Exception Finalizer(JumpSettings __state, Exception __exception)
            {
                // ?. skips Restore when Prefix made no changes and saved nothing.

                __state?.Restore();
                return __exception;
            }
        }

        // This class remembers the settings for one call to the jump method.
        // readonly lets us fill a field when the object is made, then stops us
        // from assigning a different value to that field later.

        private sealed class JumpSettings
        {
            private readonly PlayerSettingsSO _settings;
            private readonly float _movingForce;
            private readonly float _standingForce;

            // A constructor has the same name as its class and runs when we
            // use new. Unlike a method such as Load, it has no return type
            // before its name. Prefix gives it the game settings to remember.

            public JumpSettings(PlayerSettingsSO settings)
            {
                // Remember where the game keeps its settings and copy both numbers.

                _settings = settings;
                _movingForce = settings.jumpVerticalForce;
                _standingForce = settings.jumpNoInputVerticalForce;
            }

            // Write the saved numbers back into the same game object.

            public void Restore()
            {
                _settings.jumpVerticalForce = _movingForce;
                _settings.jumpNoInputVerticalForce = _standingForce;
            }
        }
    }
}
