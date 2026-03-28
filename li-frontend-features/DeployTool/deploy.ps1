#Main deployment script
#Usage: ./deploy.ps1 -type web|appserver -environment LI-DEV

param([Parameter(Mandatory=$true)][string]$type, [Parameter(Mandatory=$true)][string]$environment, [string]$buildNo="")

#Global variable
[string]$SCRIPT_DIRECTORY = Split-Path ($MyInvocation.MyCommand.Path) -Parent

#Import script
. "$(Join-Path $SCRIPT_DIRECTORY "initconfig.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "jenkins.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "download.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "extractzip.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "updateconfig.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "serviceutil.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "scm.ps1")"

Write-Output "Started deployment... [TYPE]=$($type) [ENVIRONMENT]=$($environment)"

#GET build number and url
If([string]::IsNullOrEmpty($buildNo))
{
	$buildNo = GetLatestBuild -environment $environment
}
Write-Output "[BUILD_NO]=$($buildNo)"

[string]$buildUrl = GetBuildUrl -environment $environment -buildNo $buildNo
Write-Output "[BUILD_URL]=$($buildUrl)"

#Download build 
[string]$downloadPath = Join-Path $ZIP_DOWNLOAD_PATH -ChildPath $environment | Join-Path -ChildPath $buildNo
If(![System.IO.Directory]::Exists($downloadPath)){
	Write-Output "$($downloadPath) does not exist. Creating directory.."
	New-Item -ItemType Directory -Force -Path $downloadPath
}
[string]$downloadFile = Join-Path $downloadPath $ARTIFACT_FILE
$downloadStatus = DownloadFile -url $buildUrl -output $downloadFile -username $JENKINS_USERNAME -password $JENKINS_PASSWORD
if(!$downloadStatus)
{
	Write-Output "Unable to download build."
	exit
}

#Unzip build 
$unzipStatus = Unzip -file $downloadFile -output $UNZIP_PATH
if(!$unzipStatus)
{
	Write-Output "Unable to unzip build."
	exit
}

#Get latest repository
Write-Output "Checking li-frontend-modules..."
$scmStatus = GetLatest -repository "li-frontend-modules" -branch "develop"
if(!$scmStatus)
{
	Write-Output "Unable to download repository."
	exit
}

#Extract config
Write-Output "Extracting configs..."
$extractStatus = ExtractConfig
if(!$extractStatus)
{
	Write-Output "Unable to extract config."
	exit
}

switch ($type.ToLower())
{
	"web" {
		#Setup website
		Write-Output "Web server deployment is started..."
		Write-Output "Cleaning $($WEBSITE_DEPLOYMENT_PATH)"
		Remove-Item "$(Join-Path $WEBSITE_DEPLOYMENT_PATH "*")" -Force -Recurse

		Write-Output "Copying files..."
		Copy-Item "$(Join-Path $UNZIP_PATH "Web\*")" $WEBSITE_DEPLOYMENT_PATH -Force -Recurse
		
		#Copy config
		Copy-Item "$(Join-Path $WEB_CONFIG_DIRECTORY "*")" $WEBSITE_DEPLOYMENT_PATH -Force -Recurse

		#Modify config
		UpdateWebConfiguration -buildNo $buildNo

		Write-Output "Web server deployment has been completed."

		#Setup API
		Write-Output "API deployment is started..."
		Write-Output "Cleaning $($API_DEPLOYMENT_PATH)"
		Remove-Item "$(Join-Path $API_DEPLOYMENT_PATH "*")" -Force -Recurse

		Write-Output "Copying files..."
		Copy-Item "$(Join-Path $UNZIP_PATH "Api\*")" $API_DEPLOYMENT_PATH -Force -Recurse
		
		#Copy config
		Copy-Item "$(Join-Path $API_CONFIG_DIRECTORY "*")" $API_DEPLOYMENT_PATH -Force -Recurse

		#Modify config
		UpdateApiConfiguration

		Invoke-Command -ScriptBlock { iisreset }

		Write-Output "API deployment has been completed."
	}
	"appserver" {
		#Update DB
		Write-Output "Database update is started..."
		$dbScmStatus = GetLatest -repository "li-database-config" -branch "frontend-develop"
		if(!$dbScmStatus)
		{
			Write-Output "Unable to download li-database-config repository."
			exit
		}
		$currentPath = Get-Location
		$currentDrive = ((Get-Location).Path.Split(":")).Get(0) + ":"
		CD $REPOSITORY_BASE_DRIVE
		CD $(Join-Path $REPOSITORY_BASE_PATH "li-database-config")
		$env:liquibaseCommand = "--changeLogFile=db.changelog-master.xml " + $DB_CONNECTION + " update"
		liquibase --% %liquibaseCommand%
		CD $currentDrive
		CD $currentPath

		Write-Output "Database update has been completed."

		#Setup appserver
		Write-Output "Application server deployment started..."

		#Stop service
		StopService "LIApiHostService"
		StopService "LIMQListenerService"
		StopService "LIWcfHostService"		
		
		#Uninstall service
		UninstallService "$(Join-Path $APPSERVER_DEPLOYMENT_PATH "LI.ApiHostService.exe")"
		UninstallService "$(Join-Path $APPSERVER_DEPLOYMENT_PATH "LI.MQListenerService.exe")"
		UninstallService "$(Join-Path $APPSERVER_DEPLOYMENT_PATH "LI.WcfHostService.exe")"
		
		Write-Output "Cleaning $($APPSERVER_DEPLOYMENT_PATH)"
		Remove-Item "$(Join-Path $APPSERVER_DEPLOYMENT_PATH "*")" -Force -Recurse

		Write-Output "Copying files..."
		Copy-Item "$(Join-Path $UNZIP_PATH "LIAppServer\*")" $APPSERVER_DEPLOYMENT_PATH -Force -Recurse
		
		#Copy config
		Copy-Item "$(Join-Path $APPSERVER_CONFIG_DIRECTORY "*")" $APPSERVER_DEPLOYMENT_PATH -Force -Recurse

		#Modify config
		UpdateAppServerConfiguration -buildNo $buildNo

		#Install service
		InstallService "$(Join-Path $APPSERVER_DEPLOYMENT_PATH "LI.ApiHostService.exe")"
		InstallService "$(Join-Path $APPSERVER_DEPLOYMENT_PATH "LI.MQListenerService.exe")"
		InstallService "$(Join-Path $APPSERVER_DEPLOYMENT_PATH "LI.WcfHostService.exe")"
		
		#Start service
		StartService "LIApiHostService"
		StartService "LIMQListenerService"
		StartService "LIWcfHostService"
		
		Write-Output "Application server deployment has been completed."
	}
	default{
		Write-Output "Invalid deployment type."
		exit
	}
}
Write-Output "Deployment has been completed."