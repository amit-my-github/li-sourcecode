$OpsrampCLientID = "616093"
$source = "https://wk.app.opsramp.com/downloadagentNA.do?action=downloadAgent&clientid=$OpsrampCLientID&primaryChannelId=1&profile=0"
$outpath = "C:\Temp\OpsRampAgent-WoltersKluwer.exe"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
Invoke-WebRequest -Uri $source -OutFile $outpath
Start-Process -Filepath C:\Program Files (x86)\Vistara\Agent\Uninstall.exe
Write-Output "OpsRamp Uninstalled"
Start-Process -Filepath C:\Program Files (x86)\Opsramp\Agent\Uninstall.exe
Write-Output "Old OpsRampAgent Uninstalled"
Remove-Item HKLM:\SOFTWARE\Wow6432Node\OpsRamp -Recurse
Remove-Item HKLM:\SOFTWARE\Wow6432Node\Vistara -Recurse
Start-Sleep -s 10
Start-Process -Filepath "C:\Temp\OpsRampAgent-WoltersKluwer.exe"
Write-Output "OpsRampAgent Installed"
