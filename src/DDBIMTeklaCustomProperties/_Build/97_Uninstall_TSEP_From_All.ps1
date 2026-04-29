$ErrorActionPreference = 'Stop'
Set-PSDebug -Trace 0

# Check if tekla is open
$processName="TeklaStructures"
if (Get-Process -Name $processName -ErrorAction SilentlyContinue) {
    Read-Host "Proces '$processName' is active. Please close ALL Tekla Structures processes."
    exit 1
}

Read-Host "Press Enter continue 1/3"
Read-Host "Press Enter continue 2/3"
Read-Host "Press Enter continue 3/3"

#Plugin name -> this is name from tsep 
$pluginName="{DDBIM Custom Properties}"

# Base registry paths for Tekla Structures (current, legacy and very old locations)
$BasePaths = @(
    "HKLM:\SOFTWARE\Trimble\Tekla Structures",
    "HKLM:\SOFTWARE\Tekla\Structures",
    "HKLM:\SOFTWARE\WOW6432Node\Tekla\Structures"
)

# Registry value names to read from the 'setup' subkey
$ValueNames = @("MainDir", "TSVersionDir", "Version", "EnvDir")

# Function to normalize version name
# Examples: 2019.0 -> 2019, 2019.1 -> 2019i, 2020.0 -> 2020
# Older formats like "2016" or "2016i" are returned unchanged.
function Convert-VersionName {
    param([string]$RawName)

    if ([string]::IsNullOrWhiteSpace($RawName)) {
        return $RawName
    }

    # Match pattern: 4 digits + dot + single digit (e.g. 2019.0, 2021.1)
    if ($RawName -match '^(\d{4})\.(\d+)$') {
        $Year  = $Matches[1]
        $Minor = [int]$Matches[2]

        switch ($Minor) {
            0       { return $Year }
            1       { return "$Year`i" }
            default { return "$Year.$Minor" }  # fallback for unexpected values like 2019.2
        }
    }

    # Return unchanged for any other format (e.g. "2016", "2016i")
    return $RawName
}

$AllVersions = @()

foreach ($BasePath in $BasePaths) {
    # Check if the base path exists
    if (-not (Test-Path -Path $BasePath)) {
        Write-Host "Skipped (path does not exist): $BasePath" -ForegroundColor DarkGray
        continue
    }

    try {
        $Versions = Get-ChildItem -Path $BasePath -ErrorAction Stop | Sort-Object PSChildName

        foreach ($VersionKey in $Versions) {
            $RawVersionName = $VersionKey.PSChildName
            $NormalizedName = Convert-VersionName -RawName $RawVersionName
            $SetupPath = Join-Path -Path $VersionKey.PSPath -ChildPath "setup"

            # Create object with basic information
            $Properties = [ordered]@{
                VersionName    = $NormalizedName
                VersionNameRaw = $RawVersionName
                Location       = $BasePath
            }

            # Check if 'setup' subkey exists
            if (-not (Test-Path -Path $SetupPath)) {
                foreach ($Name in $ValueNames) {
                    $Properties[$Name] = "(missing 'setup' subkey)"
                }
                $Properties["EffectiveVersionDir"] = "(missing)"
                $Properties["EnvironmentFolder"]   = "(missing)"
                $Properties["InstallationFolder"]  = "(missing)"
                $Properties["BinFolder"]           = "(missing)"
                $Properties["Status"]              = "ERROR"
            }
            else {
                $HasError = $false
                foreach ($Name in $ValueNames) {
                    try {
                        $Value = Get-ItemPropertyValue -Path $SetupPath -Name $Name -ErrorAction Stop
                        $Properties[$Name] = $Value
                    }
                    catch {
                        $Properties[$Name] = "(missing)"
                        # Missing TSVersionDir is acceptable - we'll fall back to Version below.
                        # Other missing values are real errors.
                        if ($Name -ne "TSVersionDir") {
                            $HasError = $true
                        }
                    }
                }

                # Determine the effective version directory:
                # use TSVersionDir if available, otherwise fall back to Version
                $EffectiveVersionDir = $null
                if ($Properties.TSVersionDir -and $Properties.TSVersionDir -ne "(missing)") {
                    $EffectiveVersionDir = $Properties.TSVersionDir
                }
                elseif ($Properties.Version -and $Properties.Version -ne "(missing)") {
                    $EffectiveVersionDir = $Properties.Version
                }

                $Properties["EffectiveVersionDir"] = if ($EffectiveVersionDir) { $EffectiveVersionDir } else { "(no data)" }

                # Calculate EnvironmentFolder path
                if ($Properties.EnvDir -and $Properties.EnvDir -ne "(missing)" -and $EffectiveVersionDir) {
                    $Properties["EnvironmentFolder"] = Join-Path -Path $Properties.EnvDir -ChildPath $EffectiveVersionDir
                }
                else {
                    $Properties["EnvironmentFolder"] = "(no data)"
                }

                # Calculate InstallationFolder path
                if ($Properties.MainDir -and $Properties.MainDir -ne "(missing)" -and $EffectiveVersionDir) {
                    $InstallationFolder = Join-Path -Path $Properties.MainDir -ChildPath $EffectiveVersionDir
                    $Properties["InstallationFolder"] = $InstallationFolder

                    # Check BinFolder path - two possible locations
                    $BinFolderNt = Join-Path -Path $InstallationFolder -ChildPath "nt\bin"
                    $BinFolderDirect = Join-Path -Path $InstallationFolder -ChildPath "bin"

                    if (Test-Path -Path $BinFolderNt -PathType Container) {
                        $Properties["BinFolder"] = $BinFolderNt
                    }
                    elseif (Test-Path -Path $BinFolderDirect -PathType Container) {
                        $Properties["BinFolder"] = $BinFolderDirect
                    }
                    else {
                        $Properties["BinFolder"] = "(bin folder does not exist)"
                        $HasError = $true
                    }
                }
                else {
                    $Properties["InstallationFolder"] = "(no data)"
                    $Properties["BinFolder"]          = "(no data)"
                }

                $Properties["Status"] = if ($HasError) { "PARTIAL" } else { "OK" }
            }

            $AllVersions += [PSCustomObject]$Properties
        }
    }
    catch {
        Write-Host "Error reading $BasePath : $($_.Exception.Message)" -ForegroundColor Red
    }
}

# Display results
if ($AllVersions.Count -eq 0) {
    Write-Host "No Tekla Structures versions found in the registry." -ForegroundColor Yellow
}
else {
    Write-Host "Found $($AllVersions.Count) Tekla Structures version(s):`n" -ForegroundColor Cyan

    # Sort by raw version name (chronological order)
    $AllVersions = $AllVersions | Sort-Object VersionNameRaw

    foreach ($Item in $AllVersions) {
        $Color = switch ($Item.Status) {
            "OK"      { "Green" }
            "PARTIAL" { "Yellow" }
            "ERROR"   { "Red" }
            default   { "White" }
        }

        Write-Host ("=" * 80) -ForegroundColor DarkGray
        Write-Host ("Version Name:          {0}" -f $Item.VersionName) -ForegroundColor $Color
        Write-Host ("Version Name (raw):    {0}" -f $Item.VersionNameRaw) -ForegroundColor $Color
        Write-Host ("Location:              {0}" -f $Item.Location) -ForegroundColor $Color
        Write-Host ("MainDir:               {0}" -f $Item.MainDir) -ForegroundColor $Color
        Write-Host ("TSVersionDir:          {0}" -f $Item.TSVersionDir) -ForegroundColor $Color
        Write-Host ("Version:               {0}" -f $Item.Version) -ForegroundColor $Color
        Write-Host ("EnvDir:                {0}" -f $Item.EnvDir) -ForegroundColor $Color
        Write-Host ("EffectiveVersionDir:   {0}" -f $Item.EffectiveVersionDir) -ForegroundColor $Color
        Write-Host ("EnvironmentFolder:     {0}" -f $Item.EnvironmentFolder) -ForegroundColor $Color
        Write-Host ("InstallationFolder:    {0}" -f $Item.InstallationFolder) -ForegroundColor $Color
        Write-Host ("BinFolder:             {0}" -f $Item.BinFolder) -ForegroundColor $Color
        Write-Host ("Status:                {0}" -f $Item.Status) -ForegroundColor $Color
		
		$tepInstaller = Join-Path -Path $Item.BinFolder -ChildPath "TeklaExtensionPackage.TepAutoInstaller.exe"
		
		if (Test-Path -Path $tepInstaller) {
			Write-Host ("TSEP Installer Path:   {0}" -f $tepInstaller) -ForegroundColor "White"

            $parentPath = Join-Path $Item.EnvironmentFolder "Extensions"
            $parentPath = Join-Path $parentPath "Installed"
            $path = (Get-ChildItem -Path $parentPath -Directory -Recurse -Filter "$pluginName*" | Select-Object -First 1).FullName

            if ($path -and (Test-Path $path)) {
                Write-Host "Found extension folder: $path"

                #Create file inside tsep folder
                $filePath = Join-Path $path "RemoveExtensionOnStartup"
                New-Item -Path $filePath -ItemType File -Force | Out-Null

                #Trigger tsep installer
                $arguments = @($Item.TSVersionDir,"`"$($Item.EnvironmentFolder)`"","0")
                $process = Start-Process -FilePath $tepInstaller -ArgumentList $arguments -Wait -PassThru

                if ($process.ExitCode -eq 0) {
                    Write-Host "Exit code 0" -ForegroundColor Green
                } else {
                    Write-Host "Installation failed with exit code: $($process.ExitCode)" -ForegroundColor Red
                }

            } else {
                Write-Host "No extension folder found"
            }
		}
		
    }
    Write-Host ("=" * 80) -ForegroundColor DarkGray
}

Write-Host ""
Read-Host "Press Enter to exit"