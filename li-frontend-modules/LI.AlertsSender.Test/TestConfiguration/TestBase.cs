using LI.AlertsSender.Common;
using LI.AlertsSender.Eligibility;
using LI.AlertsSender.Email;
using LI.AlertsSender.Log;
using LI.AlertsSender.Search;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Awareness.SourceSearch;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.User;
using LI.Configuration.ApplicationServer.Config;
using Moq;

namespace LI.AlertsSender.Test.TestConfiguration
{
    /// <summary>
    /// Test base class
    /// </summary>
    public abstract class TestBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the mock alert sender company provider.
        /// </summary>
        /// <value>
        /// The mock alert sender company provider.
        /// </value>
        protected Mock<IAlertSenderCompanyProvider> MockAlertSenderCompanyProvider { get; set; }

        /// <summary>
        /// Gets or sets the mock application setting manager.
        /// </summary>
        /// <value>
        /// The mock application setting manager.
        /// </value>
        protected Mock<IConfigManager> MockAppSettingManager { get; set; }

        /// <summary>
        /// Gets or sets the mock logger.
        /// </summary>
        /// <value>
        /// The mock logger.
        /// </value>
        protected Mock<ILogger> MockLogger { get; set; }

        /// <summary>
        /// Gets or sets the mock sub site information.
        /// </summary>
        /// <value>
        /// The mock sub site information.
        /// </value>
        protected Mock<ISubSiteInformation> MockSubSiteInformation { get; set; }

        /// <summary>
        /// Gets or sets the mock user processor.
        /// </summary>
        /// <value>
        /// The mock user processor.
        /// </value>
        protected Mock<IUserProcessor> MockUserProcessor { get; set; }


        /// <summary>
        /// Gets or sets the mock combined alert processor.
        /// </summary>
        /// <value>
        /// The mock combined alert processor.
        /// </value>
        protected Mock<ICombinedEmailProcessor> MockCombinedAlertProcessor { get; set; }

        /// <summary>
        /// Gets or sets the mock alert processor.
        /// </summary>
        /// <value>
        /// The mock alert processor.
        /// </value>
        protected Mock<IAlertProcessor> MockAlertProcessor { get; set; }

        /// <summary>
        /// Gets or sets the mock company site access.
        /// </summary>
        /// <value>
        /// The mock company site access.
        /// </value>
        protected Mock<ICompanySiteAccess> MockCompanySiteAccess { get; set; }

        /// <summary>
        /// Gets or sets the mock alert eligibility.
        /// </summary>
        /// <value>
        /// The mock alert eligibility.
        /// </value>
        protected Mock<IAlertEligibility> MockAlertEligibility { get; set; }

        /// <summary>
        /// Gets or sets the mock non combined email processor.
        /// </summary>
        /// <value>
        /// The mock non combined email processor.
        /// </value>
        protected Mock<INonCombinedEmailProcessor> MockNonCombinedEmailProcessor { get; set; }

        /// <summary>
        /// Gets or sets the mock publications title.
        /// </summary>
        /// <value>
        /// The mock publications title.
        /// </value>
        protected Mock<IPublicationTitle> MockPublicationsTitle { get; set; }

        /// <summary>
        /// Gets or sets the mock non combined email constructor.
        /// </summary>
        /// <value>
        /// The mock non combined email constructor.
        /// </value>
        protected Mock<INonCombinedEmailGenerator> MockNonCombinedEmailConstructor { get; set; }

        /// <summary>
        /// Gets or sets the mock email dispatcher.
        /// </summary>
        /// <value>
        /// The mock email dispatcher.
        /// </value>
        protected Mock<IEmailDispatcher> MockEmailDispatcher { get; set; }

        /// <summary>
        /// Gets or sets the mock combined email constructor.
        /// </summary>
        /// <value>
        /// The mock combined email constructor.
        /// </value>
        protected Mock<ICombinedEmailGenerator> MockCombinedEmailConstructor { get; set; }

        /// <summary>
        /// Gets or sets the mock email header.
        /// </summary>
        /// <value>
        /// The mock email header.
        /// </value>
        protected Mock<IEmailHeader> MockEmailHeader { get; set; }


        /// <summary>
        /// Gets or sets the mock publication title caching.
        /// </summary>
        /// <value>
        /// The mock publication title caching.
        /// </value>
        protected Mock<IPublicationTitleCaching> MockPublicationTitleCaching { get; set; }

        /// <summary>
        /// Gets or sets the mock awareness box cleanup.
        /// </summary>
        /// <value>
        /// The mock awareness box cleanup.
        /// </value>
        protected Mock<IAwarenessBoxCleanup> MockAwarenessBoxCleanup { get; set; }

        /// <summary>
        /// Gets or sets the mock search factory.
        /// </summary>
        /// <value>
        /// The mock search factory.
        /// </value>
        protected Mock<ISearchFactory> MockSearchFactory { get; set; }

        /// <summary>
        /// Gets or sets the mock non combined view identifier storage.
        /// </summary>
        /// <value>
        /// The mock non combined view identifier storage.
        /// </value>
        protected Mock<INonCombinedViewIdentifierStorage> MockNonCombinedViewIdentifierStorage { get; set; }

        /// <summary>
        /// Gets or sets the mock alert sender management.
        /// </summary>
        /// <value>
        /// The mock alert sender management.
        /// </value>
        protected Mock<IAlertSenderManagement> MockAlertSenderManagement { get; set; }

        /// <summary>
        /// Gets or sets the mock alert sender document provider.
        /// </summary>
        /// <value>
        /// The mock alert sender document provider.
        /// </value>
        protected Mock<IAlertSenderDocumentProvider> MockAlertSenderDocumentProvider { get; set; }

        /// <summary>
        /// Gets or sets the mock alert sender alert provider.
        /// </summary>
        /// <value>
        /// The mock alert sender alert provider.
        /// </value>
        protected Mock<IAlertSenderAlertProvider> MockAlertSenderAlertProvider { get; set; }

        /// <summary>
        /// Gets or sets the mock alert sender user provider.
        /// </summary>
        /// <value>
        /// The mock alert sender user provider.
        /// </value>
        protected Mock<IAlertSenderUserProvider> MockAlertSenderUserProvider { get; set; }

        /// <summary>
        /// Gets or sets the mock alert provider.
        /// </summary>
        /// <value>
        /// The mock alert provider.
        /// </value>
        protected Mock<IAlertProvider> MockAlertProvider { get; set; }

        /// <summary>
        /// Gets or sets the mock alert sender searcher.
        /// </summary>
        /// <value>
        /// The mock alert sender searcher.
        /// </value>
        protected Mock<IAlertSenderSearcher> MockAlertSenderSearcher { get; set; }

        /// <summary>
        /// Gets or sets the mock awareness box manager.
        /// </summary>
        /// <value>
        /// The mock awareness box manager.
        /// </value>
        protected Mock<IAwarenessBoxManager> MockAwarenessBoxManager { get; set; }

        /// <summary>
        /// Gets or sets the mock dossier collection handler.
        /// </summary>
        /// <value>
        /// The mock dossier collection handler.
        /// </value>
        protected Mock<IDossierCollectionHandler> MockDossierCollectionHandler { get; set; }

        /// <summary>
        /// Gets or sets the mock template.
        /// </summary>
        /// <value>
        /// The mock template.
        /// </value>
        protected Mock<ITemplate> MockTemplate { get; set; }

        /// <summary>
        /// Gets or sets the mock mail manager.
        /// </summary>
        /// <value>
        /// The mock mail manager.
        /// </value>
        protected Mock<IMailManager> MockMailManager { get; set; }

        /// <summary>
        /// Gets or sets the mock feature access provider.
        /// </summary>
        /// <value>
        /// The mock feature access provider.
        /// </value>
        protected Mock<IFeatureAccessProvider> MockFeatureAccessProvider { get; set; }

        /// <summary>
        /// Gets or sets the mock awareness sent provider.
        /// </summary>
        /// <value>
        /// The mock awareness sent provider.
        /// </value>
        protected Mock<IAwarenessSentProvider> MockAwarenessSentProvider { get; set; }

        /// <summary>
        /// Gets or sets the mock user detail provider.
        /// </summary>
        /// <value>
        /// The mock user detail provider.
        /// </value>
        protected Mock<IUserDetailProvider> MockUserDetailProvider { get; set; }

        /// <summary>
        /// Gets or sets the mock dossier permalink.
        /// </summary>
        /// <value>
        /// The mock dossier permalink.
        /// </value>
        protected Mock<IDossierPermalink> MockDossierPermalink { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Initializes the test.
        /// </summary>
        protected void InitializeTest()
        {
            InitializeMock();
        }

        /// <summary>
        /// Clean up test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        protected void CleanupTest()
        {
            // Keep empty
        }

        /// <summary>
        /// Initializes the mock.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void InitializeMock()
        {
            MockAppSettingManager = Configuration.AppSetting.GetMock();
            MockAlertSenderCompanyProvider = new Mock<IAlertSenderCompanyProvider>();
            MockLogger = new Mock<ILogger>();
            MockSubSiteInformation = new Mock<ISubSiteInformation>();
            MockUserProcessor = new Mock<IUserProcessor>();
            MockCombinedAlertProcessor = new Mock<ICombinedEmailProcessor>();
            MockAlertProcessor = new Mock<IAlertProcessor>();
            MockCompanySiteAccess = new Mock<ICompanySiteAccess>();
            MockAlertEligibility = new Mock<IAlertEligibility>();
            MockNonCombinedEmailProcessor = new Mock<INonCombinedEmailProcessor>();
            MockPublicationsTitle = new Mock<IPublicationTitle>();
            MockNonCombinedEmailConstructor = new Mock<INonCombinedEmailGenerator>();
            MockEmailDispatcher = new Mock<IEmailDispatcher>();
            MockCombinedEmailConstructor = new Mock<ICombinedEmailGenerator>();
            MockEmailHeader = new Mock<IEmailHeader>();
            MockPublicationTitleCaching = new Mock<IPublicationTitleCaching>();
            MockAwarenessBoxCleanup = new Mock<IAwarenessBoxCleanup>();
            MockSearchFactory = new Mock<ISearchFactory>();
            MockNonCombinedViewIdentifierStorage = new Mock<INonCombinedViewIdentifierStorage>();
            MockAlertSenderManagement = new Mock<IAlertSenderManagement>();
            MockAlertSenderDocumentProvider = new Mock<IAlertSenderDocumentProvider>();
            MockAlertSenderAlertProvider = new Mock<IAlertSenderAlertProvider>();
            MockAlertSenderUserProvider = new Mock<IAlertSenderUserProvider>();
            MockAlertProvider = new Mock<IAlertProvider>();
            MockAlertSenderSearcher = new Mock<IAlertSenderSearcher>();
            MockAwarenessBoxManager = new Mock<IAwarenessBoxManager>();
            MockDossierCollectionHandler = new Mock<IDossierCollectionHandler>();
            MockTemplate = new Mock<ITemplate>();
            MockMailManager = new Mock<IMailManager>();
            MockFeatureAccessProvider = new Mock<IFeatureAccessProvider>();
            MockAwarenessSentProvider = new Mock<IAwarenessSentProvider>();
            MockUserDetailProvider = new Mock<IUserDetailProvider>();
            MockDossierPermalink = new Mock<IDossierPermalink>();
            //This function must be called last
            InitializeExpect();
        }

        /// <summary>
        /// Initializes the expect.
        /// </summary>
        private static void InitializeExpect()
        {
            // Keep empty
        }

        #endregion
    }
}
