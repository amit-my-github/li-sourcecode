#################################################
#
# CleanupLogs
#
# Cleans the (old) usage logs
#
#################################################

[string]$SCRIPT_DIRECTORY = Split-Path ($MyInvocation.MyCommand.Path) -Parent

# Import script
. "$(Join-Path $SCRIPT_DIRECTORY "Config.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "Logger.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "IgnoreCertificateCheckFix.ps1")"

$PSversion = $PSVersionTable.PSVersion.Major
$response = $Null

Log-Info -ShortMessage "CleanupLogs batch is started."

Log-Info -ShortMessage "BatchOperationService/CleanupLogs call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/CleanupLogs" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/CleanupLogs call" -FullMessage $response.Content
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
Log-Info -ShortMessage "BatchOperationService/CleanupLogs call is completed."

Log-Info -ShortMessage "CleanupLogs batch is completed."
