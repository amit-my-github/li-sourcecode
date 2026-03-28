#################################################
#
# GraylogLogger
# Logs the message in Graylog application
#
#################################################

[string]$SCRIPT_DIRECTORY = Split-Path ($MyInvocation.MyCommand.Path) -Parent

# Import script
. "$(Join-Path $SCRIPT_DIRECTORY "Config.ps1")"

function Send-UdpDatagram
{
      Param ([string] $EndPoint, 
      [int] $Port, 
      [string] $Message)

      $IP = [System.Net.Dns]::GetHostAddresses($EndPoint) 
      $Address = [System.Net.IPAddress]::Parse($IP) 
      $EndPoints = New-Object System.Net.IPEndPoint($Address, $Port) 
      $Socket = New-Object System.Net.Sockets.UDPClient 
      $EncodedText = [Text.Encoding]::ASCII.GetBytes($Message) 
      $SendMessage = $Socket.Send($EncodedText, $EncodedText.Length, $EndPoints) 
      $Socket.Close() 
}

function Get-GelfMessage
{
	param([Parameter(Mandatory=$true)][string]$Level, [Parameter(Mandatory=$true)][string]$ShortMessage, [string]$FullMessage)
	
	$body = @{
	version="1.1"; 	
	host=[system.environment]::MachineName;
	short_message=$ShortMessage;	
	Level=$Level;	
	Date= Get-Date -format "yyyy-MM-dd HH:mm:ss,fff";
	app=$GRAYLOG_APP_NAME;
	facility=$GRAYLOG_FACILITY_NAME;
	full_message=$FullMessage;
	} | ConvertTo-Json
	return $body
}

function Send-GelfMessage {
	param([Parameter(Mandatory=$true)][string]$Level, [Parameter(Mandatory=$true)][string]$ShortMessage, [string]$FullMessage)
	
	$body = Get-GelfMessage -Level $Level -ShortMessage $ShortMessage -FullMessage $FullMessage
	Send-UdpDatagram -EndPoint $GRAYLOG_IP -Port $GRAYLOG_PORT -Message $body
}