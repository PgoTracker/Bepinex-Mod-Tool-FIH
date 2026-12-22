# Hello Flipping

Hello Flipping increases upward jump force to **2.50×** and shows an active message in the top-left corner. The game’s physics determines how high each jump goes.

Use **Mods → Installed** to enable or disable the example. Disabling it removes the label and restores normal jump force without restarting when ScriptEngine can reload the active mods.

Read `Source/HelloPlugin.cs` for the Harmony patch and `Source/ActiveLabel.cs` for the UI. Both files explain how the mod cleans up on unload. To try a different multiplier, edit `JumpForceMultiplier` and run **Build and Reload.cmd**. Building requires a .NET SDK.
