#################################################
#
# Main script to run batch job
# Usage: ./RunBatch.ps1 -BatchJob AlertsSelectorAndSender
#
#################################################

param([Parameter(Mandatory=$true)][string]$BatchJob)

[string]$SCRIPT_DIRECTORY = Split-Path ($MyInvocation.MyCommand.Path) -Parent

# Import script
. "$(Join-Path $SCRIPT_DIRECTORY "Config.ps1")"
. "$(Join-Path $SCRIPT_DIRECTORY "Logger.ps1")"

function Get-LogFile {
	param([Parameter(Mandatory=$true)][string]$JobName)
	
	$now = Get-Date -format "yyyyMMddHHmmss"
	return "$(Join-Path $LOG_FOLDER_PATH "$($JobName)_$($now).log")"
}

If(![System.IO.Directory]::Exists($LOG_FOLDER_PATH)){	
	New-Item -ItemType Directory -Force -Path $LOG_FOLDER_PATH
	Log-Info "$($LOG_FOLDER_PATH) does not exist. Directory is created."
}

switch ($BatchJob.ToLower())
{
	"alertsselectorandsender" {
		$logPath = Get-LogFile -JobName "AlertsSelectorAndSender"
		& "$(Join-Path $SCRIPT_DIRECTORY "AlertsSelectorAndSender.ps1")" | Tee-Object -FilePath $logPath
	}
	"alertsselectorcomposerandsender" {
		$logPath = Get-LogFile -JobName "AlertsSelectorComposerAndSender"
		& "$(Join-Path $SCRIPT_DIRECTORY "AlertsSelectorComposerAndSender.ps1")" | Tee-Object -FilePath $logPath
	}
	"dailyrun" {
		$logPath = Get-LogFile -JobName "DailyRun"
		& "$(Join-Path $SCRIPT_DIRECTORY "DailyRun.ps1")" | Tee-Object -FilePath $logPath
	}
	"startofweek" {
		$logPath = Get-LogFile -JobName "StartOfWeek"
		& "$(Join-Path $SCRIPT_DIRECTORY "StartOfWeek.ps1")" | Tee-Object -FilePath $logPath
	}
	"startofmonth" {
		$logPath = Get-LogFile -JobName "StartOfMonth"
		& "$(Join-Path $SCRIPT_DIRECTORY "StartOfMonth.ps1")" | Tee-Object -FilePath $logPath
	}
	"inactiveuseremailcampaign" {
		$logPath = Get-LogFile -JobName "InactiveUserEmailCampaign"
		& "$(Join-Path $SCRIPT_DIRECTORY "InactiveUserEmailCampaign.ps1")" | Tee-Object -FilePath $logPath
	}
	"dailybekendmakingen" {
		$logPath = Get-LogFile -JobName "DailyBekendmakingen"
		& "$(Join-Path $SCRIPT_DIRECTORY "DailyBekendmakingen.ps1")" | Tee-Object -FilePath $logPath
	}
	default {
		Log-Error -ShortMessage "Unknown batch job."
		exit
	}
}