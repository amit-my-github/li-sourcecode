SET Source= E:\Programs\Jenkins\jobs\LICM\jobs\%PROMOTED_JOB_NAME%\builds\%PROMOTED_NUMBER%\archive\CM_Build
SET Destination=E:\OwnCloud\CM-Releases\Application\%PROMOTED_JOB_NAME%\%PROMOTED_NUMBER%

ECHO|set /p="%PROMOTED_NUMBER%"> E:\OwnCloud\CM-Releases\Application\%PROMOTED_JOB_NAME%\latest.txt

MD %Destination%
COPY %Source%\CM_Release.zip %Destination%\CM_Release.zip
COPY %Source%\checksum.txt %Destination%\checksum.txt