using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template custom filter manager test class
    /// </summary>
    [TestClass]
    public class HomepageTemplateCustomFilterManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageTemplateCustomFilterManager _target;

        /// <summary>
        /// The mock homepage template custom filter repository interface
        /// </summary>
        private Mock<IHomepageTemplateAwarenessRepository> _mockHomepageTemplateCustomFilterRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockHomepageTemplateCustomFilterRepository = new Mock<IHomepageTemplateAwarenessRepository>();
            _mockHomepageTemplateCustomFilterRepository.SetupAllProperties();
            _target = new HomepageTemplateCustomFilterManager(SubSiteCode.LegalIntelligence, _mockHomepageTemplateCustomFilterRepository.Object)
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
        /// Scenario: User wants to add custom filter on personal home page template.
        /// Expectation: Selected data should add in Homepage template custom filter table and response status should be Success.
        /// </summary>
        [TestMethod]
        public void AddHomepageTemplateCustomFilter()
        {
            //Arrange 
            _mockHomepageTemplateCustomFilterRepository.Setup(x => x.GetCustomFilterCount(It.IsAny<int>())).Returns(1);
            _mockHomepageTemplateCustomFilterRepository.Setup(x => x.CustomFilter(null));
            const string expectedStatus = ResponseStatus.Success;
            var requestData = new AddToHomepageTemplateCustomFilterRequest { HomepageTemplateId = 15, CustomFilterId = 487,  UserId = 2 };

            //Act
            var actual = _target.Add(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: User can changed the status of custom filter on personal home page.
        /// Expectation: Status of custom filter should not be null.
        /// </summary>
        [TestMethod]
        public void MaximumLimitReachedCustomFilterStatusOfPersonalHomepageTemplateTest()
        {
            //Arrange 
            _mockHomepageTemplateCustomFilterRepository.Setup(x => x.GetCustomFilterCount(It.IsAny<int>())).Returns(20).Verifiable();

            //Act
            var actual = _target.Add(CustomFilterFromHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.MaxLimitReached, actual);
        }

        /// <summary>
        /// Scenario: When user clicks on add button in custom filter section in template.
        /// Expectation: Max limit reached message should be display.
        /// </summary>
        [TestMethod]
        public void GetAddToHomepageTemplateCustomFilterListWithMaxLimitReachedStatusTest()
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
            const int alreadyAddedAwarenessCount = 25;
            _mockHomepageTemplateCustomFilterRepository.Setup(x => x.GetAddedHomepageTemplateCustomFilterCount(It.IsAny<int>())).Returns(alreadyAddedAwarenessCount);
            _mockHomepageTemplateCustomFilterRepository.Setup(x => x.GetAddToHomepageTemplateAwarenessListByLiAdminUser(null, It.IsAny<int>(), It.IsAny<int>()));

            //Act
            var actual = _target.GetCustomFilters(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
            Assert.AreEqual(0, actual.AddToHomepageTemplateAwarenessListResponse.Count);
        }

        /// <summary>
        /// Scenario: User can changed the status of custom filter on personal home page.
        /// Expectation: Status of custom filter should be null.
        /// </summary>
        [TestMethod]
        public void NoAccessCustomFilterStatusOfPersonalHomepageTemplateTest()
        {
            //Act
            var actual = _target.Add(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Delete the  custom filter.
        /// Expectation: Return the custom filter status when its deleted or not .
        /// </summary>
        [TestMethod]
        public void DeleteHomepageTemplateCustomFilterTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockHomepageTemplateCustomFilterRepository.Setup(x => x.DeleteCustomFilter(It.IsAny<int>()));
             var requestData = new AddToHomepageTemplateCustomFilterRequest {CustomFilterId = 10};

            //Act
            var actual = _target.Delete(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Delete the  custom filter.
        /// Expectation: Return the custom filter status when its deleted or not .
        /// </summary>
        [TestMethod]
        public void DeleteHomepageTemplateCustomFilterNoAccessTest()
        {
            //Act
            var actual = _target.Delete(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: User role is company admin. User clicks on add button in custom filter section in template, if alert are exist then display added items.
        /// Expectation: custom filter items should be display.
        /// </summary>
        [TestMethod]
        public void GetHomepageTemplateCustomFiltersListTest()
        {
            //Arrange
            var expectedData = HomepageTemplateAwarenessList;
            _mockHomepageTemplateCustomFilterRepository.Setup(x => x.GetHomepageTemplateCustomFilters(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateAwarenessList);
            const int homepageTemplateAwarenessId = 15;
            const int companyId = 2;

            //Act
            var actual = _target.GetHomepageTemplateCustomFilters(homepageTemplateAwarenessId, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedData.Count, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetAddToHomepageTemplateCustomFilterListForNullRequestTest()
        {
            //Act
            var actual = _target.GetCustomFilters(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user clicks on add button in awareness section in template.
        /// Expectation: Alert not found message should be display.
        /// </summary>
        [TestMethod]
        public void GetAddToHomepageTemplateCustomFilterListWithAlertNotFoundStatusTest()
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
            _mockHomepageTemplateCustomFilterRepository.Setup(x => x.GetAddedHomepageTemplateAwarenessCount(It.IsAny<int>())).Returns(alreadyAddedAwarenessCount);
            _mockHomepageTemplateCustomFilterRepository.Setup(x => x.GetAddToHomepageTemplateAwarenessListByLiAdminUser(null, It.IsAny<int>(), It.IsAny<int>()));

            //Act
            var actual = _target.GetCustomFilters(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
            Assert.AreEqual(0, actual.AddToHomepageTemplateAwarenessListResponse.Count);
        }

        /// <summary>
        /// Scenario: User role is company admin. User clicks on add button in custom filter section in template, if alert are exist then display added items.
        /// Expectation: custom filter items should be display.
        /// </summary>
        [TestMethod]
        public void GetAddToHomepageTemplateCustomFilterListTest()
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
            _mockHomepageTemplateCustomFilterRepository.Setup(x => x.GetAddedHomepageTemplateAwarenessCount(It.IsAny<int>())).Returns(alreadyAddedAwarenessCount);
            _mockHomepageTemplateCustomFilterRepository.Setup(x => x.GetCustomFiltersByLiAdmin(It.IsAny<HomepageTemplateDTO>(), It.IsAny<int>())).Returns(DsAddToHomepageAwareness);
            _mockHomepageTemplateCustomFilterRepository.Setup(x => x.GetCustomFiltersByLiAdmin(It.IsAny<HomepageTemplateDTO>(), It.IsAny<int>())).Returns(DsAddToHomepageCustomFilter);
            _mockHomepageTemplateCustomFilterRepository.Setup(x => x.GetAddToHomepageTemplateCustomFilterListByCompanyAdminUser(It.IsAny<HomepageTemplateDTO>(), It.IsAny<int>(), It.IsAny<int>())).Returns(DsAddToHomepageAwarenessForCompanyAdmin);
            _mockHomepageTemplateCustomFilterRepository.Setup(x => x.GetAddToHomepageTemplateCustomFilterListByCompanyAdminUser(It.IsAny<HomepageTemplateDTO>(), It.IsAny<int>(), It.IsAny<int>())).Returns(DsAddToHomepageCustomFilterForCompanyAdmin);

            //Act
            var actual = _target.GetCustomFilters(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(AddAwarenessToHomepageTemplateResponse.Status, actual.Status);
            Assert.AreEqual(AddAwarenessToHomepageTemplateResponseWithCompanyAdmin.AddToHomepageTemplateAwarenessListResponse.ElementAt(0).AwarenessType, actual.AddToHomepageTemplateAwarenessListResponse.ElementAt(0).AwarenessType);
            Assert.AreEqual(AddAwarenessToHomepageTemplateResponseWithCompanyAdmin.AddToHomepageTemplateAwarenessListResponse.ElementAt(0).Name, actual.AddToHomepageTemplateAwarenessListResponse.ElementAt(0).Name);
            Assert.AreEqual(AddAwarenessToHomepageTemplateResponseWithCompanyAdmin.AddToHomepageTemplateAwarenessListResponse.ElementAt(0).AwarenessType, actual.AddToHomepageTemplateAwarenessListResponse.ElementAt(1).AwarenessType);
            Assert.AreEqual(AddAwarenessToHomepageTemplateResponseWithCompanyAdmin.AddToHomepageTemplateAwarenessListResponse.ElementAt(0).Name, actual.AddToHomepageTemplateAwarenessListResponse.ElementAt(0).Name);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the add to homepage custom filter.
        /// </summary>
        /// <value>
        /// The add to homepage custom filter dataset.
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
        /// Gets the add to homepage custom filter.
        /// </summary>
        /// <value>
        /// The add to homepage custom filter dataset.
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
        /// Gets the add to homepage custom filter.
        /// </summary>
        /// <value>
        /// The add to homepage custom filter dataset.
        /// </value>
        private static DataSet DsAddToHomepageCustomFilter
        {
            get
            {
                var dsAddToHomepageAwareness = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dtAddToHomepageAwareness = new DataTable("CustomFilter") { Locale = CultureInfo.InvariantCulture };
                dtAddToHomepageAwareness.Columns.Add("CustomFilterId");
                dtAddToHomepageAwareness.Columns.Add("CustomFilterName");
                dtAddToHomepageAwareness.Rows.Add(59, "GrondwetCrossRef");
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


        /// <summary>
        /// Gets the homepage template custom filter list.
        /// </summary>
        /// <value>
        /// The homepage template custom filter list.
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
        /// Gets the add to homepage template custom filter list response with company admin.
        /// </summary>
        /// <value>
        /// The add to homepage template custom filter list response with company admin.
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
        /// Gets the pinned unpinned awareness from homepage request.
        /// </summary>
        /// <value>
        /// The pinned unpinned awareness from homepage request.
        /// </value>
        private static AddToHomepageTemplateCustomFilterRequest CustomFilterFromHomepageRequest
        {
            get
            {
                return new AddToHomepageTemplateCustomFilterRequest
                {
                    CustomFilterId = 1,
                    HomepageTemplateId=25
                };
            }
        }

        /// <summary>
        /// Gets the add to homepage template custom filter list response.
        /// </summary>
        /// <value>
        /// The add to homepage template custom filter list response.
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

        #endregion
    }
}
