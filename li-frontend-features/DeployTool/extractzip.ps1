#Usage: Unzip -file {file} -output {output}
#e.g. Unzip -file "D:\Temp\PS\LI_Release.zip" -output "D:\Temp\PS_Temp"

[string]$SCRIPT_DIRECTORY = Split-Path ($MyInvocation.MyCommand.Path) -Parent

function Unzip{
	param([Parameter(Mandatory=$true)][string]$file, [Parameter(Mandatory=$true)][string]$output)
		
	#Write-Host $SCRIPT_DIRECTORY
	[string]$7Z_EXE = Join-Path $SCRIPT_DIRECTORY "7za.exe"
	if (!(Test-Path -PathType Leaf $7Z_EXE)) {
		Write-Host "Cannot find 7za.exe in `"$SCRIPT_DIRECTORY`". This file is required for all operations in this module"
		return $False
	}
	If(![System.IO.Directory]::Exists($output)){
		Write-Host "$($output) does not exist. Creating directory.."
		New-Item -ItemType Directory -Force -Path $output
	}
	else
	{
		Write-Host "Cleaning $($output)"
		[string]$allItems = Join-Path $output "*"
		Remove-Item $allItems -Force -Recurse	
	}

	Write-Host "Extracting $($file)"

	[string]$cmd = "`"$7Z_EXE`" x `"$file`" -o`"$output`" -y"
	#Write-Host $cmd
	Invoke-Expression "&$cmd" -OutVariable cmdoutput | Write-Verbose
	Write-Host $cmdoutput
	return $True
}