using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Nps;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.Nps;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Nps;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Nps
{
    /// <summary>
    /// Nps feedback campaign manager test
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    [TestClass]
    public class NpsFeedbackCampaignManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INpsFeedbackCampaignManager _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The mock Nps feedback campaign repository
        /// </summary>
        private Mock<INpsFeedbackCampaignRepository> _mockNpsFeedbackCampaignRepository;

        /// <summary>
        /// The mock Nps feedback campaign log repository
        /// </summary>
        private Mock<INpsFeedbackCampaignLogRepository> _mockNpsFeedbackCampaignLogRepository;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock NPS campaign data processor
        /// </summary>
        private Mock<INpsCampaignDataProcessor> _mockNpsCampaignDataProcessor;

        /// <summary>
        /// The NPS feedback campaign unit of work
        /// </summary>
        private INpsFeedbackCampaignUnitOfWork _npsFeedbackCampaignUnitOfWork;

        /// <summary>
        /// The mock NPS feedback campaign drivers repository
        /// </summary>
        private Mock<INpsFeedbackCampaignDriversRepository> _mockNpsFeedbackCampaignDriversRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock NPS feedback campaign statistic repository
        /// </summary>
        private Mock<INpsFeedbackCampaignStatisticRepository> _mockNpsFeedbackCampaignStatisticRepository;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the content of the text.
        /// </summary>
        /// <value>
        /// The content of the text.
        /// </value>
        public TextContent TextContent { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockNpsFeedbackCampaignStatisticRepository = new Mock<INpsFeedbackCampaignStatisticRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAppUserRepository.SetupAllProperties();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockAppUserRoleRepository.SetupAllProperties();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockAlertRepository.SetupAllProperties();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierRepository.SetupAllProperties();
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _mockDossierDocRepository.SetupAllProperties();
            _mockNpsFeedbackCampaignRepository = new Mock<INpsFeedbackCampaignRepository>();
            _mockNpsFeedbackCampaignRepository.SetupAllProperties();
            _mockNpsFeedbackCampaignLogRepository = new Mock<INpsFeedbackCampaignLogRepository>();
            _mockNpsFeedbackCampaignLogRepository.SetupAllProperties();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockNpsCampaignDataProcessor = new Mock<INpsCampaignDataProcessor>();
            _mockNpsFeedbackCampaignDriversRepository = new Mock<INpsFeedbackCampaignDriversRepository>();
            _mockNpsFeedbackCampaignDriversRepository.SetupAllProperties();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockUserPreferencesRepository.SetupAllProperties();
            _mockMailManager = new Mock<IMailManager>();
            _npsFeedbackCampaignUnitOfWork = new NpsFeedbackCampaignUnitOfWork(_mockAppUserRepository.Object, _mockNpsFeedbackCampaignRepository.Object, _mockNpsFeedbackCampaignLogRepository.Object, _mockAppUserRoleRepository.Object, _mockAlertRepository.Object, _mockDossierRepository.Object, _mockDossierDocRepository.Object, _mockNpsFeedbackCampaignDriversRepository.Object, _mockUserPreferencesRepository.Object, _mockNpsFeedbackCampaignStatisticRepository.Object);
            _target = new NpsFeedbackCampaignManager(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object, _mockNpsCampaignDataProcessor.Object, _npsFeedbackCampaignUnitOfWork, _mockMailManager.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        ///  Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method for checks the user eligible for Nps feedback campaign.
        /// Expectation: Result should be true.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void IsEligibleForNpsFeedbackCampaignTest()
        {
            //Arrange
            const int userId = 1;
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.IsEligibleForNpsFeedbackCampaignSelectionCriteria(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(false);
            _mockNpsFeedbackCampaignRepository.Setup(x => x.GetZeroNpsScoredFeedbackCampaignCount(It.IsAny<int>())).Returns(0);
            _mockNpsFeedbackCampaignRepository.Setup(x => x.GetLastNpsFeedbackCampaign(It.IsAny<int>())).Returns((NpsFeedbackCampaign)null);
            _mockUserPreferencesRepository.Setup(x => x.IsNpsDisabled(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.IsEligibleForNpsFeedbackCampaign(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test method for the user not eligible for Nps feedback campaign.
        /// Expectation: Result should be false.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void UserNotEligibleForNpsFeedbackCampaignTest()
        {
            //Arrange
            const int userId = 1;
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.IsEligibleForNpsFeedbackCampaignSelectionCriteria(It.IsAny<int>(), It.IsAny<int>(), It.
                IsAny<int>())).Returns(false);
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(true);
            _mockNpsFeedbackCampaignRepository.Setup(x => x.GetZeroNpsScoredFeedbackCampaignCount(It.IsAny<int>())).Returns(0);
            _mockNpsFeedbackCampaignRepository.Setup(x => x.GetLastNpsFeedbackCampaign(It.IsAny<int>())).Returns((NpsFeedbackCampaign)null);

            //Act
            var actual = _target.IsEligibleForNpsFeedbackCampaign(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method for companies admin disable Nps feedback campaign access.
        /// Expectation: Result should be false.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void CompanyAdminDisableNpsFeedbackCampaignAccess()
        {
            //Arrange
            const int userId = 1;
            _mockAppUserRepository.Setup(x => x.IsEligibleForNpsFeedbackCampaignSelectionCriteria(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(true);

            //Act
            var actual = _target.IsEligibleForNpsFeedbackCampaign(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test Method When user received campaign in last six months. So that, User has not eligible for Nps feedback campaign.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void UserNotEligibleWhenUserReceivedCampaignInLastSixMonthsTest()
        {
            //Arrange
            const int userId = 1;
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.IsEligibleForNpsFeedbackCampaignSelectionCriteria(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(true);
            _mockNpsFeedbackCampaignRepository.Setup(x => x.GetZeroNpsScoredFeedbackCampaignCount(It.IsAny<int>())).Returns(1);
            _mockNpsFeedbackCampaignRepository.Setup(x => x.GetLastNpsFeedbackCampaign(It.IsAny<int>())).Returns(NpsFeedbackCampaign);


            //Act
            var actual = _target.IsEligibleForNpsFeedbackCampaign(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method for add record in table when Nps feedback campaign will triggered for Nps.
        /// Expectation: LogForNpsFeedbackCampaignTriggered method should be call once.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void LogForNpsFeedbackCampaignTriggeredTest()
        {
            //Arrange
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.Add(It.IsAny<NpsFeedbackCampaignLog>()));

            //Act
            _target.LogForNpsFeedbackCampaignTriggered(NpsFeedbackCampaignLogRequest);

            //Assert
            _mockNpsFeedbackCampaignLogRepository.Verify(x => x.Add(It.IsAny<NpsFeedbackCampaignLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "LogForNpsFeedbackCampaignTriggered" method for null Request.
        /// Expectation: LogForNpsFeedbackCampaignTriggered method never call.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void LogForNpsFeedbackCampaignTriggeredNullRequestTest()
        {
            //Act
            _target.LogForNpsFeedbackCampaignTriggered(null);

            //Assert
            _mockNpsFeedbackCampaignLogRepository.Verify(x => x.Add(It.IsAny<NpsFeedbackCampaignLog>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "IsEligibleUnderUsageCriteria" method when user has not yet received a campaign in past 6 months and user has had at least 2 unique search session ID's in the past 1 week.
        /// Expectation: Result should be true 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void IsEligibleUnderSearchNpsUsageCriteriaTest()
        {
            //Arrange 
            const int userId = 1;
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(false);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SearchSessionEventCount);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(userId, FeedbackCampaignCode.NPS, NpsTriggerType.Search);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test "IsEligibleUnderUsageCriteria" method when user has not yet received a campaign in past 6 months and user has created at least 3 Alerts.
        /// Expectation: Result should be true 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void IsEligibleUnderAlertNpsUsageCriteriaTest()
        {
            //Arrange 
            const int userId = 1;
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertCount(It.IsAny<int>())).Returns(3);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(userId, FeedbackCampaignCode.NPS, NpsTriggerType.Alert);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test "IsEligibleUnderUsageCriteria" method when user has not yet received a campaign in past 6 months and user has created at least 3 Dossiers.
        /// Expectation: Result should be true 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void IsEligibleUnderDossierNpsUsageCriteriaWithAtleastThreeRootDossierTest()
        {
            //Arrange 
            const int userId = 1;
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(false);
            _mockDossierRepository.Setup(x => x.GetCountOfDossiersByUserId(It.IsAny<int>())).Returns(3);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(userId, FeedbackCampaignCode.NPS, NpsTriggerType.Dossier);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test "IsEligibleUnderUsageCriteria" method when user has not yet received a campaign in past 6 months and user has created at least 3 Dossiers including Sub-dossiers.
        /// Expectation: Result should be true 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void IsEligibleUnderDossierNpsUsageCriteriaWithAtleastThreeDossiersIncludingSubDossierTest()
        {
            //Arrange 
            const int userId = 1;
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(false);
            _mockDossierRepository.Setup(x => x.GetCountOfDossiersByUserId(It.IsAny<int>())).Returns(1);
            _mockDossierDocRepository.Setup(x => x.GetTotalSubDossierCount(It.IsAny<int>())).Returns(2);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(userId, FeedbackCampaignCode.NPS, NpsTriggerType.Dossier);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test "IsEligibleUnderUsageCriteria" method when user has received a campaign in past 6 months .
        /// Expectation: Result should be false 
        /// </summary>
        [TestMethod]
        public void CheckEligibleUnderUsageCriteriaWhenUserHasReceivedCampaignInLastSixMonthsTest()
        {
            //Arrange 
            const int userId = 1;
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(true);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(userId, FeedbackCampaignCode.NPS, NpsTriggerType.Search);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test "IsEligibleUnderUsageCriteria" method when triggeredFrom value is null or empty.
        /// Expectation: Result should be false 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void CheckEligibleUnderNpsUsageCriteriaWhenTriggeredFromIsNullOrEmptyTest()
        {
            //Arrange 
            const int userId = 1;
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(false);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(userId, FeedbackCampaignCode.NPS, null);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test "IsEligibleUnderUsageCriteria" method when user has less then 2 unique search session ID's in the past 1 week from solr.
        /// Expectation: Result should be false 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void CheckUserEligibleUnderSearchNpsUsageCriteriaWhenNoUniqueSearchSessionFoundInSolrTest()
        {
            //Arrange 
            const int userId = 1;
            var searchSessionEventCount = new SolrResult { NumberFound = 0 };
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(false);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(searchSessionEventCount);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(userId, FeedbackCampaignCode.NPS, NpsTriggerType.Search);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test "IsEligibleUnderUsageCriteria" method when user has created  less then 3 alerts ".
        /// Expectation: Result should be false 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void CheckUserEligibleUnderAlertNpsUsageCriteriaWhenAtMostTwoAlertFoundTest()
        {
            //Arrange 
            const int userId = 1;
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertCount(It.IsAny<int>())).Returns(2);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(userId, FeedbackCampaignCode.NPS, NpsTriggerType.Alert);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test "IsEligibleUnderUsageCriteria" method when user has created  less then 3 Dossiers and 0 Sub Dossier.
        /// Expectation: Result should be false 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void CheckUserEligibleUnderDossierNpsUsageCriteriaWhenAtMostTwoDossierAndZeroSubDossierFoundTest()
        {
            //Arrange 
            const int userId = 1;
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(false);
            _mockDossierRepository.Setup(x => x.GetCountOfDossiersByUserId(It.IsAny<int>())).Returns(2);
            _mockDossierDocRepository.Setup(x => x.GetTotalSubDossierCount(It.IsAny<int>())).Returns(0);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(userId, FeedbackCampaignCode.NPS, NpsTriggerType.Dossier);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test "IsEligibleUnderUsageCriteria" method when user has created  less then 3 Dossiers including Sub Dossier.
        /// Expectation: Result should be false 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void CheckUserEligibleUnderDossierNpsUsageCriteriaWhenAtMostOneDossierAndOneSubDossierFoundTest()
        {
            //Arrange 
            const int userId = 1;
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(false);
            _mockDossierRepository.Setup(x => x.GetCountOfDossiersByUserId(It.IsAny<int>())).Returns(1);
            _mockDossierDocRepository.Setup(x => x.GetTotalSubDossierCount(It.IsAny<int>())).Returns(1);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(userId, FeedbackCampaignCode.NPS, NpsTriggerType.Dossier);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: When "IsEligibleUnderUsageCriteria" method invoked for invalid NPS trigger place. 
        /// Expectation: Result should be false 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void CheckUserEligibleUnderNpsUsageCriteriaForInvalidNpsTriggerTypeTest()
        {
            //Arrange 
            const int userId = 1;
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(false);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(userId, FeedbackCampaignCode.NPS, "UNKNOWN");

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Save Nps feedback campaign when user hasn't submitted Nps feedback in specified time.
        /// Expectation: SaveFeedbackCampaign method should be call once.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void SaveFeedbackCampaignTest()
        {
            //Arrange
            var request = new NpsFeedbackRequest
            {
                FeedbackCampaignCode = FeedbackCampaignCode.NPS,
                AddedDate = new DateTime(2021, 04, 06, 00, 00, 00, DateTimeKind.Unspecified),
                CompanyId = 742,
                UserId = 1,
                Url = "https://localhost/liweb/search?q=druk&sort=RELEVANCE_DESC",
                Score = 6,
                Comment = "This is test comment",
                AllowContactToUser = false,
                Country = "nl",
                Language = "nl-NL",
                TriggeredFrom = NpsTriggerType.Search,
                Remarks = "Good",
                Telephone = "123456789",
                EmailAddress = "test@comx.com"
            };
            _mockAppUserRepository.Setup(x => x.GetTelephoneNumber(It.IsAny<int>())).Returns("123456");
            _mockAppUserRepository.Setup(x => x.UpdateTelephoneNumber(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockNpsCampaignDataProcessor.Setup(x => x.SaveFeedbackCampaign(It.IsAny<NpsFeedbackRequest>()));
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(false);

            //Act
            _target.SaveFeedbackCampaign(request);

            //Assert
            _mockAppUserRepository.Verify(x => x.UpdateTelephoneNumber(It.IsAny<int>(), It.IsAny<string>()), Times.AtLeastOnce);
            _mockNpsCampaignDataProcessor.Verify(x => x.SaveFeedbackCampaign(It.IsAny<NpsFeedbackRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Save Nps feedback campaign when user has already submitted Nps feedback in specified time.
        /// Expectation: SaveFeedbackCampaign method should not be invoked.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void SaveRepeatedFeedbackCampaignTest()
        {
            //Arrange
            var request = new NpsFeedbackRequest
            {
                FeedbackCampaignCode = FeedbackCampaignCode.NPS,
                AddedDate = new DateTime(2021, 04, 06, 00, 00, 00, DateTimeKind.Unspecified),
                CompanyId = 742,
                UserId = 1,
                Url = "https://localhost/liweb/search?q=druk&sort=RELEVANCE_DESC",
                Score = 6,
                Comment = "This is test comment",
                AllowContactToUser = false,
                Country = "nl",
                Language = "nl-NL",
                TriggeredFrom = NpsTriggerType.Search,
                Remarks = "Good",
                Telephone = "123456789",
                EmailAddress = "test@comx.com"
            };
            _mockNpsCampaignDataProcessor.Setup(x => x.SaveFeedbackCampaign(It.IsAny<NpsFeedbackRequest>()));
            _mockNpsFeedbackCampaignRepository.Setup(x => x.IsFeedbackAlreadyExist(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<string>())).Returns(true);

            //Act
            _target.SaveFeedbackCampaign(request);

            //Assert
            _mockNpsCampaignDataProcessor.Verify(x => x.SaveFeedbackCampaign(It.IsAny<NpsFeedbackRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "SaveFeedbackCampaign" method for null Request.
        /// Expectation: SaveFeedbackCampaign method never call.
        /// </summary>
        [TestMethod]
        public void SaveFeedbackCampaignNullRequestTest()
        {
            //Act
            _target.SaveFeedbackCampaign(null);

            //Assert
            _mockNpsCampaignDataProcessor.Verify(x => x.SaveFeedbackCampaign(It.IsAny<NpsFeedbackRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for the user is not eligible for NPS feedback campaign when given zero score twice test.
        /// Expectation: Result should be false.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void UserNotEligibleForNpsFeedbackCampaignWhenGivenZeroScoreTwiceTest()
        {
            //Arrange
            const int userId = 1;
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.IsEligibleForNpsFeedbackCampaignSelectionCriteria(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(false);
            _mockNpsFeedbackCampaignRepository.Setup(x => x.GetZeroNpsScoredFeedbackCampaignCount(It.IsAny<int>())).Returns(2);

            //Act
            var actual = _target.IsEligibleForNpsFeedbackCampaign(userId);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method for the user is not eligible for NPS feedback campaign when zero score in year test.
        /// Expectation: Result should be false.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void UserNotEligibleForNpsFeedbackCampaignWhenZeroScoreInYearTest()
        {
            //Arrange
            const int userId = 1;
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.IsEligibleForNpsFeedbackCampaignSelectionCriteria(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(false);
            _mockNpsFeedbackCampaignRepository.Setup(x => x.GetZeroNpsScoredFeedbackCampaignCount(It.IsAny<int>())).Returns(1);
            _mockNpsFeedbackCampaignRepository.Setup(x => x.GetLastNpsFeedbackCampaign(It.IsAny<int>())).Returns(NpsFeedbackCampaignWithZeroScore);

            //Act
            var actual = _target.IsEligibleForNpsFeedbackCampaign(userId);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method for the user is not eligible for NPS feedback campaign when zero score with more then year test.
        /// Expectation: Result should be true.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void UserNotEligibleForNpsFeedbackCampaignWhenZeroScoreWithMoreThenYearTest()
        {
            //Arrange
            const int userId = 1;
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.IsEligibleForNpsFeedbackCampaignSelectionCriteria(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(false);
            _mockNpsFeedbackCampaignRepository.Setup(x => x.GetZeroNpsScoredFeedbackCampaignCount(It.IsAny<int>())).Returns(1);
            _mockNpsFeedbackCampaignRepository.Setup(x => x.GetLastNpsFeedbackCampaign(It.IsAny<int>())).Returns(NpsFeedbackCampaignWithZeroScoreWithMoreThanYear);

            //Act
            var actual = _target.IsEligibleForNpsFeedbackCampaign(userId);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Save Nps feedback campaign when nps triggered manually.
        /// Expectation: SaveFeedbackCampaign method should be invoked.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void SaveRepeatedFeedbackCampaignWhenTriggeredManuallyTest()
        {
            //Arrange
            var request = new NpsFeedbackRequest
            {
                FeedbackCampaignCode = FeedbackCampaignCode.NPS,
                AddedDate = new DateTime(2021, 04, 06, 00, 00, 00, DateTimeKind.Unspecified),
                CompanyId = 742,
                UserId = 1,
                Url = "https://localhost/liweb/search?q=druk&sort=RELEVANCE_DESC",
                Score = 6,
                Comment = "This is test comment",
                AllowContactToUser = false,
                Country = "nl",
                Language = "nl-NL",
                TriggeredFrom = NpsTriggerType.Search,
                IsTriggeredManually = true,
                UsageType = NpsUsageType.First
            };
            _mockNpsCampaignDataProcessor.Setup(x => x.SaveFeedbackCampaign(It.IsAny<NpsFeedbackRequest>()));
            _mockNpsFeedbackCampaignRepository.Setup(x => x.IsFeedbackAlreadyExist(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<string>())).Returns(true);

            //Act
            _target.SaveFeedbackCampaign(request);

            //Assert
            _mockNpsCampaignDataProcessor.Verify(x => x.SaveFeedbackCampaign(It.IsAny<NpsFeedbackRequest>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method to test Get telephone number method.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetTelephoneNumberTest()
        {
            //Arrange
            const int userId = 2;
            _mockAppUserRepository.Setup(x => x.GetTelephoneNumber(It.IsAny<int>())).Returns("123456789");

            //Act
            var actual = _target.GetTelephoneNumber(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("123456789", actual);
        }

        /// <summary>
        /// Scenario: Test method to test Get usage type method.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetUsageTypeTest()
        {
            //Arrange
            const int userId = 2;
            _mockAppUserRepository.Setup(x => x.GetFirstLogOnOfUser(It.IsAny<int>())).Returns(DateTime.Now.AddDays(-280));

            //Act
            var actual = _target.GetUsageType(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(NpsUsageType.Mature, actual);
        }

        /// <summary>
        /// Scenario: Test method to test Get usage type method for intermediate users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetIntermediateUsageTypeTest()
        {
            //Arrange
            const int userId = 2;
            _mockAppUserRepository.Setup(x => x.GetFirstLogOnOfUser(It.IsAny<int>())).Returns(DateTime.Now.AddDays(-150));

            //Act
            var actual = _target.GetUsageType(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(NpsUsageType.Intermediate, actual);
        }

        /// <summary>
        /// Scenario: Save Nps feedback campaign when user clicks on don't show anymore.
        /// Expectation: SaveFeedbackCampaign method should be call once.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void SaveFeedbackCampaignWhenNpsIsDisabledTest()
        {
            //Arrange
            var request = new NpsFeedbackRequest
            {
                FeedbackCampaignCode = FeedbackCampaignCode.NPS,
                AddedDate = new DateTime(2021, 04, 06, 00, 00, 00, DateTimeKind.Unspecified),
                CompanyId = 742,
                UserId = 1,
                Url = "https://localhost/liweb/search?q=druk&sort=RELEVANCE_DESC",
                Score = 6,
                Comment = "This is test comment",
                AllowContactToUser = false,
                Country = "nl",
                Language = CultureCode.DutchNetherlands,
                TriggeredFrom = NpsTriggerType.Search,
                Remarks = "Good",
                Telephone = "123456789",
                EmailAddress = "test@comx.com",
                IsNpsDisabled = true
            };
            _mockNpsCampaignDataProcessor.Setup(x => x.SaveFeedbackCampaign(It.IsAny<NpsFeedbackRequest>()));
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(false);
            _mockUserPreferencesRepository.Setup(x => x.UpdateIsNpsDisabledPreference(It.IsAny<int>(), It.IsAny<bool>())).Verifiable();

            //Act
            _target.SaveFeedbackCampaign(request);

            //Assert
            _mockNpsCampaignDataProcessor.Verify(x => x.SaveFeedbackCampaign(It.IsAny<NpsFeedbackRequest>()), Times.Once);
            _mockUserPreferencesRepository.Verify(x => x.UpdateIsNpsDisabledPreference(It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to verify SendNpsFeedbackMail method.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SendNpsFeedbackMailTest()
        {
            //Arrange
            _mockNpsFeedbackCampaignRepository.Setup(x => x.GetUserIdsToSendNpsFeedback(It.IsAny<DateTime>())).Returns(NpsFeedbackCampaigns);
            _mockAppUserRepository.Setup(x => x.GetUserDetail(It.IsAny<int>())).Returns(new AppUserDTO { UserID = 1, FullName = "Test user", Email = "test@li.cox" });
            _mockNpsFeedbackCampaignDriversRepository.Setup(x => x.GetFeedbackCampaignDriversByNpsFeedbackCampaignIds(It.IsAny<ICollection<long>>())).Returns(NpsFeedbackCampaignDriver);
            _mockUserPreferencesRepository.Setup(x => x.GetUserLanguagePreference(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockNpsFeedbackCampaignRepository.Setup(x => x.UpdateFeedbackMailSentOnByCampaignId(It.IsAny<long>())).Verifiable();

            //Act
            var actual = _target.SendNpsFeedbackMail();

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockNpsFeedbackCampaignRepository.Verify(x => x.GetUserIdsToSendNpsFeedback(It.IsAny<DateTime>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetUserDetail(It.IsAny<int>()), Times.Once);
            _mockNpsFeedbackCampaignDriversRepository.Verify(x => x.GetFeedbackCampaignDriversByNpsFeedbackCampaignIds(It.IsAny<ICollection<long>>()), Times.Once);
            _mockUserPreferencesRepository.Verify(x => x.GetUserLanguagePreference(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockNpsFeedbackCampaignRepository.Verify(x => x.UpdateFeedbackMailSentOnByCampaignId(It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to verify SendNpsFeedbackMail method for no pending feedback.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SendNpsFeedbackMailForNoPendingFeedbackTest()
        {
            //Arrange
            _mockNpsFeedbackCampaignRepository.Setup(x => x.GetUserIdsToSendNpsFeedback(It.IsAny<DateTime>())).Returns(new List<NpsFeedbackCampaignDTO>());

            //Act
            var actual = _target.SendNpsFeedbackMail();

            //Assert
            Assert.AreEqual(ResponseStatus.NoDataFound, actual);
            _mockNpsFeedbackCampaignRepository.Verify(x => x.GetUserIdsToSendNpsFeedback(It.IsAny<DateTime>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetUserDetail(It.IsAny<int>()), Times.Never);
            _mockNpsFeedbackCampaignDriversRepository.Verify(x => x.GetFeedbackCampaignDriversByNpsFeedbackCampaignIds(It.IsAny<ICollection<long>>()), Times.Never);
            _mockUserPreferencesRepository.Verify(x => x.GetUserLanguagePreference(It.IsAny<int>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockNpsFeedbackCampaignRepository.Verify(x => x.UpdateFeedbackMailSentOnByCampaignId(It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to verify SendNpsFeedbackMail method when mail not sent.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SendNpsFeedbackMailWhenMailNotSentTest()
        {
            //Arrange
            _mockNpsFeedbackCampaignRepository.Setup(x => x.GetUserIdsToSendNpsFeedback(It.IsAny<DateTime>())).Returns(NpsFeedbackCampaigns);
            _mockAppUserRepository.Setup(x => x.GetUserDetail(It.IsAny<int>())).Returns(new AppUserDTO { UserID = 1, FullName = "Test user" });

            //Act
            var actual = _target.SendNpsFeedbackMail();

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockNpsFeedbackCampaignRepository.Verify(x => x.GetUserIdsToSendNpsFeedback(It.IsAny<DateTime>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetUserDetail(It.IsAny<int>()), Times.Once);
            _mockNpsFeedbackCampaignDriversRepository.Verify(x => x.GetFeedbackCampaignDriversByNpsFeedbackCampaignIds(It.IsAny<ICollection<long>>()), Times.Never);
            _mockUserPreferencesRepository.Verify(x => x.GetUserLanguagePreference(It.IsAny<int>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockNpsFeedbackCampaignRepository.Verify(x => x.UpdateFeedbackMailSentOnByCampaignId(It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "IsEligibleUnderUsageCriteria" method when it is for query assistant.
        /// Expectation: Result should be true 
        /// </summary>
        [TestMethod]
        public void IsEligibleUnderQueryAssistantUsageCriteriaTest()
        {
            //Arrange 
            const int userId = 1;
            ICollection<ISolrQuery> actualFilterQueries = null;
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(false);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder query) =>
            {
                actualFilterQueries = query.FilterQueries;
            }).Returns(new SolrResult { NumberFound = 7 });

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(userId, FeedbackCampaignCode.QueryAssistant, FeedbackTriggerType.QueryAssistant);

            //Assert
            Assert.IsTrue(actual);
            Assert.IsNotNull(actualFilterQueries);
            Assert.AreEqual(2, actualFilterQueries.Count);
            var actualEventIdFilter = actualFilterQueries.ElementAt(0) as SolrFieldQuery;
            Assert.IsNotNull(actualEventIdFilter);
            Assert.AreEqual(EventType.SearchData.ToString(CultureInfo.InvariantCulture), actualEventIdFilter.FieldValue);
            var actualSearchTypeFilter = actualFilterQueries.ElementAt(1) as SolrFieldQuery;
            Assert.IsNotNull(actualSearchTypeFilter);
            Assert.AreEqual(LoggingSearchType.QueryAssistantSearch.ToString(CultureInfo.InvariantCulture), actualSearchTypeFilter.FieldValue);
        }

        /// <summary>
        /// Scenario: Test "IsEligibleUnderUsageCriteria" method when it is for Parallel Precedents survey.
        /// Expectation: Result should be true 
        /// </summary>
        [TestMethod]
        public void IsEligibleForParallelPrecedentsSurveyTest()
        {
            //Arrange 
            const int userId = 1;
            ICollection<ISolrQuery> actualFilterQueries = null;
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.IsFeedbackAlreadySent(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(false);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder query) =>
            {
                actualFilterQueries = query.FilterQueries;
            }).Returns(new SolrResult { NumberFound = 7 });

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(userId, FeedbackCampaignCode.ParallelPrecedents, FeedbackTriggerType.ParallelPrecedents);

            //Assert
            Assert.IsTrue(actual);
            Assert.IsNotNull(actualFilterQueries);
            Assert.AreEqual(2, actualFilterQueries.Count);
            var actualEventIdFilter = actualFilterQueries.ElementAt(0) as SolrFieldQuery;
            Assert.IsNotNull(actualEventIdFilter);
            Assert.AreEqual(EventType.SearchData.ToString(CultureInfo.InvariantCulture), actualEventIdFilter.FieldValue);
            var actualSearchTypeFilter = actualFilterQueries.ElementAt(1) as SolrFieldQuery;
            Assert.IsNotNull(actualSearchTypeFilter);
            Assert.AreEqual(LoggingSearchType.ParallelPrecedentsSearch.ToString(CultureInfo.InvariantCulture), actualSearchTypeFilter.FieldValue);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the Nps feedback campaign log request.
        /// </summary>
        /// <value>
        /// The Nps feedback campaign log request.
        /// </value>
        private static NpsFeedbackCampaignLogRequest NpsFeedbackCampaignLogRequest => new NpsFeedbackCampaignLogRequest
        {
            UserId = 1,
            UrlTriggered = "https://www.legalintelligence.com/search?q=Burgerlijk%20Wetboek%20Boek%201&sort=RELEVANCE_DESC"
        };

        /// <summary>
        /// Gets the search session event count.
        /// </summary>
        /// <value>
        /// The search session event count.
        /// </value>
        private static SolrResult SearchSessionEventCount => new SolrResult
        {
            NumberFound = 2
        };

        /// <summary>
        /// Gets the NPS feedback campaign.
        /// </summary>
        /// <value>
        /// The NPS feedback campaign.
        /// </value>
        private static NpsFeedbackCampaign NpsFeedbackCampaign => new NpsFeedbackCampaign
        {
            CampaignDate = new DateTime(2022, 1, 16, 17, 39, 14, DateTimeKind.Unspecified),
            Comment = ".",
            CompanyId = 1,
            AllowContactToUser = false,
            Country = "nl",
            DateAdded = new DateTime(2022, 1, 16, 17, 39, 14, DateTimeKind.Unspecified),
            Language = "nl-NL",
            Score = 5,
            Url = "https://www.legalintelligence.com/search?q=Pfas&sort=RELEVANCE_DESC"
        };

        /// <summary>
        /// Gets the NPS feedback campaign with zero score.
        /// </summary>
        /// <value>
        /// The NPS feedback campaign with zero score.
        /// </value>
        private static NpsFeedbackCampaign NpsFeedbackCampaignWithZeroScore => new NpsFeedbackCampaign
        {
            CampaignDate = DateTime.Now.Date.AddMonths(-6),
            Comment = ".",
            CompanyId = 1,
            AllowContactToUser = false,
            Country = "nl",
            DateAdded = DateTime.Now.Date.AddMonths(-6),
            Language = "nl-NL",
            Score = 0,
            Url = "https://www.legalintelligence.com/search?q=Pfas&sort=RELEVANCE_DESC"
        };

        /// <summary>
        /// Gets the NPS feedback campaign with zero score with more than year.
        /// </summary>
        /// <value>
        /// The NPS feedback campaign with zero score with more than year.
        /// </value>
        private static NpsFeedbackCampaign NpsFeedbackCampaignWithZeroScoreWithMoreThanYear => new NpsFeedbackCampaign
        {
            CampaignDate = new DateTime(2021, 1, 16, 17, 39, 14, DateTimeKind.Unspecified),
            Comment = ".",
            CompanyId = 1,
            AllowContactToUser = false,
            Country = "nl",
            DateAdded = new DateTime(2021, 1, 16, 17, 39, 14, DateTimeKind.Unspecified),
            Language = "nl-NL",
            Score = 0,
            Url = "https://www.legalintelligence.com/search?q=Pfas&sort=RELEVANCE_DESC"
        };

        /// <summary>
        /// Gets the NPS feedback campaigns.
        /// </summary>
        /// <value>
        /// The NPS feedback campaigns.
        /// </value>
        private static ICollection<NpsFeedbackCampaignDTO> NpsFeedbackCampaigns => new List<NpsFeedbackCampaignDTO>
        {
            new NpsFeedbackCampaignDTO
            {
                Id = 1,
                UserId = 1,
                CampaignDate = new DateTime(2023, 5, 28, 14, 00, 00, DateTimeKind.Unspecified),
            }
        };

        /// <summary>
        /// Gets the NPS feedback campaign driver.
        /// </summary>
        /// <value>
        /// The NPS feedback campaign driver.
        /// </value>
        private static ICollection<NpsFeedbackCampaignDriver> NpsFeedbackCampaignDriver => new List<NpsFeedbackCampaignDriver>
        {
            new NpsFeedbackCampaignDriver
            {
                Code = "ACTIVATION", NpsFeedbackCampaignId = 1
            },
            new NpsFeedbackCampaignDriver
            {
                Code = "ACTIVATION_OTHERS",
                Remarks = "This is test", NpsFeedbackCampaignId = 1
            },
            new NpsFeedbackCampaignDriver
            {
                Code = "HELP_OTHERS",
                Remarks = "This is test", NpsFeedbackCampaignId = 2
            },
            new NpsFeedbackCampaignDriver
            {
                Code = "HELP", NpsFeedbackCampaignId = 1
            },
            new NpsFeedbackCampaignDriver
            {
                Code = "PRODUCT_EXPERIENCE_DESIGN", NpsFeedbackCampaignId = 2
            },
            new NpsFeedbackCampaignDriver
            {
                Code = "PRODUCT_EXPERIENCE", NpsFeedbackCampaignId = 2
            }
        };

        #endregion
    }
}
