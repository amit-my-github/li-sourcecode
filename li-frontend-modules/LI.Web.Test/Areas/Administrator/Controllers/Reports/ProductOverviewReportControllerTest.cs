using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.ProductOverview;
using LI.Model.BusinessModel.SubSite;
using LI.Web.Areas.Administrator.Controllers.Reports;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Areas.Administrator.ViewModel.Reports;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ProductOverviewReportResponse = LI.Model.BusinessModel.Reports.ProductOverview.ProductOverviewReportResponse;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Product overview report controller test class.
    /// </summary>
    [TestClass]
    public class ProductOverviewReportControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ProductOverviewReportController _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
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
            _target = new ProductOverviewReportController
            {
                DefaultCriteriaProviderService = MockDefaultCriteriaProviderServiceProxy,
                ProductOverviewReportServiceProxy = MockProductOverviewReportServiceProxy,
                SourceAccessRightChangeReportProviderService = MockSourceAccessRightChangeReportProviderServiceProxy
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
        /// Scenario: Test Index action
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetProductOverviewReportFilters(1, false)).IgnoreArguments().Return(GetProductOverviewReportFilterData());

            //Act
            var actual = _target.Index(false) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var response = actual.Model as ProductOverviewReportViewModel;
            Assert.IsNotNull(response);
        }

        /// <summary>
        /// Scenario: Test Index action for company admin
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void IndexTestForCompanyAdmin()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.CompanyName = TestUserData.CompanyName;
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetProductOverviewReportFilters(1, false)).IgnoreArguments().Return(GetProductOverviewReportFilterDataForCompanyAdmin());

            //Act
            var actual = _target.Index(false) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var response = actual.Model as ProductOverviewReportViewModel;
            Assert.IsNotNull(response);
        }

        /// <summary>
        /// Scenario: Test GetProductOverviewDetails action method with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetProductOverviewDetailsNullTest()
        {
            //Arrange
            const string expectedMessage = "No record found. Please select other combination to see the report";

            //Act
            var actual = _target.GetProductOverviewDetails(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsFalse(response.Success);
            Assert.IsNull(response.Data);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(response.Message));
            Assert.AreEqual(expectedMessage, response.Message);
        }

        /// <summary>
        /// Scenario: Test GetProductOverviewDetails action method to get product details.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetProductOverviewReportDetailsTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockProductOverviewReportServiceProxy.Expect(x => x.GetProductOverviewDetails(null)).IgnoreArguments().Return(GetProductOverviewReportData());
            ProductOverviewReportRequestForSalesAdmin.SalesReportPageHashCode = DataValidator.GetHash(ProductOverviewReportRequestForSalesAdmin.IsFromSalesReportPage.Value.ToString());

            //Act
            var actual = _target.GetProductOverviewDetails(ProductOverviewReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNotNull(response.Data);
            var actualReportData = response.Data as Web.Areas.Administrator.Models.Report.ProductOverviewReportResponse;
            Assert.IsNotNull(actualReportData);
            Assert.AreEqual(1, actualReportData.TotalRows);
            Assert.AreEqual(1, actualReportData.ProductOverviewReportData.Count);
        }

        /// <summary>
        /// Scenario: Test GetProductOverviewDetails action method to get product details for company admin.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetProductOverviewReportDetailsForCompanyAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.CompanyName = TestUserData.CompanyName;
            MockProductOverviewReportServiceProxy.Expect(x => x.GetProductOverviewDetails(null)).IgnoreArguments().Return(GetProductOverviewReportData());
            ProductOverviewReportRequestForSalesAdmin.SalesReportPageHashCode = DataValidator.GetHash(ProductOverviewReportRequestForSalesAdmin.IsFromSalesReportPage.Value.ToString());

            //Act
            var actual = _target.GetProductOverviewDetails(ProductOverviewReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNotNull(response.Data);
            var actualReportData = response.Data as Web.Areas.Administrator.Models.Report.ProductOverviewReportResponse;
            Assert.IsNotNull(actualReportData);
            Assert.AreEqual(1, actualReportData.TotalRows);
            Assert.AreEqual(1, actualReportData.ProductOverviewReportData.Count);
        }

        /// <summary>
        /// Scenario: Test GetProductOverviewDetails action method to get product details for sales admin.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetProductOverviewReportDetailsForSalesAdmin()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });
            MockProductOverviewReportServiceProxy.Expect(x => x.GetProductOverviewDetails(null)).IgnoreArguments().Return(GetProductOverviewReportData());
            ProductOverviewReportRequestForSalesAdmin.SalesReportPageHashCode = DataValidator.GetHash(ProductOverviewReportRequestForSalesAdmin.IsFromSalesReportPage.Value.ToString());

            //Act
            var actual = _target.GetProductOverviewDetails(ProductOverviewReportRequestForSalesAdmin);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNotNull(response.Data);
            var actualReportData = response.Data as Web.Areas.Administrator.Models.Report.ProductOverviewReportResponse;
            Assert.IsNotNull(actualReportData);
            Assert.AreEqual(1, actualReportData.TotalRows);
            Assert.AreEqual(1, actualReportData.ProductOverviewReportData.Count);
        }

        /// <summary>
        /// Scenario: Test GetProductOverviewDetails action method to get product details for invalid hash code.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetWoltersKluwerCollectionsDetailsForInvalidHashCodeTest()
        {
            //Arrange
            var request = new Web.Areas.Administrator.Models.Report.ProductOverviewReportRequest
            {
                SourceType = SourceType.Blog,
                SubSiteId = 1,
                IsFromSalesReportPage = false,
                CompanyId = 832,
                SalesReportPageHashCode = DataValidator.GetHash(true.ToString())
            };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });

            //Act
            var actual = _target.GetProductOverviewDetails(request);

            //Assert
            Assert.IsNotNull(actual);
            var data = actual.Data as JsonResponse;
            Assert.AreEqual(TextResources.InvalidRequestMessage, data.Message);
        }

        /// <summary>
        /// Scenario: Test Export action method with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void ExportNullTest()
        {
            //Arrange
            const string expectedMessage = "No record found. Please select other combination to see the report";

            //Act
            var actual = _target.Export(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsFalse(response.Success);
            Assert.IsNull(response.Data);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(response.Message));
            Assert.AreEqual(expectedMessage, response.Message);
        }

        /// <summary>
        /// Scenario: Test Export action method.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockProductOverviewReportServiceProxy.Expect(x => x.Export(null)).IgnoreArguments();

            //Act
            var actual = _target.Export(ProductOverviewReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
        }

        /// <summary>
        /// Scenario: Test Export action method for company admin.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void ExportTestForCompanyAdmin()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.CompanyName = TestUserData.CompanyName;
            MockProductOverviewReportServiceProxy.Expect(x => x.Export(null)).IgnoreArguments();

            //Act
            var actual = _target.Export(ProductOverviewReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
        }

        /// <summary>
        /// Scenario: Test Export action method for invalid hash code.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void ExportForInvalidHashCodeTest()
        {
            //Arrange
            var request = new Web.Areas.Administrator.Models.Report.ProductOverviewReportRequest
            {
                SourceType = SourceType.Blog,
                SubSiteId = 1,
                IsFromSalesReportPage = false,
                CompanyId = 832,
                SalesReportPageHashCode = DataValidator.GetHash(true.ToString())
            };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });

            //Act
            var actual = _target.Export(request);

            //Assert
            Assert.IsNotNull(actual);
            var data = actual.Data as JsonResponse;
            Assert.AreEqual(TextResources.InvalidRequestMessage, data.Message);
        }

        /// <summary>
        /// Scenario: Test Export action method.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void ExportSourceAccessRightChangeReportNullTest()
        {
            //Arrange
            const string expectedMessage = "No record found. Please select other combination to see the report";

            //Act
            var actual = _target.ExportSourceAccessRightChangeReport(0, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsFalse(response.Success);
            Assert.IsNull(response.Data);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(response.Message));
            Assert.AreEqual(expectedMessage, response.Message);
        }

        /// <summary>
        /// Scenario: Test Export action method.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void ExportSourceAccessRightChangeReportTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator });
            SessionManager.CompanyId = 1;
            MockProductOverviewReportServiceProxy.Expect(x => x.ExportSourceAccessRightChangeReport(null)).IgnoreArguments();

            //Act
            var actual = _target.ExportSourceAccessRightChangeReport(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
        }

        /// <summary>
        /// Gets the source access right change report null test.
        /// </summary>
        [TestMethod]
        public void GetSourceAccessRightChangeReportNullTest()
        {
            //Act
            var actual = _target.GetSourceAccessRightChangeReport(0, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as SourceAccessRightChangeReportViewModel;
            Assert.IsNotNull(response);
            Assert.AreEqual(0, response.SourceAccessRightsChangeReportData.Count);
        }

        /// <summary>
        /// Gets the source access right change report test.
        /// </summary>
        [TestMethod]
        public void GetSourceAccessRightChangeReportTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator });
            SessionManager.CompanyId = 1;
            MockSourceAccessRightChangeReportProviderServiceProxy.Expect(x => x.GetSourceAccessRightsChangeReport(1, 2)).IgnoreArguments().Return(SourceAccessRightsChanges);

            //Act
            var actual = _target.GetSourceAccessRightChangeReport(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as SourceAccessRightChangeReportViewModel;
            Assert.IsNotNull(response);
            Assert.AreEqual(3, response.SourceAccessRightsChangeReportData.Count);
        }

        /// <summary>
        /// Scenario: Test method to save export report schedule for company administrator.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveReportExportScheduleForCompanyAdministratorTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockProductOverviewReportServiceProxy.Expect(x => x.SaveExportSchedule(null)).IgnoreArguments().Return(1);
            ReportExportScheduleDetails.ReportExportScheduleFiltersData.SalesReportPageHashCode = DataValidator.GetHash(ReportExportScheduleDetails.ReportExportScheduleFiltersData.IsFromSalesReportPage.ToString());

            // Act
            var actual = _target.SaveReportExportSchedule(ReportExportScheduleDetails) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response.Data);
        }

        /// <summary>
        /// Scenario: Test method to save export report schedule for LI administrator and sales user.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveReportExportScheduleForLIAdministratorAndSalesUserTest()
        {
            // Arrange
            var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<Web.Areas.Administrator.Models.Report.ProductOverviewReportRequest>
            {
                Email = "TestUser@gmail.comx",
                Name = "Schedule-1",
                ReportCode = "source-usage-report",
                ScheduleType = "W",
                ReportExportScheduleFiltersData = new Web.Areas.Administrator.Models.Report.ProductOverviewReportRequest
                {
                    SubSiteId = 1,
                    LawArea = "Algemeen",
                    SourceType = SourceType.Blog,
                    AccessType = ProductAccessType.Free,
                    CompanyId = 1,
                    IsFromSalesReportPage = true
                }
            };
            reportExportScheduleDetails.ReportExportScheduleFiltersData.SalesReportPageHashCode = DataValidator.GetHash(reportExportScheduleDetails.ReportExportScheduleFiltersData.IsFromSalesReportPage.ToString());
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator, UserRole.SalesAdministrator });
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockProductOverviewReportServiceProxy.Expect(x => x.SaveExportSchedule(null)).IgnoreArguments().Return(1);

            // Act
            var actual = _target.SaveReportExportSchedule(reportExportScheduleDetails) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response.Data);
        }

        /// <summary>
        /// Scenario: Test method to save export report schedule.
        /// Expectation: Result should be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveReportExportScheduleNullTest()
        {
            // Act
            var actual = _target.SaveReportExportSchedule(null) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNull(response.Data);
        }

        /// <summary>
        /// Scenario: Test method to save export report schedule for company administrator.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveReportExportScheduleForIncorrectEmailTest()
        {
            // Arrange
            var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<Web.Areas.Administrator.Models.Report.ProductOverviewReportRequest>
            {
                Email = "TestUser$gmail%comx",
                Name = "Schedule-1",
                ReportCode = "source-usage-report",
                ScheduleType = "W",
                ReportExportScheduleFiltersData = new Web.Areas.Administrator.Models.Report.ProductOverviewReportRequest
                {
                    SubSiteId = 1,
                    LawArea = "Algemeen",
                    SourceType = SourceType.Blog,
                    AccessType = ProductAccessType.Free,
                    CompanyId = 1,
                    IsFromSalesReportPage = true
                }
            };
            reportExportScheduleDetails.ReportExportScheduleFiltersData.SalesReportPageHashCode = DataValidator.GetHash(reportExportScheduleDetails.ReportExportScheduleFiltersData.IsFromSalesReportPage.ToString());
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockProductOverviewReportServiceProxy.Expect(x => x.SaveExportSchedule(null)).IgnoreArguments().Return(1);

            // Act
            var actual = _target.SaveReportExportSchedule(reportExportScheduleDetails) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.IsFalse(actual.GetObject<bool>("selfRedirect"));
            Assert.IsFalse(actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test method to save export report schedule for invalid hash code.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SaveReportExportScheduleForInvalidHashCodeTest()
        {
            //Arrange
            var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<Web.Areas.Administrator.Models.Report.ProductOverviewReportRequest>
            {
                Email = "TestUser@gmail.comx",
                Name = "Schedule-1",
                ReportCode = ReportType.WoltersKluwerCollections,
                ScheduleType = "W",
                ReportExportScheduleFiltersData = new Web.Areas.Administrator.Models.Report.ProductOverviewReportRequest
                {
                    SourceType = SourceType.Blog,
                    SubSiteId = 1,
                    IsFromSalesReportPage = false,
                    CompanyId = 832,
                    SalesReportPageHashCode = DataValidator.GetHash(true.ToString())
                }
            };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });

            //Act
            var actual = _target.SaveReportExportSchedule(reportExportScheduleDetails) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.IsFalse(actual.GetObject<bool>("selfRedirect"));
            Assert.IsFalse(actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test method to get export schedule details.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetExportSchedulesTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockProductOverviewReportServiceProxy.Expect(x => x.GetExportSchedules(1, null, UserRole.LegalIntelligenceAdministrator)).IgnoreArguments().Return(ReportExportScheduleData);

            //Act
            var actual = _target.GetExportSchedules(false, DataValidator.GetHash(false.ToString()));

            //Assert
            Assert.IsNotNull(actual);
            var data = actual.Data as JsonResponse;
            Assert.IsNotNull(data.Data);
            var response = data.Data as ICollection<ReportExportScheduleData<ProductOverviewReportData>>;
            Assert.IsNotNull(response);
            Assert.AreEqual("Schedule-1", response.ElementAt(0).Name);
        }

        /// <summary>
        /// Scenario: Test method to get export schedule details.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetExportSchedulesNullDataTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockProductOverviewReportServiceProxy.Expect(x => x.GetExportSchedules(1, null, UserRole.LegalIntelligenceAdministrator)).IgnoreArguments();

            //Act
            var actual = _target.GetExportSchedules(false, DataValidator.GetHash(false.ToString()));

            //Assert
            Assert.IsNotNull(actual);
            var data = actual.Data as JsonResponse;
            Assert.IsNull(data.Data);
        }

        /// <summary>
        /// Scenario: Test method to get export schedules details with null request.
        /// Expectation: Result should be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetExportSchedulesNullTest()
        {
            //Act
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var actual = _target.GetExportSchedules(false, DataValidator.GetHash(false.ToString()));

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to get export schedules details with invalid request.
        /// Expectation: Result should be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetExportSchedulesInvalidRequestTest()
        {
            //Act
            var actual = _target.GetExportSchedules(true, DataValidator.GetHash(false.ToString()));

            //Assert
            Assert.IsNotNull(actual);
            var jsonToken = actual.Parse();
            Assert.AreEqual(TextResources.InvalidRequestMessage, jsonToken.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test Index action to view the source access right change report.
        /// Expectation: Result should return view and its viewmodel should not be null.
        /// </summary>
        [TestMethod]
        public void GetReportPeriodsByCompanyIdTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 1;
            MockSourceAccessRightChangeReportProviderServiceProxy.Expect(x => x.GetReportPeriods(1)).Return(SourceAccessRightsChanges).IgnoreArguments();

            //Act
            var actual = _target.GetReportPeriodsByCompanyId(1);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as List<SourceAccessRightChangeReportPeriodViewModel>;
            Assert.IsNotNull(model);
            Assert.AreEqual(3, model.Count);
            var sourceAccessRightChangeReportPeriodViewModel = model[0];
            Assert.AreEqual(0, sourceAccessRightChangeReportPeriodViewModel.RunId);
            Assert.AreEqual("1-1-0001", sourceAccessRightChangeReportPeriodViewModel.DateAdded);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the product overview report filter data.
        /// </summary>
        /// <returns>
        /// Returns product overview report filter data.
        /// </returns>
        private static ProductOverviewReportFilterData GetProductOverviewReportFilterData()
        {
            var productOverviewReportFilterData = new ProductOverviewReportFilterData();
            productOverviewReportFilterData.SubSiteInformation.AddRange(SubSiteInformation);
            productOverviewReportFilterData.LawAreas.Add("Staats- en Bestuursrecht");
            productOverviewReportFilterData.SourceTypes.AddRange(SourceTypes);
            productOverviewReportFilterData.Companies.AddRange(Companies);
            return productOverviewReportFilterData;
        }

        /// <summary>
        /// Gets the product overview report filter data for company admin.
        /// </summary>
        /// <returns>
        /// Returns Product overview report filter data
        /// </returns>
        private static ProductOverviewReportFilterData GetProductOverviewReportFilterDataForCompanyAdmin()
        {
            var productOverviewReportFilterData = new ProductOverviewReportFilterData();
            productOverviewReportFilterData.SubSiteInformation.AddRange(SubSiteInformation);
            productOverviewReportFilterData.LawAreas.Add("Staats- en Bestuursrecht");
            productOverviewReportFilterData.SourceTypes.AddRange(SourceTypes);
            productOverviewReportFilterData.SourceAccessRightsChangeData.AddRange(SourceAccessRightsChangeData);
            return productOverviewReportFilterData;
        }

        /// <summary>
        /// Gets the product overview report request.
        /// </summary>
        /// <value>
        /// The product overview report request.
        /// </value>
        private static Web.Areas.Administrator.Models.Report.ProductOverviewReportRequest ProductOverviewReportRequest => new Web.Areas.Administrator.Models.Report.ProductOverviewReportRequest
        {
            AccessType = ProductAccessType.Free,
            SourceType = SourceType.Blog,
            PageSize = 20,
            ExportedBy = 1,
            SubSiteId = 1,
            CompanyId = 1,
            StartOffset = 0,
            IsFromSalesReportPage = false,
            SalesReportPageHashCode = DataValidator.GetHash(false.ToString())
        };

        /// <summary>
        /// Gets the product overview report data.
        /// </summary>
        /// <returns>
        /// Returns product overview data
        /// </returns>
        private static ProductOverviewReportResponse GetProductOverviewReportData()
        {
            var productOverviewReportData = new ProductOverviewReportResponse
            {
                TotalRows = 1
            };
            var response = new ProductOverviewReportData
            {
                AccessType = "Public",
                SourceType = "BLOG",
                LawArea = "Arbeids/Sociaal Recht",
                PublicationName = "Blog - Dirkzwager Pensioen",
                PublisherName = "Diversen"
            };
            productOverviewReportData.ProductOverviewReportData.Add(response);
            return productOverviewReportData;
        }

        /// <summary>
        /// Gets the source types.
        /// </summary>
        /// <value>
        /// The source types.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Reports.SourceTypeData.set_Text(System.String)")]
        private static ICollection<SourceTypeData> SourceTypes => new List<SourceTypeData> {
            new SourceTypeData { Text = "GOVMNT", Type = SourceType.Government },
            new SourceTypeData { Text = "JOURNAL", Type = SourceType.Journal },
            new SourceTypeData { Text = "INTERNAL", Type = SourceType.Internal },
            new SourceTypeData { Text = "NEWSLETTER", Type = SourceType.Newsletter },
            new SourceTypeData { Text = "COMMENT", Type = SourceType.Comment },
            new SourceTypeData { Text = "BOOK", Type = SourceType.Book },
            new SourceTypeData { Text = "TOOL", Type = SourceType.Tool },
            new SourceTypeData { Text = "DIGIBIEB", Type = SourceType.Digibieb },
            new SourceTypeData { Text = "MODEL", Type = SourceType.Model },
            new SourceTypeData { Text = "BLOG", Type = SourceType.Blog },
            new SourceTypeData { Text = "OTHER", Type = SourceType.Other },
            new SourceTypeData { Text = "WEBSITE", Type = SourceType.Website }
        };

        /// <summary>
        /// Gets the sub site information.
        /// </summary>
        /// <value>
        /// The sub site information.
        /// </value>
        private static ICollection<SubSiteInformation> SubSiteInformation => new List<SubSiteInformation>
        {
            new SubSiteInformation {Id = 1, Name = "All Web-sites"},
            new SubSiteInformation {Id = 1, Name = "Legal Intelligence"},
            new SubSiteInformation {Id = 2, Name = "Public Intelligence"},
            new SubSiteInformation {Id = 3, Name = "Tax Intelligence"}
        };

        /// <summary>
        /// Gets the product overview report request.
        /// </summary>
        /// <value>
        /// The product overview report request.
        /// </value>
        private static Web.Areas.Administrator.Models.Report.ProductOverviewReportRequest ProductOverviewReportRequestForSalesAdmin => new Web.Areas.Administrator.Models.Report.ProductOverviewReportRequest
        {
            AccessType = ProductAccessType.Free,
            SourceType = SourceType.Blog,
            PageSize = 20,
            ExportedBy = 1,
            SubSiteId = 1,
            CompanyId = 1,
            IsFromSalesReportPage = true,
            StartOffset = 0,
            SalesReportPageHashCode = DataValidator.GetHash(true.ToString())
        };

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <value>
        /// The companies.
        /// </value>
        private static ICollection<CompanyData> Companies => new List<CompanyData>
        {
            new CompanyData{CompanyId = 1, CompanyName = "Legal Intelligence", CompanyType = CompanyType.Regular},
            new CompanyData{CompanyId = 2, CompanyName = "MS Company", CompanyType = CompanyType.Regular},
            new CompanyData{CompanyId = 3, CompanyName = "Internal Company", CompanyType = CompanyType.Pilot}
        };

        /// <summary>
        /// Gets the source access rights change data.
        /// </summary>
        /// <value>
        /// The source access rights change data.
        /// </value>
        private static ICollection<SourceAccessRightsChangeData> SourceAccessRightsChangeData => new List<SourceAccessRightsChangeData>
        {
            new SourceAccessRightsChangeData { RunId = 1, DateAdded = DateTime.Now },
            new SourceAccessRightsChangeData { RunId = 2, DateAdded = DateTime.Now },
            new SourceAccessRightsChangeData { RunId = 3, DateAdded = DateTime.Now },
            new SourceAccessRightsChangeData { RunId = 4, DateAdded = DateTime.Now },
            new SourceAccessRightsChangeData { RunId = 5, DateAdded = DateTime.Now }
        };

        /// <summary>
        /// Gets the source access rights changes.
        /// </summary>
        /// <value>
        /// The source access rights changes.
        /// </value>
        private static ICollection<LI.Model.BusinessModel.Source.SourceAccessRightsChange> SourceAccessRightsChanges => new List<LI.Model.BusinessModel.Source.SourceAccessRightsChange>
        {
            new LI.Model.BusinessModel.Source.SourceAccessRightsChange{ Title = "Autoriteit Financiële Markten (AFM)", Publisher = "Diversen",ChangeType = "Title added" },
            new LI.Model.BusinessModel.Source.SourceAccessRightsChange{ Title = "Blockchain en smart contracts", Publisher = "SDU",ChangeType = "Title added" },
            new LI.Model.BusinessModel.Source.SourceAccessRightsChange{ Title = "40 jaar Instituut voor Bouwrecht", Publisher = "IBR",ChangeType = "Title removed" }
        };

        /// <summary>
        /// Gets the report export schedule details.
        /// </summary>
        /// <value>
        /// The report export schedule details.
        /// </value>
        private static Web.Areas.Administrator.Models.Report.ReportExportScheduleData<Web.Areas.Administrator.Models.Report.ProductOverviewReportRequest> ReportExportScheduleDetails
        {
            get
            {
                var productOverviewReportRequest = new Web.Areas.Administrator.Models.Report.ProductOverviewReportRequest
                {
                    SubSiteId = 1,
                    LawArea = "Algemeen",
                    SourceType = SourceType.Blog,
                    AccessType = ProductAccessType.Free,
                    CompanyId = 1,
                    IsFromSalesReportPage = false
                };
                productOverviewReportRequest.SalesReportPageHashCode = DataValidator.GetHash(productOverviewReportRequest.IsFromSalesReportPage.ToString());
                var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<Web.Areas.Administrator.Models.Report.ProductOverviewReportRequest>
                {
                    Email = "TestUser@gmail.comx",
                    Name = "Schedule-1",
                    ReportCode = "source-usage-report",
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = productOverviewReportRequest
                };
                return reportExportScheduleDetails;
            }
        }

        /// <summary>
        /// Gets the report export schedule data.
        /// </summary>
        /// <value>
        /// The report export schedule data.
        /// </value>
        private static ICollection<ReportExportScheduleData<ProductOverviewReportData>> ReportExportScheduleData
        {
            get
            {
                var productOverviewReportData = new ProductOverviewReportData
                {
                    LawArea = "Algemeen",
                    SourceType = SourceType.Blog,
                    AccessType = ProductAccessType.Free
                };
                return new List<ReportExportScheduleData<ProductOverviewReportData>>
                {
                 new ReportExportScheduleData<ProductOverviewReportData>
                {
                    Email = "TestUser@gmail.comx",
                    Name = "Schedule-1",
                    ReportCode = "source-usage-report",
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = productOverviewReportData
                 }
                };
            }
        }

        #endregion
    }
}
