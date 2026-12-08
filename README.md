# Flipping is Hard BepInEx dev install

This folder contains a fresh BepInEx 6.0.0-be.793 install for Windows x64 Unity IL2CPP and ScriptEngine.IL2CPP 0.2.0 rebuilt for the game's .NET 6 runtime. It also includes FIH Mod Loader SE, which adds a **Mods** page to the main menu.

1. With Flipping is Hard closed, copy the BepInEx and dotnet folders and the Doorstop files (.doorstop_version, doorstop_config.ini and winhttp.dll) into the folder containing Flipping is Hard.exe.
2. Launch the game. On first run, BepInEx fills in the remaining configuration defaults and generates the game-specific interop assemblies. Check BepInEx/LogOutput.log for ScriptEngine.IL2CPP startup.
3. Put each ScriptEngine mod in its own folder under BepInEx/scripts, with its DLL directly inside that folder. Rebuild into that folder for automatic reload or press F6 while the game has focus. Keep each mod in either scripts or plugins so it loads once.

## Mods menu

Open **Mods** between **Settings** and **Exit** to enable or disable ScriptEngine mod folders. Wait for **Changes applied** before starting a game. Disabled folders are stored in BepInEx/scripts-disabled and stay disabled across restarts. Keep ScriptEngine's command channel enabled for the menu.


## Startup settings

The bundled BepInEx/config/BepInEx.cfg disables two startup options that were
enabled when the Steam install stalled. Keep these values for a fresh setup.
A first launch can still take longer while the interop assemblies are generated.

If you already have a BepInEx.cfg, keep it and change the two entries in place
with the game closed. Add each setting to its named section if it is missing.
This preserves the rest of your settings.

```ini
[IL2CPP]
PreloadIL2CPPInteropAssemblies = false

[Logging]
UnityLogListening = false
```

The repository contains the loader and hot-reload add-on. Use your existing game installation.

- BepInEx upstream build: https://builds.bepinex.dev/projects/bepinex_be/793/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793%2Bdbc82f0.zip
- ScriptEngine upstream source: https://github.com/ChenRuoT/ScriptEngine.IL2CPP/tree/v0.2.0
