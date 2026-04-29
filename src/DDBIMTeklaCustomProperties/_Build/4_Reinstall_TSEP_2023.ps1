$ErrorActionPreference = 'Stop'
Set-PSDebug -Trace 0

# Check if tekla is open
$processName="TeklaStructures"
if (Get-Process -Name $processName -ErrorAction SilentlyContinue) {
    Read-Host "Proces '$processName' is active. Please close ALL Tekla Structures processes."
    exit 1
}

Read-Host 'Press ENTER to continue'

$binDir = $env:TEKLA_2023_BINDIR
$envDir = $env:TEKLA_2023_ENVDIR
$versionDir = '2023.0'

$tepInstaller = Join-Path $binDir 'TeklaExtensionPackage.TepAutoInstaller.exe'
$tepArgs = @($versionDir, "`"$envDir`"", '0')

$installedRoot = Join-Path $envDir 'Extensions\Installed'
$toBeInstalled = Join-Path $envDir 'Extensions\To be installed'

Write-Host "tepInstaller = " $tepInstaller
Write-Host "tepArgs = " $tepArgs
Write-Host "installedRoot = " $installedRoot
Write-Host "toBeInstalled = " $toBeInstalled

$extensionPatterns = @(
    '{DDBIM Custom Properties}*'
    '{Dev DDBIM Custom Properties}*'
)

# Copy file to extension folder
foreach ($pattern in $extensionPatterns) {
    $dirs = Get-ChildItem -Path $installedRoot -Directory -Filter $pattern -ErrorAction SilentlyContinue
    foreach ($dir in $dirs) {
        $marker = Join-Path $dir.FullName 'RemoveExtensionOnStartup'
        New-Item -Path $marker -ItemType File -Force | Out-Null
    }
}

# Trigger tsep auto installer
$process = Start-Process -FilePath $tepInstaller -ArgumentList $tepArgs -Wait -PassThru

if ($process.ExitCode -eq 0) {
    Write-Host "Exit code 0" -ForegroundColor Green
} else {
    Write-Host "Uninstallation failed with exit code: $($process.ExitCode)" -ForegroundColor Red
}

Read-Host 'Uninstalled. Press ENTER to continue'

# Copy tsep files to folder 'To be Installed'
$desktop = [Environment]::GetFolderPath('Desktop')
$tsepSource = Join-Path $desktop 'tsep-output\DDBIMCustomProperties\tsep\*.tsep'
Copy-Item -Path $tsepSource -Destination $toBeInstalled -Force

# Trigger tsep auto installer
$process = Start-Process -FilePath $tepInstaller -ArgumentList $tepArgs -Wait -PassThru

if ($process.ExitCode -eq 0) {
    Write-Host "Exit code 0" -ForegroundColor Green
} else {
    Write-Host "Installation failed with exit code: $($process.ExitCode)" -ForegroundColor Red
}

Set-PSDebug -Trace 0
Read-Host 'Press Enter to finish'