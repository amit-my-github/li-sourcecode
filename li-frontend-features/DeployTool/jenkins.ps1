#Import script
. "$(Join-Path $SCRIPT_DIRECTORY "initconfig.ps1")"

function GetLatestBuild{
	param([Parameter(Mandatory=$true)][string]$environment)

	#Call API and get xml
	$apiURL = [string]::Format($API_URL, $environment)
	return InvokeApi -apiURL $apiURL
}

function GetAppsLatestBuild{
	param([Parameter(Mandatory=$true)][string]$environment)

	#Call API and get xml
	$apiURL = [string]::Format($API_URL_APPS, $environment)
	return InvokeApi -apiURL $apiURL
}

function GetBuildUrl{
	param([Parameter(Mandatory=$true)][string]$environment, [Parameter(Mandatory=$true)][string]$buildNo)
	return [string]::Format($BUILD_URL, $environment, $buildNo)
}

function GetAppsBuildUrl{
	param([Parameter(Mandatory=$true)][string]$environment, [Parameter(Mandatory=$true)][string]$buildNo)
	return [string]::Format($BUILD_URL_APPS, $environment, $buildNo)
}

function InvokeApi{
	param([Parameter(Mandatory=$true)][string]$apiURL)

	$wc = New-Object System.Net.WebClient
	$auth = 'Basic ' + [System.Convert]::ToBase64String([System.Text.Encoding]::GetEncoding("ISO-8859-1").GetBytes($JENKINS_USERNAME+':'+$JENKINS_PASSWORD))
	$wc.Headers.Add("Authorization", $auth)	
	$output = $wc.DownloadString($apiURL)
	
	#Parse xml
	$doc = [xml]$output
	return $doc.freeStyleProject.lastSuccessfulBuild.number
}