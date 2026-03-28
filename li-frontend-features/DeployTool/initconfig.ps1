#Path configuration
[string]$UNZIP_PATH = "E:\Temp\Build_Unzip"
[string]$ZIP_DOWNLOAD_PATH = "E:\Temp\Build_Download"
[string]$ARTIFACT_FILE = "LI_Release.zip"
[string]$WEBSITE_DEPLOYMENT_PATH = "E:\LI_DEV\FrontEnd\Web"
[string]$API_DEPLOYMENT_PATH = "E:\LI_DEV\FrontEnd\Api"
[string]$APPSERVER_DEPLOYMENT_PATH = "E:\LI_DEV\FrontEnd\LIAppServer"

[string]$UNZIP_PATH_APPS = "E:\Temp\Build_Unzip_Apps"
[string]$ARTIFACT_FILE_APPS = "LI_Apps_Release.zip"
[string]$WEBSITE_WEBAPP_DEPLOYMENT_PATH = "E:\LI_DEV\FrontEnd\WebApp"
[string]$WEBSITE_WEBAPP_CONFIG_PATH = "E:\LI_DEV\WebApp_Config"

[string]$CONFIG_PATH = "E:\Temp\FrontEnd_Conf"
[string]$FRONTEND_CONFIG_BASE_PATH = "E:\LI_DEV\FrontEnd_Config"

#Jenkins configuration
[string]$BUILD_URL = "http://192.168.10.205:8080/job/LI/job/{0}/{1}/artifact/LI_Build/LI_Release.zip"
[string]$API_URL = "http://192.168.10.205:8080/job/LI/job/{0}/api/xml"

[string]$BUILD_URL_APPS = "http://192.168.10.205:8080/job/LI/job/{0}/{1}/artifact/LI_Build/LI_Apps_Release.zip"
[string]$API_URL_APPS = "http://192.168.10.205:8080/job/LI/job/{0}/api/xml"

[string]$JENKINS_USERNAME = "bhavnikgajjar"
[string]$JENKINS_PASSWORD = "nintec@123"

#Source control
[string]$REPOSITORY_BASE_PATH = "E:\Repositories"
[string]$REPOSITORY_BASE_DRIVE = "E:"

#Liquibase
[string]$DB_CONNECTION = "--username=sa --password=Password12@ --url=`"jdbc:sqlserver://192.168.10.203\SQLEXP2019;database=LI_DEV_QA`""
