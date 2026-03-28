SET Destination=E:\OwnCloud\FE-Releases\Application\%JOB_BASE_NAME%\%BUILD_NUMBER%

MD %Destination%

COPY LI_Build\LI_Release.zip %Destination%\LI_Release.zip

ECHO|set /p="%BUILD_NUMBER%"> E:\OwnCloud\FE-Releases\Application\%JOB_BASE_NAME%\latest.txt