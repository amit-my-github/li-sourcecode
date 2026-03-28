#Main deployment script
#Usage: ./apps-deploy.ps1 -environment LI-APPS-DEV

param([Parameter(Mandatory=$true)][string]$environment, [string]$buildNo="")

#Global variable
[string]$SCRIPT_DIRECTORY = Split-Path ($MyInvocation.MyCommand.Path) -Parent

#Import script
. "$(Join-Path $SCRIPT_DIRECTORY "initconfig.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "jenkins.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "download.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "extractzip.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "serviceutil.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "scm.ps1")"

Write-Output "Started deployment... [ENVIRONMENT]=$($environment)"

#GET build number and url
If([string]::IsNullOrEmpty($buildNo))
{
	$buildNo = GetAppsLatestBuild -environment $environment
}
Write-Output "[BUILD_NO]=$($buildNo)"

[string]$buildUrl = GetAppsBuildUrl -environment $environment -buildNo $buildNo
Write-Output "[BUILD_URL]=$($buildUrl)"

#Download build 
[string]$downloadPath = Join-Path $ZIP_DOWNLOAD_PATH -ChildPath $environment | Join-Path -ChildPath $buildNo
If(![System.IO.Directory]::Exists($downloadPath)){
	Write-Output "$($downloadPath) does not exist. Creating directory.."
	New-Item -ItemType Directory -Force -Path $downloadPath
}
[string]$downloadFile = Join-Path $downloadPath $ARTIFACT_FILE_APPS
$downloadStatus = DownloadFile -url $buildUrl -output $downloadFile -username $JENKINS_USERNAME -password $JENKINS_PASSWORD
if(!$downloadStatus)
{
	Write-Output "Unable to download build."
	exit
}

#Unzip build 
$unzipStatus = Unzip -file $downloadFile -output $UNZIP_PATH_APPS
if(!$unzipStatus)
{
	Write-Output "Unable to unzip build."
	exit
}


#Setup website
Write-Output "Web App deployment is started..."
Write-Output "Cleaning $($WEBSITE_WEBAPP_DEPLOYMENT_PATH)"
Remove-Item "$(Join-Path $WEBSITE_WEBAPP_DEPLOYMENT_PATH "*")" -Force -Recurse

Write-Output "Copying files..."
Copy-Item "$(Join-Path $UNZIP_PATH_APPS "WebApp\*")" $WEBSITE_WEBAPP_DEPLOYMENT_PATH -Force -Recurse

#Copy config
Copy-Item "$(Join-Path $WEBSITE_WEBAPP_CONFIG_PATH "*")" $WEBSITE_WEBAPP_DEPLOYMENT_PATH -Force -Recurse

Write-Output "Web App deployment has been completed."

Invoke-Command -ScriptBlock { iisreset }

Write-Output "Deployment has been completed."