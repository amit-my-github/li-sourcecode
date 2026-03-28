#################################################
# 
# DailyBekendmakingen 
# This batch is used to refresh DocumentLink Solr index
# 
#################################################

[string]$SCRIPT_DIRECTORY = Split-Path ($MyInvocation.MyCommand.Path) -Parent

# Import script
. "$(Join-Path $SCRIPT_DIRECTORY "Config.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "Logger.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "IgnoreCertificateCheckFix.ps1")"

$PSversion = $PSVersionTable.PSVersion.Major
$response = $Null

Log-Info -ShortMessage "DailyBekendmakingen batch is started."

# Refresh DocumentLink Solr index using data import handler
Log-Info -ShortMessage "DocumentLink import handler call is started."
try {
	$response = Invoke-WebRequest -Uri "$($DOCUMENTLINK_MASTER_INDEX_URL)/dataimport?command=full-import" -TimeoutSec $WEBREQUEST_TIMEOUT
	Log-Info -ShortMessage "Output of DocumentLink import handler call" -FullMessage $response.Content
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
Log-Info -ShortMessage "DocumentLink import handler call is completed."

Log-Info -ShortMessage "DailyBekendmakingen batch is completed."
