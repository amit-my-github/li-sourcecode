[string]$REPOSITORY_BASE_PATH = "E:\Repositories"
[string]$REPOSITORY = "li-frontend-features"
[string]$BRANCH = "develop"

$repositoryDirectory = $(Join-Path $REPOSITORY_BASE_PATH $REPOSITORY)
$gitFolder = $(Join-Path $repositoryDirectory ".git")
If(![System.IO.Directory]::Exists($repositoryDirectory)){
	Write-Host "cloning $($REPOSITORY)..."
	git clone "git@bitbucket.org:legalintelligence/$($REPOSITORY).git" "$($repositoryDirectory)"
	git --git-dir="$($gitFolder)" --work-tree="$($repositoryDirectory)" fetch origin
}
Write-Host "checkout $($REPOSITORY)..."
git --git-dir="$($gitFolder)" --work-tree="$($repositoryDirectory)" checkout -f "$($BRANCH)"
Write-Host "pulling $($REPOSITORY)..."
git --git-dir="$($gitFolder)" --work-tree="$($repositoryDirectory)" pull -v --progress "origin"