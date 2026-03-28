#################################################
# 
# StartOfWeek
# 
# StartOfWeek batch will be executed at the beginning of the week.
# - Run company expiry report
# - Run company expiry report for pilot customers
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

# Run company expiry report
Log-Info -ShortMessage "AdminOperationService/CustomerExpiryReport call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/AdminOperationService/CustomerExpiryReport?days=7" -TimeoutSec $WEBREQUEST_TIMEOUT
	Log-Info -ShortMessage "Output of AdminOperationService/CustomerExpiryReport call" -FullMessage $response.Content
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
Log-Info -ShortMessage "AdminOperationService/CustomerExpiryReport call is completed."

# Run company expiry report for pilot customers
Log-Info -ShortMessage "AdminOperationService/PilotCustomerExpiryReport call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/AdminOperationService/PilotCustomerExpiryReport?days=7" -TimeoutSec $WEBREQUEST_TIMEOUT
	Log-Info -ShortMessage "Output of AdminOperationService/PilotCustomerExpiryReport call" -FullMessage $response.Content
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
Log-Info -ShortMessage "AdminOperationService/PilotCustomerExpiryReport call is completed."

Log-Info -ShortMessage "StartOfWeek batch is completed."
