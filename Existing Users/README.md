# Existing Users

Use the [Windows installer](https://github.com/PgoTracker/Bepinex-Mod-Tool-FIH/releases/latest/download/FIH-Mod-Loader-Setup.exe) to set up the mod loader.

The add-on includes ScriptEngine, the Mods Menu, the startup patcher, and the working ScriptEngine config. It also includes the Hello Flipping example with 2.50× jump force and a top-left active label, its C# source, and build-and-reload scripts. ScriptEngine loads the example on startup. Use **Mods → Installed** to disable it if you want the default jump height. A local .NET SDK is needed only if you want to rebuild it.


ScriptEngine 0.2.2 for Flipping is Hard prepares scripts in the background and reloads only changed groups. Mods in the same package or linked by declared dependencies reload together. Plugin callbacks still run on the game thread and can briefly pause play. Full reload has no default shortcut. ScriptEngine ignores F6 even in older configs. You can assign another key using ReloadKey. Menu actions and automatic file reloads still work.

## Loader updates

This package includes FIH Mod Loader 0.5.5 and startup patcher 0.5.0. For future updates, open **Mods > Updates**, click **Check updates**, select **Update loader** on the teal row, then restart the game. You can cancel before restarting. The updater verifies signed menu and ScriptEngine packages. Changes to the startup patcher still require manual installation.
