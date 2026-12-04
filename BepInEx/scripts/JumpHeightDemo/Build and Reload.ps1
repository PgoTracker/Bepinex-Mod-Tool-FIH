param(
    [string]$GameDir = $env:FIH_GAME_DIR,
    [string]$Dotnet = $env:FIH_DOTNET,
    [switch]$BuildOnly
)

$ErrorActionPreference = 'Stop'

function Find-SteamGame {
    $steam = Get-ItemProperty -LiteralPath 'HKCU:\Software\Valve\Steam' -ErrorAction SilentlyContinue
    $machineSteam = Get-ItemProperty -LiteralPath 'HKLM:\SOFTWARE\WOW6432Node\Valve\Steam' -ErrorAction SilentlyContinue
    $roots = @($steam.SteamPath, $machineSteam.InstallPath) | Where-Object { $_ }
    foreach ($root in $roots) {
        $libraries = @($root)
        $libraryFile = Join-Path $root 'steamapps\libraryfolders.vdf'
        if (Test-Path -LiteralPath $libraryFile -PathType Leaf) {
            $vdf = Get-Content -Raw -LiteralPath $libraryFile
            foreach ($match in [regex]::Matches($vdf, '(?m)^\s*"path"\s+"([^"]+)"')) {
                $libraries += $match.Groups[1].Value.Replace('\\', '\')
            }
        }

        foreach ($library in $libraries) {
            $manifest = Join-Path $library 'steamapps\appmanifest_3826670.acf'
            if (Test-Path -LiteralPath $manifest -PathType Leaf) {
                $acf = Get-Content -Raw -LiteralPath $manifest
                $install = [regex]::Match($acf, '(?m)^\s*"installdir"\s+"([^"]+)"')
                if ($install.Success) {
                    $candidate = Join-Path (Join-Path $library 'steamapps\common') $install.Groups[1].Value
                    if (Test-Path -LiteralPath (Join-Path $candidate 'Flipping is Hard.exe') -PathType Leaf) {
                        (Resolve-Path -LiteralPath $candidate).Path
                    }
                }
            }
        }
    }
}

if (!$GameDir) {
    $directory = Get-Item -LiteralPath $PSScriptRoot
    while ($directory) {
        if (Test-Path -LiteralPath (Join-Path $directory.FullName 'Flipping is Hard.exe') -PathType Leaf) {
            $GameDir = $directory.FullName
            break
        }
        $directory = $directory.Parent
    }
}
if (!$GameDir) {
    $games = @(Find-SteamGame | Sort-Object -Unique)
    if ($games.Count -ne 1) {
        throw 'Could not select one Flipping is Hard install. Run Build and Reload.cmd -GameDir "path to the game folder".'
    }
    $GameDir = $games[0]
}

$GameDir = (Resolve-Path -LiteralPath $GameDir).Path
foreach ($required in 'Flipping is Hard.exe', 'BepInEx/core/BepInEx.Unity.IL2CPP.dll', 'BepInEx/interop/Assembly-CSharp.dll') {
    if (!(Test-Path -LiteralPath (Join-Path $GameDir $required) -PathType Leaf)) {
        throw "Missing $required in $GameDir. Check the game folder and launch once with BepInEx IL2CPP."
    }
}

if (!$Dotnet) {
    # Read the user setting even when Explorer started before the variable was saved.
    $Dotnet = [Environment]::GetEnvironmentVariable('FIH_DOTNET', 'User')
}
if (!$Dotnet) {
    $Dotnet = (Get-Command dotnet.exe -ErrorAction SilentlyContinue).Source
}
if (!$Dotnet) {
    $Dotnet = Join-Path $env:ProgramFiles 'dotnet\dotnet.exe'
}
if (!(Test-Path -LiteralPath $Dotnet -PathType Leaf)) {
    $localSdk = Join-Path $PSScriptRoot 'dotnet-sdk.local.txt'
    if (Test-Path -LiteralPath $localSdk -PathType Leaf) {
        $Dotnet = (Get-Content -Raw -LiteralPath $localSdk).Trim()
    }
}
if (!(Test-Path -LiteralPath $Dotnet -PathType Leaf)) {
    $workspaceSdk = Join-Path $PSScriptRoot '..\..\work\dotnet-sdk-10\dotnet.exe'
    if (Test-Path -LiteralPath $workspaceSdk -PathType Leaf) {
        $Dotnet = (Resolve-Path -LiteralPath $workspaceSdk).Path
    }
}
if (!(Test-Path -LiteralPath $Dotnet -PathType Leaf)) {
    throw 'A .NET SDK (8 or newer) is required. Install one or pass -Dotnet "path to dotnet.exe".'
}

$project = Join-Path $PSScriptRoot 'JumpHeightDemo.csproj'
$buildDir = Join-Path $env:TEMP ('FIH-JumpHeightDemo-' + [guid]::NewGuid().ToString('N'))
$destination = Join-Path $GameDir 'BepInEx\scripts\JumpHeightDemo'
try {
    Write-Host "Building for $GameDir"
    & $Dotnet build $project -c Debug "--artifacts-path=$buildDir" "-p:GameDir=$GameDir"
    if ($LASTEXITCODE -ne 0) { throw "Build failed (exit $LASTEXITCODE)." }

    if ($BuildOnly) {
        Write-Host 'Build verified. The game files were not updated.'
        return
    }

    $bin = Join-Path $buildDir 'bin\JumpHeightDemo\debug'
    New-Item -ItemType Directory -Path $destination -Force | Out-Null
    Copy-Item -LiteralPath (Join-Path $bin 'JumpHeightDemo.pdb') -Destination $destination
    Copy-Item -LiteralPath (Join-Path $bin 'JumpHeightDemo.dll') -Destination $destination
    Write-Host "Deployed to $destination"
}
finally {
    $tempRoot = (Resolve-Path -LiteralPath $env:TEMP).Path
    if ((Test-Path -LiteralPath $buildDir -PathType Container) -and
        ((Get-Item -LiteralPath $buildDir).Parent.FullName -eq $tempRoot)) {
        Remove-Item -LiteralPath $buildDir -Recurse -Force
    }
}
