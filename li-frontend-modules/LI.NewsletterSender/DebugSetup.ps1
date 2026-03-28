$baseLocation = "D:\Projects\LI\SourceCode\li-frontend-modules\"
$appDebugFolder = $baseLocation + "LI.NewsletterSender\bin\Debug\"

function CopyFiles
{
	Write-Host "Copy has been started."

	Write-Host "App debug folder path: $($appDebugFolder)"

	$resourcePath = Join-Path $appDebugFolder "AppResources"
	If(![System.IO.Directory]::Exists($resourcePath)){
		New-Item -ItemType Directory -Force -Path $resourcePath
	}

	Write-Host "Copying $(Join-Path $baseLocation "LI.Resources\AppResources\*")"
	Copy-Item "$(Join-Path $baseLocation "LI.Resources\AppResources\*")" $resourcePath -Force -Recurse

	$configPath = Join-Path $appDebugFolder "Config"
	If(![System.IO.Directory]::Exists($configPath)){
		New-Item -ItemType Directory -Force -Path $configPath
	}
	$apiHostServicePath = $baseLocation + "LI.ApiHostService\"

	Write-Host "Copying $($apiHostServicePath)Config\*"
	Copy-item  -Path "$($apiHostServicePath)Config\*" -Destination $configPath -Force -Recurse

	Write-Host "Copying $($apiHostServicePath)MailSettings.config"
	Copy-item  -Path "$($apiHostServicePath)MailSettings.config" -Destination $appDebugFolder -Force

    $imagePath = Join-Path $appDebugFolder "Images"
	If(![System.IO.Directory]::Exists($imagePath)){
		New-Item -ItemType Directory -Force -Path $imagePath
	}
	Write-Host "Copying $($apiHostServicePath)Images\*"
	Copy-item  -Path "$($apiHostServicePath)Images\*" -Destination $imagePath -Force -Recurse

    $fontPath = Join-Path $appDebugFolder "Font"
	If(![System.IO.Directory]::Exists($fontPath)){
		New-Item -ItemType Directory -Force -Path $fontPath
	}
	Write-Host "Copying $($apiHostServicePath)Font\*"
	Copy-item  -Path "$($apiHostServicePath)Font\*" -Destination $fontPath -Force -Recurse

	$contentPath = Join-Path $appDebugFolder "Content"
	If(![System.IO.Directory]::Exists($contentPath)){
		New-Item -ItemType Directory -Force -Path $contentPath
	}
	Write-Host "Copying $($apiHostServicePath)Content\PdfDossier_v2.html"
	Copy-item  -Path "$($apiHostServicePath)Content\PdfDossier_v2.html" -Destination $contentPath -Force -Recurse

	Write-Host "Copy has been completed."
}

CopyFiles
$stepChoice = read-host 'Press enter to exit'
