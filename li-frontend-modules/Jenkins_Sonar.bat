SET SONAR_SCANNER_EXE="E:\Programs\sonar-scanner-6.0.0.81631-net-framework\SonarScanner.MSBuild.exe"
SET MSBUILD_PATH="C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin"
SET LI_COVERAGE_XML_FILE="LICodeCoverage.coveragexml"
SET VSTEST_CONSOLE_EXE="C:\Program Files (x86)\Microsoft Visual Studio\2022\TestAgent\Common7\IDE\CommonExtensions\Microsoft\TestWindow\vstest.console.exe"
SET CODE_COVERAGE_EXE="C:\Program Files (x86)\Microsoft Visual Studio\2022\TestAgent\Team Tools\Dynamic Code Coverage Tools\CodeCoverage.exe"
SET CODE_COVERAGE_FOLDER_NAME="CodeCoverage"
SET SONAR_HOST_URL="http://192.168.10.207:9000"
SET SONAR_LOGIN_TOKEN="e9f15a89f686c3888d21590b1e14c1c383d3aada"
SET SONAR_PROJECT="LICSharp"

%SONAR_SCANNER_EXE% begin /k:%SONAR_PROJECT% /d:sonar.host.url=%SONAR_HOST_URL% /d:sonar.token=%SONAR_LOGIN_TOKEN% /d:sonar.cs.vscoveragexml.reportsPaths=**/%LI_COVERAGE_XML_FILE%

%MSBUILD_PATH%\MSBuild.exe %WORKSPACE%\LegalIntelligence.sln /t:Rebuild /m

if exist "%CODE_COVERAGE_FOLDER_NAME%/" rd /q /s "%CODE_COVERAGE_FOLDER_NAME%"

REM First, get the locality-invariant datetime
FOR /f "tokens=2 delims==" %%I in ('wmic os get localdatetime /format:list') do set datetime=%%I
REM Build the reverse date string YYYYMMDD
SET rdate=%datetime:~0,4%%datetime:~4,2%%datetime:~6,2%
ECHO rdate=%rdate%
REM Built a datetime string YYYYMMDD_hhmmss
SET WORK_FOLDER="%CODE_COVERAGE_FOLDER_NAME%\"%rdate%_%datetime:~8,6% 

MKDIR %WORK_FOLDER%
CD %WORK_FOLDER%

%VSTEST_CONSOLE_EXE% /EnableCodeCoverage "%WORKSPACE%\LI.Configuration.Test\bin\Debug\LI.Configuration.Test.dll"  "%WORKSPACE%\LI.Resources.Test\bin\Debug\LI.Resources.Test.dll" "%WORKSPACE%\LI.Core.Extensions.Test\bin\Debug\LI.Core.Extensions.Test.dll" "%WORKSPACE%\LI.AlertsSelector.Test\bin\Debug\LI.AlertsSelector.Test.dll" "%WORKSPACE%\LI.AlertsSender.Test\bin\Debug\LI.AlertsSender.Test.dll" "%WORKSPACE%\LI.AwarenessBoxCleaner.Test\bin\Debug\LI.AwarenessBoxCleaner.Test.dll" "%WORKSPACE%\LI.BusinessLayer.Test\bin\Debug\LI.BusinessLayer.Test.dll" "%WORKSPACE%\LI.Core.Test\bin\Debug\LI.Core.Test.dll" "%WORKSPACE%\LI.LibraryCatalogImporter.Test\bin\Debug\LI.LibraryCatalogImporter.Test.dll" "%WORKSPACE%\LI.NewsletterSender.Test\bin\Debug\LI.NewsletterSender.Test.dll" "%WORKSPACE%\LI.PerformanceMetricDataCollector.Test\bin\Debug\LI.PerformanceMetricDataCollector.Test.dll" "%WORKSPACE%\LI.Services.Test\bin\Debug\LI.Services.Test.dll" "%WORKSPACE%\LI.SolrClient.Test\bin\Debug\LI.SolrClient.Test.dll" "%WORKSPACE%\LI.StatisticsAggregator.Test\bin\Debug\LI.StatisticsAggregator.Test.dll" "%WORKSPACE%\LI.Web.Test\bin\Debug\LI.Web.Test.dll" "%WORKSPACE%\LI.WebApi.Test\bin\Debug\LI.WebApi.Test.dll"

REM Find recursively .coverage file (usually only one file exists, in a single folder out of many/two? GUID named folders)
FOR /R %%f in (.\*.coverage) DO (
SET COVERAGE_FILE="%%f"
)

%CODE_COVERAGE_EXE% analyze /output:%LI_COVERAGE_XML_FILE% %COVERAGE_FILE%

CD..
CD..

%SONAR_SCANNER_EXE% end /d:sonar.token=%SONAR_LOGIN_TOKEN%