#################################################
#
# DailyRun
#
# Daily batch including admin stuff
# - Clear cache of web server
# - Send e-mails to new users
# - De-activate passive SSO accounts
# - Reset all-in subscriptions
# - Wolters Kluwer access rights report
# - Pilot user mailing
# - Deactivate knowhow of companies
# - Apply book contract
# - User count statistics
# - Send Newsletter
# - Performance metric data collector
# - Upload NPS results
# - Upload Academic Bookshop Metadata
# - Clean-up notifications service
# - Move to alumni company queue processing service
# - Update library catalog document ids service
# - Send NPS feedback service
# - Citation extraction pdf cleanup service
#
#################################################

[string]$SCRIPT_DIRECTORY = Split-Path ($MyInvocation.MyCommand.Path) -Parent

# Import script
. "$(Join-Path $SCRIPT_DIRECTORY "Config.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "Logger.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "IgnoreCertificateCheckFix.ps1")"

$PSversion = $PSVersionTable.PSVersion.Major
$response = $Null

Log-Info -ShortMessage "DailyRun batch is started."

# Clear cache of web server
If($ENABLE_WEBSERVER_CACHE_EXPIRY){
	ForEach ($url in $WEBSERVER_EXPIRY_CACHE_URLS)
	{
		If(![string]::IsNullOrWhiteSpace($url)){
			Log-Info -ShortMessage "Expiry cache call is started for $($url)."
			try {
				$response = Invoke-WebRequest -Uri $url -Headers @{"Host"=$WEBSERVER_EXPIRY_CACHE_REQUEST_HOST; "X-Forwarded-Proto"="https"} -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
				Log-Info -ShortMessage "Output of expiry cache call for $($url)" -FullMessage $response.Content
			}
			catch
			{
				Log-Exception -Exception $PSItem.Exception
			}
			finally
			{
				If($response -ne $Null){
					If($PSversion -gt 4){
						$response.Dispose()
					}
					Else {
						$response = $Null
					}
				}
			}
			Log-Info -ShortMessage "Expiry cache call is completed for $($url)."
		}
	}
}

# Admin operation stuff

# Send e-mails to new users
Log-Info -ShortMessage "BatchOperationService/ActivateUserAccounts call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/ActivateUserAccounts" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/ActivateUserAccounts call" -FullMessage $response.Content
}
catch
{
	Log-Exception -Exception $PSItem.Exception
}
finally
{
	If($response -ne $Null){
		If($PSversion -gt 4){
			$response.Dispose()
		}
		Else {
			$response = $Null
		}
	}
}
Log-Info -ShortMessage "BatchOperationService/ActivateUserAccounts call is completed."

# De-activate passive SSO accounts
Log-Info -ShortMessage "BatchOperationService/DeactivateUserAccounts call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/DeactivateUserAccounts" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/DeactivateUserAccounts call" -FullMessage $response.Content
}
catch
{
	Log-Exception -Exception $PSItem.Exception
}
finally
{
	If($response -ne $Null){
		If($PSversion -gt 4){
			$response.Dispose()
		}
		Else {
			$response = $Null
		}
	}
}
Log-Info -ShortMessage "BatchOperationService/DeactivateUserAccounts call is completed."

# Reset all-in subscriptions
Log-Info -ShortMessage "BatchOperationService/ApplyPublisherContract call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/ApplyPublisherContract" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/ApplyPublisherContract call" -FullMessage $response.Content
}
catch
{
	Log-Exception -Exception $PSItem.Exception
}
finally
{
	If($response -ne $Null){
		If($PSversion -gt 4){
			$response.Dispose()
		}
		Else {
			$response = $Null
		}
	}
}
Log-Info -ShortMessage "BatchOperationService/ApplyPublisherContract call is completed."

# Wolters Kluwer access rights report
Log-Info -ShortMessage "BatchOperationService/WoltersKluwerAccessRightsDeviation call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/WoltersKluwerAccessRightsDeviation?mode=process" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/WoltersKluwerAccessRightsDeviation call" -FullMessage $response.Content
}
catch
{
	Log-Exception -Exception $PSItem.Exception
}
finally
{
	If($response -ne $Null){
		If($PSversion -gt 4){
			$response.Dispose()
		}
		Else {
			$response = $Null
		}
	}
}
Log-Info -ShortMessage "BatchOperationService/WoltersKluwerAccessRightsDeviation call is completed."

# Pilot user mailing
Log-Info -ShortMessage "BatchOperationService/PilotUserMailing call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/PilotUserMailing" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/PilotUserMailing call" -FullMessage $response.Content
}
catch
{
	Log-Exception -Exception $PSItem.Exception
}
finally
{
	If($response -ne $Null){
		If($PSversion -gt 4){
			$response.Dispose()
		}
		Else {
			$response = $Null
		}
	}
}
Log-Info -ShortMessage "BatchOperationService/PilotUserMailing call is completed."

# Deactivate knowhow of deactivated or expired companies
Log-Info -ShortMessage "BatchOperationService/DeactivateKnowhow call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/DeactivateKnowhow" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/DeactivateKnowhow call" -FullMessage $response.Content
}
catch
{
	Log-Exception -Exception $PSItem.Exception
}
finally
{
	If($response -ne $Null){
		If($PSversion -gt 4){
			$response.Dispose()
		}
		Else {
			$response = $Null
		}
	}
}
Log-Info -ShortMessage "BatchOperationService/DeactivateKnowhow call is completed."

# Apply LI Library all-in contract
Log-Info -ShortMessage "BatchOperationService/ApplyBookContract call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/ApplyBookContract" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/ApplyBookContract call" -FullMessage $response.Content
}
catch
{
	Log-Exception -Exception $PSItem.Exception
}
finally
{
	If($response -ne $Null){
		If($PSversion -gt 4){
			$response.Dispose()
		}
		Else {
			$response = $Null
		}
	}
}
Log-Info -ShortMessage "BatchOperationService/ApplyBookContract call is completed."

# User count statistics
Log-Info -ShortMessage "StatisticsAggregator process is started."
& "$(Join-Path $APPSERVER_FOLDER_PATH "LI.StatisticsAggregator.exe")" @("-mode","Process")
Log-Info -ShortMessage "StatisticsAggregator process is completed."

# Send Newsletter
Log-Info -ShortMessage "LI.NewsletterSender process is started."
& "$(Join-Path $APPSERVER_FOLDER_PATH "LI.NewsletterSender.exe")"
Log-Info -ShortMessage "LI.NewsletterSender process is completed."

# Performance Metric data collector
Log-Info -ShortMessage "LI.PerformanceMetricDataCollector process is started."
& "$(Join-Path $APPSERVER_FOLDER_PATH "LI.PerformanceMetricDataCollector.exe")"
Log-Info -ShortMessage "LI.PerformanceMetricDataCollector process is completed."

# Upload NPS results
Log-Info -ShortMessage "BatchOperationService/UploadNPSResults call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/UploadNPSResults" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/UploadNPSResults call" -FullMessage $response.Content
}
catch
{
	Log-Exception -Exception $PSItem.Exception
}
finally
{
	If($response -ne $Null){
		If($PSversion -gt 4){
			$response.Dispose()
		}
		Else {
			$response = $Null
		}
	}
}
Log-Info -ShortMessage "BatchOperationService/UploadNPSResults call is completed."

# Upload Academic Bookshop Metadata
Log-Info -ShortMessage "BatchOperationService/UploadAcademicBookshopMetadata call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/UploadAcademicBookshopMetadata" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/UploadAcademicBookshopMetadata call" -FullMessage $response.Content
}
catch
{
	Log-Exception -Exception $PSItem.Exception
}
finally
{
	If($response -ne $Null){
		If($PSversion -gt 4){
			$response.Dispose()
		}
		Else {
			$response = $Null
		}
	}
}
Log-Info -ShortMessage "BatchOperationService/UploadAcademicBookshopMetadata call is completed."

# Clean-up notifications service
Log-Info -ShortMessage "BatchOperationService/CleanupNotifications call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/CleanupNotifications" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/CleanupNotifications call" -FullMessage $response.Content
}
catch
{
	Log-Exception -Exception $PSItem.Exception
}
finally
{
	If($response -ne $Null){
		If($PSversion -gt 4){
			$response.Dispose()
		}
		Else {
			$response = $Null
		}
	}
}
Log-Info -ShortMessage "BatchOperationService/CleanupNotifications call is completed."

# Move to alumni company queue processing service
Log-Info -ShortMessage "BatchOperationService/ProcessMoveToAlumniCompanyQueue call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/ProcessMoveToAlumniCompanyQueue" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/ProcessMoveToAlumniCompanyQueue call" -FullMessage $response.Content
}
catch
{
	Log-Exception -Exception $PSItem.Exception
}
finally
{
	If($response -ne $Null){
		If($PSversion -gt 4){
			$response.Dispose()
		}
		Else {
			$response = $Null
		}
	}
}
Log-Info -ShortMessage "BatchOperationService/ProcessMoveToAlumniCompanyQueue call is completed."

# Update library catalog document ids service
Log-Info -ShortMessage "BatchOperationService/UpdateLibraryCatalogDocumentIds call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/UpdateLibraryCatalogDocumentIds" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/UpdateLibraryCatalogDocumentIds call" -FullMessage $response.Content
}
catch
{
	Log-Exception -Exception $PSItem.Exception
}
finally
{
	If($response -ne $Null){
		If($PSversion -gt 4){
			$response.Dispose()
		}
		Else {
			$response = $Null
		}
	}
}
Log-Info -ShortMessage "BatchOperationService/UpdateLibraryCatalogDocumentIds call is completed."

# Send NPS feedback service
Log-Info -ShortMessage "BatchOperationService/SendNpsFeedback call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/SendNpsFeedback" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/SendNpsFeedback call" -FullMessage $response.Content
}
catch
{
	Log-Exception -Exception $PSItem.Exception
}
finally
{
	If($response -ne $Null){
		If($PSversion -gt 4){
			$response.Dispose()
		}
		Else {
			$response = $Null
		}
	}
}
Log-Info -ShortMessage "BatchOperationService/SendNpsFeedback call is completed."

# Citation extraction pdf cleanup service
Log-Info -ShortMessage "BatchOperationService/CleanupCitationExtractionPdf call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/CleanupCitationExtractionPdf" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/CleanupCitationExtractionPdf call" -FullMessage $response.Content
}
catch
{
	Log-Exception -Exception $PSItem.Exception
}
finally
{
	If($response -ne $Null){
		If($PSversion -gt 4){
			$response.Dispose()
		}
		Else {
			$response = $Null
		}
	}
}
Log-Info -ShortMessage "BatchOperationService/CleanupCitationExtractionPdf call is completed."

Log-Info -ShortMessage "DailyRun batch is completed."
