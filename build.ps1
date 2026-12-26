param([string]$GameDir)
$ErrorActionPreference='Stop'
$out="$PSScriptRoot\Heroes5-Launcher.exe"
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /r:System.Windows.Forms.dll "/out:$out" "$PSScriptRoot\Launcher.cs"
if($LASTEXITCODE){throw 'Build failed'}
if(!$GameDir){return}
Add-Type -AssemblyName System.IO.Compression.FileSystem
$root=(Resolve-Path -LiteralPath $GameDir).Path.TrimEnd('\')
if($PSScriptRoot.StartsWith("$root\",[StringComparison]::OrdinalIgnoreCase) -or $root -eq $PSScriptRoot){throw 'Keep the build folder outside the game directory'}
if(!(Test-Path "$root\data\*.pak") -or !(Test-Path "$root\bin\H5_Game.exe")){throw 'Expected data/*.pak and bin/H5_Game.exe'}
$package="$PSScriptRoot\Heroes5-CN.exe"
Copy-Item $out $package -Force
$stream=[IO.File]::OpenWrite($package)
try {
 $stream.Position=$stream.Length
 $zip=[IO.Compression.ZipArchive]::new($stream,'Create',$true)
 try {
  Get-ChildItem -LiteralPath $root -File -Recurse | ForEach-Object {
   $name=$_.FullName.Substring($root.Length+1).Replace('\','/')
   if($name -notmatch '^(bin/(H5_Game\.exe|[^/]+\.dll|SI\.bin)|data/(data\.pak|sound\.pak|soundsfx\.pak|texts\.pak|widechar\.chk)|profiles/(autoexec_a2|p2pdir|start|default_profile/(input_a2|user_a2))\.cfg|hwcursors/[^/]+\.cur|video/[^/]+\.(ogg|xml)|splasha2\.bmp)$'){return}
   [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,$_.FullName,$name,'NoCompression')
  }
 } finally {$zip.Dispose()}
} finally {$stream.Dispose()}
if((Get-Item $package).Length -le 1048576){throw 'Game data incomplete'}
Get-FileHash $package

