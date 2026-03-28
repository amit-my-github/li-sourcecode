<# 
SETUP
-------------------
1. Open Poweshell RunAs Administrator
2. Run "Set-ExecutionPolicy Unrestricted -Scope CurrentUser" command
3. Add menu in VS to run powershell script

Step 1: Adding "run powershell script" as an external tool
- In Visual Studio go to the menu: Tools | External Tools
- Click the "Add" button
- Add the following form values:
		Title: "Run powershell script outside of VS"
		Command: "C:\windows\system32\windowspowershell\v1.0\powershell.exe"
		Arguments: " -file "$(ItemPath)"
		Initial Directory: "$(ItemDir)"
		Don't tick "Use Output window"
		Tick "Close on exit"
- Click the "Ok" button

Step 2: Find position
- Check the index position it is in the external tools list. By default mine are at positions 7. (I think by default Create GUID is no. 1!)

Step 3: Hook it up to the context menus
- Go to the menu: Tools | Customize | Commands
- Click the "Context menu" radio option
- Scroll down to "Project and Solution Context Menus | Item" (nightmare long menu, type "Proj" to get roughly to the right place)
- Click the "Add Command" button
- Select the category: "Tools" and Command: "External Command 7" (or whatever your position is you got from the "Weird Step 2")
- Hit the "Ok" button
- Move them around till you are happy with their order (I usually put them somewhere below "Open With...")

Ref: http://nickmeldrum.com/blog/how-to-run-powershell-scripts-from-solution-explorer-in-visual-studio-2010
 #>

$baseLocation = "D:\Projects\LI\SourceCode\li-frontend-modules\"
$serviceDebugFolder = $baseLocation + "LI.ApiHostService\bin\Debug\"
$servicePath = $serviceDebugFolder + "LI.ApiHostService.exe"
$serviceName = "LIApiHostService-Debug"
$machineName = $env:computername

function StartService
{
	Write-Host "Starting service" $args[0] "....."
	Start-Service -name $args[0]
	$servicePrior = Get-Service $args[0]
	Write-Host $servicePrior.status	
}

function StopService
{
	Write-Host "Stopping service" $args[0] "....."
	Stop-Service -name $args[0]
	$servicePrior = Get-Service $args[0]
	Write-Host $servicePrior.status	
}

function InstallService
{	
	Write-Host "Installing service...."
	Invoke-Command -ScriptBlock { C:\WINDOWS\Microsoft.NET\Framework64\v4.0.30319\InstallUtil.exe "$servicePath"}
	Write-Host "Service installed successfully."	
}

function UninstallService
{
	Write-Host "Uninstalling service...."
	Invoke-Command -ScriptBlock { C:\WINDOWS\Microsoft.NET\Framework64\v4.0.30319\InstallUtil.exe /u "$servicePath"}
	Write-Host "Service uninstalled successfully."
}

function IIS_Reset
{	
	Invoke-Command -ScriptBlock { iisreset }	
}

function UpdateConfig
{	
	ChangeServiceName
	$webConfig = $baseLocation + "LI.Web\App_Data\WebPlaceholder.xml"	
	(Get-Content $webConfig) | Foreach-Object {$_ -replace '<placeholder name="ServiceBaseAddress" value="http://192.168.10.165:9100/"','<placeholder name="ServiceBaseAddress" value="http://localhost:9995/"'} | Out-File $webConfig -Encoding "UTF8"
	$webApiConfig = $baseLocation + "LI.WebApi\App_Data\WebPlaceholder.xml"	
	(Get-Content $webApiConfig) | Foreach-Object {$_ -replace '<placeholder name="ServiceBaseAddress" value="http://192.168.10.165:9100/"','<placeholder name="ServiceBaseAddress" value="http://localhost:9995/"'} | Out-File $webApiConfig -Encoding "UTF8"
	$rabbitMqConfig = $serviceDebugFolder + "Config\RabbitMQConfiguration.json"
	$rbDefaultExchange = '"li-fe-exchange-default-' + $machineName + '"'
	$rbExportReportQueue = '"li-fe-export-report-queue-' + $machineName + '"'
	(Get-Content $rabbitMqConfig) | Foreach-Object {$_ -replace '"li-fe-exchange-default"',$rbDefaultExchange ` -replace '"li-fe-export-report-queue"',$rbExportReportQueue} | Out-File $rabbitMqConfig -Encoding "UTF8"
}

function ChangeServiceName
{
	$serviceConfig = $serviceDebugFolder + "LI.ApiHostService.exe.config"
	(Get-Content $serviceConfig) | Foreach-Object {$_ -replace '<add key="ServiceName" value="LIApiHostService"','<add key="ServiceName" value="LIApiHostService-Debug"' ` -replace '<add key="ServiceDisplayName" value="Legal Intelligence - Api host Service"','<add key="ServiceDisplayName" value="Legal Intelligence - Api host Service-Debug"' ` -replace '<add key="BaseAddress" value="http://\+:9100/"','<add key="BaseAddress" value="http://+:9995/"'} | Out-File $serviceConfig -Encoding "UTF8"
}

function CopyFiles
{
	$resourcePath = Join-Path $serviceDebugFolder "AppResources"
	If(![System.IO.Directory]::Exists($resourcePath)){
		New-Item -ItemType Directory -Force -Path $resourcePath
	}
	Copy-Item "$(Join-Path $baseLocation "LI.Resources\AppResources\*")" $resourcePath -Force -Recurse
}

function Main
{	
	Write-Host "------------------------------------------------"
	Write-Host "1. Start Service`n"
	Write-Host "2. Stop Service`n"
	Write-Host "3. Install Service`n"
	Write-Host "4. Uninstall Service`n"
	Write-Host "5. IIS Reset`n"
	Write-Host "6. Exit`n"
	Write-Host "------------------------------------------------"	
	[int]$stepChoice = read-host 'Choose option'
	
	switch ($stepChoice)
	{
		1 {
			CopyFiles
			UpdateConfig
			StartService $serviceName
			Main
			break
		}
		2 {
			StopService $serviceName
			Main
			break
		} 
		3 {
			ChangeServiceName
			InstallService
			Main
			break
		}
		4 {
			ChangeServiceName
			UninstallService
			Main
			break
		}	
		5 {
			IIS_Reset
			Main
			break
		}
		6 {
			exit
			break
		}		
		default 
		{
			"`nInvalid input..."
			Main
			break
		}
	}
	
	
	Write-Host $stepChoice
}

Write-Host "------------------------------------------------"
Write-Host "Welcome to LI.ApiHostService debug setup script"
Main
