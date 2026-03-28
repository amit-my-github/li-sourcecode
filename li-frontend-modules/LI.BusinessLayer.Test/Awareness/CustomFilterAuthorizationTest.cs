using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Custom filter authorization test class
    /// </summary>
    [TestClass]
    public class CustomFilterAuthorizationTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICustomFilterAuthorization _target;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock pre selection profiles repository
        /// </summary>
        private Mock<IPreSelectionProfilesRepository> _mockPreSelectionProfilesRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockPreSelectionProfilesRepository = new Mock<IPreSelectionProfilesRepository>();
            _mockAlertRepository.SetupAllProperties();
            _target = new CustomFilterAuthorization("LI", _mockAlertRepository.Object, _mockSubSiteInformation.Object, _mockPreSelectionProfilesRepository.Object)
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
        /// Scenario: Test Authorize custom filter access with unauthorized user
        /// Expectation: Result should be false
        /// </summary>
        [TestMethod]
        public void AuthorizeCustomFilterAccessWithUnauthorizedUserTest()
        {
            //Arrange
            _mockAlertRepository.Setup(x => x.GetAccessibleCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(GenerateInvalidTestData).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();

            //Act
            var actual = _target.AuthorizeCustomFilter(PreSelectionProfileData, CustomFilterAuthorizationMode.Access);

            //Assert
            Assert.IsFalse(actual);
            _mockAlertRepository.Verify();
            _mockSubSiteInformation.Verify();
        }

        /// <summary>
        /// Scenario: Test Authorize custom filter access with authorized user
        /// Expectation: Result should be true
        /// </summary>
        [TestMethod]
        public void AuthorizeCustomFilterWithAuthorizedUserTest()
        {
            //Arrange
            _mockAlertRepository.Setup(x => x.GetAccessibleCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(GenerateTestData()).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();

            //Act
            var actual = _target.AuthorizeCustomFilter(PreSelectionProfileData, CustomFilterAuthorizationMode.Access);

            //Assert
            Assert.IsTrue(actual);
            _mockAlertRepository.Verify();
            _mockSubSiteInformation.Verify();
        }

        /// <summary>
        /// Scenario: Test Authorize custom filter access without accessible custom filter
        /// Expectation: Result should be false
        /// </summary>
        [TestMethod]
        public void AuthorizeCustomFilterAccessWithoutAccessibleCustomFilterTest()
        {
            //Arrange
            _mockAlertRepository.Setup(x => x.GetAccessibleCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(GenerateZeroCountTestData).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();

            //Act
            var actual = _target.AuthorizeCustomFilter(PreSelectionProfileData, CustomFilterAuthorizationMode.Access);

            //Assert
            Assert.IsFalse(actual);
            _mockAlertRepository.Verify();
            _mockSubSiteInformation.Verify();
        }


        /// <summary>
        /// Scenario: Test Authorize custom filters access with unauthorized user
        /// Expectation: Result should be false
        /// </summary>
        [TestMethod]
        public void AuthorizeCustomFiltersFromIdsAccessWithUnauthorizedUserTest()
        {
            //Arrange
            const int userId = 12;
            const int companyId = 1;

            var customFilterIds = new [] {123, 225};
            _mockAlertRepository.Setup(x => x.GetAccessibleCustomFilters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int []>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(GenerateInvalidTestDataForMultipalIds()).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();

            //Act
            var actual = _target.AuthorizeMultipleCustomFilters(userId, companyId, customFilterIds);

            //Assert
            Assert.IsFalse(actual);
            _mockAlertRepository.Verify();
            _mockSubSiteInformation.Verify();
        }

        /// <summary>
        /// Scenario: Test Authorize custom filters access with authorized user
        /// Expectation: Result should be true
        /// </summary>
        [TestMethod]
        public void AuthorizeCustomFiltersFromIdsWithAuthorizedUserTest()
        {
            //Arrange
            const int userId = 12;
            const int companyId = 1;
            var customFilterIds = new[] { 123, 225 };
            _mockAlertRepository.Setup(x => x.GetAccessibleCustomFilters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int[]>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(GenerateTestDataForMultipalIds()).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();

            //Act
            var actual = _target.AuthorizeMultipleCustomFilters(userId, companyId, customFilterIds);

            //Assert
            Assert.IsTrue(actual);
            _mockAlertRepository.Verify();
            _mockSubSiteInformation.Verify();
        }

        /// <summary>
        /// Scenario: Test Authorize custom filters access without accessible custom filter
        /// Expectation: Result should be false
        /// </summary>
        [TestMethod]
        public void AuthorizeCustomFiltersFromIdsAccessWithoutAccessibleCustomFilterTest()
        {
            //Arrange
            const int userId = 12;
            const int companyId = 1;
            var customFilterIds = new[] { 123, 225 };
            _mockAlertRepository.Setup(x => x.GetAccessibleCustomFilters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int[]>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(GenerateZeroCountTestData()).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();

            //Act
            var actual = _target.AuthorizeMultipleCustomFilters(userId, companyId, customFilterIds);

            //Assert
            Assert.IsFalse(actual);
            _mockAlertRepository.Verify();
            _mockSubSiteInformation.Verify();
        }

        /// <summary>
        /// Scenario: Test Authorize custom filters no access without accessible custom filter
        /// Expectation: Result should be false
        /// </summary>
        [TestMethod]
        public void CustomFiltersAuthorizationFalseTest()
        {
            //Arrange
            const int userId = 12;
            const int companyId = 1;
            const int customFilterId = 122;
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();

            //Act
            var actual = _target.Authenticate(userId, customFilterId, companyId, CustomFilterAuthorizationMode.Owner);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test authorize custom filters access accessible custom filter
        /// Expectation: Result should be true
        /// </summary>
        [TestMethod]
        public void CustomFiltersAuthorizationTest()
        {
            //Arrange
            const int userId = 12;
            const int companyId = 1;
            const int customFilterId = 122;
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 }).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterRequest);

            //Act
            var actual = _target.Authenticate(userId, customFilterId, companyId, CustomFilterAuthorizationMode.Owner);

            //Assert
            Assert.IsTrue(actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the pre selection profile data.
        /// </summary>
        /// <value>
        /// The pre selection profile data.
        /// </value>
        private static PreSelectionProfileDTO PreSelectionProfileData
        {
            get
            {
                return new PreSelectionProfileDTO
                {
                    AwarenessId = 123,
                    UserID = 12,
                    CompanyId = 1
                };
            }
        }

        /// <summary>
        /// Generates the test data.
        /// </summary>
        /// <returns>
        /// Returns Data set
        /// </returns>
        private static DataSet GenerateTestData()
        {
            var customFilterAccessData = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dt = new DataTable { Locale = CultureInfo.InvariantCulture };
            dt.Columns.Add("CustomFilterId", typeof(int));

            var dr = dt.NewRow();
            dr["CustomFilterId"] = 123;
            dt.Rows.Add(dr);

            customFilterAccessData.Tables.Add(dt);
            return customFilterAccessData;
        }

        /// <summary>
        /// Generates the invalid test data.
        /// </summary>
        /// <returns></returns>
        private static DataSet GenerateInvalidTestData()
        {
            var customFilterAccessData = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dt = new DataTable { Locale = CultureInfo.InvariantCulture };
            dt.Columns.Add("CustomFilterId", typeof(int));

            var dr = dt.NewRow();
            dr["CustomFilterId"] = 123;
            dt.Rows.Add(dr);
            var dr1 = dt.NewRow();
            dr1["CustomFilterId"] = 124;
            dt.Rows.Add(dr1);
            customFilterAccessData.Tables.Add(dt);
            return customFilterAccessData;
        }

        /// <summary>
        /// Generates the test data for multipal ids.
        /// </summary>
        /// <returns>
        /// Returns Data set
        /// </returns>
        private static DataSet GenerateTestDataForMultipalIds()
        {
            var customFilterAccessData = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable.Columns.Add("CustomFilterId", typeof(int));

            var dataRow = dataTable.NewRow();
            dataRow["CustomFilterId"] = 123;
            dataTable.Rows.Add(dataRow);
            var dr1 = dataTable.NewRow();
            dr1["CustomFilterId"] = 225;
            dataTable.Rows.Add(dr1);
            customFilterAccessData.Tables.Add(dataTable);
            return customFilterAccessData;
        }

        /// <summary>
        /// Generates the invalid test data for multipal ids.
        /// </summary>
        /// <returns>
        /// Returns Data set
        /// </returns>
        private static DataSet GenerateInvalidTestDataForMultipalIds()
        {
            var customFilterAccessData = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable.Columns.Add("CustomFilterId", typeof(int));

            var dataRow = dataTable.NewRow();
            dataRow["CustomFilterId"] = 123;
            dataTable.Rows.Add(dataRow);
            customFilterAccessData.Tables.Add(dataTable);
            return customFilterAccessData;
        }

        /// <summary>
        /// Generates the zero count test data.
        /// </summary>
        /// <returns>
        /// Returns Data set
        /// </returns>
        private static DataSet GenerateZeroCountTestData()
        {
            var customFilterAccessData = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dt = new DataTable { Locale = CultureInfo.InvariantCulture };
            dt.Columns.Add("CustomFilterId", typeof(int));
            customFilterAccessData.Tables.Add(dt);
            return customFilterAccessData;
        }

        /// <summary>
        /// Customs the filter data.
        /// </summary>
        /// <returns>
        /// Returns custom filter data
        /// </returns>
        private static DataSet CustomFilterRequest()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dt = new DataTable { Locale = CultureInfo.InvariantCulture };
            dt.Columns.Add("CustomFilterId", typeof(int));
            data.Tables.Add(dt);

            var dr = dt.NewRow();
            dr["CustomFilterId"] = 1;
            dt.Rows.Add(dr);

            return data;
        }

        #endregion
    }
}
