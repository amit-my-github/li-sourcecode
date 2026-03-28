#Import script
. "$(Join-Path $SCRIPT_DIRECTORY "initconfig.ps1")"

[string]$WEB_CONFIG_DIRECTORY = Join-Path $CONFIG_PATH "Web"
[string]$API_CONFIG_DIRECTORY = Join-Path $CONFIG_PATH "Api"
[string]$APPSERVER_CONFIG_DIRECTORY = Join-Path $CONFIG_PATH "LIAppServer"

function ExtractConfig {
	SetupConfigDirectory
	
	If(![System.IO.Directory]::Exists($WEB_CONFIG_DIRECTORY)){
		Write-Host "$($WEB_CONFIG_DIRECTORY) does not exist. Creating directory.."
		New-Item -ItemType Directory -Force -Path $WEB_CONFIG_DIRECTORY
		New-Item -ItemType Directory -Force -Path $(Join-Path $WEB_CONFIG_DIRECTORY "App_Data")
		New-Item -ItemType Directory -Force -Path $(Join-Path $WEB_CONFIG_DIRECTORY "Areas")
		New-Item -ItemType Directory -Force -Path $(Join-Path $WEB_CONFIG_DIRECTORY "Config")
		New-Item -ItemType Directory -Force -Path $(Join-Path $WEB_CONFIG_DIRECTORY "Views")
	}
	If(![System.IO.Directory]::Exists($API_CONFIG_DIRECTORY)){
		Write-Host "$($API_CONFIG_DIRECTORY) does not exist. Creating directory.."
		New-Item -ItemType Directory -Force -Path $API_CONFIG_DIRECTORY
		New-Item -ItemType Directory -Force -Path $(Join-Path $API_CONFIG_DIRECTORY "App_Data")
		New-Item -ItemType Directory -Force -Path $(Join-Path $API_CONFIG_DIRECTORY "Config")
	}
	If(![System.IO.Directory]::Exists($APPSERVER_CONFIG_DIRECTORY)){
		Write-Host "$($APPSERVER_CONFIG_DIRECTORY) does not exist. Creating directory.."
		New-Item -ItemType Directory -Force -Path $APPSERVER_CONFIG_DIRECTORY
		New-Item -ItemType Directory -Force -Path $(Join-Path $APPSERVER_CONFIG_DIRECTORY "Config")
	}

	$repositoryDirectory = $(Join-Path $REPOSITORY_BASE_PATH "li-frontend-modules")

	#APPSERVER
	Copy-Item "$(Join-Path $repositoryDirectory "LI.AlertsSelector\app.config")" -Destination "$(Join-Path $APPSERVER_CONFIG_DIRECTORY "LI.AlertsSelector.exe.config")" -Force
	Copy-Item "$(Join-Path $repositoryDirectory "LI.AlertsSender\app.config")" -Destination "$(Join-Path $APPSERVER_CONFIG_DIRECTORY "LI.AlertsSender.exe.config")" -Force
	Copy-Item "$(Join-Path $repositoryDirectory "LI.MQListenerService\app.config")" -Destination "$(Join-Path $APPSERVER_CONFIG_DIRECTORY "LI.MQListenerService.exe.config")" -Force
	Copy-Item "$(Join-Path $repositoryDirectory "LI.WcfHostService\app.config")" -Destination "$(Join-Path $APPSERVER_CONFIG_DIRECTORY "LI.WcfHostService.exe.config")" -Force
	Copy-Item "$(Join-Path $repositoryDirectory "LI.StatisticsAggregator\app.config")" -Destination "$(Join-Path $APPSERVER_CONFIG_DIRECTORY "LI.StatisticsAggregator.exe.config")" -Force
	Copy-Item "$(Join-Path $repositoryDirectory "LI.ApiHostService\app.config")" -Destination "$(Join-Path $APPSERVER_CONFIG_DIRECTORY "LI.ApiHostService.exe.config")" -Force
	Copy-Item "$(Join-Path $repositoryDirectory "LI.ApiHostService\MailSettings.config")" -Destination "$(Join-Path $APPSERVER_CONFIG_DIRECTORY "MailSettings.config")" -Force
	Copy-Item "$(Join-Path $repositoryDirectory "LI.NewsletterSender\app.config")" -Destination "$(Join-Path $APPSERVER_CONFIG_DIRECTORY "LI.NewsletterSender.exe.config")" -Force
	Copy-Item "$(Join-Path $repositoryDirectory "LI.AwarenessBoxCleaner\app.config")" -Destination "$(Join-Path $APPSERVER_CONFIG_DIRECTORY "LI.AwarenessBoxCleaner.exe.config")" -Force
	Copy-Item "$(Join-Path $repositoryDirectory "LI.LibraryCatalogImporter\app.config")" -Destination "$(Join-Path $APPSERVER_CONFIG_DIRECTORY "LI.LibraryCatalogImporter.exe.config")" -Force
	Copy-Item "$(Join-Path $repositoryDirectory "LI.PerformanceMetricDataCollector\app.config")" -Destination "$(Join-Path $APPSERVER_CONFIG_DIRECTORY "LI.PerformanceMetricDataCollector.exe.config")" -Force
	
	$tempConfig = $(Join-Path $APPSERVER_CONFIG_DIRECTORY "Config")
	Copy-Item "$(Join-Path $repositoryDirectory "LI.WcfHostService\Config\*")" $tempConfig -Force -Recurse
	Copy-Item "$(Join-Path $repositoryDirectory "LI.AlertsSelector\Config\*")" $tempConfig -Force -Recurse
	Copy-Item "$(Join-Path $repositoryDirectory "LI.AlertsSender\Config\*")" $tempConfig -Force -Recurse
	Copy-Item "$(Join-Path $repositoryDirectory "LI.MQListenerService\Config\*")" $tempConfig -Force -Recurse
	Copy-Item "$(Join-Path $repositoryDirectory "LI.StatisticsAggregator\Config\*")" $tempConfig -Force -Recurse
	Copy-Item "$(Join-Path $repositoryDirectory "LI.ApiHostService\Config\*")" $tempConfig -Force -Recurse
	Copy-Item "$(Join-Path $repositoryDirectory "LI.NewsletterSender\Config\*")" $tempConfig -Force -Recurse
	Copy-Item "$(Join-Path $repositoryDirectory "LI.AwarenessBoxCleaner\Config\*")" $tempConfig -Force -Recurse
	Copy-Item "$(Join-Path $repositoryDirectory "LI.LibraryCatalogImporter\Config\*")" $tempConfig -Force -Recurse
	Copy-Item "$(Join-Path $repositoryDirectory "LI.PerformanceMetricDataCollector\Config\*")" $tempConfig -Force -Recurse
	
	$fe_app_config = $(Join-Path $FRONTEND_CONFIG_BASE_PATH "PlaceholderFiles\AppServer")
	If([System.IO.Directory]::Exists($fe_app_config)){
		Copy-Item "$(Join-Path $fe_app_config "Placeholders.xml")" -Destination "$(Join-Path $tempConfig "Placeholders.xml")" -Force
		Copy-Item "$(Join-Path $fe_app_config "secrets.xml")" -Destination "$(Join-Path $tempConfig "secrets.xml")" -Force
	}
	
	#WEB
	Copy-Item "$(Join-Path $repositoryDirectory "LI.Web\App_Data\*")" $(Join-Path $WEB_CONFIG_DIRECTORY "App_Data") -Force -Recurse
	Copy-Item "$(Join-Path $repositoryDirectory "LI.Web\Config\*")" $(Join-Path $WEB_CONFIG_DIRECTORY "Config") -Force -Recurse
	Copy-Item "$(Join-Path $repositoryDirectory "LI.Web\Areas\web.config")" -Destination "$(Join-Path $WEB_CONFIG_DIRECTORY "Areas\web.config")" -Force
	Copy-Item "$(Join-Path $repositoryDirectory "LI.Web\Views\web.config")" -Destination "$(Join-Path $WEB_CONFIG_DIRECTORY "Views\web.config")" -Force
	Copy-Item "$(Join-Path $repositoryDirectory "LI.Web\web.config")" -Destination "$(Join-Path $WEB_CONFIG_DIRECTORY "web.config")" -Force
	#Copy-Item "$(Join-Path $repositoryDirectory "LI.Web\agent-config.txt")" -Destination "$(Join-Path $WEB_CONFIG_DIRECTORY "agent-config.txt")" -Force
	#Copy-Item "$(Join-Path $repositoryDirectory "LI.Web\agent-config_IdP.txt")" -Destination "$(Join-Path $WEB_CONFIG_DIRECTORY "agent-config_IdP.txt")" -Force
	
	$fe_web_config = $(Join-Path $FRONTEND_CONFIG_BASE_PATH "PlaceholderFiles\Web")
	If([System.IO.Directory]::Exists($fe_web_config)){
		Copy-Item "$(Join-Path $fe_web_config "WebPlaceholder.xml")" -Destination "$(Join-Path $WEB_CONFIG_DIRECTORY "App_Data\WebPlaceholder.xml")" -Force
		Copy-Item "$(Join-Path $fe_web_config "secrets.xml")" -Destination "$(Join-Path $WEB_CONFIG_DIRECTORY "App_Data\secrets.xml")" -Force
	}

	#API
	Copy-Item "$(Join-Path $repositoryDirectory "LI.WebApi\App_Data\*")" $(Join-Path $API_CONFIG_DIRECTORY "App_Data") -Force -Recurse
	Copy-Item "$(Join-Path $repositoryDirectory "LI.WebApi\Config\*")" $(Join-Path $API_CONFIG_DIRECTORY "Config") -Force -Recurse
	Copy-Item "$(Join-Path $repositoryDirectory "LI.WebApi\web.config")" -Destination "$(Join-Path $API_CONFIG_DIRECTORY "web.config")" -Force

	return $True
}

function SetupConfigDirectory {
	If(![System.IO.Directory]::Exists($CONFIG_PATH)){
		Write-Host "$($CONFIG_PATH) does not exist. Creating directory.."
		New-Item -ItemType Directory -Force -Path $CONFIG_PATH
	}
	else
	{
		Write-Host "Cleaning $($CONFIG_PATH)"
		[string]$allItems = Join-Path $CONFIG_PATH "*"
		Remove-Item $CONFIG_PATH -Force -Recurse	
	}
}

function UpdateWebConfiguration {
	param([string]$buildNo="")
	
	$now = Get-Date -format "yyyyMMddHHmmss"
	
	#$placeholderFile = Join-Path $WEBSITE_DEPLOYMENT_PATH "App_Data\WebPlaceholder.xml"
	#(Get-Content $placeholderFile) | Foreach-Object {$_ -replace '192\.168\.10\.165:9100','192.168.10.203:9100' ` -replace 'localhost/LIWeb','local-web.legalintelligence.com' ` -replace 'D:\\Projects\\LI\\SourceCode\\li-frontend-modules\\LI.Web\\agent-config.txt','E:\LI_DEV\FrontEnd_Config\agent-config.txt' ` -replace 'D:\\Projects\\LI\\SourceCode\\li-frontend-modules\\LI.Web',$WEBSITE_DEPLOYMENT_PATH ` -replace 'D:\\Projects\\LI\\SourceCode\\li-frontend-modules\\LI.ApiHostService',$WEBSITE_DEPLOYMENT_PATH ` -replace 'D:\\Temp','E:\Temp'} | Out-File $placeholderFile -Encoding "UTF8"

	$serviceClient = Join-Path $WEBSITE_DEPLOYMENT_PATH "Config\ServiceClient.config"
	(Get-Content $serviceClient) | Foreach-Object {$_ -replace '192\.168\.10\.165','192.168.10.203'} | Out-File $serviceClient -Encoding "UTF8"
	
	$contentVersion = "add key=`"ContentVersion`" value=`"$($now)`""
	$appSettings = Join-Path $WEBSITE_DEPLOYMENT_PATH "Config\AppSettings.config"
	(Get-Content $appSettings) | Foreach-Object {$_ -replace 'add key="ContentVersion" value="20180912"',$contentVersion} | Out-File $appSettings -Encoding "UTF8"

	$webConfig = Join-Path $WEBSITE_DEPLOYMENT_PATH "web.config"
	(Get-Content $webConfig) | Foreach-Object {$_ -replace 'compilation debug="true"','compilation debug="false"' ` -replace 'data source=192\.168\.10\.203\\SQLEXP2019; database=LI_SESSION; uid=sa; pwd=Password12@','data source=192.168.10.203\SQLEXP2019; database=LI_SESSION_QA; uid=sa; pwd=Password12@' ` -replace 'D:\\Projects\\LI\\SourceCode\\li-frontend-modules\\secrets\.xml','App_Data\secrets.xml'} | Out-File $webConfig -Encoding "UTF8"
	
	$applicationLog4Net = Join-Path $WEBSITE_DEPLOYMENT_PATH "Config\ApplicationLog4Net.config"
	(Get-Content $applicationLog4Net) | Foreach-Object {$_ -replace 'D:\\LI_LOG','E:\LI_LOG'} | Out-File $applicationLog4Net -Encoding "UTF8"	
}

function UpdateApiConfiguration {
	$placeholderFile = Join-Path $API_DEPLOYMENT_PATH "App_Data\WebPlaceholder.xml"
	(Get-Content $placeholderFile) | Foreach-Object {$_ -replace '192\.168\.10\.165:9100','192.168.10.203:9100' ` -replace 'localhost/LIWebApi','local-api.legalintelligence.com:9200' ` -replace 'localhost/LIWeb','local-web.legalintelligence.com'} | Out-File $placeholderFile -Encoding "UTF8"
	
	$applicationLog4Net = Join-Path $API_DEPLOYMENT_PATH "Config\ApplicationLog4Net.config"
	(Get-Content $applicationLog4Net) | Foreach-Object {$_ -replace 'D:\\Projects\\LI\\SourceCode\\li-frontend-modules\\LI.WebApi',$API_DEPLOYMENT_PATH} | Out-File $applicationLog4Net -Encoding "UTF8"
	
	(Get-Content $applicationLog4Net) | Foreach-Object {$_ -replace 'D:\\LI_LOG','E:\LI_LOG'} | Out-File $applicationLog4Net -Encoding "UTF8"
}

function UpdateAppServerConfiguration {	
	param([string]$buildNo="")

	$alertsSelectorLog4Net = Join-Path $APPSERVER_DEPLOYMENT_PATH "Config\AlertsSelectorLog4Net.config"
	(Get-Content $alertsSelectorLog4Net) | Foreach-Object {$_ -replace 'D:\\LI_LOG','E:\LI_LOG'} | Out-File $alertsSelectorLog4Net -Encoding "UTF8"

	$alertsSenderLog4Net = Join-Path $APPSERVER_DEPLOYMENT_PATH "Config\AlertsSenderLog4Net.config"
	(Get-Content $alertsSenderLog4Net) | Foreach-Object {$_ -replace 'D:\\LI_LOG','E:\LI_LOG'} | Out-File $alertsSenderLog4Net -Encoding "UTF8"

	$applicationLog4Net = Join-Path $APPSERVER_DEPLOYMENT_PATH "Config\ApplicationLog4Net.config"
	(Get-Content $applicationLog4Net) | Foreach-Object {$_ -replace 'D:\\LI_LOG','E:\LI_LOG'} | Out-File $applicationLog4Net -Encoding "UTF8"

	$liMQListenerServiceLog4Net = Join-Path $APPSERVER_DEPLOYMENT_PATH "Config\LIMQListenerServiceLog4Net.config"
	(Get-Content $liMQListenerServiceLog4Net) | Foreach-Object {$_ -replace 'D:\\LI_LOG','E:\LI_LOG'} | Out-File $liMQListenerServiceLog4Net -Encoding "UTF8"

	$liServicesLog4Net = Join-Path $APPSERVER_DEPLOYMENT_PATH "Config\LIServicesLog4Net.config"
	(Get-Content $liServicesLog4Net) | Foreach-Object {$_ -replace 'D:\\LI_LOG','E:\LI_LOG'} | Out-File $liServicesLog4Net -Encoding "UTF8"
	
	$wcfHostLog4Net = Join-Path $APPSERVER_DEPLOYMENT_PATH "Config\WcfHostLog4Net.config"
	(Get-Content $wcfHostLog4Net) | Foreach-Object {$_ -replace 'D:\\LI_LOG','E:\LI_LOG'} | Out-File $wcfHostLog4Net -Encoding "UTF8"
	
	$newsletterSenderLog4Net = Join-Path $APPSERVER_DEPLOYMENT_PATH "Config\NewsletterSenderLog4Net.config"
	(Get-Content $newsletterSenderLog4Net) | Foreach-Object {$_ -replace 'D:\\LI_LOG','E:\LI_LOG'} | Out-File $newsletterSenderLog4Net -Encoding "UTF8"
	
	$awarenessBoxCleanerLog4Net = Join-Path $APPSERVER_DEPLOYMENT_PATH "Config\AwarenessBoxCleanerLog4Net.config"
	(Get-Content $awarenessBoxCleanerLog4Net) | Foreach-Object {$_ -replace 'D:\\LI_LOG','E:\LI_LOG'} | Out-File $awarenessBoxCleanerLog4Net -Encoding "UTF8"
	
	$statisticsAggregatorLog4Net = Join-Path $APPSERVER_DEPLOYMENT_PATH "Config\LIStatisticsAggregatorLog4Net.config"
	(Get-Content $statisticsAggregatorLog4Net) | Foreach-Object {$_ -replace 'D:\\LI_LOG','E:\LI_LOG'} | Out-File $statisticsAggregatorLog4Net -Encoding "UTF8"	
	
	$libraryCatalogImporterLog4Net = Join-Path $APPSERVER_DEPLOYMENT_PATH "Config\LibraryCatalogImporterLog4Net.config"
	(Get-Content $libraryCatalogImporterLog4Net) | Foreach-Object {$_ -replace 'D:\\LI_LOG','E:\LI_LOG'} | Out-File $libraryCatalogImporterLog4Net -Encoding "UTF8"	
	
	$performanceMetricDataCollectorLog4Net = Join-Path $APPSERVER_DEPLOYMENT_PATH "Config\PerformanceMetricDataCollectorLog4Net.config"
	(Get-Content $performanceMetricDataCollectorLog4Net) | Foreach-Object {$_ -replace 'D:\\LI_LOG','E:\LI_LOG'} | Out-File $performanceMetricDataCollectorLog4Net -Encoding "UTF8"	

	$solrClientLog4Net = Join-Path $APPSERVER_DEPLOYMENT_PATH "Config\SolrClientLog4Net.config"
	(Get-Content $solrClientLog4Net) | Foreach-Object {$_ -replace 'D:\\LI_LOG','E:\LI_LOG'} | Out-File $solrClientLog4Net -Encoding "UTF8"

	$mailSmtpSettings = Join-Path $APPSERVER_DEPLOYMENT_PATH "MailSettings.config"
	(Get-Content $mailSmtpSettings) | Foreach-Object {$_ -replace 'D:\\LI_LOG','E:\LI_LOG'} | Out-File $mailSmtpSettings -Encoding "UTF8"

	#$placeholderFile = Join-Path $APPSERVER_DEPLOYMENT_PATH "Config\Placeholders.xml"
	#(Get-Content $placeholderFile) | Foreach-Object {$_ -replace '192\.168\.10\.165:9901','192.168.10.203:9901' ` -replace 'localhost/LIWeb','local-web.legalintelligence.com' ` -replace 'D:\\Projects\\LI\\SourceCode\\li-frontend-modules\\LI.ApiHostService',$APPSERVER_DEPLOYMENT_PATH ` -replace 'D:\\LI_LOG','E:\LI_LOG' ` -replace 'D:\\StopWords','E:\StopWords' ` -replace 'Server=10\.0\.0\.107\\SQL2019;UID=liigl;PWD=liigl;database=LegalIntelligence;Connect Timeout=200','Server=192.168.10.203\SQLEXP2019;UID=sa;PWD=Password12@;database=LI_DEV_QA;Connect Timeout=200' ` -replace 'DEV_Logging','QA_Logging' ` -replace 'DEV_SecurityLog','QA_SecurityLog' ` -replace 'LICATALOG_@COMPID@_NW','LICATALOG_@COMPID@_DEVQA_NW' ` -replace 'https://test.legalintelligence.com/catalogs/@ID@','https://local-web.legalintelligence.com/catalogs/@ID@' ` -replace 'data source=10\.0\.0\.107\\SQL2019; initial catalog=LegalIntelligence; user id=liigl; password=liigl;','data source=192.168.10.203\SQLEXP2019; initial catalog=LI_DEV_QA; user id=sa; password=Password12@;'} | Out-File $placeholderFile -Encoding "UTF8"	
	
	$configFile = Join-Path $APPSERVER_DEPLOYMENT_PATH "Config\Config.xml"
	(Get-Content $configFile) | Foreach-Object {$_ -replace 'name="KluwerGASSODetailsID" value="505"','name="KluwerGASSODetailsID" value="100001"' ` -replace 'DEV_Logging','QA_Logging' ` -replace 'DEV_Logging_History','QA_Logging_History' ` -replace 'D:\\Temp','E:\Temp' ` -replace 'D:\\Projects\\LI\\SourceCode\\li-frontend-modules\\secrets\.xml','secrets.xml'} | Out-File $configFile -Encoding "UTF8"
	
	$memcachedConfiguration = Join-Path $APPSERVER_DEPLOYMENT_PATH "Config\MemcachedConfiguration.json"
	(Get-Content $memcachedConfiguration) | Foreach-Object {$_ -replace '"DEV"','"QA"'} | Out-File $memcachedConfiguration -Encoding "UTF8"
	
	$rabbitMQConfiguration = Join-Path $APPSERVER_DEPLOYMENT_PATH "Config\RabbitMQConfiguration.json"
	(Get-Content $rabbitMQConfiguration) | Foreach-Object {$_ -replace 'li-fe-exchange-default','qa-li-fe-exchange-default' ` -replace 'li-fe-export-report-queue','qa-li-fe-export-report-queue'} | Out-File $rabbitMQConfiguration -Encoding "UTF8"

}

