#################################################
#
# StartOfWeek
#
# StartOfWeek batch will be executed at the beginning of the week.
# - Run GDPR clean-up service
# - Run Library book data mismatch finder service
# - Cleanup archive dossiers
# - Process dossier note
# - Run Send Scheduled Reports
#
#################################################

[string]$SCRIPT_DIRECTORY = Split-Path ($MyInvocation.MyCommand.Path) -Parent

# Import script
. "$(Join-Path $SCRIPT_DIRECTORY "Config.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "Logger.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "IgnoreCertificateCheckFix.ps1")"

$PSversion = $PSVersionTable.PSVersion.Major
$response = $Null

Log-Info -ShortMessage "StartOfWeek batch is started."

# Run GDPR clean-up service
Log-Info -ShortMessage "BatchOperationService/CleanupCompanies call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/CleanupCompanies?mode=process" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/CleanupCompanies call" -FullMessage $response.Content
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
Log-Info -ShortMessage "BatchOperationService/CleanupCompanies call is completed."

# Library book data mismatch finder
Log-Info -ShortMessage "BatchOperationService/FindLibraryBookDataMismatch call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/FindLibraryBookDataMismatch" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/FindLibraryBookDataMismatch call" -FullMessage $response.Content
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
Log-Info -ShortMessage "BatchOperationService/FindLibraryBookDataMismatch call is completed."

# Cleanup archive dossiers
Log-Info -ShortMessage "BatchOperationService/CleanupArchiveDossiers call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/CleanupArchiveDossiers" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/CleanupArchiveDossiers call" -FullMessage $response.Content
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
Log-Info -ShortMessage "BatchOperationService/CleanupArchiveDossiers call is completed."

# Process dossier note
Log-Info -ShortMessage "BatchOperationService/ProcessDossierNote call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/ProcessDossierNote" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/ProcessDossierNote call" -FullMessage $response.Content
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
Log-Info -ShortMessage "BatchOperationService/ProcessDossierNote call is completed."

# Run Send Scheduled Reports
Log-Info -ShortMessage "BatchOperationService/SendScheduledReports?scheduleType=W call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/SendScheduledReports?scheduleType=W" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/SendScheduledReports?scheduleType=W call" -FullMessage $response.Content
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
Log-Info -ShortMessage "BatchOperationService/SendScheduledReports?scheduleType=W call is completed."

Log-Info -ShortMessage "StartOfWeek batch is completed."
