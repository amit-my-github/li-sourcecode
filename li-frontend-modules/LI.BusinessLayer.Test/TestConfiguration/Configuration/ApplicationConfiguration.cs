using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Test.AcademicBookshop;
using LI.Core.Common.Constants;
using Moq;

namespace LI.BusinessLayer.Test.TestConfiguration.Configuration
{
    /// <summary>
    /// Application configuration class
    /// </summary>
    public static class ApplicationConfiguration
    {
        #region Methods

        /// <summary>
        /// Gets the mock.
        /// </summary>
        /// <returns>
        /// Returns Mock
        /// </returns>
        public static Mock<LI.Configuration.ApplicationServer.Config.IConfigManager> GetMock()
        {
            var mockApplicationConfiguration = new Mock<LI.Configuration.ApplicationServer.Config.IConfigManager>();
            SetDefaultSetting(mockApplicationConfiguration);
            ApplicationConfigurationManager.SetManager(mockApplicationConfiguration.Object);
            return mockApplicationConfiguration;
        }

        /// <summary>
        /// Sets the default setting.
        /// </summary>
        /// <param name="mockApplicationConfiguration">The mock application configuration.</param>
        private static void SetDefaultSetting(Mock<LI.Configuration.ApplicationServer.Config.IConfigManager> mockApplicationConfiguration)
        {
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.ConnectionString, It.IsAny<string>())).Returns("Server=XXX;UID=XXX;PWD=XXX;database=LegalIntelligence;Connect Timeout=200");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.WebsiteBaseUrl, It.IsAny<string>())).Returns("https://localhost/LIWeb/");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.InfoFromEmailAddress, It.IsAny<string>())).Returns("bhavnik.gajjar@gatewaynintec.com");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.NoReplyFromEmailAddress, It.IsAny<string>())).Returns("noreply@legalintelligence.com");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.FromEmailName, It.IsAny<string>())).Returns("Legal Intelligence - Dev");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.FeedbackEmailSendTo, It.IsAny<string>())).Returns("bhavnik.gajjar@gatewaynintec.com");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.ItDepartmentEmailAddress, It.IsAny<string>())).Returns("bhavnik.gajjar@gatewaynintec.com");

            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.SolrCloudSearchCoreUrl, It.IsAny<string>())).Returns("https://solr.test.legalintelligence.com/solr/Legal/");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.SolrCloudUsageLogCoreUrl, It.IsAny<string>())).Returns("http://solr.test.legalintelligence.com/solr/Logging");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.SolrCloudSecurityLogCoreUrl, It.IsAny<string>())).Returns("http://solr.test.legalintelligence.com/solr/SecurityLog");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.SolrCloudAwarenessBoxCoreUrl, It.IsAny<string>())).Returns("https://solr.test.legalintelligence.com/solr/AwarenessBox");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.SolrCloudAwarenessBoxCollectionName, It.IsAny<string>())).Returns("AwarenessBox");

            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.SolrFixedParams, It.IsAny<string>())).Returns("echoParams=none");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.AccessCodeTemplateDossierNote, It.IsAny<string>())).Returns("DOSSIER_NOTE_@DOSSIERID@_@USERID@");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.AccessCodeTemplateUpload, It.IsAny<string>(), It.IsAny<string>())).Returns("Internal_@COMPID@_NW");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<long>(It.IsAny<string>(), ConfigKeys.KluwerSsoDetailsId, It.IsAny<string>())).Returns(125);
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LocalPresentationServiceUrl, It.IsAny<string>())).Returns("http://192.168.0.212:8281/content/viewer/formatted{0}");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.AccessCodeTemplateAnnotation, It.IsAny<string>())).Returns("ANNOTATION_{0}_{1}");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.DocumentMetadataCrabUrl, It.IsAny<string>())).Returns(@"http://10.31.17.212:8281/content/viewer/meta/documents/{0}");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.CrabServiceBaseUrl, It.IsAny<string>())).Returns("http://backend:1234");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.TextSearchAutoCompleteApiUrl, It.IsAny<string>())).Returns("http://li-be-idx-t01:8181/autocomplete/api");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.TextSearchAutoCompleteParams, It.IsAny<string>())).Returns("maximumSuggestions=30&amp;groupLimit=10&amp;lithGroupLimit=15&amp;sortFields=score+desc%2CFreq+desc%2CAutoComplete+asc&amp;groupField=Type&amp;fields=AutoComplete%2CID%2CFreq%2CSearchBehavior&amp;groupOrder=LITH%2CSOURCE%2CNL_LAW%2CNL_LAW_ARTICLE%2CAUTHOR%2CINSTITUTION");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.SpecialFeatureRequestUrl, It.IsAny<string>())).Returns("http://li-be-idx-t01:8181/content/viewer/references");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.AccessCodeTemplateLibraryCatalog, It.IsAny<string>(), It.IsAny<string>())).Returns("LICATALOG_@COMPID@_NW");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.DocumentUrlTemplateLibraryCatalog, It.IsAny<string>(), It.IsAny<string>())).Returns("https://test.legalintelligence.com/catalogs/@ID@");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.AuthorSearchAutoCompleteParams, It.IsAny<string>())).Returns("requestType=AUTHOR&amp;lithGroupLimit=10&amp;sortFields=score+desc%2CFreq+desc%2CAutoComplete+asc&amp;fields=AutoComplete%2CID%2CFreq%2CSearchBehavior");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.JuridischEconomischLexiconApiUrl, It.IsAny<string>())).Returns("http://server2.gateway.cloud.shockmedia.nl/api/lexicons?secret=UR2gxTzfUg6KHTYw&searchterm={0}");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.DecafRequestUrl, It.IsAny<string>())).Returns("https://legalanalytics-topresults.dev.api.wolterskluwer.cloud");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.InViewRequestUrl, It.IsAny<string>())).Returns("https://legal.inview.nl/document/{0}?idp=LegalIntelligence");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.SourceAutoCompleteParams, It.IsAny<string>())).Returns("requestType=SOURCE,SERIES&amp;maximumSuggestions=20&amp;lithGroupLimit=10&amp;sortFields=score+desc,Freq+desc,AutoComplete+asc&amp;groupField=Type&amp;fields=AutoComplete,ID,Freq,SearchBehavior");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.KluwerPublisherIds, It.IsAny<string>())).Returns("1");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.AdminOperationReportSavePath, It.IsAny<string>())).Returns("D:\\LILog\\Report");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.OldNavigatorUrlCollection, It.IsAny<string>())).Returns("https://www.navigator.nl/#|http://www.navigator.nl/#|https://www.navigator.nl|http://www.navigator.nl|https://navigator.nl|http://navigator.nl");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.NewNavigatorUrl, It.IsAny<string>())).Returns("https://beta.navigator.nl");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.OldWoltersKluwerPlatformUrlCollection, It.IsAny<string>())).Returns("https://www.navigator.nl/#|http://www.navigator.nl/#|https://www.navigator.nl|http://www.navigator.nl|https://navigator.nl|http://navigator.nl|https://new.navigator.nl|https://legal.inview.nl|http://legal.inview.nl");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.NewInViewUrl, It.IsAny<string>())).Returns("https://beta.inview.nl");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.SduPublisherIds, It.IsAny<string>())).Returns("4,5");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.StopWordsFile, It.IsAny<string>())).Returns("D:\\Projects\\LI\\SourceCode\\li-frontend-modules\\LI.BusinessLayer.Test\\TestResources\\StopWords.txt");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.SolrShardsForAlertProcess, It.IsAny<string>())).Returns("be-solr-x01:8983/solr/Legal|be-solr-x02:8983/solr/Legal|be-solr-x03:8983/solr/Legal");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.IntershopServiceUrl, It.IsAny<string>())).Returns(IntershopServiceClientTest.IntershopServiceUrl);
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.DocumentOpenEnableKluwerHighlightingDataLogging, It.IsAny<string>(), It.IsAny<bool>())).Returns(true);
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.DocumentOpenEnableRechtspraakHighlightingDataLogging, It.IsAny<string>(), It.IsAny<bool>())).Returns(true);
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.IntershopOrderStatusServiceAdminToken, It.IsAny<string>())).Returns("Xynahmdkjh");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.OwnCloudWebDavBasePathForBatchJobReport, It.IsAny<string>())).Returns("https://files.legalintelligence.com/remote.php/dav/files/li_fe_batch/BATCH_JOB_REPORT/DEV");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.OwnCloudWebBaseUrlForBatchJobReport, It.IsAny<string>())).Returns("https://files.legalintelligence.com/remote.php/webdav/BATCH_JOB_REPORT/DEV");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.QueryAssistantQueryRegex, It.IsAny<string>())).Returns("(?<Query>\\([^\\n]+\\))");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.QueryAssistantLawAreaRegex, It.IsAny<string>())).Returns("[\\n]-\\s(?<LawArea>[^\\n]+)");
        }

        #endregion
    }
}