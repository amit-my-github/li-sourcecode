#################################################
#
# This file holds various configurations used in batch processes.
#
#################################################

# Graylog settings
[bool]$ENABLE_GRAYLOG_LOGGING = $True
[string]$GRAYLOG_IP = "192.168.10.209"
[int]$GRAYLOG_PORT = 12201
[string]$GRAYLOG_APP_NAME = "QA - Batch process"
[string]$GRAYLOG_FACILITY_NAME = "QA - FrontEnd batch process"

# Path settings
[string]$APPSERVER_FOLDER_PATH = "E:\LI_DEV\FrontEnd\LIAppServer"
[string]$LOG_FOLDER_PATH = "E:\LI_LOG\FrontEnd\Batch"

# Web request settings
[int]$WEBREQUEST_TIMEOUT = 10800 #In seconds

# LI Wcf service settings
[string]$WCF_SERVICE_BASE_URL = "http://localhost:9901/LIServices"

# Web server expiry cache settings
[bool]$ENABLE_WEBSERVER_CACHE_EXPIRY = $True
[string[]]$WEBSERVER_EXPIRY_CACHE_URLS = @("local-web.legalintelligence.com//ExpiryCache?token=test")
[string]$WEBSERVER_EXPIRY_CACHE_REQUEST_HOST = "local-web.legalintelligence.com"

# AwarenessBox Solr index replication settings
[bool]$ENABLE_AWARENESSBOX_REPLICATION = $False
[string[]]$AWARENESSBOX_SLAVES = @("")

# DocumentLink Solr index settings
[string]$DOCUMENTLINK_MASTER_INDEX_URL = ""