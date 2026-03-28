using LI.BusinessLayer.Company;
using LI.BusinessLayer.Report.UserVisit;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ExportRequest = LI.BusinessLayer.Report.UserVisit.ExportRequest;
using IExcelGenerator = LI.BusinessLayer.Report.UserVisit.IExcelGenerator;
using IExport = LI.BusinessLayer.Report.UserVisit.IExport;

namespace LI.BusinessLayer.Test.Report.UserVisit
{
    /// <summary>
    /// User visit report export test.
    /// </summary>
    [TestClass]
    public class UserVisitReportExportTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target.
        /// </summary>
        private UserVisitReportExport _target;

        /// <summary>
        /// The export
        /// </summary>
        private Mock<IExport> _mockExport;

        /// <summary>
        /// The company list provider.
        /// </summary>
        private Mock<ICompanyListProvider> _mockCompanyListProvider;

        /// <summary>
        /// The excel generator
        /// </summary>
        private Mock<IExcelGenerator> _mockExcelGenerator;

        /// <summary>
        /// The subsite information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockExport = new Mock<IExport>();
            _mockCompanyListProvider = new Mock<ICompanyListProvider>();
            _mockExcelGenerator = new Mock<IExcelGenerator>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCompanySiteAccessRepository.SetupAllProperties();
            _target = new UserVisitReportExport("LI", _mockExport.Object, _mockCompanyListProvider.Object, _mockExcelGenerator.Object, _mockSubSiteInformation.Object, _mockCompanySiteAccessRepository.Object)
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
        /// Scenario: Test method for getting export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetUserDataToExportTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetGovernmentCompanies()).Returns(CompanyData);
            _mockExport.Setup(x => x.GetExportDataForSegment(It.IsAny<ExportRequest>())).Returns(UserVisitReportExportData);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");

            //Act
            var actual = _target.Export(UserVisitReportRequest);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetSegmentDataToExportTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetGovernmentCompanies()).Returns(CompanyData);
            _mockExport.Setup(x => x.GetExportDataForSegment(It.IsAny<ExportRequest>())).Returns(UserVisitReportExportDataForSearchSegment);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");

            //Act
            var actual = _target.Export(UserVisitReportRequest);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data without pass company Id
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetUserDataToExportWithoutCompanyTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");

            //Act
            var actual = _target.Export(UserVisitReportRequestWithoutCompany);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data without pass company Id
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetUserDataToExportWithoutMonth()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockExport.Setup(x => x.GetExportDataForSegment(It.IsAny<ExportRequest>())).Returns(UserVisitReportExportData);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");

            //Act
            var actual = _target.Export(UserVisitReportRequestMonthsForExport);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data without pass company Id
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetUserDataToExportForWeek()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockExport.Setup(x => x.GetExportDataForSegment(It.IsAny<ExportRequest>())).Returns(UserVisitReportExportData);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");

            //Act
            var actual = _target.Export(UserVisitReportRequestForWeek);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data without pass company Id
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetUserDataToExportForMonth()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockExport.Setup(x => x.GetExportDataForSegment(It.IsAny<ExportRequest>())).Returns(UserVisitReportExportData);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");

            //Act
            var actual = _target.Export(UserVisitReportRequestForMonth);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data without getting segment  from solr
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetUserDataToExportWithoutSegment()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySiteAccessList.Where(x => x.CompID == UserVisitReportRequestSegment.LoggedInUserCompanyId).ToList());
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes);
            _mockExport.Setup(x => x.GetExportDataForSegment(It.IsAny<ExportRequest>())).Returns(UserVisitReportExportData);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");

            //Act
            var actual = _target.Export(UserVisitReportRequestSegment);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data with access rights
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetUserDataWithAllAccessRights()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockExport.Setup(x => x.GetExportDataForSegment(It.IsAny<ExportRequest>())).Returns(UserVisitReportExportData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySiteAccessList.Where(x => x.CompID == UserVisitReportRequestSegment.LoggedInUserCompanyId).ToList());
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");

            //Act
            var actual = _target.Export(UserVisitReportRequestWithCompany);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data with access rights
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetUserDataWithAllAccessRightsWeekly()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockExport.Setup(x => x.GetExportDataForSegment(It.IsAny<ExportRequest>())).Returns(UserVisitReportExportData);
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(SiteInformation.ElementAt(0));
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");

            //Act
            var actual = _target.Export(UserVisitReportRequestWithWeekData);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data with exist company
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetUserDataTestWithExistCompany()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockExport.Setup(x => x.GetExportDataForSegment(It.IsAny<ExportRequest>())).Returns(UserVisitReportExportData);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes);
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(SiteInformation.ElementAt(0));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformation.ElementAt(0));
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(SubSites);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");

            //Act
            var actual = _target.Export(UserVisitReportRequestWithCompanyExist);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data with exist company and subsiteid not zero
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetUserDataWithExistCompanyAndSubSiteId()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockExport.Setup(x => x.GetExportDataForSegment(It.IsAny<ExportRequest>())).Returns(UserVisitReportExportData);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes);
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(SiteInformation.ElementAt(0));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformation.ElementAt(0));
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(SubSites);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");

            //Act
            var actual = _target.Export(UserVisitReportRequestWithSubSiteId);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting Segment drill down data
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetSegmentDrilldownNullTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyNullData);

            //Act
            var actual = _target.Export(UserVisitReportRequestForSegment);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data with null
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetUserDataToExportNullTest()
        {
            //Act
            var actual = _target.Export(null);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data with all companies and segment
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetUserDataWithAllCompaniesAndSegment()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockExport.Setup(x => x.GetExportDataForSegment(It.IsAny<ExportRequest>())).Returns(UserVisitReportExportDataForSegment);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes);
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(SiteInformation.ElementAt(0));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformation.ElementAt(0));
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(SubSites);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");

            //Act
            var actual = _target.Export(UserVisitReportRequestWithSegment);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data with all companies and segment
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetUserDataWithAllCompaniesAndSegmentForWeeklyReport()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockExport.Setup(x => x.GetExportDataForSegment(It.IsAny<ExportRequest>())).Returns(UserVisitReportExportDataForSegment);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes);
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(SiteInformation.ElementAt(0));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformation.ElementAt(0));
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(SubSites);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");

            //Act
            var actual = _target.Export(UserVisitReportRequestWithSegmentForWeeklyReport);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data where company type
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetUserDataToExportTestForCompanyType()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyDataWithCompanyType);
            _mockExport.Setup(x => x.GetExportDataForSegment(It.IsAny<ExportRequest>())).Returns(UserVisitReportExportDataForSegment);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes);
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(SiteInformation.ElementAt(0));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformation.ElementAt(0));
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(SubSites);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");

            //Act
            var actual = _target.Export(UserVisitReportRequestWithSegmentForWeeklyReport);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data with all departments
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetUserDataTestWithAllDepartments()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForSegmentWithAllDepartments(It.IsAny<ExportRequest>())).Returns(UserVisitReportExportDataForAllDepartments).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");

            //Act
            var actual = _target.Export(UserVisitReportRequestWithAllDepartments);

            //Assert
            Assert.IsNotNull(actual);
            _mockExport.Verify();
            _mockExcelGenerator.Verify();
            _mockAppUserRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting export segment data with all departments
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetSegmentDataTestWithDepartments()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForSegmentWithAllDepartments(It.IsAny<ExportRequest>())).Returns(UserVisitReportExportDataForDepartment).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");

            //Act
            var actual = _target.Export(UserVisitReportRequestWithAllDepartments);

            //Assert
            Assert.IsNotNull(actual);
            _mockExport.Verify();
            _mockExcelGenerator.Verify();
            _mockAppUserRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting export data with all departments for weekly report
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetUserDataTestWithAllDepartmentsForWeeklyReport()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForSegmentWithAllDepartments(It.IsAny<ExportRequest>())).Returns(UserVisitReportExportDataForAllDepartments).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");

            //Act
            var actual = _target.Export(UserVisitReportRequestWithAllDepartmentsForWeeklyReport);

            //Assert
            Assert.IsNotNull(actual);
            _mockExport.Verify();
            _mockExcelGenerator.Verify();
            _mockAppUserRepository.Verify();
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        private static List<CompanyData> CompanyData
        {
            get
            {
                return new List<CompanyData>
                    {
                        new CompanyData{CompanyId = 1,CompanyName = "Test1"},
                        new CompanyData{CompanyId = 2,CompanyName = "Test2"},
                        new CompanyData{CompanyId = 3,CompanyName = "Test3"}
                    };
            }
        }

        /// <summary>
        /// Gets the company data with company type.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        private static List<CompanyData> CompanyDataWithCompanyType
        {
            get
            {
                return new List<CompanyData>
                    {
                        new CompanyData{CompanyId = 1,CompanyName = "Test1", PilotType = PilotType.Customer},
                        new CompanyData{CompanyId = 2,CompanyName = "Test2", CompanyType = "REGULAR"},
                        new CompanyData{CompanyId = 3,CompanyName = "Test3", CompanyType = "GOVERNMENT"},
                        new CompanyData{CompanyId = 4,CompanyName = "Test3", CompanyType = "UNIVERSITY"}
                    };
            }
        }

        /// <summary>
        /// Gets the list of company site access information.
        /// </summary>
        /// <value>
        /// The company site access information.
        /// </value>
        public static ICollection<CompanySiteAccessDTO> CompanySiteAccessList
        {
            get
            {
                return new List<CompanySiteAccessDTO>
                {
                    new CompanySiteAccessDTO {ID = 1, ThemeColor = "#0000", SiteID = 1},
                    new CompanySiteAccessDTO {ID = 2, ThemeColor = "#23000", SiteID = 1}
                };
            }
        }

        /// <summary>
        /// Gets the site information.
        /// </summary>
        /// <value>
        /// The site information.
        /// </value>
        public static ICollection<SiteInformationDTO> SiteInformation
        {
            get
            {
                return new List<SiteInformationDTO>
                    {
                        new SiteInformationDTO {  ID = 1,Name = "Legal Intelligence",Code = "LI",DefaultTheme = "Red",IsDefault = true}
                    };
            }
        }

        /// <summary>
        /// Gets the sub sites.
        /// </summary>
        /// <value>
        /// The sub sites.
        /// </value>
        public static ICollection<Model.BusinessModel.SubSite.SubSiteInformation> SubSites
        {
            get
            {
                return new List<Model.BusinessModel.SubSite.SubSiteInformation>
                    {
                        new Model.BusinessModel.SubSite.SubSiteInformation {  Id = 1,Name = "Legal Intelligence",Code = "LI",DefaultTheme = "Red",IsDefault = true}
                    };
            }
        }

        /// <summary>
        /// Gets the company null data.
        /// </summary>
        /// <value>
        /// The company null data.
        /// </value>
        private static ICollection<CompanyData> CompanyNullData
        {
            get { return null; }
        }

        /// <summary>
        /// Gets the get bytes.
        /// </summary>
        /// <value>
        /// The get bytes.
        /// </value>
        private static byte[] GetBytes
        {
            get
            {
                const string someScenario = "R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==";
                return Convert.FromBase64String(someScenario);
            }
        }

        /// <summary>
        /// Gets the user visit report request.
        /// </summary>
        /// <value>
        /// The user visit report request.
        /// </value>
        public static UserVisitReportRequest UserVisitReportRequest
        {
            get
            {
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { -5034 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    Sites = new List<int> { 1, 2, 3 },
                    Segment = "alle uitgevers",
                    SubSiteId = 1
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request without company.
        /// </summary>
        /// <value>
        /// The user visit report request without company.
        /// </value>
        public static UserVisitReportRequest UserVisitReportRequestWithoutCompany
        {
            get
            {
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("10-08-2015", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    Sites = new List<int> { 1, 2, 3 },
                    LoggedInUserCompanyId = 2,
                    Segment = "alle uitgevers",
                    SubSiteId = 1
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request months for export.
        /// </summary>
        /// <value>
        /// The user visit report request months for export.
        /// </value>
        public static UserVisitReportRequest UserVisitReportRequestMonthsForExport
        {
            get
            {
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("10-08-2018", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    Sites = new List<int> { 1, 2, 3 },
                    LoggedInUserCompanyId = 2,
                    Segment = "alle uitgevers",
                    SubSiteId = 1
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request for week.
        /// </summary>
        /// <value>
        /// The user visit report request for week.
        /// </value>
        public static UserVisitReportRequest UserVisitReportRequestForWeek
        {
            get
            {
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("10-08-2015", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    Sites = new List<int> { 1, 2, 3 },
                    LoggedInUserCompanyId = 2,
                    Segment = "alle uitgevers",
                    SubSiteId = 1
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request for month.
        /// </summary>
        /// <value>
        /// The user visit report request for month.
        /// </value>
        public static UserVisitReportRequest UserVisitReportRequestForMonth
        {
            get
            {
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("10-08-2016", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    Sites = new List<int> { 1, 2, 3 },
                    LoggedInUserCompanyId = 2,
                    Segment = "alle uitgevers",
                    SubSiteId = 1
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request segment.
        /// </summary>
        /// <value>
        /// The user visit report request segment.
        /// </value>
        public static UserVisitReportRequest UserVisitReportRequestSegment
        {
            get
            {
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("10-08-2016", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    Sites = new List<int> { 1, 2, 3 },
                    LoggedInUserCompanyId = 2,
                    Segment = "abh",
                    SubSiteId = 1
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request with company.
        /// </summary>
        /// <value>
        /// The user visit report request with company.
        /// </value>
        public static UserVisitReportRequest UserVisitReportRequestWithCompany
        {
            get
            {
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 2 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("10-08-2016", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    Sites = new List<int> { 1, 2, 3 },
                    LoggedInUserCompanyId = 2,
                    Segment = "alle uitgevers",
                    SubSiteId = 0,
                    IsCompanyAdmin = true
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request with week data.
        /// </summary>
        /// <value>
        /// The user visit report request with week data.
        /// </value>
        public static UserVisitReportRequest UserVisitReportRequestWithWeekData
        {
            get
            {
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 2 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("10-08-2015", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Week,
                    Sites = new List<int> { 1, 2, 3 },
                    LoggedInUserCompanyId = 2,
                    Segment = "alle uitgevers",
                    SubSiteId = 1
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request with company exist.
        /// </summary>
        /// <value>
        /// The user visit report request with company exist.
        /// </value>
        public static UserVisitReportRequest UserVisitReportRequestWithCompanyExist
        {
            get
            {
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 2 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("10-08-2017", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Week,
                    Sites = new List<int> { 1, 2, 3 },
                    LoggedInUserCompanyId = 5,
                    Segment = "alle uitgevers",
                    SubSiteId = 0
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request with sub site identifier.
        /// </summary>
        /// <value>
        /// The user visit report request with sub site identifier.
        /// </value>
        public static UserVisitReportRequest UserVisitReportRequestWithSubSiteId
        {
            get
            {
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 2 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("10-08-2017", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    Sites = new List<int> { 1, 2, 3 },
                    LoggedInUserCompanyId = 5,
                    Segment = "alle uitgevers",
                    SubSiteId = 1
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request with segment.
        /// </summary>
        /// <value>
        /// The user visit report request with segment.
        /// </value>
        public static UserVisitReportRequest UserVisitReportRequestWithSegment
        {
            get
            {
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("10-08-2017", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    Sites = new List<int> { 1, 2, 3 },
                    LoggedInUserCompanyId = 5,
                    Segment = "All",
                    SubSiteId = 1
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request with all departments.
        /// </summary>
        /// <value>
        /// The user visit report request with all departments.
        /// </value>
        public static UserVisitReportRequest UserVisitReportRequestWithAllDepartments
        {
            get
            {
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 2 },
                    DepartmentName = "all",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("10-08-2017", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    Sites = new List<int> { 1, 2, 3 },
                    LoggedInUserCompanyId = 5,
                    Segment = "All",
                    SubSiteId = 1
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request with all departments for weekly report.
        /// </summary>
        /// <value>
        /// The user visit report request with all departments for weekly report.
        /// </value>
        public static UserVisitReportRequest UserVisitReportRequestWithAllDepartmentsForWeeklyReport
        {
            get
            {
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 2 },
                    DepartmentName = "all",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("10-08-2017", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Week,
                    Sites = new List<int> { 1, 2, 3 },
                    LoggedInUserCompanyId = 5,
                    Segment = "All",
                    SubSiteId = 1
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request with segment for weekly report.
        /// </summary>
        /// <value>
        /// The user visit report request with segment for weekly report.
        /// </value>
        public static UserVisitReportRequest UserVisitReportRequestWithSegmentForWeeklyReport
        {
            get
            {
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("10-08-2017", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Week,
                    Sites = new List<int> { 1, 2, 3 },
                    LoggedInUserCompanyId = 5,
                    Segment = "All",
                    SubSiteId = 1
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request for segment.
        /// </summary>
        /// <value>
        /// The user visit report request for segment.
        /// </value>
        public static UserVisitReportRequest UserVisitReportRequestForSegment
        {
            get
            {
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 2 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("10-08-2017", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    Sites = new List<int> { 1, 2, 3 },
                    LoggedInUserCompanyId = 5,
                    Segment = "kluwer",
                    SubSiteId = 1
                };
            }
        }

        /// <summary>
        /// Gets the user usage report export data.
        /// </summary>
        /// <value>
        /// The user usage report export data.
        /// </value>
        public static UserVisitReportExportData UserVisitReportExportData
        {
            get
            {
                return new UserVisitReportExportData
                {
                    UserVisitExportData = SolrSegmentData,
                    ExportMonthlyUserData = UserViewMonthUserExportData,
                    ExportMonthlyViewData = UserViewMonthExportData,
                    ExportWeeklyUserData = UserViewWeekExportData,
                    ExportWeeklyViewData = UserViewWeekExportData,
                    ExportYearlyViewData = UserViewYearExportData,
                    ExportYearlyUserData = UserViewYearUserExportData
                };
            }
        }

        /// <summary>
        /// Gets the user visit report export data for segment.
        /// </summary>
        /// <value>
        /// The user visit report export data for segment.
        /// </value>
        public static UserVisitReportExportData UserVisitReportExportDataForSegment
        {
            get
            {
                return new UserVisitReportExportData
                {
                    UserVisitExportData = SolrSegmentData,
                    ExportMonthlyUserData = UserViewMonthUserExportData,
                    ExportMonthlyViewData = UserViewMonthExportData,
                    ExportWeeklyUserData = UserViewWeekExportData,
                    ExportWeeklyViewData = UserViewWeekExportData,
                    ExportYearlyViewData = UserViewYearExportData,
                    ExportYearlyUserData = UserViewYearUserExportData
                };
            }
        }

        /// <summary>
        /// Gets the user visit report export data for search segment.
        /// </summary>
        /// <value>
        /// The user visit report export data for search segment.
        /// </value>
        public static UserVisitReportExportData UserVisitReportExportDataForSearchSegment
        {
            get
            {
                return new UserVisitReportExportData
                {
                    UserVisitExportData = SolrSegmentsData,
                    ExportMonthlyUserData = UserViewMonthUserExportData,
                    ExportMonthlyViewData = UserViewMonthExportData,
                    ExportWeeklyUserData = UserViewWeekExportData,
                    ExportWeeklyViewData = UserViewWeekExportData,
                    ExportYearlyViewData = UserViewYearExportData,
                    ExportYearlyUserData = UserViewYearUserExportData
                };
            }
        }

        /// <summary>
        /// Gets the user visit report export data for all departments.
        /// </summary>
        /// <value>
        /// The user visit report export data for all departments.
        /// </value>
        public static UserVisitReportExportData UserVisitReportExportDataForAllDepartments
        {
            get
            {
                return new UserVisitReportExportData
                {
                    UserVisitExportData = SolrSegmentDataForAllDepartments,
                    ExportMonthlyUserData = UserViewMonthUserExportData,
                    ExportMonthlyViewData = UserViewMonthExportData,
                    ExportWeeklyUserData = UserViewWeekExportData,
                    ExportWeeklyViewData = UserViewWeekExportData,
                    ExportYearlyViewData = UserViewYearExportData,
                    ExportYearlyUserData = UserViewYearUserExportData
                };
            }
        }

        /// <summary>
        /// Gets the user visit report export data for department.
        /// </summary>
        /// <value>
        /// The user visit report export data for department.
        /// </value>
        public static UserVisitReportExportData UserVisitReportExportDataForDepartment
        {
            get
            {
                return new UserVisitReportExportData
                {
                    UserVisitExportData = SolrSegmentDepartmentData,
                    ExportMonthlyUserData = UserViewMonthUserExportData,
                    ExportMonthlyViewData = UserViewMonthExportData,
                    ExportWeeklyUserData = UserViewWeekExportData,
                    ExportWeeklyViewData = UserViewWeekExportData,
                    ExportYearlyViewData = UserViewYearExportData,
                    ExportYearlyUserData = UserViewYearUserExportData
                };
            }
        }

        /// <summary>
        /// Gets the solr Segment data.
        /// </summary>
        /// <value>
        /// The solr Segment data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static ICollection<Dictionary<string, List<VisitReportExportData>>> SolrSegmentDepartmentData
        {
            get
            {
                return new List<Dictionary<string, List<VisitReportExportData>>>
                {
                    new Dictionary<string, List<VisitReportExportData>>
                    {
                        {
                            CompanyFilterType.AllCompanies, UserReportExportDatas
                        },
                        {
                            "Segment1±Test2", UserReportExportDatas
                        },
                        {
                            "Segment24±Test111", UserReportExportDatas
                        }
                    },
                    new Dictionary<string, List<VisitReportExportData>>
                    {
                        {
                            CompanyFilterType.AllCompanies, UserReportExportDatas
                        },
                        {
                            "Segment2±Test", UserReportExportDatas
                        },
                        {
                            "Segment54±Test1211", UserReportExportDatas
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the solr Segment data.
        /// </summary>
        /// <value>
        /// The solr Segment data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static ICollection<Dictionary<string, List<VisitReportExportData>>> SolrSegmentData
        {
            get
            {
                return new List<Dictionary<string, List<VisitReportExportData>>>
                {
                    new Dictionary<string, List<VisitReportExportData>>
                    {
                        {
                            "Segment1±Test2", UserReportExportDatas
                        },
                        {
                            "Segment2±Test", UserReportExportDatas
                        },
                        {
                            "Segment24±Test111", UserReportExportDatas
                        }
                    },
                    new Dictionary<string, List<VisitReportExportData>>
                    {
                        {
                            "Segment1±Test2", UserReportExportDatas
                        },
                        {
                            "Segment2±Test", UserReportExportDatas
                        },
                        {
                            "Segment54±Test1211", UserReportExportDatas
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the user report export datas.
        /// </summary>
        /// <value>
        /// The user report export datas.
        /// </value>
        private static List<VisitReportExportData> UserReportExportDatas
        {
            get
            {
                return new List<VisitReportExportData>
                {
                    new VisitReportExportData {SegmentName = "Segment1", Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                    new VisitReportExportData {SegmentName = "Segment2",Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                };
            }
        }

        /// <summary>
        /// Gets the solr segments data.
        /// </summary>
        /// <value>
        /// The solr segments data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static ICollection<Dictionary<string, List<VisitReportExportData>>> SolrSegmentsData
        {
            get
            {
                return new List<Dictionary<string, List<VisitReportExportData>>>
                {
                    new Dictionary<string, List<VisitReportExportData>>
                    {
                        {
                            "1", new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                            }
                        },
                        {
                            "2", new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                            }
                        },
                        {
                            "3", new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                            }
                        },
                        {
                            "4", new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                            }
                        },
                        {
                            CompanyFilterType.AllCompanies, new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2015", Period = "3", TotalViewCount = 10, UniqueUserViewCount = 1}

                            }
                        }

                    },
                    new Dictionary<string, List<VisitReportExportData>>
                    {
                        {
                            "1", new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                            }
                        },
                        {
                            "2", new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                            }
                        },
                        {
                            "3", new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                            }
                        },
                        {
                            "4", new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                            }
                        },
                        {
                            CompanyFilterType.AllCompanies, new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2015", Period = "3", TotalViewCount = 10, UniqueUserViewCount = 1}
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the solr segment data for all departments.
        /// </summary>
        /// <value>
        /// The solr segment data for all departments.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static ICollection<Dictionary<string, List<VisitReportExportData>>> SolrSegmentDataForAllDepartments
        {
            get
            {
                return new List<Dictionary<string, List<VisitReportExportData>>>
                {
                    new Dictionary<string, List<VisitReportExportData>>
                    {
                        {
                            "IT±Segment1±Test2", new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 5, UniqueUserViewCount = 1 }
                            }
                        },
                        {
                            "-geen-±Segment1±Test2", new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                            }
                        },
                        {
                            "Lab±Segment1±Test2", new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                            }
                        },
                        {
                            "New±Segment1±Test2", new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                            }
                        }
                    },
                    new Dictionary<string, List<VisitReportExportData>>
                    {
                        {
                            "IT±Segment1±Test2", new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                            }
                        },
                        {
                            "-geen-±Segment1±Test2", new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                            }
                        },
                        {
                            "Lab±Segment1±Test2", new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                            }
                        },
                        {
                            "New±Segment1±Test2", new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the user view month export data.
        /// </summary>
        /// <value>
        /// The user view month export data.
        /// </value>
        public static ICollection<UserVisitExportData> UserViewMonthExportData
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Segment = "new1", TotalSearchTypes = TotalSearchTypes()},
                        new UserVisitExportData {Segment = "new1", TotalSearchTypes = TotalSearchTypes()}
                    };
            }

        }

        /// <summary>
        /// Gets the user view year export data.
        /// </summary>
        /// <value>
        /// The user view year export data.
        /// </value>
        public static ICollection<UserVisitExportData> UserViewYearExportData
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Segment = "new1",  TotalSearchTypes = TotalSearchTypes()},
                        new UserVisitExportData {Segment = "new1",  TotalSearchTypes = TotalSearchTypes()}
                    };
            }

        }

        /// <summary>
        /// Gets the user view year user export data.
        /// </summary>
        /// <value>
        /// The user view year user export data.
        /// </value>
        public static ICollection<UserVisitExportData> UserViewYearUserExportData
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Segment = "new1",  TotalSearchTypes = TotalSearchTypes()},
                        new UserVisitExportData {Segment = "new1", TotalSearchTypes = TotalSearchTypes()}
                    };
            }

        }

        /// <summary>
        /// Gets the user view week export data.
        /// </summary>
        /// <value>
        /// The user view week export data.
        /// </value>
        public static ICollection<UserVisitExportData> UserViewWeekExportData
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Segment = "new1", TotalSearchTypes = TotalSearchTypes()},
                        new UserVisitExportData {Segment = "new1", TotalSearchTypes = TotalSearchTypes()},
                        new UserVisitExportData {Segment = "new13", TotalSearchTypes = TotalSearchTypes()},
                        new UserVisitExportData {Segment = "new14",  TotalSearchTypes = TotalSearchTypes()}
                    };
            }
        }

        /// <summary>
        /// Gets the user usage view month user export data.
        /// </summary>
        /// <value>
        /// The user usage view month user export data.
        /// </value>
        public static ICollection<UserVisitExportData> UserViewMonthUserExportData
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Segment = "new1",  TotalSearchTypes = TotalSearchTypes()},
                        new UserVisitExportData {Segment = "new1",  TotalSearchTypes = TotalSearchTypes()}
                    };
            }
        }

        /// <summary>
        /// Totals the search types.
        /// </summary>
        /// <returns>
        /// Returns total search type data.
        /// </returns>
        private static Dictionary<string, string> TotalSearchTypes()
        {
            var globalPlaceholders = new Dictionary<string, string>
                    {
                        {"test1", "123"},
                        {"test 2", "1234"}
                    };
            return globalPlaceholders;
        }

        #endregion
    }
}
