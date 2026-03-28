#################################################
#
# AlertsSelectorComposerAndSender
#
# - Selects alerts
# - Compose alerts
# - Forces solr slaves to replicate
# - Sends alerts
#
# Solr replication is required in order to prevent 
# dead links due to missing content in case a slave
# has not all recent master content.
#
#################################################

[string]$SCRIPT_DIRECTORY = Split-Path ($MyInvocation.MyCommand.Path) -Parent

# Import script
. "$(Join-Path $SCRIPT_DIRECTORY "Config.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "Logger.ps1")"

$PSversion = $PSVersionTable.PSVersion.Major

Log-Info -ShortMessage "AlertsSelectorComposerAndSender batch is started."

# Check running status
If(!((Get-Process "LI.AlertsSelector" -ErrorAction SilentlyContinue) -eq $Null)){
	Log-Warning -ShortMessage "LI.AlertsSelector application is already running."
	Exit
}
If(!((Get-Process "LI.AlertsComposer" -ErrorAction SilentlyContinue) -eq $Null)){
	Log-Warning -ShortMessage "LI.AlertsComposer application is already running."
	Exit
}
If(!((Get-Process "LI.AlertsSenderNew" -ErrorAction SilentlyContinue) -eq $Null)){
	Log-Warning -ShortMessage "LI.AlertsSenderNew application is already running."
	Exit
}

$response = $Null

# First select Alerts
Log-Info -ShortMessage "LI.AlertsSelector process is started."
& "$(Join-Path $APPSERVER_FOLDER_PATH "LI.AlertsSelector.exe")"
Log-Info -ShortMessage "LI.AlertsSelector process is completed."

# Then compose alerts
Log-Info -ShortMessage "LI.AlertsComposer process is started."
& "$(Join-Path $APPSERVER_FOLDER_PATH "LI.AlertsComposer.exe")"
Log-Info -ShortMessage "LI.AlertsComposer process is completed."

# Force replication for each slave
# Use the wait flag to ensure replication has taken place
If($ENABLE_AWARENESSBOX_REPLICATION){
	ForEach ($Slave in $AWARENESSBOX_SLAVES)
	{
		If(![string]::IsNullOrWhiteSpace($Slave)){
			Log-Info -ShortMessage "Replication is started for $($Slave)."
			$url = "$($Slave)/replication?command=fetchindex&wait=true"
			try {
				$response = Invoke-WebRequest -Uri $url -TimeoutSec $WEBREQUEST_TIMEOUT
				Log-Info -ShortMessage "Output of replication call for $($url)" -FullMessage $response.Content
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
			Log-Info -ShortMessage "Replication is completed for $($Slave)."
		}		
	}
}

# Wait a while
Start-Sleep -s 30

# Finally send alerts
Log-Info -ShortMessage "LI.AlertsSenderNew process is started."
& "$(Join-Path $APPSERVER_FOLDER_PATH "LI.AlertsSenderNew.exe")"
Log-Info -ShortMessage "LI.AlertsSenderNew process is completed."

Log-Info -ShortMessage "AlertsSelectorComposerAndSender batch is completed."

