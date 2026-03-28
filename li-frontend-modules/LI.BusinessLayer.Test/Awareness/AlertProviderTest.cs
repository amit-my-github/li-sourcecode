using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Awareness;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert provider class
    /// </summary>
    /// <seealso cref="TestBase" />
    [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class AlertProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertProvider _target;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock alert authorization
        /// </summary>
        private Mock<IAlertAuthorization> _mockAlertAuthorization;

        /// <summary>
        /// The mock awareness widget manager
        /// </summary>
        private Mock<IAwarenessWidgetManager> _mockAwarenessWidgetManager;

        /// <summary>
        /// The mock alert pre selection profile mapping repository
        /// </summary>
        private Mock<IAlertPreSelectionProfileMappingRepository> _mockAlertPreSelectionProfileMappingRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock homepage awareness repository
        /// </summary>
        private Mock<IHomepageAwarenessRepository> _mockHomepageAwarenessRepository;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock alert provider unit of work
        /// </summary>
        private IAlertProviderUnitOfWork _mockAlertProviderUnitOfWork;

        /// <summary>
        /// The mock shared alert repository
        /// </summary>
        private Mock<ISharedAlertRepository> _mockSharedAlertRepository;

        /// <summary>
        /// The mock alert information provider
        /// </summary>
        private Mock<IAlertInformationProvider> _mockAlertInformationProvider;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>

        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockHomepageAwarenessRepository = new Mock<IHomepageAwarenessRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockAlertAuthorization = new Mock<IAlertAuthorization>();
            _mockAlertPreSelectionProfileMappingRepository = new Mock<IAlertPreSelectionProfileMappingRepository>();
            _mockAwarenessWidgetManager = new Mock<IAwarenessWidgetManager>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockSharedAlertRepository = new Mock<ISharedAlertRepository>();
            _mockAlertProviderUnitOfWork = new AlertProviderUnitOfWork(_mockAlertRepository.Object, _mockAlertPreSelectionProfileMappingRepository.Object, _mockDossierRepository.Object, _mockAppUserRepository.Object, _mockCompanyRepository.Object, _mockSharedAlertRepository.Object, _mockHomepageAwarenessRepository.Object);
            _mockAlertInformationProvider = new Mock<IAlertInformationProvider>();
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _target = new AlertProvider(subSiteCode, _mockAlertAuthorization.Object, _mockAwarenessWidgetManager.Object, _mockSubSiteInformation.Object, _mockAlertProviderUnitOfWork, _mockAlertInformationProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }


        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the sharing information.
        /// </summary>
        [TestMethod]
        public void GetSharingInformationTest()
        {
            //Arrange
            var requestData = new DeleteAlertRequest
            {
                UserId = 114789,
                AlertIds = new List<int>(new[] { AlertIdsList[0] }),
            };
            _mockAlertRepository.Setup(x => x.GetSharingInformation(It.IsAny<int>())).Returns(AlertData);
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(requestData.UserId, new List<int> { requestData.AlertIds.FirstOrDefault() }, AlertAuthorizationMode.Access)).Returns(true);

            //Act
            var actual = _target.GetSharingInformation(9519, 114789);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2501, actual.SharingType);
            Assert.AreEqual(114789, actual.UserId);
        }

        /// <summary>
        /// Scenario: Test get details method. 
        /// Expectation: Result should not be null and return alert details.
        /// </summary>
        [TestMethod]
        public void GetDetailsTest()
        {
            //Arrange
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetBasicSearchAlertData());
            _mockAlertPreSelectionProfileMappingRepository.Setup(x => x.GetCustomFilterIds(It.IsAny<int>())).Returns(new List<int> { 1, 2, 3 });

            //Act
            var actual = _target.GetDetails(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Test Alert", actual.Name);
            Assert.AreEqual("basic search", actual.SearchType);
            Assert.AreEqual("recht", actual.SearchText);
            Assert.AreEqual("RELEVANCE_DESC", actual.SortBy);
            Assert.IsTrue(actual.FilterQueriesItem.Count == 4);
            Assert.IsTrue(actual.ExcludedFilterQueries.Count == 1);
            Assert.AreEqual("CustomFilters:1$$2$$3", actual.FilterQueriesItem.ElementAt(3));
        }

        /// <summary>
        /// Scenario: Test get alert details method for unauthorized user. 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetDetailsForUnauthorizedUserTest()
        {
            //Arrange
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.GetDetails(1, 1);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test get alert details method when alert not found. 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetDetailsAlertNotFoundTest()
        {
            //Arrange
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns((DataSet)null);

            //Act
            var actual = _target.GetDetails(1, 1);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test get alert details method. 
        /// Expectation: Result should not be null and return alert details.
        /// </summary>
        [TestMethod]
        public void GetAlertDetailsTest()
        {
            //Arrange
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(GetAlertDetails);

            //Act
            var actual = _target.GetAlertDetails(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("DocumentBrowserWithBron", actual.SearchType);
            Assert.AreEqual("PUBLICATION_DATE_DESC", actual.SortBy);
        }

        /// <summary>
        /// Scenario: Test get alert details method for unauthorized user. 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetAlertDetailsForUnauthorizedUserTest()
        {
            //Arrange
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.GetAlertDetails(1, 1);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test get alert details method when alert not found. 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetAlertDetailsNoAlertDataFoundTest()
        {
            //Arrange
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns((DataSet)null);

            //Act
            var actual = _target.GetAlertDetails(1, 1);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test get alerts method when alert not found. 
        /// Expectation: Result should be no alert found.
        /// </summary>
        [TestMethod]
        public void GetAlertsNotFoundTest()
        {
            //Arrange
            _mockAlertRepository.Setup(x => x.GetAlertsData(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Returns((DataSet)null);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();
            //Act
            var actual = _target.GetAlerts(AlertRequest);

            //Assert
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            Assert.AreEqual(0, actual.Alerts.Count);
        }

        /// <summary>
        /// Scenario: Test get user's alert details cased on search text of  method. 
        /// Expectation: Result should not be null and return alerts details as per alert request.
        /// </summary>
        [TestMethod]
        public void GetAlertsTest()
        {
            //Arrange
            _mockAlertRepository.Setup(x => x.GetAlertsData(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Returns(GetAlertsData);
            _mockAwarenessWidgetManager.Setup(x => x.GetFilters(It.IsAny<string>(), It.IsAny<int>())).Returns(GetFillters);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();

            //Act
            var actual = _target.GetAlerts(AlertRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(1, actual.Alerts.Count);
            Assert.AreEqual("Test Alert", actual.Alerts.ElementAt(0).Name);
            Assert.AreEqual(1, actual.Alerts.ElementAt(0).Id);
            Assert.AreEqual(4, actual.Alerts.ElementAt(0).Filters.Count);
        }

        /// <summary>
        /// Scenario: Test get alerts method when null request. 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetAlertsNullRequestTest()
        {
            //Act
            var actual = _target.GetAlerts((AlertRequest)null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method check User added awareness in personal home page and user cannot reached on max limit.
        /// Expectation: The result should return false.
        /// </summary>
        [TestMethod]
        public void HomepageMaxLimitNotReachedTest()
        {
            //Arrange
            const bool expectedResult = false;
            const int expectedCount = 9;
            _mockAwarenessWidgetManager.Setup(x => x.GetAwarenessCountOnHomepage(It.IsAny<int>())).Returns(expectedCount);
            _mockHomepageAwarenessRepository.Setup(x => x.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(expectedCount);
            const int userId = 114978;

            //Act
            var actual = _target.HomepageMaxLimitReached(userId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedResult, actual);
        }

        /// <summary>
        /// Scenario: Test method check User added awareness in personal home page and user can reached on max limit.
        /// Expectation: The result should return true.
        /// </summary>
        [TestMethod]
        public void HomepageMaxLimitReachedTest()
        {
            //Arrange
            const bool expectedResult = true;
            const int expectedCount = 20;
            _mockAwarenessWidgetManager.Setup(x => x.GetAwarenessCountOnHomepage(It.IsAny<int>())).Returns(expectedCount);
            _mockHomepageAwarenessRepository.Setup(x => x.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(expectedCount);
            const int userId = 114978;

            //Act
            var actual = _target.HomepageMaxLimitReached(userId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedResult, actual);
        }

        /// <summary>
        /// Scenario: Test method for Checks the alert name not exist for user.
        /// Expectation: The returns should false, So user can create alert for given name. 
        /// </summary>
        [TestMethod]
        public void CheckAlertNameNotExistTest()
        {
            //Arrange
            const int userId = 114978;
            const bool expectedResult = false;
            const string alertName = "alle documenten";
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();

            //Act
            var actual = _target.IsAlertExist(alertName, userId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedResult, actual);
        }

        /// <summary>
        /// Scenario: Test method for Checks the alert name exist for user.
        /// Expectation: The returns should true, So user can not create alert for given name. 
        /// </summary>
        [TestMethod]
        public void CheckAlertNameExistTest()
        {
            //Arrange
            const int userId = 114978;
            const bool expectedResult = true;
            const string alertName = "Test";
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();

            //Act
            var actual = _target.IsAlertExist(alertName, userId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedResult, actual);
        }

        /// <summary>
        /// Scenario: Test method for get the name of alert.
        /// Expectation: Returns name of alert.
        /// </summary>
        [TestMethod]
        public void GetAlertNameTest()
        {
            //Arrange
            var alertId = 382;
            var expectedAlertName = "2010";
            _mockAlertRepository.Setup(x => x.GetAlertName(It.IsAny<int>())).Returns(expectedAlertName);

            //Act
            var actual = _target.GetAlertName(alertId);

            //Assert
            Assert.IsNotNull(actual, "Result Should be not null");
            Assert.AreEqual(expectedAlertName, actual);
        }

        /// <summary>
        /// Scenario: Test method for whether the given alert contain dossier of collection type and dossier id not of collection type
        /// Expectation: Result should not be null and return false
        /// </summary>
        [TestMethod]
        public void IsDossierCollectionTypeFalseTest()
        {
            //Arrange
            var alertId = 382;
            var alertDTO = new AlertDTO
            {
                SearchType = SearchType.Dossier,
                SearchInfo = "<all><SearchText></SearchText><DossierID>5470</DossierID><ClickedTagIDs></ClickedTagIDs><ExcludedTagIDs></ExcludedTagIDs><BreadCrumb><![CDATA[Alle dossiers > Alert Dossier 06-11-2018]]></BreadCrumb></all>"
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(alertDTO);
            _mockDossierRepository.Setup(x => x.IsDossierCollectionType(It.IsAny<long>())).Returns(false);

            //Act
            var actual = _target.IsDossierCollectionType(alertId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method for whether the given alert contain dossier of collection type and dossier is of collection type
        /// Expectation: Result should not be null and return true
        /// </summary>
        [TestMethod]
        public void IsDossierCollectionTypeTrueTest()
        {
            //Arrange
            var alertId = 382;
            var alertDTO = new AlertDTO
            {
                SearchType = SearchType.Dossier,
                SearchInfo = "<all><SearchText></SearchText><DossierID>5470</DossierID><ClickedTagIDs></ClickedTagIDs><ExcludedTagIDs></ExcludedTagIDs><BreadCrumb><![CDATA[Alle dossiers > Alert Dossier 06-11-2018]]></BreadCrumb></all>"
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(alertDTO);
            _mockDossierRepository.Setup(x => x.IsDossierCollectionType(It.IsAny<long>())).Returns(true);

            //Act
            var actual = _target.IsDossierCollectionType(alertId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for whether the given alert contain dossier of collection type and passes alert id zero.
        /// Expectation: Result should not be null and return false
        /// </summary>
        [TestMethod]
        public void IsDossierCollectionTypeAlertIdZeroTest()
        {
            //Act
            var actual = _target.IsDossierCollectionType(0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method to get alerts data.  
        /// Expectation: Expected result should not be null. 
        /// </summary>
        [TestMethod]
        public void GetAllAlertsTest()
        {
            //Arrange
            _mockAlertRepository.Setup(x => x.GetAllAlerts(It.IsAny<ICollection<int>>(), It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(Alerts);

            //Act
            var actual = _target.GetAllAlerts(It.IsAny<ICollection<int>>(), It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<bool>());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Tables[0].Rows.Count);
            Assert.AreEqual(11520, actual.Tables[0].Rows[0].Field<int>("ID"));
            Assert.AreEqual(113720, actual.Tables[0].Rows[0].Field<int>("UserID"));
            Assert.AreEqual(new DateTime(2017, 05, 17, 10, 05, 25), actual.Tables[0].Rows[0].Field<DateTime>("SaveDate"));
            Assert.AreEqual(null, actual.Tables[0].Rows[0].Field<DateTime?>("CriteriaModifiedOn"));
            Assert.AreEqual("basic search", actual.Tables[0].Rows[0].Field<string>("SearchType"));
            Assert.AreEqual("a12345", actual.Tables[0].Rows[0].Field<string>("Name"));
            Assert.AreEqual(2501, actual.Tables[0].Rows[0].Field<int>("Type"));
            Assert.IsTrue(actual.Tables[0].Rows[0].Field<bool>("IsSeparateCC"));
        }

        /// <summary>
        /// Scenario: Test method to get alerts data.  
        /// Expectation: Expected result should be null. 
        /// </summary>
        [TestMethod]
        public void GetAllAlertsWithNullTest()
        {
            //Arrange
            _mockAlertRepository.Setup(x => x.GetAllAlerts(It.IsAny<ICollection<int>>(), It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<bool>())).Returns((DataSet)null);

            //Act
            var actual = _target.GetAllAlerts(It.IsAny<ICollection<int>>(), It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<bool>());

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to get alerts data.  
        /// Expectation: Expected result should not be null. 
        /// </summary>
        [TestMethod]
        public void GetAlertsForAlertSenderTest()
        {
            //Arrange
            _mockAlertRepository.Setup(x => x.GetAlerts(It.IsAny<ICollection<int>>())).Returns(Alerts);

            //Act
            var actual = _target.GetAlerts(new List<int> { 11520 });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Tables[0].Rows.Count);
            Assert.AreEqual(11520, actual.Tables[0].Rows[0].Field<int>("ID"));
            Assert.AreEqual(113720, actual.Tables[0].Rows[0].Field<int>("UserID"));
            Assert.AreEqual(new DateTime(2017, 05, 17, 10, 05, 25), actual.Tables[0].Rows[0].Field<DateTime>("SaveDate"));
            Assert.AreEqual(null, actual.Tables[0].Rows[0].Field<DateTime?>("CriteriaModifiedOn"));
            Assert.AreEqual("basic search", actual.Tables[0].Rows[0].Field<string>("SearchType"));
            Assert.AreEqual("a12345", actual.Tables[0].Rows[0].Field<string>("Name"));
            Assert.AreEqual(2501, actual.Tables[0].Rows[0].Field<int>("Type"));
        }

        /// <summary>
        /// Scenario: Test method to check authority of Alert.  
        /// Expectation: Expected result should be true. 
        /// </summary>
        [TestMethod]
        public void AuthorizeAlertAccessTest()
        {
            //Arrange
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);

            //Act
            var actual = _target.AuthorizeAlertAccess(1, 1);

            //Assert
            Assert.IsTrue(actual);

        }

        /// <summary>
        /// Scenario: Test method is verifying the retrieval of library alert.  
        /// Expectation: Expected result should be true. 
        /// </summary>
        [TestMethod]
        public void GetLibraryAlertTest()
        {
            //Arrange
            _mockAlertRepository.Setup(x => x.GetLibraryAlert(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(LibraryAlert);

            //Act
            var actual = _target.GetLibraryAlert(1, string.Empty, 0, 20, TextSearchSortOrder.RelevanceDesc);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Alerts.Count, "Alert count should be same");
            Assert.AreEqual(SearchType.Library, actual.Alerts.ElementAt(0).SearchType, "Alert search type should be same");
        }

        /// <summary>
        /// Scenario: Test method to get alerts data.  
        /// Expectation: Expected result should be null. 
        /// </summary>
        [TestMethod]
        public void GetAlertsForAlertSenderWithNullTest()
        {
            //Act
            var actual = _target.GetAlerts((ICollection<int>)null);

            //Assert
            Assert.IsNull(actual);
            _mockAlertRepository.Verify(x => x.GetAllAlerts(It.IsAny<ICollection<int>>(), It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get shared alert details.  
        /// Expectation: Result should match with expected values. 
        /// </summary>
        [TestMethod]
        public void GetSharedAlertDetailsTest()
        {
            //Arrange
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(AlertDetails);
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyData);
            _mockSharedAlertRepository.Setup(x => x.GetSharedAlertUsers(It.IsAny<int>(), It.IsAny<int>())).Returns(SharedAlertUsers);
            _mockSharedAlertRepository.Setup(x => x.GetSharedAlertDepartments(It.IsAny<int>(), It.IsAny<int>())).Returns(SharedAlertDepartments);

            //Act
            var actual = _target.GetSharedAlertDetails(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("test", actual.AlertName);
            Assert.IsNotNull(actual.CopyToItem);
            Assert.AreEqual(2, actual.CopyToItem.Count);
            Assert.AreEqual(false, actual.IsGovernmentCompany);
            Assert.AreEqual(false, actual.IsUniversity);
            Assert.AreEqual(true, actual.SendNotificationEmailToUser);
            Assert.AreEqual(true, actual.IsNoAlertsToOwner);
            Assert.AreEqual(SharingTypes.Private, actual.SharingType);
            Assert.IsNotNull(actual.SharingList);
            Assert.AreEqual(4, actual.SharingList.Count);
            Assert.AreEqual(SharingAccessType.Read, actual.SharingList.ElementAt(0).AccessType);
            Assert.AreEqual("test@test.com", actual.SharingList.ElementAt(0).Email);
            Assert.AreEqual(SharingTypeFilter.User, actual.SharingList.ElementAt(0).ItemType);
            Assert.AreEqual(1, actual.SharingList.ElementAt(0).UserId);
            Assert.AreEqual("test", actual.SharingList.ElementAt(0).UserName);
        }

        /// <summary>
        /// Scenario: Test method is verifying response of alert data when search document open.  
        /// Expectation: Expected result should contain details of comprehensive search. 
        /// </summary>
        [TestMethod]
        public void GetAlertDetailsForDocumentOpenTest()
        {
            // Arrange 
            var alert = new AlertDTO
            {
                SearchType = SearchType.Comprehensive,
                SearchInfo = "<all><ComprehensiveSearch><searchtext><![CDATA[(recht) AND (fiets OR 1)]]></searchtext><IsExtended>False</IsExtended><IsBooleanWildCard>true</IsBooleanWildCard><SortBy>RELEVANCE_DESC</SortBy></ComprehensiveSearch></all>"
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(alert);

            //Act
            var actual = _target.GetAlertDetailsForDocumentOpen(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchType.Comprehensive, actual.SearchType);
            Assert.AreEqual("(recht) AND (fiets OR 1)", actual.SearchText);
            Assert.AreEqual(true, actual.IsBooleanWildcardSearch);
        }

        /// <summary>
        /// Scenario: Test method is verifying null response when no alert found.  
        /// Expectation: Expected result should contain null. 
        /// </summary>
        [TestMethod]
        public void GetAlertDetailsForDocumentOpenNullableTest()
        {
            // Arrange 

            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns((AlertDTO)null);

            //Act
            var actual = _target.GetAlertDetailsForDocumentOpen(1);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method is verifying alert authorization of alert access. 
        /// Expectation: Response status should be no access.
        /// </summary>
        [TestMethod]
        public void GetAlertInformationAuthorizeAlertAccessTest()
        {
            //Arrange
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.GetAlertInformation(1, 1, true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method to get shared alert details with unauthorized access.  
        /// Expectation: Result should return with no access status. 
        /// </summary>
        [TestMethod]
        public void GetSharedAlertDetailsForUnauthorizedAlertAccessTest()
        {
            //Arrange
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.GetSharedAlertDetails(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
            _mockAlertRepository.Verify(x => x.GetAlertDetails(It.IsAny<int>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetCompanyId(It.IsAny<int>()), Times.Never);
            _mockCompanyRepository.Verify(x => x.GetCompanyData(It.IsAny<int>()), Times.Never);
            _mockSharedAlertRepository.Verify(x => x.GetSharedAlertUsers(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            _mockSharedAlertRepository.Verify(x => x.GetSharedAlertDepartments(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get shared alert details for company sharing type.  
        /// Expectation: Result should match with expected values. 
        /// </summary>
        [TestMethod]
        public void GetSharedAlertDetailsForCompanySharingTypeTest()
        {
            //Arrange
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(CompanySharingTypeAlertDetails);
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyData);

            //Act
            var actual = _target.GetSharedAlertDetails(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.AreEqual("test", actual.AlertName);
            Assert.IsNotNull(actual.CopyToItem);
            Assert.AreEqual(2, actual.CopyToItem.Count);
            Assert.AreEqual(false, actual.IsGovernmentCompany);
            Assert.AreEqual(false, actual.IsUniversity);
            Assert.AreEqual(true, actual.SendNotificationEmailToUser);
            Assert.AreEqual(true, actual.IsNoAlertsToOwner);
            Assert.AreEqual(SharingTypes.Company, actual.SharingType);
            Assert.IsNull(actual.SharingList);
            _mockSharedAlertRepository.Verify(x => x.GetSharedAlertUsers(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            _mockSharedAlertRepository.Verify(x => x.GetSharedAlertDepartments(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method is verifying, retrieval of alert data in edit mode. 
        /// Expectation: Response object should contain various information of saved alert data.
        /// </summary>
        [TestMethod]
        public void GetAlertInformationTest()
        {
            //Arrange
            var alertDTO = new AlertDTO
            {
                Name = "Test",
                Remarks = "This is tested",
                SendAlertEmail = true,
                IsSeparateCC = false,
                SearchType = SearchType.DocumentBrowserWithBron,
                SearchInfo = "<all><PBSelectedNodes><![CDATA[175,100]]></PBSelectedNodes><PBBron><![CDATA[ñOverheid.nlñRechtspraak.nlñ]]></PBBron></all>",
                Frequency = AlertFrequency.Intraday,
            };
            var myDict = new Dictionary<long, string>
            {
                {1, "SubDossier-1"}
            };
            var dossierAlertMappingDetails = new List<DossierAlertMappingDetails>
            {
                new DossierAlertMappingDetails
                {
                    DossierId = 1,DossierName = "Tested", SubDossiers = myDict
                }
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertDetailByAlertIdAndUserId(It.IsAny<int>(), It.IsAny<int>())).Returns(alertDTO);
            _mockAlertInformationProvider.Setup(x => x.GetDossierAlertMapping(It.IsAny<int>(), It.IsAny<int>())).Returns(dossierAlertMappingDetails);
            _mockAlertInformationProvider.Setup(x => x.GetAlertSearchInformation(It.IsAny<string>(), It.IsAny<string>())).Returns(new Dictionary<string, ICollection<string>> { { Core.Common.Constants.AlertSearchInformation.Sources, new List<string> { "recht", "wet" } } });
            _mockDossierRepository.Setup(x => x.GetDossiers(It.IsAny<int>())).Returns(myDict);

            //Act
            var actual = _target.GetAlertInformation(1, 1, true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test get awareness list method when null request. 
        /// Expectation: Result should be empty.
        /// </summary>
        [TestMethod]
        public void GetAwarenessListNullRequestTest()
        {
            //Act
            var actual = _target.GetAwarenessList(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            Assert.AreEqual(0, actual.AwarenessItems.Count);
            Assert.AreEqual(0, actual.Navigation.Count);
        }

        /// <summary>
        /// Scenario: Test get awareness list method when awareness list not found. 
        /// Expectation: The result should not found awareness list.
        /// </summary>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void GetAwarenessListNotFoundTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertListing(It.IsAny<AlertOverviewCriteria>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });

            //Act
            var actual = _target.GetAwarenessList(AwarenessListRequest);

            //Assert
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            Assert.AreEqual(0, actual.AwarenessItems.Count);
            Assert.AreEqual(1, actual.Navigation.Count);
            Assert.AreEqual(4, actual.Navigation.ElementAt(0).AwarenessNavigationItems.Count);
        }

        /// <summary>
        /// Scenario: Test method to get the awareness list test.
        /// Expectation: Result should match with expected values. 
        /// </summary>
        [TestMethod]
        public void GetAwarenessListTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertListing(It.IsAny<AlertOverviewCriteria>())).Returns(AlertList);

            //Act
            var actual = _target.GetAwarenessList(AwarenessListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(63, actual.Count);
            Assert.AreEqual(5, actual.AwarenessItems.Count);
            Assert.AreEqual("*", actual.AwarenessItems.ElementAt(0).Name);
            Assert.AreEqual("ALERT", actual.AwarenessItems.ElementAt(0).ItemType);
            Assert.AreEqual(9719, actual.AwarenessItems.ElementAt(0).Id);
            Assert.AreEqual("basic search", actual.AwarenessItems.ElementAt(0).SearchType);
            Assert.AreEqual(6, actual.Navigation.Count);
            Assert.AreEqual(4, actual.Navigation.ElementAt(0).AwarenessNavigationItems.Count);
            Assert.AreEqual("Types_Of_Alerting", actual.Navigation.ElementAt(0).Name);
            Assert.AreEqual("PERSONAL_FILTERS", actual.Navigation.ElementAt(0).AwarenessNavigationItems.ElementAt(0).Name);
            Assert.AreEqual("FIXFILTER", actual.Navigation.ElementAt(0).AwarenessNavigationItems.ElementAt(0).NavigationType);
            Assert.AreEqual("CUSTOM_FILTER", actual.Navigation.ElementAt(0).AwarenessNavigationItems.ElementAt(0).Value);
        }

        /// <summary>
        /// Scenario: Test method to get the awareness list with search text test.
        /// Expectation: Result should match with expected values. 
        /// </summary>
        [TestMethod]
        public void GetAwarenessListWithSearchTextTest()
        {
            //Arrange
            var request = AwarenessListRequest;
            request.SearchText = "*";
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertListing(It.IsAny<AlertOverviewCriteria>())).Returns(AlertList);

            //Act
            var actual = _target.GetAwarenessList(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(63, actual.Count);
            Assert.AreEqual(5, actual.AwarenessItems.Count);
            Assert.AreEqual(5, actual.Navigation.Count);
        }

        /// <summary>
        /// Scenario: Test method to get the awareness list with email navigation type test.
        /// Expectation: Result should match with expected values. 
        /// </summary>
        [TestMethod]
        public void GetAwarenessListWithEmailNavigationTypeTest()
        {
            //Arrange
            var request = AwarenessListRequest;
            request.NavigationFilters.AddRange(AwarenessNavigationItemList);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertListing(It.IsAny<AlertOverviewCriteria>())).Returns(AlertList);

            //Act
            var actual = _target.GetAwarenessList(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(63, actual.Count);
            Assert.AreEqual(5, actual.AwarenessItems.Count);
            Assert.AreEqual(5, actual.Navigation.Count);
        }

        /// <summary>
        /// Scenario: Test method to get the awareness list with share to navigation type test.
        /// Expectation: Result should match with expected values. 
        /// </summary>
        [TestMethod]
        public void GetAwarenessListWithShareToNavigationTypeTest()
        {
            //Arrange
            var request = AwarenessListRequest;
            request.NavigationFilters.AddRange(AwarenessNavigationSharedItems);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertListing(It.IsAny<AlertOverviewCriteria>())).Returns(AlertList);

            //Act
            var actual = _target.GetAwarenessList(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(63, actual.Count);
            Assert.AreEqual(5, actual.AwarenessItems.Count);
            Assert.AreEqual(5, actual.Navigation.Count);
        }

        /// <summary>
        /// Scenario: Test method to get the awareness list with sharing type navigation type test.
        /// Expectation: Result should match with expected values. 
        /// </summary>
        [TestMethod]
        public void GetAwarenessListWithSharingTypeNavigationTypeTest()
        {
            //Arrange
            var request = AwarenessListRequest;
            request.NavigationFilters.AddRange(AwarenessNavigationItemWithSharingType);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertListing(It.IsAny<AlertOverviewCriteria>())).Returns(AlertList);

            //Act
            var actual = _target.GetAwarenessList(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(63, actual.Count);
            Assert.AreEqual(5, actual.AwarenessItems.Count);
            Assert.AreEqual(5, actual.Navigation.Count);
        }

        /// <summary>
        /// Scenario: Test method to get the awareness list with tag navigation type test.
        /// Expectation: Result should match with expected values. 
        /// </summary>
        [TestMethod]
        public void GetAwarenessListWithTagNavigationTypeTest()
        {
            //Arrange
            var request = AwarenessListRequest;
            request.NavigationFilters.AddRange(AwarenessNavigationTagItems);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertListing(It.IsAny<AlertOverviewCriteria>())).Returns(AlertList);

            //Act
            var actual = _target.GetAwarenessList(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(63, actual.Count);
            Assert.AreEqual(5, actual.AwarenessItems.Count);
            Assert.AreEqual(5, actual.Navigation.Count);
        }

        /// <summary>
        /// Scenario: Test method to get the awareness list with owner navigation type test.
        /// Expectation: Result should match with expected values. 
        /// </summary>
        [TestMethod]
        public void GetAwarenessListWithOwnerNavigationTypeTest()
        {
            //Arrange
            var request = AwarenessListRequest;
            request.NavigationFilters.AddRange(AwarenessNavigationOwnerItems);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertListing(It.IsAny<AlertOverviewCriteria>())).Returns(AlertOwnerList);

            //Act
            var actual = _target.GetAwarenessList(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.AwarenessItems.Count);
            Assert.AreEqual(5, actual.Navigation.Count);
        }

        /// <summary>
        /// Scenario: Test method to get the awareness list with home page alert fix filter type test.
        /// Expectation: Result should match with expected values. 
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "HomePage")]
        [TestMethod]
        public void GetAwarenessListWithHomePageAlertFixFilterTypeTest()
        {
            //Arrange
            var request = AwarenessListRequest;
            request.NavigationFilters.AddRange(AwarenessNavigationHomepageItems);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertListing(It.IsAny<AlertOverviewCriteria>())).Returns(AlertList);

            //Act
            var actual = _target.GetAwarenessList(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(63, actual.Count);
            Assert.AreEqual(5, actual.AwarenessItems.Count);
            Assert.AreEqual(5, actual.Navigation.Count);
        }

        /// <summary>
        /// Scenario: Test method to get the awareness list with newsletter alert fix filter type test.
        /// Expectation: Result should match with expected values. 
        /// </summary>
        [TestMethod]
        public void GetAwarenessListWithNewsletterAlertFixFilterTypeTest()
        {
            //Arrange
            var request = AwarenessListRequest;
            request.NavigationFilters.AddRange(AwarenessNavigationNewsletterItems);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertListing(It.IsAny<AlertOverviewCriteria>())).Returns(AlertList);

            //Act
            var actual = _target.GetAwarenessList(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(63, actual.Count);
            Assert.AreEqual(5, actual.AwarenessItems.Count);
            Assert.AreEqual(5, actual.Navigation.Count);
        }

        /// <summary>
        /// Scenario: Test method to authenticate the alert request.
        /// Expectation: Result should not be null and return success status.
        /// </summary>
        [TestMethod]
        public void AuthenticateAlertReplaySuccessTest()
        {
            //Arrange
            var requestData = new AuthenticateAlertReplayRequest
            {
                ViewId = "dd6bd005-8627-4b22-8389-4763f3d1b67b",
                UserId = 115586,
                CompanyId = 2
            };
            requestData.UserRoles.AddRange(new List<string> { "ROLE_LI_ADMIN", "ROLE_COMPANY_ADMIN" });
            _mockAlertInformationProvider.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(12452);
            _mockAlertRepository.Setup(x => x.GetAlertInformationForAuthenticateAlertReplay(It.IsAny<int>())).Returns(GetAlertReplayData());
            _mockAlertRepository.Setup(x => x.GetCompanyIdByAlert(It.IsAny<int>())).Returns(2);
            _mockDossierRepository.Setup(x => x.IsDossierCollectionType(It.IsAny<long>())).Returns(true);

            //Act
            var actual = _target.AuthenticateAlertReplay(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method is verifying not found response when no alertId found based on viewId.
        /// Expectation: Result should be not be null and return the expected status.
        /// </summary>
        [TestMethod]
        public void AuthenticateAlertReplayNotFoundTest()
        {
            //Arrange
            var requestData = new AuthenticateAlertReplayRequest
            {
                ViewId = "dd6bd005-8627-4b22-8389-4763f3d1b67b",
                UserId = 115586,
                CompanyId = 2
            };
            requestData.UserRoles.AddRange(new List<string> { "ROLE_LI_ADMIN", "ROLE_COMPANY_ADMIN" });
            _mockAlertInformationProvider.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns((int?)null);

            //Act
            var actual = _target.AuthenticateAlertReplay(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method is verifying accessibility of user.
        /// Expectation: Result should not be null and return the expected status.
        /// </summary>
        [TestMethod]
        public void AuthenticateAlertReplayNoAccessTest()
        {
            //Arrange
            var requestData = new AuthenticateAlertReplayRequest
            {
                ViewId = "dd6bd005-8627-4b22-8389-4763f3d1b67b",
                UserId = 115586,
                CompanyId = 1
            };
            requestData.UserRoles.AddRange(new List<string> { "ROLE_COMPANY_ADMIN" });
            _mockAlertInformationProvider.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(12452);
            _mockAlertRepository.Setup(x => x.GetAlertInformationForAuthenticateAlertReplay(It.IsAny<int>())).Returns(GetAlertReplayData());

            //Act
            var actual = _target.AuthenticateAlertReplay(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method to authenticate the alert request with no company.
        /// Expectation: Result should not be null and return success status.
        /// </summary>
        [TestMethod]
        public void AuthenticateAlertReplaySuccessWithNoCompanyTest()
        {
            //Arrange
            var requestData = new AuthenticateAlertReplayRequest
            {
                ViewId = "dd6bd005-8627-4b22-8389-4763f3d1b67b",
                UserId = 115586,
                CompanyId = 0
            };
            requestData.UserRoles.AddRange(new List<string> { "ROLE_COMPANY_ADMIN" });
            _mockAlertInformationProvider.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(12452);
            _mockAlertRepository.Setup(x => x.GetAlertInformationForAuthenticateAlertReplay(It.IsAny<int>())).Returns(GetAlertReplayDataForDossierAlert());
            _mockAlertRepository.Setup(x => x.GetCompanyIdByAlert(It.IsAny<int>())).Returns(2);
            _mockDossierRepository.Setup(x => x.IsDossierCollectionType(It.IsAny<long>())).Returns(true);

            //Act
            var actual = _target.AuthenticateAlertReplay(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method to authenticate the alert request when no alert information found.
        /// Expectation: Result should be not be null and return the expected status.
        /// </summary>
        [TestMethod]
        public void AuthenticateAlertReplayAlertInformationNotFoundTest()
        {
            //Arrange
            var requestData = new AuthenticateAlertReplayRequest
            {
                ViewId = "dd6bd005-8627-4b22-8389-4763f3d1b67b",
                UserId = 115586,
                CompanyId = 2
            };
            requestData.UserRoles.AddRange(new List<string> { "ROLE_LI_ADMIN", "ROLE_COMPANY_ADMIN" });
            _mockAlertInformationProvider.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(12452);

            //Act
            var actual = _target.AuthenticateAlertReplay(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method is verifying accessibility of user with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void AuthenticateAlertReplayNullRequestTest()
        {
            //Act
            var actual = _target.AuthenticateAlertReplay(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method is verifying, retrieval of alert details. 
        /// Expectation: Response object should contain various information of alert details.
        /// </summary>
        [TestMethod]
        public void GetAlertSearchProfileDetailsTest()
        {
            //Arrange
            const int alertId = 1;
            const int userId = 1;

            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), new List<int> { alertId }, It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertSearchProfileDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertSearchProfile);
            _mockAlertPreSelectionProfileMappingRepository.Setup(x => x.GetCustomFilterIds(It.IsAny<int>())).Returns(new List<int> { 1 });

            //Act
            var actual = _target.GetAlertSearchProfileDetails(alertId, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchType.Comprehensive, actual.SearchType);
            Assert.AreEqual("*cmp", actual.SearchText);
            Assert.IsTrue(actual.IsBooleanWildcardSearch);
        }

        /// <summary>
        /// Scenario: Test method is verifying, retrieval of alert details. 
        /// Expectation: Response should be null as alert data is not available in data base.
        /// </summary>
        [TestMethod]
        public void AlertSearchProfileNullResponseTest()
        {
            //Arrange
            const int alertId = 1;
            const int userId = 1;
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), new List<int> { alertId }, It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertSearchProfileDetails(It.IsAny<int>(), It.IsAny<int>())).Returns((AlertDTO)null);

            //Act
            var actual = _target.GetAlertSearchProfileDetails(alertId, userId);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to get user's alert list based on secondary search text. 
        /// Expectation: Result should not be null and return all alert names as per user's input.
        /// </summary>
        [TestMethod]
        public void GetAlertNamesSuccessTest()
        {
            //Arrange
            const string searchText = "Ale";
            const int userId = 115586;
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertNames(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(AlertNamesList);

            //Act
            var actual = _target.GetAlertNames(searchText, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method is verifying empty list response when no alerts found.
        /// Expectation: Result should be empty list as no alert data found in database.
        /// </summary>
        [TestMethod]
        public void GetAlertNamesNotFoundTest()
        {
            //Arrange
            const string searchText = "NK";
            const int userId = 115586;
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertNames(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string>());

            //Act
            var actual = _target.GetAlertNames(searchText, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method is verifying empty list response when search text is empty.  
        /// Expectation: Result should be empty list.
        /// </summary> 
        [TestMethod]
        public void GetAlertNamesWhenSearchTestAsNullTest()
        {
            //Arrange
            const string searchText = null;
            const int userId = 115586;
            _mockAlertRepository.Setup(x => x.GetAlertNames(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(It.IsAny<List<string>>());

            //Act
            var actual = _target.GetAlertNames(searchText, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Set alert details method test.
        /// Expectation: Sets alert details.
        /// </summary>
        [TestMethod]
        public void SetAlertDetailsTest()
        {
            //Act
            var actual = _target.SetAlertDetails(SearchType.Dossier, AlertSearchInformation, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(7, actual.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the alert ids list.
        /// </summary>
        /// <value>
        /// The alert ids list.
        /// </value>
        private static List<int> AlertIdsList
        {
            get
            {
                var list = new List<int> { 9519, 9524 };
                return list;
            }
        }

        /// <summary>
        /// Gets the alert data.
        /// </summary>
        /// <value>
        /// The alert data.
        /// </value>
        private static AlertDTO AlertData
        {
            get
            {
                var sharingInformation = new AlertDTO
                {
                    Type = 2501,
                    UserID = 114789,
                };
                return sharingInformation;
            }
        }

        /// <summary>
        /// Gets the basic search alert data.
        /// </summary>
        /// <returns>Returns alert data</returns>
        private static DataSet GetBasicSearchAlertData()
        {
            var data = new DataSet() { Locale = CultureInfo.InvariantCulture };
            var table = GetAlertStructure();
            var row = table.NewRow();
            row["Name"] = "Test Alert";
            row["SearchType"] = "basic search";
            row["SearchInfo"] = "<all><searchtext><![CDATA[recht]]></searchtext><SortBy>RELEVANCE_DESC</SortBy><BreadCrumb><![CDATA[Alle resultaten > Nederland/Rechtspraak > Tijdschriften > 2010-heden]]></BreadCrumb></all>";
            row["FilterQueries"] = "<filterqueries><query><fq><![CDATA[Jurisdiction_HF:1|010_Nederland|010_Rechtspraak]]></fq></query><query><fq><![CDATA[PublicationYearGroup:2010-heden]]></fq></query><query><fq><![CDATA[Source_HF:0|200_Tijdschriften]]></fq></query><query><nofq><![CDATA[Source:NJ]]></nofq></query></filterqueries>";
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the alert structure.
        /// </summary>
        /// <returns>Returns alert data structure</returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataTable GetAlertStructure()
        {
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("UserID", typeof(int));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Remarks", typeof(string));
            table.Columns.Add("SearchType", typeof(string));
            table.Columns.Add("SaveDate", typeof(DateTime));
            table.Columns.Add("SearchInfo", typeof(string));
            table.Columns.Add("FilterQueries", typeof(string));
            table.Columns.Add("PastPreselectionprofileData", typeof(string));
            table.Columns.Add("IsExternalPreSelectionProfileUsed", typeof(bool));
            table.Columns.Add("SiteID", typeof(int));
            table.Columns.Add("Frequency", typeof(string));
            table.Columns.Add("LastSearchDate", typeof(DateTime));
            return table.Clone();
        }

        /// <summary>
        /// Gets the get alert details.
        /// </summary>
        /// <value>
        /// The get alert details.
        /// </value>
        private static AlertDTO GetAlertDetails => new AlertDTO
        {
            SearchType = SearchType.DocumentBrowserWithBron,
            SearchInfo = "<all><searchtext><![CDATA[recht]]></searchtext><SortBy>PUBLICATION_DATE_DESC</SortBy><BreadCrumb><![CDATA[Alle resultaten > Nederland/Rechtspraak > Tijdschriften > 2010-heden]]></BreadCrumb></all>"
        };

        /// <summary>
        /// Gets the alert request.
        /// </summary>
        /// <value>
        /// The alert request.
        /// </value>
        private static AlertRequest AlertRequest
        {
            get
            {
                var request = new AlertRequest
                {
                    UserId = 1,
                    Start = 1,
                    Rows = 10,
                    SearchText = string.Empty,
                    Sort = AlertSortOrder.Name
                };
                return request;
            }
        }

        /// <summary>
        /// Gets the get fillters.
        /// </summary>
        /// <value>
        /// The get fillters.
        /// </value>
        private static ICollection<string> GetFillters
        {
            get
            {
                var result = new List<string> { "Nederland/Verdragen", "Nederland/Rechtspraak, Gerechtshoven", "Europa/Overig, Niet geannoteerd, Grondrechten" };
                return result;
            }
        }

        /// <summary>
        /// Gets the alerts data.
        /// </summary>
        /// <returns>
        /// Returns Data set
        /// </returns>
        private static DataSet GetAlertsData()
        {
            var data = new DataSet() { Locale = CultureInfo.InvariantCulture };
            using (var alertTable = new DataTable("Alerts"))
            {
                alertTable.Locale = CultureInfo.InvariantCulture;
                alertTable.Columns.Add("Id", typeof(int));
                alertTable.Columns.Add("Name", typeof(string));
                alertTable.Columns.Add("SearchType", typeof(string));
                alertTable.Columns.Add("Shared", typeof(int));
                alertTable.Columns.Add("AlertsSent", typeof(int));
                alertTable.Columns.Add("SearchInfo", typeof(string));
                alertTable.Columns.Add("FilterQueries", typeof(string));
                alertTable.Columns.Add("DateCreated", typeof(DateTime));
                var alertRow = alertTable.NewRow();
                alertRow["Id"] = "1";
                alertRow["Name"] = "Test Alert";
                alertRow["SearchType"] = "basic search";
                alertRow["SearchInfo"] = "<all><ComprehensiveSearch><searchtext><![CDATA[*cmp]]></searchtext><Nottext><![CDATA[rd]]></Nottext><TitleText><![CDATA[*tlt]]></TitleText><CSAuthorText><![CDATA[*aut]]></CSAuthorText><IsExtended>False</IsExtended><SortBy>score</SortBy><BreadCrumb><![CDATA[Alle resultaten > Nederland/Officiële publicaties > Kamerstukken > Rijksoverheid]]></BreadCrumb><CSBreadcrumb><![CDATA[[{\"Filters\":[\"Jurisdiction_HF:1 | 010_Nederland | 020_Verdragen\"]},{\"Filters\":[\"Jurisdiction_HF:1 | 010_Nederland | 010_Rechtspraak\",\"IssuingInstitution_HF:0 | 002_Gerechtshoven\"]},{\"Filters\":[\"Jurisdiction_HF:1 | 015_Europa | 100_Overig\",\"Annotated:/*Niet geannoteerd*/False\",\"LawArea:Grondrechten\"]}]]]></CSBreadcrumb></ComprehensiveSearch></all>";
                alertRow["FilterQueries"] = "<filterqueries><query><fq><![CDATA[Jurisdiction_HF:1|010_Nederland|010_Rechtspraak]]></fq></query><query><fq><![CDATA[PublicationYearGroup:2010-heden]]></fq></query><query><fq><![CDATA[Source_HF:0|200_Tijdschriften]]></fq></query><query><nofq><![CDATA[Source:NJ]]></nofq></query></filterqueries>";
                alertRow["Shared"] = "10";
                alertRow["AlertsSent"] = "3";
                alertRow["DateCreated"] = "2010-01-01 00:00:00.000";
                alertTable.Rows.Add(alertRow);
                data.Tables.Add(alertTable);
            }

            using (var countTable = new DataTable("TotalAlerts"))
            {
                countTable.Locale = CultureInfo.InvariantCulture;
                countTable.Columns.Add("Count", typeof(int));
                var countRow = countTable.NewRow();
                countRow["Count"] = 1;
                countTable.Rows.Add(countRow);
                data.Tables.Add(countTable);
            }
            return data;
        }

        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <value>
        /// The alerts.
        /// </value>
        private static DataSet Alerts
        {
            get
            {
                var alerts = new DataSet("Alerts") { Locale = CultureInfo.InvariantCulture };
                using (var alert = new DataTable("Alert"))
                {
                    alert.Locale = CultureInfo.InvariantCulture;
                    alert.Clear();
                    alert.Columns.Add("ID", typeof(int));
                    alert.Columns.Add("UserID", typeof(int));
                    alert.Columns.Add("SaveDate", typeof(DateTime));
                    alert.Columns.Add("CriteriaModifiedOn", typeof(DateTime));
                    alert.Columns.Add("SearchType", typeof(string));
                    alert.Columns.Add("SearchInfo", typeof(string));
                    alert.Columns.Add("Name", typeof(string));
                    alert.Columns.Add("Type", typeof(int));
                    alert.Columns.Add("IsSeparateCC", typeof(bool));
                    var dataRow = alert.NewRow();
                    dataRow["ID"] = 11520;
                    dataRow["UserID"] = 113720;
                    dataRow["SaveDate"] = new DateTime(2017, 05, 17, 10, 05, 25);
                    dataRow["SearchType"] = "basic search";
                    dataRow["SearchInfo"] = "<all><searchtext><![CDATA[*]]></searchtext><SortBy>RELEVANCE_DESC</SortBy></all>";
                    dataRow["Name"] = "a12345";
                    dataRow["Type"] = 2501;
                    dataRow["IsSeparateCC"] = true;
                    alert.Rows.Add(dataRow);
                    alerts.Tables.Add(alert);
                }
                return alerts;
            }
        }

        /// <summary>
        /// Gets the library alert.
        /// </summary>
        /// <value>
        /// The library alert.
        /// </value>
        private static DataSet LibraryAlert
        {

            get
            {
                var alerts = new DataSet("Alerts") { Locale = CultureInfo.InvariantCulture };
                using (var alert = new DataTable("Alert"))
                {
                    alert.Locale = CultureInfo.InvariantCulture;
                    alert.Clear();
                    alert.Columns.Add("ID", typeof(int));
                    alert.Columns.Add("Name", typeof(string));
                    alert.Columns.Add("SearchType", typeof(string));
                    alert.Columns.Add("AlertsSent", typeof(int));
                    alert.Columns.Add("DateCreated", typeof(DateTime));
                    alert.Columns.Add("SaveDateSort", typeof(DateTime));
                    alert.Columns.Add("SearchInfo", typeof(string));
                    alert.Columns.Add("Shared", typeof(int));
                    alert.Columns.Add("FilterQueries", typeof(string));
                    alert.Columns.Add("Count", typeof(int));
                    var dataRow = alert.NewRow();
                    dataRow["ID"] = 11520;
                    dataRow["Name"] = "LA-1";
                    dataRow["SearchType"] = SearchType.Library;
                    dataRow["AlertsSent"] = 1;
                    dataRow["DateCreated"] = new DateTime(2019, 01, 01, 10, 05, 25);
                    dataRow["SaveDateSort"] = new DateTime(2019, 01, 01, 10, 05, 25);
                    dataRow["SearchInfo"] = "<all><searchtext><![CDATA[*]]></searchtext><SortBy>RELEVANCE_DESC</SortBy></all>";
                    dataRow["Shared"] = 0;
                    dataRow["FilterQueries"] = "<filterqueries />";
                    dataRow["Count"] = 0;
                    alert.Rows.Add(dataRow);
                    alerts.Tables.Add(alert);
                }
                return alerts;

            }

        }

        /// <summary>
        /// Gets the alert details.
        /// </summary>
        /// <value>
        /// The alert details.
        /// </value>
        private static AlertDTO AlertDetails => new AlertDTO
        {
            Name = "test",
            Type = SharingTypes.Private,
            SendNotification = true,
            NoAlertToOwner = true,
            CopyTo = "test@test.com;test1@test.com"
        };

        /// <summary>
        /// Gets the company sharing type alert details.
        /// </summary>
        /// <value>
        /// The company sharing type alert details.
        /// </value>
        private static AlertDTO CompanySharingTypeAlertDetails =>
            new AlertDTO
            {
                Name = "test",
                Type = SharingTypes.Company,
                SendNotification = true,
                NoAlertToOwner = true,
                CopyTo = "test@test.com;test1@test.com"
            };

        /// <summary>
        /// Gets the shared alert users.
        /// </summary>
        /// <value>
        /// The shared alert users.
        /// </value>
        private static ICollection<SharedAlertDTO> SharedAlertUsers =>
            new List<SharedAlertDTO>
            {
                new SharedAlertDTO
                {
                    UserID = 1,
                    Email = "test@test.com",
                    FullName = "test",
                    AccessRights = SharingAccessType.Read
                }
            };

        /// <summary>
        /// Gets the shared alert departments.
        /// </summary>
        /// <value>
        /// The shared alert departments.
        /// </value>
        private static DataSet SharedAlertDepartments
        {
            get
            {
                var detail = new DataSet("Detail") { Locale = CultureInfo.InvariantCulture };
                using (var data = new DataTable("Data"))
                {
                    data.Locale = CultureInfo.InvariantCulture;
                    data.Clear();
                    data.Columns.Add("DepartmentName", typeof(string));
                    data.Columns.Add("AccessRights", typeof(string));
                    var dataRow = data.NewRow();
                    dataRow["DepartmentName"] = "IT";
                    dataRow["AccessRights"] = SharingAccessType.Read;
                    data.Rows.Add(dataRow);
                    dataRow = data.NewRow();
                    dataRow["DepartmentName"] = "CS";
                    dataRow["AccessRights"] = SharingAccessType.Write;
                    data.Rows.Add(dataRow);
                    dataRow = data.NewRow();
                    dataRow["DepartmentName"] = DepartmentType.NoDepartmentv2;
                    dataRow["AccessRights"] = SharingAccessType.Read;
                    data.Rows.Add(dataRow);
                    detail.Tables.Add(data);
                }
                return detail;
            }
        }

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        private static CompanyDTO CompanyData =>
            new CompanyDTO
            {
                IsMailtoAdmins = true,
                Name = "HarshadTest",
                Contract_Start = new DateTime(2015, 06, 10, 00, 00, 00),
                Contract_End = new DateTime(2020, 01, 01, 00, 00, 00),
                SubscriptionType = null,
                CompanyType = "REGULAR",
                MaxUsers = 100
            };

        /// <summary>
        /// Gets the awareness list request.
        /// </summary>
        /// <value>
        /// The awareness list request.
        /// </value>
        private static AwarenessListRequest AwarenessListRequest => new AwarenessListRequest
        {
            UserId = 1,
            CompanyId = 1,
            PageNo = 1,
            PageSize = 10,
            SearchText = string.Empty,
            SortBy = AlertSortOrder.Name
        };

        /// <summary>
        /// Gets the alert list.
        /// </summary>
        /// <value>
        /// The alert list.
        /// </value>
        [SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode")]
        private static DataSet AlertList
        {
            get
            {
                var userCountData = new DataSet() { Locale = CultureInfo.InvariantCulture };
                userCountData.Locale = CultureInfo.InvariantCulture;
                using (var dataTable = new DataTable())
                {
                    dataTable.Locale = CultureInfo.InvariantCulture;
                    dataTable.Clear();
                    dataTable.Columns.Add("TypeName", typeof(string));
                    dataTable.Columns.Add("Total", typeof(int));
                    dataTable.Columns.Add("itemId", typeof(int));
                    var dataRow = dataTable.NewRow();
                    dataRow["TypeName"] = "";
                    dataRow["Total"] = 1;
                    dataRow["itemId"] = 2501;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["TypeName"] = "";
                    dataRow["Total"] = 3;
                    dataRow["itemId"] = 2502;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["TypeName"] = "";
                    dataRow["Total"] = 1;
                    dataRow["itemId"] = 2504;
                    dataTable.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable);
                }

                using (var dataTable1 = new DataTable())
                {
                    dataTable1.Locale = CultureInfo.InvariantCulture;
                    dataTable1.Clear();
                    dataTable1.Columns.Add("Share", typeof(string));
                    dataTable1.Columns.Add("Total", typeof(int));
                    var dataRow = dataTable1.NewRow();
                    dataRow["Share"] = SharingTypeName.NotShared;
                    dataRow["Total"] = 44;
                    dataTable1.Rows.Add(dataRow);
                    dataRow = dataTable1.NewRow();
                    dataRow["Share"] = SharingTypeName.SharedByMe;
                    dataRow["Total"] = 6;
                    dataTable1.Rows.Add(dataRow);
                    dataRow = dataTable1.NewRow();
                    dataRow["Share"] = SharingTypeName.SharedWithMe;
                    dataRow["Total"] = 13;
                    dataTable1.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable1);
                }

                using (var dataTable2 = new DataTable())
                {
                    dataTable2.Locale = CultureInfo.InvariantCulture;
                    dataTable2.Clear();
                    dataTable2.Columns.Add("ID", typeof(int));
                    dataTable2.Columns.Add("UserID", typeof(int));
                    dataTable2.Columns.Add("Name", typeof(string));
                    dataTable2.Columns.Add("SaveDate", typeof(DateTime));
                    dataTable2.Columns.Add("SaveDateSort", typeof(DateTime));
                    dataTable2.Columns.Add("EmailText", typeof(string));
                    dataTable2.Columns.Add("TypeName", typeof(string));
                    dataTable2.Columns.Add("ItemID", typeof(int));
                    dataTable2.Columns.Add("Share", typeof(string));
                    dataTable2.Columns.Add("Active", typeof(bool));
                    dataTable2.Columns.Add("SearchType", typeof(string));
                    dataTable2.Columns.Add("SendAlertEmail", typeof(bool));
                    dataTable2.Columns.Add("rownumber", typeof(int));
                    dataTable2.Columns.Add("LastSearchDate", typeof(DateTime));
                    dataTable2.Columns.Add("ResultCount", typeof(int));
                    dataTable2.Columns.Add("OwnerName", typeof(string));
                    var dataRow = dataTable2.NewRow();
                    dataRow["ID"] = 9719;
                    dataRow["UserID"] = 114734;
                    dataRow["Name"] = "*";
                    dataRow["SaveDate"] = new DateTime(2019, 10, 01, 05, 15, 34);
                    dataRow["SaveDateSort"] = new DateTime(2019, 10, 01, 05, 15, 34);
                    dataRow["EmailText"] = "NO";
                    dataRow["TypeName"] = "";
                    dataRow["ItemID"] = 2501;
                    dataRow["Share"] = SharingTypeName.NotShared;
                    dataRow["Active"] = 1;
                    dataRow["SearchType"] = "basic search";
                    dataRow["SendAlertEmail"] = 0;
                    dataRow["rownumber"] = 1;
                    dataRow["LastSearchDate"] = new DateTime(2019, 10, 01, 05, 15, 34);
                    dataRow["ResultCount"] = 0;
                    dataRow["OwnerName"] = "Monika Patel";
                    dataTable2.Rows.Add(dataRow);
                    dataRow = dataTable2.NewRow();
                    dataRow["ID"] = 9967;
                    dataRow["UserID"] = 1;
                    dataRow["Name"] = "*_AB_7109";
                    dataRow["SaveDate"] = new DateTime(2010, 10, 01, 05, 15, 34);
                    dataRow["SaveDateSort"] = new DateTime(2010, 10, 01, 05, 15, 34);
                    dataRow["EmailText"] = "YES";
                    dataRow["TypeName"] = "";
                    dataRow["ItemID"] = 2502;
                    dataRow["Share"] = SharingTypeName.SharedWithMe;
                    dataRow["Active"] = 1;
                    dataRow["SearchType"] = "basic search";
                    dataRow["SendAlertEmail"] = 1;
                    dataRow["rownumber"] = 2;
                    dataRow["LastSearchDate"] = new DateTime(2018, 10, 01, 05, 15, 34);
                    dataRow["ResultCount"] = 0;
                    dataRow["OwnerName"] = "LI Admin";
                    dataTable2.Rows.Add(dataRow);
                    dataRow = dataTable2.NewRow();
                    dataRow["ID"] = 9892;
                    dataRow["UserID"] = 114734;
                    dataRow["Name"] = "*OR Updates";
                    dataRow["SaveDate"] = new DateTime(2010, 10, 01, 05, 15, 34);
                    dataRow["SaveDateSort"] = new DateTime(2010, 10, 01, 05, 15, 34);
                    dataRow["EmailText"] = "YES";
                    dataRow["TypeName"] = "";
                    dataRow["ItemID"] = 2502;
                    dataRow["Share"] = SharingTypeName.SharedByMe;
                    dataRow["Active"] = 1;
                    dataRow["SearchType"] = "DocumentBrowserWithBron";
                    dataRow["SendAlertEmail"] = 1;
                    dataRow["rownumber"] = 2;
                    dataRow["LastSearchDate"] = new DateTime(2010, 10, 01, 05, 15, 34);
                    dataRow["ResultCount"] = 1;
                    dataRow["OwnerName"] = "Monika Patel";
                    dataTable2.Rows.Add(dataRow);
                    dataRow = dataTable2.NewRow();
                    dataRow["ID"] = 9892;
                    dataRow["UserID"] = 11109;
                    dataRow["Name"] = "All CC";
                    dataRow["SaveDate"] = new DateTime(2010, 10, 01, 05, 15, 34);
                    dataRow["SaveDateSort"] = new DateTime(2010, 10, 01, 05, 15, 34);
                    dataRow["EmailText"] = "YES";
                    dataRow["TypeName"] = "";
                    dataRow["ItemID"] = 2502;
                    dataRow["Share"] = SharingTypeName.SharedWithMe;
                    dataRow["Active"] = 1;
                    dataRow["SearchType"] = "current content";
                    dataRow["SendAlertEmail"] = 1;
                    dataRow["rownumber"] = 2;
                    dataRow["LastSearchDate"] = new DateTime(2010, 10, 01, 05, 15, 34);
                    dataRow["ResultCount"] = 1;
                    dataRow["OwnerName"] = "Jainik Patel";
                    dataTable2.Rows.Add(dataRow);
                    dataRow = dataTable2.NewRow();
                    dataRow["ID"] = 11527;
                    dataRow["UserID"] = 115087;
                    dataRow["Name"] = "ALERT J!";
                    dataRow["SaveDate"] = new DateTime(2019, 10, 01, 05, 15, 34);
                    dataRow["SaveDateSort"] = new DateTime(2019, 10, 01, 05, 15, 34);
                    dataRow["EmailText"] = "YES";
                    dataRow["TypeName"] = "";
                    dataRow["ItemID"] = 2504;
                    dataRow["Share"] = SharingTypeName.SharedWithMe;
                    dataRow["Active"] = 1;
                    dataRow["SearchType"] = "Dossiers";
                    dataRow["SendAlertEmail"] = 1;
                    dataRow["rownumber"] = 2;
                    dataRow["LastSearchDate"] = new DateTime(2010, 10, 01, 05, 15, 34);
                    dataRow["ResultCount"] = 0;
                    dataRow["OwnerName"] = "LEGI-7726";
                    dataTable2.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable2);
                }

                using (var dataTable3 = new DataTable())
                {
                    dataTable3.Locale = CultureInfo.InvariantCulture;
                    dataTable3.Clear();
                    dataTable3.Columns.Add("Total", typeof(int));
                    dataTable3.Columns.Add("SendAlertEmail", typeof(bool));
                    var dataRow = dataTable3.NewRow();
                    dataRow["Total"] = 11;
                    dataRow["SendAlertEmail"] = false;
                    dataTable3.Rows.Add(dataRow);
                    dataRow = dataTable3.NewRow();
                    dataRow["Total"] = 52;
                    dataRow["SendAlertEmail"] = true;
                    dataTable3.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable3);
                }

                using (var dataTable4 = new DataTable())
                {
                    dataTable4.Locale = CultureInfo.InvariantCulture;
                    dataTable4.Clear();
                    dataTable4.Columns.Add("ID", typeof(int));
                    dataTable4.Columns.Add("Name", typeof(string));
                    dataTable4.Columns.Add("Total", typeof(int));
                    dataTable4.Columns.Add("Type", typeof(string));
                    var dataRow = dataTable4.NewRow();
                    dataRow["ID"] = 223;
                    dataRow["Name"] = "tag 20";
                    dataRow["Total"] = 1;
                    dataRow["Type"] = AlertNavigationType.Tag;
                    dataTable4.Rows.Add(dataRow);
                    dataRow = dataTable4.NewRow();
                    dataRow["ID"] = 329;
                    dataRow["Name"] = "Test-Tag";
                    dataRow["Total"] = 2;
                    dataRow["Type"] = AlertNavigationType.Tag;
                    dataTable4.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable4);
                }

                using (var dataTable5 = new DataTable())
                {
                    dataTable5.Locale = CultureInfo.InvariantCulture;
                    dataTable5.Clear();
                    dataTable5.Columns.Add("ID", typeof(int));
                    dataTable5.Columns.Add("Name", typeof(string));
                    dataTable5.Columns.Add("Total", typeof(int));
                    dataTable5.Columns.Add("Type", typeof(string));
                    var dataRow = dataTable5.NewRow();
                    dataRow["ID"] = 1;
                    dataRow["Name"] = "LI Admin";
                    dataRow["Total"] = 3;
                    dataRow["Type"] = AlertNavigationType.Owner;
                    dataTable5.Rows.Add(dataRow);
                    dataRow = dataTable5.NewRow();
                    dataRow["ID"] = 11109;
                    dataRow["Name"] = "Jaimin Patel";
                    dataRow["Total"] = 5;
                    dataRow["Type"] = AlertNavigationType.Owner;
                    dataTable5.Rows.Add(dataRow);
                    dataRow = dataTable5.NewRow();
                    dataRow["ID"] = 114734;
                    dataRow["Name"] = "Monika Patel";
                    dataRow["Total"] = 51;
                    dataRow["Type"] = AlertNavigationType.Owner;
                    dataTable5.Rows.Add(dataRow);
                    dataRow = dataTable5.NewRow();
                    dataRow["ID"] = 115087;
                    dataRow["Name"] = "Jainik Patel";
                    dataRow["Total"] = 3;
                    dataRow["Type"] = AlertNavigationType.Owner;
                    dataTable5.Rows.Add(dataRow);
                    dataRow = dataTable5.NewRow();
                    dataRow["ID"] = 115320;
                    dataRow["Name"] = "LEGI-7726";
                    dataRow["Total"] = 1;
                    dataRow["Type"] = AlertNavigationType.Owner;
                    dataTable5.Rows.Add(dataRow);
                    dataRow = dataTable5.NewRow();
                    dataRow["ID"] = 329;
                    dataRow["Name"] = "Test-Tag";
                    dataRow["Total"] = 2;
                    dataRow["Type"] = AlertNavigationType.Owner;
                    dataTable5.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable5);
                }
                return userCountData;
            }
        }

        /// <summary>
        /// Gets the awareness navigation item list.
        /// </summary>
        /// <value>
        /// The awareness navigation item list.
        /// </value>
        public static ICollection<AwarenessNavigationItem> AwarenessNavigationItemList => new List<AwarenessNavigationItem>
        {
            AwarenessNavigationItemAsEmailNavigationType
        };

        /// <summary>
        /// Gets the type of the awareness navigation item as email navigation.
        /// </summary>
        /// <value>
        /// The type of the awareness navigation item as email navigation.
        /// </value>
        public static AwarenessNavigationItem AwarenessNavigationItemAsEmailNavigationType => new AwarenessNavigationItem
        {
            NavigationType = AlertNavigationType.Email,
            Name = "Nee",
            Count = 2,
            Value = "False"
        };

        /// <summary>
        /// Gets the awareness navigation shared items.
        /// </summary>
        /// <value>
        /// The awareness navigation shared items.
        /// </value>
        public static ICollection<AwarenessNavigationItem> AwarenessNavigationSharedItems => new List<AwarenessNavigationItem>
        {
            AwarenessNavigationItemResponseAsSharedByMeValue,
            AwarenessNavigationItemResponseAsNotSharedValue
        };

        /// <summary>
        /// Gets the awareness navigation item response1.
        /// </summary>
        /// <value>
        /// The awareness navigation item response1.
        /// </value>
        public static AwarenessNavigationItem AwarenessNavigationItemResponseAsSharedByMeValue => new AwarenessNavigationItem
        {
            NavigationType = AlertNavigationType.ShareTo,
            Name = SharingTypeName.SharedByMe,
            Count = 1,
            Value = SharingTypeName.SharedByMe
        };

        /// <summary>
        /// Gets the awareness navigation item response2.
        /// </summary>
        /// <value>
        /// The awareness navigation item response2.
        /// </value>
        public static AwarenessNavigationItem AwarenessNavigationItemResponseAsNotSharedValue => new AwarenessNavigationItem
        {
            NavigationType = AlertNavigationType.ShareTo,
            Name = SharingTypeName.NotShared,
            Count = 1,
            Value = SharingTypeName.NotShared
        };

        /// <summary>
        /// Gets the type of the awareness navigation item with sharing.
        /// </summary>
        /// <value>
        /// The type of the awareness navigation item with sharing.
        /// </value>
        public static ICollection<AwarenessNavigationItem> AwarenessNavigationItemWithSharingType => new List<AwarenessNavigationItem>
        {
            AwarenessNavigationItemWithPrivateSharingType,
            AwarenessNavigationItemWithGroupSharingType,
            AwarenessNavigationItemWithCompanyLevelSharingType
        };

        /// <summary>
        /// Gets the type of the awareness navigation item with private sharing.
        /// </summary>
        /// <value>
        /// The type of the awareness navigation item with private sharing.
        /// </value>
        public static AwarenessNavigationItem AwarenessNavigationItemWithPrivateSharingType => new AwarenessNavigationItem
        {
            NavigationType = AlertNavigationType.SharingType,
            Name = SharingTypeName.Private,
            Count = 1,
            Value = SharingTypes.Private.ToString(CultureInfo.InvariantCulture)
        };


        /// <summary>
        /// Gets the type of the awareness navigation item with group sharing.
        /// </summary>
        /// <value>
        /// The type of the awareness navigation item with group sharing.
        /// </value>
        public static AwarenessNavigationItem AwarenessNavigationItemWithGroupSharingType => new AwarenessNavigationItem
        {
            NavigationType = AlertNavigationType.SharingType,
            Name = SharingTypeName.Group,
            Count = 1,
            Value = SharingTypes.Group.ToString(CultureInfo.InvariantCulture)
        };

        /// <summary>
        /// Gets the type of the awareness navigation item with company level sharing.
        /// </summary>
        /// <value>
        /// The type of the awareness navigation item with company level sharing.
        /// </value>
        public static AwarenessNavigationItem AwarenessNavigationItemWithCompanyLevelSharingType => new AwarenessNavigationItem
        {
            NavigationType = AlertNavigationType.SharingType,
            Name = SharingTypeName.Company,
            Count = 1,
            Value = SharingTypes.Company.ToString(CultureInfo.InvariantCulture)
        };

        /// <summary>
        /// Gets the awareness navigation owner items.
        /// </summary>
        /// <value>
        /// The awareness navigation owner items.
        /// </value>
        public static ICollection<AwarenessNavigationItem> AwarenessNavigationOwnerItems => new List<AwarenessNavigationItem>
        {
            AwarenessNavigationItemResponseAsOwnerValue
        };

        /// <summary>
        /// Gets the awareness navigation item response as owner value.
        /// </summary>
        /// <value>
        /// The awareness navigation item response as owner value.
        /// </value>
        public static AwarenessNavigationItem AwarenessNavigationItemResponseAsOwnerValue => new AwarenessNavigationItem
        {
            NavigationType = AlertNavigationType.Owner,
            Name = "Monika Patel",
            Count = 1,
            Value = 114734.ToString(CultureInfo.InvariantCulture)
        };

        /// <summary>
        /// Gets the alert owner list.
        /// </summary>
        /// <value>
        /// The alert owner list.
        /// </value>
        private static DataSet AlertOwnerList
        {
            get
            {
                var userCountData = new DataSet() { Locale = CultureInfo.InvariantCulture };
                using (var dataTable = new DataTable())
                {
                    dataTable.Locale = CultureInfo.InvariantCulture;
                    dataTable.Clear();
                    dataTable.Columns.Add("TypeName", typeof(string));
                    dataTable.Columns.Add("Total", typeof(int));
                    dataTable.Columns.Add("itemId", typeof(int));
                    var dataRow = dataTable.NewRow();
                    dataRow["TypeName"] = "";
                    dataRow["Total"] = 1;
                    dataRow["itemId"] = 2501;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["TypeName"] = "";
                    dataRow["Total"] = 3;
                    dataRow["itemId"] = 2502;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["TypeName"] = "";
                    dataRow["Total"] = 1;
                    dataRow["itemId"] = 2504;
                    dataTable.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable);
                }

                using (var dataTable1 = new DataTable())
                {
                    dataTable1.Locale = CultureInfo.InvariantCulture;
                    dataTable1.Clear();
                    dataTable1.Columns.Add("Share", typeof(string));
                    dataTable1.Columns.Add("Total", typeof(int));
                    var dataRow = dataTable1.NewRow();
                    dataRow["Share"] = SharingTypeName.NotShared;
                    dataRow["Total"] = 0;
                    dataTable1.Rows.Add(dataRow);
                    dataRow = dataTable1.NewRow();
                    dataRow["Share"] = SharingTypeName.SharedByMe;
                    dataRow["Total"] = 1;
                    dataTable1.Rows.Add(dataRow);
                    dataRow = dataTable1.NewRow();
                    dataRow["Share"] = SharingTypeName.SharedWithMe;
                    dataRow["Total"] = 1;
                    dataTable1.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable1);
                }

                using (var dataTable2 = new DataTable())
                {
                    dataTable2.Locale = CultureInfo.InvariantCulture;
                    dataTable2.Clear();
                    dataTable2.Columns.Add("ID", typeof(int));
                    dataTable2.Columns.Add("UserID", typeof(int));
                    dataTable2.Columns.Add("Name", typeof(string));
                    dataTable2.Columns.Add("SaveDate", typeof(DateTime));
                    dataTable2.Columns.Add("SaveDateSort", typeof(DateTime));
                    dataTable2.Columns.Add("EmailText", typeof(string));
                    dataTable2.Columns.Add("TypeName", typeof(string));
                    dataTable2.Columns.Add("ItemID", typeof(int));
                    dataTable2.Columns.Add("Share", typeof(string));
                    dataTable2.Columns.Add("Active", typeof(bool));
                    dataTable2.Columns.Add("SearchType", typeof(string));
                    dataTable2.Columns.Add("SendAlertEmail", typeof(bool));
                    dataTable2.Columns.Add("rownumber", typeof(int));
                    dataTable2.Columns.Add("LastSearchDate", typeof(DateTime));
                    dataTable2.Columns.Add("ResultCount", typeof(int));
                    dataTable2.Columns.Add("OwnerName", typeof(string));
                    var dataRow = dataTable2.NewRow();
                    dataRow["ID"] = 9719;
                    dataRow["UserID"] = 114734;
                    dataRow["Name"] = "*";
                    dataRow["SaveDate"] = new DateTime(2019, 10, 01, 05, 15, 34);
                    dataRow["SaveDateSort"] = new DateTime(2019, 10, 01, 05, 15, 34);
                    dataRow["EmailText"] = "NO";
                    dataRow["TypeName"] = "";
                    dataRow["ItemID"] = 2501;
                    dataRow["Share"] = SharingTypeName.NotShared;
                    dataRow["Active"] = 1;
                    dataRow["SearchType"] = "basic search";
                    dataRow["SendAlertEmail"] = 0;
                    dataRow["rownumber"] = 1;
                    dataRow["LastSearchDate"] = new DateTime(2019, 10, 01, 05, 15, 34);
                    dataRow["ResultCount"] = 0;
                    dataRow["OwnerName"] = "Monika Patel";
                    dataTable2.Rows.Add(dataRow);
                    dataRow = dataTable2.NewRow();
                    dataRow["ID"] = 9892;
                    dataRow["UserID"] = 114734;
                    dataRow["Name"] = "*OR Updates";
                    dataRow["SaveDate"] = new DateTime(2010, 10, 01, 05, 15, 34);
                    dataRow["SaveDateSort"] = new DateTime(2010, 10, 01, 05, 15, 34);
                    dataRow["EmailText"] = "YES";
                    dataRow["TypeName"] = "";
                    dataRow["ItemID"] = 2502;
                    dataRow["Share"] = SharingTypeName.SharedByMe;
                    dataRow["Active"] = 1;
                    dataRow["SearchType"] = "DocumentBrowserWithBron";
                    dataRow["SendAlertEmail"] = 1;
                    dataRow["rownumber"] = 2;
                    dataRow["LastSearchDate"] = new DateTime(2010, 10, 01, 05, 15, 34);
                    dataRow["ResultCount"] = 1;
                    dataRow["OwnerName"] = "Monika Patel";
                    dataTable2.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable2);
                }

                using (var dataTable3 = new DataTable())
                {
                    dataTable3.Locale = CultureInfo.InvariantCulture;
                    dataTable3.Clear();
                    dataTable3.Columns.Add("Total", typeof(int));
                    dataTable3.Columns.Add("SendAlertEmail", typeof(bool));
                    var dataRow = dataTable3.NewRow();
                    dataRow["Total"] = 11;
                    dataRow["SendAlertEmail"] = false;
                    dataTable3.Rows.Add(dataRow);
                    dataRow = dataTable3.NewRow();
                    dataRow["Total"] = 52;
                    dataRow["SendAlertEmail"] = true;
                    dataTable3.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable3);
                }

                using (var dataTable4 = new DataTable())
                {
                    dataTable4.Locale = CultureInfo.InvariantCulture;
                    dataTable4.Clear();
                    dataTable4.Columns.Add("ID", typeof(int));
                    dataTable4.Columns.Add("Name", typeof(string));
                    dataTable4.Columns.Add("Total", typeof(int));
                    dataTable4.Columns.Add("Type", typeof(string));
                    var dataRow = dataTable4.NewRow();
                    dataRow["ID"] = 223;
                    dataRow["Name"] = "tag 20";
                    dataRow["Total"] = 1;
                    dataRow["Type"] = AlertNavigationType.Tag;
                    dataTable4.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable4);
                }

                using (var dataTable5 = new DataTable())
                {
                    dataTable5.Locale = CultureInfo.InvariantCulture;
                    dataTable5.Clear();
                    dataTable5.Columns.Add("ID", typeof(int));
                    dataTable5.Columns.Add("Name", typeof(string));
                    dataTable5.Columns.Add("Total", typeof(int));
                    dataTable5.Columns.Add("Type", typeof(string));
                    var dataRow = dataTable5.NewRow();
                    dataRow["ID"] = 114734;
                    dataRow["Name"] = "Monika Patel";
                    dataRow["Total"] = 51;
                    dataRow["Type"] = AlertNavigationType.Owner;
                    dataTable5.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable5);
                }
                return userCountData;
            }
        }

        /// <summary>
        /// Gets the awareness navigation tag items.
        /// </summary>
        /// <value>
        /// The awareness navigation tag items.
        /// </value>
        public static ICollection<AwarenessNavigationItem> AwarenessNavigationTagItems => new List<AwarenessNavigationItem>
        {
            AwarenessNavigationItemResponseAsTagValue
        };

        /// <summary>
        /// Gets the awareness navigation item response as tag value.
        /// </summary>
        /// <value>
        /// The awareness navigation item response as tag value.
        /// </value>
        public static AwarenessNavigationItem AwarenessNavigationItemResponseAsTagValue => new AwarenessNavigationItem
        {
            NavigationType = AlertNavigationType.Tag,
            Name = "tag 20",
            Count = 1,
            Value = 223.ToString(CultureInfo.InvariantCulture)
        };

        /// <summary>
        /// Gets the awareness navigation home page items.
        /// </summary>
        /// <value>
        /// The awareness navigation home page items.
        /// </value>
        public static ICollection<AwarenessNavigationItem> AwarenessNavigationHomepageItems => new List<AwarenessNavigationItem>
        {
            AwarenessNavigationItemResponseAsHomepageValue
        };

        /// <summary>
        /// Gets the awareness navigation item response as home page value.
        /// </summary>
        /// <value>
        /// The awareness navigation item response as home page value.
        /// </value>
        public static AwarenessNavigationItem AwarenessNavigationItemResponseAsHomepageValue => new AwarenessNavigationItem
        {
            Name = AwarenessFixFilterType.HomepageAlertDisplayText,
            Value = AwarenessFixFilterType.HomepageAlert,
            NavigationType = AlertNavigationType.FixFilter
        };

        /// <summary>
        /// Gets the awareness navigation newsletter items.
        /// </summary>
        /// <value>
        /// The awareness navigation newsletter items.
        /// </value>
        public static ICollection<AwarenessNavigationItem> AwarenessNavigationNewsletterItems => new List<AwarenessNavigationItem>
        {
            AwarenessNavigationItemResponseAsNewsletterValue
        };

        /// <summary>
        /// Gets the awareness navigation item response as newsletter value.
        /// </summary>
        /// <value>
        /// The awareness navigation item response as newsletter value.
        /// </value>
        public static AwarenessNavigationItem AwarenessNavigationItemResponseAsNewsletterValue => new AwarenessNavigationItem
        {
            Name = AwarenessFixFilterType.NewsletterDisplayText,
            Value = AwarenessFixFilterType.Newsletter,
            NavigationType = AlertNavigationType.FixFilter
        };

        /// <summary>
        /// Gets the alert replay data.
        /// </summary>
        /// <returns>Returns data set</returns>
        private static DataSet GetAlertReplayData()
        {
            var data = new DataSet() { Locale = CultureInfo.InvariantCulture };
            var table = GetAlertReplayStructure();
            var row = table.NewRow();
            row["SearchType"] = SearchType.Basic;
            row["CompID"] = "2";
            row["SearchInfo"] = "<all><SearchText></SearchText><DossierID>5470</DossierID><ClickedTagIDs></ClickedTagIDs><ExcludedTagIDs></ExcludedTagIDs><BreadCrumb><![CDATA[Alle dossiers > Alert Dossier 06-11-2018]]></BreadCrumb></all>";
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the alert replay structure.
        /// </summary>
        /// <returns>Returns alert replay data structure</returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataTable GetAlertReplayStructure()
        {
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("SearchType", typeof(string));
            table.Columns.Add("CompID", typeof(int));
            table.Columns.Add("SearchInfo", typeof(string));
            return table.Clone();
        }

        /// <summary>
        /// Gets the alert search profile.
        /// </summary>
        /// <value>
        /// The alert search profile.
        /// </value>
        private static AlertDTO AlertSearchProfile => new AlertDTO
        {
            SearchInfo = "<all><ComprehensiveSearch><searchtext><![CDATA[*cmp]]></searchtext><Nottext><![CDATA[rd]]></Nottext><TitleText><![CDATA[*tlt]]></TitleText><CSAuthorText><![CDATA[*aut]]></CSAuthorText><IsBooleanWildCard>True</IsBooleanWildCard><IsExtended>False</IsExtended><SortBy>score</SortBy><BreadCrumb><![CDATA[Alle resultaten > Nederland/Officiële publicaties > Kamerstukken > Rijksoverheid]]></BreadCrumb><CSBreadcrumb><![CDATA[[{\"Filters\":[\"Jurisdiction_HF:1 | 010_Nederland | 020_Verdragen\"]},{\"Filters\":[\"Jurisdiction_HF:1 | 010_Nederland | 010_Rechtspraak\",\"IssuingInstitution_HF:0 | 002_Gerechtshoven\"]},{\"Filters\":[\"Jurisdiction_HF:1 | 015_Europa | 100_Overig\",\"Annotated:/*Niet geannoteerd*/False\",\"LawArea:Grondrechten\"]}]]]></CSBreadcrumb></ComprehensiveSearch></all>",
            SearchType = SearchType.Comprehensive
        };

        /// <summary>
        /// Gets the alert names list.
        /// </summary>
        /// <value>
        /// The alert names list.
        /// </value>
        private static ICollection<string> AlertNamesList => new List<string> { "My Alert", "RechtAlert", "ALERT04092019" };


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
                    },
                    {
                        Core.Common.Constants.AlertSearchInformation.Filters, new List<string> { "Nederland/Rechtspraak" }
                    },
                    {
                        Core.Common.Constants.AlertSearchInformation.WithoutWords, new List<string> { "Nederland/Rechtspraak" }
                    },
                    {
                        Core.Common.Constants.AlertSearchInformation.Dossier, new List<string> { "dossier" }
                    }
                };
                return searchInformation;
            }
        }

        /// <summary>
        /// Gets the alert replay data for dossier alert.
        /// </summary>
        /// <returns>
        /// Returns alert replay data
        /// </returns>
        private static DataSet GetAlertReplayDataForDossierAlert()
        {
            var data = new DataSet() { Locale = CultureInfo.InvariantCulture };
            var table = GetAlertReplayStructure();
            var row = table.NewRow();
            row["SearchType"] = SearchType.Dossier;
            row["CompID"] = "2";
            row["SearchInfo"] = "<all><SearchText></SearchText><DossierID>5470</DossierID><ClickedTagIDs></ClickedTagIDs><ExcludedTagIDs></ExcludedTagIDs><BreadCrumb><![CDATA[Alle dossiers > Alert Dossier 06-11-2018]]></BreadCrumb></all>";
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        #endregion
    }
}
