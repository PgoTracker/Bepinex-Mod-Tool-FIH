# Existing Users

This add-on requires a working BepInEx 6 IL2CPP install for Flipping is Hard.

1. Close the game. Back up customized ScriptEngine and Doorstop configs before extracting the ZIP.
2. Extract the [existing-install add-on ZIP](FIH-Mods-Menu-Existing-BepInEx-Addon.zip) into the folder containing `Flipping is Hard.exe`, merging its `BepInEx` folder with yours.
3. The ZIP includes `doorstop_config.ini` beside the game executable. If yours is customized, skip overwriting it and change only `ignore_disable_switch = true` under `[General]`. Doorstop ignores the `DOORSTOP_DISABLE` environment variable with this setting. If you rely on that variable to disable mods, use `ignore_disable_switch = false` instead.
4. Launch the game and open **Mods** from the main menu.

The add-on includes ScriptEngine, the Mods Menu, the startup patcher, and the working ScriptEngine config. It also includes the Hello Flipping jump-height example, its C# source, and build-and-reload scripts. ScriptEngine loads the example on startup. Use **Mods → Installed** to disable it if you want the default jump height. A local .NET SDK is needed only if you want to rebuild it.

The add-on also includes **Reloadable UI Example**, a blue panel that demonstrates clean UI removal on unload. You can disable either example under **Mods → Installed**.

ScriptEngine 0.2.2 for Flipping is Hard prepares scripts in the background and reloads only changed groups. Mods in the same package or linked by declared dependencies reload together. Plugin callbacks still run on the game thread and can briefly pause play. Full reload has no default shortcut. ScriptEngine ignores F6 even in older configs. You can assign another key using ReloadKey. Menu actions and automatic file reloads still work.

## Loader updates

This package includes FIH Mod Loader 0.5.4 and startup patcher 0.5.0. Install both together with the game closed. For future updates, open **Mods > Updates**, click **Check updates**, select **Update loader** on the teal row, then restart the game. You can cancel before restarting. The updater verifies signed menu and ScriptEngine packages. Changes to the startup patcher still require manual installation.
