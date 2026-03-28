using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports.GeneralReport;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Company list provider test class
    /// </summary>
    [TestClass]
    public class CompanyListProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICompanyListProvider _target;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock publisher repository
        /// </summary>
        private Mock<IPublisherRepository> _mockPublisherRepository;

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
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCompanyRepository.SetupAllProperties();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockPublisherRepository.SetupAllProperties();
            _target = new CompanyListProvider("LI", new CompanyListParser("LI"), _mockCompanyRepository.Object, _mockPublisherRepository.Object)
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
        /// Scenario: Test method get recently viewed company by user
        /// Expectation: Result should not null and contains list of companydata.
        /// </summary>
        [TestMethod]
        public void GetRecentlyViewedCompaniesTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetRecentlyViewedCompanies(It.IsAny<int>())).Returns(CompanyListTestData.CompanyDataSet);

            //Act
            var actual = (List<CompanyData>)_target.GetRecentlyViewedCompanies(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual[0].CompanyId, "CompanyId are not equal");
            Assert.AreEqual("Test A", actual[0].CompanyName, "CompanyName are not equal");
            Assert.AreEqual(new DateTime(2015, 07, 01, 00, 00, 00), actual[0].ContractStartDate, "ContractStartDate are not equal");
            Assert.AreEqual(new DateTime(2016, 07, 01, 00, 00, 00), actual[0].ContractEndDate, "ContractEndDate are not equal");
            Assert.AreEqual(100, actual[0].MaximumUser, "MaximumUser are not equal");
            Assert.AreEqual(50, actual[0].TotalPaidUser, "TotalPaidUser are not equal");
            Assert.AreEqual(5, actual[0].TotalFreeUser, "TotalFreeUser are not equal");
            Assert.AreEqual(CompanyType.Publisher, actual[0].CompanyType, "CompanyType are not equal");
        }

        /// <summary>
        /// Scenario: Test method get recently viewed company by user for null
        /// Expectation: Result should be null and contains list of companydata.
        /// </summary>
        [TestMethod]
        public void GetRecentlyViewedCompaniesNullTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetRecentlyViewedCompanies(It.IsAny<int>())).Returns(CompanyListTestData.EmptyData);

            //Act
            var actual = _target.GetRecentlyViewedCompanies(1);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method get company list based on searching, sorting and paging criteria
        /// Expectation: Result should be null and contains list of companydata.
        /// </summary>
        [TestMethod]
        public void GetCompanyListTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanyList(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(CompanyListTestData.CompanyDataSet);

            //Act
            var actual = _target.GetCompanyList(RequestData);

            //Assert
            Assert.IsNotNull(actual);
            var companyList = (List<CompanyData>)actual.CompanyList;
            Assert.AreEqual(1, companyList[0].CompanyId, "CompanyId are not equal");
            Assert.AreEqual("Test A", companyList[0].CompanyName, "CompanyName are not equal");
            Assert.AreEqual(new DateTime(2015, 07, 01, 00, 00, 00), companyList[0].ContractStartDate, "ContractStartDate are not equal");
            Assert.AreEqual(new DateTime(2016, 07, 01, 00, 00, 00), companyList[0].ContractEndDate, "ContractEndDate are not equal");
            Assert.AreEqual(100, companyList[0].MaximumUser, "MaximumUser are not equal");
            Assert.AreEqual(50, companyList[0].TotalPaidUser, "TotalPaidUser are not equal");
            Assert.AreEqual(5, companyList[0].TotalFreeUser, "TotalFreeUser are not equal");
            Assert.AreEqual(CompanyType.Publisher, companyList[0].CompanyType, "CompanyType are not equal");
            Assert.AreEqual(40, actual.TotalResult, "Total result are not equal");
        }

        /// <summary>
        /// Scenario: Test method get company list based on searching, sorting and paging criteria for null
        /// Expectation: Result should be null and contains list of companydata.
        /// </summary>
        [TestMethod]
        public void GetCompanyListNullTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanyList(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(CompanyListTestData.EmptyData);

            //Act
            var actual = _target.GetCompanyList(RequestData);

            //Assert
            Assert.IsNull(actual.CompanyList);
            Assert.AreEqual(0, actual.TotalResult, "Total result is not 0");
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetCompanyListNullRequestTest()
        {
            //Act
            var actual = _target.GetCompanyList(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to parse sort order with empty string
        /// Expectation: Result should not null and should return Name as sort order.
        /// </summary>
        [TestMethod]
        public void ParseSortOrderEmptyTest()
        {
            //Arrange
            const string expectedSortOrder = "Name";

            //Act
            var po = new PrivateType(typeof(CompanyListProvider));
            var actual = po.InvokeStatic("ParseSortOrder", new object[] { string.Empty }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedSortOrder, actual, "Sort order is not Name");
        }

        /// <summary>
        /// Scenario: Test method to parse sort order with invalid input
        /// Expectation: Result should not null and should return Name as sort order.
        /// </summary>
        [TestMethod]
        public void ParseSortOrderInvalidTest()
        {
            //Arrange
            const string expectedSortOrder = "Name";

            //Act
            var po = new PrivateType(typeof(CompanyListProvider));
            var actual = po.InvokeStatic("ParseSortOrder", new object[] { "Test" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedSortOrder, actual, "Sort order is not Name");
        }

        /// <summary>
        /// Scenario: Test method to parse sort order for name 
        /// Expectation: Result should not null and should return Name as sort order.
        /// </summary>
        [TestMethod]
        public void ParseSortOrderForNameTest()
        {
            //Arrange
            const string expectedSortOrder = "Name";

            //Act
            var po = new PrivateType(typeof(CompanyListProvider));
            var actual = po.InvokeStatic("ParseSortOrder", new object[] { CompanyListSortOrder.CompanyName }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedSortOrder, actual, "Sort order is not Name");
        }

        /// <summary>
        /// Scenario: Test method to parse sort order for contract start date 
        /// Expectation: Result should not null and should return contractstartdate as sort order.
        /// </summary>
        [TestMethod]
        public void ParseSortOrderForStartDateTest()
        {
            //Arrange
            const string expectedSortOrder = "Contract_Start";

            //Act
            var po = new PrivateType(typeof(CompanyListProvider));
            var actual = po.InvokeStatic("ParseSortOrder", new object[] { CompanyListSortOrder.ContractStartDate }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedSortOrder, actual, "Sort order is not contract start date");
        }

        /// <summary>
        /// Scenario: Test method to parse sort order for contract end date 
        /// Expectation: Result should not null and should return contractstartdate as sort order.
        /// </summary>
        [TestMethod]
        public void ParseSortOrderForEndDateTest()
        {
            //Arrange
            const string expectedSortOrder = "ContractEndDateSort";

            //Act
            var po = new PrivateType(typeof(CompanyListProvider));
            var actual = po.InvokeStatic("ParseSortOrder", new object[] { CompanyListSortOrder.ContractEndDate }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedSortOrder, actual, "Sort order is not contract end date");
        }

        /// <summary>
        /// Scenario: Request to check if give company exist 
        /// Expectation: it should return true
        /// </summary>
        [TestMethod]
        public void IsCompanyExistTest()
        {
            //Arrange
            const bool expected = true;
            _mockCompanyRepository.Setup(x => x.IsCompanyExist(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.IsCompanyExist(1);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Request to check if give company exist when not exist company passed
        /// Expectation: it should return false
        /// </summary>
        [TestMethod]
        public void IsCompanyExistForFalseCaseTest()
        {
            //Arrange
            const bool expected = false;
            _mockCompanyRepository.Setup(x => x.IsCompanyExist(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.IsCompanyExist(1);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Request to get company list excluding selected company
        /// Expectation: it should return company list
        /// </summary>
        [TestMethod]
        public void GetCompanyListExcludingSelectedCompanyTest()
        {
            //Arrange
            const int excludedCompanyId = 3;
            _mockCompanyRepository.Setup(x => x.GetCompanyListExcludingSelectedCompany(It.IsAny<int>())).Returns(CompanyDtoList);

            //Act
            var actual = (List<CompanyData>)_target.GetCompanyListExcludingSelectedCompany(excludedCompanyId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(CompanyDataList[0].CompanyId, actual[0].CompanyId);
            Assert.AreEqual(CompanyDataList[0].CompanyName, actual[0].CompanyName);
            Assert.AreEqual(CompanyDataList[1].CompanyId, actual[1].CompanyId);
            Assert.AreEqual(CompanyDataList[1].CompanyName, actual[1].CompanyName);
        }

        /// <summary>
        /// Scenario: Request to get companies for dossier report
        /// Expectation: it should return companies for dossier report.
        /// </summary>
        [TestMethod]
        public void GetAllCompaniesTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompaniesForDossierReport()).Returns(CompanyDtoList);

            //Act
            var actual = (List<CompanyData>)_target.GetCompanies();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(CompanyDataList[0].CompanyId, actual[0].CompanyId);
            Assert.AreEqual(CompanyDataList[0].CompanyName, actual[0].CompanyName);
            Assert.AreEqual(CompanyDataList[1].CompanyId, actual[1].CompanyId);
            Assert.AreEqual(CompanyDataList[1].CompanyName, actual[1].CompanyName);
        }

        /// <summary>
        /// Scenario: Test method get government companies
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetGovernmentCompaniesTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetGovernmentCompanies()).Returns(CompanyDtoList);

            //Act
            var actual = _target.GetGovernmentCompanies();

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method get companies by name
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetCompaniesByNameTest()
        {
            //Arrange
            _mockPublisherRepository.Setup(x => x.GetPublisherByCompanyId(It.IsAny<int>())).Returns(PublisherData);
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyDtoList);
            _mockCompanyRepository.Setup(x => x.GetCompaniesName(It.IsAny<string>(), It.IsAny<int>())).Returns(PublisherCompanyDtoList);

            //Act
            var actual = _target.GetCompaniesByName("a", true, 2, false);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method get publisher companies by name
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetPublisherCompaniesByNameTest()
        {
            //Arrange
            _mockPublisherRepository.Setup(x => x.GetPublisherByCompanyId(It.IsAny<int>())).Returns(PublisherData);
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(PublisherCompanyDtoList);
            _mockCompanyRepository.Setup(x => x.GetCompaniesName(It.IsAny<string>(), It.IsAny<int>())).Returns(PublisherCompanyDtoList);

            //Act
            var actual = _target.GetCompaniesByName("a", true, 2, false);

            //Assert
            Assert.IsNotNull(actual);
            var companies = actual as List<CompanyData>;
            Assert.IsNotNull(companies);
            Assert.AreEqual("test company 2", companies[0].CompanyName);
            Assert.AreEqual("test company 3", companies[1].CompanyName);
        }

        /// <summary>
        /// Scenario: Test method get sdu publisher companies by name
        /// Expectation: Result should not be null
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
        [TestMethod]
        public void GetSduPublisherCompaniesByNameTest()
        {
            //Arrange
            _mockPublisherRepository.Setup(x => x.GetPublisherByCompanyId(It.IsAny<int>())).Returns(SduPublisherData);
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(PublisherCompanyDtoList);
            _mockCompanyRepository.Setup(x => x.GetCompaniesName(It.IsAny<string>(), It.IsAny<int>())).Returns(PublisherCompanyDtoList);

            //Act
            var actual = _target.GetCompaniesByName("a", true, 2, false);

            //Assert
            Assert.IsNotNull(actual);
            var companies = actual as List<CompanyData>;
            Assert.IsNotNull(companies);
            Assert.AreEqual("test company", companies[0].CompanyName);
            Assert.AreEqual("test company 2", companies[1].CompanyName);
        }

        /// <summary>
        /// Scenario: Test method get bju publisher companies by name
        /// Expectation: Result should not be null
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        [TestMethod]
        public void GetBjuPublisherCompaniesByNameTest()
        {
            //Arrange
            _mockPublisherRepository.Setup(x => x.GetPublisherByCompanyId(It.IsAny<int>())).Returns(BjuPublisherData);
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(PublisherCompanyDtoList);
            _mockCompanyRepository.Setup(x => x.GetCompaniesName(It.IsAny<string>(), It.IsAny<int>())).Returns(PublisherCompanyDtoList);

            //Act
            var actual = _target.GetCompaniesByName("a", true, 2, false);

            //Assert
            Assert.IsNotNull(actual);
            var companies = actual as List<CompanyData>;
            Assert.IsNotNull(companies);
            Assert.AreEqual("test company 2", companies[0].CompanyName);
            Assert.AreEqual("test company 3", companies[1].CompanyName);
            Assert.IsTrue(companies[0].IsAllowReportingToPublisherBju);
            Assert.IsTrue(companies[0].IsAllowReportingToPublisherSdu);
        }

        /// <summary>
        /// Scenario: Test method get companies by name where publisher is null
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetCompaniesByNameWithoutPublisherTest()
        {
            //Arrange
            _mockPublisherRepository.Setup(x => x.GetPublisherByCompanyId(It.IsAny<int>())).Returns(PublisherNullData);

            //Act
            var actual = _target.GetCompaniesByName("ab", true, 4, true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Request to get company statistics data counts with product id.
        /// Expectation: The GetCompanyStatisticsDataCounts function should return company statistics data counts.
        /// </summary>
        [TestMethod]
        public void GetCompanyStatisticsDataCountsTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanyStatisticsDataCounts(It.IsAny<DateTime>())).Returns(CompanyStatisticsDataCountsData);

            //Act
            var actual = _target.GetCompanyStatisticsDataCounts();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(CompanyStatisticsCounts.BlockedUsers, actual.BlockedUsers);
            Assert.AreEqual(CompanyStatisticsCounts.DeactivatedUsers, actual.DeactivatedUsers);
            Assert.AreEqual(CompanyStatisticsCounts.ExpiredCustomers, actual.ExpiredCustomers);
            Assert.AreEqual(CompanyStatisticsCounts.GovernmentCustomers, actual.GovernmentCustomers);
            Assert.AreEqual(CompanyStatisticsCounts.GovernmentUsers, actual.GovernmentUsers);
            Assert.AreEqual(CompanyStatisticsCounts.LastUsedUsers, actual.LastUsedUsers);
            Assert.AreEqual(CompanyStatisticsCounts.LoggedInUsers, actual.LoggedInUsers);
            Assert.AreEqual(CompanyStatisticsCounts.NotYetActiveCustomers, actual.NotYetActiveCustomers);
            Assert.AreEqual(CompanyStatisticsCounts.NotYetActiveUsers, actual.NotYetActiveUsers);
            Assert.AreEqual(CompanyStatisticsCounts.PilotCustomers, actual.PilotCustomers);
            Assert.AreEqual(CompanyStatisticsCounts.PilotUsers, actual.PilotUsers);
            Assert.AreEqual(CompanyStatisticsCounts.PublishersCustomers, actual.PublishersCustomers);
            Assert.AreEqual(CompanyStatisticsCounts.PublishersUsers, actual.PublishersUsers);
            Assert.AreEqual(CompanyStatisticsCounts.RegularCustomers, actual.RegularCustomers);
            Assert.AreEqual(CompanyStatisticsCounts.RegularUsers, actual.RegularUsers);
            Assert.AreEqual(CompanyStatisticsCounts.StudentUsers, actual.StudentUsers);
            Assert.AreEqual(CompanyStatisticsCounts.TotalCustomerCount, actual.TotalCustomerCount);
            Assert.AreEqual(CompanyStatisticsCounts.TotalUserCount, actual.TotalUserCount);
            Assert.AreEqual(CompanyStatisticsCounts.UnconfirmedUsers, actual.UnconfirmedUsers);
            Assert.AreEqual(CompanyStatisticsCounts.UniversitiesCustomers, actual.UniversitiesCustomers);
            Assert.AreEqual(CompanyStatisticsCounts.UniversitiesUsers, actual.UniversitiesUsers);
        }

        /// <summary>
        /// Scenario: Test method get companies.
        /// Expectation: Result should contains companies.
        /// </summary>
        [TestMethod]
        public void GetCompaniesTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanies(It.IsAny<bool>())).Returns(CompanyDtoList);

            //Act
            var actual = _target.GetCompanies(false);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: when user add feature access for company that time given company dropdown data 
        /// Expectation: Result should be company data from given selected feature
        /// </summary>
        [TestMethod]
        public void GetActiveCompaniesForFeatureAccessTest()
        {
            //Arrange
            const long featureId = 1;
            _mockCompanyRepository.Setup(x => x.GetActiveCompaniesForFeatureAccess(It.IsAny<long>())).Returns(CompanyDtoList);

            //Act
            var actual = _target.GetActiveCompaniesForFeatureAccess(featureId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(actual.Count, CompanyDtoList.Count);
            Assert.AreEqual(actual.ElementAt(0).CompanyId, CompanyDtoList[0].CompID);
            Assert.AreEqual(actual.ElementAt(0).CompanyName, CompanyDtoList[0].Name);
            Assert.AreEqual(actual.ElementAt(1).CompanyId, CompanyDtoList[1].CompID);
            Assert.AreEqual(actual.ElementAt(1).CompanyName, CompanyDtoList[1].Name);
        }

        /// <summary>
        /// Scenario: when user add feature access for company that time given company dropdown data 
        /// Expectation: Result should be null when given featureId will be zero
        /// </summary>
        [TestMethod]
        public void GetActiveCompaniesForFeatureAccessNullTest()
        {
            //Arrange
            const long featureId = 0;

            //Act
            var actual = _target.GetActiveCompaniesForFeatureAccess(featureId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: When user want to assign the role for feature role access to particular company from list of companies
        /// Expectation: Result should not be null and must contain the list of companies
        /// </summary>
        [TestMethod]
        public void GetActiveCompaniesForFeatureRoleAccessTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetActiveCompaniesForFeatureRoleAccess()).Returns(CompanyDtoList);

            //Act
            var actual = _target.GetActiveCompaniesForFeatureRoleAccess();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(CompanyDtoList.Count, actual.Count);
            Assert.AreEqual(1, actual.ElementAt(0).CompanyId);
            Assert.AreEqual("test company", actual.ElementAt(0).CompanyName);
        }

        /// <summary>
        /// Scenario: When user want to assign the role for feature role access to particular company from list of companies
        /// Expectation: Result should not be null and must contain the list of companies
        /// </summary>
        [TestMethod]
        public void GetActiveCompaniesForFeatureRoleAccessNullTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetActiveCompaniesForFeatureRoleAccess()).Returns((List<CompanyDTO>)null);

            //Act
            var actual = _target.GetActiveCompaniesForFeatureRoleAccess();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Request to get companies for source access rights change report
        /// Expectation: it should return list of companies for source access rights change  report
        /// </summary>
        [TestMethod]
        public void GetCompaniesForSourceAccessRightsChangeReportTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompaniesForSourceAccessRightsChangeReport()).Returns(CompanyDtoList);

            //Act
            var actual = (List<CompanyData>)_target.GetCompaniesForSourceAccessRightsChangeReport();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(CompanyDataList[0].CompanyId, actual[0].CompanyId);
            Assert.AreEqual(CompanyDataList[0].CompanyName, actual[0].CompanyName);
            Assert.AreEqual(CompanyDataList[1].CompanyId, actual[1].CompanyId);
            Assert.AreEqual(CompanyDataList[1].CompanyName, actual[1].CompanyName);
        }

        /// <summary>
        /// Scenario: Test "GetCompanyNameById" method for get company name by company id.
        /// Expectation: it should be return company name of company id.
        /// </summary>
        [TestMethod]
        public void GetCompanyNameByIdTest()
        {
            //Arrange 
            const int companyId = 1;
            const string companyName = "LI";
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns(companyName);

            //Act
            var actual = _target.GetCompanyNameById(companyId);

            //Assert
            Assert.AreEqual(companyName, actual);
        }

        /// <summary>
        /// Scenario: Test "GetCompaniesForNpsDashboardByName" method for get companies by name.
        /// Expectation: Result should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void GetCompaniesForNpsDashboardByNameTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompaniesForNpsDashboardByName(It.IsAny<string>())).Returns(CompanyDtoList);

            //Act
            var actual = _target.GetCompaniesForNpsDashboardByName("a");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetCompaniesForNpsDashboardByName" method for get the companies for NPS dashboard without name.
        /// Expectation: Result should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void GetCompaniesForNpsDashboardByNameWithoutNameTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompaniesForNpsDashboardByName(It.IsAny<string>())).Returns(new List<CompanyDTO>());

            //Act
            var actual = _target.GetCompaniesForNpsDashboardByName(string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "IsAllowNpsDashboardToCompanyAdmin" method for allow NPS dashboard to company admin.
        /// Expectation: it should return true
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void IsAllowNpsDashboardToCompanyAdminTest()
        {
            //Arrange
            const bool expected = true;
            _mockCompanyRepository.Setup(x => x.IsAllowNpsDashboardToCompanyAdmin(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.IsAllowNpsDashboardToCompanyAdmin(1);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsAllowNpsDashboardToCompanyAdmin" method for disallow NPS dashboard to company admin.
        /// Expectation: it should return false
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void IsAllowNpsDashboardToCompanyAdminForFalseCaseTest()
        {
            //Arrange
            const bool expected = false;
            _mockCompanyRepository.Setup(x => x.IsAllowNpsDashboardToCompanyAdmin(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.IsAllowNpsDashboardToCompanyAdmin(1);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "CheckIsSduPublisherCompany" method.
        /// Expectation: it should return list of company ids.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
        [TestMethod]
        public void CheckIsSduPublisherCompanyTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.CheckIsSduPublisher(It.IsAny<ICollection<int>>())).Returns(new List<int> { 1, 2 }).Verifiable();

            //Act
            _target.CheckIsSduPublisherCompany(new List<int> { 1, 2 });

            //Assert
            _mockCompanyRepository.Verify(x => x.CheckIsSduPublisher(new List<int> { 1, 2 }), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "GetCompanyIdsByCustomerSegmentId" method.
        /// Expectation: it should return list of company ids.
        /// </summary>
        [TestMethod]
        public void GetCompanyIdsByCustomerSegmentIdTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanyIdsByCustomerSegmentId(It.IsAny<long>())).Returns(new List<int> { 1, 2 });

            //Act
            var actual= _target.GetCompanyIdsByCustomerSegmentId(2);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.ElementAt(0));
            Assert.AreEqual(2, actual.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test "CheckIsBjuPublisherCompany" method.
        /// Expectation: it should return list of company ids.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        [TestMethod]
        public void CheckIsBjuPublisherCompanyTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.CheckIsBjuPublisher(It.IsAny<ICollection<int>>())).Returns(new List<int> { 1, 2 }).Verifiable();

            //Act
            _target.CheckIsBjuPublisherCompany(new List<int> { 1, 2 });

            //Assert
            _mockCompanyRepository.Verify(x => x.CheckIsBjuPublisher(new List<int> { 1, 2 }), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting general information
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetCompanyDataForGeneralReportTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanyDataForGeneralReport(It.IsAny<ICollection<string>>(),It.IsAny<ICollection<int>>(),It.IsAny<ICollection<long>>(),It.IsAny<ICollection<long>>(),It.IsAny<int>(),It.IsAny<int>(),It.IsAny<int>())).Returns(CompanyDetailsForGeneralReport).Verifiable();

            //Act
            _target.GetCompanyDataForGeneralReport(new GeneralReportRequest(), 1, 20);

            //Assert
            _mockCompanyRepository.Verify(x => x.GetCompanyDataForGeneralReport(It.IsAny<ICollection<string>>(), It.IsAny<ICollection<int>>(), It.IsAny<ICollection<long>>(), It.IsAny<ICollection<long>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "GetCompanyIdsByCustomerSegmentUnitIds" method.
        /// Expectation: it should return list of company ids.
        /// </summary>
        [TestMethod]
        public void GetCompanyIdsByCustomerSegmentUnitIdsTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanyIdsByCustomerSegmentUnitIds(It.IsAny<ICollection<long>>())).Returns(new List<int> { 1, 2 });

            //Act
            var actual = _target.GetCompanyIdsByCustomerSegmentUnitIds(new List<long> { 2 });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.ElementAt(0));
            Assert.AreEqual(2, actual.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test "GetCompanyIdsByCustomerSegmentIds" method.
        /// Expectation: it should return list of company ids.
        /// </summary>
        [TestMethod]
        public void GetCompanyIdsByCustomerSegmentIdsTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanyIdsByCustomerSegmentIds(It.IsAny<ICollection<long>>())).Returns(new List<int> { 1, 2 });

            //Act
            var actual = _target.GetCompanyIdsByCustomerSegmentIds(new List<long> { 2 });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.ElementAt(0));
            Assert.AreEqual(2, actual.ElementAt(1));
        }
        #endregion

        #region TestData

        /// <summary>
        /// Gets the request data.
        /// </summary>
        /// <value>
        /// The request data.
        /// </value>
        private static CompanyListRequest RequestData
        {
            get
            {
                return new CompanyListRequest
                {
                    SearchText = "Test",
                    SortOrder = "Name",
                    StartOffset = 10
                };
            }
        }

        /// <summary>
        /// Gets the publisher dto.
        /// </summary>
        /// <value>
        /// The publisher dto.
        /// </value>
        private static PublisherDTO PublisherData
        {
            get
            {
                return new PublisherDTO
                {
                    Name = "Publisher1",
                    ID = 1
                };
            }
        }

        /// <summary>
        /// Gets the sdu publisher data.
        /// </summary>
        /// <value>
        /// The sdu publisher data.
        /// </value>
        private static PublisherDTO SduPublisherData
        {
            get
            {
                return new PublisherDTO
                {
                    Name = "SDU",
                    ID = 1
                };
            }
        }

        /// <summary>
        /// Gets the bju publisher data.
        /// </summary>
        /// <value>
        /// The bju publisher data.
        /// </value>
        private static PublisherDTO BjuPublisherData =>
            new PublisherDTO
            {
                Name = "BJU",
                ID = 2
            };

        /// <summary>
        /// Gets the publisher null data.
        /// </summary>
        /// <value>
        /// The publisher null data.
        /// </value>
        private static PublisherDTO PublisherNullData
        {
            get { return null; }
        }

        /// <summary>
        /// Gets the company DTO list.
        /// </summary>
        /// <value>
        /// The company DTO list.
        /// </value>
        private static List<CompanyDTO> CompanyDtoList
        {
            get
            {
                var companyDataList = new List<CompanyDTO>();
                var companyData = new CompanyDTO { CompID = 1, Name = "test company" };
                companyDataList.Add(companyData);
                companyData = new CompanyDTO { CompID = 2, Name = "test company 2" };
                companyDataList.Add(companyData);
                return companyDataList;
            }
        }

        /// <summary>
        /// Gets the publisher company dto list.
        /// </summary>
        /// <value>
        /// The publisher company dto list.
        /// </value>
        private static List<CompanyDTO> PublisherCompanyDtoList
        {
            get
            {
                var companyDataList = new List<CompanyDTO>();
                var companyData = new CompanyDTO { CompID = 1, Name = "test company" , IsReportingtoPublisher = false, IsAllowReportingToPublisherSdu = true, IsAllowReportingToPublisherBju = false};
                companyDataList.Add(companyData);
                companyData = new CompanyDTO { CompID = 2, Name = "test company 2",IsReportingtoPublisher = true, IsAllowReportingToPublisherSdu = true, IsAllowReportingToPublisherBju = true };
                companyDataList.Add(companyData);
                companyData = new CompanyDTO { CompID = 3, Name = "test company 3", IsReportingtoPublisher = true, IsAllowReportingToPublisherSdu = false, IsAllowReportingToPublisherBju = true };
                companyDataList.Add(companyData);
                return companyDataList;
            }
        }

        /// <summary>
        /// Gets the company data list.
        /// </summary>
        /// <value>
        /// The company data list.
        /// </value>
        private static List<CompanyData> CompanyDataList
        {
            get
            {
                var companyDataList = new List<CompanyData>();
                var companyData = new CompanyData { CompanyId = 1, CompanyName = "test company" };
                companyDataList.Add(companyData);
                companyData = new CompanyData { CompanyId = 2, CompanyName = "test company 2" };
                companyDataList.Add(companyData);
                return companyDataList;
            }
        }

        /// <summary>
        /// Gets the company statistics data counts data.
        /// </summary>
        /// <value>
        /// The company statistics data counts data.
        /// </value>
        private static DataSet CompanyStatisticsDataCountsData
        {
            get
            {
                var userCountData = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };

                    dataTable.Columns.Add("PilotCustomerCount", typeof(int));
                    var dataRow = dataTable.NewRow();
                    dataRow["PilotCustomerCount"] = 50;
                    dataTable.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable);

                    var dataTable1 = new DataTable { Locale = CultureInfo.InvariantCulture };
                    dataTable1.Columns.Add("RegularCustomerCount", typeof(int));
                    dataRow = dataTable1.NewRow();
                    dataRow["RegularCustomerCount"] = 20;
                    dataTable1.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable1);

                    var dataTable2 = new DataTable { Locale = CultureInfo.InvariantCulture };
                    dataTable2.Columns.Add("PublicationCustomerCount", typeof(int));
                    dataRow = dataTable2.NewRow();
                    dataRow["PublicationCustomerCount"] = 2;
                    dataTable2.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable2);

                    var dataTable3 = new DataTable { Locale = CultureInfo.InvariantCulture };
                    dataTable3.Columns.Add("NotActiveCustomerCount", typeof(int));
                    dataRow = dataTable3.NewRow();
                    dataRow["NotActiveCustomerCount"] = 5;
                    dataTable3.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable3);

                    var dataTable4 = new DataTable { Locale = CultureInfo.InvariantCulture };
                    dataTable4.Columns.Add("ExpiredCustomerCount", typeof(int));
                    dataRow = dataTable4.NewRow();
                    dataRow["ExpiredCustomerCount"] = 2;
                    dataTable4.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable4);

                    var dataTable5 = new DataTable { Locale = CultureInfo.InvariantCulture };
                    dataTable5.Columns.Add("UniversityCustomerCount", typeof(int));
                    dataRow = dataTable5.NewRow();
                    dataRow["UniversityCustomerCount"] = 3;
                    dataTable5.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable5);

                    var dataTable6 = new DataTable { Locale = CultureInfo.InvariantCulture };
                    dataTable6.Columns.Add("GovernmentCustomerCount", typeof(int));
                    dataRow = dataTable6.NewRow();
                    dataRow["GovernmentCustomerCount"] = 6;
                    dataTable6.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable6);

                    var dataTable7 = new DataTable { Locale = CultureInfo.InvariantCulture };
                    dataTable7.Columns.Add("PilotUsersCount", typeof(int));
                    dataRow = dataTable7.NewRow();
                    dataRow["PilotUsersCount"] = 4;
                    dataTable7.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable7);

                    var dataTable8 = new DataTable { Locale = CultureInfo.InvariantCulture };
                    dataTable8.Columns.Add("RegularUserCount", typeof(int));
                    dataRow = dataTable8.NewRow();
                    dataRow["RegularUserCount"] = 12;
                    dataTable8.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable8);

                    var dataTable9 = new DataTable { Locale = CultureInfo.InvariantCulture };
                    dataTable9.Columns.Add("PublisherUserCount", typeof(int));
                    dataRow = dataTable9.NewRow();
                    dataRow["PublisherUserCount"] = 2;
                    dataTable9.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable9);

                    var dataTable10 = new DataTable { Locale = CultureInfo.InvariantCulture };
                    dataTable10.Columns.Add("BlockUserCount", typeof(int));
                    dataRow = dataTable10.NewRow();
                    dataRow["BlockUserCount"] = 1;
                    dataTable10.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable10);

                    var dataTable11 = new DataTable { Locale = CultureInfo.InvariantCulture };
                    dataTable11.Columns.Add("LoggedInUserCount", typeof(int));
                    dataRow = dataTable11.NewRow();
                    dataRow["LoggedInUserCount"] = 0;
                    dataTable11.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable11);

                    var dataTable12 = new DataTable { Locale = CultureInfo.InvariantCulture };
                    dataTable12.Columns.Add("DeactiveUserCount", typeof(int));
                    dataRow = dataTable12.NewRow();
                    dataRow["DeactiveUserCount"] = 15;
                    dataTable12.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable12);

                    var dataTable13 = new DataTable { Locale = CultureInfo.InvariantCulture };
                    dataTable13.Columns.Add("UniversityUsersCount", typeof(int));
                    dataRow = dataTable13.NewRow();
                    dataRow["UniversityUsersCount"] = 3;
                    dataTable13.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable13);

                    var dataTable14 = new DataTable { Locale = CultureInfo.InvariantCulture };
                    dataTable14.Columns.Add("NotYetLoginUserCount", typeof(int));
                    dataRow = dataTable14.NewRow();
                    dataRow["NotYetLoginUserCount"] = 3;
                    dataTable14.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable14);

                    var dataTable15 = new DataTable { Locale = CultureInfo.InvariantCulture };
                    dataTable15.Columns.Add("LastUsedUserCount", typeof(int));
                    dataRow = dataTable15.NewRow();
                    dataRow["LastUsedUserCount"] = 3;
                    dataTable15.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable15);

                    var dataTable16 = new DataTable { Locale = CultureInfo.InvariantCulture };
                    dataTable16.Columns.Add("UnconfirmedUserCount", typeof(int));
                    dataRow = dataTable16.NewRow();
                    dataRow["UnconfirmedUserCount"] = 3;
                    dataTable16.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable16);

                    var dataTable17 = new DataTable { Locale = CultureInfo.InvariantCulture };
                    dataTable17.Columns.Add("GovernmentUserCount", typeof(int));
                    dataRow = dataTable17.NewRow();
                    dataRow["GovernmentUserCount"] = 3;
                    dataTable17.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable17);
                }
                return userCountData;
            }
        }

        /// <summary>
        /// Gets the company statistics counts.
        /// </summary>
        /// <value>
        /// The company statistics counts.
        /// </value>
        private static CompanyStatisticsDataCounts CompanyStatisticsCounts
        {
            get
            {
                return new CompanyStatisticsDataCounts { PilotCustomers = 50, RegularCustomers = 20, PublishersCustomers = 2, NotYetActiveCustomers = 5, ExpiredCustomers = 2, UniversitiesCustomers = 3, GovernmentCustomers = 6, PilotUsers = 4, RegularUsers = 12, PublishersUsers = 2, BlockedUsers = 1, LoggedInUsers = 0, DeactivatedUsers = 15, UniversitiesUsers = 3, NotYetActiveUsers = 3, LastUsedUsers = 3, UnconfirmedUsers = 3, GovernmentUsers = 3, TotalCustomerCount = 88, TotalUserCount = 24 };
            }
        }

        /// <summary>
        /// Gets the company details for general report.
        /// </summary>
        /// <value>
        /// The company details for general report.
        /// </value>
        private static DataSet CompanyDetailsForGeneralReport
        {
            get
            {
                var companyData = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };

                    dataTable.Columns.Add("Name", typeof(string));
                    dataTable.Columns.Add("CompanyType", typeof(string));
                    dataTable.Columns.Add("PilotType", typeof(string));
                    dataTable.Columns.Add("Contract_Start", typeof(DateTime));
                    dataTable.Columns.Add("Contract_End", typeof(DateTime));
                    dataTable.Columns.Add("MaxUsers", typeof(int));
                    dataTable.Columns.Add("SAPId", typeof(string));
                    dataTable.Columns.Add("ActiveUsers", typeof(int));
                    dataTable.Columns.Add("CT", typeof(string));
                    dataTable.Columns.Add("TotalRows", typeof(int));
                    var dataRow = dataTable.NewRow();
                    dataRow["Name"] = "p company";
                    dataRow["CompanyType"] = "REGULAR";
                    dataRow["PilotType"] = "";
                    dataRow["Contract_Start"] = DateTime.Now;
                    dataRow["Contract_End"] = DateTime.Now;
                    dataRow["MaxUsers"] = 100;
                    dataRow["SAPId"] = "12345";
                    dataRow["ActiveUsers"] = 12;
                    dataRow["TotalRows"] = 1;
                    dataTable.Rows.Add(dataRow);
                    companyData.Tables.Add(dataTable);
                }
                return companyData;
            }
        }

        #endregion
    }
}