$ErrorActionPreference = 'Stop'
Set-PSDebug -Trace 0

# Get version
$assemblyVersionFile = Join-Path $PSScriptRoot '\..\Properties\Version.cs'
$content = Get-Content -Path $assemblyVersionFile -Raw
$fullVersion = [regex]::Match($content, 'AssemblyVersion\("([^"]+)"\)').Groups[1].Value
$version = ($fullVersion -split '\.')[0..1] -join '.'
Write-Host "`$version = '$version'"

# Settings
$batchBuilder = Join-Path $env:TEKLA_2023_BINDIR 'TeklaExtensionPackage.BatchBuilder.exe'
$folderName = 'DDBIMCustomProperties'

$desktop = [Environment]::GetFolderPath('Desktop')
$outDir = Join-Path $desktop "tsep-output\$folderName\tsep"
$logDir = $desktop

New-Item -Path $outDir -ItemType Directory -Force | Out-Null

$assetsDir = Join-Path $PSScriptRoot '..\_Assets'

$builds = @(
    @{
        TsepName = 'DDBIMCustomProperties_Tekla2016-2024'
        InFile   = Join-Path $assetsDir 'TsepDefinition.xml'
    }
    @{
        TsepName = 'DDBIMCustomProperties_Tekla2025_or_newer'
        InFile   = Join-Path $assetsDir 'TsepDefinition_2025plus.xml'
    }
)

foreach ($build in $builds) {
    $outFile = Join-Path $outDir "$($build.TsepName).tsep"

    & $batchBuilder -i $build.InFile -o $outFile -l $logDir -v $version -t -a

    $color = if ($LASTEXITCODE -eq 0) { 'Green' } else { 'Red' }
    Write-Host "Exit Code is $LASTEXITCODE" -ForegroundColor $color
}

Read-Host 'Press ENTER to finish'