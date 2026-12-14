$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$s=(Get-ItemProperty 'HKCU:\Software\Valve\Steam').SteamPath
$m="$s/steamapps/common/OxygenNotIncluded/OxygenNotIncluded_Data/Managed"
$csc="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$refs=@('mscorlib.dll','System.dll','System.Core.dll','netstandard.dll','Assembly-CSharp.dll','Assembly-CSharp-firstpass.dll','0Harmony.dll','UnityEngine.dll','UnityEngine.CoreModule.dll','UnityEngine.UI.dll')|%{"/reference:$(Join-Path $m $_)"}
& $csc (@('/nologo','/noconfig','/target:library','/optimize+','/nostdlib+','/langversion:5','/codepage:65001','/out:package\SealedConveyor\SealedConveyor.dll')+$refs+@('src\SealedRail.cs','src\RailMembership.cs'))
if($LASTEXITCODE -ne 0){throw 'compile failed'}
Get-FileHash package\SealedConveyor\SealedConveyor.dll
