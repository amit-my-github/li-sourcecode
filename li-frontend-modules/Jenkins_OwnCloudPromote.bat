SET Source= E:\Programs\Jenkins\jobs\LI\jobs\%PROMOTED_JOB_NAME%\builds\%PROMOTED_NUMBER%\archive\LI_Build
SET Destination=E:\OwnCloud\FE-Releases\Application\%PROMOTED_JOB_NAME%\%PROMOTED_NUMBER%

ECHO|set /p="%PROMOTED_NUMBER%"> E:\OwnCloud\FE-Releases\Application\%PROMOTED_JOB_NAME%\latest.txt

MD %Destination%
COPY %Source%\LI_Release.zip %Destination%\LI_Release.zip
COPY %Source%\checksum.txt %Destination%\checksum.txt