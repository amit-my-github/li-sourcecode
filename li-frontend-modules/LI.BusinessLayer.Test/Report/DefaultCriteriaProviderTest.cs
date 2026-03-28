using LI.BusinessLayer.Report;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Application;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Source;
using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Report
{
    /// <summary>
    /// Default criteria provider class.
    /// </summary>
    [TestClass]
    public class DefaultCriteriaProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The _target
        /// </summary>
        private DefaultCriteriaProvider _target;

        /// <summary>
        /// The mock report unit of work
        /// </summary>
        private Data.Repository.Report.IReportUnitOfWork _reportUnitOfWork;

        /// <summary>
        /// The _mock application repository
        /// </summary>
        private Mock<IApplicationRepository> _mockApplicationRepository;

        /// <summary>
        /// The _mock application repository
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The _mock sub site information
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The _mock publisher repository.
        /// </summary>
        private Mock<IPublisherRepository> _mockPublisherRepository;

        /// <summary>
        /// The mock customer segment repository
        /// </summary>
        private Mock<ICustomerSegmentRepository> _mockCustomerSegmentRepository;

        /// <summary>
        /// The mock publisher and publication list provider
        /// </summary>
        private Mock<IPublisherAndPublicationListProvider> _mockPublisherAndPublicationListProvider;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock customer segment unit repository
        /// </summary>
        private Mock<ICustomerSegmentUnitRepository> _mockCustomerSegmentUnitRepository;

        /// <summary>
        /// The mock law area provider
        /// </summary>
        private Mock<ILawAreaProvider> _mockLawAreaProvider;

        /// <summary>
        /// The mock publication titles repository
        /// </summary>
        private Mock<IPublicationTitlesRepository> _mockPublicationTitlesRepository;

        /// <summary>
        /// The mock source access rights change repository
        /// </summary>
        private Mock<ISourceAccessRightsChangeRepository> _mockSourceAccessRightsChangeRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockApplicationRepository = new Mock<IApplicationRepository>();
            _mockApplicationRepository.SetupAllProperties();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockCompanySiteAccessRepository.SetupAllProperties();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockCustomerSegmentRepository = new Mock<ICustomerSegmentRepository>();
            _mockPublisherAndPublicationListProvider = new Mock<IPublisherAndPublicationListProvider>();
            _mockPublisherRepository.SetupAllProperties();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCustomerSegmentUnitRepository = new Mock<ICustomerSegmentUnitRepository>();
            _mockLawAreaProvider = new Mock<ILawAreaProvider>();
            _mockPublicationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            _mockSourceAccessRightsChangeRepository = new Mock<ISourceAccessRightsChangeRepository>();
            _reportUnitOfWork = new Data.Repository.Report.ReportUnitOfWork(_mockApplicationRepository.Object, _mockCompanySiteAccessRepository.Object, _mockPublisherRepository.Object, _mockCustomerSegmentRepository.Object, _mockCompanyRepository.Object, _mockCustomerSegmentUnitRepository.Object, _mockPublicationTitlesRepository.Object, _mockSourceAccessRightsChangeRepository.Object);
            _target = new DefaultCriteriaProvider("LI", _mockSubSiteInformation.Object, _mockPublisherAndPublicationListProvider.Object, _reportUnitOfWork, _mockLawAreaProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            InitializeTest();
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
        /// Scenario: Test get application usage report data for company admin method.
        /// Expectation: Response will not be null.
        /// </summary>
        [TestMethod]
        public void GetApplicationReportDataForCompanyAdminTest()
        {
            //Arrange
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySiteAccessData);
            _mockApplicationRepository.Setup(x => x.GetApplicationTypes()).Returns(Applications);

            //Act
            var actual = _target.GetApplicationReportData(1);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test get application usage report data for LI admin method.
        /// Expectation: Response will not be null.
        /// </summary>
        [TestMethod]
        public void GetApplicationReportDataForliAdminTest()
        {
            //Arrange
            _mockApplicationRepository.Setup(x => x.GetApplicationTypes()).Returns(Applications);

            //Act
            var actual = _target.GetApplicationReportData(1);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test get source usage report data for company admin method.
        /// Expectation: Response will not be null.
        /// </summary>
        [TestMethod]
        public void GetSourceReportDataForCompanyAdminTest()
        {
            //Arrange
            _mockPublisherRepository.Setup(x => x.GetPublisherByCompanyId(It.IsAny<int>())).Returns(PublisherData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySiteAccessData);
            _mockApplicationRepository.Setup(x => x.GetApplicationTypes()).Returns(Applications);
            _mockPublisherAndPublicationListProvider.Setup(x => x.GetSourceTypes()).Returns(SourceTypes);

            //Act
            var actual = _target.GetSourceUsageReportData(1);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test get source usage report data for LI admin method.
        /// Expectation: Response will not be null.
        /// </summary>
        [TestMethod]
        public void GetSourceReportDataForliAdminTest()
        {
            //Arrange
            _mockApplicationRepository.Setup(x => x.GetApplicationTypes()).Returns(Applications);
            _mockPublisherAndPublicationListProvider.Setup(x => x.GetSourceTypes()).Returns(SourceTypes);

            //Act
            var actual = _target.GetSourceUsageReportData(1);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test get user visit report data for company admin method.
        /// Expectation: Response will not be null.
        /// </summary>
        [TestMethod]
        public void GetVisitReportDataForCompanyAdminTest()
        {
            //Arrange
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySiteAccessData);
            _mockApplicationRepository.Setup(x => x.GetApplicationTypes()).Returns(Applications);
            _mockCustomerSegmentRepository.Setup(x => x.GetCustomerSegment()).Returns(CustomerSegment);
            _mockCustomerSegmentUnitRepository.Setup(x => x.GetCustomerSegmentUnits()).Returns(CustomerSegmentUnit);

            //Act
            var actual = _target.GetVisitReportData(1);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test get user visit report data for LI admin method.
        /// Expectation: Response will not be null.
        /// </summary>
        [TestMethod]
        public void GetVisitReportDataForliAdminTest()
        {
            //Arrange
            _mockApplicationRepository.Setup(x => x.GetApplicationTypes()).Returns(Applications);

            //Act
            var actual = _target.GetVisitReportData(1);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test get the search report general filters for company admin method.
        /// Expectation: Response will not be null.
        /// </summary>
        [TestMethod]
        public void GetSearchReportGeneralFiltersForCompanyAdminTest()
        {
            //Arrange
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySiteAccessData);
            _mockApplicationRepository.Setup(x => x.GetApplicationTypes()).Returns(Applications);
            _mockCustomerSegmentRepository.Setup(x => x.GetCustomerSegment()).Returns(CustomerSegment);
            _mockCustomerSegmentUnitRepository.Setup(x => x.GetCustomerSegmentUnits()).Returns(CustomerSegmentUnit);

            //Act
            var actual = _target.GetSearchReportGeneralFilters(1);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test get the search report general filters for LI admin method.
        /// Expectation: Response will not be null.
        /// </summary>
        [TestMethod]
        public void GetSearchReportGeneralFiltersForLIAdminTest()
        {
            //Arrange
            _mockApplicationRepository.Setup(x => x.GetApplicationTypes()).Returns(Applications);

            //Act
            var actual = _target.GetSearchReportGeneralFilters(null);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test get the automatic complete report general filters for company admin method.
        /// Expectation: Response will not be null.
        /// </summary>
        [TestMethod]
        public void GetAutoCompleteReportGeneralFiltersForCompanyAdminTest()
        {
            //Arrange
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySiteAccessData);
            _mockCustomerSegmentRepository.Setup(x => x.GetCustomerSegment()).Returns(CustomerSegment);
            _mockCustomerSegmentUnitRepository.Setup(x => x.GetCustomerSegmentUnits()).Returns(CustomerSegmentUnit);

            //Act
            var actual = _target.GetAutoCompleteReportGeneralFilters();

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test get the automatic complete report general filters for LI admin method.
        /// Expectation: Response will not be null.
        /// </summary>
        [TestMethod]
        public void GetAutoCompleteReportGeneralFiltersForLIAdminTest()
        {
            //Arrange
            _mockCustomerSegmentRepository.Setup(x => x.GetCustomerSegment()).Returns(CustomerSegment);
            _mockCustomerSegmentUnitRepository.Setup(x => x.GetCustomerSegmentUnits()).Returns(CustomerSegmentUnit);

            //Act
            var actual = _target.GetAutoCompleteReportGeneralFilters();

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test get source usage report basic filter data with source types.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetSourceUsageGeneralFiltersWithSourceTypeTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockApplicationRepository.Setup(x => x.GetApplicationTypes()).Returns(Applications);
            _mockCustomerSegmentRepository.Setup(x => x.GetCustomerSegment()).Returns(CustomerSegment);
            _mockPublisherAndPublicationListProvider.Setup(x => x.GetPublishers()).Returns(Publishers);
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(null, 0, true)).Returns(Companies);
            _mockCustomerSegmentUnitRepository.Setup(x => x.GetCustomerSegmentUnits()).Returns(CustomerSegmentUnit);
            _mockPublisherAndPublicationListProvider.Setup(x => x.GetSourceTypes()).Returns(SourceTypes);

            //Act
            var actual = _target.GetSourceUsageGeneralFilters(null, false);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Applications.HasItem());
            Assert.IsTrue(actual.SubSiteInformation.HasItem());
            Assert.IsTrue(actual.CustomerSegmentItems.HasItem());
            Assert.IsTrue(actual.Publishers.HasItem());
            Assert.IsTrue(actual.Companies.HasItem());
            Assert.IsTrue(actual.SourceTypes.HasItem());
        }

        /// <summary>
        /// Scenario: Test get source usage report basic filter data from sales admin.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetSourceUsageGeneralFiltersForSalesAdminTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockApplicationRepository.Setup(x => x.GetApplicationTypes()).Returns(Applications);
            _mockCustomerSegmentRepository.Setup(x => x.GetCustomerSegment()).Returns(CustomerSegment);
            _mockPublisherAndPublicationListProvider.Setup(x => x.GetPublishers()).Returns(Publishers);
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(null, 0, true)).Returns(Companies);
            _mockCustomerSegmentUnitRepository.Setup(x => x.GetCustomerSegmentUnits()).Returns(CustomerSegmentUnit);
            _mockPublisherAndPublicationListProvider.Setup(x => x.GetSourceTypes()).Returns(SourceTypes);

            //Act
            var actual = _target.GetSourceUsageGeneralFilters(null, true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Applications.HasItem());
            Assert.IsTrue(actual.SubSiteInformation.HasItem());
            Assert.IsTrue(actual.CustomerSegmentItems.HasItem());
            Assert.IsTrue(actual.Publishers.HasItem());
            Assert.IsTrue(actual.Companies.HasItem());
            Assert.IsTrue(actual.SourceTypes.HasItem());
        }

        /// <summary>
        /// Gets the general report filters test.
        /// </summary>
        [TestMethod]
        public void GetGeneralReportFiltersTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockApplicationRepository.Setup(x => x.GetApplicationTypes()).Returns(Applications);
            _mockCustomerSegmentRepository.Setup(x => x.GetCustomerSegment()).Returns(CustomerSegment);
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(null, 0, true)).Returns(Companies);
            _mockCustomerSegmentUnitRepository.Setup(x => x.GetCustomerSegmentUnits()).Returns(CustomerSegmentUnit);

            //Act
            var actual = _target.GetGeneralReportFilters();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Applications.HasItem());
            Assert.IsTrue(actual.SubSiteInformation.HasItem());
            Assert.IsTrue(actual.CustomerSegmentItems.HasItem());
            Assert.IsTrue(actual.Companies.HasItem());
        }

        /// <summary>
        /// Scenario: Test method get the account managers data.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetAccountManagersTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetAccountManagers()).Returns(new List<string> { "Mr. smit" });

            //Act
            var actual = _target.GetAccountManagers();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Mr. smit", actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test "GetSourceUsageGeneralFilters" method to get the source usage general filters data for company admin.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetSourceUsageGeneralFiltersForCompanyAdminTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockApplicationRepository.Setup(x => x.GetApplicationTypes()).Returns(Applications);
            _mockPublisherAndPublicationListProvider.Setup(x => x.GetPublishersOfCompanies(It.IsAny<ICollection<int>>())).Returns(Publishers);
            _mockPublisherAndPublicationListProvider.Setup(x => x.GetSourceTypes()).Returns(SourceTypes);

            //Act
            var actual = _target.GetSourceUsageGeneralFilters(1, false);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Applications.HasItem());
            Assert.IsTrue(actual.SubSiteInformation.HasItem());
            Assert.IsTrue(actual.Publishers.HasItem());
            Assert.IsFalse(actual.Companies.HasItem());
            Assert.IsFalse(actual.CustomerSegmentItems.HasItem());
            Assert.IsFalse(actual.CustomerSegmentUnitItems.HasItem());
            Assert.IsTrue(actual.SourceTypes.HasItem());
        }

        /// <summary>
        /// Scenario: Test "GetSourceUsageGeneralFilters" method to get the source usage general filters data for company admin and sales admin.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetSourceUsageGeneralFiltersForCompanyAdminAndSalesAdminTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockApplicationRepository.Setup(x => x.GetApplicationTypes()).Returns(Applications);
            _mockCustomerSegmentRepository.Setup(x => x.GetCustomerSegment()).Returns(CustomerSegment);
            _mockPublisherAndPublicationListProvider.Setup(x => x.GetPublishersOfCompanies(It.IsAny<ICollection<int>>())).Returns(Publishers);
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(null, 0, true)).Returns(Companies);
            _mockCustomerSegmentUnitRepository.Setup(x => x.GetCustomerSegmentUnits()).Returns(CustomerSegmentUnit);
            _mockPublisherAndPublicationListProvider.Setup(x => x.GetSourceTypes()).Returns(SourceTypes);

            //Act
            var actual = _target.GetSourceUsageGeneralFilters(1, true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Applications.HasItem());
            Assert.IsTrue(actual.SubSiteInformation.HasItem());
            Assert.IsTrue(actual.Publishers.HasItem());
            Assert.IsTrue(actual.Companies.HasItem());
            Assert.IsTrue(actual.CustomerSegmentItems.HasItem());
            Assert.IsTrue(actual.CustomerSegmentUnitItems.HasItem());
            Assert.IsTrue(actual.SourceTypes.HasItem());
        }

        /// <summary>
        /// Scenario: Test get the library report general filter data.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetLibraryReportGeneralFiltersTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockApplicationRepository.Setup(x => x.GetApplicationTypes()).Returns(Applications);
            _mockCustomerSegmentRepository.Setup(x => x.GetCustomerSegment()).Returns(CustomerSegment);
            _mockPublisherAndPublicationListProvider.Setup(x => x.GetPublishers()).Returns(Publishers);
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(null, 0, true)).Returns(Companies);
            _mockCustomerSegmentUnitRepository.Setup(x => x.GetCustomerSegmentUnits()).Returns(CustomerSegmentUnit);

            //Act
            var actual = _target.GetLibraryReportGeneralFilters();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Applications.HasItem());
            Assert.IsTrue(actual.SubSiteInformation.HasItem());
            Assert.IsTrue(actual.CustomerSegmentItems.HasItem());
            Assert.IsTrue(actual.Publishers.HasItem());
            Assert.IsTrue(actual.Companies.HasItem());
        }

        /// <summary>
        /// Scenario: Test get the catalog usage report general filters data.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetCatalogUsageReportGeneralFiltersTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockApplicationRepository.Setup(x => x.GetApplicationTypes()).Returns(Applications);
            _mockCustomerSegmentRepository.Setup(x => x.GetCustomerSegment()).Returns(CustomerSegment);
            _mockPublisherAndPublicationListProvider.Setup(x => x.GetPublishers()).Returns(Publishers);
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(null, 0, true)).Returns(Companies);
            _mockCustomerSegmentUnitRepository.Setup(x => x.GetCustomerSegmentUnits()).Returns(CustomerSegmentUnit);

            //Act
            var actual = _target.GetCatalogUsageReportGeneralFilters();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Applications.HasItem());
            Assert.IsTrue(actual.SubSiteInformation.HasItem());
            Assert.IsTrue(actual.CustomerSegmentItems.HasItem());
            Assert.IsTrue(actual.Publishers.HasItem());
            Assert.IsTrue(actual.Companies.HasItem());
        }

        /// <summary>
        /// Scenario: Test get the product overview report general filters data.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetProductOverviewReportFiltersTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockPublisherAndPublicationListProvider.Setup(x => x.GetSourceTypes()).Returns(SourceTypes);
            _mockLawAreaProvider.Setup(x => x.GetLawAreas()).Returns(LawAreaResultTestData);

            //Act
            var actual = _target.GetProductOverviewReportFilters(1, false);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.LawAreas.Count);
            Assert.AreEqual(12, actual.SourceTypes.Count);
            Assert.AreEqual(3, actual.SubSiteInformation.Count);
        }

        /// <summary>
        /// Scenario: Test get the product overview report general filters data.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetProductOverviewReportFiltersForSalesAdminTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockPublisherAndPublicationListProvider.Setup(x => x.GetSourceTypes()).Returns(SourceTypes);
            _mockLawAreaProvider.Setup(x => x.GetLawAreas()).Returns(LawAreaResultTestData);
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyDtoList);

            //Act
            var actual = _target.GetProductOverviewReportFilters(null, true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.LawAreas.Count);
            Assert.AreEqual(12, actual.SourceTypes.Count);
            Assert.AreEqual(3, actual.SubSiteInformation.Count);
        }

        /// <summary>
        /// Scenario: Test get the product overview report general filters data.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetProductOverviewReportFiltersForSourceAccessRightTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockPublisherAndPublicationListProvider.Setup(x => x.GetSourceTypes()).Returns(SourceTypes);
            _mockLawAreaProvider.Setup(x => x.GetLawAreas()).Returns(LawAreaResultTestData);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetReportPeriods(It.IsAny<int>(), It.IsAny<int>())).Returns(ReportPeriodDataSet);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Legal intelligence");

            //Act
            var actual = _target.GetProductOverviewReportFilters(1, false);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.LawAreas.Count);
            Assert.AreEqual(12, actual.SourceTypes.Count);
            Assert.AreEqual(3, actual.SubSiteInformation.Count);
            Assert.AreEqual(2, actual.SourceAccessRightsChangeData.Count);
        }

        /// <summary>
        /// Scenario: Test get the bookshop report general filters data.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetBookshopReportGeneralFiltersTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompaniesList);
            _mockPublisherAndPublicationListProvider.Setup(x => x.GetPublishers()).Returns(Publishers);

            //Act
            var actual = _target.GetBookshopReportGeneralFilters();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Companies.Count);
            Assert.AreEqual(5, actual.Publishers.Count);
        }

        /// <summary>
        /// Scenario: Test method to get the users report general filters test.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetUsersReportGeneralFiltersTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockCustomerSegmentRepository.Setup(x => x.GetCustomerSegment()).Returns(CustomerSegment);
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(null, 0, true)).Returns(Companies);
            _mockCustomerSegmentUnitRepository.Setup(x => x.GetCustomerSegmentUnits()).Returns(CustomerSegmentUnit);

            //Act
            var actual = _target.GetUsersReportGeneralFilters();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.SubSiteInformation.HasItem());
            Assert.IsTrue(actual.Companies.HasItem());
            Assert.IsTrue(actual.CustomerSegmentItems.HasItem());
            Assert.IsTrue(actual.CustomerSegmentUnitItems.HasItem());
        }

        /// <summary>
        /// Scenario: Test method to get the NPS report general filters test
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetNpsReportGeneralFiltersTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockCustomerSegmentRepository.Setup(x => x.GetCustomerSegment()).Returns(CustomerSegment);
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(null, 0, true)).Returns(Companies);
            _mockCustomerSegmentUnitRepository.Setup(x => x.GetCustomerSegmentUnits()).Returns(CustomerSegmentUnit);

            //Act
            var actual = _target.GetNpsReportGeneralFilters();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.SubSiteInformation.HasItem());
            Assert.IsTrue(actual.Companies.HasItem());
            Assert.IsTrue(actual.CustomerSegmentItems.HasItem());
            Assert.IsTrue(actual.CustomerSegmentUnitItems.HasItem());
        }

        /// <summary>
        /// Scenario: Test get the wolters kluwer collections report general filters data for company admin.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetWoltersKluwerCollectionsReportFiltersForCompanyAdminTest()
        {
            //Arrange
            var request = new WoltersKluwerCollectionsReportFilterRequest
            {
                CompanyId = 34,
                IsFromSalesReportPage = false,
                IsLIAdministrator = false
            };
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockPublisherAndPublicationListProvider.Setup(x => x.GetSourceTypes()).Returns(SourceTypes);
            _mockLawAreaProvider.Setup(x => x.GetLawAreas()).Returns(LawAreaResultTestData);
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitlesData(It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetPublicationTitlesDetails);

            //Act
            var actual = _target.GetWoltersKluwerCollectionsReportFilters(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.LawAreas.Count);
            Assert.AreEqual(12, actual.SourceTypes.Count);
            Assert.AreEqual(3, actual.SubSiteInformation.Count);
        }

        /// <summary>
        /// Scenario: Test get the wolters kluwer collections report general filters data.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetWoltersKluwerCollectionsReportFiltersTest()
        {
            //Arrange
            var request = new WoltersKluwerCollectionsReportFilterRequest
            {
                CompanyId = 34,
                IsFromSalesReportPage = true,
                IsLIAdministrator = true
            };
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockPublisherAndPublicationListProvider.Setup(x => x.GetSourceTypes()).Returns(SourceTypes);
            _mockLawAreaProvider.Setup(x => x.GetLawAreas()).Returns(LawAreaResultTestData);
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitlesData(It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetPublicationTitlesDetails);
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompaniesList);

            //Act
            var actual = _target.GetWoltersKluwerCollectionsReportFilters(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.LawAreas.Count);
            Assert.AreEqual(12, actual.SourceTypes.Count);
            Assert.AreEqual(3, actual.SubSiteInformation.Count);
            Assert.AreEqual(2, actual.Companies.Count);
        }

        /// <summary>
        /// Scenario: Test get the user satisfaction score report general filters.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetUserSatisfactionScoreReportGeneralFiltersTest()
        {
            //Arrange
            _mockCustomerSegmentRepository.Setup(x => x.GetCustomerSegment()).Returns(CustomerSegment);
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(null, 0, true)).Returns(Companies);
            _mockCustomerSegmentUnitRepository.Setup(x => x.GetCustomerSegmentUnits()).Returns(CustomerSegmentUnit);

            //Act
            var actual = _target.GetUserSatisfactionScoreReportGeneralFilters();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Companies.Count);
            Assert.AreEqual(2, actual.CustomerSegmentItems.Count);
            Assert.AreEqual(4, actual.CustomerSegmentUnitItems.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the publisher data.
        /// </summary>
        /// <value>
        /// The publisher data.
        /// </value>
        private static PublisherDTO PublisherData => new PublisherDTO
        {
            Name = "Publisher1",
            ID = 1
        };

        /// <summary>
        /// Gets the customer segment.
        /// </summary>
        /// <value>
        /// The customer segment.
        /// </value>
        private static List<CustomerSegmentDTO> CustomerSegment => new List<CustomerSegmentDTO>
        {
            new CustomerSegmentDTO
            {
                Name = "Segment1",
                CustomerSegmentUnitId = 45
            },
            new CustomerSegmentDTO
            {
                Name = "Segment2",
                CustomerSegmentUnitId = 45
            }
        };

        /// <summary>
        /// Gets the list of company site access information.
        /// </summary>
        /// <value>
        /// The company site access information.
        /// </value>
        public static List<CompanySiteAccessDTO> CompanySiteAccessData => new List<CompanySiteAccessDTO>
        {
            new CompanySiteAccessDTO {SiteID = 1, SiteName = "Legal Intelligence"},
            new CompanySiteAccessDTO {SiteID = 1, SiteName = "Tax Intelligence"}
        };

        /// <summary>
        /// Gets the applications.
        /// </summary>
        /// <value>
        /// The applications.
        /// </value>
        private static List<Data.Entity.Application> Applications => new List<Data.Entity.Application>
        {
            new Data.Entity.Application {AppID = 1, AppName = "All"},
            new Data.Entity.Application {AppID = 2, AppName = "Website"},
            new Data.Entity.Application {AppID = 3, AppName = "Ipad"}
        };

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        private static ICollection<string> Publishers => new List<string> { "Kluwer", "Diversion", "BJU", "CROW", "Bibis" };

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <value>
        /// The companies.
        /// </value>
        private static ICollection<CompanyDTO> Companies => new List<CompanyDTO>
        {
            new CompanyDTO {CompID = 1, Name = "Legal Intelligence"},
            new CompanyDTO {CompID = 2, Name = "MS Company"},
            new CompanyDTO {CompID = 3, Name = "Internal Company"}
        };

        /// <summary>
        /// Gets the customer segment unit.
        /// </summary>
        /// <value>
        /// The customer segment unit.
        /// </value>
        public static ICollection<CustomerSegmentUnit> CustomerSegmentUnit => new List<CustomerSegmentUnit>
        {
            new CustomerSegmentUnit {  Id = 1,  Name = "Legal" },
            new CustomerSegmentUnit {  Id = 1,  Name = "Tax" },
            new CustomerSegmentUnit {  Id = 1,  Name = "Public" },
            new CustomerSegmentUnit {  Id = 1,  Name = "Other" }
        };

        /// <summary>
        /// Gets the source types.
        /// </summary>
        /// <value>
        /// The source types.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Reports.SourceTypeData.set_Text(System.String)")]
        private static ICollection<Model.BusinessModel.Reports.SourceTypeData> SourceTypes => new List<Model.BusinessModel.Reports.SourceTypeData> {
            new Model.BusinessModel.Reports.SourceTypeData { Text = "GOVMNT", Type = SourceType.Government },
            new Model.BusinessModel.Reports.SourceTypeData { Text = "JOURNAL", Type = SourceType.Journal },
            new Model.BusinessModel.Reports.SourceTypeData { Text = "INTERNAL", Type = SourceType.Internal },
            new Model.BusinessModel.Reports.SourceTypeData { Text = "NEWSLETTER", Type = SourceType.Newsletter },
            new Model.BusinessModel.Reports.SourceTypeData { Text = "COMMENT", Type = SourceType.Comment },
            new Model.BusinessModel.Reports.SourceTypeData { Text = "BOOK", Type = SourceType.Book },
            new Model.BusinessModel.Reports.SourceTypeData { Text = "TOOL", Type = SourceType.Tool },
            new Model.BusinessModel.Reports.SourceTypeData { Text = "DIGIBIEB", Type = SourceType.Digibieb },
            new Model.BusinessModel.Reports.SourceTypeData { Text = "MODEL", Type = SourceType.Model },
            new Model.BusinessModel.Reports.SourceTypeData { Text = "BLOG", Type = SourceType.Blog },
            new Model.BusinessModel.Reports.SourceTypeData { Text = "OTHER", Type = SourceType.Other },
            new Model.BusinessModel.Reports.SourceTypeData { Text = "WEBSITE", Type = SourceType.Website }
        };

        /// <summary>
        /// Gets the law area result test data.
        /// </summary>
        /// <value>
        /// The law area result test data.
        /// </value>
        private static ICollection<string> LawAreaResultTestData => new List<string>
        {
            "Algemeen",
            "Belastingrecht",
            "Sportrecht"
        };

        /// <summary>
        /// Gets the companies list.
        /// </summary>
        /// <value>
        /// The companies list.
        /// </value>
        private static List<CompanyDTO> CompaniesList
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
        /// Gets the publication titles details.
        /// </summary>
        /// <returns>
        /// Returns publication titles details.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetPublicationTitlesDetails()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("AccessCode", typeof(string));
            table.Columns.Add("ID", typeof(int));
            var row = table.NewRow();
            row["Name"] = "KLuwer - Collectie Notariaat Vastgoedrecht Compleet";
            row["AccessCode"] = "KLU_COL_NOTA_VAST_COMP_NW";
            row["ID"] = 1678;
            table.Rows.Add(row);
            row = table.NewRow();
            row["Name"] = "Kluwer - Collectie Omgevingsrecht Basis";
            row["AccessCode"] = "KLU_COL_OMG_BASIS_NW";
            row["ID"] = 3456;
            table.Rows.Add(row);
            row = table.NewRow();
            row["Name"] = "Kluwer - Collectie Arbeidsrecht Basis";
            row["AccessCode"] = "KLU_COL_ARBEID_BASIS_NW";
            row["ID"] = 1555;
            table.Rows.Add(row);
            row = table.NewRow();
            row["Name"] = "Kluwer - Collectie Banking & Finance Compleet";
            row["AccessCode"] = "KLU_COL_BANK_COMP_NW";
            row["ID"] = 1888;
            table.Rows.Add(row);
            row = table.NewRow();
            row["Name"] = "Kluwer - Collectie IE- & ICT-recht Basis";
            row["AccessCode"] = "KLU_COL_IE_BASIS_NW";
            row["ID"] = 1687;
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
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
        /// Gets the report period data set.
        /// </summary>
        /// <value>
        /// The report period data set.
        /// </value>
        private static DataSet ReportPeriodDataSet
        {
            get
            {
                var response = new DataSet("ReportPeriod") { Locale = CultureInfo.InvariantCulture };
                var reportPeriodTable = ReportPeriodDataTable;
                response.Tables.Add(reportPeriodTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the report period data table.
        /// </summary>
        /// <value>
        /// The report period data table.
        /// </value>
        private static DataTable ReportPeriodDataTable
        {
            get
            {
                var selectedData = new DataTable("ReportPeriod") { Locale = CultureInfo.InvariantCulture };
                selectedData.Clear();
                selectedData.Columns.Add("RunId", typeof(long));
                selectedData.Columns.Add("DateAdded", typeof(DateTime));
                var dataRow = selectedData.NewRow();
                dataRow["RunId"] = 2;
                dataRow["DateAdded"] = new DateTime(2019, 03, 02);
                selectedData.Rows.Add(dataRow);
                dataRow = selectedData.NewRow();
                dataRow["RunId"] = 1;
                dataRow["DateAdded"] = new DateTime(2019, 01, 01);
                selectedData.Rows.Add(dataRow);
                return selectedData;
            }
        }

        #endregion
    }
}