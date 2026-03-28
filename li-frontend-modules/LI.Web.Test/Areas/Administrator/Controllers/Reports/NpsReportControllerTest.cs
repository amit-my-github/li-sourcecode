using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.SubSite;
using LI.Web.Areas.Administrator.Controllers.Reports;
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
using System.Globalization;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using CustomerSegment = LI.Model.BusinessModel.Reports.CustomerSegment;
using NpsMonthlyReportData = LI.Model.BusinessModel.Reports.Nps.NpsMonthlyReportData;
using NpsReportRequest = LI.Web.Areas.Administrator.Models.Report.NpsReportRequest;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{
	/// <summary>
	/// NPS report controller test class
	/// </summary>
	[TestClass]
	public class NpsReportControllerTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The target
		/// </summary>
		private NpsReportController _target;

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
			_target = new NpsReportController
			{
				DefaultCriteriaProviderServiceProxy = MockDefaultCriteriaProviderServiceProxy,
				NpsReportServiceProxy = MockNpsReportServiceProxy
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

		#region Test Methods

		/// <summary>
		/// Scenario: Test Index action when default filters data not exist.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void IndexWithoutFilterDataTest()
		{
			//Arrange
			SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
			MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetNpsReportGeneralFilters()).Return(null);

			//Act
			var actual = _target.Index() as ViewResult;

			//Assert
			Assert.IsNotNull(actual);
			var actualViewModel = actual.Model as NpsReportViewModel;
			Assert.IsNotNull(actualViewModel);
			Assert.IsFalse(actualViewModel.SubSites.HasItem());
			Assert.IsFalse(actualViewModel.Companies.HasItem());
			Assert.IsFalse(actualViewModel.CustomerSegments.HasItem());
			Assert.IsFalse(actualViewModel.CustomerSegmentUnits.HasItem());
			Assert.AreEqual(new DateTime(DateTime.Now.Year, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.StartDate);
			Assert.AreEqual(DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.EndDate);
		}

		/// <summary>
		/// Scenario: Test Index action.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void IndexTest()
		{
			//Arrange
			SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
			MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetNpsReportGeneralFilters()).Return(GetNpsReportData());

			//Act
			var actual = _target.Index() as ViewResult;

			//Assert
			Assert.IsNotNull(actual);
			var actualViewModel = actual.Model as NpsReportViewModel;
			Assert.IsNotNull(actualViewModel);
			Assert.IsTrue(actualViewModel.SubSites.HasItem());
			Assert.IsTrue(actualViewModel.Companies.HasItem());
			Assert.IsTrue(actualViewModel.CustomerSegments.HasItem());
			Assert.IsTrue(actualViewModel.ReportPeriods.HasItem());
			Assert.IsTrue(actualViewModel.CustomerSegmentUnits.HasItem());
			Assert.AreEqual(null, actualViewModel.UserType);
			Assert.AreEqual(null, actualViewModel.UsageType);
			Assert.AreEqual(null, actualViewModel.SubSiteId);
			Assert.AreEqual(null, actualViewModel.ReportYear);
			Assert.AreEqual(0, actualViewModel.CompanyId);
			Assert.AreEqual(null, actualViewModel.ReportPeriod);
			Assert.IsTrue(actualViewModel.Years.HasItem());
			Assert.AreEqual(4, actualViewModel.ReportPeriods.Count);
			Assert.AreEqual(new DateTime(DateTime.Now.Year, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.StartDate);
			Assert.AreEqual(DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.EndDate);
		}

		/// <summary>
		/// Scenario: Test GetNpsScoreReportData action method to get data with null request.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsScoreReportDataWithNullRequestTest()
		{
			//Act
			var actual = _target.GetNpsScoreReportData(null);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(false, actual.GetObject<bool>("Success"));
			Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.AdminReportNotFoundMessage, StringComparison.Ordinal) > -1);
		}

		/// <summary>
		/// Scenario: Test GetNpsScoreReportData action method to get data with invalid start date in request.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsScoreReportDataWithInvalidStartDateTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsScore();
			request.StartDate = DateTime.MinValue;

			//Act
			var actual = _target.GetNpsScoreReportData(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(false, actual.GetObject<bool>("Success"));
			Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.IncorrectDateErrorMessage, StringComparison.Ordinal) > -1);
		}

		/// <summary>
		/// Scenario: Test GetNpsScoreReportData action method to get data with future date.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsScoreReportDataWithFutureDateTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsScore();
			request.EndDate = DateTime.Today.AddDays(1);

			//Act
			var actual = _target.GetNpsScoreReportData(request);

			//Assert
			AssertValidationResponse(actual, "Date must be less than current date");
		}

		/// <summary>
		/// Scenario: Test GetNpsScoreReportData action method to get data with start date earlier than end date.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsScoreReportDataWithStartDateEarlierThanEndDateTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsScore();
			request.EndDate = request.EndDate.AddMonths(-2);
			request.StartDate = request.EndDate.AddDays(1);

			//Act
			var actual = _target.GetNpsScoreReportData(request);

			//Assert
			AssertValidationResponse(actual, "Start date must be equal to or earlier than the end date.");
		}

		/// <summary>
		/// Scenario: Test GetNpsScoreReportData action method to get data when date range exceeded the max limit.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsScoreReportDataWhenDateRangeExceededMaxLimitTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsScore();
			request.StartDate = request.StartDate.AddDays(-1);

			//Act
			var actual = _target.GetNpsScoreReportData(request);

			//Assert
			AssertValidationResponse(actual, "The date range difference should not be more than 1 year.");
		}

		/// <summary>
		/// Scenario: Test GetNpsScoreReportData action method to get data.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsScoreReportDataTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsScore();
			request.StartDate = new DateTime(2019, 09, 01, 0, 0, 0, DateTimeKind.Unspecified);
			request.EndDate = new DateTime(2020, 08, 31, 0, 0, 0, DateTimeKind.Unspecified);
			SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
			MockNpsReportServiceProxy.Expect(x => x.GetNpsScoreChartData(null)).IgnoreArguments().Return(GetNpsScoreReportDataResponse());

			//Act
			var actual = _target.GetNpsScoreReportData(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			var response = actual.Data as JsonResponse;
			Assert.IsNotNull(response);
			Assert.IsTrue(response.Success);
			Assert.IsNotNull(response.Data);
			Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
			var actualReportData = response.Data as Web.Areas.Administrator.Models.Report.NpsReportResponse;
			Assert.IsNotNull(actualReportData);
			Assert.IsTrue(actualReportData.NpsScore.HasItem());
			Assert.IsFalse(actualReportData.PreviousYearNpsScore.HasItem());
			Assert.IsTrue(actualReportData.Years.HasItem());
		}

		/// <summary>
		/// Scenario: Test NpsReportExport action method to export report with null request.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void NpsReportExportWithNullRequestTest()
		{
			//Act
			var actual = _target.NpsReportExport(null);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(false, actual.GetObject<bool>("Success"));
			Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.AdminReportNotFoundMessage, StringComparison.Ordinal) > -1);
		}

		/// <summary>
		/// Scenario: Test NpsReportExport action method to export report with invalid start date in request.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void NpsReportExportWithInvalidStartDateTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsScore();
			request.StartDate = DateTime.MinValue;

			//Act
			var actual = _target.NpsReportExport(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(false, actual.GetObject<bool>("Success"));
			Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.IncorrectDateErrorMessage, StringComparison.Ordinal) > -1);
		}

		/// <summary>
		/// Scenario: Test NpsReportExport action method to export report with future date.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void NpsReportExportWithFutureDateTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsScore();
			request.EndDate = DateTime.Today.AddDays(1);

			//Act
			var actual = _target.NpsReportExport(request);

			//Assert
			AssertValidationResponse(actual, "Date must be less than current date");
		}

		/// <summary>
		/// Scenario: Test NpsReportExport action method to export report with start date earlier than end date.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void NpsReportExportWithStartDateEarlierThanEndDateTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsScore();
			request.EndDate = request.EndDate.AddMonths(-2);
			request.StartDate = request.EndDate.AddDays(1);

			//Act
			var actual = _target.NpsReportExport(request);

			//Assert
			AssertValidationResponse(actual, "Start date must be equal to or earlier than the end date.");
		}

		/// <summary>
		/// Scenario: Test NpsReportExport action method to export report when date range exceeded the max limit.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void NpsReportExportWhenDateRangeExceededMaxLimitTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsScore();
			request.StartDate = request.StartDate.AddDays(-1);

			//Act
			var actual = _target.NpsReportExport(request);

			//Assert
			AssertValidationResponse(actual, "The date range difference should not be more than 1 year.");
		}

		/// <summary>
		/// Scenario: Test NpsReportExport action method to export report.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void NpsReportExportTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsScore();
			request.StartDate = new DateTime(2019, 09, 01, 0, 0, 0, DateTimeKind.Unspecified);
			request.EndDate = new DateTime(2020, 08, 31, 0, 0, 0, DateTimeKind.Unspecified);
			SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
			MockNpsReportServiceProxy.Expect(x => x.NpsReportExport(null)).IgnoreArguments();

			//Act
			var actual = _target.NpsReportExport(request);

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
		/// Scenario: Test NpsReportExport action method to export report for monthly data.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void NpsReportExportForMonthlyDataReportTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsMonthlyData();
			SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
			MockNpsReportServiceProxy.Expect(x => x.NpsReportExport(null)).IgnoreArguments();

			//Act
			var actual = _target.NpsReportExport(request);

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
		/// Scenario: Test GetNpsMonthlyReportData action method to get data with null request.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsMonthlyReportDataWithNullRequestTest()
		{
			//Act
			var actual = _target.GetNpsMonthlyReportData(null);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(false, actual.GetObject<bool>("Success"));
			Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.AdminReportNotFoundMessage, StringComparison.Ordinal) > -1);
		}

		/// <summary>
		/// Scenario: Test GetNpsMonthlyReportData action method to get data.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsMonthlyReportDataTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsMonthlyData();
			SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
			MockNpsReportServiceProxy.Expect(x => x.GetNpsMonthlyReportData(null)).IgnoreArguments().Return(GetNpsMonthlyReportDataResponse);

			//Act
			var actual = _target.GetNpsMonthlyReportData(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			var response = actual.Data as JsonResponse;
			Assert.IsNotNull(response);
			Assert.IsTrue(response.Success);
			Assert.IsNotNull(response.Data);
			Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
			var actualReportData = response.Data as ICollection<NpsMonthlyReportData>;
			Assert.IsNotNull(actualReportData);
			Assert.IsTrue(actualReportData.HasItem());
			var actualReportDataList = actualReportData.ToList();
			Assert.AreEqual(1, actualReportDataList.Count);
			Assert.AreEqual("January", actualReportDataList[0].Month);
			Assert.AreEqual("10", actualReportDataList[0].Score);
			Assert.AreEqual("5", actualReportDataList[0].Impressions);
			Assert.AreEqual("2", actualReportDataList[0].Responses);
			Assert.AreEqual("1", actualReportDataList[0].Promoters);
			Assert.AreEqual("0", actualReportDataList[0].Passives);
			Assert.AreEqual("1", actualReportDataList[0].Detractors);
			Assert.AreEqual("4", actualReportDataList[0].FirstUsers);
			Assert.AreEqual("1", actualReportDataList[0].IntermediateUsers);
			Assert.AreEqual("10", actualReportDataList[0].MatureUsers);
		}

		/// <summary>
		/// Scenario: Test GetNpsDriversChart action method to get data with null request.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsDriverReportDataWithNullRequestTest()
		{
			//Act
			var actual = _target.GetNpsDriversChart(null);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(false, actual.GetObject<bool>("Success"));
			Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.AdminReportNotFoundMessage, StringComparison.Ordinal) > -1);
		}

		/// <summary>
		/// Scenario: Test GetNpsDriversChart action method to get data with invalid start date in request.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsDriverReportDataWithInvalidStartDateTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsDriver();
			request.StartDate = DateTime.MinValue;

			//Act
			var actual = _target.GetNpsDriversChart(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(false, actual.GetObject<bool>("Success"));
			Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.IncorrectDateErrorMessage, StringComparison.Ordinal) > -1);
		}

		/// <summary>
		/// Scenario: Test GetNpsDriversChart action method to get data with future date.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsDriverReportDataWithFutureDateTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsDriver();
			request.EndDate = DateTime.Today.AddDays(1);

			//Act
			var actual = _target.GetNpsDriversChart(request);

			//Assert
			AssertValidationResponse(actual, "Date must be less than current date");
		}

		/// <summary>
		/// Scenario: Test GetNpsDriversChart action method to get data with start date earlier than end date.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsDriverReportDataWithStartDateEarlierThanEndDateTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsDriver();
			request.EndDate = request.EndDate.AddMonths(-2);
			request.StartDate = request.EndDate.AddDays(1);

			//Act
			var actual = _target.GetNpsDriversChart(request);

			//Assert
			AssertValidationResponse(actual, "Start date must be equal to or earlier than the end date.");
		}

		/// <summary>
		/// Scenario: Test GetNpsDriversChart action method to get data when date range exceeded the max limit.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsDriverReportDataWhenDateRangeExceededMaxLimitTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsDriver();
			request.StartDate = request.StartDate.AddDays(-1);

			//Act
			var actual = _target.GetNpsDriversChart(request);

			//Assert
			AssertValidationResponse(actual, "The date range difference should not be more than 1 year.");
		}

		/// <summary>
		/// Scenario: Test GetNpsDriversChart action method to get data.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsDriverReportDataTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsDriver();
			request.StartDate = new DateTime(2019, 09, 01, 0, 0, 0, DateTimeKind.Unspecified);
			request.EndDate = new DateTime(2020, 08, 31, 0, 0, 0, DateTimeKind.Unspecified);
			SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
			MockNpsReportServiceProxy.Expect(x => x.GetNpsDriverChart(null)).IgnoreArguments().Return(GetNpsScoreReportDataResponse());

			//Act
			var actual = _target.GetNpsDriversChart(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			var response = actual.Data as JsonResponse;
			Assert.IsNotNull(response);
			Assert.IsTrue(response.Success);
			Assert.IsNotNull(response.Data);
			Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
			var actualReportData = response.Data as Web.Areas.Administrator.Models.Report.NpsReportResponse;
			Assert.IsNotNull(actualReportData);
			Assert.AreEqual("DETRACTOR", request.UserType);
			Assert.AreEqual("MATURE", request.UsageType);
			Assert.IsTrue(actualReportData.NpsDrivers.HasItem());
		}

		/// <summary>
		/// Scenario: Test GetNpsResponsesReportData action method to get data with null request.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsResponsesReportDataWithNullRequestTest()
		{
			//Act
			var actual = _target.GetNpsResponsesReportData(null);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(false, actual.GetObject<bool>("Success"));
			Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.AdminReportNotFoundMessage, StringComparison.Ordinal) > -1);
		}

		/// <summary>
		/// Scenario: Test GetNpsResponsesReportData action method to get data with invalid start date in request.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsResponsesReportDataWithInvalidStartDateTest()
		{
			//Arrange
			var request = NpsReportRequestForNpsResponses();
			request.StartDate = DateTime.MinValue;

			//Act
			var actual = _target.GetNpsResponsesReportData(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(false, actual.GetObject<bool>("Success"));
			Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.IncorrectDateErrorMessage, StringComparison.Ordinal) > -1);
		}

		/// <summary>
		/// Scenario: Test GetNpsResponsesReportData action method to get data with future date.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsResponsesReportDataWithFutureDateTest()
		{
			//Arrange
			var request = NpsReportRequestForNpsResponses();
			request.EndDate = DateTime.Today.AddDays(1);

			//Act
			var actual = _target.GetNpsResponsesReportData(request);

			//Assert
			AssertValidationResponse(actual, "Date must be less than current date");
		}

		/// <summary>
		/// Scenario: Test GetNpsResponsesReportData action method to get data with start date earlier than end date.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsResponsesReportDataWithStartDateEarlierThanEndDateTest()
		{
			//Arrange
			var request = NpsReportRequestForNpsResponses();
			request.EndDate = request.EndDate.AddMonths(-2);
			request.StartDate = request.EndDate.AddDays(1);

			//Act
			var actual = _target.GetNpsResponsesReportData(request);

			//Assert
			AssertValidationResponse(actual, "Start date must be equal to or earlier than the end date.");
		}

		/// <summary>
		/// Scenario: Test GetNpsResponsesReportData action method to get data when date range exceeded the max limit.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsResponsesReportDataWhenDateRangeExceededMaxLimitTest()
		{
			//Arrange
			var request = NpsReportRequestForNpsResponses();
			request.StartDate = request.StartDate.AddDays(-1);

			//Act
			var actual = _target.GetNpsResponsesReportData(request);

			//Assert
			AssertValidationResponse(actual, "The date range difference should not be more than 1 year.");
		}

		/// <summary>
		/// Scenario: Test GetNpsResponsesReportData action method to get data.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsResponsesReportDataTest()
		{
			//Arrange
			var request = NpsReportRequestForNpsResponses();
			request.StartDate = new DateTime(2019, 09, 01, 0, 0, 0, DateTimeKind.Unspecified);
			request.EndDate = new DateTime(2020, 08, 31, 0, 0, 0, DateTimeKind.Unspecified);
			SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
			MockNpsReportServiceProxy.Expect(x => x.GetNpsResponsesReportData(null)).IgnoreArguments().Return(GetNpsResponsesReportResponse());

			//Act
			var actual = _target.GetNpsResponsesReportData(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			var response = actual.Data as JsonResponse;
			Assert.IsNotNull(response);
			Assert.IsTrue(response.Success);
			Assert.IsNotNull(response.Data);
			Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
			var actualReportData = response.Data as Web.Areas.Administrator.Models.Report.NpsReportResponse;
			Assert.IsNotNull(actualReportData);
			Assert.AreEqual("DETRACTOR", request.UserType);
			Assert.AreEqual("MATURE", request.UsageType);
			Assert.IsTrue(actualReportData.NpsResponseDetails.HasItem());
		}

		/// <summary>
		/// Scenario: Test method for GetNpsResponseUserDetails to bad request.
		/// Expectation: Test method should return bad request status code.
		/// </summary>
		[TestMethod]
		public void GetNpsResponseUserDetailsBadRequestTest()
		{
			//Act
			var actual = _target.GetNpsResponseUserDetails(0) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
		}

		/// <summary>
		/// Scenario: Test method for GetNpsResponseUserDetails with user id.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetNpsResponseUserDetailsTest()
		{
			//Arrange
			MockNpsReportServiceProxy.Expect(x => x.GetNpsResponseUserDetails(1)).IgnoreArguments().Return(NpsUserMetadata());

			//Act
			var actual = _target.GetNpsResponseUserDetails(1) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual);
			var viewModel = actual.Model as NpsUserMetadataViewModel;
			Assert.AreEqual("10", viewModel.TotalLogOnCount);
			Assert.AreEqual("13", viewModel.TotalAlertsCreated);
			Assert.AreEqual("154", viewModel.TotalDossiersCreated);
			Assert.AreEqual("21", viewModel.TotalDocumentClicks);
			Assert.AreEqual("487", viewModel.TotalSearches);
			Assert.AreEqual(new DateTime(2019, 09, 18, 0, 0, 0, DateTimeKind.Unspecified), viewModel.FirstLogOnDate);
			Assert.IsTrue(viewModel.PreviousNpsScores.HasItem());
			Assert.AreEqual(4, viewModel.PreviousNpsScores.Count);
		}

		/// <summary>
		/// Scenario: Test method for GetNpsResponseUserDetails to bad request test.
		/// Expectation: Test method should return bad request status code.
		/// </summary>
		[TestMethod]
		public void GetNpsResponseUserDetailsNullResponseTest()
		{
			//Arrange
			MockNpsReportServiceProxy.Expect(x => x.GetNpsResponseUserDetails(1)).IgnoreArguments().Return(null);

			//Act
			var actual = _target.GetNpsResponseUserDetails(1) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
		}

		/// <summary>
		/// Scenario: Test GetNpsUsageTypeChart action method to get data with null request.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsUsageTypeReportDataWithNullRequestTest()
		{
			//Act
			var actual = _target.GetNpsUsageTypeChart(null);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(false, actual.GetObject<bool>("Success"));
			Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.AdminReportNotFoundMessage, StringComparison.Ordinal) > -1);
		}

		/// <summary>
		/// Scenario: Test GetNpsUsageTypeChart action method to get data with invalid start date in request.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsUsageTypeReportDataWithInvalidStartDateTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsUsageType();
			request.StartDate = DateTime.MinValue;

			//Act
			var actual = _target.GetNpsUsageTypeChart(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(false, actual.GetObject<bool>("Success"));
			Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.IncorrectDateErrorMessage, StringComparison.Ordinal) > -1);
		}

		/// <summary>
		/// Scenario: Test GetNpsUsageTypeChart action method to get data with future date.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsUsageTypeReportDataWithFutureDateTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsUsageType();
			request.EndDate = DateTime.Today.AddDays(1);

			//Act
			var actual = _target.GetNpsUsageTypeChart(request);

			//Assert
			AssertValidationResponse(actual, "Date must be less than current date");
		}

		/// <summary>
		/// Scenario: Test GetNpsUsageTypeChart action method to get data with start date earlier than end date.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsUsageTypeReportDataWithStartDateEarlierThanEndDateTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsUsageType();
			request.EndDate = request.EndDate.AddMonths(-2);
			request.StartDate = request.EndDate.AddDays(1);

			//Act
			var actual = _target.GetNpsUsageTypeChart(request);

			//Assert
			AssertValidationResponse(actual, "Start date must be equal to or earlier than the end date.");
		}

		/// <summary>
		/// Scenario: Test GetNpsUsageTypeChart action method to get data when date range exceeded the max limit.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsUsageTypeReportDataWhenDateRangeExceededMaxLimitTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsUsageType();
			request.StartDate = request.StartDate.AddDays(-1);

			//Act
			var actual = _target.GetNpsUsageTypeChart(request);

			//Assert
			AssertValidationResponse(actual, "The date range difference should not be more than 1 year.");
		}

		/// <summary>
		/// Scenario: Test GetNpsUsageTypeChart action method to get data.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetNpsUsageTypeReportDataTest()
		{
			//Arrange
			var request = GetNpsReportRequestForNpsUsageType();
			request.StartDate = new DateTime(2019, 09, 01, 0, 0, 0, DateTimeKind.Unspecified);
			request.EndDate = new DateTime(2020, 08, 31, 0, 0, 0, DateTimeKind.Unspecified);
			SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
			MockNpsReportServiceProxy.Expect(x => x.GetNpsUsageTypeChart(null)).IgnoreArguments().Return(GetNpsUsageTypeReportDataResponse());

			//Act
			var actual = _target.GetNpsUsageTypeChart(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			var response = actual.Data as JsonResponse;
			Assert.IsNotNull(response);
			Assert.IsTrue(response.Success);
			Assert.IsNotNull(response.Data);
			Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
			var actualReportData = response.Data as Web.Areas.Administrator.Models.Report.NpsUsageTypeReportResponse;
			Assert.IsNotNull(actualReportData);
			Assert.AreEqual("MATURE", request.UsageType);
			Assert.IsTrue(actualReportData.NpsUsageType.HasItem());
		}

		/// <summary>
		/// Scenario: Test method to save export report schedule.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void SaveReportExportScheduleTest()
		{
			// Arrange
			var hash = DataValidator.GetHash(NpsReportType.NpsScore);
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
			MockNpsReportServiceProxy.Expect(x => x.SaveExportSchedule(null)).IgnoreArguments().Return(1);

			// Act
			var actual = _target.SaveReportExportSchedule(ReportExportScheduleDetails, hash) as JsonResult;

			// Assert
			Assert.IsNotNull(actual);
			var response = actual.Data as JsonResponse;
			Assert.IsNotNull(response.Data);
		}

		/// <summary>
		/// Scenario: Test method to save export report schedule with invalid email.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void SaveReportExportScheduleWithInvalidEmailTest()
		{
			//Arrange
			var hash = DataValidator.GetHash(NpsReportType.NpsScore);

			// Act
			var actual = _target.SaveReportExportSchedule(ReportExportScheduleDetailsWithInvalidEmail, hash) as JsonResult;

			// Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(TextResources.SearchResultsEmailSearchResultsEmailIsValidation, actual.GetObject<string>("response"));
		}

		/// <summary>
		/// Scenario: Test method to save export report schedule for null request.
		/// Expectation: Result should be null and response as expected.
		/// </summary>
		[TestMethod]
		public void SaveReportExportScheduleNullTest()
		{
			//Arrange
			var hash = DataValidator.GetHash(NpsReportType.NpsScore);

			// Act
			var actual = _target.SaveReportExportSchedule(null, hash) as JsonResult;

			// Assert
			Assert.IsNotNull(actual);
			var response = actual.Data as JsonResponse;
			Assert.IsNull(response.Data);
		}

		/// <summary>
		/// Scenario: Test method to save export report schedule for invalid report code.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void SaveReportExportScheduleWithInvalidReportCodeTest()
		{
			//Arrange
			var hash = DataValidator.GetHash(NpsReportType.NpsScore);

			// Act
			var actual = _target.SaveReportExportSchedule(ReportExportScheduleDetailsWithInvalidReportCode, hash) as JsonResult;

			// Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(TextResources.InvalidRequestMessage, actual.GetObject<string>("response"));
		}

		/// <summary>
		/// Scenario: Test method to get export schedule details.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetExportSchedulesTest()
		{
			//Arrange
			var hash = DataValidator.GetHash(NpsReportType.NpsScore);
			SessionManager.UserId = 1;
			SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
			MockNpsReportServiceProxy.Expect(x => x.GetExportSchedules(1, null, UserRole.LegalIntelligenceAdministrator)).IgnoreArguments().Return(ReportExportScheduleData);

			//Act
			var actual = _target.GetExportSchedules(NpsReportType.NpsScore, hash);

			//Assert
			Assert.IsNotNull(actual);
			var data = actual.Data as JsonResponse;
			Assert.IsNotNull(data.Data);
			var response = data.Data as ICollection<ReportExportScheduleData<LI.Model.BusinessModel.Reports.Nps.NpsReportScheduleResponse>>;
			Assert.IsNotNull(response);
			Assert.AreEqual("Schedule-1", response.ElementAt(0).Name);
		}

		/// <summary>
		/// Scenario: Test method to get export schedule details for null data.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetExportSchedulesNullDataTest()
		{
			//Arrange
			var hash = DataValidator.GetHash(NpsReportType.NpsScore);
			SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
			MockNpsReportServiceProxy.Expect(x => x.GetExportSchedules(1, null, UserRole.LegalIntelligenceAdministrator)).IgnoreArguments();

			//Act
			var actual = _target.GetExportSchedules(NpsReportType.NpsScore, hash);

			//Assert
			Assert.IsNotNull(actual);
			var data = actual.Data as JsonResponse;
			Assert.IsNull(data.Data);
		}

		/// <summary>
		/// Scenario: Test method to get export schedule details for tampered request.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetExportSchedulesTamperedRequestTest()
		{
			//Arrange
			var hash = DataValidator.GetHash(NpsReportType.NpsUsageType);
			MockNpsReportServiceProxy.Expect(x => x.GetExportSchedules(1, null, UserRole.LegalIntelligenceAdministrator)).IgnoreArguments();

			//Act
			var actual = _target.GetExportSchedules(NpsReportType.NpsScore, hash);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(TextResources.InvalidRequestMessage, actual.GetObject<string>("response"));
		}

		/// <summary>
		/// Scenario: Test method to get export schedules details with null request.
		/// Expectation: Result should be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetExportSchedulesNullTest()
		{
			//Act
			var actual = _target.GetExportSchedules(null, null);

			//Assert
			Assert.IsNotNull(actual);
		}

		#endregion

		#region Test Data

		/// <summary>
		/// Validates the validation response.
		/// </summary>
		/// <param name="actual">The actual.</param>
		/// <param name="expectedMessage">The expected message.</param>
		private static void AssertValidationResponse(JsonResult actual, string expectedMessage)
		{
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
		/// Gets the NPS report request for NPS score.
		/// </summary>
		/// <returns>
		/// Returns NPS report request
		/// </returns>
		private static NpsReportRequest GetNpsReportRequestForNpsScore()
		{
			var request = new NpsReportRequest
			{
				ReportPeriod = ReportPeriod.Quarter,
				ReportOption = SearchReportGroup.CurrentPeriod,
				StartDate = DateTime.Now.AddDays(-365).Date,
				EndDate = DateTime.Now.Date,
				ReportName = NpsReportType.NpsScore
			};
			request.CompanyIds.AddRange(new List<int> { 1, 2 });
			return request;
		}

		/// <summary>
		/// Gets the report data response.
		/// </summary>
		/// <returns>
		/// Returns Nps report data
		/// </returns>
		private static LI.Model.BusinessModel.Reports.Nps.NpsReportResponse GetNpsScoreReportDataResponse()
		{
			var response = new LI.Model.BusinessModel.Reports.Nps.NpsReportResponse();
			response.NpsScore.AddRange(new List<LI.Model.BusinessModel.Reports.Nps.NpsReportChartData>
			{
				new LI.Model.BusinessModel.Reports.Nps.NpsReportChartData { Year ="2023" , Score = 10 },
				new LI.Model.BusinessModel.Reports.Nps.NpsReportChartData { Year ="2023" , Score = 0 },
				new LI.Model.BusinessModel.Reports.Nps.NpsReportChartData { Year ="2023" , Score = 3 },
				new LI.Model.BusinessModel.Reports.Nps.NpsReportChartData { Year ="2023" , Score = 0 }
			});
			response.NpsDrivers.AddRange(new List<LI.Model.BusinessModel.Reports.Nps.NpsReportChartData>
			{
				new LI.Model.BusinessModel.Reports.Nps.NpsReportChartData { DriverCode = "PRODUCT", Count = 2},
				new LI.Model.BusinessModel.Reports.Nps.NpsReportChartData { DriverCode = "PRODUCT_EXPERIENCE_DOSSIER_USAGE", Count = 2},
				new LI.Model.BusinessModel.Reports.Nps.NpsReportChartData { DriverCode = "CONTENT", Count = 1},
				new LI.Model.BusinessModel.Reports.Nps.NpsReportChartData { DriverCode = "OVERALL_EXPERIENCE", Count = 4}
			});
			response.Years.AddRange(new List<string> { "2023-01", "2023-02", "2023-03", "2023-05", "2023-06" });
			return response;
		}

		/// <summary>
		/// Gets the Nps report data.
		/// </summary>
		/// <returns>
		/// Returns Nps report data
		/// </returns>
		private static LI.Model.BusinessModel.Reports.Nps.NpsReportData GetNpsReportData()
		{
			var npsReportData = new LI.Model.BusinessModel.Reports.Nps.NpsReportData();
			npsReportData.SubSiteInformation.AddRange(SubSiteInformation);
			npsReportData.CustomerSegmentItems.AddRange(CustomerSegments);
			npsReportData.Companies.AddRange(Companies);
			npsReportData.CustomerSegmentUnitItems.AddRange(CustomerSegmentUnits);
			return npsReportData;
		}

		/// <summary>
		/// Gets the sub site information.
		/// </summary>
		/// <value>
		/// The sub site information.
		/// </value>
		private static ICollection<SubSiteInformation> SubSiteInformation => new List<SubSiteInformation>
		{
			new SubSiteInformation { Id = 1, Name = "All Web-sites" },
			new SubSiteInformation { Id = 1, Name = "Legal Intelligence" },
			new SubSiteInformation { Id = 2, Name = "Public Intelligence" },
			new SubSiteInformation { Id = 3, Name = "Tax Intelligence" }
		};

		/// <summary>
		/// Gets the companies.
		/// </summary>
		/// <value>
		/// The companies.
		/// </value>
		private static ICollection<CompanyData> Companies => new List<CompanyData>
		{
			new CompanyData{ CompanyId = 1, CompanyName = "Legal Intelligence", CompanyType = CompanyType.Regular },
			new CompanyData{ CompanyId = 2, CompanyName = "MS Company", CompanyType = CompanyType.Regular },
			new CompanyData{ CompanyId = 3, CompanyName = "Internal Company", CompanyType = CompanyType.Pilot }
		};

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
		/// Gets the NPS report request for NPS monthly data.
		/// </summary>
		/// <returns>
		/// Returns NPS report request
		/// </returns>
		private static NpsReportRequest GetNpsReportRequestForNpsMonthlyData()
		{
			var request = new NpsReportRequest
			{
				ReportYear = 2023,
				ReportName = NpsReportType.NpsMonthlyData
			};
			request.CompanyIds.AddRange(new List<int> { 1, 2 });
			return request;
		}

		/// <summary>
		/// Gets the get NPS monthly report data response.
		/// </summary>
		/// <value>
		/// The get NPS monthly report data response.
		/// </value>
		private static ICollection<NpsMonthlyReportData> GetNpsMonthlyReportDataResponse => new List<NpsMonthlyReportData>
		{
			new NpsMonthlyReportData
			{
				Month = "January",
				Score = "10",
				Impressions = "5",
				Responses= "2",
				Promoters= "1",
				Passives= "0",
				Detractors= "1",
				FirstUsers= "4",
				IntermediateUsers= "1",
				MatureUsers= "10"
			}
		};

		/// <summary>
		/// Gets the NPS report request for NPS driver.
		/// </summary>
		/// <returns>
		/// Returns NPS report request
		/// </returns>
		private static NpsReportRequest GetNpsReportRequestForNpsDriver()
		{
			var request = new NpsReportRequest
			{
				StartDate = DateTime.Now.AddDays(-365).Date,
				EndDate = DateTime.Now.Date,
				UserType = NpsUserType.Detractor,
				UsageType = NpsUsageType.Mature,
				ReportName = NpsReportType.NpsDrivers
			};
			request.CompanyIds.AddRange(new List<int> { 1, 2 });
			return request;
		}

		/// <summary>
		/// Gets the type of the NPS report request for NPS usage.
		/// </summary>
		/// <returns></returns>
		private static NpsReportRequest GetNpsReportRequestForNpsUsageType()
		{
			var request = new NpsReportRequest
			{
				StartDate = DateTime.Now.AddDays(-365).Date,
				EndDate = DateTime.Now.Date,
				UsageType = NpsUsageType.Mature,
				ReportName = NpsReportType.NpsUsageType,
				ReportPeriod = ReportPeriod.Quarter,
				ReportOption = SearchReportGroup.CurrentPeriod,
			};
			request.CompanyIds.AddRange(new List<int> { 1, 2 });
			return request;
		}

		/// <summary>
		/// Gets the NPS usage type report data response.
		/// </summary>
		/// <returns>
		/// Returns NPS usage type report response
		/// </returns>
		private static LI.Model.BusinessModel.Reports.Nps.NpsUsageTypeReportResponse GetNpsUsageTypeReportDataResponse()
		{
			var response = new LI.Model.BusinessModel.Reports.Nps.NpsUsageTypeReportResponse();
			response.NpsUsageType.AddRange(new List<LI.Model.BusinessModel.Reports.Nps.NpsReportChartData>
			{
				new LI.Model.BusinessModel.Reports.Nps.NpsReportChartData { Year ="2023-1", UsageType = NpsUsageType.First, Count=11  },
				new LI.Model.BusinessModel.Reports.Nps.NpsReportChartData { Year ="2023-2", UsageType = NpsUsageType.Mature, Count=9 },
				new LI.Model.BusinessModel.Reports.Nps.NpsReportChartData { Year ="2023-3", UsageType = NpsUsageType.Intermediate, Count=2 },
			});
			response.Years.AddRange(new List<string> { "2023-01", "2023-02", "2023-03", "2023-05", "2023-06" });
			return response;
		}

		/// <summary>
		/// Gets the NPS report request for NPS responses.
		/// </summary>
		/// <value>
		/// The NPS report request for NPS responses.
		/// </value>
		private static NpsReportRequest NpsReportRequestForNpsResponses()
		{
			var request = new NpsReportRequest
			{
				StartDate = DateTime.Now.AddDays(-365).Date,
				EndDate = DateTime.Now.Date,
				UserType = NpsUserType.Detractor,
				UsageType = NpsUsageType.Mature,
				ReportName = NpsReportType.NpsResponses,
				StartOffset = 1,
				PageSize = 20
			};
			request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
			return request;
		}

		/// <summary>
		/// Gets the get NPS responses report response.
		/// </summary>
		/// <value>
		/// The get NPS responses report response.
		/// </value>
		private static LI.Model.BusinessModel.Reports.Nps.NpsReportResponse GetNpsResponsesReportResponse()
		{
			var npsReportResponse = new LI.Model.BusinessModel.Reports.Nps.NpsReportResponse();
			npsReportResponse.NpsResponseDetails.AddRange(NpsResponseDetails);
			return npsReportResponse;
		}

		/// <summary>
		/// Gets the NPS response details.
		/// </summary>
		/// <value>
		/// The NPS response details.
		/// </value>
		private static ICollection<LI.Model.BusinessModel.Reports.Nps.NpsResponsesReportData> NpsResponseDetails => new List<LI.Model.BusinessModel.Reports.Nps.NpsResponsesReportData>
		{
			new LI.Model.BusinessModel.Reports.Nps.NpsResponsesReportData
			{
				Id = 1,
				CampaignDate = "2022-10-15 15:58:00.930",
				UserName = "Test User",
				CompanyName = "Test company",
				UserId = 1,
				Score = 10,
				UsageType = NpsUsageType.First,
				Comment  = "Test Nps",
				Contact  = "Yes"
			},
			new LI.Model.BusinessModel.Reports.Nps.NpsResponsesReportData
			{
				Id = 2,
				CampaignDate = "2021-10-15 12:54:58.283",
				CompanyName = "Test company",
				UserName = "test User",
				UserId= 1,
				Score = 8,
				UsageType = NpsUsageType.Intermediate,
				Comment  = "Test Nps",
				Contact  = "Yes"
			},
			new LI.Model.BusinessModel.Reports.Nps.NpsResponsesReportData
			{
				Id = 2,
				CampaignDate = "2022-11-16 10:25:23.807",
				CompanyName = "Test company",
				UserName = "test User",
				UserId= 2,
				Score = 8,
				UsageType = NpsUsageType.Intermediate,
				Comment  = "Test Nps",
				Contact  = "Yes"
			}
		};

		/// <summary>
		/// NPSs the user meta data.
		/// </summary>
		/// <returns>
		/// Returns NPS user meta data
		/// </returns>
		private static LI.Model.BusinessModel.Reports.Nps.NpsUserMetadata NpsUserMetadata()
		{
			var response = new LI.Model.BusinessModel.Reports.Nps.NpsUserMetadata
			{
				TotalLogOnCount = "10",
				TotalAlertsCreated = "13",
				TotalDossiersCreated = "154",
				TotalDocumentClicks = "21",
				TotalSearches = "487",
				FirstLogOnDate = new DateTime(2019, 09, 18, 0, 0, 0, DateTimeKind.Unspecified)
			};
			response.PreviousNpsScores.AddRange(new List<LI.Model.BusinessModel.Reports.Nps.NpsReportChartData>
			{
				new LI.Model.BusinessModel.Reports.Nps.NpsReportChartData { Year ="2023" , Score = 10 },
				new LI.Model.BusinessModel.Reports.Nps.NpsReportChartData { Year ="2023" , Score = 0 },
				new LI.Model.BusinessModel.Reports.Nps.NpsReportChartData { Year ="2023" , Score = 3 },
				new LI.Model.BusinessModel.Reports.Nps.NpsReportChartData { Year ="2023" , Score = 0 }
			});
			return response;
		}

		/// <summary>
		/// Gets the report export schedule details.
		/// </summary>
		/// <value>
		/// The report export schedule details.
		/// </value>
		private static Web.Areas.Administrator.Models.Report.ReportExportScheduleData<NpsReportRequest> ReportExportScheduleDetails
		{
			get
			{
				var npsReportRequest = new NpsReportRequest
				{

					ReportPeriod = ReportPeriod.Week,
					ReportOption = SearchReportGroup.CurrentPeriod
				};
				npsReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
				var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<NpsReportRequest>
				{
					Email = "TestUser@gmail.comx",
					Name = "Schedule-1",
					ReportCode = NpsReportType.NpsScore,
					ScheduleType = "W",
					ReportExportScheduleFiltersData = npsReportRequest
				};
				return reportExportScheduleDetails;
			}
		}

		/// <summary>
		/// Gets the report export schedule details with invalid email.
		/// </summary>
		/// <value>
		/// The report export schedule details with invalid email.
		/// </value>
		private static Web.Areas.Administrator.Models.Report.ReportExportScheduleData<NpsReportRequest> ReportExportScheduleDetailsWithInvalidEmail
		{
			get
			{
				var npsReportRequest = new NpsReportRequest
				{
					ReportPeriod = ReportPeriod.Week,
					ReportOption = SearchReportGroup.CurrentPeriod
				};
				npsReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
				var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<NpsReportRequest>
				{
					Email = "TestUser@gmail.comx;Test @gmail.com",
					Name = "Schedule-1",
					ReportCode = NpsReportType.NpsScore,
					ScheduleType = "W",
					ReportExportScheduleFiltersData = npsReportRequest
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
		private static ICollection<ReportExportScheduleData<LI.Model.BusinessModel.Reports.Nps.NpsReportScheduleResponse>> ReportExportScheduleData
		{
			get
			{
				var npsReportRequest = new LI.Model.BusinessModel.Reports.Nps.NpsReportScheduleResponse
				{
					ReportPeriod = ReportPeriod.Week,
					ReportOption = SearchReportGroup.CurrentPeriod,
				};
				var reportExportScheduleData = new List<ReportExportScheduleData<LI.Model.BusinessModel.Reports.Nps.NpsReportScheduleResponse>>();
				var data = new ReportExportScheduleData<LI.Model.BusinessModel.Reports.Nps.NpsReportScheduleResponse>
				{
					Email = "TestUser@gmail.comx",
					Name = "Schedule-1",
					ReportCode = NpsReportType.NpsScore,
					ScheduleType = "W",
					ReportExportScheduleFiltersData = npsReportRequest
				};
				reportExportScheduleData.Add(data);
				return reportExportScheduleData;
			}
		}

		/// <summary>
		/// Gets the report export schedule details with invalid report code.
		/// </summary>
		/// <value>
		/// The report export schedule details with invalid report code.
		/// </value>
		private static Web.Areas.Administrator.Models.Report.ReportExportScheduleData<NpsReportRequest> ReportExportScheduleDetailsWithInvalidReportCode
		{
			get
			{
				var npsReportRequest = new NpsReportRequest
				{
					ReportPeriod = ReportPeriod.Week,
					ReportOption = SearchReportGroup.CurrentPeriod
				};
				npsReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
				var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<NpsReportRequest>
				{
					Email = "TestUser@gmail.comx;Test @gmail.com",
					Name = "Schedule-1",
					ReportCode = NpsReportType.NpsUsageType,
					ScheduleType = "W",
					ReportExportScheduleFiltersData = npsReportRequest
				};
				return reportExportScheduleDetails;
			}
		}

		#endregion
	}
}