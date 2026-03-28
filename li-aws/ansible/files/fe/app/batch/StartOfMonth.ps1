#################################################
#
# StartOfMonth
#
# StartOfMonth batch will be executed at the beginning of the month.
# - Run company expiry report (regular & pilot customers)
# - Run LI Library book purchase report service
# - Run Source Access-rights change report
# - Run AwarenessBox cleaner console app
# - Run SDU publication titles information report
# - Run Send Academic Book Purchased Report
# - Run Send Internal Academic Book Purchased Report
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

Log-Info -ShortMessage "StartOfMonth batch is started."

# Run company expiry report
Log-Info -ShortMessage "BatchOperationService/CustomerExpiryReport call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/CustomerExpiryReport?days=61" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/CustomerExpiryReport call" -FullMessage $response.Content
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
Log-Info -ShortMessage "BatchOperationService/CustomerExpiryReport call is completed."

# Run company expiry report for pilot customers
Log-Info -ShortMessage "BatchOperationService/PilotCustomerExpiryReport call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/PilotCustomerExpiryReport?days=61" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/PilotCustomerExpiryReport call" -FullMessage $response.Content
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
Log-Info -ShortMessage "BatchOperationService/PilotCustomerExpiryReport call is completed."

# Run LI Library book purchase report service
Log-Info -ShortMessage "BatchOperationService/SendPurchasedBookReport call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/SendPurchasedBookReport?month=0&year=0" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/SendPurchasedBookReport call" -FullMessage $response.Content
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
Log-Info -ShortMessage "BatchOperationService/SendPurchasedBookReport call is completed."

# Run Source access rights change report
Log-Info -ShortMessage "BatchOperationService/SourceAccessRightsChangeReport call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/SourceAccessRightsChangeReport" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/SourceAccessRightsChangeReport call" -FullMessage $response.Content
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
Log-Info -ShortMessage "BatchOperationService/SourceAccessRightsChangeReport call is completed."

# Run AwarenessBox cleaner console app
Log-Info -ShortMessage "LI.AwarenessBoxCleaner process is started."
& "$(Join-Path $APPSERVER_FOLDER_PATH "LI.AwarenessBoxCleaner.exe")"
Log-Info -ShortMessage "LI.AwarenessBoxCleaner process is completed."

# Run SDU publication titles information report
Log-Info -ShortMessage "BatchOperationService/SDUPublicationTitlesInformationReport call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/SDUPublicationTitlesInformationReport" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/SDUPublicationTitlesInformationReport call" -FullMessage $response.Content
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
Log-Info -ShortMessage "BatchOperationService/SDUPublicationTitlesInformationReport call is completed."

# Run To Send Academic Book Purchased Report
Log-Info -ShortMessage "BatchOperationService/SendAcademicBookPurchasedReport call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/SendAcademicBookPurchasedReport" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/SendAcademicBookPurchasedReport call" -FullMessage $response.Content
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
Log-Info -ShortMessage "BatchOperationService/SendAcademicBookPurchasedReport call is completed."

# Run To Send Internal Academic Book Purchased Report
Log-Info -ShortMessage "BatchOperationService/SendInternalAcademicBookPurchasedReport call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/SendInternalAcademicBookPurchasedReport" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/SendInternalAcademicBookPurchasedReport call" -FullMessage $response.Content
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
Log-Info -ShortMessage "BatchOperationService/SendInternalAcademicBookPurchasedReport call is completed."

# Run Send Scheduled Reports
Log-Info -ShortMessage "BatchOperationService/SendScheduledReports?scheduleType=M call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/SendScheduledReports?scheduleType=M" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/SendScheduledReports?scheduleType=M call" -FullMessage $response.Content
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
Log-Info -ShortMessage "BatchOperationService/SendScheduledReports?scheduleType=M call is completed."

Log-Info -ShortMessage "StartOfMonth batch is completed."
