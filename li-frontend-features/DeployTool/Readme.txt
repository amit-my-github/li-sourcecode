1. Verify execution of Powershell scripts is allowed with:
C:\ > Get-ExecutionPolicy

The result should be RemoteSigned or Unrestricted. If scripts are not enabled, run Powershell as Administrator and call:
C:\ > Set-ExecutionPolicy Unrestricted -Scope CurrentUser

2. Configure Git using Powershell

Set the user name and email that will be readable in git log or history:
C:\> git config --global user.name "abc_gwn"
C:\> git config --global user.email "abc@gmail.com"

Note: Your email address for Git should be the same one associated with your Git account.

3. Set bitbucket SSH Key

4. Copy install.ps1 to server and run it in powershell
e.g E:\> ./install.ps1

5. Run E:\Repositories\li-frontend-features\DeployTool\deploy.ps1 -type web|appserver -environment LI-DEV