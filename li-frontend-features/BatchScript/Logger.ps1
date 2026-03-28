#################################################
#
# Logger
# Logs the message in host and Graylog
#
#################################################

[string]$SCRIPT_DIRECTORY = Split-Path ($MyInvocation.MyCommand.Path) -Parent

# Import script
. "$(Join-Path $SCRIPT_DIRECTORY "Config.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "GraylogLogger.ps1")"

function Write-HostMessage {
	param([Parameter(Mandatory=$true)][string]$Level, [Parameter(Mandatory=$true)][string]$ShortMessage, [string]$FullMessage)
	
	$now = Get-Date -format "yyyy-MM-dd HH:mm:ss,fff"
	Write-Output "$($Level)	$($now)	$($ShortMessage)	$($FullMessage)"
}

function Write-Log {
	param([Parameter(Mandatory=$true)][string]$Level, [Parameter(Mandatory=$true)][string]$ShortMessage, [string]$FullMessage)
	
	If([string]::IsNullOrWhiteSpace($FullMessage)){
		$FullMessage = ""
	}
	Write-HostMessage -Level $level -ShortMessage $ShortMessage -FullMessage $FullMessage
	If($ENABLE_GRAYLOG_LOGGING){
		Send-GelfMessage -Level $level -ShortMessage $ShortMessage -FullMessage $FullMessage
	}
}

# Logs information message
function Log-Info {
	param([Parameter(Mandatory=$true)][string]$ShortMessage, [string]$FullMessage)
	
	$level = "INFO"
	Write-Log -Level $level -ShortMessage $ShortMessage -FullMessage $FullMessage
}

# Logs warning message
function Log-Warning {
	param([Parameter(Mandatory=$true)][string]$ShortMessage, [string]$FullMessage)
	
	$level = "WARN"
	Write-Log -Level $level -ShortMessage $ShortMessage -FullMessage $FullMessage
}

# Logs error message
function Log-Error {
	param([Parameter(Mandatory=$true)][string]$ShortMessage, [string]$FullMessage)
	
	$level = "ERROR"
	Write-Log -Level $level -ShortMessage $ShortMessage -FullMessage $FullMessage
}

# Logs exception
function Log-Exception {
	param([Parameter(Mandatory=$true)][System.Exception]$Exception)
	
	$errorMessage = $PSItem.Exception.Message
	$errorMessageFull = ($PSItem.Exception|format-list -force) | Out-String
	Log-Error -ShortMessage $errorMessage -FullMessage $errorMessageFull
}