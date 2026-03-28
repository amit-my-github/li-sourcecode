set DEPLOYMENT_PATH=LI_Deploy
set BUILD_PATH=LI_Build
set ZIPTOOL_PATH=E:\Programs\7-Zip
set ZIP_FILE="LI_Release.zip"

REM Create folder structure
IF NOT EXIST %DEPLOYMENT_PATH% md %DEPLOYMENT_PATH%
IF NOT EXIST %BUILD_PATH% md %BUILD_PATH%
IF NOT EXIST %DEPLOYMENT_PATH%\Web md %DEPLOYMENT_PATH%\Web
IF NOT EXIST %DEPLOYMENT_PATH%\Api md %DEPLOYMENT_PATH%\Api
IF EXIST %DEPLOYMENT_PATH%\SRU rd /S/Q %DEPLOYMENT_PATH%\SRU
IF NOT EXIST %DEPLOYMENT_PATH%\LIAppServer md %DEPLOYMENT_PATH%\LIAppServer

REM Delete all files from folders
del /F /Q %BUILD_PATH%\*.* /s
del /F /Q %DEPLOYMENT_PATH%\Web\*.* /s
del /F /Q %DEPLOYMENT_PATH%\Api\*.* /s
del /F /Q %DEPLOYMENT_PATH%\LIAppServer\*.* /s

REM Copy website files
xcopy LI.Web_Publish\*  					%DEPLOYMENT_PATH%\Web\* /c /s /e /y
xcopy LI.WebApi_Publish\*  					%DEPLOYMENT_PATH%\Api\* /c /s /e /y

REM Copy files to LIAppServer folder
copy LI.Data.Framework\bin\Release\LI.Data.Framework.dll 		%DEPLOYMENT_PATH%\liappserver
copy LI.Data.Framework\bin\Release\LI.Data.Framework.pdb 		%DEPLOYMENT_PATH%\liappserver
copy LI.Data.Entity\bin\Release\LI.Data.Entity.dll 		%DEPLOYMENT_PATH%\liappserver
copy LI.Data.Entity\bin\Release\LI.Data.Entity.pdb 		%DEPLOYMENT_PATH%\liappserver
copy LI.Data.Repository\bin\Release\LI.Data.Repository.dll 		%DEPLOYMENT_PATH%\liappserver
copy LI.Data.Repository\bin\Release\LI.Data.Repository.pdb 		%DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\LI.BusinessLayer.dll 	%DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\LI.BusinessLayer.pdb 	%DEPLOYMENT_PATH%\liappserver
copy LI.Core.Extensions\bin\Release\LI.Core.Extensions.dll	 %DEPLOYMENT_PATH%\liappserver
copy LI.Core.Extensions\bin\Release\LI.Core.Extensions.pdb	 %DEPLOYMENT_PATH%\liappserver
copy LI.Core.Caching\bin\Release\LI.Core.Caching.dll	 %DEPLOYMENT_PATH%\liappserver
copy LI.Core.Caching\bin\Release\LI.Core.Caching.pdb	 %DEPLOYMENT_PATH%\liappserver
copy LI.Core.Caching\bin\Release\Enyim.Caching.dll %DEPLOYMENT_PATH%\liappserver
copy LI.Core.Caching\bin\Release\Amazon.ElastiCacheCluster.dll %DEPLOYMENT_PATH%\liappserver
copy LI.Core\bin\Release\LI.Core.dll	 %DEPLOYMENT_PATH%\liappserver
copy LI.Core\bin\Release\LI.Core.pdb	 %DEPLOYMENT_PATH%\liappserver
copy LI.Core\bin\Release\WebDav.Client.dll	 %DEPLOYMENT_PATH%\liappserver
copy LI.Core\bin\Release\WebDav.Client.pdb  %DEPLOYMENT_PATH%\liappserver
copy LI.Core\bin\Release\Lucene.Net.dll  %DEPLOYMENT_PATH%\liappserver
copy LI.Core\bin\Release\ICSharpCode.SharpZipLib.dll  %DEPLOYMENT_PATH%\liappserver
copy LI.Services\bin\Release\LI.Services.dll	 %DEPLOYMENT_PATH%\liappserver
copy LI.Services\bin\Release\LI.Services.pdb	 %DEPLOYMENT_PATH%\liappserver
copy LI.Configuration\bin\Release\LI.Configuration.dll	 %DEPLOYMENT_PATH%\liappserver
copy LI.Configuration\bin\Release\LI.Configuration.pdb	 %DEPLOYMENT_PATH%\liappserver
copy LI.Logging\bin\Release\LI.Logging.dll	 %DEPLOYMENT_PATH%\liappserver
copy LI.Logging\bin\Release\LI.Logging.pdb	 %DEPLOYMENT_PATH%\liappserver
copy LI.Model\bin\Release\LI.Model.dll	 %DEPLOYMENT_PATH%\liappserver
copy LI.Model\bin\Release\LI.Model.pdb	 %DEPLOYMENT_PATH%\liappserver
copy RssToolkit\bin\Release\RssToolkit.dll	 %DEPLOYMENT_PATH%\liappserver
copy RssToolkit\bin\Release\RssToolkit.pdb	 %DEPLOYMENT_PATH%\liappserver
copy LI.SolrClient\bin\Release\LI.SolrClient.dll	 %DEPLOYMENT_PATH%\liappserver
copy LI.SolrClient\bin\Release\LI.SolrClient.pdb	 %DEPLOYMENT_PATH%\liappserver
xcopy LI.Resources\bin\Release\LI.Resources.dll %DEPLOYMENT_PATH%\liappserver\*  /c /s /e /y
xcopy LI.Resources\bin\Release\LI.Resources.pdb %DEPLOYMENT_PATH%\liappserver\*  /c /s /e /y

copy LI.Data.Framework\bin\Release\EntityFramework.dll 		%DEPLOYMENT_PATH%\liappserver
copy LI.Data.Framework\bin\Release\EntityFramework.SqlServer.dll 		%DEPLOYMENT_PATH%\liappserver

copy LI.BusinessApi\bin\Release\LI.BusinessApi.dll	 %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessApi\bin\Release\LI.BusinessApi.pdb	 %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessApi\bin\Release\Microsoft.Owin.dll	 %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessApi\bin\Release\Microsoft.Owin.Host.HttpListener.dll	 %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessApi\bin\Release\Microsoft.Owin.Hosting.dll	 %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessApi\bin\Release\Newtonsoft.Json.dll	 %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessApi\bin\Release\Owin.dll	 %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessApi\bin\Release\System.Net.Http.Formatting.dll	 %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessApi\bin\Release\System.Web.Http.dll	 %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessApi\bin\Release\System.Web.Http.Owin.dll	 %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessApi\bin\Release\System.Web.Http.WebHost.dll	 %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessApi\bin\Release\log4net.dll	 %DEPLOYMENT_PATH%\liappserver

copy LI.BusinessLayer\bin\Release\AutoMapper.dll 	%DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\AutoMapper.Net4.dll 	%DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\StructureMap.dll 	%DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\StructureMap.Net4.dll 	%DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\EPPlus.dll 		%DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\Microsoft.IdentityModel.JsonWebTokens.dll 		%DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\Microsoft.IdentityModel.Logging.dll 		%DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\Microsoft.IdentityModel.Tokens.dll 		%DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\System.IdentityModel.Tokens.Jwt.dll 		%DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\CsvHelper.dll 		%DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\Renci.SshNet.dll 		%DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\Microsoft.Bcl.AsyncInterfaces.dll 		%DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\Microsoft.Bcl.HashCode.dll 		%DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\System.Buffers.dll 		%DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\System.Memory.dll 		%DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\System.Numerics.Vectors.dll 		%DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\System.Runtime.CompilerServices.Unsafe.dll %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\System.Threading.Tasks.Extensions.dll 		%DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\RabbitMQ.Client.dll %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\System.Threading.Channels.dll %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\RestSharp.dll %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\System.Text.Json.dll %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\Microsoft.IdentityModel.Abstractions.dll %DEPLOYMENT_PATH%\liappserver
copy LI.ApiHostService\bin\Release\NewRelic.Api.Agent.dll %DEPLOYMENT_PATH%\liappserver
copy LI.ApiHostService\bin\Release\NewRelic.LogEnrichers.Log4Net.dll %DEPLOYMENT_PATH%\liappserver
copy LI.LibraryCatalogImporter\bin\Release\HtmlSanitizer.dll %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\HtmlTags.dll   %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\System.Text.Encodings.Web.dll   %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\itext.barcodes.dll %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\itext.bouncy-castle-adapter.dll %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\itext.bouncy-castle-connector.dll %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\itext.commons.dll %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\itext.forms.dll %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\itext.html2pdf.dll %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\itext.io.dll %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\itext.kernel.dll %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\itext.layout.dll %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\itext.pdfa.dll %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\itext.sign.dll %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\itext.styledxmlparser.dll %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\itext.svg.dll %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\itext.licensing.base.dll %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\itext.licensing.remote.dll %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\Microsoft.Extensions.DependencyInjection.Abstractions.dll   %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\Microsoft.Extensions.DependencyInjection.dll   %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\Microsoft.Extensions.Logging.Abstractions.dll   %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\Microsoft.Extensions.Logging.dll   %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\Microsoft.Extensions.Options.dll   %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\Microsoft.Extensions.Primitives.dll   %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\BouncyCastle.Crypto.dll   %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\System.Diagnostics.DiagnosticSource.dll   %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\AWSSDK.CognitoIdentity.dll   %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\AWSSDK.Core.dll   %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\AWSSDK.Kinesis.dll   %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\AWSSDK.SecurityToken.dll   %DEPLOYMENT_PATH%\liappserver
copy LI.BusinessLayer\bin\Release\PDFNetLoader.dll %DEPLOYMENT_PATH%\liappserver

copy LI.LibraryCatalogImporter\bin\Release\AngleSharp.dll %DEPLOYMENT_PATH%\liappserver
copy LI.LibraryCatalogImporter\bin\Release\AngleSharp.Css.dll %DEPLOYMENT_PATH%\liappserver
copy LI.LibraryCatalogImporter\bin\Release\System.Text.Encoding.CodePages.dll %DEPLOYMENT_PATH%\liappserver
copy LI.LibraryCatalogImporter\bin\Release\System.Collections.Immutable.dll %DEPLOYMENT_PATH%\liappserver

copy LI.MQListenerService\bin\Release\LI.MQListenerService.exe 			%DEPLOYMENT_PATH%\liappserver
copy LI.MQListenerService\bin\Release\LI.MQListenerService.pdb 			%DEPLOYMENT_PATH%\liappserver
copy LI.AlertsSelector\bin\Release\LI.AlertsSelector.exe 		%DEPLOYMENT_PATH%\liappserver
copy LI.AlertsSelector\bin\Release\LI.AlertsSelector.pdb 		%DEPLOYMENT_PATH%\liappserver
copy LI.AlertsSender\bin\Release\LI.AlertsSender.exe 		%DEPLOYMENT_PATH%\liappserver
copy LI.AlertsSender\bin\Release\LI.AlertsSender.pdb 		%DEPLOYMENT_PATH%\liappserver
copy LI.NewsletterSender\bin\Release\LI.NewsletterSender.exe 		%DEPLOYMENT_PATH%\liappserver
copy LI.NewsletterSender\bin\Release\LI.NewsletterSender.pdb 		%DEPLOYMENT_PATH%\liappserver
copy LI.StatisticsAggregator\bin\Release\LI.StatisticsAggregator.exe 			%DEPLOYMENT_PATH%\liappserver
copy LI.StatisticsAggregator\bin\Release\LI.StatisticsAggregator.pdb 			%DEPLOYMENT_PATH%\liappserver
copy LI.ApiHostService\bin\Release\LI.ApiHostService.exe			%DEPLOYMENT_PATH%\liappserver
copy LI.ApiHostService\bin\Release\LI.ApiHostService.pdb			%DEPLOYMENT_PATH%\liappserver
copy LI.WcfHostService\bin\Release\LI.WcfHostService.exe 			%DEPLOYMENT_PATH%\liappserver
copy LI.WcfHostService\bin\Release\LI.WcfHostService.pdb 			%DEPLOYMENT_PATH%\liappserver
copy LI.AwarenessBoxCleaner\bin\Release\LI.AwarenessBoxCleaner.exe 		%DEPLOYMENT_PATH%\liappserver
copy LI.AwarenessBoxCleaner\bin\Release\LI.AwarenessBoxCleaner.pdb 		%DEPLOYMENT_PATH%\liappserver
copy LI.LibraryCatalogImporter\bin\Release\LI.LibraryCatalogImporter.exe %DEPLOYMENT_PATH%\liappserver
copy LI.LibraryCatalogImporter\bin\Release\LI.LibraryCatalogImporter.pdb %DEPLOYMENT_PATH%\liappserver
copy LI.PerformanceMetricDataCollector\bin\Release\LI.PerformanceMetricDataCollector.exe %DEPLOYMENT_PATH%\liappserver
copy LI.PerformanceMetricDataCollector\bin\Release\LI.PerformanceMetricDataCollector.pdb %DEPLOYMENT_PATH%\liappserver

REM Copy PDFNet libraries in appserver
rd /S/Q %DEPLOYMENT_PATH%\liappserver\PDFNet
md %DEPLOYMENT_PATH%\liappserver\PDFNet
xcopy LI.BusinessLayer\bin\Release\PDFNet\* %DEPLOYMENT_PATH%\liappserver\PDFNet\* /c /s /e /y

REM Copy images needed in appserver
rd /S/Q %DEPLOYMENT_PATH%\liappserver\Images
md %DEPLOYMENT_PATH%\liappserver\Images
xcopy LI.ApiHostService\Images\*  					%DEPLOYMENT_PATH%\liappserver\Images\* /c /s /e /y

REM Copy font needed in appserver
rd /S/Q %DEPLOYMENT_PATH%\liappserver\Font
md %DEPLOYMENT_PATH%\liappserver\Font
xcopy LI.ApiHostService\Font\*  					%DEPLOYMENT_PATH%\liappserver\Font\* /c /s /e /y

REM Copy Content needed in appserver
rd /S/Q %DEPLOYMENT_PATH%\liappserver\Content
md %DEPLOYMENT_PATH%\liappserver\Content
xcopy LI.ApiHostService\Content\* %DEPLOYMENT_PATH%\liappserver\Content\* /c /s /e /y

REM Copy Content needed in appserver
xcopy LI.WcfHostService\Content\* %DEPLOYMENT_PATH%\liappserver\Content\* /c /s /e /y

REM Copy Resx files needed in appserver
rd /S/Q %DEPLOYMENT_PATH%\liappserver\AppResources
md %DEPLOYMENT_PATH%\liappserver\AppResources
xcopy LI.Resources\AppResources\* %DEPLOYMENT_PATH%\liappserver\AppResources\* /c /s /e /y

REM Copy Resx files needed in web
rd /S/Q %DEPLOYMENT_PATH%\Web\AppResources
md %DEPLOYMENT_PATH%\Web\AppResources
xcopy LI.Resources\AppResources\* %DEPLOYMENT_PATH%\Web\AppResources\* /c /s /e /y

REM Copy Resx files needed in API
rd /S/Q %DEPLOYMENT_PATH%\Api\AppResources
md %DEPLOYMENT_PATH%\Api\AppResources
xcopy LI.Resources\AppResources\* %DEPLOYMENT_PATH%\Api\AppResources\* /c /s /e /y

REM Copy Content needed in appserver
rd /S/Q %DEPLOYMENT_PATH%\liappserver\CustomJsonMapping
md %DEPLOYMENT_PATH%\liappserver\CustomJsonMapping
xcopy LI.LibraryCatalogImporter\CustomJsonMapping\* %DEPLOYMENT_PATH%\liappserver\CustomJsonMapping\* /c /s /e /y

REM Delete configuration and other development files
del /F /Q %DEPLOYMENT_PATH%\Web\*.txt
del /F /Q %DEPLOYMENT_PATH%\Web\Web.config
del /F /Q %DEPLOYMENT_PATH%\Web\packages.config
del /F /Q %DEPLOYMENT_PATH%\Web\offline.config
del /F /Q %DEPLOYMENT_PATH%\Web\Areas\Web.config
del /F /Q %DEPLOYMENT_PATH%\Web\Views\Web.config

del /F /Q %DEPLOYMENT_PATH%\Api\*.txt
del /F /Q %DEPLOYMENT_PATH%\Api\Web.config
del /F /Q %DEPLOYMENT_PATH%\Api\packages.config
del /F /Q %DEPLOYMENT_PATH%\Api\offline.config

del /F /Q %DEPLOYMENT_PATH%\LIAppServer\*.bak
del /F /Q %DEPLOYMENT_PATH%\LIAppServer\*.InstallLog
del /F /Q %DEPLOYMENT_PATH%\LIAppServer\*.InstallState

rd /S/Q %DEPLOYMENT_PATH%\Web\Logs
rd /S/Q %DEPLOYMENT_PATH%\Web\Config
rd /S/Q %DEPLOYMENT_PATH%\Web\PublicPageImages
rd /S/Q %DEPLOYMENT_PATH%\Web\App_Data
rd /S/Q %DEPLOYMENT_PATH%\Web\SlideShowImages

rd /S/Q %DEPLOYMENT_PATH%\Api\Config
rd /S/Q %DEPLOYMENT_PATH%\Api\App_Data

REM Create build.txt
ECHO|set /p="%JOB_BASE_NAME%-%BUILD_NUMBER%"> %DEPLOYMENT_PATH%\liappserver\build.txt
ECHO|set /p="%JOB_BASE_NAME%-%BUILD_NUMBER%"> %DEPLOYMENT_PATH%\Web\build.txt
ECHO|set /p="%JOB_BASE_NAME%-%BUILD_NUMBER%"> %DEPLOYMENT_PATH%\Api\build.txt

REM Create zip
"%ZIPTOOL_PATH%\7z.exe" a -tzip %BUILD_PATH%\%ZIP_FILE% .\%DEPLOYMENT_PATH%\* -r

REM Generate checksum file
powershell.exe -ExecutionPolicy Bypass -File Checksum.ps1 -zipPath %BUILD_PATH% -zipFileName %ZIP_FILE%