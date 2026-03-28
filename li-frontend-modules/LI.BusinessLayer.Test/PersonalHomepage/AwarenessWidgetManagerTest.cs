using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using ILogger = LI.BusinessLayer.Logging.ILogger;

namespace LI.BusinessLayer.Test.PersonalHomepage
{
    /// <summary>
    /// Awareness widget manager test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class AwarenessWidgetManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAwarenessWidgetManager _target;

        /// <summary>
        /// The mock homepage awareness repository
        /// </summary>
        private Mock<IHomepageAwarenessRepository> _mockHomepageAwarenessRepository;

        /// <summary>
        /// The _mock alert authorization
        /// </summary>
        private Mock<IAlertAuthorization> _mockAlertAuthorization;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock log
        /// </summary>
        private Mock<ILogger> _mockLog;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock alert search information parser
        /// </summary>
        private Mock<IAlertSearchInformationParser> _mockAlertSearchInformationParser;

        /// <summary>
        /// The awareness widget unit of work
        /// </summary>
        private IAwarenessWidgetUnitOfWork _awarenessWidgetUnitOfWork;

        /// <summary>
        /// The mock breadcrumb text generator
        /// </summary>
        private Mock<IBreadcrumbTextGenerator> _mockBreadcrumbTextGenerator;

        /// <summary>
        /// The mock awareness sent repository
        /// </summary>
        private Mock<IAwarenessSentRepository> _mockAwarenessSentRepository;

        /// <summary>
        /// The mock awareness sent provider
        /// </summary>
        private Mock<IAwarenessSentProvider> _mockAwarenessSentProvider;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockHomepageAwarenessRepository = new Mock<IHomepageAwarenessRepository>();
            _mockHomepageAwarenessRepository.SetupAllProperties();
            _mockAlertAuthorization = new Mock<IAlertAuthorization>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockLog = new Mock<ILogger>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockAlertSearchInformationParser = new Mock<IAlertSearchInformationParser>();
            _mockAwarenessSentRepository = new Mock<IAwarenessSentRepository>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _awarenessWidgetUnitOfWork = new AwarenessWidgetUnitOfWork(_mockHomepageAwarenessRepository.Object, _mockUserPreferencesRepository.Object, _mockAlertRepository.Object, _mockAwarenessSentRepository.Object, _mockDossierRepository.Object, _mockAppUserRepository.Object);
            _mockBreadcrumbTextGenerator = new Mock<IBreadcrumbTextGenerator>();
            _mockAwarenessSentProvider = new Mock<IAwarenessSentProvider>();
            _target = new AwarenessWidgetManager(SubSiteCode.LegalIntelligence, _awarenessWidgetUnitOfWork, _mockAlertAuthorization.Object, _mockSubSiteInformation.Object, _mockLog.Object, _mockAlertSearchInformationParser.Object, _mockBreadcrumbTextGenerator.Object, _mockAwarenessSentProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockBreadcrumbTextGenerator.SetupGet(x => x.Filters).Returns(new List<string>());
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: User clicks on add button for awareness in personal home page.
        /// Expectation: The result should return succss as status.
        /// </summary>
        [TestMethod]
        public void CheckMaxLimitStatusForAwarenessTest()
        {
            //Arrange 
            const int expectedSourceCount = 9;
            _mockHomepageAwarenessRepository.Setup(x => x.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(expectedSourceCount);
            const int userId = 11741;
            const string expectedStatus = ResponseStatus.Success;

            //Act
            var actual = _target.CheckMaxLimitStatusForAwareness(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: User wants to add awareness on personal home page.
        /// Expectation: Selected data should add in homepage awareness table.
        /// </summary>
        [TestMethod]
        public void AddAwarenessOnHomepageTest()
        {
            //Arrange 
            var homepageAwareness = new HomepageAwareness { UserId = 11741, AwarenessType = AwarenessFixFilterType.Alert, AwarenessId = 458 };
            _mockHomepageAwarenessRepository.Setup(x => x.AddAwarenessOnHomepage(It.IsAny<HomepageAwareness>())).Verifiable();

            //Act
            _target.AddAwarenessOnHomepage(homepageAwareness);

            //Assert
            _mockHomepageAwarenessRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test add unpinned awareness.
        /// Expectation: Selected data should added in homepage awareness table.
        /// </summary>
        [TestMethod]
        public void AddUnpinnedAwarenessTest()
        {
            //Arrange 
            var homepageAwareness = new HomepageAwareness { UserId = 11741, AwarenessId = 4580, AwarenessType = AwarenessFixFilterType.Alert };
            _mockHomepageAwarenessRepository.Setup(x => x.IsUnpinnedAwarenessDeleted(It.IsAny<HomepageAwareness>())).Returns(false).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.AddAwarenessOnHomepage(It.IsAny<HomepageAwareness>())).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.GetUnpinnedAwarenessItemCountForUser(It.IsAny<int>(), It.IsAny<string>())).Returns(ConfigurationParameter.MaxUnpinnedAwarenessOnHomepage - 1).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.IsAwarenessExistOnHomepage(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(false).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetCompanyIdByUserId(It.IsAny<int>())).Returns(1).Verifiable();
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            _target.AddUnpinnedAwareness(homepageAwareness, false);

            //Assert
            _mockHomepageAwarenessRepository.Verify();
            _mockAppUserRepository.Verify(x => x.GetCompanyIdByUserId(It.IsAny<int>()), Times.Once());
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test update unpinned awareness when maximum unpinned awareness added
        /// Expectation: Selected data should update in homepage awareness.
        /// </summary>
        [TestMethod]
        public void UpdateUnpinnedAwarenessWhenMaximumUnpinnedAwarenessAddedTest()
        {
            //Arrange 
            var homepageAwareness = new HomepageAwareness { UserId = 11741, AwarenessId = 4580, AwarenessType = AwarenessFixFilterType.Alert };
            _mockHomepageAwarenessRepository.Setup(x => x.IsUnpinnedAwarenessDeleted(It.IsAny<HomepageAwareness>())).Returns(false).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.UpdateUnpinnedItem(It.IsAny<HomepageAwareness>())).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.GetUnpinnedAwarenessItemCountForUser(It.IsAny<int>(), It.IsAny<string>())).Returns(5).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.IsAwarenessExistOnHomepage(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(false).Verifiable();

            //Act
            _target.AddUnpinnedAwareness(homepageAwareness, false);

            //Assert
            _mockHomepageAwarenessRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test add unpinned awareness when maximum unpinned awareness added
        /// Expectation: Selected data should added in homepage awareness table.
        /// </summary>
        [TestMethod]
        public void AddUnpinnedAwarenessWhenMaximumUnpinnedAwarenessAddedTest()
        {
            //Arrange 
            var homepageAwareness = new HomepageAwareness { UserId = 11741, AwarenessId = 4580, AwarenessType = AwarenessFixFilterType.Alert };
            _mockHomepageAwarenessRepository.Setup(x => x.IsUnpinnedAwarenessDeleted(It.IsAny<HomepageAwareness>())).Returns(false).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.AddAwarenessOnHomepage(It.IsAny<HomepageAwareness>())).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.GetUnpinnedAwarenessItemCountForUser(It.IsAny<int>(), It.IsAny<string>())).Returns(2).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.IsAwarenessExistOnHomepage(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(false).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetCompanyIdByUserId(It.IsAny<int>())).Returns(1).Verifiable();
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            _target.AddUnpinnedAwareness(homepageAwareness, false);

            //Assert
            _mockHomepageAwarenessRepository.Verify();
            _mockAppUserRepository.Verify(x => x.GetCompanyIdByUserId(It.IsAny<int>()), Times.Once());
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test add unpinned awareness when awareness already exist
        /// Expectation: Selected awareness date should updated in homepage awareness table.
        /// </summary>
        [TestMethod]
        public void AddUnpinnedAwarenessWhenAwarenessAlreadyExistTest()
        {
            //Arrange 
            var homepageAwareness = new HomepageAwareness { UserId = 11741, AwarenessId = 4580, AwarenessType = AwarenessFixFilterType.Alert };
            _mockHomepageAwarenessRepository.Setup(x => x.IsUnpinnedAwarenessDeleted(It.IsAny<HomepageAwareness>())).Returns(false).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.UpdateAwarenessOnHomepage(It.IsAny<HomepageAwareness>(), It.IsAny<bool>())).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.IsAwarenessExistOnHomepage(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(true).Verifiable();

            //Act
            _target.AddUnpinnedAwareness(homepageAwareness, false);

            //Assert
            _mockHomepageAwarenessRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test add unpinned awareness when awareness is deleted true in database.
        /// Expectation: Selected awareness data should not be add/updated in homepage awareness table.
        /// </summary>
        [TestMethod]
        public void AddUnpinnedAwarenessIsDeletedTest()
        {
            //Arrange 
            var homepageAwareness = new HomepageAwareness { UserId = 11741, AwarenessId = 4580, AwarenessType = AwarenessFixFilterType.Alert };
            _mockHomepageAwarenessRepository.Setup(x => x.IsUnpinnedAwarenessDeleted(It.IsAny<HomepageAwareness>())).Returns(true).Verifiable();

            //Act
            _target.AddUnpinnedAwareness(homepageAwareness, false);

            //Assert
            _mockHomepageAwarenessRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test remove unused unpinned awareness items.
        /// Expectation: Selected data should be updated in homepage awareness table.
        /// </summary>
        [TestMethod]
        public void RemoveUnusedUnpinnedAwarenessItemsTest()
        {
            //Arrange 
            var awarenessIds = new List<int> { 1023, 1024 };
            const int userId = 234;
            const int companyId = 33;
            _mockHomepageAwarenessRepository.Setup(x => x.RemoveUnusedUnpinnedAwarenessItems(It.IsAny<int>())).Returns(awarenessIds).Verifiable();
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            _target.RemoveUnusedUnpinnedItems(userId, companyId);

            //Assert
            _mockHomepageAwarenessRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test remove unused unpinned awareness items.
        /// Expectation: Selected data should be not updated in homepage awareness table and return zero count.
        /// </summary>
        [TestMethod]
        public void RemoveUnusedUnpinnedAwarenessItemsWhenNoUnusedItemsAvailableTest()
        {
            //Arrange 
            const int userId = 234;
            const int companyId = 33;
            _mockHomepageAwarenessRepository.Setup(x => x.RemoveUnusedUnpinnedAwarenessItems(It.IsAny<int>())).Returns(AwarenessIds).Verifiable();

            //Act
            _target.RemoveUnusedUnpinnedItems(userId, companyId);

            //Assert
            _mockHomepageAwarenessRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test add unpinned awareness on homepage with userid zero.
        /// Expectation: Verify that specific method should not called.
        /// </summary>
        [TestMethod]
        public void AddUnpinnedAwarenessOnHomepageUserIdZeroTest()
        {
            //Act
            _target.AddUnpinnedAwarenessOnHomepage(0, 1, AwarenessFixFilterType.CustomFilter);

            //Assert
            _mockUserPreferencesRepository.Verify(x => x.GetShowSuggestionPreference(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test add unpinned awareness on homepage with awarenessid zero.
        /// Expectation: Verify that specific method should not called.
        /// </summary>
        [TestMethod]
        public void AddUnpinnedAwarenessOnHomepageAwarenessIdIdZeroTest()
        {
            //Act
            _target.AddUnpinnedAwarenessOnHomepage(1, 0, AwarenessFixFilterType.CustomFilter);

            //Assert
            _mockUserPreferencesRepository.Verify(x => x.GetShowSuggestionPreference(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test add unpinned awareness on homepage with awareness type null.
        /// Expectation: Verify that specific method should not called.
        /// </summary>
        [TestMethod]
        public void AddUnpinnedAwarenessOnHomepageAwarenessTypeNullTest()
        {
            //Act
            _target.AddUnpinnedAwarenessOnHomepage(1, 1, null);

            //Assert
            _mockUserPreferencesRepository.Verify(x => x.GetShowSuggestionPreference(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test add unpinned awareness on homepage.
        /// Expectation: Selected data should added in homepage awareness table.
        /// </summary>
        [TestMethod]
        public void AddUnpinnedAwarenessOnHomepageTest()
        {
            //Arrange 
            _mockHomepageAwarenessRepository.Setup(x => x.IsUnpinnedAwarenessDeleted(It.IsAny<HomepageAwareness>())).Returns(false).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.AddAwarenessOnHomepage(It.IsAny<HomepageAwareness>())).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.GetUnpinnedAwarenessItemCountForUser(It.IsAny<int>(), It.IsAny<string>())).Returns(2).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.IsAwarenessExistOnHomepage(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(false).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetCompanyIdByUserId(It.IsAny<int>())).Returns(1).Verifiable();
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            _target.AddUnpinnedAwarenessOnHomepage(1, 1, AwarenessFixFilterType.CustomFilter);

            //Assert
            _mockHomepageAwarenessRepository.Verify();
            _mockAppUserRepository.Verify(x => x.GetCompanyIdByUserId(It.IsAny<int>()), Times.Once());
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test add unpinned awareness on homepage.
        /// Expectation: Selected data should added in homepage awareness table.
        /// </summary>
        [TestMethod]
        public void AddUnpinnedAwarenessOnHomepageWithShowSuggestionFalseTest()
        {
            //Arrange 
            _mockHomepageAwarenessRepository.Setup(x => x.IsUnpinnedAwarenessDeleted(It.IsAny<HomepageAwareness>())).Returns(false).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.AddAwarenessOnHomepage(It.IsAny<HomepageAwareness>())).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.GetUnpinnedAwarenessItemCountForUser(It.IsAny<int>(), It.IsAny<string>())).Returns(ConfigurationParameter.MaxUnpinnedAwarenessOnHomepage - 1).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.IsAwarenessExistOnHomepage(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(false).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);

            //Act
            _target.AddUnpinnedAwarenessOnHomepage(1, 1, AwarenessFixFilterType.CustomFilter);

            //Assert
            _mockHomepageAwarenessRepository.Verify(x => x.IsUnpinnedAwarenessDeleted(It.IsAny<HomepageAwareness>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test get awareness to add on homepage when userId zero
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetAwarenessToAddOnHomepageForUserIdZeroTest()
        {
            //Act
            var actual = _target.GetAwarenessToAddOnHomepage(0);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test get awareness to add on homepage when homepage alerts limit reached
        /// Expectation: Result should be not null and status should be maximum limit reached.
        /// </summary>
        [TestMethod]
        public void GetAwarenessToAddOnHomepageWhenLimitReachedTest()
        {
            //Arrange 
            _mockHomepageAwarenessRepository.Setup(x => x.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(21);

            //Act
            var actual = _target.GetAwarenessToAddOnHomepage(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.MaxLimitReached, actual.Status);
        }

        /// <summary>
        /// Scenario: Test get awareness to add on homepage
        /// Expectation: Result should not be null and contains awareness list with search information.
        /// </summary>
        [TestMethod]
        public void GetAwarenessToAddOnHomepageTest()
        {
            //Arrange 
            _mockHomepageAwarenessRepository.Setup(x => x.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(2);
            _mockAlertRepository.Setup(x => x.GetAwarenessForHomepage(It.IsAny<int>(), It.IsAny<int>())).Returns(Alerts);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockAlertSearchInformationParser.Setup(x => x.Parse(It.IsAny<string>(), It.IsAny<string>())).Returns(AlertSearchInformation);

            //Act
            var actual = _target.GetAwarenessToAddOnHomepage(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.IsTrue(actual.AddToHomepageAwarenessListResponse.ElementAt(0).AlertInfo.ContainsKey(Core.Common.Constants.AlertSearchInformation.SearchFor));
            Assert.AreEqual("recht", actual.AddToHomepageAwarenessListResponse.ElementAt(0).AlertInfo[Core.Common.Constants.AlertSearchInformation.SearchFor].ElementAt(0));
            Assert.AreEqual("Alert1", actual.AddToHomepageAwarenessListResponse.ElementAt(0).Name);
            Assert.IsTrue(actual.AddToHomepageAwarenessListResponse.ElementAt(0).AlertInfo.ContainsKey(Core.Common.Constants.AlertSearchInformation.Criteria));
            Assert.AreEqual("Search has been done with comprehensive search", actual.AddToHomepageAwarenessListResponse.ElementAt(0).AlertInfo[Core.Common.Constants.AlertSearchInformation.Criteria].ElementAt(0));
            Assert.IsTrue(actual.AddToHomepageAwarenessListResponse.ElementAt(0).AlertInfo.ContainsKey(Core.Common.Constants.AlertSearchInformation.Author));
            Assert.AreEqual("TestAuthor", actual.AddToHomepageAwarenessListResponse.ElementAt(0).AlertInfo[Core.Common.Constants.AlertSearchInformation.Author].ElementAt(0));
            Assert.IsTrue(actual.AddToHomepageAwarenessListResponse.ElementAt(0).AlertInfo.ContainsKey(Core.Common.Constants.AlertSearchInformation.SearchInTitles));
            Assert.AreEqual("test", actual.AddToHomepageAwarenessListResponse.ElementAt(0).AlertInfo[Core.Common.Constants.AlertSearchInformation.SearchInTitles].ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test add awareness on personal homepage
        /// Expectation: Result should not be null and return success status
        /// </summary>
        [TestMethod]
        public void AddAwarenessOnPersonalHomepageTest()
        {
            //Arrange 
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockHomepageAwarenessRepository.Setup(x => x.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(9);
            _mockHomepageAwarenessRepository.Setup(x => x.AddAwarenessOnHomepage(It.IsAny<HomepageAwareness>())).Verifiable();
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.AddAwarenessOnPersonalHomepage(AddAwarenessOnHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockHomepageAwarenessRepository.Verify(x => x.AddAwarenessOnHomepage(It.IsAny<HomepageAwareness>()), Times.AtLeastOnce);
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test add awareness on personal homepage unauthorized
        /// Expectation: Result should not be null and return no access status
        /// </summary>
        [TestMethod]
        public void AddAwarenessOnPersonalHomepageUnauthorizedTest()
        {
            //Arrange 
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.AddAwarenessOnPersonalHomepage(AddAwarenessOnHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test add awareness on personal homepage invalid request
        /// Expectation: Result should not be null and return no access status
        /// </summary>
        [TestMethod]
        public void AddAwarenessOnPersonalHomepageInvalidRequestTest()
        {
            //Act
            var actual = _target.AddAwarenessOnPersonalHomepage(AddAwarenessOnHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test add awareness on personal homepage for maximum limit reached
        /// Expectation: Result should not be null and return maximum limit reached status
        /// </summary>
        [TestMethod]
        public void AddAwarenessOnPersonalHomepageMaximumLimitReachedTest()
        {
            //Arrange 
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockHomepageAwarenessRepository.Setup(x => x.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(20);

            //Act
            var actual = _target.AddAwarenessOnPersonalHomepage(AddAwarenessOnHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.MaxAwarenessForHomepageLimitReached, actual);
        }

        /// <summary>
        /// Scenario: Test get awareness for home page
        /// Expectation: Result should not be null and return alerts with metadata
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetAwarenessForHomepageTest()
        {
            //Arrange 
            _mockHomepageAwarenessRepository.Setup(x => x.RemoveUnusedUnpinnedAwarenessItems(It.IsAny<int>())).Returns(new List<int> { 4 });
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAwarenessDataForHomepage(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageAlerts);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.GetAwarenessForHomepage(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
            Assert.AreEqual("Alert1", actual.ElementAt(0).Name);
            Assert.AreEqual(1, actual.ElementAt(0).AwarenessId);
            Assert.AreEqual(1, actual.ElementAt(0).HomepageAwarenessId);
            Assert.IsTrue(actual.ElementAt(0).IsPinned);
        }

        /// <summary>
        /// Scenario: Test get awareness for home page with null
        /// Expectation: Result should be null
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetAwarenessForHomepageNullTest()
        {
            //Arrange 
            _mockHomepageAwarenessRepository.Setup(x => x.RemoveUnusedUnpinnedAwarenessItems(It.IsAny<int>())).Returns(new List<int> { 4 });
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAwarenessDataForHomepage(It.IsAny<int>(), It.IsAny<int>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.GetAwarenessForHomepage(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method for "GetFilters".
        /// Expectation: Result should return list of filters according to search information
        ///</summary>
        [TestMethod]
        public void GetFiltersTest()
        {
            //Arrange
            const string searchInformation = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Beschikking\",\"LawArea:Burgerlijke rechtsvordering\"]}]";
            _mockBreadcrumbTextGenerator.Setup(x => x.GetBreadcrumbText()).Returns("Nederland/Rechtspraak > Beschikking, Burgerlijke rechtsvordering");

            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("GetFilters", new object[] { searchInformation, 1 }, CultureInfo.InvariantCulture) as List<string>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: User can changed the status of awareness on personal home page.
        /// Expectation: Status of awareness should not be null.
        /// </summary>
        [TestMethod]
        public void ChangeAwarenessStatusOnPersonalHomepageTest()
        {
            //Arrange 
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockHomepageAwarenessRepository.Setup(x => x.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(2);
            _mockHomepageAwarenessRepository.Setup(x => x.ChangePinnedAwarenessStatusOfPersonalHomepage(It.IsAny<HomepageAwareness>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            var request = ChangeAwarenessStatusRequest;
            request.IsPinned = false;

            //Act
            var actual = _target.ChangeAwarenessStatusOnPersonalHomepage(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: User can changed the status of awareness on personal home page with null.
        /// Expectation: Status of awareness should not be no access.
        /// </summary>
        [TestMethod]
        public void ChangeAwarenessStatusOnPersonalHomepageWithNullTest()
        {
            //Act
            var actual = _target.ChangeAwarenessStatusOnPersonalHomepage(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Change the status of awareness on personal home page when unauthorised.
        /// Expectation: Status of awareness should not be no access.
        /// </summary>
        [TestMethod]
        public void ChangeAwarenessStatusOnPersonalHomepageUnauthorizedTest()
        {
            //Arrange 
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.ChangeAwarenessStatusOnPersonalHomepage(ChangeAwarenessStatusRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Change the status of awareness on personal home page when maximum limit reached.
        /// Expectation: Status of awareness should not be no access.
        /// </summary>
        [TestMethod]
        public void ChangeAwarenessStatusOnPersonalHomepageMaxLimitReachedTest()
        {
            //Arrange 
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockHomepageAwarenessRepository.Setup(x => x.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(20);
            var request = ChangeAwarenessStatusRequest;
            request.IsPinned = false;

            //Act
            var actual = _target.ChangeAwarenessStatusOnPersonalHomepage(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.MaxLimitReached, actual);
        }

        /// <summary>
        /// Scenario: Change and delete the status of awareness on personal home page.
        /// Expectation: Status of awareness should be success.
        /// </summary>
        [TestMethod]
        public void ChangeAwarenessStatusOnPersonalHomepageAndDeleteTest()
        {
            //Arrange 
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockHomepageAwarenessRepository.Setup(x => x.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(2);
            _mockHomepageAwarenessRepository.Setup(x => x.ChangePinnedAwarenessStatusOfPersonalHomepage(It.IsAny<HomepageAwareness>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.ChangeAwarenessStatusOnPersonalHomepage(ChangeAwarenessStatusRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Get execute alert data when database stored time sent value is less than solr time sent value.
        /// Expectation: Returns alert data with solr viewid.
        /// </summary>
        [TestMethod]
        public void GetAwarenessExecutionDetailsWithSolrViewIdTest()
        {
            //Arrange 
            _mockAlertRepository.Setup(x => x.GetAlertDetailsForExecute(It.IsAny<int>())).Returns(AlertDetailsForExecuteAlert);
            _mockAwarenessSentRepository.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns(AwarenessSentData);
            _mockAwarenessSentProvider.Setup(x => x.GetAwarenessSentFromSolr(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(AlertExecuteSolrResult);
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAwarenessSentProvider.Setup(x => x.GetAwarenessLastTimeChecked(It.IsAny<string>())).Returns(new DateTime(2016, 02, 01, 12, 15, 20));
            _mockAwarenessSentProvider.Setup(x => x.GetLatestViewIdForAlert(It.IsAny<int>(), It.IsAny<int>())).Returns("63f2f5fc-7a12-4d2a-9093-7c11d9c79a75");

            //Act
            var actual = _target.GetAwarenessExecutionDetails(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.AwarenessId);
            Assert.AreEqual(Core.Common.Constants.SearchType.Comprehensive, actual.SearchType);
            Assert.AreEqual(true, actual.SendAlertEmail);
            Assert.AreEqual("63f2f5fc-7a12-4d2a-9093-7c11d9c79a75", actual.ViewId);
            Assert.AreEqual(new DateTime(2016, 02, 01, 12, 15, 20).AddMilliseconds(1), actual.LastSearchDate);
            _mockAwarenessSentRepository.Verify(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Get execute alert data when database stored time sent value is greater than solr time sent value.
        /// Expectation: Returns alert data with database stored viewid.
        /// </summary>
        [TestMethod]
        public void GetAwarenessExecutionDetailsWithDatabaseStoredViewIdTest()
        {
            //Arrange 
            _mockAlertRepository.Setup(x => x.GetAlertDetailsForExecute(It.IsAny<int>())).Returns(AlertDetailsForExecuteAlert);
            _mockAwarenessSentRepository.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns(AwarenessSent);
            _mockAwarenessSentProvider.Setup(x => x.GetAwarenessSentFromSolr(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(AlertExecuteSolrResult);
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAwarenessSentProvider.Setup(x => x.GetLatestViewIdForAlert(It.IsAny<int>(), It.IsAny<int>())).Returns("1");

            //Act
            var actual = _target.GetAwarenessExecutionDetails(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.AwarenessId);
            Assert.AreEqual(Core.Common.Constants.SearchType.Comprehensive, actual.SearchType);
            Assert.AreEqual(true, actual.SendAlertEmail);
            Assert.AreEqual("1", actual.ViewId);
        }

        /// <summary>
        /// Scenario: Get execute alert data when null solr time sent value.
        /// Expectation: Returns alert data with database stored viewid.
        /// </summary>
        [TestMethod]
        public void GetAwarenessExecutionDetailsWithNullSolrTimeSentTest()
        {
            //Arrange 
            _mockAlertRepository.Setup(x => x.GetAlertDetailsForExecute(It.IsAny<int>())).Returns(AlertDetailsForExecuteAlert);
            _mockAwarenessSentRepository.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns(AwarenessSentData);
            _mockAwarenessSentProvider.Setup(x => x.GetAwarenessSentFromSolr(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(AlertExecuteSolrResultWithNullTimeSent);
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAwarenessSentProvider.Setup(x => x.GetLatestViewIdForAlert(It.IsAny<int>(), It.IsAny<int>())).Returns("63f2f5fc-7a12-4d2a-9093-7c11d9c79a75");

            //Act
            var actual = _target.GetAwarenessExecutionDetails(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.AwarenessId);
            Assert.AreEqual(Core.Common.Constants.SearchType.Comprehensive, actual.SearchType);
            Assert.AreEqual(true, actual.SendAlertEmail);
            Assert.AreEqual("63f2f5fc-7a12-4d2a-9093-7c11d9c79a75", actual.ViewId);
        }

        /// <summary>
        /// Scenario: Get execute alert data when database stored null time sent value.
        /// Expectation: Returns alert data with solr viewid.
        /// </summary>
        [TestMethod]
        public void GetAwarenessExecutionDetailsWithNullAwarenessTimeSentTest()
        {
            //Arrange 
            _mockAlertRepository.Setup(x => x.GetAlertDetailsForExecute(It.IsAny<int>())).Returns(AlertDetailsForExecuteAlert);
            _mockAwarenessSentRepository.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns(AwarenessSentDataWithNullTimeSent);
            _mockAwarenessSentProvider.Setup(x => x.GetAwarenessSentFromSolr(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(AlertExecuteSolrResult);
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAwarenessSentProvider.Setup(x => x.GetLatestViewIdForAlert(It.IsAny<int>(), It.IsAny<int>())).Returns("63f2f5fc-7a12-4d2a-9093-7c11d9c79a75");

            //Act
            var actual = _target.GetAwarenessExecutionDetails(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.AwarenessId);
            Assert.AreEqual(Core.Common.Constants.SearchType.Comprehensive, actual.SearchType);
            Assert.AreEqual(true, actual.SendAlertEmail);
            Assert.AreEqual("63f2f5fc-7a12-4d2a-9093-7c11d9c79a75", actual.ViewId);
        }

        /// <summary>
        /// Scenario: Get execute alert data when solr and database stored null time sent value.
        /// Expectation: Returns alert data with empty viewid.
        /// </summary>
        [TestMethod]
        public void GetAwarenessExecutionDetailsWithNullAwarenessAndSolrTimeSentTest()
        {
            //Arrange 
            _mockAlertRepository.Setup(x => x.GetAlertDetailsForExecute(It.IsAny<int>())).Returns(AlertDetailsForExecuteAlert);
            _mockAwarenessSentRepository.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns(AwarenessSentDataWithNullTimeSent);
            _mockAwarenessSentProvider.Setup(x => x.GetAwarenessSentFromSolr(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(AlertExecuteSolrResultWithNullTimeSent);
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAwarenessSentProvider.Setup(x => x.GetLatestViewIdForAlert(It.IsAny<int>(), It.IsAny<int>())).Returns(string.Empty);

            //Act
            var actual = _target.GetAwarenessExecutionDetails(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.AwarenessId);
            Assert.AreEqual(Core.Common.Constants.SearchType.Comprehensive, actual.SearchType);
            Assert.AreEqual(true, actual.SendAlertEmail);
            Assert.AreEqual(string.Empty, actual.ViewId);
        }

        /// <summary>
        /// Scenario: Get execute alert data when unauthorize access.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetAwarenessExecutionDetailsUnauthorizedTest()
        {
            //Arrange 
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.GetAwarenessExecutionDetails(1, 1);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Execute dossier alert and dossier is not of collection type.
        /// Expectation: Result should not be null and returns search type dossiers.
        /// </summary>
        [TestMethod]
        public void GetAwarenessExecutionDetailsForDossierTest()
        {
            //Arrange 
            const int alertId = 1;
            const int userid = 114754;
            var alert = new AlertDTO
            {
                SendAlertEmail = true,
                SearchType = Core.Common.Constants.SearchType.Dossier,
                ID = 1,
                SearchInfo = "<all><SearchText></SearchText><DossierID>5447</DossierID><ClickedTagIDs></ClickedTagIDs><ExcludedTagIDs></ExcludedTagIDs><BreadCrumb><![CDATA[Alle dossiers > Test Alert 05-11-2018]]></BreadCrumb></all>"
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertDetailsForExecute(It.IsAny<int>())).Returns(alert);
            _mockDossierRepository.Setup(x => x.IsDossierCollectionType(It.IsAny<long>())).Returns(false);

            //Act
            var actual = _target.GetAwarenessExecutionDetails(alertId, userid);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(alertId, actual.AwarenessId);
            Assert.AreEqual(Core.Common.Constants.SearchType.Dossier, actual.SearchType);
            Assert.AreEqual(true, actual.SendAlertEmail);
        }

        /// <summary>
        /// Scenario: Execute dossier alert and dossier is of collection type.
        /// Expectation: Result should not be null and return search type collection.
        /// </summary>
        [TestMethod]
        public void GetAwarenessExecutionDetailsForDossierCollectionTest()
        {
            //Arrange 
            const int alertId = 1;
            const int userid = 114754;
            var alert = new AlertDTO
            {
                SendAlertEmail = true,
                SearchType = Core.Common.Constants.SearchType.Dossier,
                ID = 1,
                SearchInfo = "<all><SearchText></SearchText><DossierID>5447</DossierID><ClickedTagIDs></ClickedTagIDs><ExcludedTagIDs></ExcludedTagIDs><BreadCrumb><![CDATA[Alle dossiers > Test Alert 05-11-2018]]></BreadCrumb></all>"
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertDetailsForExecute(It.IsAny<int>())).Returns(alert);
            _mockDossierRepository.Setup(x => x.IsDossierCollectionType(It.IsAny<long>())).Returns(true);

            //Act
            var actual = _target.GetAwarenessExecutionDetails(alertId, userid);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(alertId, actual.AwarenessId);
            Assert.AreEqual(Core.Common.Constants.SearchType.Collection, actual.SearchType);
            Assert.AreEqual(true, actual.SendAlertEmail);
        }

        /// <summary>
        /// Scenario: Test method to test Check Alerts Add On Homepage on homepage when no access is there.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void CheckAwarenessAddedOnHomepageWhenNoAccessTest()
        {
            //Arrange 
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), AlertAuthorizationMode.Access)).Returns(false);

            //Act
            var actual = _target.CheckAwarenessAddedOnHomepage(AddAwarenessOnHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method to test Check Awareness Added On Homepage method when maximum alerts are added.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void CheckAwarenessAddedOnHomepageMaximumAlertLimitReachedTest()
        {
            //Arrange 
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), AlertAuthorizationMode.Access)).Returns(true);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);
            _mockAlertRepository.Setup(x => x.GetAlertsData(It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(AlertData);
            _mockAlertRepository.Setup(x => x.GetAwarenessDataForHomepage(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageAlerts);
            _mockHomepageAwarenessRepository.Setup(x => x.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(ConfigurationParameter.MaxPinnedAwarenessOnHomepage);

            //Act
            var actual = _target.CheckAwarenessAddedOnHomepage(AddAwarenessOnHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.MaxLimitReached, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method to test Check Awareness Added On Homepage method when already alert is added.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void CheckAwarenessAddedOnHomepageWhenAlertAlreadyExistTest()
        {
            //Arrange 
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), AlertAuthorizationMode.Access)).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertsData(It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(AlertData);
            _mockAlertRepository.Setup(x => x.GetAwarenessDataForHomepage(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageAlert);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);

            //Act
            var actual = _target.CheckAwarenessAddedOnHomepage(AddAwarenessOnHomepageRequestForAlreadyExistingAlert);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.IsAddAwarenessOnHomepage.Count);
            Assert.AreEqual(ResponseStatus.AlreadyExist, actual.IsAddAwarenessOnHomepage.ElementAt(0).Status);
        }

        /// <summary>
        /// Scenario: Test method to test Check Awareness Added On Homepage method.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void CheckAwarenessAddedOnHomepageTest()
        {
            //Arrange 
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), AlertAuthorizationMode.Access)).Returns(true);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);
            _mockAlertRepository.Setup(x => x.GetAlertsData(It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(AlertData);
            _mockAlertRepository.Setup(x => x.GetAwarenessDataForHomepage(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageAlerts);

            //Act
            var actual = _target.CheckAwarenessAddedOnHomepage(AddAwarenessOnHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.IsAddAwarenessOnHomepage.Count);
            Assert.AreEqual(ResponseStatus.Confirm, actual.IsAddAwarenessOnHomepage.ElementAt(0).Status);
            Assert.AreEqual(ResponseStatus.Confirm, actual.IsAddAwarenessOnHomepage.ElementAt(1).Status);
        }

        /// <summary>
        /// Scenario: Test method to test Remove Awareness From Homepage method for null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void RemoveAlertFromHomepageNullTest()
        {
            //Act
            var actual = _target.RemoveAwarenessFromHomepage(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to test Remove Awareness From Homepage method.
        /// Expectation: Response should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void RemoveAlertFromHomepageTest()
        {
            //Arrange
            var removeAwarenessFromHomepageRequest = new RemoveAwarenessFromHomepageRequest
            {
                UserId = 114754,
                AlertId = 457
            };
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), AlertAuthorizationMode.Access)).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(AppUser);
            _mockHomepageAwarenessRepository.Setup(x => x.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(ConfigurationParameter.MaxPinnedAwarenessOnHomepage - 5);
            _mockHomepageAwarenessRepository.Setup(x => x.GetPinnedHomepageItemId(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(1);
            _mockHomepageAwarenessRepository.Setup(x => x.ChangePinnedAwarenessStatusOfPersonalHomepage(It.IsAny<HomepageAwareness>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });

            //Act
            var actual = _target.RemoveAwarenessFromHomepage(removeAwarenessFromHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(1, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.PhpRemoveItem, expectedApplicationUsageLog.ElementAt(0).EventId);
            Assert.AreEqual("<phpdetails><itemtype>Awareness</itemtype><itemid>457</itemid></phpdetails>", expectedApplicationUsageLog.ElementAt(0).ChangesMade);
        }

        /// <summary>
        /// Scenario: Test method to test Remove Awareness From Homepage method when alert is not found on homepage.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void RemoveAlertFromHomepageNotFoundTest()
        {
            //Arrange
            var removeAwarenessFromHomepageRequest = new RemoveAwarenessFromHomepageRequest()
            {
                UserId = 114754,
                AlertId = 14457
            };
            _mockHomepageAwarenessRepository.Setup(x => x.GetPinnedHomepageItemId(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(0);

            //Act
            var actual = _target.RemoveAwarenessFromHomepage(removeAwarenessFromHomepageRequest);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the add awareness on homepage request.
        /// </summary>
        /// <value>
        /// The add awareness on homepage request.
        /// </value>
        private static AddAwarenessOnHomepageRequest AddAwarenessOnHomepageRequest
        {
            get
            {
                const string date = "05-06-2016";
                return new AddAwarenessOnHomepageRequest
                {
                    AwarenessItems = TestData.SelectedAlertList,
                    CompanyId = 1,
                    Department = "New",
                    FunctionArea = "aa",
                    UserId = 11741,
                    IsPinned = true,
                    ModifiedDate = Convert.ToDateTime(date, CultureInfo.InvariantCulture),
                    IsHomepageAwareness = true
                };
            }
        }

        /// <summary>
        /// Gets the homepage awareness ids.
        /// </summary>
        /// <value>
        /// The homepage awareness ids.
        /// </value>
        private static ICollection<int> AwarenessIds
        {
            get { return null; }
        }

        /// <summary>
        /// Gets the alerts data.
        /// </summary>
        /// <value>
        /// The alerts data.
        /// </value>
        private static DataSet Alerts
        {
            get
            {
                var alertsData = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var alerts = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                alerts.Clear();
                alerts.Columns.Add("ID", typeof(int));
                alerts.Columns.Add("Name", typeof(string));
                alerts.Columns.Add("SearchType", typeof(string));
                alerts.Columns.Add("SearchInfo", typeof(string));

                var dataRow = alerts.NewRow();
                dataRow["ID"] = 1;
                dataRow["Name"] = "Alert1";
                dataRow["SearchType"] = Core.Common.Constants.SearchType.Comprehensive;
                dataRow["SearchInfo"] = "<all><ComprehensiveSearch><searchtext><![CDATA[recht]]></searchtext><DatumPublicatie>EnactmentDate</DatumPublicatie><CSFromDate>03-05-2017</CSFromDate><CSToDate>11-08-2017</CSToDate><Nottext><![CDATA[test]]></Nottext><TitleText><![CDATA[test]]></TitleText><CSAuthorText><![CDATA[TestAuthor]]></CSAuthorText><IsExtended>True</IsExtended><SortBy>score</SortBy><CSToDateChecked>1</CSToDateChecked><CSBreadcrumb><![CDATA[[{\"Filters\":[\"Jurisdiction_HF: 1 | 010_Nederland | 010_Rechtspraak\"]}]]]></CSBreadcrumb></ComprehensiveSearch></all>";
                alerts.Rows.Add(dataRow);

                alertsData.Tables.Add(alerts);
                return alertsData;
            }
        }

        /// <summary>
        /// Gets the alert search information.
        /// </summary>
        /// <value>
        /// The alert search information.
        /// </value>
        private static IDictionary<string, ICollection<string>> AlertSearchInformation
        {
            get
            {
                var searchInformation = new Dictionary<string, ICollection<string>>
                {
                    {
                        Core.Common.Constants.AlertSearchInformation.SearchFor, new List<string> {"recht"}
                    },
                    {
                        Core.Common.Constants.AlertSearchInformation.Criteria, new List<string> { "Search has been done with comprehensive search" }
                    },
                    {
                        Core.Common.Constants.AlertSearchInformation.SearchInTitles, new List<string> {"test"}
                    },
                    {
                        Core.Common.Constants.AlertSearchInformation.Author, new List<string> {"TestAuthor"}
                    }
                };
                return searchInformation;
            }
        }

        /// <summary>
        /// Gets the homepage alerts.
        /// </summary>
        /// <value>
        /// The homepage alerts.
        /// </value>
        private static DataSet HomepageAlerts
        {
            get
            {
                var alertsData = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var alerts = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                alerts.Clear();
                alerts.Columns.Add("HomepageAwarenessId", typeof(int));
                alerts.Columns.Add("AwarenessId", typeof(int));
                alerts.Columns.Add("Name", typeof(string));
                alerts.Columns.Add("SearchInfo", typeof(string));
                alerts.Columns.Add("IsPinned", typeof(bool));
                alerts.Columns.Add("Type", typeof(int));
                alerts.Columns.Add("Remarks", typeof(string));
                alerts.Columns.Add("Frequency", typeof(string));
                alerts.Columns.Add("SearchType", typeof(string));
                alerts.Columns.Add("IsDeleted", typeof(bool));

                var dataRow = alerts.NewRow();
                dataRow["HomepageAwarenessId"] = 1;
                dataRow["AwarenessId"] = 1;
                dataRow["Name"] = "Alert1";
                dataRow["SearchType"] = Core.Common.Constants.SearchType.Comprehensive;
                dataRow["SearchInfo"] = "<all><ComprehensiveSearch><searchtext><![CDATA[recht]]></searchtext><DatumPublicatie>EnactmentDate</DatumPublicatie><CSFromDate>03-05-2017</CSFromDate><CSToDate>11-08-2017</CSToDate><Nottext><![CDATA[test]]></Nottext><TitleText><![CDATA[test]]></TitleText><CSAuthorText><![CDATA[TestAuthor]]></CSAuthorText><IsExtended>True</IsExtended><SortBy>score</SortBy><CSToDateChecked>1</CSToDateChecked><CSBreadcrumb><![CDATA[[{\"Filters\":[\"Jurisdiction_HF: 1 | 010_Nederland | 010_Rechtspraak\"]}]]]></CSBreadcrumb></ComprehensiveSearch></all>";
                dataRow["IsPinned"] = true;
                dataRow["Type"] = 2501;
                dataRow["Remarks"] = "This is test alert";
                dataRow["Frequency"] = "W";
                dataRow["IsDeleted"] = true;
                alerts.Rows.Add(dataRow);

                dataRow = alerts.NewRow();
                dataRow["HomepageAwarenessId"] = 2;
                dataRow["AwarenessId"] = 2;
                dataRow["Name"] = "Alert2";
                dataRow["SearchType"] = Core.Common.Constants.SearchType.Dossier;
                dataRow["SearchInfo"] = "<all><SearchText></SearchText><DossierID>2662</DossierID><ClickedTagIDs></ClickedTagIDs><ExcludedTagIDs></ExcludedTagIDs><BreadCrumb><![CDATA[Alle dossiers > Test-Dossier]]></BreadCrumb></all>";
                dataRow["IsPinned"] = true;
                dataRow["Type"] = 2502;
                dataRow["Remarks"] = "This is test alert 2";
                dataRow["Frequency"] = "D";
                dataRow["IsDeleted"] = true;
                alerts.Rows.Add(dataRow);

                dataRow = alerts.NewRow();
                dataRow["HomepageAwarenessId"] = 3;
                dataRow["AwarenessId"] = 3;
                dataRow["Name"] = "Alert3";
                dataRow["SearchType"] = Core.Common.Constants.SearchType.DocumentBrowserWithBron;
                dataRow["SearchInfo"] = "<all><PBSelectedNodes><![CDATA[2585]]></PBSelectedNodes><PBBron><![CDATA[ñABkortñ]]></PBBron></all>";
                dataRow["IsPinned"] = false;
                dataRow["Type"] = 2503;
                dataRow["Remarks"] = "This is test alert 3";
                dataRow["Frequency"] = "W";
                dataRow["IsDeleted"] = true;
                alerts.Rows.Add(dataRow);

                alertsData.Tables.Add(alerts);
                return alertsData;
            }
        }

        /// <summary>
        /// Gets the change awareness status request.
        /// </summary>
        /// <value>
        /// The change awareness status request.
        /// </value>
        private static PinnedUnpinnedAwarenessFromHomepageRequest ChangeAwarenessStatusRequest
        {
            get
            {
                return new PinnedUnpinnedAwarenessFromHomepageRequest
                {
                    AwarenessId = 1,
                    IsPinned = true,
                    AwarenessType = "Alert",
                    CompanyId = 1,
                    Department = "New",
                    FunctionArea = "aa",
                    HomepageAwarenessId = 1,
                    UserId = 1
                };
            }
        }

        /// <summary>
        /// Gets the alert details for execute alert.
        /// </summary>
        /// <value>
        /// The alert details for execute alert.
        /// </value>
        private static AlertDTO AlertDetailsForExecuteAlert => new AlertDTO
        {
            SendAlertEmail = true,
            SearchType = Core.Common.Constants.SearchType.Comprehensive,
            ID = 1
        };

        /// <summary>
        /// Gets the awareness sent data.
        /// </summary>
        /// <value>
        /// The awareness sent data.
        /// </value>
        private static AwarenessSentDTO AwarenessSentData => new AwarenessSentDTO
        {
            ViewId = "63f2f5fc-7a12-4d2a-9093-7c11d9c79a75",
            TimeSent = new DateTime(2016, 01, 02)
        };

        /// <summary>
        /// Gets the alert execute solr result.
        /// </summary>
        /// <value>
        /// The alert execute solr result.
        /// </value>
        private static SolrResult AlertExecuteSolrResult => new SolrResult
        {
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(AwarenessBoxIndex.ViewId, "63f2f5fc-7a12-4d2a-9093-7c11d9c79a75"),
                        new DocumentField(AwarenessBoxIndex.TimeSent, new DateTime(2017, 05, 17, 10, 05, 25))
                    }
                }
            }
        };

        /// <summary>
        /// Gets the alert execute solr result with null time sent.
        /// </summary>
        /// <value>
        /// The alert execute solr result with null time sent.
        /// </value>
        private static SolrResult AlertExecuteSolrResultWithNullTimeSent => new SolrResult
        {
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(AwarenessBoxIndex.ViewId, "63f2f5fc-7a12-4d2a-9093-7c11d9c79a75")
                    }
                }
            }
        };

        /// <summary>
        /// Gets the awareness sent data with null time sent.
        /// </summary>
        /// <value>
        /// The awareness sent data with null time sent.
        /// </value>
        private static AwarenessSentDTO AwarenessSentDataWithNullTimeSent => new AwarenessSentDTO
        {
            ViewId = "1"
        };

        /// <summary>
        /// Gets the awareness sent.
        /// </summary>
        /// <value>
        /// The awareness sent.
        /// </value>
        private static AwarenessSentDTO AwarenessSent => new AwarenessSentDTO
        {
            ViewId = "1",
            TimeSent = new DateTime(2017, 05, 18)
        };


        /// <summary>
        /// Gets the legal intelligence dto.
        /// </summary>
        /// <value>
        /// The legal intelligence dto.
        /// </value>
        private static SiteInformationDTO LegalIntelligenceDto
        {
            get
            {
                var siteInfo = new SiteInformationDTO
                {
                    ID = 1,
                    Name = "Legal Intelligence",
                    Code = "LI",
                    DefaultTheme = "Red",
                    IsDefault = true
                };
                return siteInfo;
            }
        }

        /// <summary>
        /// Gets or sets the application user.
        /// </summary>
        /// <value>
        /// The application user.
        /// </value>
        private static AppUserDTO AppUser
        {
            get
            {
                return new AppUserDTO
                {
                    Email = "user1@li.com",
                    FunctionArea = "Coding",
                    Department = "IT",
                    FullName = "User1",
                    CompID = 1
                };
            }
        }

        /// <summary>
        /// Gets the alert data.
        /// </summary>
        /// <value>
        /// The alert data.
        /// </value>
        private static ICollection<AlertDTO> AlertData => new List<AlertDTO>
        {
            new AlertDTO
            {
                ID = 14500,
                Name = "Test Alert",
                UserID = 123456

            },
            new AlertDTO
            {
                ID = 145789,
                Name = "Alert1",
                UserID = 115416

            }
        };

        /// <summary>
        /// Gets the homepage alert.
        /// </summary>
        /// <value>
        /// The homepage alert.
        /// </value>
        private static DataSet HomepageAlert
        {
            get
            {
                var alertsData = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var alerts = new DataTable("alertTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                alerts.Columns.Add("HomepageAwarenessId", typeof(int));
                alerts.Columns.Add("AwarenessId", typeof(int));
                alerts.Columns.Add("Name", typeof(string));
                alerts.Columns.Add("SearchInfo", typeof(string));
                alerts.Columns.Add("IsPinned", typeof(bool));
                alerts.Columns.Add("Type", typeof(int));
                alerts.Columns.Add("Remarks", typeof(string));
                alerts.Columns.Add("Frequency", typeof(string));
                alerts.Columns.Add("SearchType", typeof(string));
                alerts.Columns.Add("IsDeleted", typeof(bool));

                var dataRow = alerts.NewRow();
                dataRow["HomepageAwarenessId"] = 1;
                dataRow["AwarenessId"] = 145789;
                dataRow["Name"] = "Alert1";
                dataRow["SearchType"] = Core.Common.Constants.SearchType.Comprehensive;
                dataRow["SearchInfo"] = "<all><ComprehensiveSearch><searchtext><![CDATA[recht]]></searchtext><DatumPublicatie>EnactmentDate</DatumPublicatie><CSFromDate>03-05-2017</CSFromDate><CSToDate>11-08-2017</CSToDate><Nottext><![CDATA[test]]></Nottext><TitleText><![CDATA[test]]></TitleText><CSAuthorText><![CDATA[TestAuthor]]></CSAuthorText><IsExtended>True</IsExtended><SortBy>score</SortBy><CSToDateChecked>1</CSToDateChecked><CSBreadcrumb><![CDATA[[{\"Filters\":[\"Jurisdiction_HF: 1 | 010_Nederland | 010_Rechtspraak\"]}]]]></CSBreadcrumb></ComprehensiveSearch></all>";
                dataRow["IsPinned"] = true;
                dataRow["Type"] = 2501;
                dataRow["Remarks"] = "This is test alert";
                dataRow["Frequency"] = "W";
                dataRow["IsDeleted"] = false;
                alerts.Rows.Add(dataRow);

                alertsData.Tables.Add(alerts);
                return alertsData;
            }
        }

        /// <summary>
        /// Gets the add awareness on homepage request for already existing alert.
        /// </summary>
        /// <value>
        /// The add awareness on homepage request for already existing alert.
        /// </value>
        private static AddAwarenessOnHomepageRequest AddAwarenessOnHomepageRequestForAlreadyExistingAlert
        {
            get
            {
                const string date = "05-06-2016";
                return new AddAwarenessOnHomepageRequest
                {
                    AwarenessItems = new List<int> { 145789 },
                    CompanyId = 1,
                    Department = "New",
                    FunctionArea = "aa",
                    UserId = 11741,
                    IsPinned = true,
                    ModifiedDate = Convert.ToDateTime(date, CultureInfo.InvariantCulture),
                    IsHomepageAwareness = true
                };
            }
        }

        #endregion
    }
}