using LI.BusinessLayer.Company;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Producers;
using LI.BusinessLayer.Report.ApplicationUsage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Logging;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using CompanyData = LI.Model.BusinessModel.Company.CompanyData;
using SearchType = LI.Data.Entity.SearchType;

namespace LI.BusinessLayer.Test.Report.ApplicationUsage
{
    /// <summary>
    /// Application usage report export test class.
    /// </summary>
    [TestClass]
    public class ApplicationUsageReportExportTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target.
        /// </summary>
        private ApplicationUsageReportExport _target;

        /// <summary>
        /// The export
        /// </summary>
        private Mock<IExport> _mockExport;

        /// <summary>
        /// The search type repository.
        /// </summary>
        private Mock<ISearchTypeRepository> _mockSearchTypeRepository;

        /// <summary>
        /// The company list provider.
        /// </summary>
        private Mock<ICompanyListProvider> _mockCompanyListProvider;

        /// <summary>
        /// The excel generator
        /// </summary>
        private Mock<IExcelGenerator> _mockExcelGenerator;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock event producer
        /// </summary>
        private Mock<IEventProducer> _mockEventProducer;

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
            _mockSearchTypeRepository = new Mock<ISearchTypeRepository>();
            _mockSearchTypeRepository.SetupAllProperties();
            _mockCompanyListProvider = new Mock<ICompanyListProvider>();
            _mockExcelGenerator = new Mock<IExcelGenerator>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockMailManager = new Mock<IMailManager>();
            _mockEventProducer = new Mock<IEventProducer>();
            _target = new ApplicationUsageReportExport("LI", _mockExport.Object, _mockSearchTypeRepository.Object, _mockCompanyListProvider.Object, _mockExcelGenerator.Object, _mockAppUserRepository.Object, _mockMailManager.Object, _mockEventProducer.Object)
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
        /// Scenario: Test method for sending application usage data
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendApplicationUsageDataTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetGovernmentCompanies()).Returns(CompanyData).Verifiable();
            _mockExport.Setup(x => x.GetApplicationDataToExport(It.IsAny<ApplicationUsageReportRequest>())).Returns(ExportReportData).Verifiable();
            _mockSearchTypeRepository.Setup(x => x.GetSearchTypes(It.IsAny<List<decimal>>())).Returns(SearchTypes).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ApplicationUsageReportRequest>(), It.IsAny<ExportReportData>(), It.IsAny<List<SearchType>>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.Send(ApplicationUsageReportRequest);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetGovernmentCompanies(), Times.Once);
            _mockExport.Verify(x => x.GetApplicationDataToExport(It.IsAny<ApplicationUsageReportRequest>()), Times.Once);
            _mockSearchTypeRepository.Verify(x => x.GetSearchTypes(It.IsAny<List<decimal>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ApplicationUsageReportRequest>(), It.IsAny<ExportReportData>(), It.IsAny<List<SearchType>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending application usage data without pass company Id
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendApplicationDataWithoutCompanyTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockExport.Setup(x => x.GetApplicationDataToExport(It.IsAny<ApplicationUsageReportRequest>())).Returns(ExportReportData).Verifiable();
            _mockSearchTypeRepository.Setup(x => x.GetSearchTypes(It.IsAny<List<decimal>>())).Returns(SearchTypes).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ApplicationUsageReportRequest>(), It.IsAny<ExportReportData>(), It.IsAny<List<SearchType>>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.Send(ApplicationUsageReportRequestWithoutCompany);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockExport.Verify(x => x.GetApplicationDataToExport(It.IsAny<ApplicationUsageReportRequest>()), Times.Once);
            _mockSearchTypeRepository.Verify(x => x.GetSearchTypes(It.IsAny<List<decimal>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ApplicationUsageReportRequest>(), It.IsAny<ExportReportData>(), It.IsAny<List<SearchType>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendNullRequestTest()
        {
            //Act
            _target.Send(null);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetGovernmentCompanies(), Times.Never);
            _mockExport.Verify(x => x.GetApplicationDataToExport(It.IsAny<ApplicationUsageReportRequest>()), Times.Never);
            _mockSearchTypeRepository.Verify(x => x.GetSearchTypes(It.IsAny<List<decimal>>()), Times.Never);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ApplicationUsageReportRequest>(), It.IsAny<ExportReportData>(), It.IsAny<List<SearchType>>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for getting send language data
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendApplicationUsageTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetGovernmentCompanies()).Returns(CompanyData).Verifiable();
            _mockExport.Setup(x => x.GetApplicationDataToExport(It.IsAny<ApplicationUsageReportRequest>())).Returns(ExportReportData).Verifiable();
            _mockSearchTypeRepository.Setup(x => x.GetSearchTypes(It.IsAny<List<decimal>>())).Returns(SearchTypesData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ApplicationUsageReportRequest>(), It.IsAny<ExportReportData>(), It.IsAny<List<SearchType>>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.Send(ApplicationUsageReportRequest);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetGovernmentCompanies(), Times.Once);
            _mockExport.Verify(x => x.GetApplicationDataToExport(It.IsAny<ApplicationUsageReportRequest>()), Times.Once);
            _mockSearchTypeRepository.Verify(x => x.GetSearchTypes(It.IsAny<List<decimal>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ApplicationUsageReportRequest>(), It.IsAny<ExportReportData>(), It.IsAny<List<SearchType>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendApplicationUsageReportNullTest()
        {
            //Act
            _target.SendApplicationUsageReport(null);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportClassicApplicationUsageReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the application usage report.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendApplicationUsageReportTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportClassicApplicationUsageReportEvent>())).Verifiable();

            //Act
            _target.SendApplicationUsageReport(ApplicationUsageReportRequest);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportClassicApplicationUsageReportEvent>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the search types.
        /// </summary>
        /// <value>
        /// The search types.
        /// </value>
        private static List<SearchType> SearchTypesData
        {
            get
            {
                return new List<SearchType>
                {
                    new SearchType{SearchTypeID = 1,Name = "Eenvoudig zoeken"},
                    new SearchType{SearchTypeID = 2,Name = "Uitgebreid zoeken"},
                    new SearchType{SearchTypeID = 3,Name = "Aanpassen zoektekst op resultatenpagina"},
                    new SearchType{SearchTypeID = 4,Name = "SRU / XML-interface zoeken"}
                };
            }
        }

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
        /// Gets the search types.
        /// </summary>
        /// <value>
        /// The search types.
        /// </value>
        private static List<SearchType> SearchTypes
        {
            get
            {
                return new List<SearchType>
                    {
                        new SearchType{SearchTypeID = 1,Name = "Test1"},
                        new SearchType{SearchTypeID = 2,Name = "Test2"},
                        new SearchType{SearchTypeID = 3,Name = "Test3"},
                        new SearchType{SearchTypeID = 4,Name = "Test4"}
                    };
            }
        }

        /// <summary>
        /// Gets the get application usage report request.
        /// </summary>
        /// <value>
        /// The get application usage report request.
        /// </value>
        private static ApplicationUsageReportRequest ApplicationUsageReportRequest
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { -5034 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    SubSiteId = null,
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the application usage report request demo without company.
        /// </summary>
        /// <value>
        /// The application usage report request demo without company.
        /// </value>
        private static ApplicationUsageReportRequest ApplicationUsageReportRequestWithoutCompany
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    SubSiteId = null,
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        private static ExportReportData ExportReportData
        {
            get
            {
                return new ExportReportData
                {
                    WeeklyData = ExportDataWeekly,
                    QuarterlyData = ExportDataQuarterly,
                    MonthlyData = ExportDataMonthly,
                    YearlyData = ExportDataYearly
                };
            }
        }

        /// <summary>
        /// Gets the export data weekly.
        /// </summary>
        /// <value>
        /// The export data weekly.
        /// </value>
        private static List<ExportData> ExportDataWeekly
        {
            get
            {
                return new List<ExportData>
                {
                   new ExportData{Year = 2015,Subtype = 1,SearchTypeId = 1,UniqueUsers = 2,SearchesTotal = 10},
                   new ExportData{Year = 2015,Subtype = 1,SearchTypeId = 2,UniqueUsers = 2,SearchesTotal = 20},
                   new ExportData{Year = 2015,Subtype = 1,SearchTypeId = 3,UniqueUsers = 2,SearchesTotal = 30}
                };
            }
        }
        /// <summary>
        /// Gets the export data monthly.
        /// </summary>
        /// <value>
        /// The export data monthly.
        /// </value>
        private static List<ExportData> ExportDataMonthly
        {
            get
            {
                return new List<ExportData>
                {
                   new ExportData{Year = 2015,Subtype = 2,SearchTypeId = 1,UniqueUsers = 2,SearchesTotal = 10},
                   new ExportData{Year = 2015,Subtype = 2,SearchTypeId = 2,UniqueUsers = 2,SearchesTotal = 20},
                   new ExportData{Year = 2015,Subtype = 2,SearchTypeId = 3,UniqueUsers = 2,SearchesTotal = 30},
                   new ExportData{Year = 2015,Subtype = 2,SearchTypeId = 4,UniqueUsers = 2,SearchesTotal = 40}
                };
            }
        }

        /// <summary>
        /// Gets the export data quarterly.
        /// </summary>
        /// <value>
        /// The export data quarterly.
        /// </value>
        private static List<ExportData> ExportDataQuarterly
        {
            get
            {
                return new List<ExportData>
                {
                   new ExportData{Year = 2015,Subtype = 3,SearchTypeId = 1,UniqueUsers = 2,SearchesTotal = 10},
                   new ExportData{Year = 2015,Subtype = 3,SearchTypeId = 2,UniqueUsers = 2,SearchesTotal = 20},
                   new ExportData{Year = 2015,Subtype = 3,SearchTypeId = 3,UniqueUsers = 2,SearchesTotal = 30},
                   new ExportData{Year = 2015,Subtype = 3,SearchTypeId = 4,UniqueUsers = 2,SearchesTotal = 40}
                };
            }
        }

        /// <summary>
        /// Gets the export data yearly.
        /// </summary>
        /// <value>
        /// The export data yearly.
        /// </value>
        private static List<ExportData> ExportDataYearly
        {
            get
            {
                return new List<ExportData>
                {
                   new ExportData{Year = 2015,SearchTypeId = 1,UniqueUsers = 2,SearchesTotal = 10},
                   new ExportData{Year = 2015,SearchTypeId = 2,UniqueUsers = 2,SearchesTotal = 20},
                   new ExportData{Year = 2015,SearchTypeId = 3,UniqueUsers = 2,SearchesTotal = 30},
                   new ExportData{Year = 2015,SearchTypeId = 4,UniqueUsers = 2,SearchesTotal = 40}
                };
            }
        }

        #endregion
    }
}
