$ErrorActionPreference = 'Stop'
Set-PSDebug -Trace 0

$msbuild = $env:MSBUILD_EXE_LOCATION
$logLevel = 'm'  # q[uiet], m[inimal], n[ormal], d[etailed], diag[nostic]

$scriptRoot = $PSScriptRoot

#1. Remove old files from debug folders
$outputDirs = @(
    Join-Path $scriptRoot '..\..\DDBimTeklaCustomProperties\bin\Debug'
    Join-Path $scriptRoot '..\..\DDBIMTeklaCustomPropertiesPlugin\bin\Debug'
)

foreach ($binDebug in $outputDirs) 
{
    if (Test-Path $binDebug) 
    {
        Get-ChildItem -Path $binDebug -File -Recurse -Force | Remove-Item -Force
    }
}

#2. Build projects
$projects = @(
    Join-Path $scriptRoot '..\..\DDBimTeklaCustomProperties\DDBimTeklaCustomProperties.csproj'
    Join-Path $scriptRoot '..\..\DDBIMTeklaCustomPropertiesPlugin\DDBIMTeklaCustomPropertiesPlugin.csproj'
)

foreach ($project in $projects) 
{
    & $msbuild $project /t:Build /p:Configuration=Debug "/v:$logLevel"
}

Set-PSDebug -Trace 0
Read-Host 'Press ENTER to continue'