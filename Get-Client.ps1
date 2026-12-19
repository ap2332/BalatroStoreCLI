$ErrorActionPreference='Stop'
$dir=Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString())
New-Item -ItemType Directory $dir | Out-Null
$archive=Join-Path $dir client.zip
Invoke-WebRequest https://api.nuget.org/v3-flatcontainer/nefarius.vigem.client/1.21.256/nefarius.vigem.client.1.21.256.nupkg -OutFile $archive
Expand-Archive $archive (Join-Path $dir package)
$dll=Join-Path $dir 'package\lib\netstandard2.0\Nefarius.ViGEm.Client.dll'
if((Get-FileHash $dll).Hash -ne '4458301000B732D115521E99F9936F4EDB70D6CEB3036EF158715E0E6B8902E0'){throw 'Unexpected ViGEm client hash'}
Copy-Item -LiteralPath $dll -Destination $PSScriptRoot
