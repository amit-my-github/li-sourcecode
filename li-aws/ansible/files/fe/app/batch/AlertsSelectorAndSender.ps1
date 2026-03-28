#################################################
#
# AlertsSelectorAndSender
#
# - Selects alerts
# - Forces solr slaves to replicate
# - Sends alerts
#
# Solr replication is required in order to prevent
# dead links due to missing content in case a slave
# has not all recent master content.
#
# Usage: 
#	Execute All alerts: ./AlertsSelectorAndSender.ps1
#   Execute only intraday alerts: ./AlertsSelectorAndSender.ps1 -Intraday
#################################################

param([Parameter(Mandatory=$false)][switch]$Intraday = $false)

[string]$SCRIPT_DIRECTORY = Split-Path ($MyInvocation.MyCommand.Path) -Parent

# Import script
. "$(Join-Path $SCRIPT_DIRECTORY "Config.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "Logger.ps1")"

$PSversion = $PSVersionTable.PSVersion.Major

Log-Info -ShortMessage "AlertsSelectorAndSender batch is started."

# Check running status
If(!((Get-Process "LI.AlertsSelector" -ErrorAction SilentlyContinue) -eq $Null)){
	Log-Warning -ShortMessage "LI.AlertsSelector application is already running."
	Exit
}
If(!((Get-Process "LI.AlertsSender" -ErrorAction SilentlyContinue) -eq $Null)){
	Log-Warning -ShortMessage "LI.AlertsSender application is already running."
	Exit
}

$response = $Null

# First select Alerts
if($Intraday -eq $true){
	Log-Info -ShortMessage "LI.AlertsSelector process is started (Only Intraday Alerts)."
	& "$(Join-Path $APPSERVER_FOLDER_PATH "LI.AlertsSelector.exe")" @("intraday:true")
	Log-Info -ShortMessage "LI.AlertsSelector process is completed (Only Intraday Alerts)."	
}
else{
	Log-Info -ShortMessage "LI.AlertsSelector process is started."
	& "$(Join-Path $APPSERVER_FOLDER_PATH "LI.AlertsSelector.exe")"
	Log-Info -ShortMessage "LI.AlertsSelector process is completed."	
}

# Finally send alerts
Log-Info -ShortMessage "LI.AlertsSender process is started."
& "$(Join-Path $APPSERVER_FOLDER_PATH "LI.AlertsSender.exe")"
Log-Info -ShortMessage "LI.AlertsSender process is completed."

Log-Info -ShortMessage "AlertsSelectorAndSender batch is completed."
