using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Dossier;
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
    /// Dossier widget manager test class
    /// </summary>
    [TestClass]
    public class DossierWidgetManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierWidgetManager _target;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The _mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The _mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The _mock log
        /// </summary>
        private Mock<ILogger> _mockLog;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock homepage dossier repository
        /// </summary>
        private Mock<IHomepageDossierRepository> _mockHomepageDossierRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The dossier widget unit of work
        /// </summary>
        private IDossierWidgetUnitOfWork _dossierWidgetUnitOfWork;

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
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierRepository.SetupAllProperties();
            _mockDossierAuthorization = new Mock<IDossierAuthorization>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockLog = new Mock<ILogger>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockHomepageDossierRepository = new Mock<IHomepageDossierRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _dossierWidgetUnitOfWork = new DossierWidgetUnitOfWork(_mockDossierRepository.Object, _mockCompanyRepository.Object, _mockHomepageDossierRepository.Object, _mockUserPreferencesRepository.Object, _mockAppUserRepository.Object);
            _target = new DossierWidgetManager(SubSiteCode.LegalIntelligence, _dossierWidgetUnitOfWork, _mockDossierAuthorization.Object, _mockSubSiteInformation.Object, _mockLog.Object)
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
        /// Scenario: User clicks on add button for dossier in personal home page.
        /// Expectation: The result should return succss as status.
        /// </summary>
        [TestMethod]
        public void CheckMaxLimitStatusToAddDossierOnHomepageTest()
        {
            //Arrange 
            const int expectedSourceCount = 9;
            _mockHomepageDossierRepository.Setup(x => x.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(expectedSourceCount);
            const int userId = 11741;
            const string expectedStatus = ResponseStatus.Success;

            //Act
            var actual = _target.CheckMaxLimitStatusToAddDossierOnHomepage(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: User can changed the pinned status of dossier on personal home page.
        /// Expectation: Status of dossier should not be null.
        /// </summary>
        [TestMethod]
        public void ChangePinnedDossierStatusOfPersonalHomepageTest()
        {
            //Arrange 
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockHomepageDossierRepository.Setup(x => x.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(2);
            _mockHomepageDossierRepository.Setup(x => x.GetAddedUnpinnedDossierOnHomepageCount(It.IsAny<int>())).Returns(2);
            _mockHomepageDossierRepository.Setup(x => x.ChangePinnedDossierStatusOfPersonalHomepage(It.IsAny<HomepageDossier>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.ChangePinnedDossierStatusOfPersonalHomepage(PinnedDossierFromHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: User can changed the pinned status of dossier on personal home page.
        /// Expectation: Status of dossier should not be null.
        /// </summary>
        [TestMethod]
        public void ChangeUnpinnedDossierStatusOfPersonalHomepageTest()
        {
            //Arrange 
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockHomepageDossierRepository.Setup(x => x.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(2);
            _mockHomepageDossierRepository.Setup(x => x.GetAddedUnpinnedDossierOnHomepageCount(It.IsAny<int>())).Returns(2);
            _mockHomepageDossierRepository.Setup(x => x.ChangePinnedDossierStatusOfPersonalHomepage(It.IsAny<HomepageDossier>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.ChangePinnedDossierStatusOfPersonalHomepage(UnpinnedDossierFromHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: User can changed the pinned status of dossier on personal home page.
        /// Expectation: Status of dossier should not be null.
        /// </summary>
        [TestMethod]
        public void ChangeUnpinnedMaximumLimitReachedDossierStatusOfPersonalHomepageTest()
        {
            //Arrange 
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockHomepageDossierRepository.Setup(x => x.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(ConfigurationParameter.MaxPinnedDossiersOnHomepage);
            _mockHomepageDossierRepository.Setup(x => x.GetAddedUnpinnedDossierOnHomepageCount(It.IsAny<int>())).Returns(2);
            _mockHomepageDossierRepository.Setup(x => x.ChangePinnedDossierStatusOfPersonalHomepage(It.IsAny<HomepageDossier>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.ChangePinnedDossierStatusOfPersonalHomepage(UnpinnedDossierFromHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: User can changed the pinned status of dossier on personal home page.
        /// Expectation: Status of awareness should not be null and not authorize access of alert.
        /// </summary>
        [TestMethod]
        public void NoAccessDossierStatusOfPersonalHomepageTest()
        {
            //Arrange 
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);
            _mockHomepageDossierRepository.Setup(x => x.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(2);
            _mockHomepageDossierRepository.Setup(x => x.GetAddedUnpinnedDossierOnHomepageCount(It.IsAny<int>())).Returns(2);
            _mockHomepageDossierRepository.Setup(x => x.ChangePinnedDossierStatusOfPersonalHomepage(It.IsAny<HomepageDossier>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.ChangePinnedDossierStatusOfPersonalHomepage(UnpinnedDossierFromHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test add unpinned dossier.
        /// Expectation: Selected data should added in homepage dossier table.
        /// </summary>
        [TestMethod]
        public void AddUnpinnedDossierTest()
        {
            //Arrange 
            var homepageDossier = new HomepageDossier { UserId = 11741, DossierId = 458, SubDossierDocId = 476 };
            _mockHomepageDossierRepository.Setup(x => x.IsUnpinnedDossierDeleted(It.IsAny<HomepageDossier>())).Returns(false).Verifiable();
            _mockHomepageDossierRepository.Setup(x => x.AddDossierOnHomepage(It.IsAny<HomepageDossier>())).Verifiable();
            _mockHomepageDossierRepository.Setup(x => x.GetAddedUnpinnedDossierOnHomepageCount(It.IsAny<int>())).Returns(ConfigurationParameter.MaxUnpinnedDossiersOnHomepage - 1).Verifiable();
            _mockHomepageDossierRepository.Setup(x => x.IsDossierExistOnHomepage(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<int>())).Returns(false).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetCompanyIdByUserId(It.IsAny<int>())).Returns(1).Verifiable();
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            _target.AddUnpinnedDossier(homepageDossier);

            //Assert
            _mockHomepageDossierRepository.Verify();
            _mockAppUserRepository.Verify(x => x.GetCompanyIdByUserId(It.IsAny<int>()), Times.Once());
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test update unpinned dossier when maximum unpinned dossier added
        /// Expectation: Selected data should update in homepage dossier table.
        /// </summary>
        [TestMethod]
        public void UpdateUnpinnedDossierWhenMaximumUnpinnedDossierAddedTest()
        {
            //Arrange 
            var homepageDossier = new HomepageDossier { UserId = 11741, DossierId = 458, SubDossierDocId = 476 };
            _mockHomepageDossierRepository.Setup(x => x.IsUnpinnedDossierDeleted(It.IsAny<HomepageDossier>())).Returns(false).Verifiable();
            _mockHomepageDossierRepository.Setup(x => x.UpdateUnpinnedItem(It.IsAny<HomepageDossier>())).Verifiable();
            _mockHomepageDossierRepository.Setup(x => x.GetAddedUnpinnedDossierOnHomepageCount(It.IsAny<int>())).Returns(5).Verifiable();
            _mockHomepageDossierRepository.Setup(x => x.IsDossierExistOnHomepage(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<int>())).Returns(false).Verifiable();

            //Act
            _target.AddUnpinnedDossier(homepageDossier);

            //Assert
            _mockHomepageDossierRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test update the last search date
        /// Expectation: Selected data should update in homepage dossier table.
        /// </summary>
        [TestMethod]
        public void UpdateDossierLastSearchDateTest()
        {
            //Arrange 
            var homepageDossier = new HomepageDossier { UserId = 11741, DossierId = 458, SubDossierDocId = 476,LastSearchDate = DateTime.Now};

            //Act
            _target.UpdateDossierLastSearchDate(homepageDossier);

            //Assert
            _mockHomepageDossierRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test add unpinned dossier when dossier already exist
        /// Expectation: Selected dossier date should updated in homepage dossier table.
        /// </summary>
        [TestMethod]
        public void AddUnpinnedDossierWhenDossierAlreadyExistTest()
        {
            //Arrange 
            var homepageDossier = new HomepageDossier { UserId = 11741, DossierId = 458, SubDossierDocId = 476 };
            _mockHomepageDossierRepository.Setup(x => x.IsUnpinnedDossierDeleted(It.IsAny<HomepageDossier>())).Returns(false).Verifiable();
            _mockHomepageDossierRepository.Setup(x => x.UpdateDossierOnHomepage(It.IsAny<HomepageDossier>())).Verifiable();
            _mockHomepageDossierRepository.Setup(x => x.IsDossierExistOnHomepage(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<int>())).Returns(true).Verifiable();

            //Act
            _target.AddUnpinnedDossier(homepageDossier);

            //Assert
            _mockHomepageDossierRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test add unpinned dossier when dossier is deleted true in database.
        /// Expectation: Selected dossier data should not be add/updated in homepage dossier table.
        /// </summary>
        [TestMethod]
        public void AddUnpinnedDossierIsDeletedTest()
        {
            //Arrange 
            var homepageDossier = new HomepageDossier { UserId = 11741, DossierId = 458, SubDossierDocId = 476 };
            _mockHomepageDossierRepository.Setup(x => x.IsUnpinnedDossierDeleted(It.IsAny<HomepageDossier>())).Returns(true).Verifiable();

            //Act
            _target.AddUnpinnedDossier(homepageDossier);

            //Assert
            _mockHomepageDossierRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test remove unused unpinned items.
        /// Expectation: Selected data should be updated in homepage dossier table.
        /// </summary>
        [TestMethod]
        public void RemoveUnusedUnpinnedItemsTest()
        {
            //Arrange 
            var dossierIds = new List<long> { 1023, 1024 };
            const int userId = 234;
            const int companyId = 33;
            _mockHomepageDossierRepository.Setup(x => x.RemoveUnusedUnpinnedDossierItems(It.IsAny<int>())).Returns(dossierIds).Verifiable();
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            _target.RemoveUnusedUnpinnedItems(userId, companyId);

            //Assert
            _mockHomepageDossierRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test remove unused unpinned items.
        /// Expectation: Selected data should be not updated in homepage dossier table and return zero count.
        /// </summary>
        [TestMethod]
        public void RemoveUnusedUnpinnedDossierItemsWhenNoUnusedItemsAvailableTest()
        {
            //Arrange 
            const int userId = 234;
            const int companyId = 33;
            _mockHomepageDossierRepository.Setup(x => x.RemoveUnusedUnpinnedDossierItems(It.IsAny<int>())).Returns(DossierIds).Verifiable();

            //Act
            _target.RemoveUnusedUnpinnedItems(userId, companyId);

            //Assert
            _mockHomepageDossierRepository.Verify();
        }

        /// <summary>
        /// Scenario: Request to get dossier list for home page.
        /// Expectation: Dossier list should be returned for selected user.
        /// </summary>
        [TestMethod]
        public void GetAddToHomepageDossiersTest()
        {
            //Arrange 
            var expectedDossiers = AddToHomepageDossierResponseData;
            const int companyId = 711;
            _mockHomepageDossierRepository.Setup(x => x.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(1);
            _mockDossierRepository.Setup(x => x.GetAddToHomepageDossiers(It.IsAny<int>(), It.IsAny<int>())).Returns(AddToHomepageDossiers);
            const string expectedStatus = ResponseStatus.Success;

            //Act
            var actual = _target.GetAddToHomepageDossiers(111, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Invalid Status");
            Assert.AreEqual(expectedDossiers.Count, actual.AddToHomepageDossierListResponse.Count, "Invalid dossiers count");
            Assert.AreEqual(expectedDossiers[0].DossierDocId, actual.AddToHomepageDossierListResponse.ElementAt(0).DossierDocId, "Invalid DossierDocId");
            Assert.IsNotNull(actual.AddToHomepageDossierListResponse.ElementAt(0).HomepageDossierList, "HomepageDossiers should not be null");

            var expectedFirstLevel = expectedDossiers[0].HomepageDossierList.ElementAt(0);
            var actualFirstLevel = expectedDossiers[0].HomepageDossierList.ElementAt(0);
            Assert.AreEqual(expectedFirstLevel.DossierDocId, actualFirstLevel.DossierDocId, "Invalid first level  DossierDocId");
            Assert.IsNotNull(actualFirstLevel.HomepageDossierList, "first level HomepageDossierList should not be null");
            Assert.AreEqual(expectedFirstLevel.HomepageDossierList.Count, actualFirstLevel.HomepageDossierList.Count, "Invalid first level HomepageDossiers count");

            var expectedSecondLevel = expectedFirstLevel.HomepageDossierList.ElementAt(0);
            var actualSecondLevel = actualFirstLevel.HomepageDossierList.ElementAt(0);
            Assert.AreEqual(expectedSecondLevel.DossierDocId, actualSecondLevel.DossierDocId, "Invalid second  level  DossierDocId");
            Assert.IsNotNull(actualSecondLevel.HomepageDossierList, "second  level HomepageDossierList should not be null");
            Assert.AreEqual(expectedSecondLevel.HomepageDossierList.Count, actualSecondLevel.HomepageDossierList.Count, "Invalid second level HomepageDossierList count");

            var expectedThirdLevel = expectedSecondLevel.HomepageDossierList.ElementAt(0);
            var actualThirdLevel = actualSecondLevel.HomepageDossierList.ElementAt(0);
            Assert.AreEqual(expectedThirdLevel.DossierDocId, actualThirdLevel.DossierDocId, "Invalid third  level  DossierDocId");
            Assert.IsNotNull(actualThirdLevel.HomepageDossierList, "third  level HomepageDossiers should not be null");
            Assert.AreEqual(expectedThirdLevel.HomepageDossierList.Count, actualThirdLevel.HomepageDossierList.Count, "Invalid third level HomepageDossiers count");

            var expectedFourthLevel = expectedThirdLevel.HomepageDossierList.ElementAt(1);
            var actualFourthLevel = actualThirdLevel.HomepageDossierList.ElementAt(1);
            Assert.AreEqual(expectedFourthLevel.DossierDocId, actualFourthLevel.DossierDocId, "Invalid fourth  level  DossierDocId");
            Assert.IsNotNull(actualFourthLevel.HomepageDossierList, "fourth  level HomepageDossiers should not be null");
            Assert.AreEqual(expectedFourthLevel.HomepageDossierList.Count, actualFourthLevel.HomepageDossierList.Count, "Invalid fourth level HomepageDossiers count");

            var expectedFifthLevel = expectedFourthLevel.HomepageDossierList.ElementAt(0);
            var actualFifthLevel = actualFourthLevel.HomepageDossierList.ElementAt(0);
            Assert.AreEqual(expectedFifthLevel.DossierDocId, actualFifthLevel.DossierDocId, "Invalid fifth  level  DossierDocId");
        }

        /// <summary>
        /// Scenario: Request to get dossier list for home page when no dossier is available to add.
        /// Expectation: Dossier list should be empty for selected user.
        /// </summary>
        [TestMethod]
        public void GetAddToHomepageDossiersForNoDossierAvailableTest()
        {
            //Arrange 
            const int companyId = 711;
            _mockHomepageDossierRepository.Setup(x => x.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(1);
            _mockDossierRepository.Setup(x => x.GetAddToHomepageDossiers(It.IsAny<int>(), It.IsAny<int>())).Returns((DataSet)null);

            //Act
            var actual = _target.GetAddToHomepageDossiers(111, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.AddToHomepageDossierListResponse.Count);
        }

        /// <summary>
        /// Scenario: Request to get dossier list to when maximum dossiers already added 
        /// Expectation: Status should be set for maximum dossier limit reached.
        /// </summary>
        [TestMethod]
        public void GetAddToHomepageDossierListWithMaximumAddToDossierLimitReachedTest()
        {
            //Arrange 
            const int companyId = 711;
            _mockHomepageDossierRepository.Setup(x => x.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(ConfigurationParameter.MaxPinnedDossiersOnHomepage);
            const string expectedStatus = ResponseStatus.MaxLimitReached;

            //Act
            var actual = _target.GetAddToHomepageDossiers(111, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Invalid Status");
        }

        /// <summary>
        /// Scenario: Request to add normal type dossier on personal home page.
        /// Expectation: Status should be success.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddDossiersOnHomepageForNormalDossierTypeTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.Success;
            var requestData = new AddDossierOnHomepageRequest { SubDossierDocId = 1, UserId = 5, IsPinned = true, ModifiedDate = DateTime.Now, CompanyId = 1 };
            requestData.DossierItems.Add(1);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockHomepageDossierRepository.Setup(x => x.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(1);
            _mockHomepageDossierRepository.Setup(x => x.AddDossierOnHomepage(It.IsAny<HomepageDossier>())).Verifiable();
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.AddDossierOnHomepage(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            _mockHomepageDossierRepository.Verify();
        }

        /// <summary>
        /// Scenario: Request to add collection type dossier on personal home page.
        /// Expectation: Status should be success.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddDossiersOnHomepageForCollectionDossierTypeTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.Success;
            var requestData = new AddDossierOnHomepageRequest { SubDossierDocId = 1, UserId = 5, IsPinned = true, ModifiedDate = DateTime.Now, CompanyId = 1 };
            requestData.DossierItems.Add(1);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockHomepageDossierRepository.Setup(x => x.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(1);
            _mockHomepageDossierRepository.Setup(x => x.AddDossierOnHomepage(It.IsAny<HomepageDossier>())).Verifiable();
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Collection);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.AddDossierOnHomepage(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            _mockHomepageDossierRepository.Verify();
        }

        /// <summary>
        /// Scenario: Request to add dossier on personal home page.
        /// Expectation: Status should be no access status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddDossiersOnHomepageWithNoAccessStatusTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.NoAccess;
            var requestData = new AddDossierOnHomepageRequest { SubDossierDocId = 1, UserId = 5, IsPinned = true, ModifiedDate = DateTime.Now, CompanyId = 1 };
            requestData.DossierItems.Add(1);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.AddDossierOnHomepage(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            _mockHomepageDossierRepository.Verify(x => x.GetAddedDossierOnHomepageCount(It.IsAny<int>()), Times.Never);
            _mockHomepageDossierRepository.Verify(x => x.AddDossierOnHomepage(It.IsAny<HomepageDossier>()), Times.Never);
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);
            _mockDossierRepository.Verify(x => x.GetDossierType(It.IsAny<long>()), Times.Never);
            _mockSubSiteInformation.Verify(x => x.GetSiteByCode(It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Request to add dossier on personal home page.
        /// Expectation: Status should be maximum dossier limit reached status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddDossiersOnHomepageWithMaxLimitReachedStatusTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.MaxLimitReached;
            var requestData = new AddDossierOnHomepageRequest { SubDossierDocId = 1, UserId = 5, IsPinned = true, ModifiedDate = DateTime.Now, CompanyId = 1 };
            requestData.DossierItems.Add(1);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockHomepageDossierRepository.Setup(x => x.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(ConfigurationParameter.MaxPinnedDossiersOnHomepage);

            //Act
            var actual = _target.AddDossierOnHomepage(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            _mockHomepageDossierRepository.Verify(x => x.AddDossierOnHomepage(It.IsAny<HomepageDossier>()), Times.Never);
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);
            _mockDossierRepository.Verify(x => x.GetDossierType(It.IsAny<long>()), Times.Never);
            _mockSubSiteInformation.Verify(x => x.GetSiteByCode(It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test home page dossier list
        /// Expectation: Returns list of dossiers.
        /// </summary>
        [TestMethod]
        public void GetHomepageDossiersTest()
        {
            //Arrange   
            const int compantId = 702;
            const int userId = 234;
            _mockHomepageDossierRepository.Setup(x => x.GetDossiers(It.IsAny<int>())).Returns(HomepageDossier);
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(compantId);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(userId)).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetLastLogOnDate(1)).Returns(DateTime.Now.AddDays(-3));

            //Act
            var actual = _target.GetHomepageDossiers(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.UnpinnedDossiers.Count);
            Assert.AreEqual(0, actual.PinnedDossiers.Count);
        }

        /// <summary>
        ///  Scenario: Test home page dossier list
        ///  Expectation: Returns null if there is no dossier.
        /// </summary>
        [TestMethod]
        public void GetHomepageDossiersNullResponseTest()
        {
            //Arrange
            const int compantId = 702;
            const int userId = 234;
            _mockHomepageDossierRepository.Setup(x => x.GetDossiers(It.IsAny<int>())).Returns(HomepageEmptyDossier);
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(compantId);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetLastLogOnDate(1)).Returns(DateTime.Now.AddDays(-3));

            //Act
            var actual = _target.GetHomepageDossiers(userId);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test home page dossier list.
        /// Expectation: Returns dossier pinned and unpinned list.
        /// </summary>
        [TestMethod]
        public void GetHomepageDossiersProcessTest()
        {
            //Arrange
            const int compantId = 702;
            const int userId = 234;
            _mockHomepageDossierRepository.Setup(x => x.GetNewlyAddedDocumentCount(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<DateTime?>(), It.IsAny<int>())).Returns(1);
            _mockHomepageDossierRepository.Setup(x => x.GetDossiers(It.IsAny<int>())).Returns(HomepageDossierData);
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(compantId);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetLastLogOnDate(1)).Returns(DateTime.Now.AddDays(-3));

            //Act
            var actual = _target.GetHomepageDossiers(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.PinnedDossiers, "dossier pinned List should not be null");
            Assert.IsNotNull(actual.UnpinnedDossiers, "dossier unpinned List should not be null");
        }

        /// <summary>
        ///  Scenario: Test home page dossier list.
        /// Expectation: Returns null.
        /// </summary>
        [TestMethod]
        public void GetHomepageDossiersForUserIdTest()
        {
            //Arrange
            const int compantId = 702;
            const int userId = 0;
            _mockHomepageDossierRepository.Setup(x => x.GetNewlyAddedDocumentCount(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<DateTime?>(), It.IsAny<int>())).Returns(1);
            _mockHomepageDossierRepository.Setup(x => x.GetDossiers(It.IsAny<int>())).Returns(HomepageDossierData);
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(compantId);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetLastLogOnDate(1)).Returns(DateTime.Now.AddDays(-3));

            //Act
            var actual = _target.GetHomepageDossiers(userId);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user want to delete dossier from homepage but passes null as argument.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void RemoveDossierFromHomepageNullTest()
        {
            //Act
            var actual = _target.RemoveDossierFromHomepage(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user want to delete dossier from homepage.
        /// Expectation: Response should not be null and returns success.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void RemoveDossierFromHomepageTest()
        {
            //Arrange
            var removeDossierFromHomepageRequest = new RemoveDossierFromHomepageRequest
            {
                UserId = 114754,
                Id = 14
            };
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(AppUser);
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockHomepageDossierRepository.Setup(x => x.GetHomepagePinnedDossierId(It.IsAny<int>(), It.IsAny<long>())).Returns(1);
            _mockHomepageDossierRepository.Setup(x => x.ChangePinnedDossierStatusOfPersonalHomepage(It.IsAny<HomepageDossier>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO {ID = 1});
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            
            //Act
            var actual = _target.RemoveDossierFromHomepage(removeDossierFromHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(1, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.PhpRemoveItem, expectedApplicationUsageLog[0].EventId);
            Assert.AreEqual("<phpdetails><itemtype>Dossier</itemtype><itemid>14</itemid></phpdetails>", expectedApplicationUsageLog[0].ChangesMade);
        }

        /// <summary>
        /// Scenario: When user want to delete dossier from homepage but pinned dossier not found on homepage.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void RemoveDossierFromHomepageNotFoundTest()
        {
            //Arrange
            var removeDossierFromHomepageRequest = new RemoveDossierFromHomepageRequest
            {
                UserId = 114754,
                Id = 14
            };
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(AppUser);
            _mockHomepageDossierRepository.Setup(x => x.GetHomepagePinnedDossierId(It.IsAny<int>(), It.IsAny<long>())).Returns(0);

            //Act
            var actual = _target.RemoveDossierFromHomepage(removeDossierFromHomepageRequest);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Request to add dossier on personal home page.
        /// Expectation: Status should be no access status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CheckHomepageStatusForDossiersWithNoAccessStatusTest()
        {
            //Arrange 
            var requestData = new AddDossierOnHomepageRequest { SubDossierDocId = 1, UserId = 5, IsPinned = true, ModifiedDate = DateTime.Now, CompanyId = 1 };
            requestData.DossierItems.Add(1);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.CheckHomepageStatusForDossiers(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Status.Contains("NO_ACCESS"));
        }

        /// <summary>
        /// Scenario: Request to add  dossier on personal home page.
        /// Expectation: returns homepage status for dossier.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CheckHomepageStatusForDossiersTest()
        {
            //Arrange 
            var requestData = new AddDossierOnHomepageRequest { SubDossierDocId = 1, UserId = 5, IsPinned = true, ModifiedDate = DateTime.Now, CompanyId = 1 };
            requestData.DossierItems.Add(1);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetHomepageDossiers(It.IsAny<int>())).Returns(HomepageDossier1);
            _mockDossierRepository.Setup(x => x.GetDossiersById(It.IsAny<ICollection<long>>())).Returns(Dossiers);

            //Act
            var actual = _target.CheckHomepageStatusForDossiers(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.AllReadyAddedDossierItems.Count);
            Assert.AreEqual(3, actual.NewDossierItems.Count);
            Assert.AreEqual(1, actual.Status.Count);
        }

        /// <summary>
        /// Scenario: Request to add dossier on personal home page.
        /// Expectation: Status should be maximum dossier limit reached status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CheckHomepageStatusForDossiersWithMaxLimitReachedStatusTest()
        {
            //Arrange 
            var requestData = new AddDossierOnHomepageRequest { SubDossierDocId = 1, UserId = 5, IsPinned = true, ModifiedDate = DateTime.Now, CompanyId = 1 };
            requestData.DossierItems.Add(1);
            requestData.DossierItems.Add(2);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetHomepageDossiers(It.IsAny<int>())).Returns(HomepageDossiersMaxLimit);
            _mockDossierRepository.Setup(x => x.GetDossiersById( It.IsAny<ICollection<long>>())).Returns(Dossiers);

            //Act
            var actual = _target.CheckHomepageStatusForDossiers(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.AllReadyAddedDossierItems.Count);
            Assert.AreEqual(3, actual.NewDossierItems.Count);
            Assert.AreEqual(1, actual.Status.Count);
            Assert.IsTrue(actual.Status.Contains("MAX_LIMIT_REACHED"));
        }

        /// <summary>
        /// Scenario: Request to add new dossier on personal home page.
        /// Expectation: Status should be maximum dossier limit reached status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CheckHomepageStatusForNewDossierRequestWithMaxLimitReachedStatusTest()
        {
            //Arrange 
            var requestData = new AddDossierOnHomepageRequest { SubDossierDocId = 10, UserId = 5, IsPinned = true, ModifiedDate = DateTime.Now, CompanyId = 1 };
            requestData.DossierItems.Add(1);
            requestData.DossierItems.Add(2);
            requestData.DossierItems.Add(3);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetHomepageDossiers(It.IsAny<int>())).Returns(HomepageDossiers);
            _mockDossierRepository.Setup(x => x.GetDossiersById(It.IsAny<ICollection<long>>())).Returns(Dossiers);

            //Act
            var actual = _target.CheckHomepageStatusForDossiers(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.AllReadyAddedDossierItems.Count);
            Assert.AreEqual(3, actual.NewDossierItems.Count);
            Assert.AreEqual(1, actual.Status.Count);
            Assert.IsTrue(actual.Status.Contains("MAX_LIMIT_REACHED"));
        }

        /// <summary>
        /// Scenario: Request to add dossier on personal home page.
        /// Expectation: Status should be all ready added dossier items status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CheckHomepageStatusForDossiersWithAllReadyAddedDossierItemsStatusTest()
        {
            //Arrange 
            var requestData = new AddDossierOnHomepageRequest { SubDossierDocId = 1, UserId = 5, IsPinned = true, ModifiedDate = DateTime.Now, CompanyId = 1 };
            requestData.DossierItems.Add(1);
            requestData.DossierItems.Add(2);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetHomepageDossiers(It.IsAny<int>())).Returns(HomepageDossier1);
            _mockDossierRepository.Setup(x => x.GetDossiersById(It.IsAny<ICollection<long>>())).Returns(Dossiers);

            //Act
            var actual = _target.CheckHomepageStatusForDossiers(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.AllReadyAddedDossierItems.Count);
            Assert.AreEqual(3, actual.NewDossierItems.Count);
            Assert.AreEqual(2, actual.Status.Count);
            Assert.IsTrue(actual.Status.Contains("MULTIPLE_SELECTED_ITEMS_ALREADY_ADDED"));
        }

        /// <summary>
        /// Scenario: Request to add dossier on personal home page.
        /// Expectation: Status should be multiple add items on homepage confirmation status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CheckHomepageStatusForDossiersWithMultipleAddItemsOnHomepageConfirmationStatusTest()
        {
            //Arrange 
            var requestData = new AddDossierOnHomepageRequest { SubDossierDocId = 1, UserId = 5, IsPinned = true, ModifiedDate = DateTime.Now, CompanyId = 1 };
            requestData.DossierItems.Add(1);
            requestData.DossierItems.Add(2);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetHomepageDossiers(It.IsAny<int>())).Returns(HomepageDossier1);
            _mockDossierRepository.Setup(x => x.GetDossiersById( It.IsAny<ICollection<long>>())).Returns(Dossiers);

            //Act
            var actual = _target.CheckHomepageStatusForDossiers(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.AllReadyAddedDossierItems.Count);
            Assert.AreEqual(3, actual.NewDossierItems.Count);
            Assert.AreEqual(2, actual.Status.Count);
            Assert.IsTrue(actual.Status.Contains("MULTIPLE_ADD_ITEMS_ON_HOMEPAGE_CONFIRMATION"));
        }

        /// <summary>
        /// Scenario: Request to add  dossier on personal home page.
        /// Expectation: returns max limit reached status .
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CheckHomepageStatusForDossiersMaxLimitReachedTest()
        {
            //Arrange 
            var requestData = new AddDossierOnHomepageRequest { SubDossierDocId = 1, UserId = 5, IsPinned = false, ModifiedDate = DateTime.Now, CompanyId = 1 };
            requestData.DossierItems.Add(1);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetHomepageDossiers(It.IsAny<int>())).Returns(HomepageDossiersMaxLimit);
            _mockDossierRepository.Setup(x => x.GetDossiersById(It.IsAny<ICollection<long>>())).Returns(Dossiers1);

            //Act
            var actual = _target.CheckHomepageStatusForDossiers(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.AllReadyAddedDossierItems.Count);
            Assert.AreEqual(4, actual.NewDossierItems.Count);
            Assert.AreEqual(1, actual.Status.Count);
            Assert.IsTrue(actual.Status.Contains("MAX_LIMIT_REACHED"));
        }

        /// <summary>
        /// Scenario: Request to add  dossier on personal home page.
        /// Expectation: returns multiple confirmation light box for add dossier to home page .
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CheckHomepageStatusForDossiersMultipleAddItemsOnHomepageConfirmationTest()
        {
            //Arrange 
            var requestData = new AddDossierOnHomepageRequest { SubDossierDocId = 1, UserId = 5, IsPinned = false, ModifiedDate = DateTime.Now, CompanyId = 1 };
            requestData.DossierItems.Add(1);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetHomepageDossiers(It.IsAny<int>())).Returns(HomepageDossier1);
            _mockDossierRepository.Setup(x => x.GetDossiersById(It.IsAny<ICollection<long>>())).Returns(Dossiers1);

            //Act
            var actual = _target.CheckHomepageStatusForDossiers(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.AllReadyAddedDossierItems.Count);
            Assert.AreEqual(4, actual.NewDossierItems.Count);
            Assert.AreEqual(1, actual.Status.Count);
            Assert.IsTrue(actual.Status.Contains("MULTIPLE_ADD_ITEMS_ON_HOMEPAGE_CONFIRMATION"));
        }

        /// <summary>
        /// Scenario: Request to add  dossier on personal home page.
        /// Expectation: returns multiple confirmation light box for add dossier to home page .
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CheckHomepageStatusForDossiersAddMultipleItemsOnHomepageConfirmationTest()
        {
            //Arrange 
            var requestData = new AddDossierOnHomepageRequest { SubDossierDocId = 1, UserId = 5, IsPinned = false, ModifiedDate = DateTime.Now, CompanyId = 1 };
            requestData.DossierItems.Add(1);
            requestData.DossierItems.Add(2);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetHomepageDossiers(It.IsAny<int>())).Returns((List<HomepageDossierDTO>)null);
            _mockDossierRepository.Setup(x => x.GetDossiersById( It.IsAny<ICollection<long>>())).Returns((List<DossierDTO>)null);

            //Act
            var actual = _target.CheckHomepageStatusForDossiers(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.NewDossierItems.Count);
            Assert.AreEqual(1, actual.Status.Count);
            Assert.IsTrue(actual.Status.Contains("MULTIPLE_ADD_ITEMS_ON_HOMEPAGE_CONFIRMATION"));
        }

        /// <summary>
        /// Scenario: Request to add normal type dossier on personal home page.
        /// Expectation: Status should be success.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddDossiersOnHomepageFromDossierListForNormalDossierTypeTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.Success;
            var requestData = new AddDossierOnHomepageRequest { SubDossierDocId = 1, UserId = 5, IsPinned = true, ModifiedDate = DateTime.Now, CompanyId = 1 };
            requestData.DossierItems.Add(1);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockHomepageDossierRepository.Setup(x => x.AddMultipleDossiersOnHomepage(It.IsAny<List<HomepageDossier>>())).Verifiable();
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.AddDossiersOnHomepage(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            _mockHomepageDossierRepository.Verify();
        }

        /// <summary>
        /// Scenario: Request to add collection type dossier on personal home page.
        /// Expectation: Status should be success.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddDossiersOnHomepageFromDossierListForCollectionDossierTypeTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.Success;
            var requestData = new AddDossierOnHomepageRequest { SubDossierDocId = 1, UserId = 5, IsPinned = true, ModifiedDate = DateTime.Now, CompanyId = 1 };
            requestData.DossierItems.Add(1);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockHomepageDossierRepository.Setup(x => x.AddMultipleDossiersOnHomepage(It.IsAny<List<HomepageDossier>>())).Verifiable();
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Collection);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.AddDossiersOnHomepage(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            _mockHomepageDossierRepository.Verify();
        }

        /// <summary>
        /// Scenario: Request to add dossier on personal home page.
        /// Expectation: Status should be no access status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddDossiersOnHomepageFromDossierListWithNoAccessStatusTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.NoAccess;
            var requestData = new AddDossierOnHomepageRequest { SubDossierDocId = 1, UserId = 5, IsPinned = true, ModifiedDate = DateTime.Now, CompanyId = 1 };
            requestData.DossierItems.Add(1);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.AddDossiersOnHomepage(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            _mockHomepageDossierRepository.Verify(x => x.AddMultipleDossiersOnHomepage(It.IsAny<List<HomepageDossier>>()), Times.Never);
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);
            _mockDossierRepository.Verify(x => x.GetDossierType(It.IsAny<long>()), Times.Never);
            _mockSubSiteInformation.Verify(x => x.GetSiteByCode(It.IsAny<string>()), Times.Never);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the pinned dossier from homepage request.
        /// </summary>
        /// <value>
        /// The pinned dossier from homepage request.
        /// </value>
        private static PinnedUnpinnedDossierFromHomepageRequest PinnedDossierFromHomepageRequest { get; } = new PinnedUnpinnedDossierFromHomepageRequest
        {
            DossierId = 1,
            IsPinned = true,
            CompanyId = 1,
            Department = "New",
            FunctionArea = "aa",
            HomepageDossierId = 1,
            UserId = 1
        };

        /// <summary>
        /// Gets the pinned unpinned dossier from homepage request.
        /// </summary>
        /// <value>
        /// The pinned unpinned dossier from homepage request.
        /// </value>
        private static PinnedUnpinnedDossierFromHomepageRequest UnpinnedDossierFromHomepageRequest { get; } = new PinnedUnpinnedDossierFromHomepageRequest
        {
            DossierId = 1,
            IsPinned = false,
            CompanyId = 1,
            Department = "New",
            FunctionArea = "aa",
            HomepageDossierId = 1,
            UserId = 1
        };

        /// <summary>
        /// Gets the homepage dossier ids.
        /// </summary>
        /// <value>
        /// The homepage dossier ids.
        /// </value>
        private static ICollection<long> DossierIds { get; } = null;

        /// <summary>
        /// Gets the add to homepage dossiers.
        /// </summary>
        /// <value>
        /// The add to homepage dossiers.
        /// </value>
        private static DataSet AddToHomepageDossiers
        {
            get
            {
                var addToHomepageDossiers = new DataSet() { Locale = CultureInfo.InvariantCulture };
                var dossierList = new DataTable("DossierList") { Locale = CultureInfo.InvariantCulture };
                dossierList.Columns.Add("DossierId");
                dossierList.Columns.Add("DossierName");
                dossierList.Columns.Add("IsPublic");
                dossierList.Rows.Add(1984, "dossier 1", false);
                dossierList.Rows.Add(1985, "dossier 2", false);
                var subDossierList = new DataTable("SubDossierList") { Locale = CultureInfo.InvariantCulture };
                subDossierList.Columns.Add("DossierId");
                subDossierList.Columns.Add("DossierName");
                subDossierList.Columns.Add("DossierHeaderId");
                subDossierList.Columns.Add("DossierHeaderName");
                subDossierList.Columns.Add("SortingPrio");
                subDossierList.Columns.Add("DossierDocId");
                subDossierList.Columns.Add("Level");
                subDossierList.Columns.Add("HomePageDossierId");
                subDossierList.Rows.Add(1985, "dossier 2", 1678, "h10", 1, 54478, 1, null);
                subDossierList.Rows.Add(1985, "dossier 2", 1675, "h1", 1, 54459, 1, null);
                subDossierList.Rows.Add(1985, "dossier 2", 1670, "h111", 1, 54455, 3, null);
                subDossierList.Rows.Add(1985, "dossier 2", 1671, "h1111", 2, 54451, 2, null);
                subDossierList.Rows.Add(1985, "dossier 2", 1645, "h11111", 2, 54435, 2, null);
                subDossierList.Rows.Add(1985, "dossier 2", 1513, "h3.1", 2, 54446, 3, null);
                subDossierList.Rows.Add(1985, "dossier 2", 1514, "h3.2", 2, 54447, 4, null);
                subDossierList.Rows.Add(1984, "dossier 1", 1674, "h2", 2, 54458, 1, null);
                subDossierList.Rows.Add(1984, "dossier 1", 1681, "h4", 3, 54460, 2, 10);
                subDossierList.Rows.Add(1984, "dossier 1", 1689, "h5", 4, 54461, 3, null);
                subDossierList.Rows.Add(1984, "dossier 1", 1699, "h11", 11, 54487, 4, null);
                subDossierList.Rows.Add(1984, "dossier 1", 1690, "h12", 11, 54488, 4, 1);
                subDossierList.Rows.Add(1984, "dossier 1", 1698, "h22", 12, 54417, 5, 2);
                subDossierList.Rows.Add(1984, "dossier 1", 1673, "h3", 13, 54445, 1, null);
                addToHomepageDossiers.Tables.Add(dossierList);
                addToHomepageDossiers.Tables.Add(subDossierList);
                addToHomepageDossiers.AcceptChanges();
                return addToHomepageDossiers;
            }
        }

        /// <summary>
        /// Gets the add to homepage dossier response data.
        /// </summary>
        /// <value>
        /// The add to homepage dossier response data.
        /// </value>
        private static List<AddToHomepageDossierListResponse> AddToHomepageDossierResponseData
        {
            get
            {
                var addToHomepageDossierResponse = new List<AddToHomepageDossierListResponse>();
                var addToHomepageDossiers = new AddToHomepageDossierListResponse
                {
                    DossierId = 1984,
                    Name = "dossier 1"
                };
                addToHomepageDossiers.HomepageDossierList.AddRange(FirstLevelAddToHomepageSubDossier);
                addToHomepageDossierResponse.Add(addToHomepageDossiers);
                addToHomepageDossiers = new AddToHomepageDossierListResponse
                {
                    DossierId = 1985,
                    Name = "dossier 2"
                };
                addToHomepageDossierResponse.Add(addToHomepageDossiers);
                return addToHomepageDossierResponse;
            }
        }

        /// <summary>
        /// Gets the first level add to homepage sub dossier.
        /// </summary>
        /// <value>
        /// The first level add to homepage sub dossier.
        /// </value>
        private static ICollection<AddToHomepageDossierListResponse> FirstLevelAddToHomepageSubDossier
        {
            get
            {
                var addToHomepageDossierResponse = new List<AddToHomepageDossierListResponse>();
                var addToHomepageDossiers = new AddToHomepageDossierListResponse
                {
                    DossierId = 1984,
                    Name = "h2",
                    DossierDocId = 54458,
                    SubDossierId = 1674
                };
                addToHomepageDossiers.HomepageDossierList.AddRange(SecondLevelAddToHomepageSubDossier);
                addToHomepageDossierResponse.Add(addToHomepageDossiers);
                addToHomepageDossiers = new AddToHomepageDossierListResponse
                {
                    DossierId = 1984,
                    Name = "h3",
                    DossierDocId = 54445,
                    SubDossierId = 1673
                };
                addToHomepageDossierResponse.Add(addToHomepageDossiers);
                return addToHomepageDossierResponse;
            }
        }

        /// <summary>
        /// Gets the second level add to homepage sub dossier.
        /// </summary>
        /// <value>
        /// The second level add to homepage sub dossier.
        /// </value>
        private static ICollection<AddToHomepageDossierListResponse> SecondLevelAddToHomepageSubDossier
        {
            get
            {
                var addToHomepageDossiers = new List<AddToHomepageDossierListResponse>();
                var addToHomepageDossier = new AddToHomepageDossierListResponse
                {
                    DossierId = 1984,
                    Name = "h4",
                    DossierDocId = 54460,
                    SubDossierId = 1681
                };
                addToHomepageDossier.HomepageDossierList.AddRange(ThirdLevelAddToHomepageSubDossier);
                addToHomepageDossiers.Add(addToHomepageDossier);
                return addToHomepageDossiers;
            }
        }

        /// <summary>
        /// Gets the third level add to homepage sub dossier.
        /// </summary>
        /// <value>
        /// The third level add to homepage sub dossier.
        /// </value>
        private static ICollection<AddToHomepageDossierListResponse> ThirdLevelAddToHomepageSubDossier
        {
            get
            {
                var addToHomepageDossierResponse = new List<AddToHomepageDossierListResponse>();
                var addToHomepageDossier = new AddToHomepageDossierListResponse
                {
                    DossierId = 1984,
                    Name = "h5",
                    DossierDocId = 54461,
                    SubDossierId = 1689
                };
                addToHomepageDossier.HomepageDossierList.AddRange(FourthLevelAddToHomepageSubDossier);
                addToHomepageDossierResponse.Add(addToHomepageDossier);
                return addToHomepageDossierResponse;
            }
        }

        /// <summary>
        /// Gets the fourth level add to homepage sub dossier.
        /// </summary>
        /// <value>
        /// The fourth level add to homepage sub dossier.
        /// </value>
        private static ICollection<AddToHomepageDossierListResponse> FourthLevelAddToHomepageSubDossier
        {
            get
            {
                var addToHomepageDossierResponse = new List<AddToHomepageDossierListResponse>();
                var addToHomepageDossier = new AddToHomepageDossierListResponse
                {
                    DossierId = 1984,
                    Name = "h11",
                    DossierDocId = 54487,
                    SubDossierId = 1699
                };
                addToHomepageDossierResponse.Add(addToHomepageDossier);
                addToHomepageDossier = new AddToHomepageDossierListResponse
                {
                    DossierId = 1984,
                    Name = "h12",
                    DossierDocId = 54488,
                    SubDossierId = 1690
                };
                addToHomepageDossier.HomepageDossierList.AddRange(FifthLevelAddToHomepageSubDossier);
                addToHomepageDossierResponse.Add(addToHomepageDossier);
                return addToHomepageDossierResponse;
            }
        }

        /// <summary>
        /// Gets the fifth level add to homepage sub dossier.
        /// </summary>
        /// <value>
        /// The fifth level add to homepage sub dossier.
        /// </value>
        private static ICollection<AddToHomepageDossierListResponse> FifthLevelAddToHomepageSubDossier
        {
            get
            {
                var addToHomepageDossierLResponse = new List<AddToHomepageDossierListResponse>();
                var addToHomepageDossier = new AddToHomepageDossierListResponse
                {
                    DossierId = 1984,
                    Name = "h22",
                    DossierDocId = 54417,
                    SubDossierId = 1698,
                };
                addToHomepageDossierLResponse.Add(addToHomepageDossier);
                return addToHomepageDossierLResponse;
            }
        }

        /// <summary>
        /// Homepages the dossier.
        /// </summary>
        /// <returns>
        /// Returns Data table
        /// </returns>
        private static DataSet HomepageDossier
        {
            get
            {

                var dossiers = new DataSet("dossiers") { Locale = CultureInfo.InvariantCulture };
                var dossier = new DataTable("dossier") { Locale = CultureInfo.InvariantCulture };
                dossier.Clear();
                dossier.Columns.Add("HomePageDossierId", typeof(int));
                dossier.Columns.Add("SubDossierDocId", typeof(long));
                dossier.Columns.Add("DossierNote", typeof(string));
                dossier.Columns.Add("DossierId", typeof(long));
                dossier.Columns.Add("DossierType", typeof(int));
                dossier.Columns.Add("Id", typeof(int));
                dossier.Columns.Add("IsPinned", typeof(bool));
                dossier.Columns.Add("IsDeleted", typeof(bool));
                dossier.Columns.Add("ModifiedDate", typeof(DateTime));
                dossier.Columns.Add("LastSearchDate", typeof(DateTime));
                dossier.Columns.Add("LastModifiedDate", typeof(DateTime));
                dossier.Columns.Add("DateCreated", typeof(DateTime));
                dossier.Columns.Add("SharingInfo", typeof(string));
                dossier.Columns.Add("Name", typeof(string));
                var dataRow = dossier.NewRow();
                dataRow["HomePageDossierId"] = 1;
                dataRow["SubDossierDocId"] = DBNull.Value;
                dataRow["DossierNote"] = "Law";
                dataRow["DossierId"] = 4275;
                dataRow["DossierType"] = 2501;
                dataRow["IsPinned"] = 0;
                dataRow["LastModifiedDate"] = "2017-10-11";
                dataRow["DateCreated"] = "2011-10-01";
                dataRow["SharingInfo"] = SharingInfoTypes.NotShared;
                dataRow["Name"] = "Notitiesssss";
                dossier.Rows.Add(dataRow);
                dataRow = dossier.NewRow();
                dataRow["HomePageDossierId"] = 12;
                dataRow["SubDossierDocId"] = DBNull.Value;
                dataRow["DossierNote"] = "Water";
                dataRow["DossierId"] = 3855;
                dataRow["DossierType"] = 2501;
                dataRow["IsPinned"] = 0;
                dataRow["LastModifiedDate"] = "2017-10-11";
                dataRow["LastSearchDate"] = "2017-10-11";
                dataRow["SharingInfo"] = SharingInfoTypes.SharedWithMe;
                dataRow["Name"] = "Testing";
                dossier.Rows.Add(dataRow);
                dataRow = dossier.NewRow();
                dataRow["HomePageDossierId"] = 2;
                dataRow["SubDossierDocId"] = DBNull.Value;
                dataRow["DossierNote"] = "Test";
                dataRow["DossierId"] = 3856;
                dataRow["DossierType"] = 2501;
                dataRow["IsPinned"] = 0;
                dataRow["LastModifiedDate"] = "2021-01-27";
                dataRow["LastSearchDate"] = "2021-01-27";
                dataRow["SharingInfo"] = SharingInfoTypes.SharedByMe;
                dataRow["Name"] = "Test";
                dossier.Rows.Add(dataRow);
                dossiers.Tables.Add(dossier);
                return dossiers;
            }
        }

        /// <summary>
        /// Homepages the dossier data.
        /// </summary>
        /// <returns>
        /// Returns Data table
        /// </returns>
        private static DataSet HomepageDossierData
        {
            get
            {

                var dossiers = new DataSet("dossiers") { Locale = CultureInfo.InvariantCulture };
                var dossier = new DataTable("dossier") { Locale = CultureInfo.InvariantCulture };
                dossier.Clear();
                dossier.Columns.Add("HomePageDossierId", typeof(int));
                dossier.Columns.Add("SubDossierDocId", typeof(long));
                dossier.Columns.Add("DossierNote", typeof(string));
                dossier.Columns.Add("DossierId", typeof(long));
                dossier.Columns.Add("DossierType", typeof(int));
                dossier.Columns.Add("Id", typeof(int));
                dossier.Columns.Add("IsPinned", typeof(bool));
                dossier.Columns.Add("IsDeleted", typeof(bool));
                dossier.Columns.Add("ModifiedDate", typeof(DateTime));
                dossier.Columns.Add("LastSearchDate", typeof(DateTime));
                dossier.Columns.Add("LastModifiedDate", typeof(DateTime));
                dossier.Columns.Add("DateCreated", typeof(DateTime));
                dossier.Columns.Add("SharingInfo", typeof(string));
                dossier.Columns.Add("Name", typeof(string));
                var dataRow = dossier.NewRow();
                dataRow["HomePageDossierId"] = 1;
                dataRow["SubDossierDocId"] = 12;
                dataRow["DossierNote"] = "Law";
                dataRow["DossierId"] = 4275;
                dataRow["DossierType"] = 2501;
                dataRow["IsPinned"] = 0;
                dataRow["LastModifiedDate"] = "2017-09-11";
                dataRow["LastModifiedDate"] = "2016-09-13";
                dataRow["ModifiedDate"] = "2017-10-11";
                dataRow["LastSearchDate"] = "2017-10-11";
                dataRow["SharingInfo"] = "Niet gedeeld";
                dataRow["Name"] = "Notitiesssss";
                dossier.Rows.Add(dataRow);
                dataRow = dossier.NewRow();
                dataRow["HomePageDossierId"] = 12;
                dataRow["SubDossierDocId"] = 21;
                dataRow["DossierNote"] = "Water";
                dataRow["DossierId"] = 3855;
                dataRow["DossierType"] = 2501;
                dataRow["IsPinned"] = 1;
                dataRow["LastModifiedDate"] = "2017-08-11";
                dataRow["ModifiedDate"] = "2017-11-11";
                dataRow["SharingInfo"] = "Gedeeld met mij";
                dataRow["Name"] = "Testing";
                dossier.Rows.Add(dataRow);
                dossiers.Tables.Add(dossier);
                return dossiers;
            }
        }

        /// <summary>
        /// Gets the homepage empty dossier.
        /// </summary>
        /// <value>
        /// The homepage empty dossier.
        /// </value>
        private static DataSet HomepageEmptyDossier
        {
            get
            {
                var dossiers = new DataSet("dossiers") { Locale = CultureInfo.InvariantCulture };
                return dossiers;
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
        /// Gets the home page dossiers.
        /// </summary>
        /// <value>
        /// The home page dossiers.
        /// </value>
        private static List<HomepageDossierDTO> HomepageDossier1
        {
            get
            {
                var homepageDossiers = new List<HomepageDossierDTO>();
                var homepageDossier = new HomepageDossierDTO
                {
                    DossierId = 1984,
                    Name = "Test Dossier",
                    IsPinned = true
                };
                homepageDossiers.Add(homepageDossier);
                return homepageDossiers;
            }
        }

        /// <summary>
        /// Gets the home page dossiers.
        /// </summary>
        /// <value>
        /// The home page dossiers.
        /// </value>
        private static List<DossierDTO> Dossiers
        {
            get
            {
                var dossiers = new List<DossierDTO>();
                var dossier1 = new DossierDTO
                {
                    ID = 1984,
                    Name = "Test1 Dossier"
                };
                var dossier2 = new DossierDTO
                {
                    ID = 1985,
                    Name = "Test2 Dossier"
                };
                var dossier3 = new DossierDTO
                {
                    ID = 1986,
                    Name = "Test3 Dossier"
                };
                var dossier4 = new DossierDTO
                {
                    ID = 1987,
                    Name = "Test4 Dossier"
                };
                dossiers.Add(dossier1);
                dossiers.Add(dossier2);
                dossiers.Add(dossier3);
                dossiers.Add(dossier4);
                return dossiers;
            }
        }

        /// <summary>
        /// Gets the home page dossiers.
        /// </summary>
        /// <value>
        /// The home page dossiers.
        /// </value>
        private static List<DossierDTO> Dossiers1
        {
            get
            {
                var dossiers = new List<DossierDTO>();
                var dossier1 = new DossierDTO
                {
                    ID = 1989,
                    Name = "Test1 Dossier"
                };
                var dossier2 = new DossierDTO
                {
                    ID = 1985,
                    Name = "Test2 Dossier"
                };
                var dossier3 = new DossierDTO
                {
                    ID = 1986,
                    Name = "Test3 Dossier"
                };
                var dossier4 = new DossierDTO
                {
                    ID = 1987,
                    Name = "Test4 Dossier"
                };
                dossiers.Add(dossier1);
                dossiers.Add(dossier2);
                dossiers.Add(dossier3);
                dossiers.Add(dossier4);
                return dossiers;
            }
        }

        /// <summary>
        /// Gets the home page dossiers.
        /// </summary>
        /// <value>
        /// The home page dossiers.
        /// </value>
        private static List<HomepageDossierDTO> HomepageDossiersMaxLimit
        {
            get
            {
                var homepageDossiers = new List<HomepageDossierDTO>();
                for (int i = 0; i <= 26; i++)
                {
                    var homepageDossier = new HomepageDossierDTO
                    {
                        DossierId = 1984,
                        Name = "Test Dossier",
                        IsPinned = true
                    };
                    homepageDossiers.Add(homepageDossier);
                }
                return homepageDossiers;
            }
        }

        /// <summary>
        /// Gets the home page dossiers.
        /// </summary>
        /// <value>
        /// The home page dossiers.
        /// </value>
        private static List<HomepageDossierDTO> HomepageDossiers
        {
            get
            {
                var homepageDossiers = new List<HomepageDossierDTO>();
                for (int i = 0; i <= 23; i++)
                {
                    var homepageDossier = new HomepageDossierDTO
                    {
                        DossierId = 1984,
                        Name = "Test Dossier",
                        IsPinned = true
                    };
                    homepageDossiers.Add(homepageDossier);
                }
                return homepageDossiers;
            }
        }

        #endregion
    }
}
