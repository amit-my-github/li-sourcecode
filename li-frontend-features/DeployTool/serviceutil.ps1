function StartService
{
	Write-Host "Starting service $($args[0]) ..."
	Start-Service -name $args[0]
	$servicePrior = Get-Service $args[0]
	Write-Host $servicePrior.status	
}

function StopService
{
	Write-Host "Stopping service $($args[0]) ..."
	Stop-Service -name $args[0]
	$servicePrior = Get-Service $args[0]
	Write-Host $servicePrior.status	
}

function InstallService
{	
	$temp = $args[0]
	Write-Host "Installing service $($temp) ..."
	Invoke-Command -ScriptBlock { C:\WINDOWS\Microsoft.NET\Framework64\v4.0.30319\InstallUtil.exe "$temp"}
	Write-Host "Service is installed successfully."	
}

function UninstallService
{
	$temp = $args[0]
	Write-Host "Uninstalling service $($temp) ..."
	Invoke-Command -ScriptBlock { C:\WINDOWS\Microsoft.NET\Framework64\v4.0.30319\InstallUtil.exe /u "$temp"}
	Write-Host "Service is uninstalled successfully."
}