#Usage: DownloadFile -url {url} -output {output} -username {username} -password {password}

function DownloadFile{
	param([Parameter(Mandatory=$true)][string]$url, [Parameter(Mandatory=$true)][string]$output, [string]$username="", [string]$password="")

	#Write-Host $url
	#Write-Host $output
	#Write-Host $username
	#Write-Host $password

	$directoryPath = Split-Path -Path $output
	If(![System.IO.Directory]::Exists($directoryPath)){
		Write-Host "$($directoryPath) does not exist. Creating directory.."
		New-Item -ItemType Directory -Force -Path $directoryPath
	}
	ElseIf([System.IO.File]::Exists($output)){
		Write-Host "$($output) already exists. Deleting file.."
		Remove-Item -Path $output -Force	
	}

	$start_time = Get-Date
	$wc = New-Object System.Net.WebClient
	If(![string]::IsNullOrEmpty($username))
	{
		$auth = 'Basic ' + [System.Convert]::ToBase64String([System.Text.Encoding]::GetEncoding("ISO-8859-1").GetBytes($username+':'+$password))
		$wc.Headers.Add("Authorization", $auth)
	}
	Write-Host "Download is started. Url: $($url)"

	$wc.DownloadFile($url, $output)

	Write-Host "Time taken: $((Get-Date).Subtract($start_time).Seconds) second(s)"
	return $True
}