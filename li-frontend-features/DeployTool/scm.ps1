#Import script
. "$(Join-Path $SCRIPT_DIRECTORY "initconfig.ps1")"

function GetLatest {
	param([Parameter(Mandatory=$true)][string]$repository, [Parameter(Mandatory=$true)][string]$branch)

	$repositoryDirectory = $(Join-Path $REPOSITORY_BASE_PATH $repository)
	If(![System.IO.Directory]::Exists($repositoryDirectory)){
		Write-Host "cloning $($repository)..."
		git clone "git@bitbucket.org:legalintelligence/$($repository).git" "$($repositoryDirectory)"
		git --git-dir="$(Join-Path $repositoryDirectory ".git")" --work-tree="$($repositoryDirectory)" fetch origin
	}
	Write-Host "checkout $($repository)..."
	git --git-dir="$(Join-Path $repositoryDirectory ".git")" --work-tree="$($repositoryDirectory)" checkout -f "$($branch)"
	Write-Host "pulling $($repository)..."
	git --git-dir="$(Join-Path $repositoryDirectory ".git")" --work-tree="$($repositoryDirectory)" pull -v --progress "origin"
	return $True
}
