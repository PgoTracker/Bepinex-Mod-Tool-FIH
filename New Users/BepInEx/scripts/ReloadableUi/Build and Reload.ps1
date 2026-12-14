# This file does the build. Lines starting with # are notes.
# param lists the optional inputs. $GameDir and $Dotnet hold paths as text.
# BuildOnly is a switch. Give it to the script to build without copying the DLL.
param(
    [string] $GameDir,
    [string] $Dotnet,
    [string] $Project,
    [string] $ModFolder,
    [switch] $BuildOnly
)

# A name starting with $ holds a value. Stop makes file and folder errors
# stop the build so we do not copy a broken or partial result.
$ErrorActionPreference = 'Stop'
# $PSScriptRoot is this script's folder. Walk up the parent folders until
# we find the game install. -GameDir lets you point to another copy.
$cursor = Get-Item -LiteralPath $PSScriptRoot
$bundleRoot = $null
while ($cursor) {
    if (Test-Path -LiteralPath (Join-Path $cursor.FullName 'BepInEx\core\BepInEx.Core.dll') -PathType Leaf) {
        $bundleRoot = $cursor.FullName
        break
    }
    $cursor = $cursor.Parent
}
if (!$GameDir) {
    if (!$bundleRoot) { throw 'Pass -GameDir with the path to your game folder.' }
    $GameDir = $bundleRoot
}
$GameDir = (Resolve-Path -LiteralPath $GameDir).Path
if (!$bundleRoot) { $bundleRoot = $GameDir }

# Look for one C# project here or inside Source. @(...) makes a list,
# even if it only finds one file. Use -Project to pick a specific file.
if ($Project) {
    $Project = (Resolve-Path -LiteralPath $Project).Path
} else {
    $projects = @(Get-ChildItem -LiteralPath $PSScriptRoot -File -Filter '*.csproj')
    $source = Join-Path $PSScriptRoot 'Source'
    if (Test-Path -LiteralPath $source -PathType Container) {
        $projects += @(Get-ChildItem -LiteralPath $source -File -Filter '*.csproj')
    }
    if ($projects.Count -ne 1) {
        throw 'Put one .csproj beside the script or in Source, or pass -Project with the path to the one you want.'
    }
    $Project = $projects[0].FullName
}

# Normally the script folder and the installed mod folder have the same name.
# Use -ModFolder if you are building from a folder with a different name.
if (!$ModFolder) { $ModFolder = Split-Path -Leaf $PSScriptRoot }
if ($ModFolder -in '.', '..' -or $ModFolder.IndexOfAny([IO.Path]::GetInvalidFileNameChars()) -ge 0) {
    throw '-ModFolder must be a folder name, without a path.'
}

# The first game launch creates files the compiler needs to understand the game.
# Test-Path checks whether one of those files is there. throw stops with a message.
$interop = Join-Path $GameDir 'BepInEx\interop\Assembly-CSharp.dll'
if (!(Test-Path -LiteralPath $interop -PathType Leaf)) {
    throw "Game references are missing in '$GameDir'. Launch the game once with BepInEx, or pass -GameDir with the path to your game folder."
}

# A function is a named set of steps we can reuse. This one checks whether
# a dotnet.exe can list a supported SDK. An SDK includes the tools to build C#.
function Test-Sdk([string] $Exe) {
    if (!$Exe -or !(Test-Path -LiteralPath $Exe -PathType Leaf)) { return $false }
    # & runs the program whose path is stored in $Exe. --list-sdks lists SDK versions.
    # -eq compares values. -and needs both checks to pass. -match checks a text pattern.
    # Here the pattern accepts versions starting with 8, 9, or a two-digit number.
    $versions = & $Exe --list-sdks
    return $LASTEXITCODE -eq 0 -and [bool]($versions -match '^(?:[89]|[1-9][0-9]+)\.')
}

# Use the SDK path someone supplied first, then the SDK shipped with the bundle.
# If neither is available, foreach checks each installed dotnet.exe in turn.
# break stops the search as soon as we find one that works.
$bundledDotnet = Join-Path $bundleRoot 'dotnet-sdk\dotnet.exe'
if (!(Test-Path -LiteralPath $bundledDotnet -PathType Leaf)) {
    $bundledDotnet = Join-Path $GameDir 'dotnet-sdk\dotnet.exe'
}
if ($Dotnet) {
    $Dotnet = (Resolve-Path -LiteralPath $Dotnet).Path
} elseif (Test-Sdk $bundledDotnet) {
    $Dotnet = $bundledDotnet
} else {
    $installed = Get-Command dotnet.exe -CommandType Application -All -ErrorAction SilentlyContinue
    foreach ($candidate in $installed) {
        if (Test-Sdk $candidate.Source) {
            $Dotnet = $candidate.Source
            break
        }
    }
}

if (!(Test-Sdk $Dotnet)) {
    throw 'No .NET SDK 8 or newer was found. Copy the entire dotnet-sdk folder from the default bundle, install an SDK, or pass -Dotnet with the path to dotnet.exe.'
}

# The .csproj tells .NET what to build. Give this build its own temporary folder
# so ScriptEngine never scans the half-built files. The GUID is a fresh ID
# that keeps two builds from using the same folder.

$tempRoot = (Resolve-Path -LiteralPath $env:TEMP).Path
$build = Join-Path $tempRoot ('FIH-Mod-' + [guid]::NewGuid().ToString('N'))
# @(...) collects the options we pass to dotnet. When using the bundled SDK,
# += adds options that make the build use the included files for offline restore.
$output = Join-Path $build 'output'
$buildArgs = @('build', $Project, "-p:GameDir=$GameDir", "--artifacts-path=$build", '-o', $output, '--nologo')
if ($Dotnet -eq $bundledDotnet) {
    $packs = Join-Path (Split-Path -Parent $bundledDotnet) 'packs'
    $buildArgs += @('--source', $packs, "-p:RestorePackagesPath=$build\packages", '-p:NuGetAudit=false')
}

# Ask .NET what the project calls its DLL. This can differ from the names
# of the project file and the mod folder.
$assemblyName = & $Dotnet msbuild $Project '-getProperty:AssemblyName' "-p:GameDir=$GameDir"
if ($LASTEXITCODE -ne 0 -or @($assemblyName).Count -ne 1 -or !$assemblyName) {
    throw 'Could not read the DLL name from the C# project.'
}
$assemblyName = $assemblyName.Trim()
if ($assemblyName -in '', '.', '..' -or $assemblyName.IndexOfAny([IO.Path]::GetInvalidFileNameChars()) -ge 0) {
    throw 'The project returned an invalid DLL name.'
}
Write-Host "Building $assemblyName with $Dotnet"
# try runs these steps. The finally block at the bottom runs afterward,
# even if we stop early or the build fails.
try {
    # @buildArgs passes each saved option as a separate argument.
    # $LASTEXITCODE is the result from dotnet. Zero means success.
    & $Dotnet @buildArgs
    if ($LASTEXITCODE -ne 0) { throw "Build failed with exit code $LASTEXITCODE." }
    if ($BuildOnly) { return }

    # Find the folder that already holds the mod. If it was turned off in Mods,
    # update the disabled copy so rebuilding does not turn it back on.
    $installedFolder = Join-Path $GameDir (Join-Path 'BepInEx\scripts' $ModFolder)
    $disabledFolder = Join-Path $GameDir (Join-Path 'BepInEx\scripts-disabled' $ModFolder)
    if (Test-Path -LiteralPath $disabledFolder -PathType Container) {
        if (Test-Path -LiteralPath $installedFolder -PathType Container) {
            throw "$ModFolder exists in both scripts and scripts-disabled. Resolve the duplicate before building again."
        }
        $installedFolder = $disabledFolder
        Write-Host "$ModFolder is disabled. The new build will stay disabled."
    }
    if (!(Test-Path -LiteralPath $installedFolder -PathType Container)) {
        throw "$ModFolder is not installed in '$GameDir'. Copy in the bundle first."
    }

    # The DLL is the file the game runs. Copy it only after a successful build.
    # ScriptEngine notices the updated file in the active scripts folder.
    $dll = Join-Path $output "$assemblyName.dll"
    Copy-Item -LiteralPath $dll -Destination (Join-Path $installedFolder "$assemblyName.dll")
    Write-Host "Build complete. Copied $assemblyName.dll into $installedFolder"
# Check that the folder belongs inside our temporary area before deleting it.
# -and means both the folder and parent check must pass.
} finally {
    if ((Test-Path -LiteralPath $build -PathType Container) -and
        (Get-Item -LiteralPath $build).Parent.FullName -eq $tempRoot) {
        Remove-Item -LiteralPath $build -Recurse -Force
    }
}
