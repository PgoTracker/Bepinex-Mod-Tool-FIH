# New Users

Use this setup if you do not have BepInEx in Flipping is Hard.

1. Close the game.
2. Copy the contents of **New Users** into the game folder containing `Flipping is Hard.exe`. The `BepInEx` folder and `winhttp.dll` should sit next to the game executable.
3. Launch the game and open **Mods** from the main menu. Allow extra time on the first launch while BepInEx generates the game references.

The included .NET SDK is used to build mods from source. If you already have a working BepInEx install, use the [Existing Users add-on](../Existing%20Users/) instead.

ScriptEngine 0.2.2 for Flipping is Hard prepares scripts in the background and reloads only changed groups. Mods in the same package or linked by declared dependencies reload together. Plugin callbacks still run on the game thread and can briefly pause play. Full reload has no default shortcut. ScriptEngine ignores F6 even in older configs. You can assign another key using ReloadKey. Menu actions and automatic file reloads still work.

## Loader updates

This package includes FIH Mod Loader 0.5.4 and startup patcher 0.5.0. Install both together with the game closed. For future updates, open **Mods > Updates**, click **Check updates**, select **Update loader** on the teal row, then restart the game. You can cancel before restarting. The updater verifies signed menu and ScriptEngine packages. Changes to the startup patcher still require manual installation.
