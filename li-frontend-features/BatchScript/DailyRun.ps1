#################################################
#
# DailyRun 
#
# Daily batch including admin stuff
# - Clear cache of web server
# - Send e-mails to new users
# - De-activate passive SSO accounts
# - Reset all-in subscriptions
# - Source access rights change report
# - Kluwer access rights report
# - Pilot user mailing
# - User count statistics
# - Send Newsletter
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
				$response = Invoke-WebRequest -Uri $url -Headers @{"Host"=$WEBSERVER_EXPIRY_CACHE_REQUEST_HOST; "X-Forwarded-Proto"="https"} -TimeoutSec $WEBREQUEST_TIMEOUT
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
Log-Info -ShortMessage "AdminOperationService/ActivateUserAccounts call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/AdminOperationService/ActivateUserAccounts" -TimeoutSec $WEBREQUEST_TIMEOUT
	Log-Info -ShortMessage "Output of AdminOperationService/ActivateUserAccounts call" -FullMessage $response.Content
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
Log-Info -ShortMessage "AdminOperationService/ActivateUserAccounts call is completed."

# De-activate passive SSO accounts
Log-Info -ShortMessage "AdminOperationService/DeactivateUserAccounts call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/AdminOperationService/DeactivateUserAccounts" -TimeoutSec $WEBREQUEST_TIMEOUT
	Log-Info -ShortMessage "Output of AdminOperationService/DeactivateUserAccounts call" -FullMessage $response.Content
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
Log-Info -ShortMessage "AdminOperationService/DeactivateUserAccounts call is completed."

# Reset all-in subscriptions
Log-Info -ShortMessage "AdminOperationService/ApplyPublisherContract call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/AdminOperationService/ApplyPublisherContract?productCode=PRD_LI" -TimeoutSec $WEBREQUEST_TIMEOUT
	Log-Info -ShortMessage "Output of AdminOperationService/ApplyPublisherContract call" -FullMessage $response.Content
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
Log-Info -ShortMessage "AdminOperationService/ApplyPublisherContract call is completed."

# Source access rights change report
Log-Info -ShortMessage "AdminOperationService/SourceAccessRightsChangeReport call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/AdminOperationService/SourceAccessRightsChangeReport" -TimeoutSec $WEBREQUEST_TIMEOUT
	Log-Info -ShortMessage "Output of AdminOperationService/SourceAccessRightsChangeReport call" -FullMessage $response.Content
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
Log-Info -ShortMessage "AdminOperationService/SourceAccessRightsChangeReport call is completed."

# Kluwer access rights report
Log-Info -ShortMessage "AdminOperationService/KluwerAccessRightsDeviation call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/AdminOperationService/KluwerAccessRightsDeviation?productCode=PRD_LI" -TimeoutSec $WEBREQUEST_TIMEOUT
	Log-Info -ShortMessage "Output of AdminOperationService/KluwerAccessRightsDeviation call" -FullMessage $response.Content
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
Log-Info -ShortMessage "AdminOperationService/KluwerAccessRightsDeviation call is completed."

# Pilot user mailing
Log-Info -ShortMessage "AdminOperationService/PilotUserMailing call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/AdminOperationService/PilotUserMailing" -TimeoutSec $WEBREQUEST_TIMEOUT
	Log-Info -ShortMessage "Output of AdminOperationService/PilotUserMailing call" -FullMessage $response.Content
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
Log-Info -ShortMessage "AdminOperationService/PilotUserMailing call is completed."

# User count statistics
Log-Info -ShortMessage "StatisticsAggregator process is started."
& "$(Join-Path $APPSERVER_FOLDER_PATH "LI.StatisticsAggregator.exe")" @("-mode","Process")
Log-Info -ShortMessage "StatisticsAggregator process is completed."

# Send Newsletter
Log-Info -ShortMessage "LI.NewsletterSender process is started."
& "$(Join-Path $APPSERVER_FOLDER_PATH "LI.NewsletterSender.exe")"
Log-Info -ShortMessage "LI.NewsletterSender process is completed."

Log-Info -ShortMessage "DailyRun batch is completed."
