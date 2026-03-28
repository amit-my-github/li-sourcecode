using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Custom filter provider test class
    /// </summary>
    [TestClass]
    public class CustomFilterProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICustomFilterProvider _target;

        /// <summary>
        /// The mock pre selection profile repository
        /// </summary>
        private Mock<IPreSelectionProfilesRepository> _mockPreSelectionProfilesRepository;

        /// <summary>
        /// The custom filter authorization
        /// </summary>
        private Mock<ICustomFilterAuthorization> _mockCustomFilterAuthorization;

        /// <summary>
        /// The mock homepage awareness repository
        /// </summary>
        private Mock<IHomepageAwarenessRepository> _mockHomepageAwarenessRepository;

        /// <summary>
        /// The mock homepage template awareness repository
        /// </summary>
        private Mock<IHomepageTemplateAwarenessRepository> _mockHomepageTemplateAwarenessRepository;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock share preselection profiles repository
        /// </summary>
        private Mock<ISharePreSelectionProfilesRepository> _mockSharePreSelectionProfilesRepository;

        /// <summary>
        /// The mock share preselection profile department repository
        /// </summary>
        private Mock<ISharePreSelectionProfileDepartmentRepository> _mockSharePreSelectionProfileDepartmentRepository;

        /// <summary>
        /// The alert pre selection profile mapping repository
        /// </summary>
        private Mock<IAlertPreSelectionProfileMappingRepository> _mockAlertPreSelectionProfileMappingRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock custom filter manager unit of work
        /// </summary>
        private CustomFilterManagerUnitOfWork _customFilterManagerUnitOfWork;

        /// <summary>
        /// The mock breadcrumb text generator
        /// </summary>
        private Mock<IBreadcrumbTextGenerator> _mockBreadcrumbTextGenerator;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock pre selection profile group repository
        /// </summary>
        private Mock<IPreSelectionProfileGroupRepository> _mockPreSelectionProfileGroupRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockPreSelectionProfilesRepository = new Mock<IPreSelectionProfilesRepository>();
            _mockCustomFilterAuthorization = new Mock<ICustomFilterAuthorization>();
            _mockPreSelectionProfilesRepository.SetupAllProperties();
            _mockHomepageAwarenessRepository = new Mock<IHomepageAwarenessRepository>();
            _mockHomepageTemplateAwarenessRepository = new Mock<IHomepageTemplateAwarenessRepository>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockSharePreSelectionProfilesRepository = new Mock<ISharePreSelectionProfilesRepository>();
            _mockSharePreSelectionProfileDepartmentRepository = new Mock<ISharePreSelectionProfileDepartmentRepository>();
            _mockAlertPreSelectionProfileMappingRepository = new Mock<IAlertPreSelectionProfileMappingRepository>();
            _mockPreSelectionProfileGroupRepository = new Mock<IPreSelectionProfileGroupRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockBreadcrumbTextGenerator = new Mock<IBreadcrumbTextGenerator>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _customFilterManagerUnitOfWork = new CustomFilterManagerUnitOfWork(_mockHomepageAwarenessRepository.Object, _mockHomepageTemplateAwarenessRepository.Object, _mockCompanySiteAccessRepository.Object, _mockPreSelectionProfilesRepository.Object, _mockAlertRepository.Object, _mockSharePreSelectionProfilesRepository.Object, _mockSharePreSelectionProfileDepartmentRepository.Object, _mockAlertPreSelectionProfileMappingRepository.Object, new SharePreSelectionProfileRepository(), _mockCompanyRepository.Object, _mockAppUserRepository.Object, _mockPreSelectionProfileGroupRepository.Object, _mockUserPreferencesRepository.Object);
            _target = new CustomFilterProvider("LI", _mockPreSelectionProfilesRepository.Object, _mockCustomFilterAuthorization.Object, _customFilterManagerUnitOfWork, _mockBreadcrumbTextGenerator.Object, _mockSubSiteInformation.Object)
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

        #region Method

        /// <summary>
        /// Gets the sharing information test.
        /// </summary>
        [TestMethod]
        public void GetSharingInformationTest()
        {
            // Arrange
            _mockPreSelectionProfilesRepository.Setup(x => x.GetSharingInformation(It.IsAny<int>())).Returns(CustomFilterData);
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);

            //Act
            var actual = _target.GetSharingInformation(781, 114789);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2502, actual.SharingType);
            Assert.AreEqual(114789, actual.UserId);
        }

        /// <summary>
        /// Scenario: Test the Gets the custom filter preview method for null value .
        /// Expectation: Result should return response failure.
        /// </summary>
        [TestMethod]
        public void GetCustomFilterPreviewForNullTest()
        {
            //Act
            var expectedStatus = ResponseStatus.Failure;
            var actual = _target.GetCustomFilterPreview(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
        }

        /// <summary>
        /// Scenario: Tests the Gets the custom filter preview method for unauthorized user.
        /// Expectation: Result should return no access response.
        /// </summary>
        [TestMethod]
        public void GetCustomFilterPreviewForUnauthorizedUserTest()
        {
            //Arrange
            var expectedStatus = ResponseStatus.NoAccess;
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.GetCustomFilterPreview(CustomFilterPreviewRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);

        }

        /// <summary>
        /// Scenario: Test method for Gets the custom filter preview.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetCustomFilterPreviewTest()
        {
            //Arrange
            var expectedStatus = ResponseStatus.Success;
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterDetail(It.IsAny<int>())).Returns(PreSelectionProfileDto);
            _mockBreadcrumbTextGenerator.SetupGet(x => x.Filters).Returns(new List<string>());
            _mockBreadcrumbTextGenerator.Setup(x => x.GetBreadcrumbText()).Returns("Nederland/Rechtspraak");
            _mockSharePreSelectionProfilesRepository.Setup(x => x.IsCustomFilterSharedWithWriteAccess(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.GetCustomFilterPreview(CustomFilterPreviewRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
            Assert.AreEqual(true, actual.ShowSharingLink);
            Assert.AreEqual(true, actual.ShowChangeOwnerLink);
            Assert.AreEqual(false, actual.AdvancePreSelectionFilters.ElementAt(0).ShowFilterWithOptionText);

        }

        /// <summary>
        /// Scenario: Test method for Gets the custom filter preview for group sharing of department.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetCustomFilterPreviewForGroupSharingOfDepartmentTest()
        {
            //Arrange
            var expectedStatus = ResponseStatus.Success;
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterDetail(It.IsAny<int>())).Returns(PreSelectionProfileDtoForGroupSharing);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetDepartmentList(It.IsAny<int>(), It.IsAny<int>())).Returns(Departments);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetSharingInformationForPreSelectionProfile(It.IsAny<int>())).Returns(Department);
            _mockBreadcrumbTextGenerator.SetupGet(x => x.Filters).Returns(new List<string>());
            _mockBreadcrumbTextGenerator.Setup(x => x.GetBreadcrumbText()).Returns("Nederland/Rechtspraak");

            //Act
            var actual = _target.GetCustomFilterPreview(CustomFilterPreviewRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
            Assert.AreEqual(true, actual.ShowSharingLink);
            Assert.AreEqual(false, actual.ShowChangeOwnerLink);
            Assert.AreEqual(true, actual.AdvancePreSelectionFilters.ElementAt(0).ShowFilterWithOptionText);
        }

        /// <summary>
        /// Scenario: Test method for Gets the custom filter preview for group sharing of users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetCustomFilterPreviewForGroupSharingOfUsersTest()
        {
            //Arrange
            var expectedStatus = ResponseStatus.Success;
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterDetail(It.IsAny<int>())).Returns(PreSelectionProfileDtoForGroupSharing);
            _mockSharePreSelectionProfilesRepository.Setup(x => x.IsSharedUserExist(It.IsAny<long>())).Returns(true);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetSharingInformationForPreSelectionProfile(It.IsAny<int>())).Returns(Department);
            _mockBreadcrumbTextGenerator.SetupGet(x => x.Filters).Returns(new List<string>());
            _mockBreadcrumbTextGenerator.Setup(x => x.GetBreadcrumbText()).Returns("Nederland/Rechtspraak");

            //Act
            var actual = _target.GetCustomFilterPreview(CustomFilterPreviewRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
            Assert.AreEqual(true, actual.ShowSharingLink);
            Assert.AreEqual(false, actual.ShowChangeOwnerLink);
            Assert.AreEqual(true, actual.AdvancePreSelectionFilters.ElementAt(0).ShowFilterWithOptionText);
        }

        /// <summary>
        /// Scenario: Test method for Gets the custom filter.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetCustomFiltersTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPreSelectionProfilesRepository.Setup(x => x.GetUserCustomFilters(It.IsAny<CustomFilterOverviewCriteria>())).Returns(CustomFilter);

            //Act
            var actual = _target.GetCustomFilters(AwarenessListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(16, actual.AwarenessItems.Count);
        }

        /// <summary>
        /// Scenario: Test method for Gets the custom filter for public sharing.
        /// Expectation: Result should not be null and sharing type public.
        /// </summary>
        [TestMethod]
        public void GetCustomFiltersSharingPublicTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPreSelectionProfilesRepository.Setup(x => x.GetUserCustomFilters(It.IsAny<CustomFilterOverviewCriteria>())).Returns(CustomFilter);

            //Act
            var actual = _target.GetCustomFilters(AwarenessListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(16, actual.AwarenessItems.Count);
            Assert.AreEqual("Public", actual.AwarenessItems.ElementAt(0).SharingType);
        }

        /// <summary>
        /// Scenario: Test the Gets the custom filter method with null request.
        /// Expectation: Result should be empty.
        /// </summary>
        [TestMethod]
        public void GetCustomFiltersWithRequestNullTest()
        {
            //Act
            var actual = _target.GetCustomFilters(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.AwarenessItems.Count);
        }

        /// <summary>
        /// Scenario: Test method when no custom filter data in the system of the user. 
        /// Expectation: Result should be empty.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void GetCustomFiltersWithNullTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPreSelectionProfilesRepository.Setup(x => x.GetUserCustomFilters(It.IsAny<CustomFilterOverviewCriteria>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });

            //Act
            var actual = _target.GetCustomFilters(AwarenessListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.AwarenessItems.Count);
        }

        /// <summary>
        /// Scenario: Test method for get new custom filter data. . 
        /// Expectation: Result should not be null and getting custom filter details.
        /// </summary>
        [TestMethod]
        public void GetCustomFilterTest()
        {
            //Arrange
            const string expectedRemark = "test remark";
            var request = new CustomFilterDetailRequest { CustomFilterId = 2, CompanyId = 23, UserId = 22, LogOnUserId = 223 };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfilesUserWise(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetPreSelectionProfilesUserWise);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileDetail(It.IsAny<long>())).Returns(GetPreSelectionProfilesUserWise);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySettingManagementTestData.CompanySiteAccessList);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileSiteMappings(It.IsAny<int>())).Returns(new List<int> { 1, 3 });
            _mockPreSelectionProfileGroupRepository.Setup(x => x.GetPreSelectionProfileGroup(It.IsAny<int>())).Returns(GetPreSelectionProfileGroup);

            //Act
            var actual = _target.GetCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedRemark, actual.Remarks);
            Assert.AreEqual(2, actual.AccessibleSites.Count);
            Assert.AreEqual(12, actual.SortingPriority);
            Assert.AreEqual(2, actual.GroupId);
            Assert.AreEqual(2, actual.GroupSortingPriority);
        }

        /// <summary>
        /// Scenario: Test method for get existing custom filter data. 
        /// Expectation: Result should be not null and return the custom filter details.
        /// </summary>
        [TestMethod]
        public void GetExistingCustomFilterTest()
        {
            //Arrange
            const string expectedRemark = "test remark";
            var request = new CustomFilterDetailRequest { CustomFilterId = 2, CompanyId = 23, UserId = 0, LogOnUserId = 223 };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfilesUserWise(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetPreSelectionProfilesUserWise);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileDetail(It.IsAny<long>())).Returns(GetPreSelectionProfilesUserWise);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySettingManagementTestData.CompanySiteAccessList);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileSiteMappings(It.IsAny<int>())).Returns(new List<int> { 1, 3 });
            _mockPreSelectionProfileGroupRepository.Setup(x => x.GetPreSelectionProfileGroup(It.IsAny<int>())).Returns(GetPreSelectionProfileGroup);

            //Act
            var actual = _target.GetCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedRemark, actual.Remarks);
            Assert.AreEqual(2, actual.AccessibleSites.Count);
            Assert.AreEqual(12, actual.SortingPriority);
            Assert.AreEqual(2, actual.GroupId);
            Assert.AreEqual(2, actual.GroupSortingPriority);
        }

        /// <summary>
        /// Scenario: Test method when no custom filter data in the system of the user. 
        /// Expectation: Result should be no access status.
        /// </summary>
        [TestMethod]
        public void GetCustomFilterNoAccessTest()
        {
            //Arrange
            var request = new CustomFilterDetailRequest { CustomFilterId = 2, CompanyId = 23, UserId = 22, LogOnUserId = 223 };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.GetCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for get information existing custom filter group. 
        /// Expectation: Result should be custom filter group details.
        /// </summary>
        [TestMethod]
        public void GetCustomFilterExistingGroupTest()
        {
            //Arrange
            const int companyId = 23;
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(false);
            _mockPreSelectionProfileGroupRepository.Setup(x => x.GetPreSelectionProfileGroup(It.IsAny<int>())).Returns(GetPreSelectionProfileGroup);

            //Act
            var actual = _target.GetCustomFilterExistingGroup(companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for custom filters information. 
        /// Expectation: Result should not null and custom filter information.
        /// </summary>
        [TestMethod]
        public void GetCustomFiltersInformationTest()
        {
            //Arrange
            const int userId = 23;
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(false);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfilesUserWise(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetPreSelectionProfilesUserWise);

            //Act
            var actual = _target.GetCustomFilters(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the pre selection profile group.
        /// </summary>
        /// <returns>Return custom filter group data</returns>
        private static DataSet GetPreSelectionProfileGroup()
        {
            var data = new DataSet("GetPreSelectionProfileGroups")
            {
                Locale = CultureInfo.InvariantCulture
            };
            var dataTable = new DataTable("GetPreSelectionProfileGroups")
            {
                Locale = CultureInfo.InvariantCulture
            };
            dataTable.Columns.Add("ID", typeof(int));
            dataTable.Columns.Add("Name", typeof(string));
            dataTable.Columns.Add("SortingPrio", typeof(int));
            data.Tables.Add(dataTable);
            var dr = dataTable.NewRow();
            dr["ID"] = 1;
            dr["Name"] = "CF1";
            dr["SortingPrio"] = 0;
            dataTable.Rows.Add(dr);
            dr = dataTable.NewRow();
            dr["ID"] = 151;
            dr["Name"] = "CF2";
            dr["SortingPrio"] = 2;
            dataTable.Rows.Add(dr);
            return data;
        }

        /// <summary>
        /// Gets the get pre selection profiles user wise.
        /// </summary>
        /// <value>
        /// The get pre selection profiles user wise.
        /// </value>
        private static DataSet GetPreSelectionProfilesUserWise
        {
            get
            {
                var customFilterData = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var customFilter = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                customFilter.Columns.Add("ID", typeof(int));
                customFilter.Columns.Add("Name", typeof(string));
                customFilter.Columns.Add("ProfileData", typeof(string));
                customFilter.Columns.Add("TextFilterData", typeof(string));
                customFilter.Columns.Add("Remarks", typeof(string));
                customFilter.Columns.Add("GroupID", typeof(int));
                customFilter.Columns.Add("SortingPrio", typeof(int));
                customFilter.Columns.Add("GroupSortingPrio", typeof(int));
                customFilterData.Tables.Add(customFilter);
                var dataRow = customFilter.NewRow();
                dataRow["ID"] = 1073;
                dataRow["Name"] = "_test_test|test-test";
                dataRow["ProfileData"] = "[{'Filters':['Jurisdiction_HF: 1 | 010_Nederland | 050_Alternatieve geschiloplossing']}]";
                dataRow["TextFilterData"] = @"{""1"":{""SearchText"":""recht auto"",""NotText"":""india"",""ThesaurusOption"":""MET_THESAURUS"",""IsExtendedSearch"":false},""2"":{""SearchText"":""recht* auto"",""NotText"":null,""ThesaurusOption"":""BOOLEAN_WILDCARD"",""IsExtendedSearch"":true}}";
                dataRow["Remarks"] = "test remark";
                dataRow["GroupID"] = 2;
                dataRow["SortingPrio"] = 12;
                dataRow["GroupSortingPrio"] = 2;
                customFilter.Rows.Add(dataRow);
                dataRow = customFilter.NewRow();
                dataRow["ID"] = 10732;
                dataRow["Name"] = "_test_test|test-test";
                dataRow["ProfileData"] = "[{'Filters':['Jurisdiction_HF: 1 | 010_Nederland | 050_Alternatieve geschiloplossing']}]";
                dataRow["TextFilterData"] = @"{""1"":{""SearchText"":""recht auto"",""NotText"":""india"",""ThesaurusOption"":""MET_THESAURUS"",""IsExtendedSearch"":false},""2"":{""SearchText"":""recht* auto"",""NotText"":null,""ThesaurusOption"":""BOOLEAN_WILDCARD"",""IsExtendedSearch"":true}}";
                dataRow["Remarks"] = "remark2";
                dataRow["GroupID"] = 22;
                dataRow["SortingPrio"] = 122;
                dataRow["GroupSortingPrio"] = 22;
                customFilter.Rows.Add(dataRow);
                return customFilterData;
            }
        }

        /// <summary>
        /// Gets the site information DTO list.
        /// </summary>
        /// <value>
        /// The site information DTO list.
        /// </value>
        private static SiteInformationDTO SiteInformationDto
        {
            get
            {
                var siteInformationDto = new SiteInformationDTO
                {
                    ID = 1,
                    Name = "Legal Intelligence",
                    Code = "LI",
                    IsDefault = true
                };
                return siteInformationDto;
            }
        }

        /// <summary>
        /// Gets the custom filter data.
        /// </summary>
        /// <value>
        /// The custom filter data.
        /// </value>
        private static PreSelectionProfileDTO CustomFilterData
        {
            get
            {
                var sharingInformation = new PreSelectionProfileDTO
                {
                    SharingType = 2502,
                    UserID = 114789
                };
                return sharingInformation;
            }
        }

        /// <summary>
        /// Gets the custom filter preview request.
        /// </summary>
        /// <value>
        /// The custom filter preview request.
        /// </value>
        private static CustomFilterPreviewRequest CustomFilterPreviewRequest
        {
            get
            {
                var customFilterPreviewRequest = new CustomFilterPreviewRequest
                {
                    UserId = 1,
                    CompanyId = 1,
                    CustomFilterId = 1
                };
                return customFilterPreviewRequest;
            }

        }

        /// <summary>
        /// Gets the pre selection profile dto for group sharing of users.
        /// </summary>
        /// <value>
        /// The pre selection profile dto.
        /// </value>
        private static PreSelectionProfileDTO PreSelectionProfileDtoForGroupSharing
        {
            get
            {
                return new PreSelectionProfileDTO
                {
                    ID = 1,
                    Name = "abc",
                    UserID = 1,
                    Remarks = "Test",
                    ProfileData = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]",
                    SharingType = SharingTypes.Group,
                    TextFilterData = @"{""1"":{""SearchText"":""recht auto"",""NotText"":""india"",""ThesaurusOption"":""MET_THESAURUS"",""IsExtendedSearch"":false},""2"":{""SearchText"":""recht* auto"",""NotText"":null,""ThesaurusOption"":""BOOLEAN_WILDCARD"",""IsExtendedSearch"":true}}"
                };
            }
        }

        /// <summary>
        /// Gets the pre selection profile dto.
        /// </summary>
        /// <value>
        /// The pre selection profile dto.
        /// </value>
        private static PreSelectionProfileDTO PreSelectionProfileDto
        {
            get
            {
                return new PreSelectionProfileDTO
                {
                    ID = 1,
                    Name = "abc",
                    UserID = 1,
                    Remarks = "Test",
                    ProfileData = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]",
                    SharingType = SharingTypes.Company,
                    TextFilterData = @"{""1"":{""SearchText"":""recht auto"",""NotText"":null,""ThesaurusOption"":""MET_THESAURUS"",""IsExtendedSearch"":false},""2"":{""SearchText"":""recht* auto"",""NotText"":null,""ThesaurusOption"":""MET_THESAURUS"",""IsExtendedSearch"":true}}"

                };
            }
        }

        /// <summary>
        /// Gets the departments.
        /// </summary>
        /// <value>
        /// The departments.
        /// </value>
        private static DataSet Departments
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
                department.Columns.Add("AccessRight", typeof(string));

                var dataRow = department.NewRow();
                dataRow["DepartmentName"] = "CS";
                dataRow["AccessRight"] = "W";
                department.Rows.Add(dataRow);

                departmentData.Tables.Add(department);
                return departmentData;
            }
        }

        /// <summary>
        /// Gets the departments.
        /// </summary>
        /// <value>
        /// The departments.
        /// </value>
        private static DataSet Department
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
                department.Columns.Add("Name", typeof(string));
                department.Columns.Add("ShareType", typeof(string));

                var dataRow = department.NewRow();
                dataRow["Name"] = "CS";
                dataRow["ShareType"] = "Dept";
                department.Rows.Add(dataRow);

                departmentData.Tables.Add(department);
                return departmentData;
            }
        }

        /// <summary>
        /// Gets the awareness list request.
        /// </summary>
        /// <value>
        /// The awareness list request.
        /// </value>
        public static AwarenessListRequest AwarenessListRequest
        {
            get
            {
                var awarenessListRequest = new AwarenessListRequest
                {
                    UserId = 114978,
                    CompanyId = 742,
                    PageNo = 1,
                    PageSize = 20,
                    SortBy = "savedatesort"
                };
                return awarenessListRequest;
            }
        }

        /// <summary>
        /// Gets the custom filter.
        /// </summary>
        /// <value>
        /// The custom filter.
        /// </value>
        private static DataSet CustomFilter
        {
            get
            {
                var customFilterData = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var customFilter = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                customFilter.Columns.Add("TotalAlert", typeof(int));
                customFilter.Columns.Add("ID", typeof(int));
                customFilter.Columns.Add("Name", typeof(string));
                customFilter.Columns.Add("UserId", typeof(int));
                customFilter.Columns.Add("SaveDateSort", typeof(DateTime));
                customFilter.Columns.Add("TypeName", typeof(string));
                customFilter.Columns.Add("ItemId", typeof(int));

                var dataRow = customFilter.NewRow();
                dataRow["TotalAlert"] = 15;
                dataRow["ID"] = 1073;
                dataRow["Name"] = "_test_test|test-test";
                dataRow["UserId"] = 114978;
                dataRow["SaveDateSort"] = new DateTime(2020, 02, 06, 13, 49, 06);
                dataRow["TypeName"] = "";
                dataRow["ItemId"] = SharingTypes.Public;
                customFilter.Rows.Add(dataRow);
                dataRow = customFilter.NewRow();
                dataRow["TotalAlert"] = 15;
                dataRow["ID"] = 1073;
                dataRow["Name"] = "_test_test|test-test";
                dataRow["UserId"] = 114978;
                dataRow["SaveDateSort"] = new DateTime(2020, 02, 06, 13, 49, 06);
                dataRow["TypeName"] = "";
                dataRow["ItemId"] = SharingTypes.Private;
                customFilter.Rows.Add(dataRow);
                dataRow = customFilter.NewRow();
                dataRow["TotalAlert"] = 15;
                dataRow["ID"] = 883;
                dataRow["Name"] = "Aleg";
                dataRow["UserId"] = 114978;
                dataRow["SaveDateSort"] = new DateTime(2019, 12, 31, 16, 26, 35);
                dataRow["TypeName"] = "";
                dataRow["ItemId"] = SharingTypes.Group;
                customFilter.Rows.Add(dataRow);
                dataRow = customFilter.NewRow();
                dataRow["TotalAlert"] = 15;
                dataRow["ID"] = 1055;
                dataRow["Name"] = "Test After Code";
                dataRow["UserId"] = 114978;
                dataRow["SaveDateSort"] = new DateTime(2019, 11, 20, 10, 22, 38);
                dataRow["TypeName"] = "";
                dataRow["ItemId"] = SharingTypes.Private;
                customFilter.Rows.Add(dataRow);
                dataRow = customFilter.NewRow();
                dataRow["TotalAlert"] = 15;
                dataRow["ID"] = 1027;
                dataRow["Name"] = "Test for c#";
                dataRow["UserId"] = 114978;
                dataRow["SaveDateSort"] = new DateTime(2019, 09, 19, 10, 57, 13);
                dataRow["TypeName"] = "";
                dataRow["ItemId"] = SharingTypes.Private;
                customFilter.Rows.Add(dataRow);
                dataRow = customFilter.NewRow();
                dataRow["TotalAlert"] = 15;
                dataRow["ID"] = 1022;
                dataRow["Name"] = "Alert GetID";
                dataRow["UserId"] = 114978;
                dataRow["SaveDateSort"] = new DateTime(2019, 09, 19, 10, 56, 47);
                dataRow["TypeName"] = "";
                dataRow["ItemId"] = SharingTypes.Private;
                customFilter.Rows.Add(dataRow);
                dataRow = customFilter.NewRow();
                dataRow["TotalAlert"] = 15;
                dataRow["ID"] = 1026;
                dataRow["Name"] = "WithOutfilter";
                dataRow["UserId"] = 114978;
                dataRow["SaveDateSort"] = new DateTime(2019, 09, 06, 15, 53, 21);
                dataRow["TypeName"] = "";
                dataRow["ItemId"] = SharingTypes.Private;
                customFilter.Rows.Add(dataRow);
                dataRow = customFilter.NewRow();
                dataRow["TotalAlert"] = 15;
                dataRow["ID"] = 1025;
                dataRow["Name"] = "Without Search";
                dataRow["UserId"] = 114978;
                dataRow["SaveDateSort"] = new DateTime(2019, 09, 03, 12, 15, 31);
                dataRow["TypeName"] = "";
                dataRow["ItemId"] = SharingTypes.Private;
                customFilter.Rows.Add(dataRow);
                dataRow = customFilter.NewRow();
                dataRow["TotalAlert"] = 15;
                dataRow["ID"] = 1023;
                dataRow["Name"] = "GetAlertID";
                dataRow["UserId"] = 114978;
                dataRow["SaveDateSort"] = new DateTime(2019, 08, 30, 15, 47, 19);
                dataRow["TypeName"] = "";
                dataRow["ItemId"] = SharingTypes.Private;
                customFilter.Rows.Add(dataRow);
                dataRow = customFilter.NewRow();
                dataRow["TotalAlert"] = 15;
                dataRow["ID"] = 1021;
                dataRow["Name"] = "Second Test";
                dataRow["UserId"] = 114978;
                dataRow["SaveDateSort"] = new DateTime(2019, 08, 30, 11, 13, 14);
                dataRow["TypeName"] = "";
                dataRow["ItemId"] = SharingTypes.Private;
                customFilter.Rows.Add(dataRow);
                dataRow = customFilter.NewRow();
                dataRow["TotalAlert"] = 15;
                dataRow["ID"] = 1017;
                dataRow["Name"] = "BW Mapping";
                dataRow["UserId"] = 114978;
                dataRow["SaveDateSort"] = new DateTime(2019, 08, 30, 11, 13, 05);
                dataRow["TypeName"] = "";
                dataRow["ItemId"] = SharingTypes.Private;
                customFilter.Rows.Add(dataRow);
                dataRow = customFilter.NewRow();
                dataRow["TotalAlert"] = 15;
                dataRow["ID"] = 1019;
                dataRow["Name"] = "Map";
                dataRow["UserId"] = 114978;
                dataRow["SaveDateSort"] = new DateTime(2019, 08, 29, 17, 02, 31);
                dataRow["TypeName"] = "";
                dataRow["ItemId"] = SharingTypes.Private;
                customFilter.Rows.Add(dataRow);
                dataRow = customFilter.NewRow();
                dataRow["TotalAlert"] = 15;
                dataRow["ID"] = 1016;
                dataRow["Name"] = "NEW custom Mapping";
                dataRow["UserId"] = 114978;
                dataRow["SaveDateSort"] = new DateTime(2019, 08, 29, 15, 52, 44);
                dataRow["TypeName"] = "";
                dataRow["ItemId"] = SharingTypes.Private;
                customFilter.Rows.Add(dataRow);
                dataRow = customFilter.NewRow();
                dataRow["TotalAlert"] = 15;
                dataRow["ID"] = 1012;
                dataRow["Name"] = "test123";
                dataRow["UserId"] = 114978;
                dataRow["SaveDateSort"] = new DateTime(2019, 08, 29, 15, 02, 39);
                dataRow["TypeName"] = "";
                dataRow["ItemId"] = SharingTypes.Private;
                customFilter.Rows.Add(dataRow);
                dataRow = customFilter.NewRow();
                dataRow["TotalAlert"] = 15;
                dataRow["ID"] = 884;
                dataRow["Name"] = "ator";
                dataRow["UserId"] = 114972;
                dataRow["SaveDateSort"] = new DateTime(2019, 08, 29, 14, 59, 24);
                dataRow["TypeName"] = "";
                dataRow["ItemId"] = SharingTypes.Company;
                customFilter.Rows.Add(dataRow);
                dataRow = customFilter.NewRow();
                dataRow["TotalAlert"] = 15;
                dataRow["ID"] = 895;
                dataRow["Name"] = "tetsetset";
                dataRow["UserId"] = 114978;
                dataRow["SaveDateSort"] = new DateTime(2019, 08, 29, 14, 59, 10);
                dataRow["TypeName"] = "";
                dataRow["ItemId"] = SharingTypes.Private;
                customFilter.Rows.Add(dataRow);
                customFilterData.Tables.Add(customFilter);
                return customFilterData;
            }
        }

        #endregion
    }
}