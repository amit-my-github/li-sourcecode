##################################################################################################
#
# Synchronize Academic Bookshop Order Status
#
##################################################################################################

[string]$SCRIPT_DIRECTORY = Split-Path ($MyInvocation.MyCommand.Path) -Parent

# Import script
. "$(Join-Path $SCRIPT_DIRECTORY "Config.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "Logger.ps1")"

$PSversion = $PSVersionTable.PSVersion.Major
$response = $Null

# Synchronize Academic Bookshop Order Status
Log-Info -ShortMessage "BatchOperationService/UpdateBookshopOrderStatus call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/BatchOperationService/UpdateBookshopOrderStatus" -TimeoutSec $WEBREQUEST_TIMEOUT -UseBasicParsing
	Log-Info -ShortMessage "Output of BatchOperationService/UpdateBookshopOrderStatus call" -FullMessage $response.Content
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
Log-Info -ShortMessage "BatchOperationService/UpdateBookshopOrderStatus call is completed."