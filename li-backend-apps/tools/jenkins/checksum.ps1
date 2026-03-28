[CmdletBinding()]
param (
    [string]$zipPath,
    [string]$zipFileName
    )
$fileHash = Get-FileHash -Algorithm SHA512 "$zipPath\$zipFileName"
$fileName = [System.IO.Path]::GetFileName($fileHash.Path)
$fileContent = $fileHash.Hash + [char]9 + $fileName
New-Item -Path $zipPath -ItemType "file" -Value $fileContent  -Name "checksum.txt" -Force

