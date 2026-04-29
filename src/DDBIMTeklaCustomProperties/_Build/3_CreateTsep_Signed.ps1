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

$certificateFile = $env:CODE_SIGN_CERT_FILE
$certificateSHA = $env:CODE_SIGN_CERT_SHA

$desktop = [Environment]::GetFolderPath('Desktop')
$outDir = Join-Path $desktop "tsep-output\$folderName\tsep"
$logDir = $desktop

New-Item -Path $outDir -ItemType Directory -Force | Out-Null

$assetsDir = Join-Path $PSScriptRoot '..\_Assets'

# Builds signed using BatchBuilder
$batchBuilderSigned = @(
    @{
        TsepName = 'DDBIMCustomProperties_Tekla2016-2024'
        InFile   = Join-Path $assetsDir 'TsepDefinition.xml'
    }
)

# Builds signed by "sign code certificate-store"
$signCodeSigned = @(
    @{
        TsepName = 'DDBIMCustomProperties_Tekla2025_or_newer'
        InFile   = Join-Path $assetsDir 'TsepDefinition_2025plus.xml'
    }
)

function Write-ExitCode {
    $color = if ($LASTEXITCODE -eq 0) { 'Green' } else { 'Red' }
    Write-Host "Exit Code is $LASTEXITCODE" -ForegroundColor $color
}

# 1. Build + sign by BatchBuilder
foreach ($build in $batchBuilderSigned) {
    $outFile = Join-Path $outDir "$($build.TsepName).tsep"
    & $batchBuilder -i $build.InFile -o $outFile -l $logDir -s $certificateFile -v $version -t -a
    Write-ExitCode
}

# 2. Build without sign and then sign code certificate-store
foreach ($build in $signCodeSigned) {
    $outFile = Join-Path $outDir "$($build.TsepName).tsep"
    & $batchBuilder -i $build.InFile -o $outFile -l $logDir -v $version -t -a
    Write-ExitCode

    $fileBase = "$($build.TsepName)_$version"
    $tsepPath = Join-Path $outDir "$fileBase.tsep"
    $nupkgPath = Join-Path $outDir "$fileBase.nupkg"

    Rename-Item -Path $tsepPath -NewName "$fileBase.nupkg"
    & sign code certificate-store $nupkgPath --certificate-fingerprint $certificateSHA -v error
    Write-ExitCode
    Rename-Item -Path $nupkgPath -NewName "$fileBase.tsep"
}

Read-Host 'Press ENTER to finish'