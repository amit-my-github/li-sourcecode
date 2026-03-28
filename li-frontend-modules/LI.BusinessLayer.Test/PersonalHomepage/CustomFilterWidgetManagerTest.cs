using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.PersonalHomepage;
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
    /// Custom filter widget manager test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class CustomFilterWidgetManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICustomFilterWidgetManager _target;

        /// <summary>
        /// The mock preselection profiles repository
        /// </summary>
        private Mock<IPreSelectionProfilesRepository> _mockPreSelectionProfilesRepository;

        /// <summary>
        /// The mock homepage awareness repository
        /// </summary>
        private Mock<IHomepageAwarenessRepository> _mockHomepageAwarenessRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock custom filter authorization
        /// </summary>
        private Mock<ICustomFilterAuthorization> _mockCustomFilterAuthorization;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock share pre selection profiles repository
        /// </summary>
        private Mock<ISharePreSelectionProfilesRepository> _mockSharePreSelectionProfilesRepository;

        /// <summary>
        /// The mock share pre selection profile department repository
        /// </summary>
        private Mock<ISharePreSelectionProfileDepartmentRepository> _mockSharePreSelectionProfileDepartmentRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The custom filter widget unit of work
        /// </summary>
        private ICustomFilterWidgetUnitOfWork _customFilterWidgetUnitOfWork;

        /// <summary>
        /// The mock awareness widget manager
        /// </summary>
        private Mock<IAwarenessWidgetManager> _mockAwarenessWidgetManager;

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
            _mockPreSelectionProfilesRepository = new Mock<IPreSelectionProfilesRepository>();
            _mockPreSelectionProfilesRepository.SetupAllProperties();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockSubSiteInformation.SetupAllProperties();
            _mockCustomFilterAuthorization = new Mock<ICustomFilterAuthorization>();
            _mockLogger = new Mock<ILogger>();
            _mockSharePreSelectionProfilesRepository = new Mock<ISharePreSelectionProfilesRepository>();
            _mockSharePreSelectionProfileDepartmentRepository = new Mock<ISharePreSelectionProfileDepartmentRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _customFilterWidgetUnitOfWork = new CustomFilterWidgetUnitOfWork(_mockPreSelectionProfilesRepository.Object, _mockHomepageAwarenessRepository.Object, _mockSharePreSelectionProfilesRepository.Object, _mockSharePreSelectionProfileDepartmentRepository.Object, _mockUserPreferencesRepository.Object, _mockAppUserRepository.Object);
            _mockAwarenessWidgetManager = new Mock<IAwarenessWidgetManager>();
            _target = new CustomFilterWidgetManager(SubSiteCode.LegalIntelligence, _mockSubSiteInformation.Object, _mockCustomFilterAuthorization.Object, _mockLogger.Object, _customFilterWidgetUnitOfWork, _mockAwarenessWidgetManager.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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
        /// Scenario: Test method for get customfilters to add on homepage.
        /// Expectation: The result should return succss as status.
        /// </summary>
        [TestMethod]
        public void GetCustomFiltersToAddOnHomepageTest()
        {
            //Arrange 
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockHomepageAwarenessRepository.Setup(x => x.GetCustomFiltersCountForUser(It.IsAny<int>())).Returns(2);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFiltersToAddOnHomepage(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(CustomFilters);
            _mockAwarenessWidgetManager.SetupSequence(x => x.GetFilters(It.IsAny<string>(), It.IsAny<int>())).Returns(new List<string> { "Nederland/Rechtspraak > Cassatie", "Centrale Nederlandse rechtscolleges > Hoge Raad, Centrale Nederlandse rechtscolleges > Raad van State" }).Returns(new List<string>()).Returns(new List<string> { "Nederland/Rechtspraak > @ShowExcludedImage@2000-heden > @ShowExcludedImage@AB, AR" }).Returns(new List<string> { "Rechtspraak.nl, www.domjur.nl, Recht.nl, Europese Unie, EU Curia, wetten.nl, Boek9.nl, Boek7-10.nl" });
            const string expectedStatus = ResponseStatus.Success;

            //Act
            var actual = _target.GetCustomFiltersToAddOnHomepage(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
            Assert.IsTrue(actual.AddToHomepageCustomFilters.Count == 4);
            Assert.AreEqual("Nederland/Rechtspraak > Cassatie", actual.AddToHomepageCustomFilters.ElementAt(0).MainFilters.ElementAt(0));
            Assert.AreEqual("CustomFilter2", actual.AddToHomepageCustomFilters.ElementAt(1).Name);
            Assert.AreEqual("Search text: recht auto", actual.AddToHomepageCustomFilters.ElementAt(1).AdvancePreSelectionFilters.ElementAt(0).Value);
            Assert.IsTrue(actual.AddToHomepageCustomFilters.ElementAt(1).AdvancePreSelectionFilters.ElementAt(0).ShowFilterWithOptionText);
            Assert.AreEqual(3, actual.AddToHomepageCustomFilters.ElementAt(2).Id);
            Assert.AreEqual("Nederland/Rechtspraak > @ShowExcludedImage@2000-heden > @ShowExcludedImage@AB, AR", actual.AddToHomepageCustomFilters.ElementAt(2).MainFilters.ElementAt(0));
            Assert.AreEqual("CustomFilter4", actual.AddToHomepageCustomFilters.ElementAt(3).Name);
            Assert.AreEqual("Rechtspraak.nl, www.domjur.nl, Recht.nl, Europese Unie, EU Curia, wetten.nl, Boek9.nl, Boek7-10.nl", actual.AddToHomepageCustomFilters.ElementAt(3).MainFilters.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test method for get customfilters to add on homepage when already maximum customfilters added.
        /// Expectation: The result should be maximum limit reached status.
        /// </summary>
        [TestMethod]
        public void GetCustomFiltersToAddOnHomepageMaxLimitReachedTest()
        {
            //Arrange 
            _mockHomepageAwarenessRepository.Setup(x => x.GetCustomFiltersCountForUser(It.IsAny<int>())).Returns(25);
            const string expectedStatus = ResponseStatus.MaxLimitReached;

            //Act
            var actual = _target.GetCustomFiltersToAddOnHomepage(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for get customfilters to add on homepage with invalid userid.
        /// Expectation: The result should be no access.
        /// </summary>
        [TestMethod]
        public void GetCustomFiltersToAddOnHomepageMaxLimitReachedInvalidUserIdTest()
        {
            //Arrange 
            _mockHomepageAwarenessRepository.Setup(x => x.GetCustomFiltersCountForUser(It.IsAny<int>())).Returns(25);
            const string expectedStatus = ResponseStatus.NoAccess;

            //Act
            var actual = _target.GetCustomFiltersToAddOnHomepage(0, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for get customfilters to add on homepage with invalid companyid.
        /// Expectation: The result should be no access.
        /// </summary>
        [TestMethod]
        public void GetCustomFiltersToAddOnHomepageMaxLimitReachedInvalidCompanyIdTest()
        {
            //Arrange 
            _mockHomepageAwarenessRepository.Setup(x => x.GetCustomFiltersCountForUser(It.IsAny<int>())).Returns(25);
            const string expectedStatus = ResponseStatus.NoAccess;

            //Act
            var actual = _target.GetCustomFiltersToAddOnHomepage(1, 0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for add customfilters on homepage when request is null.
        /// Expectation: The result should be not found status.
        /// </summary>
        [TestMethod]
        public void AddCustomFilterOnHomepageNotFoundTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.NotFound;

            //Act
            var actual = _target.AddCustomFilterOnHomepage(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            _mockCustomFilterAuthorization.Verify(x => x.AuthorizeCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>()), Times.Never);
            _mockHomepageAwarenessRepository.Verify(x => x.AddAwarenessOnHomepage(It.IsAny<HomepageAwareness>()), Times.Never);
            _mockSubSiteInformation.Verify(x => x.GetSiteByCode(It.IsAny<string>()), Times.Never);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for add customfilters on homepage when request customer filter not valid.
        /// Expectation: The result should be no access status.
        /// </summary>
        [TestMethod]
        public void AddCustomFilterOnHomepageNoAccessTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.NoAccess;
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.AddCustomFilterOnHomepage(AddCustomFilterOnHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            _mockHomepageAwarenessRepository.Verify(x => x.AddAwarenessOnHomepage(It.IsAny<HomepageAwareness>()), Times.Never);
            _mockSubSiteInformation.Verify(x => x.GetSiteByCode(It.IsAny<string>()), Times.Never);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for add customfilters on homepage when already maximum customfilters added.
        /// Expectation: The result should be maximun awareness limit reached status.
        /// </summary>
        [TestMethod]
        public void AddCustomFilterOnHomepageMaxAwarenessLimitReachedTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.MaxLimitReached;
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockHomepageAwarenessRepository.Setup(x => x.GetPinnedCustomFilterCountForUser(It.IsAny<int>())).Returns(ConfigurationParameter.MaxPinnedCustomFiltersOnHomepage);

            //Act
            var actual = _target.AddCustomFilterOnHomepage(AddCustomFilterOnHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            _mockHomepageAwarenessRepository.Verify(x => x.AddAwarenessOnHomepage(It.IsAny<HomepageAwareness>()), Times.Never);
            _mockSubSiteInformation.Verify(x => x.GetSiteByCode(It.IsAny<string>()), Times.Never);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for add customfilters on homepage when all valid data.
        /// Expectation: The result should be success status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddCustomFilterOnHomepageSuccessTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.Success;
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockHomepageAwarenessRepository.Setup(x => x.GetPinnedCustomFilterCountForUser(It.IsAny<int>())).Returns(ConfigurationParameter.MaxPinnedCustomFiltersOnHomepage - 1);
            _mockHomepageAwarenessRepository.Setup(x => x.AddAwarenessOnHomepage(It.IsAny<HomepageAwareness>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });

            //Act
            var actual = _target.AddCustomFilterOnHomepage(AddCustomFilterOnHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            Assert.AreEqual(1, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.PhpAddNewItem, expectedApplicationUsageLog.ElementAt(0).EventId);
            Assert.AreEqual("<phpdetails><itemtype>CustomFilter</itemtype><itemid>1</itemid></phpdetails>", expectedApplicationUsageLog.ElementAt(0).ChangesMade);
        }

        /// <summary>
        /// Scenario: Test method for get customfilters for homepage with shared by department.
        /// Expectation: The result should return homepage custom filter response.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetCustomFiltersForHomepageSharedByDepartmentTest()
        {
            //Arrange 
            var awarenessIds = new List<int> { 1023, 1024 };
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockHomepageAwarenessRepository.Setup(x => x.RemoveUnusedUnpinnedAwarenessItems(It.IsAny<int>())).Returns(awarenessIds).Verifiable();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFiltersForHomepage(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageCustomFilters);
            _mockSharePreSelectionProfilesRepository.Setup(x => x.IsSharedUserExist(It.IsAny<long>())).Returns(false);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetDepartments(It.IsAny<long>(), It.IsAny<int>())).Returns(Departements);
            _mockAwarenessWidgetManager.SetupSequence(x => x.GetFilters(It.IsAny<string>(), It.IsAny<int>())).Returns(new List<string> { "Nederland/Rechtspraak > Cassatie", "Centrale Nederlandse rechtscolleges > Hoge Raad, Centrale Nederlandse rechtscolleges > Raad van State" }).Returns(new List<string> { "Commentaar Ondernemingsrecht - Algemeen", "FG > Pieterse, L.J.A.", "Nederland/Rechtspraak > AR Updates > false > Rechtbanken" }).Returns(new List<string>()).Returns(new List<string> { "Rechtspraak.nl, www.domjur.nl, Recht.nl, Europese Unie, EU Curia, wetten.nl, Boek9.nl, Boek7-10.nl" });
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.GetCustomFiltersForHomepage(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.PinnedCustomFilters);
            var pinnedCustomFilters = actual.PinnedCustomFilters;
            Assert.AreEqual(3, pinnedCustomFilters.Count);
            Assert.AreEqual(2, pinnedCustomFilters.ElementAt(0).FilterPath.Count);
            Assert.AreEqual("Nederland/Rechtspraak > Cassatie", pinnedCustomFilters.ElementAt(0).FilterPath.ElementAt(0));
            Assert.AreEqual("Centrale Nederlandse rechtscolleges > Hoge Raad, Centrale Nederlandse rechtscolleges > Raad van State", pinnedCustomFilters.ElementAt(0).FilterPath.ElementAt(1));
            Assert.AreEqual(true, pinnedCustomFilters.ElementAt(0).IsPinned);
            Assert.AreEqual(true, pinnedCustomFilters.ElementAt(0).IsPreSelectionProfileShared);
            Assert.IsNotNull(pinnedCustomFilters.ElementAt(1).FilterPath);
            Assert.AreEqual(3, pinnedCustomFilters.ElementAt(1).FilterPath.Count);
            Assert.AreEqual("Commentaar Ondernemingsrecht - Algemeen", pinnedCustomFilters.ElementAt(1).FilterPath.ElementAt(0));
            Assert.AreEqual("FG > Pieterse, L.J.A.", pinnedCustomFilters.ElementAt(1).FilterPath.ElementAt(1));
            Assert.AreEqual("Nederland/Rechtspraak > AR Updates > false > Rechtbanken", pinnedCustomFilters.ElementAt(1).FilterPath.ElementAt(2));
            Assert.IsNotNull(pinnedCustomFilters.ElementAt(1).SearchQuery);
            Assert.AreEqual(4, pinnedCustomFilters.ElementAt(1).SearchQuery.Count);
            Assert.AreEqual("recht auto (With options)", pinnedCustomFilters.ElementAt(1).SearchQuery.ElementAt(0));
            Assert.AreEqual("recht auto", pinnedCustomFilters.ElementAt(1).SearchQuery.ElementAt(1));
            Assert.AreEqual(true, pinnedCustomFilters.ElementAt(0).IsPinned);
            Assert.AreEqual(true, pinnedCustomFilters.ElementAt(0).IsPreSelectionProfileShared);
            Assert.IsNotNull(actual.UnpinnedCustomFilters);
            var unpinnedCustomFilters = actual.UnpinnedCustomFilters;
            Assert.AreEqual(1, unpinnedCustomFilters.Count);
            Assert.IsNotNull(unpinnedCustomFilters.ElementAt(0).FilterPath);
            Assert.AreEqual(1, unpinnedCustomFilters.ElementAt(0).FilterPath.Count);
            Assert.AreEqual("Rechtspraak.nl, www.domjur.nl, Recht.nl, Europese Unie, EU Curia, wetten.nl, Boek9.nl, Boek7-10.nl", unpinnedCustomFilters.ElementAt(0).FilterPath.ElementAt(0));
            Assert.AreEqual(false, unpinnedCustomFilters.ElementAt(0).IsPinned);
            Assert.AreEqual(true, pinnedCustomFilters.ElementAt(0).IsPreSelectionProfileShared);
            Assert.AreEqual(2, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.PhpAutomaticUnpinnedItemRemoved, expectedApplicationUsageLog.ElementAt(0).EventId);
            Assert.AreEqual("<phpdetails><itemtype>CustomFilter</itemtype><itemid>1023</itemid></phpdetails>", expectedApplicationUsageLog.ElementAt(0).ChangesMade);
            Assert.AreEqual(EventType.PhpAutomaticUnpinnedItemRemoved, expectedApplicationUsageLog.ElementAt(1).EventId);
            Assert.AreEqual("<phpdetails><itemtype>CustomFilter</itemtype><itemid>1024</itemid></phpdetails>", expectedApplicationUsageLog.ElementAt(1).ChangesMade);
            _mockHomepageAwarenessRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for get customfilters for homepage when no unused pinned items.
        /// Expectation: Returns homepage custom filter data.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetCustomFiltersForHomepageWhenNoUnusedItemsAvailableTest()
        {
            //Arrange 
            _mockHomepageAwarenessRepository.Setup(x => x.RemoveUnusedUnpinnedAwarenessItems(It.IsAny<int>())).Returns(new List<int>()).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFiltersForHomepage(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageCustomFilters);
            _mockSharePreSelectionProfilesRepository.Setup(x => x.IsSharedUserExist(It.IsAny<long>())).Returns(true);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetDepartments(It.IsAny<long>(), It.IsAny<int>())).Returns(Departements);
            _mockAwarenessWidgetManager.SetupSequence(x => x.GetFilters(It.IsAny<string>(), It.IsAny<int>())).Returns(new List<string> { "Nederland/Rechtspraak > Cassatie", "Centrale Nederlandse rechtscolleges > Hoge Raad, Centrale Nederlandse rechtscolleges > Raad van State" }).Returns(new List<string> { "Commentaar Ondernemingsrecht - Algemeen", "FG > Pieterse, L.J.A.", "Nederland/Rechtspraak > AR Updates > false > Rechtbanken" }).Returns(new List<string>()).Returns(new List<string> { "Rechtspraak.nl, www.domjur.nl, Recht.nl, Europese Unie, EU Curia, wetten.nl, Boek9.nl, Boek7-10.nl" });
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.GetCustomFiltersForHomepage(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.PinnedCustomFilters);
            var pinnedCustomFilters = actual.PinnedCustomFilters;
            Assert.AreEqual(3, pinnedCustomFilters.Count);
            Assert.IsNotNull(pinnedCustomFilters.ElementAt(0).FilterPath);
            Assert.AreEqual(2, pinnedCustomFilters.ElementAt(0).FilterPath.Count);
            Assert.AreEqual("Nederland/Rechtspraak > Cassatie", pinnedCustomFilters.ElementAt(0).FilterPath.ElementAt(0));
            Assert.AreEqual("Centrale Nederlandse rechtscolleges > Hoge Raad, Centrale Nederlandse rechtscolleges > Raad van State", pinnedCustomFilters.ElementAt(0).FilterPath.ElementAt(1));
            Assert.AreEqual(true, pinnedCustomFilters.ElementAt(0).IsPinned);
            Assert.AreEqual(true, pinnedCustomFilters.ElementAt(0).IsPreSelectionProfileShared);
            Assert.AreEqual(3, pinnedCustomFilters.ElementAt(1).FilterPath.Count);
            Assert.AreEqual("Commentaar Ondernemingsrecht - Algemeen", pinnedCustomFilters.ElementAt(1).FilterPath.ElementAt(0));
            Assert.AreEqual("FG > Pieterse, L.J.A.", pinnedCustomFilters.ElementAt(1).FilterPath.ElementAt(1));
            Assert.AreEqual("Nederland/Rechtspraak > AR Updates > false > Rechtbanken", pinnedCustomFilters.ElementAt(1).FilterPath.ElementAt(2));
            Assert.IsNotNull(pinnedCustomFilters.ElementAt(1).SearchQuery);
            Assert.AreEqual(4, pinnedCustomFilters.ElementAt(1).SearchQuery.Count);
            Assert.AreEqual("recht auto (With options)", pinnedCustomFilters.ElementAt(1).SearchQuery.ElementAt(0));
            Assert.AreEqual("recht auto", pinnedCustomFilters.ElementAt(1).SearchQuery.ElementAt(1));
            Assert.AreEqual(true, pinnedCustomFilters.ElementAt(0).IsPinned);
            Assert.AreEqual(true, pinnedCustomFilters.ElementAt(0).IsPreSelectionProfileShared);
            Assert.IsNotNull(actual.UnpinnedCustomFilters);
            var unpinnedCustomFilters = actual.UnpinnedCustomFilters;
            Assert.AreEqual(1, unpinnedCustomFilters.Count);
            Assert.IsNotNull(unpinnedCustomFilters.ElementAt(0).FilterPath);
            Assert.AreEqual(1, unpinnedCustomFilters.ElementAt(0).FilterPath.Count);
            Assert.AreEqual("Rechtspraak.nl, www.domjur.nl, Recht.nl, Europese Unie, EU Curia, wetten.nl, Boek9.nl, Boek7-10.nl", unpinnedCustomFilters.ElementAt(0).FilterPath.ElementAt(0));
            Assert.AreEqual(false, unpinnedCustomFilters.ElementAt(0).IsPinned);
            Assert.AreEqual(true, pinnedCustomFilters.ElementAt(0).IsPreSelectionProfileShared);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);

        }

        /// <summary>
        /// Scenario: Test method for get customfilters for homepage with shared by department.
        /// Expectation: Return homepage custom filter data.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetCustomFiltersForHomepageWithSharedDataTest()
        {
            //Arrange 
            var awarenessIds = new List<int> { 1023, 1024 };
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockHomepageAwarenessRepository.Setup(x => x.RemoveUnusedUnpinnedAwarenessItems(It.IsAny<int>())).Returns(awarenessIds).Verifiable();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFiltersForHomepage(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageCustomFilters);
            _mockSharePreSelectionProfilesRepository.Setup(x => x.IsSharedUserExist(It.IsAny<long>())).Returns(false);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetDepartments(It.IsAny<long>(), It.IsAny<int>())).Returns((DataSet)null);
            _mockAwarenessWidgetManager.SetupSequence(x => x.GetFilters(It.IsAny<string>(), It.IsAny<int>())).Returns(new List<string> { "Nederland/Rechtspraak > Cassatie", "Centrale Nederlandse rechtscolleges > Hoge Raad, Centrale Nederlandse rechtscolleges > Raad van State" }).Returns(new List<string> { "Commentaar Ondernemingsrecht - Algemeen", "FG > Pieterse, L.J.A.", "Nederland/Rechtspraak > AR Updates > false > Rechtbanken" }).Returns(new List<string>()).Returns(new List<string> { "Rechtspraak.nl, www.domjur.nl, Recht.nl, Europese Unie, EU Curia, wetten.nl, Boek9.nl, Boek7-10.nl" });
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.GetCustomFiltersForHomepage(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.PinnedCustomFilters);
            var pinnedCustomFilters = actual.PinnedCustomFilters;
            Assert.AreEqual(3, pinnedCustomFilters.Count);
            Assert.AreEqual(2, pinnedCustomFilters.ElementAt(0).FilterPath.Count);
            Assert.AreEqual("Nederland/Rechtspraak > Cassatie", pinnedCustomFilters.ElementAt(0).FilterPath.ElementAt(0));
            Assert.AreEqual("Centrale Nederlandse rechtscolleges > Hoge Raad, Centrale Nederlandse rechtscolleges > Raad van State", pinnedCustomFilters.ElementAt(0).FilterPath.ElementAt(1));
            Assert.AreEqual(true, pinnedCustomFilters.ElementAt(0).IsPinned);
            Assert.AreEqual(false, pinnedCustomFilters.ElementAt(0).IsPreSelectionProfileShared);
            Assert.AreEqual(3, pinnedCustomFilters.ElementAt(1).FilterPath.Count);
            Assert.AreEqual("Commentaar Ondernemingsrecht - Algemeen", pinnedCustomFilters.ElementAt(1).FilterPath.ElementAt(0));
            Assert.AreEqual("FG > Pieterse, L.J.A.", pinnedCustomFilters.ElementAt(1).FilterPath.ElementAt(1));
            Assert.AreEqual("Nederland/Rechtspraak > AR Updates > false > Rechtbanken", pinnedCustomFilters.ElementAt(1).FilterPath.ElementAt(2));
            Assert.AreEqual(true, pinnedCustomFilters.ElementAt(0).IsPinned);
            Assert.AreEqual(false, pinnedCustomFilters.ElementAt(0).IsPreSelectionProfileShared);
            var unpinnedCustomFilters = actual.UnpinnedCustomFilters;
            Assert.AreEqual(1, unpinnedCustomFilters.Count);
            Assert.AreEqual(1, unpinnedCustomFilters.ElementAt(0).FilterPath.Count);
            Assert.AreEqual("Rechtspraak.nl, www.domjur.nl, Recht.nl, Europese Unie, EU Curia, wetten.nl, Boek9.nl, Boek7-10.nl", unpinnedCustomFilters.ElementAt(0).FilterPath.ElementAt(0));
            Assert.AreEqual(false, unpinnedCustomFilters.ElementAt(0).IsPinned);
            Assert.AreEqual(false, pinnedCustomFilters.ElementAt(0).IsPreSelectionProfileShared);
            Assert.AreEqual(2, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.PhpAutomaticUnpinnedItemRemoved, expectedApplicationUsageLog.ElementAt(0).EventId);
            Assert.AreEqual("<phpdetails><itemtype>CustomFilter</itemtype><itemid>1023</itemid></phpdetails>", expectedApplicationUsageLog.ElementAt(0).ChangesMade);
            Assert.AreEqual(EventType.PhpAutomaticUnpinnedItemRemoved, expectedApplicationUsageLog.ElementAt(1).EventId);
            Assert.AreEqual("<phpdetails><itemtype>CustomFilter</itemtype><itemid>1024</itemid></phpdetails>", expectedApplicationUsageLog.ElementAt(1).ChangesMade);
            _mockHomepageAwarenessRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for get customfilters for homepage with invalid userid.
        /// Expectation: The result should return null.
        /// </summary>
        [TestMethod]
        public void GetCustomFiltersForHomepageWithInvalidUserIdTest()
        {
            //Act
            var actual = _target.GetCustomFiltersForHomepage(0, 1);

            //Assert
            Assert.IsNull(actual);
            _mockSubSiteInformation.Verify(x => x.GetSiteByCode(It.IsAny<string>()), Times.Never);
            _mockPreSelectionProfilesRepository.Verify(x => x.GetCustomFiltersForHomepage(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            _mockSharePreSelectionProfilesRepository.Verify(x => x.IsSharedUserExist(It.IsAny<long>()), Times.Never);
            _mockSharePreSelectionProfileDepartmentRepository.Verify(x => x.GetDepartments(It.IsAny<long>(), It.IsAny<int>()), Times.Never);
            _mockUserPreferencesRepository.Verify(x => x.GetShowSuggestionPreference(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for get customfilters for homepage with no custom filter data.
        /// Expectation: The result should return null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetCustomFiltersForHomepageWithNoCustomFilterDataTest()
        {
            //Arrange
            var awarenessIds = new List<int> { 1023, 1024 };
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockHomepageAwarenessRepository.Setup(x => x.RemoveUnusedUnpinnedAwarenessItems(It.IsAny<int>())).Returns(awarenessIds).Verifiable();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFiltersForHomepage(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns((DataSet)null);

            //Act
            var actual = _target.GetCustomFiltersForHomepage(1, 1);

            //Assert
            Assert.IsNull(actual);
            _mockSharePreSelectionProfilesRepository.Verify(x => x.IsSharedUserExist(It.IsAny<long>()), Times.Never);
            _mockSharePreSelectionProfileDepartmentRepository.Verify(x => x.GetDepartments(It.IsAny<long>(), It.IsAny<int>()), Times.Never);
            _mockUserPreferencesRepository.Verify(x => x.GetShowSuggestionPreference(It.IsAny<int>()), Times.Never);
            Assert.AreEqual(2, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.PhpAutomaticUnpinnedItemRemoved, expectedApplicationUsageLog.ElementAt(0).EventId);
            Assert.AreEqual("<phpdetails><itemtype>CustomFilter</itemtype><itemid>1023</itemid></phpdetails>", expectedApplicationUsageLog.ElementAt(0).ChangesMade);
            Assert.AreEqual(EventType.PhpAutomaticUnpinnedItemRemoved, expectedApplicationUsageLog.ElementAt(1).EventId);
            Assert.AreEqual("<phpdetails><itemtype>CustomFilter</itemtype><itemid>1024</itemid></phpdetails>", expectedApplicationUsageLog.ElementAt(1).ChangesMade);
            _mockHomepageAwarenessRepository.Verify();
        }

        /// <summary>
        /// Scenario: User can changed the pinned status of custom filter on personal home page.
        /// Expectation: Status of custom filter should not be null.
        /// </summary>
        [TestMethod]
        public void ChangePinnedCustomFilterStatusOfPersonalHomepageTest()
        {
            //Arrange 
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockHomepageAwarenessRepository.Setup(x => x.GetPinnedCustomFilterCountForUser(It.IsAny<int>())).Returns(2);
            _mockHomepageAwarenessRepository.Setup(x => x.GetUnpinnedAwarenessItemCountForUser(It.IsAny<int>(), It.IsAny<string>())).Returns(2);
            _mockHomepageAwarenessRepository.Setup(x => x.ChangePinnedAwarenessStatusOfPersonalHomepage(It.IsAny<HomepageAwareness>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.ChangePinnedCustomFilterStatusOfPersonalHomepage(PinnedCustomFilterFromHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: User can changed the pinned status of custom filter on personal home page.
        /// Expectation: Status of custom filter should not be null.
        /// </summary>
        [TestMethod]
        public void ChangeUnpinnedCustomFilterStatusOfPersonalHomepageTest()
        {
            //Arrange 
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockHomepageAwarenessRepository.Setup(x => x.GetPinnedCustomFilterCountForUser(It.IsAny<int>())).Returns(2);
            _mockHomepageAwarenessRepository.Setup(x => x.GetUnpinnedAwarenessItemCountForUser(It.IsAny<int>(), It.IsAny<string>())).Returns(2);
            _mockHomepageAwarenessRepository.Setup(x => x.ChangePinnedAwarenessStatusOfPersonalHomepage(It.IsAny<HomepageAwareness>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            //Act
            var actual = _target.ChangePinnedCustomFilterStatusOfPersonalHomepage(UnpinnedCustomFilterFromHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: User can changed the pinned status of custom filter on personal home page.
        /// Expectation: Status of custom filter should not be null.
        /// </summary>
        [TestMethod]
        public void ChangeUnpinnedMaximumLimitReachedCustomFilterStatusOfPersonalHomepageTest()
        {
            //Arrange 
            _mockHomepageAwarenessRepository.Setup(x => x.GetPinnedCustomFilterCountForUser(It.IsAny<int>())).Returns(ConfigurationParameter.MaxPinnedAwarenessOnHomepage + 1).Verifiable();

            //Act
            var actual = _target.ChangePinnedCustomFilterStatusOfPersonalHomepage(UnpinnedCustomFilterFromHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
            _mockHomepageAwarenessRepository.Verify();
        }

        /// <summary>
        /// Scenario: User can changed the pinned status of custom filter on personal home page when request is null.
        /// Expectation: Status of custom filter should not be null and should be no access.
        /// </summary>
        [TestMethod]
        public void ChangePinnedCustomFilterStatusOfPersonalHomepageForNullTest()
        {
            //Act
            var actual = _target.ChangePinnedCustomFilterStatusOfPersonalHomepage(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: User can changed the pinned status of custom filter on personal home page.
        /// Expectation: Status of custom filter should not be null and not authorize access of alert.
        /// </summary>
        [TestMethod]
        public void NoAccessCustomFilterStatusOfPersonalHomepageTest()
        {
            //Arrange 
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockHomepageAwarenessRepository.Setup(x => x.GetPinnedCustomFilterCountForUser(It.IsAny<int>())).Returns(2);
            _mockHomepageAwarenessRepository.Setup(x => x.GetUnpinnedAwarenessItemCountForUser(It.IsAny<int>(), It.IsAny<string>())).Returns(2);
            _mockHomepageAwarenessRepository.Setup(x => x.ChangePinnedAwarenessStatusOfPersonalHomepage(It.IsAny<HomepageAwareness>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.ChangePinnedCustomFilterStatusOfPersonalHomepage(UnpinnedCustomFilterFromHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: User can changed the pinned status of custom filter on personal home page.
        /// Expectation: Status of custom filter should not be null and no authorize access of custom filter.
        /// </summary>
        [TestMethod]
        public void NoAccessAuthorizeCustomFilterOfPersonalHomepageTest()
        {
            //Arrange 
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(false);
            _mockHomepageAwarenessRepository.Setup(x => x.GetPinnedCustomFilterCountForUser(It.IsAny<int>())).Returns(2);
            _mockHomepageAwarenessRepository.Setup(x => x.GetUnpinnedAwarenessItemCountForUser(It.IsAny<int>(), It.IsAny<string>())).Returns(2);
            _mockHomepageAwarenessRepository.Setup(x => x.ChangePinnedAwarenessStatusOfPersonalHomepage(It.IsAny<HomepageAwareness>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.ChangePinnedCustomFilterStatusOfPersonalHomepage(PinnedCustomFilterFromHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for Is add nultipale customfilters on homepage when request customer filter not valid.
        /// Expectation: The result should be no access status.
        /// </summary>
        [TestMethod]
        public void IsAddCustomFiltersOnHomepageNoAccessTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.NoAccess;
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeMultipleCustomFilters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int[]>())).Returns(false);

            //Act
            var actual = _target.CheckCustomFiltersAddOnHomepage(IsAddCustomFilterOnHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
            _mockPreSelectionProfilesRepository.Verify(x => x.GetMultipleCustomFilters(It.IsAny<int[]>()), Times.Never);
            _mockSubSiteInformation.Verify(x => x.GetSiteByCode(It.IsAny<string>()), Times.Never);
            _mockHomepageAwarenessRepository.Verify(x => x.GetPinnedCustomFilterCountForUser(It.IsAny<int>()), Times.Never);
            _mockPreSelectionProfilesRepository.Verify(x => x.GetCustomFiltersForHomepage(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for Is add customfilters on homepage when already maximum customfilters added.
        /// Expectation: The result should be maximun awareness limit reached status.
        /// </summary>
        [TestMethod]
        public void IsAddCustomFiltersOnHomepageMaxAwarenessLimitReachedTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.MaxLimitReached;
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeMultipleCustomFilters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int[]>())).Returns(true);
            _mockHomepageAwarenessRepository.Setup(x => x.GetPinnedCustomFilterCountForUser(It.IsAny<int>())).Returns(ConfigurationParameter.MaxPinnedCustomFiltersOnHomepage);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetMultipleCustomFilters(It.IsAny<int[]>())).Returns(CustomFiltersOnHomepageData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFiltersForHomepage(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns<DataSet>(null);

            //Act
            var actual = _target.CheckCustomFiltersAddOnHomepage(IsAddCustomFilterOnHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method Is add customfilters on homepage when already added customfilters add.
        /// Expectation: The result should be already exist status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void IsAddCustomFiltersOnHomepageAlreadyExistTest()
        {
            //Arrange 
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeMultipleCustomFilters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int[]>())).Returns(true);
            _mockHomepageAwarenessRepository.Setup(x => x.GetPinnedCustomFilterCountForUser(It.IsAny<int>())).Returns(ConfigurationParameter.MaxPinnedCustomFiltersOnHomepage - 3);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetMultipleCustomFilters(It.IsAny<int[]>())).Returns(CustomFiltersOnHomepageData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFiltersForHomepage(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageCustomFilters);

            //Act
            var actual = _target.CheckCustomFiltersAddOnHomepage(IsAddCustomFilterOnHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.IsAddCustomFilterOnHomepages.Count);
        }

        /// <summary>
        /// Scenario: Test method Is add customfilters on homepage when all valid data.
        /// Expectation: The result should be confirm status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void IsAddCustomFiltersOnHomepageSuccessTest()
        {
            //Arrange 
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeMultipleCustomFilters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int[]>())).Returns(true);
            _mockHomepageAwarenessRepository.Setup(x => x.GetPinnedCustomFilterCountForUser(It.IsAny<int>())).Returns(ConfigurationParameter.MaxPinnedCustomFiltersOnHomepage - 3);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetMultipleCustomFilters(It.IsAny<int[]>())).Returns(CustomFiltersOnHomepageData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFiltersForHomepage(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns<DataSet>(null);

            //Act
            var actual = _target.CheckCustomFiltersAddOnHomepage(IsAddCustomFilterOnHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.IsAddCustomFilterOnHomepages.Count);
            Assert.AreEqual(ResponseStatus.Confirm, actual.IsAddCustomFilterOnHomepages.ElementAt(0).Status);
            Assert.AreEqual(ResponseStatus.Confirm, actual.IsAddCustomFilterOnHomepages.ElementAt(1).Status);
            Assert.AreEqual(ResponseStatus.Confirm, actual.IsAddCustomFilterOnHomepages.ElementAt(2).Status);
        }

        /// <summary>
        /// Scenario: When user click on the custom filter and passes zero as custom filter id
        /// Expectation: Custom filter should not be unpinned and AddUnpinnedAwareness should not be called
        /// </summary>
        [TestMethod]
        public void AddUnpinnedCustomFilterOnHomepageZeroCustomFilterIdTest()
        {
            //Act
            _target.AddUnpinnedCustomFilterOnHomepage(10, 0);

            //Assert
            _mockAwarenessWidgetManager.Verify(x => x.AddUnpinnedAwarenessOnHomepage(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user click on the custom filter and passes zero as user id
        /// Expectation: Custom filter should not be unpinned and AddUnpinnedAwareness should not be called
        /// </summary>
        [TestMethod]
        public void AddUnpinnedCustomFilterOnHomepageZeroUserIdTest()
        {
            //Act
            _target.AddUnpinnedCustomFilterOnHomepage(0, 10);

            //Assert
            _mockAwarenessWidgetManager.Verify(x => x.AddUnpinnedAwarenessOnHomepage(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user click on the custom filter 
        /// Expectation: Custom filter should be unpinned and AddUnpinnedAwareness should be called
        /// </summary>
        [TestMethod]
        public void AddUnpinnedCustomFilterOnHomepageSuccessTest()
        {
            //Arrange 
            _mockAwarenessWidgetManager.Setup(x => x.AddUnpinnedAwarenessOnHomepage(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Verifiable();

            //Act
            _target.AddUnpinnedCustomFilterOnHomepage(10, 10);

            //Assert
            _mockAwarenessWidgetManager.Verify(x => x.AddUnpinnedAwarenessOnHomepage(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user want to remove pinned custom filter from homepage but passes null as argument.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void RemoveCustomFilterFromHomepageNullTest()
        {
            //Act
            var actual = _target.RemoveCustomFilterFromHomepage(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user want to remove pinned custom filter from homepage.
        /// Expectation: Response should not be null and returns success as response.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void RemoveCustomFilterFromHomepageTest()
        {
            //Arrange
            var removeCustomFilterFromHomepageRequest = new RemoveCustomFilterFromHomepageRequest
            {
                UserId = 114754,
                Id = 457
            };
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(AppUser);
            _mockHomepageAwarenessRepository.Setup(x => x.GetPinnedHomepageItemId(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(1);
            _mockHomepageAwarenessRepository.Setup(x => x.ChangePinnedAwarenessStatusOfPersonalHomepage(It.IsAny<HomepageAwareness>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);

            //Act
            var actual = _target.RemoveCustomFilterFromHomepage(removeCustomFilterFromHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(1, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.PhpRemoveItem, expectedApplicationUsageLog.ElementAt(0).EventId);
            Assert.AreEqual("<phpdetails><itemtype>CustomFilter</itemtype><itemid>457</itemid></phpdetails>", expectedApplicationUsageLog.ElementAt(0).ChangesMade);
        }

        /// <summary>
        /// Scenario: When user want to remove pinned custom filter from homepage but custom filter not found on homepage.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void RemoveCustomFilterFromHomepageNotFoundTest()
        {
            //Arrange
            var removeCustomFilterFromHomepageRequest = new RemoveCustomFilterFromHomepageRequest
            {
                UserId = 114754,
                Id = 457
            };
            _mockHomepageAwarenessRepository.Setup(x => x.GetPinnedHomepageItemId(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(0);

            //Act
            var actual = _target.RemoveCustomFilterFromHomepage(removeCustomFilterFromHomepageRequest);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the custom filters.
        /// </summary>
        /// <value>
        /// The custom filters.
        /// </value>
        private static DataSet CustomFilters
        {
            get
            {
                var customFilterData = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var customFilters = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                customFilters.Columns.Add("ID", typeof(int));
                customFilters.Columns.Add("Name", typeof(string));
                customFilters.Columns.Add("TextFilterData", typeof(string));
                customFilters.Columns.Add("ProfileData", typeof(string));

                var dataRow = customFilters.NewRow();
                dataRow["ID"] = 1;
                dataRow["Name"] = "CustomFilter1";
                dataRow["ProfileData"] = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]";
                customFilters.Rows.Add(dataRow);

                dataRow = customFilters.NewRow();
                dataRow["ID"] = 2;
                dataRow["Name"] = "CustomFilter2";
                dataRow["TextFilterData"] = "{\"1\":{\"SearchText\":\"recht auto\",\"NotText\":\"india\",\"ThesaurusOption\":\"MET_THESAURUS\",\"IsExtendedSearch\":false},\"2\":{\"SearchText\":\"recht* auto\",\"NotText\":null,\"ThesaurusOption\":\"BOOLEAN_WILDCARD\",\"IsExtendedSearch\":true}}";
                dataRow["ProfileData"] = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]";
                customFilters.Rows.Add(dataRow);

                dataRow = customFilters.NewRow();
                dataRow["ID"] = 3;
                dataRow["Name"] = "CustomFilter3";
                dataRow["ProfileData"] = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]";
                customFilters.Rows.Add(dataRow);

                dataRow = customFilters.NewRow();
                dataRow["ID"] = 4;
                dataRow["Name"] = "CustomFilter4";
                dataRow["ProfileData"] = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]";
                customFilters.Rows.Add(dataRow);

                customFilterData.Tables.Add(customFilters);
                return customFilterData;
            }
        }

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
        /// Gets the add custom filter on homepage request.
        /// </summary>
        /// <value>
        /// The add custom filter on homepage request.
        /// </value>
        private static AddCustomFilterOnHomepageRequest AddCustomFilterOnHomepageRequest => new AddCustomFilterOnHomepageRequest
        {
            CustomFilterIds = new[] { 1 },
            UserId = 1,
            CompanyId = 1,
            Department = "CS",
            FunctionArea = "CS"
        };

        /// <summary>
        /// Gets the add custom filter on homepage request.
        /// </summary>
        /// <value>
        /// The add custom filter on homepage request.
        /// </value>
        private static AddCustomFilterOnHomepageRequest IsAddCustomFilterOnHomepageRequest => new AddCustomFilterOnHomepageRequest
        {
            CustomFilterIds = new[] { 1, 2, 3 },
            UserId = 1,
            CompanyId = 1,
            Department = "CS",
            FunctionArea = "CS"
        };

        /// <summary>
        /// Gets the homepage custom filters.
        /// </summary>
        /// <value>
        /// The homepage custom filters.
        /// </value>
        private static DataSet HomepageCustomFilters
        {
            get
            {
                var customFilterData = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var customFilters = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                customFilters.Columns.Add("HomepageAwarenessId", typeof(int));
                customFilters.Columns.Add("AwarenessId", typeof(int));
                customFilters.Columns.Add("Name", typeof(string));
                customFilters.Columns.Add("SearchQuery", typeof(string));
                customFilters.Columns.Add("FilterPath", typeof(string));
                customFilters.Columns.Add("SharingType", typeof(int));
                customFilters.Columns.Add("UserId", typeof(int));
                customFilters.Columns.Add("IsPinned", typeof(bool));
                customFilters.Columns.Add("IsDeleted", typeof(bool));
                customFilters.Columns.Add("ModifiedDate", typeof(DateTime));
                customFilters.Columns.Add("Remarks", typeof(string));


                var dataRow = customFilters.NewRow();
                dataRow["HomepageAwarenessId"] = 1;
                dataRow["AwarenessId"] = 1;
                dataRow["Name"] = "CustomFilter1";
                dataRow["FilterPath"] = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]";
                dataRow["SharingType"] = 2502;
                dataRow["UserId"] = 1;
                dataRow["IsPinned"] = true;
                dataRow["IsDeleted"] = false;
                dataRow["ModifiedDate"] = DateTime.Now;
                dataRow["Remarks"] = "Abc";
                customFilters.Rows.Add(dataRow);

                dataRow = customFilters.NewRow();
                dataRow["HomepageAwarenessId"] = 2;
                dataRow["AwarenessId"] = 2;
                dataRow["Name"] = "CustomFilter2";
                dataRow["SearchQuery"] = "{\"1\":{\"SearchText\":\"recht auto\",\"NotText\":\"india\",\"ThesaurusOption\":\"MET_THESAURUS\",\"IsExtendedSearch\":false},\"2\":{\"SearchText\":\"recht* auto\",\"NotText\":null,\"ThesaurusOption\":\"BOOLEAN_WILDCARD\",\"IsExtendedSearch\":true}}";
                dataRow["FilterPath"] = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]";
                dataRow["SharingType"] = 2502;
                dataRow["UserId"] = 1;
                dataRow["IsPinned"] = true;
                dataRow["IsDeleted"] = false;
                dataRow["ModifiedDate"] = DateTime.Now;
                dataRow["Remarks"] = "Abc";
                customFilters.Rows.Add(dataRow);

                dataRow = customFilters.NewRow();
                dataRow["HomepageAwarenessId"] = 3;
                dataRow["AwarenessId"] = 3;
                dataRow["Name"] = "CustomFilter3";
                dataRow["FilterPath"] = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]";
                dataRow["SharingType"] = 2504;
                dataRow["UserId"] = 1;
                dataRow["IsPinned"] = true;
                dataRow["IsDeleted"] = false;
                dataRow["ModifiedDate"] = DateTime.Now;
                dataRow["Remarks"] = "xyz";
                customFilters.Rows.Add(dataRow);

                dataRow = customFilters.NewRow();
                dataRow["HomepageAwarenessId"] = 4;
                dataRow["AwarenessId"] = 4;
                dataRow["Name"] = "CustomFilter4";
                dataRow["FilterPath"] = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]";
                dataRow["SharingType"] = 2502;
                dataRow["UserId"] = 1;
                dataRow["IsPinned"] = false;
                dataRow["IsDeleted"] = false;
                dataRow["ModifiedDate"] = DateTime.Now;
                customFilters.Rows.Add(dataRow);

                customFilterData.Tables.Add(customFilters);
                return customFilterData;
            }
        }

        /// <summary>
        /// Gets the departements.
        /// </summary>
        /// <value>
        /// The departements.
        /// </value>
        private static DataSet Departements
        {
            get
            {
                var departmentData = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var department = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                department.Columns.Add("DepartmentName", typeof(string));

                var dataRow = department.NewRow();
                dataRow["DepartmentName"] = "CS";
                department.Rows.Add(dataRow);

                departmentData.Tables.Add(department);
                return departmentData;
            }
        }

        /// <summary>
        /// Gets the pinned custom filter from homepage request.
        /// </summary>
        /// <value>
        /// The pinned custom filter from homepage request.
        /// </value>
        private static PinnedUnpinnedAwarenessFromHomepageRequest PinnedCustomFilterFromHomepageRequest => new PinnedUnpinnedAwarenessFromHomepageRequest
        {
            AwarenessId = 1,
            IsPinned = true,
            CompanyId = 1,
            Department = "New",
            FunctionArea = "aa",
            HomepageAwarenessId = 1,
            UserId = 1
        };

        /// <summary>
        /// Gets the unpinned custom filter from homepage request.
        /// </summary>
        /// <value>
        /// The unpinned custom filter from homepage request.
        /// </value>
        private static PinnedUnpinnedAwarenessFromHomepageRequest UnpinnedCustomFilterFromHomepageRequest
        {
            get
            {
                return new PinnedUnpinnedAwarenessFromHomepageRequest
                {
                    AwarenessId = 1,
                    IsPinned = false,
                    CompanyId = 1,
                    Department = "New",
                    FunctionArea = "aa",
                    HomepageAwarenessId = 1,
                    UserId = 1
                };
            }
        }


        /// <summary>
        /// Gets the custom filters data.
        /// </summary>
        /// <value>
        /// The custom filters data.
        /// </value>
        private static IList<PreSelectionProfileDTO> CustomFiltersOnHomepageData
        {
            get
            {
                var sharingInformations = new List<PreSelectionProfileDTO>
                {
                    new PreSelectionProfileDTO()
                    {
                        ID = 1,
                        Name = "abc"
                    },
                    new PreSelectionProfileDTO()
                    {
                        ID = 2,
                        Name = "pqr"
                    },
                    new PreSelectionProfileDTO()
                    {
                        ID = 3,
                        Name = "xyz"
                    }
                };
                return sharingInformations;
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

        #endregion
    }
}