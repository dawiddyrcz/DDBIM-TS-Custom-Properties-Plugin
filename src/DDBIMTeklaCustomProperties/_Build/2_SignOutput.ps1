$ErrorActionPreference = 'Stop'
Set-PSDebug -Trace 0

$certName = $env:CODE_SIGN_CERT_NAME
$timestampUrl = 'http://time.certum.pl/'

$filesToSign = @(
    Join-Path $PSScriptRoot '..\..\DDBIMTeklaCustomProperties\bin\Debug\DDBimTeklaCustomProperties.dll'
    Join-Path $PSScriptRoot '..\..\DDBIMTeklaCustomPropertiesPlugin\bin\Debug\DDBIMTeklaCustomPropertiesPlugin.dll'
)

& signtool.exe sign /n $certName /t $timestampUrl /fd sha256 /v $filesToSign

Set-PSDebug -Trace 0
Read-Host 'Press ENTER to finish'