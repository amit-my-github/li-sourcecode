#################################################
#
# InactiveUserEmailCampaign 
#
# Inactive user email batch process
#
#################################################

[string]$SCRIPT_DIRECTORY = Split-Path ($MyInvocation.MyCommand.Path) -Parent

# Import script
. "$(Join-Path $SCRIPT_DIRECTORY "Config.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "Logger.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "IgnoreCertificateCheckFix.ps1")"

$PSversion = $PSVersionTable.PSVersion.Major
$response = $Null

Log-Info -ShortMessage "InactiveUserEmailCampaign batch is started."

# Student email campaign
Log-Info -ShortMessage "EmailCampaignService/InactiveUserEmailCampaign call is started."
try {
	$response = Invoke-WebRequest -Uri "$($WCF_SERVICE_BASE_URL)/EmailCampaignService/InactiveUserEmailCampaign?minDays=90&maxDays=9999" -TimeoutSec $WEBREQUEST_TIMEOUT
	Log-Info -ShortMessage "Output of EmailCampaignService/InactiveUserEmailCampaign call" -FullMessage $response.Content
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
Log-Info -ShortMessage "EmailCampaignService/InactiveUserEmailCampaign call is completed."

Log-Info -ShortMessage "InactiveUserEmailCampaign batch is completed."
