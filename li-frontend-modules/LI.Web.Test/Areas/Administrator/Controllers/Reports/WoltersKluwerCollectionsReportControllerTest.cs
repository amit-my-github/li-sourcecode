using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;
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
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{
	/// <summary>
	/// Wolters kluwer collections report controller test class
	/// </summary>
	/// <seealso cref="TestBase" />
	[TestClass]
	public class WoltersKluwerCollectionsReportControllerTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The target
		/// </summary>
		private WoltersKluwerCollectionsReportController _target;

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
			_target = new WoltersKluwerCollectionsReportController
			{
				DefaultCriteriaProviderService = MockDefaultCriteriaProviderServiceProxy,
				WoltersKluwerCollectionsReportsService = MockWoltersKluwerCollectionsReportServiceProxy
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
			SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
			var request = new WoltersKluwerCollectionsReportFilterRequest
			{
				CompanyId = SessionManager.CompanyId ?? 0,
				IsLIAdministrator = false,
				IsFromSalesReportPage = false,
			};
			MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetWoltersKluwerCollectionsReportFilters(request)).IgnoreArguments().Return(GetWoltersKluwerCollectionsReportFilter());

			//Act
			var actual = _target.Index(true) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var response = actual.Model as WoltersKluwerCollectionsReportViewModel;
			Assert.IsNotNull(response);
		}

		/// <summary>
		/// Scenario: Test Index action for LI admin
		/// Expectation: Result should not be null
		/// </summary>
		[TestMethod]
		public void IndexForLIAdminTest()
		{
			//Arrange
			SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
			var request = new WoltersKluwerCollectionsReportFilterRequest
			{
				CompanyId = SessionManager.CompanyId ?? 0,
				IsLIAdministrator = true,
				IsFromSalesReportPage = false
			};
			MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetWoltersKluwerCollectionsReportFilters(request)).IgnoreArguments().Return(GetWoltersKluwerCollectionsReportFilterForLiAdmin());

			//Act
			var actual = _target.Index(true) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var response = actual.Model as WoltersKluwerCollectionsReportViewModel;
			Assert.IsNotNull(response);
		}

		/// <summary>
		/// Scenario: Test GetWoltersKluwerCollectionsDetails action method with null request.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetWoltersKluwerCollectionsReportDetailsNullTest()
		{
			//Arrange
			const string expectedMessage = "No record found. Please select other combination to see the report";

			//Act
			var actual = _target.GetWoltersKluwerCollectionsDetails(null);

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
		/// Scenario: Test GetWoltersKluwerCollectionsDetails action method to get collections details.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetWoltersKluwerCollectionsDetailsForTest()
		{
			//Arrange
			SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
			SessionManager.CompanyId = TestUserData.CompanyId;
			MockWoltersKluwerCollectionsReportServiceProxy.Expect(x => x.GetWoltersKluwerCollectionsDetails(null)).IgnoreArguments().Return(GetWoltersKluwerCollectionsReportData());

			//Act
			var actual = _target.GetWoltersKluwerCollectionsDetails(WoltersKluwerCollectionsReportRequest);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			var response = actual.Data as JsonResponse;
			Assert.IsNotNull(response);
			Assert.IsTrue(response.Success);
			Assert.IsNotNull(response.Data);
			var actualReportData = response.Data as Web.Areas.Administrator.Models.Report.WoltersKluwerCollectionsReportResponse;
			Assert.IsNotNull(actualReportData);
			Assert.AreEqual(1, actualReportData.TotalRows);
			Assert.AreEqual(1, actualReportData.WoltersKluwerCollectionsReportDetails.Count);
		}

		/// <summary>
		/// Scenario: Test GetWoltersKluwerCollectionsDetails action method to get collections details for LI admin.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetWoltersKluwerCollectionsDetailsForLIAdminTest()
		{
			//Arrange
			SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
			MockWoltersKluwerCollectionsReportServiceProxy.Expect(x => x.GetWoltersKluwerCollectionsDetails(null)).IgnoreArguments().Return(GetWoltersKluwerCollectionsReportData());

			//Act
			var actual = _target.GetWoltersKluwerCollectionsDetails(WoltersKluwerCollectionsReportRequest);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			var response = actual.Data as JsonResponse;
			Assert.IsNotNull(response);
			Assert.IsTrue(response.Success);
			Assert.IsNotNull(response.Data);
			var actualReportData = response.Data as Web.Areas.Administrator.Models.Report.WoltersKluwerCollectionsReportResponse;
			Assert.IsNotNull(actualReportData);
			Assert.AreEqual(1, actualReportData.TotalRows);
			Assert.AreEqual(1, actualReportData.WoltersKluwerCollectionsReportDetails.Count);
		}

		/// <summary>
		/// Scenario: Test GetWoltersKluwerCollectionsDetails action method to get collections details for sales admin.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetWoltersKluwerCollectionsDetailsForSalesAdminTest()
		{
			//Arrange
			SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });
			MockWoltersKluwerCollectionsReportServiceProxy.Expect(x => x.GetWoltersKluwerCollectionsDetails(null)).IgnoreArguments().Return(GetWoltersKluwerCollectionsReportData());

			//Act
			var actual = _target.GetWoltersKluwerCollectionsDetails(WoltersKluwerCollectionsReportRequestForSalesAdmin);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			var response = actual.Data as JsonResponse;
			Assert.IsNotNull(response);
			Assert.IsTrue(response.Success);
			Assert.IsNotNull(response.Data);
			var actualReportData = response.Data as Web.Areas.Administrator.Models.Report.WoltersKluwerCollectionsReportResponse;
			Assert.IsNotNull(actualReportData);
			Assert.AreEqual(1, actualReportData.TotalRows);
			Assert.AreEqual(1, actualReportData.WoltersKluwerCollectionsReportDetails.Count);
		}

		/// <summary>
		/// Scenario: Test GetWoltersKluwerCollectionsDetails action method to get collections details for invalid hash code.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void GetWoltersKluwerCollectionsDetailsForInvalidHashCodeTest()
		{
			//Arrange
			var request = new Web.Areas.Administrator.Models.Report.WoltersKluwerCollectionsReportRequest
			{
				SourceType = SourceType.Blog,
				PageNumber = 1,
				SubSiteId = 1,
				IsFromSalesReportPage = false,
				CompanyId = 832,
				SalesReportPageHashCode = DataValidator.GetHash(true.ToString())
			};
			SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });

			//Act
			var actual = _target.GetWoltersKluwerCollectionsDetails(request);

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
			MockWoltersKluwerCollectionsReportServiceProxy.Expect(x => x.Export(null)).IgnoreArguments();

			//Act
			var actual = _target.Export(WoltersKluwerCollectionsReportRequest);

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
		public void ExportForCompanyAdminTest()
		{
			//Arrange
			SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
			SessionManager.CompanyId = TestUserData.CompanyId;
			MockWoltersKluwerCollectionsReportServiceProxy.Expect(x => x.Export(null)).IgnoreArguments();

			//Act
			var actual = _target.Export(WoltersKluwerCollectionsReportRequest);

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
			var request = new Web.Areas.Administrator.Models.Report.WoltersKluwerCollectionsReportRequest
			{
				SourceType = SourceType.Blog,
				PageNumber = 1,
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
		/// Scenario: Test method to save export report schedule for company administrator.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void SaveReportExportScheduleForCompanyAdministratorTest()
		{
			// Arrange
			SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
			MockWoltersKluwerCollectionsReportServiceProxy.Expect(x => x.SaveExportSchedule(null)).IgnoreArguments().Return(1);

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
			var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<Web.Areas.Administrator.Models.Report.WoltersKluwerCollectionsReportRequest>
			{
				Email = "TestUser@gmail.comx",
				Name = "Schedule-1",
				ReportCode = ReportType.WoltersKluwerCollections,
				ScheduleType = "W",
				ReportExportScheduleFiltersData = new Web.Areas.Administrator.Models.Report.WoltersKluwerCollectionsReportRequest
				{
					SubSiteId = 1,
					LawArea = "Algemeen",
					SourceType = SourceType.Blog,
					PublicationTitleId = 1,
					IsCompanyAdministrator = false,
					CompanyId = 1,
					IsFromSalesReportPage = true
				}
			};
			reportExportScheduleDetails.ReportExportScheduleFiltersData.SalesReportPageHashCode = DataValidator.GetHash(reportExportScheduleDetails.ReportExportScheduleFiltersData.IsFromSalesReportPage.ToString());
			SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator, UserRole.SalesAdministrator });
			SessionManager.CompanyId = TestUserData.CompanyId;
			MockWoltersKluwerCollectionsReportServiceProxy.Expect(x => x.SaveExportSchedule(null)).IgnoreArguments().Return(1);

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
		/// Scenario: Test method to save export report schedule for invalid hash code.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void SaveReportExportScheduleForInvalidHashCodeTest()
		{
			//Arrange
			var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<Web.Areas.Administrator.Models.Report.WoltersKluwerCollectionsReportRequest>
			{
				Email = "TestUser@gmail.comx",
				Name = "Schedule-1",
				ReportCode = ReportType.WoltersKluwerCollections,
				ScheduleType = "W",
				ReportExportScheduleFiltersData = new Web.Areas.Administrator.Models.Report.WoltersKluwerCollectionsReportRequest
				{
					SourceType = SourceType.Blog,
					PageNumber = 1,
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
			MockWoltersKluwerCollectionsReportServiceProxy.Expect(x => x.GetExportSchedules(1, null, UserRole.LegalIntelligenceAdministrator)).IgnoreArguments().Return(ReportExportScheduleData);

			//Act
			var actual = _target.GetExportSchedules(false, DataValidator.GetHash(false.ToString()));

			//Assert
			Assert.IsNotNull(actual);
			var data = actual.Data as JsonResponse;
			Assert.IsNotNull(data.Data);
			var response = data.Data as ICollection<ReportExportScheduleData<WoltersKluwerCollectionsReportData>>;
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
			MockWoltersKluwerCollectionsReportServiceProxy.Expect(x => x.GetExportSchedules(1, null, UserRole.LegalIntelligenceAdministrator)).IgnoreArguments();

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

		#endregion

		#region Test Data

		/// <summary>
		/// Gets the wolters kluwer collections report filter.
		/// </summary>
		/// <returns>
		/// Returns Wolters kluwer collections report filter data
		/// </returns>
		private static WoltersKluwerCollectionsReportFilterData GetWoltersKluwerCollectionsReportFilter()
		{
			var woltersKluwerCollectionsReportFilterData = new WoltersKluwerCollectionsReportFilterData();
			woltersKluwerCollectionsReportFilterData.SubSiteInformation.AddRange(SubSiteInformation);
			woltersKluwerCollectionsReportFilterData.LawAreas.Add("Staats- en Bestuursrecht");
			woltersKluwerCollectionsReportFilterData.SourceTypes.AddRange(SourceTypes);
			woltersKluwerCollectionsReportFilterData.Collections.AddRange(Collections);
			return woltersKluwerCollectionsReportFilterData;
		}

		/// <summary>
		/// Gets the wolters kluwer collections report filter for li admin.
		/// </summary>
		/// <returns>
		/// Returns Wolters kluwer collections report filter data
		/// </returns>
		private static WoltersKluwerCollectionsReportFilterData GetWoltersKluwerCollectionsReportFilterForLiAdmin()
		{
			var woltersKluwerCollectionsReportFilterData = new WoltersKluwerCollectionsReportFilterData();
			woltersKluwerCollectionsReportFilterData.SubSiteInformation.AddRange(SubSiteInformation);
			woltersKluwerCollectionsReportFilterData.LawAreas.Add("Staats- en Bestuursrecht");
			woltersKluwerCollectionsReportFilterData.SourceTypes.AddRange(SourceTypes);
			woltersKluwerCollectionsReportFilterData.Collections.AddRange(Collections);
			woltersKluwerCollectionsReportFilterData.Companies.AddRange(Companies);
			return woltersKluwerCollectionsReportFilterData;
		}

		/// <summary>
		/// Gets the wolters kluwer collections report request.
		/// </summary>
		/// <value>
		/// The wolters kluwer collections report request.
		/// </value>
		private static Web.Areas.Administrator.Models.Report.WoltersKluwerCollectionsReportRequest WoltersKluwerCollectionsReportRequest => new Web.Areas.Administrator.Models.Report.WoltersKluwerCollectionsReportRequest
		{
			SourceType = SourceType.Blog,
			PageNumber = 1,
			SubSiteId = 1,
			IsFromSalesReportPage = false,
			CompanyId = 832,
			SalesReportPageHashCode = DataValidator.GetHash(false.ToString())
		};

		/// <summary>
		/// Gets the wolters kluwer collections report request for sales admin.
		/// </summary>
		/// <value>
		/// The wolters kluwer collections report request for sales admin.
		/// </value>
		private static Web.Areas.Administrator.Models.Report.WoltersKluwerCollectionsReportRequest WoltersKluwerCollectionsReportRequestForSalesAdmin => new Web.Areas.Administrator.Models.Report.WoltersKluwerCollectionsReportRequest
		{
			SourceType = SourceType.Blog,
			PageNumber = 1,
			SubSiteId = 1,
			IsFromSalesReportPage = false,
			CompanyId = 832,
			SalesReportPageHashCode = DataValidator.GetHash(false.ToString())
		};

		/// <summary>
		/// Gets the wolters kluwer collections report data.
		/// </summary>
		/// <returns>
		/// Returns Wolters kluwer collections report response
		/// </returns>
		private static WoltersKluwerCollectionsReportResponse GetWoltersKluwerCollectionsReportData()
		{
			var woltersKluwerCollectionsReportResponse = new WoltersKluwerCollectionsReportResponse
			{
				TotalRows = 1
			};
			var reportData = new WoltersKluwerCollectionsReportData
			{
				SourceType = "BLOG",
				LawArea = "Arbeids/Sociaal Recht",
				Publication = "KLuwer - Collectie Notariaat Vastgoedrecht Compleet"
			};
			woltersKluwerCollectionsReportResponse.WoltersKluwerCollectionsReportData.Add(reportData);
			return woltersKluwerCollectionsReportResponse;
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
		/// Gets the collections.
		/// </summary>
		/// <value>
		/// The collections.
		/// </value>
		private static ICollection<PublicationTitlesData> Collections => new List<PublicationTitlesData> {
			new PublicationTitlesData { PublicationName = "NJ", PublicationId = 1924 },
			new PublicationTitlesData { PublicationName = "All WKNL", PublicationId = 1325 },
			new PublicationTitlesData { PublicationName = "Collectie Arbeidsrecht Basis", PublicationId = 1985 },
			new PublicationTitlesData { PublicationName = "Tekst & Commentaar deelgebied Burgerlijk Recht (serie) ", PublicationId = 1569 },
			new PublicationTitlesData { PublicationName = "KLuwer - Collectie Notariaat Vastgoedrecht Compleet", PublicationId = 1659 },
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
			new CompanyData{CompanyId = 2, CompanyName = "K Company", CompanyType = CompanyType.Regular},
			new CompanyData{CompanyId = 3, CompanyName = "Internal Company", CompanyType = CompanyType.Pilot}
		};

		/// <summary>
		/// Gets the report export schedule details.
		/// </summary>
		/// <value>
		/// The report export schedule details.
		/// </value>
		private static Web.Areas.Administrator.Models.Report.ReportExportScheduleData<Web.Areas.Administrator.Models.Report.WoltersKluwerCollectionsReportRequest> ReportExportScheduleDetails
		{
			get
			{
				var woltersKluwerCollectionsReportRequest = new Web.Areas.Administrator.Models.Report.WoltersKluwerCollectionsReportRequest
				{
					SubSiteId = 1,
					LawArea = "Algemeen",
					SourceType = SourceType.Blog,
					PublicationTitleId = 1,
					CompanyId = 1,
					IsCompanyAdministrator = true,
					IsFromSalesReportPage = true
				};
				woltersKluwerCollectionsReportRequest.SalesReportPageHashCode = DataValidator.GetHash(woltersKluwerCollectionsReportRequest.IsFromSalesReportPage.ToString());
				var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<Web.Areas.Administrator.Models.Report.WoltersKluwerCollectionsReportRequest>
				{
					Email = "TestUser@gmail.comx",
					Name = "Schedule-1",
					ReportCode = "wolters-kluwer-collections-report",
					ScheduleType = "W",
					ReportExportScheduleFiltersData = woltersKluwerCollectionsReportRequest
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
		private static ICollection<ReportExportScheduleData<WoltersKluwerCollectionsReportData>> ReportExportScheduleData
		{
			get
			{
				var woltersKluwerCollectionsReportData = new WoltersKluwerCollectionsReportData
				{
					LawArea = "Algemeen",
					SourceType = SourceType.Blog,
					Publication = "AB",
					CollectionName = "Collection"
				};
				return new List<ReportExportScheduleData<WoltersKluwerCollectionsReportData>>
				{
				 new ReportExportScheduleData <WoltersKluwerCollectionsReportData>
				{
					Email = "TestUser@gmail.comx",
					Name = "Schedule-1",
					ReportCode = ReportType.WoltersKluwerCollections,
					ScheduleType = "W",
					ReportExportScheduleFiltersData = woltersKluwerCollectionsReportData
				 }
				};
			}
		}

		#endregion
	}
}
