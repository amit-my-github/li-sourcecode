using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Custom  filter management class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    [TestClass]
    public class CustomFilterManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICustomFilterManagement _target;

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
        /// The mock pre selection profiles repository
        /// </summary>
        private Mock<IPreSelectionProfilesRepository> _mockPreSelectionProfilesRepository;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock share pre selection profiles repository
        /// </summary>
        private Mock<ISharePreSelectionProfilesRepository> _mockSharePreSelectionProfilesRepository;

        /// <summary>
        /// The mock share pre selection profile department repository
        /// </summary>
        private Mock<ISharePreSelectionProfileDepartmentRepository> _mockSharePreSelectionProfileDepartmentRepository;

        /// <summary>
        /// The custom filter manager unit of work
        /// </summary>
        private ICustomFilterManagerUnitOfWork _customFilterManagerUnitOfWork;

        /// <summary>
        /// The alert pre selection profile mapping repository
        /// </summary>
        private Mock<IAlertPreSelectionProfileMappingRepository> _mockAlertPreSelectionProfileMappingRepository;

        /// <summary>
        /// The mock share pre selection profile repository
        /// </summary>
        private Mock<ISharePreSelectionProfileRepository> _mockSharePreSelectionProfileRepository;

        /// <summary>
        /// The mock custom filter authorization
        /// </summary>
        private Mock<ICustomFilterAuthorization> _mockCustomFilterAuthorization;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock awareness widget manager
        /// </summary>
        private Mock<IAwarenessWidgetManager> _mockAwarenessWidgetManager;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock pre selection profile group repository
        /// </summary>
        private Mock<IPreSelectionProfileGroupRepository> _mockPreSelectionProfileGroupRepository;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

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
            _mockHomepageTemplateAwarenessRepository = new Mock<IHomepageTemplateAwarenessRepository>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockPreSelectionProfilesRepository = new Mock<IPreSelectionProfilesRepository>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockSharePreSelectionProfilesRepository = new Mock<ISharePreSelectionProfilesRepository>();
            _mockSharePreSelectionProfileDepartmentRepository = new Mock<ISharePreSelectionProfileDepartmentRepository>();
            _mockAlertPreSelectionProfileMappingRepository = new Mock<IAlertPreSelectionProfileMappingRepository>();
            _mockSharePreSelectionProfileRepository = new Mock<ISharePreSelectionProfileRepository>();
            _mockCustomFilterAuthorization = new Mock<ICustomFilterAuthorization>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockAwarenessWidgetManager = new Mock<IAwarenessWidgetManager>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockPreSelectionProfileGroupRepository = new Mock<IPreSelectionProfileGroupRepository>();
            _mockLogger = new Mock<ILogger>();
            _mockLogger.SetupAllProperties();
            _customFilterManagerUnitOfWork = new CustomFilterManagerUnitOfWork(_mockHomepageAwarenessRepository.Object, _mockHomepageTemplateAwarenessRepository.Object, _mockCompanySiteAccessRepository.Object, _mockPreSelectionProfilesRepository.Object, _mockAlertRepository.Object, _mockSharePreSelectionProfilesRepository.Object, _mockSharePreSelectionProfileDepartmentRepository.Object, _mockAlertPreSelectionProfileMappingRepository.Object, _mockSharePreSelectionProfileRepository.Object, _mockCompanyRepository.Object, _mockAppUserRepository.Object, _mockPreSelectionProfileGroupRepository.Object, _mockUserPreferencesRepository.Object);
            _target = new CustomFilterManagement(SubSiteCode.LegalIntelligence, _customFilterManagerUnitOfWork, _mockCustomFilterAuthorization.Object, _mockLogger.Object, _mockAwarenessWidgetManager.Object)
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
        /// Scenario: Request to pass save new create custom filter.
        /// Expectation: Return the failed or save custom filter status.
        /// </summary>
        [TestMethod]
        public void SaveCustomFilterTest()
        {
            //Arrange
            var request = new CustomFilterRequest { UserId = 1, Name = "test", CompanyId = 2, GroupId = 1111, SortingPriority = 3, ProfileData = "{ 'Filters':['Jurisdiction_HF:1|010_Nederland|020_Wet- en regelgeving']}]" };
            request.TextFilterData.AddRange(TextFilter);
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterCountByUser(It.IsAny<int>())).Returns(4);
            _mockPreSelectionProfileGroupRepository.Setup(x => x.GetPreSelectionProfileGroup(It.IsAny<int>())).Returns(GetPreSelectionProfileGroup);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileSiteMappings(It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(SharePreSelectionProfile);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterById(It.IsAny<int>())).Returns(CustomFilterData);
            _mockAlertRepository.Setup(x => x.GetAlertMappingDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertDetails);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.SaveCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Request to save new create custom filter without any filter.
        /// Expectation: Return the failed or save custom filter status.
        /// </summary>
        [TestMethod]
        public void SaveCustomFilterWithNoTextFilterTest()
        {
            //Arrange
            var request = new CustomFilterRequest { UserId = 1, Name = "test", CompanyId = 2, GroupId = 1111, SortingPriority = 3, ProfileData = "{ 'Filters':['Jurisdiction_HF:1|010_Nederland|020_Wet- en regelgeving']}]" };
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterCountByUser(It.IsAny<int>())).Returns(4);
            _mockPreSelectionProfileGroupRepository.Setup(x => x.GetPreSelectionProfileGroup(It.IsAny<int>())).Returns(GetPreSelectionProfileGroup);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileSiteMappings(It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(SharePreSelectionProfile);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterById(It.IsAny<int>())).Returns(CustomFilterData);
            _mockAlertRepository.Setup(x => x.GetAlertMappingDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertDetails);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.SaveCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Request to pass edit new create custom filter.
        /// Expectation: Return the failed or edit custom filter status.
        /// </summary>
        [TestMethod]
        public void SaveCustomFilterEditTest()
        {
            //Arrange
            var request = new CustomFilterRequest { Id = 11, UserId = 1, Name = "test", CompanyId = 2, GroupId = 1111, SortingPriority = 3, ProfileData = "{ 'Filters':['Jurisdiction_HF:1|010_Nederland|020_Wet- en regelgeving']}]" };
            request.TextFilterData.AddRange(TextFilter);
            request.CustomFilterSiteMapping.AddRange(new List<int> { 1, 2, 1 });
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterCountByUser(It.IsAny<int>())).Returns(4);
            _mockPreSelectionProfileGroupRepository.Setup(x => x.GetPreSelectionProfileGroup(It.IsAny<int>())).Returns(GetPreSelectionProfileGroup);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileSiteMappings(It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(SharePreSelectionProfile);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterById(It.IsAny<int>())).Returns(CustomFilterData);
            _mockAlertRepository.Setup(x => x.GetAlertMappingDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertDetails);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.SaveCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Request to pass new create custom filter with no usedExternal preSelectionProfile.
        /// Expectation: Return the success custom filter status.
        /// </summary>
        [TestMethod]
        public void SaveCustomFilterEditWithUsedExternalPreSelectionProfileTest()
        {
            //Arrange
            var request = new CustomFilterRequest { Id = 11, UserId = 1, Name = "test", CompanyId = 2, GroupId = 1111, SortingPriority = 3, ProfileData = "{ 'Filters':['Jurisdiction_HF:1|010_Nederland|020_Wet- en regelgeving']}]" };
            request.TextFilterData.AddRange(TextFilter);
            request.CustomFilterSiteMapping.AddRange(new List<int> { 1, 2, 1 });
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterCountByUser(It.IsAny<int>())).Returns(4);
            _mockPreSelectionProfileGroupRepository.Setup(x => x.GetPreSelectionProfileGroup(It.IsAny<int>())).Returns(GetPreSelectionProfileGroup);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileSiteMappings(It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(SharePreSelectionProfile);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterById(It.IsAny<int>())).Returns(CustomFilter);
            _mockAlertRepository.Setup(x => x.GetAlertMappingDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertDetails);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.SaveCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Request to pass new create custom filter with no usedExternal preSelectionProfile.
        /// Expectation: Return the success custom filter status.
        /// </summary>
        [TestMethod]
        public void SaveCustomFilterNotUsedExternalPreSelectionProfileTest()
        {
            //Arrange
            var request = new CustomFilterRequest { Id = 11, UserId = 1, Name = "test", CompanyId = 2, GroupId = 1111, SortingPriority = 3, ProfileData = "{ 'Filters':['Jurisdiction_HF:1|010_Nederland|020_Wet- en regelgeving']}]" };
            request.TextFilterData.AddRange(TextFilter);
            request.CustomFilterSiteMapping.AddRange(new List<int> { 1, 2, 1 });
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterCountByUser(It.IsAny<int>())).Returns(4);
            _mockPreSelectionProfileGroupRepository.Setup(x => x.GetPreSelectionProfileGroup(It.IsAny<int>())).Returns(GetPreSelectionProfileGroup);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileSiteMappings(It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(SharePreSelectionProfile);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterById(It.IsAny<int>())).Returns(CustomFilter);
            _mockAlertRepository.Setup(x => x.GetAlertMappingDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertDetail);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.SaveCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Request to pass save new create custom filter with no access.
        /// Expectation: Return the failure status custom filter status.
        /// </summary>
        [TestMethod]
        public void SaveCustomFilterNullRequestTest()
        {
            //Arrange
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.SaveCustomFilter(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Failure, actual);
        }

        /// <summary>
        /// Scenario: Request to pass save new create custom filter with no access.
        /// Expectation: Return the no access status custom filter status.
        /// </summary>
        [TestMethod]
        public void SaveCustomFilterNoAccessTest()
        {
            //Arrange
            var request = new CustomFilterRequest { UserId = 1, Name = "test", CompanyId = 2, GroupId = 1111, SortingPriority = 3, Id = 31 };
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.SaveCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Request to save new create custom filter with max limit reached.
        /// Expectation: Return the max limit reached status while save custom filter.
        /// </summary>
        [TestMethod]
        public void SaveCustomFilterMaxLimitReachedTest()
        {
            //Arrange
            var request = new CustomFilterRequest { UserId = 1, Name = "test", CompanyId = 2, GroupId = 1111, SortingPriority = 3 };
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterCountByUser(It.IsAny<int>())).Returns(111);

            //Act
            var actual = _target.SaveCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.MaxLimitReached, actual);
        }

        /// <summary>
        /// Scenario: Request to pass save new create custom filter.
        /// Expectation: Return the failed or save custom filter status.
        /// </summary>
        [TestMethod]
        public void SaveCustomFilterWithNewGroupTest()
        {
            //Arrange
            var request = new CustomFilterRequest { UserId = 1, Name = "test", CompanyId = 2, SortingPriority = 3, GroupName = "Group1" };
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterCountByUser(It.IsAny<int>())).Returns(4);
            _mockPreSelectionProfileGroupRepository.Setup(x => x.GetPreSelectionProfileGroup(It.IsAny<int>())).Returns(GetPreSelectionProfileGroup);
            _mockPreSelectionProfileGroupRepository.Setup(x => x.GetPreSelectionProfileGroup(It.IsAny<string>())).Returns(GetPreSelectionProfileGroup);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileSiteMappings(It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(SharePreSelectionProfile);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterById(It.IsAny<int>())).Returns(CustomFilterData);
            _mockAlertRepository.Setup(x => x.GetAlertMappingDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertDetails);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.SaveCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Request to pass save new create custom filter.
        /// Expectation: Return the failed or save custom filter status.
        /// </summary>
        [TestMethod]
        public void SaveCustomFilterWithExistingGroupTest()
        {
            //Arrange
            var request = new CustomFilterRequest { UserId = 1, Name = "test", CompanyId = 2, SortingPriority = 3, GroupName = "Group1" };
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterCountByUser(It.IsAny<int>())).Returns(4);
            _mockPreSelectionProfileGroupRepository.Setup(x => x.GetPreSelectionProfileGroup(It.IsAny<int>())).Returns(GetPreSelectionProfileGroup);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileSiteMappings(It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(SharePreSelectionProfile);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterById(It.IsAny<int>())).Returns(CustomFilterData);
            _mockAlertRepository.Setup(x => x.GetAlertMappingDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertDetails);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);

            var actual = _target.SaveCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }


        #endregion

        #region Test Data

        /// <summary>
        /// Gets the pre selection profile group.
        /// </summary>
        /// <returns>Return custom filter group data</returns>
        private static DataSet GetPreSelectionProfileGroup()
        {
            var data = new DataSet("GetPreSelectionProfileGroup") { Locale = CultureInfo.InvariantCulture };
            using (var dataTable = new DataTable("GetPreSelectionProfileGroup"))
            {
                dataTable.Locale = CultureInfo.InvariantCulture;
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
            }
            return data;
        }

        /// <summary>
        /// Shares the pre selection profile.
        /// </summary>
        /// <returns>Return selection profile data</returns>
        private static ICollection<PreSelectionProfileSiteMapping> SharePreSelectionProfile()
        {
            var data = new List<PreSelectionProfileSiteMapping>
            {
                new PreSelectionProfileSiteMapping
                {
                    ID = 1,
                    SiteID = 1,
                    PreSelectionProfileID = 2
                },
                new PreSelectionProfileSiteMapping
                {
                    ID = 2,
                    SiteID = 2,
                    PreSelectionProfileID = 21
                },
                new PreSelectionProfileSiteMapping
                {
                    ID = 1,
                    SiteID = 1,
                    PreSelectionProfileID = 2
                },
            };

            return data;
        }

        /// <summary>
        /// Gets the text filter.
        /// </summary>
        /// <value>
        /// The text filter.
        /// </value>
        private static List<TextFilter> TextFilter
        {
            get
            {
                return new List<TextFilter>
                {
                    new TextFilter
                    {
                        IsExtendedSearch = true,
                        NotText = "Test",
                        SearchText = "Test",
                        ThesaurusOption = "Test"
                    }
                };
            }
        }

        /// <summary>
        /// Alerts the details.
        /// </summary>
        /// <returns>Return alert details</returns>
        private static ICollection<AlertDTO> AlertDetail()
        {
            var data = new List<AlertDTO>
            {
                new AlertDTO
                {
                    ID = 1,
                    SiteID = 1,
                    CompanyId = 2,
                    IsExternalPreSelectionProfileUsed = true
                },
                new AlertDTO
                {
                    ID = 1,
                    SiteID = 2,
                    CompanyId = 2,
                    IsExternalPreSelectionProfileUsed = false
                },
                new AlertDTO
                {
                    ID = 3,
                    SiteID = 1,
                    CompanyId = 61,
                    IsExternalPreSelectionProfileUsed= true
                }
            };
            return data;
        }

        /// <summary>
        /// Alerts the details.
        /// </summary>
        /// <returns>Return alert details</returns>
        private static ICollection<AlertDTO> AlertDetails()
        {
            var data = new List<AlertDTO>
            {
                new AlertDTO
                {
                    ID = 1,
                    SiteID = 1,
                    CompanyId = 2,
                    IsExternalPreSelectionProfileUsed = true
                },
                new AlertDTO
                {
                    ID = 1,
                    SiteID = 2,
                    CompanyId = 21,
                    IsExternalPreSelectionProfileUsed = false
                },
                new AlertDTO
                {
                    ID = 3,
                    SiteID = 1,
                    CompanyId = 61,
                    IsExternalPreSelectionProfileUsed= true
                }
            };
            return data;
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
                return new PreSelectionProfileDTO
                {
                    CompanyId = 243,
                    ProfileData = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]",
                    TextFilterData = @"{""1"":{""SearchText"":""recht auto"",""NotText"":""india"",""ThesaurusOption"":""MET_THESAURUS"",""IsExtendedSearch"":false},""2"":{""SearchText"":""recht* auto"",""NotText"":null,""ThesaurusOption"":""BOOLEAN_WILDCARD"",""IsExtendedSearch"":true}}"
                };
            }
        }

        /// <summary>
        /// Gets the custom filter.
        /// </summary>
        /// <value>
        /// The custom filter.
        /// </value>
        private static PreSelectionProfileDTO CustomFilter
        {
            get
            {
                return new PreSelectionProfileDTO
                {
                    CompanyId = 2,
                    ProfileData = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]",
                    TextFilterData = @"{""1"":{""SearchText"":""recht auto"",""NotText"":""india"",""ThesaurusOption"":""MET_THESAURUS"",""IsExtendedSearch"":false},""2"":{""SearchText"":""recht* auto"",""NotText"":null,""ThesaurusOption"":""BOOLEAN_WILDCARD"",""IsExtendedSearch"":true}}"
                };
            }
        }

        #endregion
    }
}