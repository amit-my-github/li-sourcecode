using LI.BusinessLayer.Company;
using LI.BusinessLayer.Report.Nps;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Repository.Nps;
using LI.Model.BusinessModel.Reports.Nps;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Report.Nps
{
	/// <summary>
	/// NPS report data provider test class
	/// </summary>
	[TestClass]
	public class NpsReportDataProviderTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The target
		/// </summary>
		private INpsReportDataProvider _target;

		/// <summary>
		/// The mock NPS feedback campaign unit of work
		/// </summary>
		private Mock<INpsFeedbackCampaignUnitOfWork> _mockNpsFeedbackCampaignUnitOfWork;

		/// <summary>
		/// The mock company repository
		/// </summary>
		private Mock<ICompanyListProvider> _mockCompanyListProvider;

		/// <summary>
		/// The mock solr searcher
		/// </summary>
		private Mock<ISolrSearcher> _mockSolrSearcher;

		#endregion

		#region Properties

		/// <summary>
		/// Gets or sets the test context.
		/// </summary>
		/// <value>
		/// The test context.
		/// </value>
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
			_mockNpsFeedbackCampaignUnitOfWork = new Mock<INpsFeedbackCampaignUnitOfWork>();
			_mockCompanyListProvider = new Mock<ICompanyListProvider>();
			_mockSolrSearcher = new Mock<ISolrSearcher>();
			_target = new NpsReportDataProvider("LI", _mockNpsFeedbackCampaignUnitOfWork.Object, _mockCompanyListProvider.Object, _mockSolrSearcher.Object)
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
		/// Scenario: Test method for GetNpsMonthlyReportData where request is null
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetNpsMonthlyReportDataNullRequestTest()
		{
			//Act
			var actual = _target.GetNpsMonthlyReportData(null);

			//Assert
			Assert.IsNotNull(actual);
			_mockCompanyListProvider.Verify(x => x.GetCompanyIdsByCustomerSegmentIds(It.IsAny<ICollection<long>>()), Times.Never);
			_mockCompanyListProvider.Verify(x => x.GetCompanyIdsByCustomerSegmentUnitIds(It.IsAny<ICollection<long>>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Test method for GetNpsMonthlyReportData for current year
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetNpsMonthlyReportDataForCurrentYearTest()
		{
			//Arrange
			var request = new NpsReportRequest { ReportYear = DateTime.Now.Year };
			_mockNpsFeedbackCampaignUnitOfWork.Setup(x => x.NpsFeedbackCampaignStatisticRepository.GetNetPromoterScoreMonthlyData(It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<string>())).Returns(NetPromoterScoreStaticsMonthlyDataResponseDataForCurrentYear);
			_mockNpsFeedbackCampaignUnitOfWork.Setup(x => x.NpsFeedbackCampaignRepository.GetNetPromoterScoreMonthlyData(It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<string>())).Returns(NetPromoterScoreMonthlyDataResponseDataForCurrentYear);

			//Act
			var actual = _target.GetNpsMonthlyReportData(request);

			//Assert
			Assert.IsNotNull(actual);
			_mockCompanyListProvider.Verify(x => x.GetCompanyIdsByCustomerSegmentIds(It.IsAny<ICollection<long>>()), Times.Never);
			_mockCompanyListProvider.Verify(x => x.GetCompanyIdsByCustomerSegmentUnitIds(It.IsAny<ICollection<long>>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Test method for GetNpsMonthlyReportData for previous year
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetNpsMonthlyReportDataForPreviousYearTest()
		{
			//Arrange
			var request = new NpsReportRequest { ReportYear = 2022 };
			request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
			_mockNpsFeedbackCampaignUnitOfWork.Setup(x => x.NpsFeedbackCampaignStatisticRepository.GetNetPromoterScoreMonthlyData(It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<string>())).Returns(NetPromoterScoreStaticsMonthlyDataResponseDataForPreviousYear);
			_mockNpsFeedbackCampaignUnitOfWork.Setup(x => x.NpsFeedbackCampaignRepository.GetNetPromoterScoreMonthlyData(It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<string>())).Returns(NetPromoterScoreMonthlyDataResponseDataForPreviousYear);

			//Act
			var actual = _target.GetNpsMonthlyReportData(request);

			//Assert
			Assert.IsNotNull(actual);
			_mockCompanyListProvider.Verify(x => x.GetCompanyIdsByCustomerSegmentIds(It.IsAny<ICollection<long>>()), Times.Never);
			_mockCompanyListProvider.Verify(x => x.GetCompanyIdsByCustomerSegmentUnitIds(It.IsAny<ICollection<long>>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Test method for GetNpsMonthlyReportData with customer segment
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetNpsMonthlyReportDataWithCustomerSegmentTest()
		{
			//Arrange
			var request = new NpsReportRequest { ReportYear = 2023 };
			request.CustomerSegmentIds.AddRange(new List<long> { 1, 2, 3 });
			_mockCompanyListProvider.Setup(x => x.GetCompanyIdsByCustomerSegmentIds(It.IsAny<ICollection<long>>())).Returns(new List<int> { 31, 22, 37 });
			_mockNpsFeedbackCampaignUnitOfWork.Setup(x => x.NpsFeedbackCampaignStatisticRepository.GetNetPromoterScoreMonthlyData(It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<string>())).Returns(NetPromoterScoreStaticsMonthlyDataResponseDataForCurrentYear);
			_mockNpsFeedbackCampaignUnitOfWork.Setup(x => x.NpsFeedbackCampaignRepository.GetNetPromoterScoreMonthlyData(It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<string>())).Returns(NetPromoterScoreMonthlyDataResponseDataForCurrentYear);

			//Act
			var actual = _target.GetNpsMonthlyReportData(request);

			//Assert
			Assert.IsNotNull(actual);
			_mockCompanyListProvider.Verify(x => x.GetCompanyIdsByCustomerSegmentIds(It.IsAny<ICollection<long>>()), Times.Once);
			_mockCompanyListProvider.Verify(x => x.GetCompanyIdsByCustomerSegmentUnitIds(It.IsAny<ICollection<long>>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Test method for GetNpsMonthlyReportData with customer segment unit
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetNpsMonthlyReportDataWithCustomerSegmentUnitTest()
		{
			//Arrange
			var request = new NpsReportRequest { ReportYear = 2023 };
			request.CustomerSegmentUnitIds.AddRange(new List<long> { 1, 2, 3 });
			_mockCompanyListProvider.Setup(x => x.GetCompanyIdsByCustomerSegmentUnitIds(It.IsAny<ICollection<long>>())).Returns(new List<int> { 11, 352, 756 });
			_mockNpsFeedbackCampaignUnitOfWork.Setup(x => x.NpsFeedbackCampaignStatisticRepository.GetNetPromoterScoreMonthlyData(It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<string>())).Returns(NetPromoterScoreStaticsMonthlyDataResponseDataForCurrentYear);
			_mockNpsFeedbackCampaignUnitOfWork.Setup(x => x.NpsFeedbackCampaignRepository.GetNetPromoterScoreMonthlyData(It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<string>())).Returns(NetPromoterScoreMonthlyDataResponseDataForCurrentYear);

			//Act
			var actual = _target.GetNpsMonthlyReportData(request);

			//Assert
			Assert.IsNotNull(actual);
			_mockCompanyListProvider.Verify(x => x.GetCompanyIdsByCustomerSegmentIds(It.IsAny<ICollection<long>>()), Times.Never);
			_mockCompanyListProvider.Verify(x => x.GetCompanyIdsByCustomerSegmentUnitIds(It.IsAny<ICollection<long>>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method for GetNpsMonthlyReportData with customer segment when no company found test
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetNpsMonthlyReportDataWithCustomerSegmentNoCompanyFoundTest()
		{
			//Arrange
			var request = new NpsReportRequest { ReportYear = 2023 };
			request.CustomerSegmentIds.AddRange(new List<long> { 1, 2, 3 });
			_mockCompanyListProvider.Setup(x => x.GetCompanyIdsByCustomerSegmentIds(It.IsAny<ICollection<long>>())).Returns(new List<int>());

			//Act
			var actual = _target.GetNpsMonthlyReportData(request);

			//Assert
			Assert.IsNotNull(actual);
			_mockCompanyListProvider.Verify(x => x.GetCompanyIdsByCustomerSegmentIds(It.IsAny<ICollection<long>>()), Times.Once);
			_mockCompanyListProvider.Verify(x => x.GetCompanyIdsByCustomerSegmentUnitIds(It.IsAny<ICollection<long>>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Test method for GetNpsResponseUserDetails with user id.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[TestMethod]
		public void GetNpsResponseUserDetailsTest()
		{
			//Arrange
			var userTotalLogOnCount = new SolrResult { NumberFound = 10 };
			var firstLogOnDate = new DateTime(2019, 09, 18);
			var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
			_mockNpsFeedbackCampaignUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
			_mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(EventLogCountResult).Returns(userTotalLogOnCount);
			_mockNpsFeedbackCampaignUnitOfWork.Setup(x => x.AppUserRepository.GetUserName(It.IsAny<int>())).Returns("Test User");
			_mockNpsFeedbackCampaignUnitOfWork.Setup(x => x.AppUserRepository.GetUserFirstLogOnDate(It.IsAny<int>())).Returns(firstLogOnDate);
			_mockNpsFeedbackCampaignUnitOfWork.Setup(x => x.NpsFeedbackCampaignRepository.GetNpsFeedbackCampaignByUserId(It.IsAny<int>())).Returns(GetNpsFeedbackCampaign);
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

			//Act
			var actual = _target.GetNpsResponseUserDetails(1);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual("10", actual.TotalLogOnCount);
			Assert.AreEqual("13", actual.TotalAlertsCreated);
			Assert.AreEqual("154", actual.TotalDossiersCreated);
			Assert.AreEqual("21", actual.TotalDocumentClicks);
			Assert.AreEqual("487", actual.TotalSearches);
			Assert.AreEqual(firstLogOnDate, actual.FirstLogOnDate);
			Assert.AreEqual("Test User", actual.UserName);
			Assert.IsTrue(actual.PreviousNpsScores.HasItem());
			Assert.AreEqual(GetNpsFeedbackCampaign.Count, actual.PreviousNpsScores.Count);
			MockApplicationConfigurationManager.Verify();
		}

		/// <summary>
		/// Scenario: Test method for NPS responses report data test.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetNpsResponsesReportDataTest()
		{
			//Arrange
			_mockNpsFeedbackCampaignUnitOfWork.Setup(x => x.NpsFeedbackCampaignRepository.GetNpsResponsesReportData(It.IsAny<NpsFeedbackCampaignReportRequest>(), It.IsAny<int>(), It.IsAny<string>())).Returns(NpsFeedbackCampaignDetails);
			_mockNpsFeedbackCampaignUnitOfWork.Setup(x => x.NpsFeedbackCampaignDriversRepository.GetFeedbackCampaignDriversByNpsFeedbackCampaignIds(It.IsAny<ICollection<long>>())).Returns(NpsFeedbackCampaignDriver);

			//Act
			var actual = _target.GetNpsResponsesReportData(NpsReportRequestForNpsResponsesReport);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.NpsResponseDetails.HasItem());
			Assert.AreEqual(4, actual.NpsResponseDetails.Count);
			Assert.AreEqual("It is good", actual.NpsResponseDetails.ElementAt(0).Comment);
			Assert.AreEqual("5-1-2023 00:00", actual.NpsResponseDetails.ElementAt(0).CampaignDate);
			Assert.AreEqual(9, actual.NpsResponseDetails.ElementAt(0).Score);
			Assert.AreEqual("Yes", actual.NpsResponseDetails.ElementAt(0).Contact);
			Assert.AreEqual("Test User", actual.NpsResponseDetails.ElementAt(0).UserName);
			Assert.AreEqual("First", actual.NpsResponseDetails.ElementAt(0).UsageType);
			Assert.AreEqual("This is test", actual.NpsResponseDetails.ElementAt(0).Remarks);
		}

		/// <summary>
		/// Scenario: Test method for NPS responses report data for intermediate usage test.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetNpsResponsesReportDataForIntermediateUsageTypeTest()
		{
			//Arrange
			var request = NpsReportRequestForNpsResponsesReport;
			request.UsageType = NpsUsageType.Intermediate;
			_mockNpsFeedbackCampaignUnitOfWork.Setup(x => x.NpsFeedbackCampaignRepository.GetNpsResponsesReportData(It.IsAny<NpsFeedbackCampaignReportRequest>(), It.IsAny<int>(), It.IsAny<string>())).Returns(NpsFeedbackCampaignDetailsWithIntermediateUsageType);
			_mockNpsFeedbackCampaignUnitOfWork.Setup(x => x.NpsFeedbackCampaignDriversRepository.GetFeedbackCampaignDriversByNpsFeedbackCampaignIds(It.IsAny<ICollection<long>>())).Returns(NpsIntermediateUsageTypeDrivers);

			//Act
			var actual = _target.GetNpsResponsesReportData(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.NpsResponseDetails.HasItem());
			Assert.AreEqual(4, actual.NpsResponseDetails.Count);
			Assert.AreEqual("It is good", actual.NpsResponseDetails.ElementAt(0).Comment);
			Assert.AreEqual("5-1-2023 00:00", actual.NpsResponseDetails.ElementAt(0).CampaignDate);
			Assert.AreEqual(9, actual.NpsResponseDetails.ElementAt(0).Score);
			Assert.AreEqual("Yes", actual.NpsResponseDetails.ElementAt(0).Contact);
			Assert.AreEqual("Test User", actual.NpsResponseDetails.ElementAt(0).UserName);
			Assert.AreEqual("Intermediate", actual.NpsResponseDetails.ElementAt(0).UsageType);
			Assert.AreEqual("This is test", actual.NpsResponseDetails.ElementAt(0).Remarks);
		}

		/// <summary>
		/// Scenario: Test method for NPS responses report data for all usage type and user type test
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetNpsResponsesReportDataForAllUsageTypeAndUserTypeTest()
		{
			//Arrange
			var request = NpsReportRequestForNpsResponsesReport;
			request.UsageType = NpsUsageType.All;
			request.UserType = NpsUserType.All;
			_mockNpsFeedbackCampaignUnitOfWork.Setup(x => x.NpsFeedbackCampaignRepository.GetNpsResponsesReportData(It.IsAny<NpsFeedbackCampaignReportRequest>(), It.IsAny<int>(), It.IsAny<string>())).Returns(NpsFeedbackCampaignDetailsWithAllUsageTypeAndUserType);
			_mockNpsFeedbackCampaignUnitOfWork.Setup(x => x.NpsFeedbackCampaignDriversRepository.GetFeedbackCampaignDriversByNpsFeedbackCampaignIds(It.IsAny<ICollection<long>>())).Returns(NpsFeedbackCampaignDriver);

			//Act
			var actual = _target.GetNpsResponsesReportData(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.NpsResponseDetails.HasItem());
			Assert.AreEqual(4, actual.NpsResponseDetails.Count);
			Assert.AreEqual("It is good", actual.NpsResponseDetails.ElementAt(0).Comment);
			Assert.AreEqual("5-1-2023 00:00", actual.NpsResponseDetails.ElementAt(0).CampaignDate);
			Assert.AreEqual(9, actual.NpsResponseDetails.ElementAt(0).Score);
			Assert.AreEqual("Yes", actual.NpsResponseDetails.ElementAt(0).Contact);
			Assert.AreEqual("Test User", actual.NpsResponseDetails.ElementAt(0).UserName);
			Assert.AreEqual("Intermediate", actual.NpsResponseDetails.ElementAt(0).UsageType);
			Assert.AreEqual("Promoter", actual.NpsResponseDetails.ElementAt(0).UserType);
			Assert.AreEqual("This is test", actual.NpsResponseDetails.ElementAt(0).Remarks);
		}

		/// <summary>
		/// Scenario: Test "GetNpsResponsesReportData" method for null Request.
		/// Expectation: GetNpsResponsesReportData method never call.
		/// </summary>
		[TestMethod]
		public void GetNpsResponsesReportDataNullRequestTest()
		{
			//Act
			var actual = _target.GetNpsResponsesReportData(null);

			//Assert
			Assert.IsNull(actual);
			_mockNpsFeedbackCampaignUnitOfWork.Verify(x => x.NpsFeedbackCampaignRepository.GetNpsResponsesReportData(It.IsAny<NpsFeedbackCampaignReportRequest>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
			_mockNpsFeedbackCampaignUnitOfWork.Verify(x => x.NpsFeedbackCampaignDriversRepository.GetFeedbackCampaignDriversByNpsFeedbackCampaignIds(It.IsAny<ICollection<long>>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Test method for NPS responses report data when no company is selected.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetNpsResponsesReportDataWhenNoCompanyFoundTest()
		{
			//Arrange
			var request = new NpsReportRequest { UsageType = NpsUsageType.All };
			request.CustomerSegmentIds.AddRange(new List<long> { 1, 2, 3 });
			_mockCompanyListProvider.Setup(x => x.GetCompanyIdsByCustomerSegmentIds(It.IsAny<ICollection<long>>())).Returns(new List<int>());

			//Act
			var actual = _target.GetNpsResponsesReportData(request);

			//Assert
			Assert.IsNull(actual);
			_mockCompanyListProvider.Verify(x => x.GetCompanyIdsByCustomerSegmentIds(It.IsAny<ICollection<long>>()), Times.Once);
			_mockCompanyListProvider.Verify(x => x.GetCompanyIdsByCustomerSegmentUnitIds(It.IsAny<ICollection<long>>()), Times.Never);
		}

		#endregion

		#region Test Data

		/// <summary>
		/// Gets the net promoter score statics monthly data response data for current year.
		/// </summary>
		/// <value>
		/// The net promoter score statics monthly data response data for current year.
		/// </value>
		private static DataSet NetPromoterScoreStaticsMonthlyDataResponseDataForCurrentYear
		{
			get
			{
				var netPromoterScoreMonthlyDataResponse = new DataSet { Locale = CultureInfo.InvariantCulture };
				var dataTable = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
				dataTable.Clear();
				dataTable.Columns.Add("CampaignMonth", typeof(int));
				dataTable.Columns.Add("Impressions", typeof(int));
				dataTable.Columns.Add("Responses", typeof(int));
				dataTable.Columns.Add("Promoters", typeof(int));
				dataTable.Columns.Add("Passives", typeof(int));
				dataTable.Columns.Add("Detractors", typeof(int));
				var dataRow1 = dataTable.NewRow();
				dataRow1["CampaignMonth"] = 1;
				dataRow1["Impressions"] = 294;
				dataRow1["Responses"] = 29;
				dataRow1["Promoters"] = 8;
				dataRow1["Passives"] = 15;
				dataRow1["Detractors"] = 6;
				dataTable.Rows.Add(dataRow1);
				var dataRow2 = dataTable.NewRow();
				dataRow2["CampaignMonth"] = 2;
				dataRow2["Impressions"] = 29;
				dataRow2["Responses"] = 2;
				dataRow2["Promoters"] = 1;
				dataRow2["Passives"] = 2;
				dataRow2["Detractors"] = 0;
				dataTable.Rows.Add(dataRow2);
				netPromoterScoreMonthlyDataResponse.Tables.Add(dataTable);
				return netPromoterScoreMonthlyDataResponse;
			}
		}

		/// <summary>
		/// Gets the net promoter score statics monthly data response data for previous year.
		/// </summary>
		/// <value>
		/// The net promoter score statics monthly data response data for previous year.
		/// </value>
		private static DataSet NetPromoterScoreStaticsMonthlyDataResponseDataForPreviousYear
		{
			get
			{
				var netPromoterScoreMonthlyDataResponse = new DataSet { Locale = CultureInfo.InvariantCulture };
				var dataTable = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
				dataTable.Clear();
				dataTable.Columns.Add("CampaignMonth", typeof(int));
				dataTable.Columns.Add("Impressions", typeof(int));
				dataTable.Columns.Add("Responses", typeof(int));
				dataTable.Columns.Add("Promoters", typeof(int));
				dataTable.Columns.Add("Passives", typeof(int));
				dataTable.Columns.Add("Detractors", typeof(int));
				var dataRow = dataTable.NewRow();
				dataRow["CampaignMonth"] = 2;
				dataRow["Impressions"] = 294;
				dataRow["Responses"] = 29;
				dataRow["Promoters"] = 8;
				dataRow["Passives"] = 15;
				dataRow["Detractors"] = 6;
				dataTable.Rows.Add(dataRow);
				netPromoterScoreMonthlyDataResponse.Tables.Add(dataTable);
				return netPromoterScoreMonthlyDataResponse;
			}
		}

		/// <summary>
		/// Gets the net promoter score monthly data response data for current year.
		/// </summary>
		/// <value>
		/// The net promoter score monthly data response data for current year.
		/// </value>
		private static DataSet NetPromoterScoreMonthlyDataResponseDataForCurrentYear
		{
			get
			{
				var netPromoterScoreMonthlyDataResponse = new DataSet { Locale = CultureInfo.InvariantCulture };
				var dataTable = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
				dataTable.Clear();
				dataTable.Columns.Add("CampaignMonth", typeof(int));
				dataTable.Columns.Add("FirstUsersCount", typeof(int));
				dataTable.Columns.Add("IntermediateUsersCount", typeof(int));
				dataTable.Columns.Add("MatureUsersCount", typeof(int));
				var dataRow = dataTable.NewRow();
				dataRow["CampaignMonth"] = 1;
				dataRow["FirstUsersCount"] = 6;
				dataRow["IntermediateUsersCount"] = 16;
				dataRow["MatureUsersCount"] = 26;
				dataTable.Rows.Add(dataRow);
				netPromoterScoreMonthlyDataResponse.Tables.Add(dataTable);
				return netPromoterScoreMonthlyDataResponse;
			}
		}

		/// <summary>
		/// Gets the net promoter score monthly data response data for previous year.
		/// </summary>
		/// <value>
		/// The net promoter score monthly data response data for previous year.
		/// </value>
		private static DataSet NetPromoterScoreMonthlyDataResponseDataForPreviousYear
		{
			get
			{
				var netPromoterScoreMonthlyDataResponse = new DataSet { Locale = CultureInfo.InvariantCulture };
				var dataTable = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
				dataTable.Clear();
				dataTable.Columns.Add("CampaignMonth", typeof(int));
				dataTable.Columns.Add("FirstUsersCount", typeof(int));
				dataTable.Columns.Add("IntermediateUsersCount", typeof(int));
				dataTable.Columns.Add("MatureUsersCount", typeof(int));
				var dataRow1 = dataTable.NewRow();
				dataRow1["CampaignMonth"] = 2;
				dataRow1["FirstUsersCount"] = 6;
				dataRow1["IntermediateUsersCount"] = 16;
				dataRow1["MatureUsersCount"] = 26;
				dataTable.Rows.Add(dataRow1);
				var dataRow2 = dataTable.NewRow();
				dataRow2["CampaignMonth"] = 4;
				dataRow2["FirstUsersCount"] = 5;
				dataRow2["IntermediateUsersCount"] = 15;
				dataRow2["MatureUsersCount"] = 25;
				dataTable.Rows.Add(dataRow2);
				netPromoterScoreMonthlyDataResponse.Tables.Add(dataTable);
				return netPromoterScoreMonthlyDataResponse;
			}
		}

		/// <summary>
		/// Gets the NPS feedback campaign driver.
		/// </summary>
		/// <value>
		/// The NPS feedback campaign driver.
		/// </value>
		private static ICollection<NpsFeedbackCampaignDriver> NpsFeedbackCampaignDriver => new List<NpsFeedbackCampaignDriver>
		{
			new NpsFeedbackCampaignDriver
			{
				Code = "ACTIVATION", NpsFeedbackCampaignId = 1
			},
			new NpsFeedbackCampaignDriver
			{
				Code = "ACTIVATION_OTHERS",
				Remarks = "This is test", NpsFeedbackCampaignId = 1
			},
			new NpsFeedbackCampaignDriver
			{
				Code = "HELP_OTHERS",
				Remarks = "This is test", NpsFeedbackCampaignId = 2
			},
			new NpsFeedbackCampaignDriver
			{
				Code = "HELP", NpsFeedbackCampaignId = 1
			},
			new NpsFeedbackCampaignDriver
			{
				Code = "PRODUCT_EXPERIENCE_DESIGN", NpsFeedbackCampaignId = 2
			},
			new NpsFeedbackCampaignDriver
			{
				Code = "PRODUCT_EXPERIENCE", NpsFeedbackCampaignId = 2
			}
		};

		/// <summary>
		/// Gets the NPS intermediate usage type drivers.
		/// </summary>
		/// <value>
		/// The NPS intermediate usage type drivers.
		/// </value>
		private static ICollection<NpsFeedbackCampaignDriver> NpsIntermediateUsageTypeDrivers => new List<NpsFeedbackCampaignDriver>
		{
			new NpsFeedbackCampaignDriver
			{
				Code = "PRODUCT", NpsFeedbackCampaignId = 1
			},
			new NpsFeedbackCampaignDriver
			{
				Code = "DETRACTOR_PRODUCT_EXPRESSIVE", NpsFeedbackCampaignId = 1
			},
			new NpsFeedbackCampaignDriver
			{
				Code = "CONTENT", NpsFeedbackCampaignId = 2
			},
			new NpsFeedbackCampaignDriver
			{
				Code = "SUPPORT", NpsFeedbackCampaignId = 2
			},
			new NpsFeedbackCampaignDriver
			{
				Code = "DETRACTOR_SUPPORT_GUIDANCE", NpsFeedbackCampaignId = 3
			},
			new NpsFeedbackCampaignDriver
			{
				Code = "OVERALL_EXPERIENCE", NpsFeedbackCampaignId = 3
			},
			new NpsFeedbackCampaignDriver
			{
				Code = "DETRACTOR_OVERALL_EXPERIENCE_EFFICIENCY", NpsFeedbackCampaignId = 4
			}
		};

		/// <summary>
		/// Gets the event log count result.
		/// </summary>
		/// <value>
		/// The event log count result.
		/// </value>
		private static SolrResult EventLogCountResult => new SolrResult
		{
			JsonFacet = new JsonFacetResult
			{
				Count = 37,
				Facets = new Dictionary<string, JsonFacet>
				{
					{
						AppUsageIndex.EventId, new JsonFacet
						{
							AllBuckets = 0,
							Buckets = new List<JsonFacetBucket>
							{
								new JsonFacetBucket {Count = 13, HasSubFacets = false, SubFacets = null, Value = EventType.AlertCreated.ToString(CultureInfo.InvariantCulture)},
								new JsonFacetBucket {Count = 154, HasSubFacets = false, SubFacets = null, Value = EventType.DossierCreated.ToString(CultureInfo.InvariantCulture)},
								new JsonFacetBucket {Count = 21, HasSubFacets = false, SubFacets = null, Value =  EventType.DocumentAccessed.ToString(CultureInfo.InvariantCulture)},
								new JsonFacetBucket {Count = 487, HasSubFacets = false, SubFacets = null, Value = EventType.SearchData.ToString(CultureInfo.InvariantCulture)},
							},
							HasSingleValue = false,
							NumberOfBuckets = 37
						}
					}
				}
			}
		};

		/// <summary>
		/// Gets the get NPS feedback campaign.
		/// </summary>
		/// <value>
		/// The get NPS feedback campaign.
		/// </value>
		private static ICollection<NpsFeedbackCampaign> GetNpsFeedbackCampaign => new List<NpsFeedbackCampaign>
		{
			new NpsFeedbackCampaign
			{
				CampaignDate = new DateTime(2019, 09, 18, 17, 39, 14),
				CompanyId = 1,
				Country = "nl",
				Language = "nl-NL",
				Score = 10,
				Url = "https://www.legalintelligence.com/search?q=Invordering%20dwangsom&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			},
			new NpsFeedbackCampaign
			{
				CampaignDate = new DateTime(2020, 03, 18, 17, 39, 14),
				CompanyId = 756,
				Country = "nl",
				Language = "nl-NL",
				Score = 8,
				Url = "https://www.legalintelligence.com/search?q=richtlijn%202022%2F770&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.Intermediate
			},
			new NpsFeedbackCampaign
			{
				CampaignDate = new DateTime(2020, 09, 18, 17, 39, 14),
				CompanyId = 164,
				Country = "nl",
				Language = "nl-NL",
				Score = 8,
				Url = "https://www.legalintelligence.com/search?q=euthanasie&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.Mature
			},
			new NpsFeedbackCampaign
			{
				CampaignDate = new DateTime(2020, 03, 18, 17, 39, 14),
				CompanyId = 2,
				Country = "nl",
				Language = "nl-NL",
				Score = 8,
				Url = "https://www.legalintelligence.com/search?q=richtlijn%202022%2F770&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.Intermediate
			},
			new NpsFeedbackCampaign
			{
				CampaignDate = new DateTime(2022, 10, 18, 17, 39, 14),
				Comment = "1",
				CompanyId = 3,
				AllowContactToUser = false,
				Country = "nl",
				Language = "nl-NL",
				Score = 9,
				Url = "https://www.legalintelligence.com/search?q=kinderopvangtoeslag%20terugvordering&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			}
		};

		/// <summary>
		/// Gets the NPS report request for NPS responses report.
		/// </summary>
		/// <value>
		/// The NPS report request for NPS responses report.
		/// </value>
		private static NpsReportRequest NpsReportRequestForNpsResponsesReport
		{
			get
			{
				const string startDate = "01-01-2023";
				const string endDate = "03-03-2023";
				var request = new NpsReportRequest
				{
					StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
					EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
					UserType = NpsUserType.Detractor,
					UsageType = NpsUsageType.First,
					ReportName = NpsReportType.NpsResponses,
					StartOffset = 1,
					PageSize = 20
				};
				request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
				return request;
			}
		}

		/// <summary>
		/// Gets the NPS feedback campaign details.
		/// </summary>
		/// <value>
		/// The NPS feedback campaign details.
		/// </value>
		private static DataSet NpsFeedbackCampaignDetails
		{
			get
			{
				var npsFeedbackCampaignDetails = new DataSet { Locale = CultureInfo.InvariantCulture };
				var dataTable = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
				dataTable.Locale = CultureInfo.InvariantCulture;
				dataTable.Columns.Add("RowNum", typeof(int));
				dataTable.Columns.Add("TotalRows", typeof(int));
				dataTable.Columns.Add("Id", typeof(long));
				dataTable.Columns.Add("CampaignDate", typeof(DateTime));
				dataTable.Columns.Add("UserId", typeof(int));
				dataTable.Columns.Add("CompanyId", typeof(int));
				dataTable.Columns.Add("CompanyName", typeof(string));
				dataTable.Columns.Add("FullName", typeof(string));
				dataTable.Columns.Add("Score", typeof(short));
				dataTable.Columns.Add("Comment", typeof(string));
				dataTable.Columns.Add("AllowContactToUser", typeof(bool));
				dataTable.Columns.Add("Remarks", typeof(string));
				dataTable.Columns.Add("UsageType", typeof(string));
				dataTable.Columns.Add("UserType", typeof(string));
				var row = dataTable.NewRow();
				row["RowNum"] = 1;
				row["TotalRows"] = 4;
				row["Id"] = 1;
				row["CampaignDate"] = new DateTime(2023, 01, 05);
				row["UserId"] = 1;
				row["CompanyId"] = 1;
				row["CompanyName"] = "Legal Intelligence";
				row["FullName"] = "Test User";
				row["Comment"] = "It is good";
				row["Score"] = 9;
				row["AllowContactToUser"] = true;
				row["Remarks"] = "This is test";
				row["UsageType"] = "FIRST";
				row["UserType"] = "Promoter";
				dataTable.Rows.Add(row);
				row = dataTable.NewRow();
				row["RowNum"] = 2;
				row["TotalRows"] = 4;
				row["Id"] = 2;
				row["CampaignDate"] = new DateTime(2023, 01, 07);
				row["UserId"] = 2;
				row["CompanyId"] = 1;
				row["CompanyName"] = "Legal Intelligence";
				row["FullName"] = "Test User";
				row["Comment"] = "It is good";
				row["Score"] = 9;
				row["AllowContactToUser"] = false;
				row["Remarks"] = "This is test";
				row["UsageType"] = "FIRST";
				row["UsageType"] = "Promoter";
				dataTable.Rows.Add(row);
				row = dataTable.NewRow();
				row["RowNum"] = 3;
				row["TotalRows"] = 4;
				row["Id"] = 3;
				row["CampaignDate"] = new DateTime(2023, 01, 15);
				row["UserId"] = 1;
				row["CompanyId"] = 1;
				row["CompanyName"] = "Legal Intelligence";
				row["FullName"] = "Test User";
				row["Comment"] = "It is good";
				row["Score"] = 8;
				row["AllowContactToUser"] = true;
				row["Remarks"] = "This is test";
				row["UsageType"] = "FIRST";
				row["UserType"] = "Passive";
				dataTable.Rows.Add(row);
				row = dataTable.NewRow();
				row["RowNum"] = 4;
				row["TotalRows"] = 4;
				row["Id"] = 4;
				row["CampaignDate"] = new DateTime(2023, 02, 02);
				row["UserId"] = 2;
				row["CompanyId"] = 1;
				row["CompanyName"] = "Legal Intelligence";
				row["FullName"] = "Test User";
				row["Comment"] = "It is good";
				row["Score"] = 6;
				row["AllowContactToUser"] = false;
				row["Remarks"] = "This is test";
				row["UsageType"] = "FIRST";
				row["UserType"] = "Detractor";
				dataTable.Rows.Add(row);
				npsFeedbackCampaignDetails.Tables.Add(dataTable);
				return npsFeedbackCampaignDetails;
			}
		}

		/// <summary>
		/// Gets the NPS feedback campaign details with intermediate usage.
		/// </summary>
		/// <value>
		/// The NPS feedback campaign details with intermediate usage.
		/// </value>
		private static DataSet NpsFeedbackCampaignDetailsWithIntermediateUsageType
		{
			get
			{
				var npsFeedbackCampaignDetails = new DataSet { Locale = CultureInfo.InvariantCulture };
				var dataTable = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
				dataTable.Locale = CultureInfo.InvariantCulture;
				dataTable.Columns.Add("RowNum", typeof(int));
				dataTable.Columns.Add("TotalRows", typeof(int));
				dataTable.Columns.Add("Id", typeof(long));
				dataTable.Columns.Add("CampaignDate", typeof(DateTime));
				dataTable.Columns.Add("UserId", typeof(int));
				dataTable.Columns.Add("CompanyId", typeof(int));
				dataTable.Columns.Add("CompanyName", typeof(string));
				dataTable.Columns.Add("FullName", typeof(string));
				dataTable.Columns.Add("Score", typeof(short));
				dataTable.Columns.Add("Comment", typeof(string));
				dataTable.Columns.Add("AllowContactToUser", typeof(bool));
				dataTable.Columns.Add("Remarks", typeof(string));
				dataTable.Columns.Add("UsageType", typeof(string));
				dataTable.Columns.Add("UserType", typeof(string));
				var row = dataTable.NewRow();
				row["RowNum"] = 1;
				row["TotalRows"] = 4;
				row["Id"] = 1;
				row["CampaignDate"] = new DateTime(2023, 01, 05);
				row["UserId"] = 1;
				row["CompanyId"] = 1;
				row["CompanyName"] = "Legal Intelligence";
				row["FullName"] = "Test User";
				row["Comment"] = "It is good";
				row["Score"] = 9;
				row["AllowContactToUser"] = true;
				row["Remarks"] = "This is test";
				row["UsageType"] = "INTERMEDIATE";
				row["UserType"] = "Promoter";
				dataTable.Rows.Add(row);
				row = dataTable.NewRow();
				row["RowNum"] = 2;
				row["TotalRows"] = 4;
				row["Id"] = 2;
				row["CampaignDate"] = new DateTime(2023, 01, 07);
				row["UserId"] = 2;
				row["CompanyId"] = 1;
				row["CompanyName"] = "Legal Intelligence";
				row["FullName"] = "Test User";
				row["Comment"] = "It is good";
				row["Score"] = 9;
				row["AllowContactToUser"] = false;
				row["Remarks"] = "This is test";
				row["UsageType"] = "INTERMEDIATE";
				row["UserType"] = "Promoter";
				dataTable.Rows.Add(row);
				row = dataTable.NewRow();
				row["RowNum"] = 3;
				row["TotalRows"] = 4;
				row["Id"] = 3;
				row["CampaignDate"] = new DateTime(2023, 01, 15);
				row["UserId"] = 1;
				row["CompanyId"] = 1;
				row["CompanyName"] = "Legal Intelligence";
				row["FullName"] = "Test User";
				row["Comment"] = "It is good";
				row["Score"] = 9;
				row["AllowContactToUser"] = true;
				row["Remarks"] = "This is test";
				row["UsageType"] = "INTERMEDIATE";
				row["UserType"] = "Promoter";
				dataTable.Rows.Add(row);
				row = dataTable.NewRow();
				row["RowNum"] = 4;
				row["TotalRows"] = 4;
				row["Id"] = 4;
				row["CampaignDate"] = new DateTime(2023, 02, 02);
				row["UserId"] = 2;
				row["CompanyId"] = 1;
				row["CompanyName"] = "Legal Intelligence";
				row["FullName"] = "Test User";
				row["Comment"] = "It is good";
				row["Score"] = 9;
				row["AllowContactToUser"] = false;
				row["Remarks"] = "This is test";
				row["UsageType"] = "INTERMEDIATE";
				row["UserType"] = "Promoter";
				dataTable.Rows.Add(row);
				npsFeedbackCampaignDetails.Tables.Add(dataTable);
				return npsFeedbackCampaignDetails;
			}
		}

		/// <summary>
		/// Gets the type of the NPS feedback campaign details with all usage type and user.
		/// </summary>
		/// <value>
		/// The type of the NPS feedback campaign details with all usage type and user.
		/// </value>
		private static DataSet NpsFeedbackCampaignDetailsWithAllUsageTypeAndUserType
		{
			get
			{
				var npsFeedbackCampaignDetails = new DataSet { Locale = CultureInfo.InvariantCulture };
				var dataTable = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
				dataTable.Locale = CultureInfo.InvariantCulture;
				dataTable.Locale = CultureInfo.InvariantCulture;
				dataTable.Columns.Add("RowNum", typeof(int));
				dataTable.Columns.Add("TotalRows", typeof(int));
				dataTable.Columns.Add("Id", typeof(long));
				dataTable.Columns.Add("CampaignDate", typeof(DateTime));
				dataTable.Columns.Add("UserId", typeof(int));
				dataTable.Columns.Add("CompanyId", typeof(int));
				dataTable.Columns.Add("CompanyName", typeof(string));
				dataTable.Columns.Add("FullName", typeof(string));
				dataTable.Columns.Add("Score", typeof(short));
				dataTable.Columns.Add("Comment", typeof(string));
				dataTable.Columns.Add("AllowContactToUser", typeof(bool));
				dataTable.Columns.Add("Remarks", typeof(string));
				dataTable.Columns.Add("UsageType", typeof(string));
				dataTable.Columns.Add("UserType", typeof(string));
				var row = dataTable.NewRow();
				row["RowNum"] = 1;
				row["TotalRows"] = 4;
				row["Id"] = 1;
				row["CampaignDate"] = new DateTime(2023, 01, 05);
				row["UserId"] = 1;
				row["CompanyId"] = 1;
				row["CompanyName"] = "Legal Intelligence";
				row["FullName"] = "Test User";
				row["Comment"] = "It is good";
				row["Score"] = 9;
				row["AllowContactToUser"] = true;
				row["Remarks"] = "This is test";
				row["UsageType"] = "INTERMEDIATE";
				row["UserType"] = "Promoter";
				dataTable.Rows.Add(row);
				row = dataTable.NewRow();
				row["RowNum"] = 2;
				row["TotalRows"] = 4;
				row["Id"] = 2;
				row["CampaignDate"] = new DateTime(2023, 01, 07);
				row["UserId"] = 2;
				row["CompanyId"] = 1;
				row["CompanyName"] = "Legal Intelligence";
				row["FullName"] = "Test User";
				row["Comment"] = "It is good";
				row["Score"] = 9;
				row["AllowContactToUser"] = false;
				row["Remarks"] = "Don't contact";
				row["UsageType"] = "FIRST";
				row["UserType"] = "Promoter";
				dataTable.Rows.Add(row);
				row = dataTable.NewRow();
				row["RowNum"] = 3;
				row["TotalRows"] = 4;
				row["Id"] = 3;
				row["CampaignDate"] = new DateTime(2023, 01, 15);
				row["UserId"] = 1;
				row["CompanyId"] = 1;
				row["CompanyName"] = "Legal Intelligence";
				row["FullName"] = "Test User";
				row["Comment"] = "It is good";
				row["Score"] = 8;
				row["AllowContactToUser"] = true;
				row["Remarks"] = "This is test";
				row["UsageType"] = "INTERMEDIATE";
				row["UserType"] = "Passive";
				dataTable.Rows.Add(row);
				row = dataTable.NewRow();
				row["RowNum"] = 4;
				row["TotalRows"] = 4;
				row["Id"] = 4;
				row["CampaignDate"] = new DateTime(2023, 02, 02);
				row["UserId"] = 2;
				row["CompanyId"] = 1;
				row["CompanyName"] = "Legal Intelligence";
				row["FullName"] = "Test User";
				row["Comment"] = "It is good";
				row["Score"] = 6;
				row["AllowContactToUser"] = false;
				row["UsageType"] = "MATURE";
				row["UserType"] = "Detractor";
				dataTable.Rows.Add(row);
				npsFeedbackCampaignDetails.Tables.Add(dataTable);
				return npsFeedbackCampaignDetails;
			}
		}

		#endregion
	}
}
