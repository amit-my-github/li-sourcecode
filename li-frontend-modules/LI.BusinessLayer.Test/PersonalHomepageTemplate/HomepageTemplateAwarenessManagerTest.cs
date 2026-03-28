using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template awareness manager test class
    /// </summary>
    [TestClass]
    public class HomepageTemplateAwarenessManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageTemplateAwarenessManager _target;

        /// <summary>
        /// The mock homepage template awareness repository interface
        /// </summary>
        private Mock<IHomepageTemplateAwarenessRepository> _mockHomepageTemplateAwarenessRepository;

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
            _mockHomepageTemplateAwarenessRepository = new Mock<IHomepageTemplateAwarenessRepository>();
            _mockHomepageTemplateAwarenessRepository.SetupAllProperties();
            _target = new HomepageTemplateAwarenessManager(SubSiteCode.LegalIntelligence, _mockHomepageTemplateAwarenessRepository.Object)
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

        #region Test Data

        /// <summary>
        /// Gets the homepage template awareness list.
        /// </summary>
        /// <value>
        /// The homepage template awareness list.
        /// </value>
        private static List<HomepageTemplateAwarenessDTO> HomepageTemplateAwarenessList
        {
            get
            {
                var homepageTemplateAwarenessResponse = new List<HomepageTemplateAwarenessDTO>();
                var homepageTemplateAwareness = new HomepageTemplateAwarenessDTO
                {
                    Id = 12,
                    HomepageTemplateId = 2,
                    AwarenessName = "RechtAlert",
                    AwarenessId = 150,
                    AwarenessType = AwarenessFixFilterType.Alert
                };
                homepageTemplateAwarenessResponse.Add(homepageTemplateAwareness);
                homepageTemplateAwareness = new HomepageTemplateAwarenessDTO
                {
                    Id = 15,
                    HomepageTemplateId = 2,
                    AwarenessName = "GrondwetCrossRef",
                    AwarenessId = 170,
                    AwarenessType = AwarenessFixFilterType.CustomFilter
                };
                homepageTemplateAwarenessResponse.Add(homepageTemplateAwareness);
                return homepageTemplateAwarenessResponse;
            }
        }

        /// <summary>
        /// Gets the add to homepage template awareness list response.
        /// </summary>
        /// <value>
        /// The add to homepage template awareness list response.
        /// </value>
        private static List<AddToHomepageTemplateAwarenessListResponse> AddToHomepageTemplateAwarenessListResponse
        {
            get
            {
                var addToHomepageTemplateData = new List<AddToHomepageTemplateAwarenessListResponse>();
                var responseData = new AddToHomepageTemplateAwarenessListResponse
                {
                    Id = 59,
                    Name = "GrondwetCrossRef",
                    AwarenessType = AwarenessFixFilterType.CustomFilter
                };
                addToHomepageTemplateData.Add(responseData);
                responseData = new AddToHomepageTemplateAwarenessListResponse
                {
                    Id = 57,
                    Name = "RechtAlert",
                    AwarenessType = AwarenessFixFilterType.Alert
                };
                addToHomepageTemplateData.Add(responseData);
                return addToHomepageTemplateData;
            }
        }

        /// <summary>
        /// Gets the add to homepage template awareness list response with company admin.
        /// </summary>
        /// <value>
        /// The add to homepage template awareness list response with company admin.
        /// </value>
        private static List<AddToHomepageTemplateAwarenessListResponse> AddToHomepageTemplateAwarenessListResponseWithCompanyAdmin
        {
            get
            {
                var addToHomepageTemplateData = new List<AddToHomepageTemplateAwarenessListResponse>();
                var responseData = new AddToHomepageTemplateAwarenessListResponse
                {
                    Id = 59,
                    Name = "GrondwetCrossRef",
                    AwarenessType = AwarenessFixFilterType.CustomFilter
                };
                addToHomepageTemplateData.Add(responseData);
                responseData = new AddToHomepageTemplateAwarenessListResponse
                {
                    Id = 160,
                    Name = "NL - 1990-2000",
                    AwarenessType = AwarenessFixFilterType.CustomFilter
                };
                addToHomepageTemplateData.Add(responseData);
                responseData = new AddToHomepageTemplateAwarenessListResponse
                {
                    Id = 57,
                    Name = "RechtAlert",
                    AwarenessType = AwarenessFixFilterType.Alert
                };
                addToHomepageTemplateData.Add(responseData);
                responseData = new AddToHomepageTemplateAwarenessListResponse
                {
                    Id = 149,
                    Name = "Verw: NJ 2005,1",
                    AwarenessType = AwarenessFixFilterType.CustomFilter
                };
                addToHomepageTemplateData.Add(responseData);

                return addToHomepageTemplateData;
            }
        }

        /// <summary>
        /// Gets the add awareness to homepage template response.
        /// </summary>
        /// <value>
        /// The add awareness to homepage template response.
        /// </value>
        private static AddAwarenessToHomepageTemplateResponse AddAwarenessToHomepageTemplateResponse
        {
            get
            {
                var responseData = new AddAwarenessToHomepageTemplateResponse
                {
                    Status = ResponseStatus.Success
                };
                responseData.AddToHomepageTemplateAwarenessListResponse.AddRange(AddToHomepageTemplateAwarenessListResponse);
                return responseData;
            }
        }

        /// <summary>
        /// Gets the add awareness to homepage template response with company admin.
        /// </summary>
        /// <value>
        /// The add awareness to homepage template response with company admin.
        /// </value>
        private static AddAwarenessToHomepageTemplateResponse AddAwarenessToHomepageTemplateResponseWithCompanyAdmin
        {
            get
            {
                var responseData = new AddAwarenessToHomepageTemplateResponse
                {
                    Status = ResponseStatus.Success
                };
                responseData.AddToHomepageTemplateAwarenessListResponse.AddRange(AddToHomepageTemplateAwarenessListResponseWithCompanyAdmin);
                return responseData;
            }
        }

        /// <summary>
        /// Gets the add to homepage awareness.
        /// </summary>
        /// <value>
        /// The add to homepage awareness dataset.
        /// </value>
        private static DataSet DsAddToHomepageAwareness
        {
            get
            {
                var dsAddToHomepageAwareness = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dtAddToHomepageAwareness = new DataTable("Awareness") { Locale = CultureInfo.InvariantCulture };
                dtAddToHomepageAwareness.Columns.Add("AlertId");
                dtAddToHomepageAwareness.Columns.Add("AlertName");
                dtAddToHomepageAwareness.Rows.Add(57, "RechtAlert");
                dsAddToHomepageAwareness.Tables.Add(dtAddToHomepageAwareness);
                return dsAddToHomepageAwareness;
            }
        }

        /// <summary>
        /// Gets the add to homepage awareness.
        /// </summary>
        /// <value>
        /// The add to homepage awareness dataset.
        /// </value>
        private static DataSet DsAddToHomepageAwarenessForCompanyAdmin
        {
            get
            {
                var dsAddToHomepageAwareness = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dtAddToHomepageAwareness = new DataTable("Awareness") { Locale = CultureInfo.InvariantCulture };
                dtAddToHomepageAwareness.Columns.Add("AlertId");
                dtAddToHomepageAwareness.Columns.Add("AlertName");
                dtAddToHomepageAwareness.Rows.Add(149, "Verw: NJ 2005,1");
                dsAddToHomepageAwareness.Tables.Add(dtAddToHomepageAwareness);
                return dsAddToHomepageAwareness;
            }
        }

        /// <summary>
        /// Gets the add to homepage custom filter for company admin.
        /// </summary>
        /// <value>
        /// The add to homepage custom filter for company admin dataset.
        /// </value>
        private static DataSet DsAddToHomepageCustomFilterForCompanyAdmin
        {
            get
            {
                var dsAddToHomepageAwareness = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dtAddToHomepageAwareness = new DataTable("CustomFilter") { Locale = CultureInfo.InvariantCulture };
                dtAddToHomepageAwareness.Columns.Add("ID");
                dtAddToHomepageAwareness.Columns.Add("Name");
                dtAddToHomepageAwareness.Rows.Add(160, "NL - 1990-2000");
                dsAddToHomepageAwareness.Tables.Add(dtAddToHomepageAwareness);
                return dsAddToHomepageAwareness;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: User wants to add awareness on personal home page template.
        /// Expectation: Selected data should add in Homepage template awareness table and response status should be Success.
        /// </summary>
        [TestMethod]
        public void AddHomepageTemplateAwarenessWithSuccessStatusTest()
        {
            //Arrange 
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetAddToAwarenessCount(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(1);
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetHomepageTemplateAwarenessCount(It.IsAny<int>(), AwarenessFixFilterType.Alert)).Returns(5);
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.AddHomepageTemplateAwareness(null));
            const string expectedStatus = ResponseStatus.Success;
            var requestData = new AddHomepageTemplateAwarenessRequest { HomepageTemplateId = 15, AwarenessId = 487, AwarenessType = AwarenessFixFilterType.Alert, CompanyId = 2 };

            //Act
            var actual = _target.AddHomepageTemplateAwareness(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: User wants to add awareness on personal home page template.
        /// Expectation: Selected data should not add in Homepage template awareness table and response status should be MaxLimitReached.
        /// </summary>
        [TestMethod]
        public void AddHomepageTemplateAwarenessWithMaxLimitReachedStatusTest()
        {
            //Arrange
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetAddToAwarenessCount(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(1);
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetHomepageTemplateAwarenessCount(It.IsAny<int>(), AwarenessFixFilterType.Alert)).Returns(20);
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.AddHomepageTemplateAwareness(null));
            var requestData = new AddHomepageTemplateAwarenessRequest { HomepageTemplateId = 15, AwarenessId = 487, AwarenessType = AwarenessFixFilterType.Alert, CompanyId = 2 };
            const string expectedStatus = ResponseStatus.MaxLimitReached;

            //Act
            var actual = _target.AddHomepageTemplateAwareness(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Request to add awareness on personal home page template which he does not have access.
        /// Expectation: Selected data should not add in Homepage template awareness table and response status should be no access.
        /// </summary>
        [TestMethod]
        public void AddHomepageTemplateAwarenessWithNoAccessTest()
        {
            //Arrange
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetAddToAwarenessCount(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(2);
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetHomepageTemplateAwarenessCount(It.IsAny<int>(), AwarenessFixFilterType.Alert)).Returns(20);
            var requestData = new AddHomepageTemplateAwarenessRequest { HomepageTemplateId = 15, AwarenessId = 487, AwarenessType = AwarenessFixFilterType.Alert, CompanyId = 2 };
            const string expectedStatus = ResponseStatus.NoAccess;

            //Act
            var actual = _target.AddHomepageTemplateAwareness(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test AddHomepageTemplateAwareness with null request.
        /// Expectation: Result should be no-access response.
        /// </summary>
        [TestMethod]
        public void AddHomepageTemplateAwarenessForNullRequestTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NoAccess;

            //Act
            var actual = _target.AddHomepageTemplateAwareness(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test DeleteHomepageTemplateAwareness with null request.
        /// Expectation: Result should be no-access response.
        /// </summary>
        [TestMethod]
        public void DeleteHomepageTemplateAwarenessForNullRequestTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NoAccess;

            //Act
            var actual = _target.DeleteHomepageTemplateAwareness(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetAddToHomepageTemplateAwarenessListForNullRequestTest()
        {
            //Act
            var actual = _target.GetAddToHomepageTemplateAwarenessList(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: User clicks on delete icon on awareness in personal home page template.
        /// Expectation: Status should be success and selected data should be remove from Homepage template awareness table and template page should not display selected item.
        /// </summary>
        [TestMethod]
        public void DeleteHomepageTemplateAwarenessTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            var requestData = new DeleteHomepageTemplateAwarenessRequest { HomepageTemplateAwarenessId = 15, AwarenessType = AwarenessFixFilterType.Alert, CompanyId = 2 };
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetAddToAwarenessCount(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(1);
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetDeleteAwarenessCountCheck(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(1);
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.DeleteHomepageTemplateAwareness(It.IsAny<int>()));

            //Act
            var actual = _target.DeleteHomepageTemplateAwareness(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: User changes company id and clicks on delete icon on awareness in personal home page template.
        /// Expectation: Status should be no access.
        /// </summary>
        [TestMethod]
        public void DeleteHomepageTemplateAwarenessWithNoAccessMessageTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NoAccess;
            var requestData = new DeleteHomepageTemplateAwarenessRequest { HomepageTemplateAwarenessId = 15, AwarenessType = AwarenessFixFilterType.Alert, CompanyId = 2 };
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetAddToAwarenessCount(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(1);
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetDeleteAwarenessCountCheck(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(0);

            //Act
            var actual = _target.DeleteHomepageTemplateAwareness(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Request to delete awareness on personal home page template which he does not has access.
        /// Expectation: Status should be no access and selected data should not be remove from Homepage template awareness table.
        /// </summary>
        [TestMethod]
        public void DeleteHomepageTemplateAwarenessWithNoAccessStatusTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NoAccess;
            var requestData = new DeleteHomepageTemplateAwarenessRequest { HomepageTemplateAwarenessId = 15, AwarenessType = AwarenessFixFilterType.Alert, CompanyId = 2 };
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetAddToAwarenessCount(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(2);
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.DeleteHomepageTemplateAwareness(It.IsAny<int>()));

            //Act
            var actual = _target.DeleteHomepageTemplateAwareness(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: When user clicks on awareness section in template, if data are exist then display added items .
        /// Expectation: List of homepage template awareness items should be display.
        /// </summary>
        [TestMethod]
        public void GetHomepageTemplateAwarenessListTest()
        {
            //Arrange 
            var expectedData = HomepageTemplateAwarenessList;
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetHomepageTemplateAlertList(It.IsAny<int>(), It.IsAny<int>())).Returns(expectedData);
            const int homepageTemplateAwarenessId = 15;

            //Act
            var actual = _target.GetHomepageTemplateAwarenessList(homepageTemplateAwarenessId, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedData.Count, actual.Count);
            Assert.AreEqual(expectedData[1].AwarenessId, actual[0].AwarenessId);
            Assert.AreEqual(expectedData[1].AwarenessType, actual[0].AwarenessType);
            Assert.AreEqual(expectedData[1].AwarenessName, actual[0].AwarenessName);
            Assert.AreEqual(expectedData[0].AwarenessId, actual[1].AwarenessId);
            Assert.AreEqual(expectedData[0].AwarenessType, actual[1].AwarenessType);
            Assert.AreEqual(expectedData[0].AwarenessName, actual[1].AwarenessName);
        }

        /// <summary>
        /// Scenario: User role is li admin. When user clicks on add button in awareness section in template, if alert are exist then display added items.
        /// Expectation: Awareness items should be display.
        /// </summary>
        [TestMethod]
        public void GetAddToHomepageTemplateAwarenessListTest()
        {
            //Arrange 
            var request = new AddToHomepageTemplateAwarenessRequest
            {
                UserId = 15,
                CompanyId = 15,
                HomepageTemplateId = 13,
                UserRoleList = new List<string> { UserRole.LegalIntelligenceAdministrator }
            };
            const int alreadyAddedAwarenessCount = 5;
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetAddedHomepageTemplateAwarenessCount(It.IsAny<int>())).Returns(alreadyAddedAwarenessCount);
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetAddToHomepageTemplateAwarenessListByLiAdminUser(It.IsAny<HomepageTemplateDTO>(), It.IsAny<int>(), It.IsAny<int>())).Returns(DsAddToHomepageAwareness);

            //Act
            var actual = _target.GetAddToHomepageTemplateAwarenessList(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(AddAwarenessToHomepageTemplateResponse.Status, actual.Status);
            Assert.AreEqual(AddAwarenessToHomepageTemplateResponse.AddToHomepageTemplateAwarenessListResponse.ElementAt(1).AwarenessType, actual.AddToHomepageTemplateAwarenessListResponse.ElementAt(0).AwarenessType);
            Assert.AreEqual(AddAwarenessToHomepageTemplateResponse.AddToHomepageTemplateAwarenessListResponse.ElementAt(1).Name, actual.AddToHomepageTemplateAwarenessListResponse.ElementAt(0).Name);
            Assert.AreEqual(AddAwarenessToHomepageTemplateResponse.AddToHomepageTemplateAwarenessListResponse.ElementAt(1).AwarenessType, actual.AddToHomepageTemplateAwarenessListResponse.ElementAt(0).AwarenessType);
            Assert.AreEqual(AddAwarenessToHomepageTemplateResponse.AddToHomepageTemplateAwarenessListResponse.ElementAt(1).Name, actual.AddToHomepageTemplateAwarenessListResponse.ElementAt(0).Name);
        }

        /// <summary>
        /// Scenario: When user clicks on add button in awareness section in template.
        /// Expectation: Alert not found message should be display.
        /// </summary>
        [TestMethod]
        public void GetAddToHomepageTemplateAwarenessListWithAlertNotFoundStatusTest()
        {
            //Arrange 
            var request = new AddToHomepageTemplateAwarenessRequest
            {
                UserId = 15,
                CompanyId = 15,
                HomepageTemplateId = 15,
                UserRoleList = new List<string> { UserRole.LegalIntelligenceAdministrator }
            };
            const string expectedStatus = ResponseStatus.AlertNotFound;
            const int alreadyAddedAwarenessCount = 10;
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetAddedHomepageTemplateAwarenessCount(It.IsAny<int>())).Returns(alreadyAddedAwarenessCount);
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetAddToHomepageTemplateAwarenessListByLiAdminUser(null, It.IsAny<int>(), It.IsAny<int>()));

            //Act
            var actual = _target.GetAddToHomepageTemplateAwarenessList(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
            Assert.AreEqual(0, actual.AddToHomepageTemplateAwarenessListResponse.Count);
        }

        /// <summary>
        /// Scenario: When user clicks on add button in awareness section in template.
        /// Expectation: Max limit reached message should be display.
        /// </summary>
        [TestMethod]
        public void GetAddToHomepageTemplateAwarenessListWithMaxLimitReachedStatusTest()
        {
            //Arrange
            var request = new AddToHomepageTemplateAwarenessRequest
            {
                UserId = 15,
                CompanyId = 15,
                HomepageTemplateId = 15,
                UserRoleList = new List<string> { UserRole.LegalIntelligenceAdministrator }
            };
            const string expectedStatus = ResponseStatus.MaxLimitReached;
            const int alreadyAddedAwarenessCount = 20;
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetAddedHomepageTemplateAwarenessCount(It.IsAny<int>())).Returns(alreadyAddedAwarenessCount);
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetAddToHomepageTemplateAwarenessListByLiAdminUser(null, It.IsAny<int>(), It.IsAny<int>()));

            //Act
            var actual = _target.GetAddToHomepageTemplateAwarenessList(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
            Assert.AreEqual(0, actual.AddToHomepageTemplateAwarenessListResponse.Count);
        }

        /// <summary>
        /// Scenario: User role is company admin. User clicks on add button in awareness section in template, if alert are exist then display added items.
        /// Expectation: Awareness items should be display.
        /// </summary>
        [TestMethod]
        public void GetAddToHomepageTemplateAwarenessListByCompanyAdminUserTest()
        {
            //Arrange 
            var request = new AddToHomepageTemplateAwarenessRequest
            {
                UserId = 15,
                CompanyId = 15,
                HomepageTemplateId = 13,
                UserRoleList = new List<string> { UserRole.CompanyAdministrator }
            };
            const int alreadyAddedAwarenessCount = 5;
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetAddedHomepageTemplateAwarenessCount(It.IsAny<int>())).Returns(alreadyAddedAwarenessCount);
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetAddToHomepageTemplateAwarenessListByLiAdminUser(It.IsAny<HomepageTemplateDTO>(), It.IsAny<int>(), It.IsAny<int>())).Returns(DsAddToHomepageAwareness);
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetAddToHomepageTemplateAwarenessListByCompanyAdminUser(It.IsAny<HomepageTemplateDTO>(), It.IsAny<int>(), It.IsAny<int>())).Returns(DsAddToHomepageAwarenessForCompanyAdmin);
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetAddToHomepageTemplateCustomFilterListByCompanyAdminUser(It.IsAny<HomepageTemplateDTO>(), It.IsAny<int>(), It.IsAny<int>())).Returns(DsAddToHomepageCustomFilterForCompanyAdmin);

            //Act
            var actual = _target.GetAddToHomepageTemplateAwarenessList(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(AddAwarenessToHomepageTemplateResponseWithCompanyAdmin.Status, actual.Status);
            Assert.AreEqual(AddAwarenessToHomepageTemplateResponseWithCompanyAdmin.AddToHomepageTemplateAwarenessListResponse.ElementAt(2).AwarenessType, actual.AddToHomepageTemplateAwarenessListResponse.ElementAt(0).AwarenessType);
            Assert.AreEqual(AddAwarenessToHomepageTemplateResponseWithCompanyAdmin.AddToHomepageTemplateAwarenessListResponse.ElementAt(2).Name, actual.AddToHomepageTemplateAwarenessListResponse.ElementAt(0).Name);
            Assert.AreEqual(AddAwarenessToHomepageTemplateResponseWithCompanyAdmin.AddToHomepageTemplateAwarenessListResponse.ElementAt(2).AwarenessType, actual.AddToHomepageTemplateAwarenessListResponse.ElementAt(1).AwarenessType);
            Assert.AreEqual(AddAwarenessToHomepageTemplateResponseWithCompanyAdmin.AddToHomepageTemplateAwarenessListResponse.ElementAt(3).Name, actual.AddToHomepageTemplateAwarenessListResponse.ElementAt(1).Name);
        }

        #endregion
    }
}