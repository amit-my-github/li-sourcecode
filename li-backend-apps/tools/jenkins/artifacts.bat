set PROJECT_DEPLOYMENT_PATH=CM_ARTIFACTS
set PROJECT_BUILD_PATH=CM_Build
set PROJECT_ZIPTOOL_PATH=E:\Programs\7-Zip
set PROJECT_ARTIFACT_FILE="CM_Release.zip"
set PROJECT_BUILD_FOLDER_NAME=cm

REM Create folder structure
IF NOT EXIST %PROJECT_DEPLOYMENT_PATH% md %PROJECT_DEPLOYMENT_PATH%
IF NOT EXIST %PROJECT_BUILD_PATH% md %PROJECT_BUILD_PATH%

rem delete all files from defined folders.
del /f /q %PROJECT_DEPLOYMENT_PATH%\*.* /s
del /f /q %PROJECT_BUILD_PATH%\*.* /s


xcopy dist\* %PROJECT_DEPLOYMENT_PATH%\* /s /c /y /e


ECHO|set /p="%JOB_BASE_NAME%-%BUILD_NUMBER%"> %PROJECT_DEPLOYMENT_PATH%\%PROJECT_BUILD_FOLDER_NAME%\build.txt

REM Create zip
"%PROJECT_ZIPTOOL_PATH%\7z.exe" a -tzip %PROJECT_BUILD_PATH%\%PROJECT_ARTIFACT_FILE% .\%PROJECT_DEPLOYMENT_PATH%\* -r

REM Generate checksum file
powershell.exe -ExecutionPolicy Bypass -File "tools\jenkins\checksum.ps1" -zipPath %PROJECT_BUILD_PATH% -zipFileName %PROJECT_ARTIFACT_FILE%