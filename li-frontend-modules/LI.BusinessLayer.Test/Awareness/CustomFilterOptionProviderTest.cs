using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Awareness;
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
    /// Custom filter option provider test class 
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class CustomFilterOptionProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target of interface customFilterOptionProvider
        /// </summary>
        private ICustomFilterOptionProvider _target;

        /// <summary>
        /// The mock custom filter authorization
        /// </summary>
        private Mock<ICustomFilterAuthorization> _mockCustomFilterAuthorization;

        /// <summary>
        /// The mock pre selection profiles repository
        /// </summary>
        private Mock<IPreSelectionProfilesRepository> _mockPreSelectionProfilesRepository;

        /// <summary>
        /// The mock share pre selection profiles repository
        /// </summary>
        private Mock<ISharePreSelectionProfilesRepository> _mockSharePreSelectionProfilesRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The custom filter option provider unit of work
        /// </summary>
        private ICustomFilterOptionProviderUnitOfWork _customFilterOptionProviderUnitOfWork;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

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
            _mockCustomFilterAuthorization = new Mock<ICustomFilterAuthorization>();
            _mockCustomFilterAuthorization.SetupAllProperties();
            _mockPreSelectionProfilesRepository = new Mock<IPreSelectionProfilesRepository>();
            _mockPreSelectionProfilesRepository.SetupAllProperties();
            _mockSharePreSelectionProfilesRepository = new Mock<ISharePreSelectionProfilesRepository>();
            _mockSharePreSelectionProfilesRepository.SetupAllProperties();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _customFilterOptionProviderUnitOfWork = new CustomFilterOptionProviderUnitOfWork(_mockCompanyRepository.Object, _mockPreSelectionProfilesRepository.Object, _mockSharePreSelectionProfilesRepository.Object);
            _target = new CustomFilterOptionProvider(SubSiteCode.LegalIntelligence, _mockCustomFilterAuthorization.Object, _mockSubSiteInformation.Object, _customFilterOptionProviderUnitOfWork)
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
        /// Scenario: Test GetCustomFilterOptionNullTest action when user pass custom filter object as null and options not found.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetCustomFilterOptionNullTest()
        {
            //Act
            var actual = _target.GetCustomFilterOption(null);

            //Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Scenario: Test GetCustomFilterOptionForUnauthorizedUserTest when get custom filter option method for unauthorized user. 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetCustomFilterOptionForUnauthorizedUserTest()
        {
            //Arrange
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeMultipleCustomFilters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>())).Returns(false);

            //Act
            var actual = _target.GetCustomFilterOption(CustomFilterOptionRequest);

            //Assert
            Assert.IsNull(actual, "Result should be null because authorization failed");
        }

        /// <summary>
        /// Scenario: Test GetCustomFilterOptionTest action when user custom filter for and options found.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetCustomFilterOptionTest()
        {
            //Arrange
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeMultipleCustomFilters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockSharePreSelectionProfilesRepository.Setup(x => x.IsCustomFilterSharedWithWriteAccess(It.IsAny<int>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterOptionInformation(It.IsAny<List<int>>(),It.IsAny<int>())).Returns(CustomFilterOptionInformation);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFiltersForHomepage(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(CustomFilters);
            _mockCompanyRepository.Setup(x => x.GetCompanyType(It.IsAny<int>())).Returns(CompanyType.Alumni);

            //Act
            var actual = _target.GetCustomFilterOption(CustomFilterOptionRequest);

            //Assert

            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreNotEqual(0, actual.CustomFilterOptionResponseMetadata.Count);
            Assert.AreEqual(1, actual.CustomFilterOptionResponseMetadata.Count);
            Assert.AreEqual(true, actual.CustomFilterOptionResponseMetadata.First().IsCustomFilterOnHomepage);
            Assert.AreEqual(true, actual.CustomFilterOptionResponseMetadata.ElementAt(0).IsCustomFilterShared);
            Assert.IsFalse(actual.CustomFilterOptionResponseMetadata.ElementAt(0).ShowSharingLink);
            Assert.IsFalse(actual.CustomFilterOptionResponseMetadata.ElementAt(0).ShowChangeOwnerLink);
        }

        /// <summary>
        /// Scenario: Test the method when a user doesn't have custom filter on personal home page.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetCustomFilterOptionWithNoHomepageFilterTest()
        {
            //Arrange
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeMultipleCustomFilters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockSharePreSelectionProfilesRepository.Setup(x => x.IsCustomFilterSharedWithWriteAccess(It.IsAny<int>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterOptionInformation(It.IsAny<List<int>>(),It.IsAny<int>())).Returns(CustomFilterOptionInformation);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFiltersForHomepage(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns((DataSet) null);

            //Act
            var actual = _target.GetCustomFilterOption(CustomFilterOptionRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreNotEqual(0, actual.CustomFilterOptionResponseMetadata.Count);
            Assert.AreEqual(1, actual.CustomFilterOptionResponseMetadata.Count);
            Assert.AreEqual(false, actual.CustomFilterOptionResponseMetadata.First().IsCustomFilterOnHomepage);
            Assert.AreEqual(true, actual.CustomFilterOptionResponseMetadata.ElementAt(0).IsCustomFilterShared);
        }

        /// <summary>
        /// Scenario: Test GetCustomFilterOption method for department level shared user with right access.
        /// Expectation: Edit link will be shown.
        /// </summary>
        [TestMethod]
        public void GetCustomFilterOptionForDepartmentSharedUserTest()
        {
            //Arrange
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeMultipleCustomFilters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockSharePreSelectionProfilesRepository.Setup(x => x.IsCustomFilterSharedWithWriteAccess(It.IsAny<int>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterOptionInformation(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(CustomFilterOptionForDepartmentLevel);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFiltersForHomepage(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(CustomFilters);

            //Act
            var actual = _target.GetCustomFilterOption(CustomFilterOptionRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreNotEqual(0, actual.CustomFilterOptionResponseMetadata.Count);
            Assert.AreEqual(1, actual.CustomFilterOptionResponseMetadata.Count);
            Assert.AreEqual(true, actual.CustomFilterOptionResponseMetadata.First().IsCustomFilterOnHomepage);
            Assert.AreEqual(true, actual.CustomFilterOptionResponseMetadata.First().ShowEditProfileName);
        }

        /// <summary>
        /// Scenario: Test GetCustomFilterOption method for Individual shared user with right access.
        /// Expectation: Edit link will be shown.
        /// </summary>
        [TestMethod]
        public void GetCustomFilterOptionForIndividualSharedUserTest()
        {
            //Arrange
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeMultipleCustomFilters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockSharePreSelectionProfilesRepository.Setup(x => x.IsCustomFilterSharedWithWriteAccess(It.IsAny<int>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterOptionInformation(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(CustomFilterOptionForIndividualLevel);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFiltersForHomepage(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(CustomFilters);

            //Act
            var actual = _target.GetCustomFilterOption(CustomFilterOptionRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreNotEqual(0, actual.CustomFilterOptionResponseMetadata.Count);
            Assert.AreEqual(1, actual.CustomFilterOptionResponseMetadata.Count);
            Assert.AreEqual(true, actual.CustomFilterOptionResponseMetadata.First().IsCustomFilterOnHomepage);
            Assert.AreEqual(true, actual.CustomFilterOptionResponseMetadata.First().ShowEditProfileName);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the custom filter option request.
        /// </summary>
        /// <value>
        /// The custom filter option request.
        /// </value>
        private static CustomFilterOptionRequest CustomFilterOptionRequest
        {
            get
            {
                var customFilterOptionRequest = new CustomFilterOptionRequest
                {
                    UserId = 114734,
                    CompanyId = 2
                };
                customFilterOptionRequest.PreviewIds.AddRange(new List<int> { 190 });
                return customFilterOptionRequest;
            }
        }

        /// <summary>
        /// Gets the custom filters.
        /// </summary>
        /// <value>
        /// The custom filters.
        /// </value>
        private static DataSet CustomFilters()
        {
            var customFilterData = new DataSet { Locale = CultureInfo.InvariantCulture };
            var customFilters = new DataTable { Locale = CultureInfo.InvariantCulture };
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
            dataRow["AwarenessId"] = 190;
            dataRow["Name"] = "CustomFilter1";
            dataRow["FilterPath"] = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]";
            dataRow["SharingType"] = 2502;
            dataRow["UserId"] = 1;
            dataRow["IsPinned"] = true;
            dataRow["IsDeleted"] = false;
            dataRow["ModifiedDate"] = new DateTime(2017, 02, 23);
            dataRow["Remarks"] = "Abc";
            customFilters.Rows.Add(dataRow);
            dataRow = customFilters.NewRow();
            dataRow["HomepageAwarenessId"] = 2;
            dataRow["AwarenessId"] = 2;
            dataRow["Name"] = "CustomFilter2";
            dataRow["SearchQuery"] = "{\"1\":{\"SearchText\":\"recht auto\",\"NotText\":\"india\",\"ThesaurusOption\":\"MET_THESAURUS\",\"IsExtendedSearch\":false},\"2\":{\"SearchText\":\"recht* auto\",\"NotText\":null,\"ThesaurusOption\":\"BOOLEAN_WILDCARD\",\"IsExtendedSearch\":true}}";
            dataRow["SharingType"] = 2502;
            dataRow["UserId"] = 1;
            dataRow["IsPinned"] = true;
            dataRow["IsDeleted"] = DBNull.Value;
            dataRow["ModifiedDate"] = new DateTime(2018, 02, 23);
            dataRow["Remarks"] = "Abc";
            customFilters.Rows.Add(dataRow);
            customFilterData.Tables.Add(customFilters);
            return customFilterData;
        }

        /// <summary>
        /// Gets the custom filter option information.
        /// </summary>
        /// <value>
        /// The custom filter option information.
        /// </value>
        private static DataSet CustomFilterOptionInformation()
        {
            var customFilterOptionInformation = new DataSet { Locale = CultureInfo.InvariantCulture };
            var customFliterInfoInformation = new DataTable { Locale = CultureInfo.InvariantCulture };
            customFliterInfoInformation.Locale = CultureInfo.InvariantCulture;
            customFliterInfoInformation.Clear();
            customFliterInfoInformation.Columns.Add("ID", typeof(int));
            customFliterInfoInformation.Columns.Add("Name", typeof(string));
            customFliterInfoInformation.Columns.Add("UserId", typeof(int));
            customFliterInfoInformation.Columns.Add("AccessRight", typeof(string));
            customFliterInfoInformation.Columns.Add("ToMeSharedAsUser", typeof(string));
            customFliterInfoInformation.Columns.Add("ToMeSharedAsDept", typeof(string));
            customFliterInfoInformation.Columns.Add("TotalUserShared", typeof(int));
            var dataRow = customFliterInfoInformation.NewRow();
            dataRow["ID"] = 190;
            dataRow["Name"] = "Test custom filter";
            dataRow["UserId"] = 114734;
            dataRow["AccessRight"] = DBNull.Value;
            dataRow["ToMeSharedAsUser"] = SharingAccessType.Write;
            dataRow["ToMeSharedAsDept"] = SharingAccessType.Write;
            dataRow["TotalUserShared"] = 2;
            customFliterInfoInformation.Rows.Add(dataRow);
            customFilterOptionInformation.Tables.Add(customFliterInfoInformation);
            return customFilterOptionInformation;
        }

        /// <summary>
        /// Gets the custom filter option for department level.
        /// </summary>
        /// <value>
        /// The custom filter option for department level.
        /// </value>
        private static DataSet CustomFilterOptionForDepartmentLevel()
        {
            var customFilterOptionInformation = new DataSet { Locale = CultureInfo.InvariantCulture };
            var customFliterInfoInformation = new DataTable { Locale = CultureInfo.InvariantCulture };
            customFliterInfoInformation.Locale = CultureInfo.InvariantCulture;
            customFliterInfoInformation.Clear();
            customFliterInfoInformation.Columns.Add("ID", typeof(int));
            customFliterInfoInformation.Columns.Add("Name", typeof(string));
            customFliterInfoInformation.Columns.Add("UserId", typeof(int));
            customFliterInfoInformation.Columns.Add("AccessRight", typeof(string));
            customFliterInfoInformation.Columns.Add("ToMeSharedAsUser", typeof(string));
            customFliterInfoInformation.Columns.Add("ToMeSharedAsDept", typeof(string));
            var dataRow = customFliterInfoInformation.NewRow();
            dataRow["ID"] = 190;
            dataRow["Name"] = "Test custom filter";
            dataRow["UserId"] = 114834;
            dataRow["AccessRight"] = DBNull.Value;
            dataRow["ToMeSharedAsUser"] = SharingAccessType.Read;
            dataRow["ToMeSharedAsDept"] = SharingAccessType.Write;
            customFliterInfoInformation.Rows.Add(dataRow);
            customFilterOptionInformation.Tables.Add(customFliterInfoInformation);
            return customFilterOptionInformation;
        }

        /// <summary>
        /// Gets the custom filter option for individual level.
        /// </summary>
        /// <value>
        /// The custom filter option for individual level.
        /// </value>
        private static DataSet CustomFilterOptionForIndividualLevel()
        {
            var customFilterOptionInformation = new DataSet { Locale = CultureInfo.InvariantCulture };
            var customFliterInfoInformation = new DataTable { Locale = CultureInfo.InvariantCulture };
            customFliterInfoInformation.Locale = CultureInfo.InvariantCulture;
            customFliterInfoInformation.Clear();
            customFliterInfoInformation.Columns.Add("ID", typeof(int));
            customFliterInfoInformation.Columns.Add("Name", typeof(string));
            customFliterInfoInformation.Columns.Add("UserId", typeof(int));
            customFliterInfoInformation.Columns.Add("AccessRight", typeof(string));
            customFliterInfoInformation.Columns.Add("ToMeSharedAsUser", typeof(string));
            customFliterInfoInformation.Columns.Add("ToMeSharedAsDept", typeof(string));
            var dataRow = customFliterInfoInformation.NewRow();
            dataRow["ID"] = 190;
            dataRow["Name"] = "Test custom filter";
            dataRow["UserId"] = 114834;
            dataRow["AccessRight"] = DBNull.Value;
            dataRow["ToMeSharedAsUser"] = SharingAccessType.Write;
            dataRow["ToMeSharedAsDept"] = SharingAccessType.Read;
            customFliterInfoInformation.Rows.Add(dataRow);
            customFilterOptionInformation.Tables.Add(customFliterInfoInformation);
            return customFilterOptionInformation;
        }

        #endregion
    }
}
