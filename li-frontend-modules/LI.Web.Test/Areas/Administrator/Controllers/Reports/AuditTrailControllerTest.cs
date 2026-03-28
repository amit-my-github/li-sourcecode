using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports.AuditTrail;
using LI.Web.Areas.Administrator.Controllers.Reports;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Audit trail controller test class
    /// </summary>
    [TestClass]
    public class AuditTrailControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private AuditTrailController _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new AuditTrailController
            {
                CompanyManagementService = MockCompanyManagementServiceProxy,
                AuditTrailReportService = MockAuditTrailReportServiceProxy
            };
            InitializeController(_target);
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
        /// Scenario: test get report types.
        /// Expectation: returns report types as expected response.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            var auditTrailReport = new AuditTrailReportViewModel { ReportType = GetReportTypes() };

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(auditTrailReport, "Result data should not be null");
            Assert.IsNotNull(auditTrailReport.ReportType);
        }

        /// <summary>
        /// Scenario: test get companies.
        /// Expectation: returns companies as expected response.
        /// </summary>
        [TestMethod]
        public void GetCompaniesTest()
        {
            const bool isShowDeleted = true;
            var companyData = CompanyDetail;
            foreach (var data in companyData)
            {
                data.MarkDeleted = "Y";
                data.DeletedOn = new DateTime(2016, 03, 02);
            }
            //Arrange
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies(true)).Return(companyData).IgnoreArguments();

            //Act
            var actual = _target.GetCompanies(isShowDeleted) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
        }

        /// <summary>
        /// Scenario: test get companies.
        /// Expectation: returns companies as expected response.
        /// </summary>
        [TestMethod]
        public void GetCompaniesWhenShowDeletedFalseTest()
        {
            const bool isShowDeleted = true;
            var companyData = CompanyDetail;
            foreach (var data in companyData)
            {
                data.MarkDeleted = "Y";
            }

            //Arrange
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies(true)).Return(companyData).IgnoreArguments();

            //Act
            var actual = _target.GetCompanies(isShowDeleted) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
        }

        /// <summary>
        /// Scenario: Test Export method.
        /// Expectation: Result should return excel file.
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            var bytes = new byte[] { 1, 2, 3 };
            const string companyName = "LI";
            var auditTrailViewModel = AuditTrailReportViewModel;
            auditTrailViewModel.EndDate = null;
            AuditTrailRequestData.EndDate = DateTime.Now.Date;
            MockAuditTrailReportServiceProxy.Expect(x => x.Export(AuditTrailRequestData)).Return(bytes).IgnoreArguments();
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyNameById(1)).Return(companyName).IgnoreArguments();

            //Act
            var actual = _target.Export(auditTrailViewModel) as FileContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(Infrastructure.Results.ContentResult.GetContentType("EXCEL2007"), actual.ContentType);
            Assert.AreEqual(bytes, actual.FileContents);
        }

        /// <summary>
        /// Scenario: test get audit trails.
        /// Expectation: returns response status as success if get audit trails successfully.
        /// </summary>
        [TestMethod]
        public void GetAuditTrailReportTest()
        {
            //Arrange
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies(true)).Return(CompanyDetail).IgnoreArguments();
            MockAuditTrailReportServiceProxy.Expect(x => x.GetReport(AuditTrailRequestData)).Return(AuditTrailResponseData).IgnoreArguments();

            //Act
            var actual = _target.GetAuditTrailReport(AuditTrailReportViewModel);

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }


        /// <summary>
        /// Scenario: test get audit trails.
        /// Expectation: returns response status as false if get audit trails not successfully.
        /// </summary>
        [TestMethod]
        public void GetAuditTrailReportWithInvalidResponseTest()
        {
            //Arrange
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies(true)).Return(CompanyDetail).IgnoreArguments();
            MockAuditTrailReportServiceProxy.Expect(x => x.GetReport(AuditTrailRequestData)).IgnoreArguments();

            //Act
            var actual = _target.GetAuditTrailReport(new AuditTrailReportViewModel { SelectedReportType = AuditTrailReportType.AdministrationLog, StartDate = "02-01-2014" });

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: When User click on audit trail report page with invalid not search text
        /// Expectation: Actual values should return false as status, and message for invalid text
        /// </summary>
        [TestMethod]
        public void GetAuditTrailReportWithInvalidSearchTextTest()
        {
            //Arrange
            var auditTrailViewModel = AuditTrailReportViewModel;
            auditTrailViewModel.SearchText = "remove \"\"user\"\" data";
            MockAuditTrailReportServiceProxy.Expect(x => x.GetReport(AuditTrailRequestData)).IgnoreArguments();

            //Act
            var actual = _target.GetAuditTrailReport(auditTrailViewModel);

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.SearchResultBlankPhrase, actual.GetObject<string>("valmessage"));
        }

        /// <summary>
        /// Scenario: When User click on audit trail report page with invalid not search text
        /// Expectation: Actual values should return false as status, and message for invalid text
        /// </summary>
        [TestMethod]
        public void GetAuditTrailWithInvalidSearchTextTest()
        {
            //Arrange
            var auditTrailViewModel = AuditTrailReportViewModel;
            auditTrailViewModel.SearchText = "-user";
            MockAuditTrailReportServiceProxy.Expect(x => x.GetReport(AuditTrailRequestData)).IgnoreArguments();

            //Act
            var actual = _target.GetAuditTrailReport(auditTrailViewModel);

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.SearchResultInvalidSearchText, actual.GetObject<string>("valmessage"));
        }

        /// <summary>
        /// Scenario: When User click on audit trail report page with valid search text
        /// Expectation: Actual values should return true as status
        /// </summary>
        [TestMethod]
        public void GetAuditTrailWithValidSearchTextTest()
        {
            //Arrange
            var auditTrailViewModel = AuditTrailReportViewModel;
            auditTrailViewModel.SearchText = "Add user";
            auditTrailViewModel.StartDate = "02-01-2013";
            auditTrailViewModel.EndDate = "02-01-2014";
            MockAuditTrailReportServiceProxy.Expect(x => x.GetReport(AuditTrailRequestData)).Return(AuditTrailResponseData).IgnoreArguments();

            //Act
            var actual = _target.GetAuditTrailReport(auditTrailViewModel);

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: When User click on audit trail report page with invalid search text
        /// Expectation: Actual values should return false as status, and message for invalid text
        /// </summary>
        [TestMethod]
        public void GetAuditTrailReportWithIncorrectSearchTextValidationTest()
        {
            //Arrange
            var auditTrailViewModel = AuditTrailReportViewModel;
            auditTrailViewModel.SearchText = "remove (\"user";
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies(true)).Return(CompanyDetail).IgnoreArguments();
            MockAuditTrailReportServiceProxy.Expect(x => x.GetReport(AuditTrailRequestData)).IgnoreArguments();

            //Act
            var actual = _target.GetAuditTrailReport(auditTrailViewModel);

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.SearchResultInvalidWordClusters, actual.GetObject<string>("valmessage"));
        }

        /// <summary>
        /// Scenario: When User click on audit trail report page with invalid not search text
        /// Expectation: Actual values should return false as status, and message for invalid text
        /// </summary>
        [TestMethod]
        public void GetAuditTrailReportWithInvalidNotSearchTextValidationTest()
        {
            //Arrange
            var auditTrailViewModel = AuditTrailReportViewModel;
            auditTrailViewModel.SearchText = "-\"Add\"";
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies(true)).Return(CompanyDetail).IgnoreArguments();
            MockAuditTrailReportServiceProxy.Expect(x => x.GetReport(AuditTrailRequestData)).IgnoreArguments();

            //Act
            var actual = _target.GetAuditTrailReport(auditTrailViewModel);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.SearchResultInvalidNotText, actual.GetObject<string>("valmessage"));
        }

        /// <summary>
        /// Scenario: When User click on audit trail report page with invalid date
        /// Expectation: Actual values should return false as status, and message for invalid date
        /// </summary>
        [TestMethod]
        public void GetAuditTrailReportWithInvalidDateTest()
        {
            //Arrange
            var auditTrailViewModel = AuditTrailReportViewModel;
            auditTrailViewModel.StartDate = "02-01-2014";
            auditTrailViewModel.EndDate = "02-01-2013";
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies(true)).Return(CompanyDetail).IgnoreArguments();
            MockAuditTrailReportServiceProxy.Expect(x => x.GetReport(AuditTrailRequestData)).IgnoreArguments();

            //Act
            var actual = _target.GetAuditTrailReport(auditTrailViewModel);

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.AdminReportsAuditTrailInvalidDateRange, actual.GetObject<string>("valmessage"));
        }

        /// <summary>
        /// Scenario: When User click on audit trail report page with valid dates
        /// Expectation: Actual values should return true as status
        /// </summary>
        [TestMethod]
        public void GetAuditTrailReportWithValidDateTest()
        {
            //Arrange
            var auditTrailViewModel = AuditTrailReportViewModel;
            auditTrailViewModel.StartDate = "02-01-2013";
            auditTrailViewModel.EndDate = "02-01-2014";
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies(true)).Return(CompanyDetail).IgnoreArguments();
            MockAuditTrailReportServiceProxy.Expect(x => x.GetReport(AuditTrailRequestData)).Return(AuditTrailResponseData).IgnoreArguments();

            //Act
            var actual = _target.GetAuditTrailReport(auditTrailViewModel);

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: When User click on audit trail report page with null end date
        /// Expectation: Actual values should return true as status
        /// </summary>
        [TestMethod]
        public void GetAuditTrailReportWithValidEndDateTest()
        {
            //Arrange
            var auditTrailViewModel = AuditTrailReportViewModel;
            auditTrailViewModel.StartDate = "02-01-2013";
            auditTrailViewModel.EndDate = DateTime.Now.Date.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies(true)).Return(CompanyDetail).IgnoreArguments();
            MockAuditTrailReportServiceProxy.Expect(x => x.GetReport(AuditTrailRequestData)).Return(AuditTrailResponseData).IgnoreArguments();

            //Act
            var actual = _target.GetAuditTrailReport(auditTrailViewModel);

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: When User click on audit trail report page with invalid year date range
        /// Expectation: Actual values should return false as status, and message for invalid date
        /// </summary>
        [TestMethod]
        public void GetAuditTrailReportWithInvalidYearDateRangeTest()
        {
            //Arrange
            var auditTrailViewModel = AuditTrailReportViewModel;
            auditTrailViewModel.StartDate = "02-01-2001";
            auditTrailViewModel.EndDate = DateTime.Now.Date.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies(true)).Return(CompanyDetail).IgnoreArguments();
            MockAuditTrailReportServiceProxy.Expect(x => x.GetReport(AuditTrailRequestData)).Return(AuditTrailResponseData).IgnoreArguments();

            //Act
            var actual = _target.GetAuditTrailReport(auditTrailViewModel);

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.AdminReportsAuditTrailInvalidYearDateRange, actual.GetObject<string>("valmessage"));
        }

        /// <summary>
        /// Scenario: When User click on audit trail report page with null end date
        /// Expectation: Actual values should return true as status
        /// </summary>
        [TestMethod]
        public void GetAuditTrailReportWithNullEndDateTest()
        {
            //Arrange
            var auditTrailViewModel = AuditTrailReportViewModel;
            auditTrailViewModel.StartDate = "02-01-2014";
            auditTrailViewModel.EndDate = null;
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies(true)).Return(CompanyDetail).IgnoreArguments();
            MockAuditTrailReportServiceProxy.Expect(x => x.GetReport(AuditTrailRequestData)).Return(AuditTrailResponseData).IgnoreArguments();

            //Act
            var actual = _target.GetAuditTrailReport(auditTrailViewModel);

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: When User click on audit trail report page with invalid end date
        /// Expectation: Actual values should return true as status
        /// </summary>
        [TestMethod]
        public void GetAuditTrailReportWithInvalidEndDateTest()
        {
            //Arrange
            var auditTrailViewModel = AuditTrailReportViewModel;
            auditTrailViewModel.StartDate = "02-01-2014";
            auditTrailViewModel.EndDate = DateTime.Now.Date.AddDays(1).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies(true)).Return(CompanyDetail).IgnoreArguments();
            MockAuditTrailReportServiceProxy.Expect(x => x.GetReport(AuditTrailRequestData)).Return(AuditTrailResponseData).IgnoreArguments();

            //Act
            var actual = _target.GetAuditTrailReport(auditTrailViewModel);

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.AdminReportsAuditTrailInvalidEndDateMessage, actual.GetObject<string>("valmessage"));
        }

        /// <summary>
        /// Scenario: When User click on audit trail report page with invalid end date
        /// Expectation: Actual values should return false as status, and message for invalid end date
        /// </summary>
        [TestMethod]
        public void GetAuditTrailReportWithInvalidStartDateTest()
        {
            //Arrange
            var auditTrailViewModel = AuditTrailReportViewModel;
            auditTrailViewModel.StartDate = DateTime.Now.Date.AddDays(1).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            auditTrailViewModel.EndDate = "02-01-2015";
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies(true)).Return(CompanyDetail).IgnoreArguments();
            MockAuditTrailReportServiceProxy.Expect(x => x.GetReport(AuditTrailRequestData)).Return(AuditTrailResponseData).IgnoreArguments();

            //Act
            var actual = _target.GetAuditTrailReport(auditTrailViewModel);

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.AdminReportsAuditTrailInvalidStartDateMessage, actual.GetObject<string>("valmessage"));
        }

        /// <summary>
        /// Scenario: When User click on audit trail report page with null start date
        /// Expectation: Actual values should return false as status, and message for null start date
        /// </summary>
        [TestMethod]
        public void GetAuditTrailReportWithEmptyStartDateTest()
        {
            //Arrange
            var auditTrailViewModel = AuditTrailReportViewModel;
            auditTrailViewModel.StartDate = "";
            auditTrailViewModel.EndDate = "02-01-2015";
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies(true)).Return(CompanyDetail).IgnoreArguments();
            MockAuditTrailReportServiceProxy.Expect(x => x.GetReport(AuditTrailRequestData)).Return(AuditTrailResponseData).IgnoreArguments();

            //Act
            var actual = _target.GetAuditTrailReport(auditTrailViewModel);

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.AdminReportsAuditTrailInvalidStartDateMessage, actual.GetObject<string>("valmessage"));
        }

        /// <summary>
        /// Scenario: When User click on audit trail report page with selection of administrative overview report type
        /// Expectation: Actual values should return true as success status and return report data.
        /// </summary>
        [TestMethod]
        public void GetAuditTrailReportForContractOverviewChart()
        {
            //Arrange
            var auditTrailViewModel = AuditTrailReportViewModel;
            auditTrailViewModel.SelectedReportType = AuditTrailReportType.ContractOverview;
            MockAuditTrailReportServiceProxy.Expect(x => x.GetChartData(1)).Return(AuditTrailOverviewChartResponse).IgnoreArguments();

            //Act
            var actual = _target.GetAuditTrailReport(auditTrailViewModel);

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            var actualAuditTrailResponse = actual.GetObject<AuditTrailOverviewChartResponse>("response");
            Assert.AreEqual(AuditTrailOverviewChartResponse.Ranges.Count, actualAuditTrailResponse.Ranges.Count);
            Assert.AreEqual(AuditTrailOverviewChartResponse.PaidUsers.Count, actualAuditTrailResponse.PaidUsers.Count);
            Assert.AreEqual(AuditTrailOverviewChartResponse.MaxUsers.Count, actualAuditTrailResponse.MaxUsers.Count);
            Assert.AreEqual(AuditTrailOverviewChartResponse.FreeUsers.Count, actualAuditTrailResponse.FreeUsers.Count);
        }
        
        /// <summary>
        /// Scenario: When User click on audit trail report page with selection of administrative overview report type.
        /// Expectation: the contract detail fetch for selected company.
        /// </summary>
        [TestMethod]
        public void GetCompanyContractDetailTest()
        {
            //Arrange
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyContractDetails(1)).Return(CompanyContractData).IgnoreArguments();

            //Act
            var actual = _target.GetCompanyContractDetail(1);

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
        }

        /// <summary>
        /// Scenario: When User click on audit trail report page with invalid end date
        /// Expectation: Actual values should return false as status, and message for invalid end date
        /// </summary>
        [TestMethod]
        public void GetAuditTrailReportWithNotValidEndDateTest()
        {
            //Arrange
            var auditTrailViewModel = AuditTrailReportViewModel;
            auditTrailViewModel.StartDate = "05-01-2022";
            auditTrailViewModel.EndDate = "05-29-2022";
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies(true)).Return(CompanyDetail).IgnoreArguments();
            MockAuditTrailReportServiceProxy.Expect(x => x.GetReport(AuditTrailRequestData)).Return(AuditTrailResponseData).IgnoreArguments();

            //Act
            var actual = _target.GetAuditTrailReport(auditTrailViewModel);

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.AdminReportsAuditTrailInvalidEndDateMessage, actual.GetObject<string>("valmessage"));
        }

        /// <summary>
        /// Scenario: When User click on audit trail report page with invalid start date
        /// Expectation: Actual values should return false as status, and message for invalid start date
        /// </summary>
        [TestMethod]
        public void GetAuditTrailReportWithNotValidStartDateTest()
        {
            //Arrange
            var auditTrailViewModel = AuditTrailReportViewModel;
            auditTrailViewModel.StartDate = "05-29-2022";
            auditTrailViewModel.EndDate = "05-05-2022";
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies(true)).Return(CompanyDetail).IgnoreArguments();
            MockAuditTrailReportServiceProxy.Expect(x => x.GetReport(AuditTrailRequestData)).Return(AuditTrailResponseData).IgnoreArguments();

            //Act
            var actual = _target.GetAuditTrailReport(auditTrailViewModel);

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.AdminReportsAuditTrailInvalidStartDateMessage, actual.GetObject<string>("valmessage"));
        }

        #endregion

        #region TestData

        /// <summary>
        /// Companies the contract data.
        /// </summary>
        /// <returns>
        /// Returns Company contract data
        /// </returns>
        private static CompanyContractData CompanyContractData
        {
            get
            {
                var companyContractData = new CompanyContractData
                    {
                        EndDate = new DateTime(2016, 03, 02),
                        StartDate = new DateTime(2011, 03, 02)
                    };
                return companyContractData;
            }
        }

        private static AuditTrailOverviewChartResponse AuditTrailOverviewChartResponse
        {
            get
            {
                var auditTrailRequest = new AuditTrailOverviewChartResponse
                {
                    FreeUsers = new List<int> { 1, 2 },
                    MaxUsers = new List<int> { 40, 2 },
                    PaidUsers = new List<int> { 8, 44 },
                    Ranges = new List<string> { "1-2010", "7-2010" },
                };
                return auditTrailRequest;
            }
        }

        /// <summary>
        /// Gets the audit trail response data.
        /// </summary>
        /// <value>
        /// The audit trail response data.
        /// </value>
        private static AuditTrailResponse AuditTrailResponseData
        {
            get
            {
                var auditTrails = new List<AuditTrailItem>();
                var auditTrail = new AuditTrailItem
                {
                    AdminCompanyName = "M D Enterprice",
                    AdminName = "sagar shete",
                    ChangedMade = "Change company access to source: [Subsite]: PI [Publisher name]: Ars Aequi, [Publication title]: AAK - Ars Aequi KwartaalSignaal, [Access indicator]: access on, [Access excluded indicator]: access excluded off, [User default indicator]: user default on [Publisher name]: Ars Aequi, [Publication title]: Jurisprudentie Media- en Informatierecht - Juris. Media- en Informatierecht, [Access indicator]: access on, [Access excluded indicator]: access excluded off, [User default indicator]: user default on",
                    Timestamp = new DateTime(2016, 01, 02),
                };
                auditTrails.Add(auditTrail);
                var auditTrailResponse = new AuditTrailResponse
                {
                    AuditTrails = auditTrails,
                    CompanyName = "Legal Intelligence",
                    Status = ResponseStatus.Success,
                };
                return auditTrailResponse;
            }
        }

        /// <summary>
        /// Gets the audit trail request data.
        /// </summary>
        /// <value>
        /// The audit trail request data.
        /// </value>
        private static AuditTrailRequest AuditTrailRequestData
        {
            get
            {
                var auditTrailRequest = new AuditTrailRequest
                {
                    CompanyId = 1,
                    StartDate = new DateTime(2015, 02, 05),
                    EndDate = new DateTime(2016, 01, 02),
                    SearchText = "user",
                    Rows = 30,
                    StartOffset = 1
                };
                return auditTrailRequest;
            }
        }

        /// <summary>
        /// Gets the report types.
        /// </summary>
        /// <returns>
        /// Returns List
        /// </returns>
        private static List<SelectListItem> GetReportTypes()
        {
            return new List<SelectListItem>
                {
                    new SelectListItem
                        {
                            Text = TextResources.AdminReportsAuditTrailTypeAdministrationLog,
                            Value = AuditTrailReportType.AdministrationLog
                        },
                    new SelectListItem
                        {
                            Text = TextResources.AdminReportsAuditTrailTypeContractOverview,
                            Value = AuditTrailReportType.ContractOverview
                        },
                };
        }

        /// <summary>
        /// Gets the company detail.
        /// </summary>
        /// <value>
        /// The company detail.
        /// </value>
        private static List<CompanyData> CompanyDetail
        {
            get
            {
                var companyDataList = new List<CompanyData>();
                {
                    var companyData = new CompanyData
                    {
                        CompanyId = 2,
                        CompanyName = "Legal Intelligence",
                    };
                    companyDataList.Add(companyData);
                }
                return companyDataList;
            }
        }

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        private static List<CompanyDetailsViewModel> CompanyData
        {
            get
            {
                var companyDataList = new List<CompanyDetailsViewModel>();
                {
                    var companyData = new CompanyDetailsViewModel
                    {
                        Id = 2,
                        Name = "Legal Intelligence",
                    };
                    companyDataList.Add(companyData);
                }
                return companyDataList;
            }
        }

        /// <summary>
        /// Gets the audit trails.
        /// </summary>
        /// <value>
        /// The audit trails.
        /// </value>
        private static List<AuditTrailItem> AuditTrails
        {
            get
            {
                var auditTrailDataList = new List<AuditTrailItem>();
                {
                    var auditTrailData = new AuditTrailItem
                    {
                        AdminCompanyName = "M D Enterprice",
                        AdminName = "sagar shete",
                        ChangedMade = "Change company access to source: [Subsite]: PI [Publisher name]: Ars Aequi, [Publication title]: AAK - Ars Aequi KwartaalSignaal, [Access indicator]: access on, [Access excluded indicator]: access excluded off, [User default indicator]: user default on [Publisher name]: Ars Aequi, [Publication title]: Jurisprudentie Media- en Informatierecht - Juris. Media- en Informatierecht, [Access indicator]: access on, [Access excluded indicator]: access excluded off, [User default indicator]: user default on",
                        Timestamp = new DateTime(2016, 01, 02),
                    };
                    auditTrailDataList.Add(auditTrailData);
                    var auditTrailData1 = new AuditTrailItem
                    {
                        AdminCompanyName = "Legal Intelligence<fine1>",
                        AdminName = "Kluwer",
                        ChangedMade = "Change company access to source: [Subsite]: TI [Publisher name]: Ars Aequi, [Publication title]: AAK - Ars Aequi KwartaalSignaal, [Access indicator]: access on, [Access excluded indicator]: access excluded off, [User default indicator]: user default on",
                        Timestamp = new DateTime(2012, 01, 02),
                    };
                    auditTrailDataList.Add(auditTrailData1);

                }
                return auditTrailDataList;
            }
        }

        /// <summary>
        /// Gets or sets the audit trail report view model.
        /// </summary>
        /// <value>
        /// The audit trail report view model.
        /// </value>
        private static AuditTrailReportViewModel AuditTrailReportViewModel
        {
            get
            {
                return new AuditTrailReportViewModel
                {
                    CompanyDetails = CompanyData,
                    CompanyId = 1,
                    EndDate = "02-01-2014",
                    CompanyName = "Legal Intelligance",
                    ReportType = GetReportTypes(),
                    SelectedReportType = AuditTrailReportType.AdministrationLog,
                    StartDate = "02-01-2012",
                    AuditTrails = AuditTrails,
                    StartOffset = 0,
                };
            }
        }

        #endregion
    }
}
