using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.AutoComplete;
using LI.Model.BusinessModel.SubSite;
using LI.Web.Areas.Administrator.Controllers.Reports;
using LI.Web.Areas.Administrator.ViewModel.Reports;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Automatic complete report controller test class
    /// </summary>
    [TestClass]
    public class AutoCompleteReportControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private AutoCompleteReportController _target;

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
            _target = new AutoCompleteReportController
            {
                DefaultCriteriaProviderService = MockDefaultCriteriaProviderServiceProxy,
                AutoCompleteReportService = MockAutoCompleteReportServiceProxy
            };
            CommonFunction.CompanyManagementService = MockCompanyManagementServiceProxy;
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

        #region Test Methods

        /// <summary>
        /// Scenario: Test Index action for li Admin.
        /// Expectation: Result and its viewmodel should not be null.
        /// </summary>
        [TestMethod]
        public void IndexForLIAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 2;
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetAutoCompleteReportGeneralFilters()).Return(AutoCompleteReportData).IgnoreArguments();

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as AutoCompleteReportViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(AutoCompleteReportData.SubSiteInformation.ElementAt(0).Name, model.SubSites.ElementAt(1).Name);
        }

        /// <summary>
        /// Scenario: Test Get the total clicks report monthly data action 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void GetTotalClicksMonthReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetTotalClicksReport(AutoCompleteMonthReportRequest)).Return(AutoCompleteReportData).IgnoreArguments();

            // Act
            var actual = _target.GetTotalClicksReport(AutoCompleteReportViewModel) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test Get the total clicks report weekly data action 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void GetTotalClicksWeekReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetTotalClicksReport(AutoCompleteWeekReportRequest)).Return(AutoCompleteReportData).IgnoreArguments();

            // Act
            var actual = _target.GetTotalClicksReport(AutoCompleteWeekReportViewModel) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test Get the total clicks report action where selected date is invalid 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void GetTotalClicksReportForSelectedInvalidDateTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetTotalClicksReport(AutoCompleteMonthReportRequest)).Return(AutoCompleteReportData).IgnoreArguments();

            // Act
            var actual = _target.GetTotalClicksReport(AutoCompleteReportViewModelWithInvalidDate) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.ReportDateNotValidMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetTotalClicksReportNullTest()
        {
            // Act
            var actual = _target.GetTotalClicksReport(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test method for get the total clicks report with customer segment.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetTotalClicksReportWithCustomerSegmentTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetTotalClicksReport(AutoCompleteReportRequestForCustomerSegmentId)).Return(AutoCompleteReportDataForCompany).IgnoreArguments();

            // Act
            var actual = _target.GetTotalClicksReport(AutoCompleteReportViewModelForCustomerSegmentIds) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method for get the total clicks report with company.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetTotalClicksReportWithCompanyIdTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetTotalClicksReport(AutoCompleteReportRequestForCompanyId)).Return(AutoCompleteReportDataForCompany).IgnoreArguments();

            // Act
            var actual = _target.GetTotalClicksReport(AutoCompleteReportViewModelForCompanyId) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method for get the total clicks report with customer segment unit.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetTotalClicksReportWithCustomerSegmentUnitTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetTotalClicksReport(AutoCompleteReportRequestForCustomerSegmentUnit)).Return(AutoCompleteReportDataForCompany).IgnoreArguments();

            // Act
            var actual = _target.GetTotalClicksReport(AutoCompleteReportViewModelForCustomerSegmentUnit) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test Get the position clicked histogram report monthly data action 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void GetPositionClickedHistogramMonthReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetPositionClickedHistogramReport(AutoCompleteMonthReportRequest)).Return(PositionClickedHistogramReportData).IgnoreArguments();

            // Act
            var actual = _target.GetPositionClickedHistogramReport(AutoCompleteReportViewModel) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test Get the position clicked histogram report weekly data action 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void GetPositionClickedHistogramWeekReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetPositionClickedHistogramReport(AutoCompleteWeekReportRequest)).Return(PositionClickedHistogramReportData).IgnoreArguments();

            // Act
            var actual = _target.GetPositionClickedHistogramReport(AutoCompleteWeekReportViewModel) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test Get the position clicked histogram report action where selected date is invalid 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void GetPositionClickedHistogramReportForSelectedInvalidDateTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetPositionClickedHistogramReport(AutoCompleteMonthReportRequest)).Return(PositionClickedHistogramReportData).IgnoreArguments();

            // Act
            var actual = _target.GetPositionClickedHistogramReport(AutoCompleteReportViewModelWithInvalidDate) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.ReportDateNotValidMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetPositionClickedHistogramReportNullTest()
        {
            // Act
            var actual = _target.GetPositionClickedHistogramReport(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test method for get the position clicked histogram report with customer segment.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetPositionClickedHistogramReportWithCustomerSegmentTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetPositionClickedHistogramReport(AutoCompleteReportRequestForCustomerSegmentId)).Return(PositionClickedHistogramReportDataForCompany).IgnoreArguments();

            // Act
            var actual = _target.GetPositionClickedHistogramReport(AutoCompleteReportViewModelForCustomerSegmentIds) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method for get the position clicked histogram report with company.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetPositionClickedHistogramReportWithCompanyIdTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetPositionClickedHistogramReport(AutoCompleteReportRequestForCompanyId)).Return(PositionClickedHistogramReportDataForCompany).IgnoreArguments();

            // Act
            var actual = _target.GetPositionClickedHistogramReport(AutoCompleteReportViewModelForCompanyId) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method for get the position clicked histogram report with customer segment unit.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetPositionClickedHistogramReportWithCustomerSegmentUnitTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetPositionClickedHistogramReport(AutoCompleteReportRequestForCustomerSegmentUnit)).Return(PositionClickedHistogramReportDataForCompany).IgnoreArguments();

            // Act
            var actual = _target.GetPositionClickedHistogramReport(AutoCompleteReportViewModelForCustomerSegmentUnit) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test Get the unique users report monthly data action 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void GetUniqueUsersMonthReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetUniqueUsersReport(AutoCompleteMonthReportRequest)).Return(AutoCompleteReportData).IgnoreArguments();

            // Act
            var actual = _target.GetUniqueUsersReport(AutoCompleteReportViewModel) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test Get the unique users report weekly data action 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void GetUniqueUsersWeekReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetUniqueUsersReport(AutoCompleteWeekReportRequest)).Return(AutoCompleteReportData).IgnoreArguments();

            // Act
            var actual = _target.GetUniqueUsersReport(AutoCompleteWeekReportViewModel) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test Get the unique users report action where selected date is invalid 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void GetUniqueUsersReportForSelectedInvalidDateTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetUniqueUsersReport(AutoCompleteMonthReportRequest)).Return(AutoCompleteReportData).IgnoreArguments();

            // Act
            var actual = _target.GetUniqueUsersReport(AutoCompleteReportViewModelWithInvalidDate) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.ReportDateNotValidMessage, StringComparison.Ordinal) > -1);
        }
        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetUniqueUsersReportNullTest()
        {
            // Act
            var actual = _target.GetUniqueUsersReport(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test method for get the unique users report with customer segment.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetUniqueUsersReportWithCustomerSegmentTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetUniqueUsersReport(AutoCompleteReportRequestForCustomerSegmentId)).Return(AutoCompleteReportDataForCompany).IgnoreArguments();

            // Act
            var actual = _target.GetUniqueUsersReport(AutoCompleteReportViewModelForCustomerSegmentIds) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method for get the unique users report with company.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetUniqueUsersReportWithCompanyIdTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetUniqueUsersReport(AutoCompleteReportRequestForCompanyId)).Return(AutoCompleteReportDataForCompany).IgnoreArguments();

            // Act
            var actual = _target.GetUniqueUsersReport(AutoCompleteReportViewModelForCompanyId) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method for get the unique users report with customer segment Unit.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetUniqueUsersReportWithCustomerSegmentUnitTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetUniqueUsersReport(AutoCompleteReportRequestForCustomerSegmentUnit)).Return(AutoCompleteReportDataForCompany).IgnoreArguments();

            // Act
            var actual = _target.GetUniqueUsersReport(AutoCompleteReportViewModelForCustomerSegmentUnit) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test Get the keystroke saved report monthly data action 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void GetKeystrokeSavedMonthReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetTotalKeystrokesSavedReportData(AutoCompleteMonthReportRequest)).Return(KeystrokeSavedReportData).IgnoreArguments();

            // Act
            var actual = _target.GetTotalKeystrokesSavedReport(AutoCompleteReportViewModel) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonData = actual.Data as JsonResponse;
            Assert.IsNotNull(jsonData);
            var data = jsonData.Data as AutoCompleteReportData;
            Assert.IsNotNull(data);
            Assert.AreEqual(KeystrokeSavedChartData.Count, data.ChartData.Count);
        }

        /// <summary>
        /// Scenario: Test Get the keystroke saved report weekly data action 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void GetKeystrokeSavedWeekReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetTotalKeystrokesSavedReportData(AutoCompleteWeekReportRequest)).Return(KeystrokeSavedReportData).IgnoreArguments();

            // Act
            var actual = _target.GetTotalKeystrokesSavedReport(AutoCompleteWeekReportViewModel) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonData = actual.Data as JsonResponse;
            Assert.IsNotNull(jsonData);
            var data = jsonData.Data as AutoCompleteReportData;
            Assert.IsNotNull(data);
            Assert.AreEqual(KeystrokeSavedChartData.Count, data.ChartData.Count);
        }

        /// <summary>
        /// Scenario: Test Get the keystroke saved report action where selected date is invalid 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void GetKeystrokeSavedReportForSelectedInvalidDateTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetTotalKeystrokesSavedReportData(AutoCompleteMonthReportRequest)).Return(KeystrokeSavedReportData).IgnoreArguments();

            // Act
            var actual = _target.GetTotalKeystrokesSavedReport(AutoCompleteReportViewModelWithInvalidDate) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("Success"));
            Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.ReportDateNotValidMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetKeystrokeSavedReportNullTest()
        {
            // Act
            var actual = _target.GetTotalKeystrokesSavedReport(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonData = actual.Data as JsonResponse;
            Assert.IsNotNull(jsonData);
            var data = jsonData.Data as AutoCompleteReportData;
            Assert.IsNull(data);
        }

        /// <summary>
        /// Scenario: Test method for get the keystroke saved report with customer segment.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetKeystrokeSavedReportWithCustomerSegmentTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetTotalKeystrokesSavedReportData(AutoCompleteReportRequestForCustomerSegmentId)).Return(KeystrokeSavedReportDataForCompany).IgnoreArguments();

            // Act
            var actual = _target.GetTotalKeystrokesSavedReport(AutoCompleteReportViewModelForCustomerSegmentIds) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonData = actual.Data as JsonResponse;
            Assert.IsNotNull(jsonData);
            var data = jsonData.Data as AutoCompleteReportData;
            Assert.IsNotNull(data);
            Assert.AreEqual(2, data.ChartData.Count);
            var chartData = data.ChartData as List<TotalClicksReportData>;
            Assert.IsNotNull(chartData);
            Assert.AreEqual("2020-01", chartData[0].Name);
            Assert.AreEqual(10, chartData[0].TotalKeystrokesSavedCount);
        }

        /// <summary>
        /// Scenario: Test method for get the keystroke saved report with customer segment.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetKeystrokeSavedReportCompareWithPreviousYearDataTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetTotalKeystrokesSavedReportData(AutoCompleteReportRequestForCustomerSegmentId)).Return(KeystrokeSavedReportDataForCompareWithPreviousYear).IgnoreArguments();

            // Act
            var actual = _target.GetTotalKeystrokesSavedReport(AutoCompleteReportViewModelForCustomerSegmentIds) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonData = actual.Data as JsonResponse;
            Assert.IsNotNull(jsonData);
            var data = jsonData.Data as AutoCompleteReportData;
            Assert.IsNotNull(data);
            Assert.AreEqual(5, data.ChartData.Count);
            var chartData = data.ChartData as List<TotalClicksReportData>;
            var previousYearChartData = data.PreviousYearChartData as List<TotalClicksReportData>;
            Assert.IsNotNull(chartData);
            Assert.IsNotNull(previousYearChartData);
            Assert.AreEqual("2020-01", chartData[0].Name);
            Assert.AreEqual(11, chartData[0].TotalKeystrokesSavedCount);
            Assert.AreEqual("2019-01", previousYearChartData[0].Name);
            Assert.AreEqual(112, previousYearChartData[0].TotalKeystrokesSavedCount);
        }

        /// <summary>
        /// Scenario: Test method for get the keystroke saved report with company.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetKeystrokeSavedReportWithCompanyIdTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetTotalKeystrokesSavedReportData(AutoCompleteReportRequestForCompanyId)).Return(KeystrokeSavedReportDataForCompany).IgnoreArguments();

            // Act
            var actual = _target.GetTotalKeystrokesSavedReport(AutoCompleteReportViewModelForCompanyId) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonData = actual.Data as JsonResponse;
            Assert.IsNotNull(jsonData);
            var data = jsonData.Data as AutoCompleteReportData;
            Assert.IsNotNull(data);
            Assert.AreEqual(2, data.ChartData.Count);
            var chartData = data.ChartData as List<TotalClicksReportData>;
            Assert.IsNotNull(chartData);
            Assert.AreEqual("2020-01", chartData[0].Name);
            Assert.AreEqual(10, chartData[0].TotalKeystrokesSavedCount);
        }

        /// <summary>
        /// Scenario: Test method for get the keystroke saved report with previous year data  and with customer segment unit.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetKeystrokeSavedReportCompareWithPreviousYearDataWithCustomerSegmentUnitTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.GetTotalKeystrokesSavedReportData(AutoCompleteReportRequestForCustomerSegmentUnit)).Return(KeystrokeSavedReportDataForCompareWithPreviousYear).IgnoreArguments();

            // Act
            var actual = _target.GetTotalKeystrokesSavedReport(AutoCompleteReportViewModelForCustomerSegmentUnit) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonData = actual.Data as JsonResponse;
            Assert.IsNotNull(jsonData);
            var data = jsonData.Data as AutoCompleteReportData;
            Assert.IsNotNull(data);
            Assert.AreEqual(5, data.ChartData.Count);
            var chartData = data.ChartData as List<TotalClicksReportData>;
            var previousYearChartData = data.PreviousYearChartData as List<TotalClicksReportData>;
            Assert.IsNotNull(chartData);
            Assert.IsNotNull(previousYearChartData);
            Assert.AreEqual("2020-01", chartData[0].Name);
            Assert.AreEqual(11, chartData[0].TotalKeystrokesSavedCount);
            Assert.AreEqual("2019-01", previousYearChartData[0].Name);
            Assert.AreEqual(112, previousYearChartData[0].TotalKeystrokesSavedCount);
        }

        /// <summary>
        /// Scenario: Test Export action method to export report with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void ExportWithNullRequestTest()
        {
            //Act
            var actual = _target.Export(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("Success"));
            Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.AdminReportNotFoundMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test Export action method to export report with invalid start date in request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void ExportWithInvalidDateTest()
        {
            //Act
            var actual = _target.Export(AutoCompleteReportViewModelWithInvalidDate);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("Success"));
            Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.ReportDateNotValidMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test Export action method to export report.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            var request = AutoCompleteReportViewModel;
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.AutoCompleteReportExport(null)).IgnoreArguments();

            //Act
            var actual = _target.Export(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNull(response.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
        }

        /// <summary>
        /// Scenario: Test Export action method to export report with customer segment selected.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void ExportWithCustomerSegmentTest()
        {
            //Arrange
            var request = AutoCompleteReportViewModel;
            request.CustomerSegmentNames.AddRange(new List<string> { "Academic" });
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.AutoCompleteReportExport(null)).IgnoreArguments();

            //Act
            var actual = _target.Export(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNull(response.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
        }

        /// <summary>
        /// Scenario: Test Export action method to export report with customer segment unit selected.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void ExportWithCustomerSegmentUnitTest()
        {
            //Arrange
            var request = AutoCompleteReportViewModel;
            request.CustomerSegmentUnitNames.AddRange(new List<string> { "Legal", "Tax" });
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAutoCompleteReportServiceProxy.Expect(x => x.AutoCompleteReportExport(null)).IgnoreArguments();

            //Act
            var actual = _target.Export(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNull(response.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the get customer segments.
        /// </summary>
        /// <value>
        /// The get customer segments.
        /// </value>
        private static ICollection<CustomerSegment> CustomerSegments => new List<CustomerSegment>
        {
            new CustomerSegment
            {
                Id = 1,
                CustomerSegmentUnitName = "Tax",
                Name = "Tax Large"
            },
            new CustomerSegment
            {
                Id = 2,
                CustomerSegmentUnitName = "Tax",
                Name = "Tax Large"
            },
            new CustomerSegment
            {
                CustomerSegmentUnitName = "Others",
                Id = 10,
                Name = "Bookstore"
            }
        };

        /// <summary>
        /// Gets the automatic complete report data.
        /// </summary>
        /// <value>
        /// The automatic complete report data.
        /// </value>
        private static AutoCompleteReportData AutoCompleteReportData
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.SubSiteInformation.AddRange(SubSiteInformation);
                autoCompleteReportData.ChartData.AddRange(ChartData);
                autoCompleteReportData.CustomerSegmentItems.AddRange(CustomerSegments);
                autoCompleteReportData.CustomerSegmentUnitItems.AddRange(CustomerSegmentUnits);
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        public static ICollection<TotalClicksReportData> ChartData => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "Wet", Year ="2020" , Period = "4",  TotalCount = 10 },
            new TotalClicksReportData { Year ="2020" , Period = "2",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "3",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "5",  TotalCount = 0 }
        };

        /// <summary>
        /// Gets the sub site information.
        /// </summary>
        /// <value>
        /// The sub site information.
        /// </value>
        private static ICollection<SubSiteInformation> SubSiteInformation => new List<SubSiteInformation>
        {
            new SubSiteInformation {Id = 1, Name = "site1"},
            new SubSiteInformation {Id = 2, Name = "site2"},
            new SubSiteInformation {Id = 3, Name = "site3"}
        };

        /// <summary>
        /// Checks the get function list response.
        /// </summary>
        /// <param name="actual">The actual.</param>
        private static void CheckResponse(JsonResult actual)
        {
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Gets the automatic complete month report request.
        /// </summary>
        /// <value>
        /// The automatic complete month report request.
        /// </value>
        public static AutoCompleteReportRequest AutoCompleteMonthReportRequest => new AutoCompleteReportRequest
        {
            StartDate = new DateTime(2020, 05, 06),
            EndDate = new DateTime(2020, 06, 05),
            ReportPeriod = ReportPeriod.Month
        };

        /// <summary>
        /// Gets the automatic complete week report request.
        /// </summary>
        /// <value>
        /// The automatic complete week report request.
        /// </value>
        public static AutoCompleteReportRequest AutoCompleteWeekReportRequest => new AutoCompleteReportRequest
        {
            StartDate = new DateTime(2020, 05, 06),
            EndDate = new DateTime(2020, 06, 05),
            ReportPeriod = ReportPeriod.Week
        };

        /// <summary>
        /// Gets the automatic complete report request for company identifier.
        /// </summary>
        /// <value>
        /// The automatic complete report request for company identifier.
        /// </value>
        public static AutoCompleteReportRequest AutoCompleteReportRequestForCompanyId
        {
            get
            {
                var autoCompleteReportRequest = new AutoCompleteReportRequest
                {
                    StartDate = new DateTime(2020, 05, 06),
                    EndDate = new DateTime(2020, 06, 05)
                };
                autoCompleteReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return autoCompleteReportRequest;
            }
        }

        /// <summary>
        /// Gets the automatic complete report request for customer segment identifier.
        /// </summary>
        /// <value>
        /// The automatic complete report request for customer segment identifier.
        /// </value>
        public static AutoCompleteReportRequest AutoCompleteReportRequestForCustomerSegmentId
        {
            get
            {
                var autoCompleteReportRequest = new AutoCompleteReportRequest
                {
                    StartDate = new DateTime(2020, 05, 06),
                    EndDate = new DateTime(2020, 06, 05)
                };
                autoCompleteReportRequest.CustomerSegmentNames.AddRange(new List<string> { "Tax Small" });
                return autoCompleteReportRequest;
            }
        }

        /// <summary>
        /// Gets the automatic complete report data for company.
        /// </summary>
        /// <value>
        /// The automatic complete report data for company.
        /// </value>
        private static AutoCompleteReportData AutoCompleteReportDataForCompany
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.ChartData.AddRange(AutoCompleteReportChartDataForCompany);
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the automatic complete report chart data for company.
        /// </summary>
        /// <value>
        /// The automatic complete report chart data for company.
        /// </value>
        private static List<TotalClicksReportData> AutoCompleteReportChartDataForCompany => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "Wet", Year ="2020" , Period = "4",  TotalCount = 10 },
            new TotalClicksReportData { Year ="2020" , Period = "2",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "3",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "5",  TotalCount = 0 }
        };

        /// <summary>
        /// Gets the position clicked histogram chart data.
        /// </summary>
        /// <value>
        /// The position clicked histogram chart data.
        /// </value>
        public static ICollection<TotalClicksReportData> PositionClickedHistogramChartData => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "1", Year ="2020" , Period = "22",  TotalCount = 10 },
            new TotalClicksReportData { Year ="2020" , Period = "19",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "20",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "21",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "23",  TotalCount = 0 }
        };

        /// <summary>
        /// Gets the position clicked histogram report data.
        /// </summary>
        /// <value>
        /// The position clicked histogram report data.
        /// </value>
        private static AutoCompleteReportData PositionClickedHistogramReportData
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.ChartData.AddRange(PositionClickedHistogramChartData);
                autoCompleteReportData.Years.AddRange(new List<string> { "2020-22", "2020-19", "2020-20", "2020-21", "2020-22", "2020-23" });
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the position clicked histogram report data for company.
        /// </summary>
        /// <value>
        /// The position clicked histogram report data for company.
        /// </value>
        private static AutoCompleteReportData PositionClickedHistogramReportDataForCompany
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.ChartData.AddRange(PositionClickedHistogramChartDataForCompany);
                autoCompleteReportData.Years.AddRange(new List<string> { "2020-22", "2020-19", "2020-20", "2020-21", "2020-22", "2020-23" });
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the position clicked histogram chart data for company.
        /// </summary>
        /// <value>
        /// The position clicked histogram chart data for company.
        /// </value>
        public static ICollection<TotalClicksReportData> PositionClickedHistogramChartDataForCompany => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "1", Year ="2020" , Period = "05",  TotalCount = 10 },
            new TotalClicksReportData { Year ="2020" , Period = "06",  TotalCount = 0 }
        };

        /// <summary>
        /// Gets the automatic complete report view model.
        /// </summary>
        /// <value>
        /// The automatic complete report view model.
        /// </value>
        public static AutoCompleteReportViewModel AutoCompleteReportViewModel => new AutoCompleteReportViewModel
        {
            StartDate = "06-05-2020",
            EndDate = "05-06-2020",
            ReportPeriod = ReportPeriod.Month
        };

        /// <summary>
        /// Gets the automatic complete week report view model.
        /// </summary>
        /// <value>
        /// The automatic complete week report view model.
        /// </value>
        public static AutoCompleteReportViewModel AutoCompleteWeekReportViewModel => new AutoCompleteReportViewModel
        {
            StartDate = "06-05-2020",
            EndDate = "05-06-2020",
            ReportPeriod = ReportPeriod.Week
        };

        /// <summary>
        /// Gets the automatic complete report view model for company identifier.
        /// </summary>
        /// <value>
        /// The automatic complete report view model for company identifier.
        /// </value>
        public static AutoCompleteReportViewModel AutoCompleteReportViewModelForCompanyId => new AutoCompleteReportViewModel
        {
            StartDate = "06-05-2020",
            EndDate = "05-06-2020",
            CompanyIds = new List<int> { 1 }
        };

        /// <summary>
        /// Gets the automatic complete report view model with invalid date.
        /// </summary>
        /// <value>
        /// The automatic complete report view model with invalid date.
        /// </value>
        public static AutoCompleteReportViewModel AutoCompleteReportViewModelWithInvalidDate => new AutoCompleteReportViewModel
        {
            StartDate = DateTime.Now.Date.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
            EndDate = DateTime.Now.AddYears(12).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
            ReportPeriod = ReportPeriod.Month,
            SubSiteId = null
        };

        /// <summary>
        /// Gets the automatic complete report view model for customer segment ids.
        /// </summary>
        /// <value>
        /// The automatic complete report view model for customer segment ids.
        /// </value>
        public static AutoCompleteReportViewModel AutoCompleteReportViewModelForCustomerSegmentIds => new AutoCompleteReportViewModel
        {
            StartDate = "10-07-2020",
            EndDate = "11-08-2020",
            CustomerSegmentNames = new List<string> { "Tax Small", "Law Large" }
        };

        /// <summary>
        /// Gets the automatic complete report request for customer segment ids.
        /// </summary>
        /// <value>
        /// The automatic complete report request for customer segment ids.
        /// </value>
        public static AutoCompleteReportRequest AutoCompleteReportRequestForCustomerSegmentIds
        {
            get
            {
                var autoCompleteReportRequest = new AutoCompleteReportRequest
                {
                    StartDate = new DateTime(2020, 07, 10),
                    EndDate = new DateTime(2020, 08, 11)
                };
                autoCompleteReportRequest.CompanyIds.AddRange(new List<int> { 1, 7 });
                return autoCompleteReportRequest;
            }
        }

        /// <summary>
        /// Gets the keystroke saved report data for company.
        /// </summary>
        /// <value>
        /// The keystroke saved report data for company.
        /// </value>
        private static AutoCompleteReportData KeystrokeSavedReportDataForCompany
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.ChartData.AddRange(KeystrokeSavedChartDataForCompany);
                autoCompleteReportData.Years.AddRange(new List<string> { "2020-22", "2020-19", "2020-20", "2020-21", "2020-22", "2020-23" });
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the keystroke saved chart data for company.
        /// </summary>
        /// <value>
        /// The keystroke saved chart data for company.
        /// </value>
        public static ICollection<TotalClicksReportData> KeystrokeSavedChartDataForCompany => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "2020-01", TotalKeystrokesSavedCount = 10},
            new TotalClicksReportData { Name = "2020-06", TotalKeystrokesSavedCount = 11}
        };

        /// <summary>
        /// Gets the keystroke saved report data.
        /// </summary>
        /// <value>
        /// The keystroke saved report data.
        /// </value>
        private static AutoCompleteReportData KeystrokeSavedReportData
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.ChartData.AddRange(KeystrokeSavedChartData);
                autoCompleteReportData.Years.AddRange(new List<string> { "2020-01", "2020-02", "2020-03", "2020-04", "2020-05" });
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the keystroke saved chart data.
        /// </summary>
        /// <value>
        /// The keystroke saved chart data.
        /// </value>
        public static ICollection<TotalClicksReportData> KeystrokeSavedChartData => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "2020-01", TotalKeystrokesSavedCount = 11 },
            new TotalClicksReportData { Name = "2020-02", TotalKeystrokesSavedCount = 114 },
            new TotalClicksReportData { Name = "2020-03", TotalKeystrokesSavedCount = 12 },
            new TotalClicksReportData { Name = "2020-04", TotalKeystrokesSavedCount = 11 },
            new TotalClicksReportData { Name = "2020-05", TotalKeystrokesSavedCount = 1 }
        };

        /// <summary>
        /// Gets the keystroke saved report data for compare with previous year.
        /// </summary>
        /// <value>
        /// The keystroke saved report data for compare with previous year.
        /// </value>
        private static AutoCompleteReportData KeystrokeSavedReportDataForCompareWithPreviousYear
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.ChartData.AddRange(KeystrokeSavedChartData);
                autoCompleteReportData.PreviousYearChartData.AddRange(KeystrokeSavedChartDataForCompareWithPreviousYear);
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the keystroke saved chart data for compare with previous year.
        /// </summary>
        /// <value>
        /// The keystroke saved chart data for compare with previous year.
        /// </value>
        public static ICollection<TotalClicksReportData> KeystrokeSavedChartDataForCompareWithPreviousYear => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "2019-01", TotalKeystrokesSavedCount = 112 },
            new TotalClicksReportData { Name = "2019-02", TotalKeystrokesSavedCount = 114 },
            new TotalClicksReportData { Name = "2019-03", TotalKeystrokesSavedCount = 12 },
            new TotalClicksReportData { Name = "2019-04", TotalKeystrokesSavedCount = 11 },
            new TotalClicksReportData { Name = "2019-05", TotalKeystrokesSavedCount = 1 }
        };

        /// <summary>
        /// Gets the customer segment units.
        /// </summary>
        /// <value>
        /// The customer segment units.
        /// </value>
        public static ICollection<CustomerSegmentUnit> CustomerSegmentUnits => new List<CustomerSegmentUnit>
        {
            new CustomerSegmentUnit {  Id = 1,  Name = "Legal" },
            new CustomerSegmentUnit {  Id = 1,  Name = "Tax" },
            new CustomerSegmentUnit {  Id = 1,  Name = "Public" },
            new CustomerSegmentUnit {  Id = 1,  Name = "Other" }
        };

        /// <summary>
        /// Gets the automatic complete report request for customer segment unit
        /// </summary>
        /// <value>
        /// The automatic complete report request for customer segment unit.
        /// </value>
        public static AutoCompleteReportRequest AutoCompleteReportRequestForCustomerSegmentUnit
        {
            get
            {
                var autoCompleteReportRequest = new AutoCompleteReportRequest
                {
                    StartDate = new DateTime(2020, 05, 06),
                    EndDate = new DateTime(2020, 06, 05)
                };
                autoCompleteReportRequest.CustomerSegmentUnitNames.AddRange(new List<string> { "Tax" });
                return autoCompleteReportRequest;
            }
        }

        /// <summary>
        /// Gets the automatic complete report view model for customer segment unit.
        /// </summary>
        /// <value>
        /// The automatic complete report view model for customer segment unit.
        /// </value>
        public static AutoCompleteReportViewModel AutoCompleteReportViewModelForCustomerSegmentUnit => new AutoCompleteReportViewModel
        {
            StartDate = "10-07-2020",
            EndDate = "11-08-2020",
            CustomerSegmentUnitNames = new List<string> { "Tax", "Legal" }
        };

        #endregion
    }
}
