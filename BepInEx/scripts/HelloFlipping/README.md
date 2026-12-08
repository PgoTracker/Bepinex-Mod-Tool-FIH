# Hello Flipping

This is a first C# mod for Flipping is Hard. It adds 25% more upward push when you jump. Try it in a solo level to see the difference.

In this guide, **Mod Loader** means BepInEx 6 IL2CPP. The setup also uses ScriptEngine.IL2CPP and the FIH Mod Loader SE menu plugin.

## Try it

1. Install the BepInEx bundle as described in the repository README. The example is already included at `BepInEx/scripts/HelloFlipping/HelloFlipping.dll`.
2. Open **Mods** from the main menu and make sure **HelloFlipping** is enabled.
3. In a solo level, try a jump from a flat spot. Return to the main menu, disable the mod, and repeat from the same spot to compare.

## Make your first change

Open `Source/HelloPlugin.cs` and find `JumpForceMultiplier`. Try changing `1.25f` to `1.10f`. That changes the extra push from 25% to 10%. The comments explain the C# as you read down the file.

Launch the game once with the Mod Loader. Then double-click **Build and Reload.cmd** in this folder. The window shows whether the build worked and keeps errors visible. Test the change in a solo level once ScriptEngine reloads it.

The default install includes a ready-to-use SDK at `dotnet-sdk/dotnet.exe`. The script uses it automatically. It can also use an installed .NET SDK 8 or newer if the bundled one is missing. If you turn the mod off in the Mods menu, you can still build it from its folder under `BepInEx/scripts-disabled`. It stays off until you turn it back on.

## Reuse the build scripts

Copy both **Build and Reload** files into another mod folder. Put one C# project file (`.csproj`) beside them or inside a `Source` folder, then double-click the CMD file. The script uses the folder name to find the installed mod and reads the DLL name from the project settings.

If the project is outside the game folder, pass `-GameDir` with the game path. Use `-ModFolder` if your working folder and installed mod folder have different names, and `-Project` to choose among several project files.

The script copies the main mod DLL. Put any extra DLLs or assets your mod needs in its installed folder.
