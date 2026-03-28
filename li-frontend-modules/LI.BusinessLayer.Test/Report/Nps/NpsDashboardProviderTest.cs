using LI.BusinessLayer.Company;
using LI.BusinessLayer.Nps;
using LI.BusinessLayer.Report.Nps;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Nps;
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
	/// NPS dashboard provider test class
	/// </summary>
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
	[TestClass]
	public class NpsDashboardProviderTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The target
		/// </summary>
		private INpsDashboardProvider _target;

		/// <summary>
		/// The mock company list provider
		/// </summary>
		private Mock<ICompanyListProvider> _mockCompanyListProvider;

		/// <summary>
		/// The mock NPS query generator
		/// </summary>
		private Mock<INpsQueryGenerator> _mockNpsQueryGenerator;

		/// <summary>
		/// The mock application user role repository
		/// </summary>
		private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

		/// <summary>
		/// The Nps flow campaign provider
		/// </summary>
		private Mock<INpsCampaignProvider> _mockNpsCampaignProvider;

		/// <summary>
		/// The Nps flow campaign statistic provider
		/// </summary>
		private Mock<INpsCampaignStatisticProvider> _mockNpsCampaignStatisticProvider;

		#endregion

		#region Properties

		/// <summary>
		/// Gets or sets the content of the text.
		/// </summary>
		/// <value>
		/// The content of the text.
		/// </value>
		public TextContent TextContent { get; set; }

		#endregion

		#region Additional test attributes

		/// <summary>
		/// Use TestInitialize to run code before running each test
		/// </summary>
		[TestInitialize]
		public void MyTestInitialize()
		{
			InitializeTest();
			_mockCompanyListProvider = new Mock<ICompanyListProvider>();
			_mockNpsQueryGenerator = new Mock<INpsQueryGenerator>();
			_mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
			_mockNpsCampaignProvider = new Mock<INpsCampaignProvider>();
			_mockNpsCampaignStatisticProvider = new Mock<INpsCampaignStatisticProvider>();
			_target = new NpsDashboardProvider(SubSiteCode.DefaultSubSiteCode, _mockCompanyListProvider.Object, _mockNpsQueryGenerator.Object, _mockAppUserRoleRepository.Object, _mockNpsCampaignProvider.Object, _mockNpsCampaignStatisticProvider.Object) { UiCultureCode = CultureCode.DutchNetherlands };
		}

		/// <summary>
		///  Use TestCleanup to run code after running each test
		/// </summary>
		[TestCleanup]
		public void MyTestCleanup()
		{
			CleanupTest();
		}

		#endregion

		#region Methods

		/// <summary>
		/// Scenario: Test method for verifying nullable. 
		/// Expectation: Result should not be null and response as expected.
		///</summary>
		[TestMethod]
		public void GetUserCampaignNullTest()
		{
			//Act
			var actual = _target.GetUserCampaigns(null);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(0, actual.TotalRecords);
		}

		/// <summary>
		/// Scenario: Test "GetUserCampaigns" method for get the user feedback details specific by company With company admin role and allow nps dashboard.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetUserCampaignWithCompanyAdminTest()
		{
			//Arrange
			var request = new NpsDashboardRequest { UserId = 202, CompanyId = 12, StartDate = new DateTime(2019, 10, 01, 10, 39, 14), EndDate = new DateTime(2019, 10, 19, 10, 39, 14) };
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.CompanyAdministrator });
			_mockCompanyListProvider.Setup(x => x.IsAllowNpsDashboardToCompanyAdmin(It.IsAny<int>())).Returns(true);
			_mockNpsCampaignProvider.Setup(x => x.GetUserNpsCampaigns(It.IsAny<NpsDashboardRequest>())).Returns(GetUserCampaignDataWithCompany);
			_mockCompanyListProvider.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test 1");

			//Act
			var actual = _target.GetUserCampaigns(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(8, actual.TotalRecords);
			Assert.AreEqual(GetUserCampaignDataWithCompany.Count, actual.Campaigns.Count);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).AddedDate, actual.Campaigns.ElementAt(0).AddedDate);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).Comment, actual.Campaigns.ElementAt(0).Comment);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).AllowContactToUser, actual.Campaigns.ElementAt(0).AllowContactToUser);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).Country, actual.Campaigns.ElementAt(0).Country);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).Language, actual.Campaigns.ElementAt(0).Language);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).Score, actual.Campaigns.ElementAt(0).Score);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).Url, actual.Campaigns.ElementAt(0).Url);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).CompanyId, actual.Campaigns.ElementAt(0).CompanyId);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).CompanyName, actual.Campaigns.ElementAt(0).CompanyName);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).ContactInfo, actual.Campaigns.ElementAt(0).ContactInfo);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).UserId, actual.Campaigns.ElementAt(0).UserId);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).UserName, actual.Campaigns.ElementAt(0).UserName);
			Assert.AreEqual("First", actual.Campaigns.ElementAt(0).UsageType);
		}

		/// <summary>
		/// Scenario: Test "GetUserCampaigns" method for get the user feedback details specific by company With company admin role and disallow nps dashboard.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		[TestMethod]
		public void GetUserCampaignWithDisallowNpsDashboardToCompanyAdminTest()
		{
			//Arrange
			var request = new NpsDashboardRequest { UserId = 1202, CompanyId = 102 };
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.CompanyAdministrator });
			_mockCompanyListProvider.Setup(x => x.IsAllowNpsDashboardToCompanyAdmin(It.IsAny<int>())).Returns(false);

			//Act
			var actual = _target.GetUserCampaigns(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(0, actual.TotalRecords);
		}

		/// <summary>
		/// Scenario: Test "GetUserCampaigns" method for get the user feedback details from the database.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetUserCampaignTest()
		{
			//Arrange
			var request = new NpsDashboardRequest
			{
				UserId = 2,
				StartDate = new DateTime(2019, 10, 01, 10, 39, 14),
				EndDate = new DateTime(2019, 10, 19, 10, 39, 14)
			};
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
			_mockNpsCampaignProvider.Setup(x => x.GetUserNpsCampaigns(It.IsAny<NpsDashboardRequest>())).Returns(GetUserCampaignData);
			_mockCompanyListProvider.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test 1");

			//Act
			var actual = _target.GetUserCampaigns(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(GetUserCampaignData.Count, actual.TotalRecords);
			Assert.AreEqual(GetUserCampaignData.Count, actual.Campaigns.Count);
			Assert.AreEqual(GetUserCampaignData.ElementAt(0).AddedDate, actual.Campaigns.ElementAt(0).AddedDate);
			Assert.AreEqual(GetUserCampaignData.ElementAt(0).Comment, actual.Campaigns.ElementAt(0).Comment);
			Assert.AreEqual(GetUserCampaignData.ElementAt(0).AllowContactToUser, actual.Campaigns.ElementAt(0).AllowContactToUser);
			Assert.AreEqual(GetUserCampaignData.ElementAt(0).Country, actual.Campaigns.ElementAt(0).Country);
			Assert.AreEqual(GetUserCampaignData.ElementAt(0).Language, actual.Campaigns.ElementAt(0).Language);
			Assert.AreEqual(GetUserCampaignData.ElementAt(0).Score, actual.Campaigns.ElementAt(0).Score);
			Assert.AreEqual(GetUserCampaignData.ElementAt(0).Url, actual.Campaigns.ElementAt(0).Url);
			Assert.AreEqual(GetUserCampaignData.ElementAt(0).CompanyId, actual.Campaigns.ElementAt(0).CompanyId);
			Assert.AreEqual(GetUserCampaignData.ElementAt(0).CompanyName, actual.Campaigns.ElementAt(0).CompanyName);
			Assert.AreEqual(GetUserCampaignData.ElementAt(0).ContactInfo, actual.Campaigns.ElementAt(0).ContactInfo);
			Assert.AreEqual(GetUserCampaignData.ElementAt(0).UserId, actual.Campaigns.ElementAt(0).UserId);
			Assert.AreEqual(GetUserCampaignData.ElementAt(0).UserName, actual.Campaigns.ElementAt(0).UserName);
			Assert.AreEqual("First", actual.Campaigns.ElementAt(0).UsageType);
		}


		/// <summary>
		/// Gets the user campaign with usage type test.
		/// </summary>
		[TestMethod]
		public void GetUserCampaignWithUsageTypeTest()
		{
			//Arrange
			var request = new NpsDashboardRequest
			{
				UserId = 2,
				StartDate = new DateTime(2019, 10, 01, 10, 39, 14),
				EndDate = new DateTime(2019, 10, 19, 10, 39, 14)
			};
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
			_mockNpsCampaignProvider.Setup(x => x.GetUserNpsCampaigns(It.IsAny<NpsDashboardRequest>())).Returns(GetUserCampaignData);

			//Act
			var actual = _target.GetUserCampaigns(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual("First", actual.Campaigns.ElementAt(0).UsageType);
			Assert.AreEqual("Intermediate", actual.Campaigns.ElementAt(1).UsageType);
			Assert.AreEqual("Mature", actual.Campaigns.ElementAt(2).UsageType);
		}

		/// <summary>
		/// Scenario: Test "GetUserCampaigns" method for get the user feedback details specific by company id from the database.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetUserCampaignWithCompanyIdTest()
		{
			//Arrange
			var request = new NpsDashboardRequest { UserId = 2, CompanyId = 2, StartDate = new DateTime(2019, 10, 01, 10, 39, 14), EndDate = new DateTime(2019, 10, 19, 10, 39, 14) };
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
			_mockNpsCampaignProvider.Setup(x => x.GetUserNpsCampaigns(It.IsAny<NpsDashboardRequest>())).Returns(GetUserCampaignDataWithCompany);
			_mockCompanyListProvider.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test 1");

			//Act
			var actual = _target.GetUserCampaigns(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(GetUserCampaignDataWithCompany.Count, actual.TotalRecords);
			Assert.AreEqual(GetUserCampaignDataWithCompany.Count, actual.Campaigns.Count);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).AddedDate, actual.Campaigns.ElementAt(0).AddedDate);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).Comment, actual.Campaigns.ElementAt(0).Comment);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).AllowContactToUser, actual.Campaigns.ElementAt(0).AllowContactToUser);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).Country, actual.Campaigns.ElementAt(0).Country);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).Language, actual.Campaigns.ElementAt(0).Language);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).Score, actual.Campaigns.ElementAt(0).Score);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).Url, actual.Campaigns.ElementAt(0).Url);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).CompanyId, actual.Campaigns.ElementAt(0).CompanyId);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).CompanyName, actual.Campaigns.ElementAt(0).CompanyName);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).ContactInfo, actual.Campaigns.ElementAt(0).ContactInfo);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).UserId, actual.Campaigns.ElementAt(0).UserId);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).UserName, actual.Campaigns.ElementAt(0).UserName);
			Assert.AreEqual("First", actual.Campaigns.ElementAt(0).UsageType);
		}

		/// <summary>
		/// Scenario: Test "GetUserCampaigns" method for get the user feedback details by customer segment identifier from the database.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetUserCampaignWithCustomerSegmentIdTest()
		{
			//Arrange
			var request = new NpsDashboardRequest { UserId = 2, CustomerSegmentId = 7, StartDate = new DateTime(2019, 10, 01, 10, 39, 14), EndDate = new DateTime(2019, 10, 19, 10, 39, 14) };
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
			_mockNpsCampaignProvider.Setup(x => x.GetUserNpsCampaigns(It.IsAny<NpsDashboardRequest>())).Returns(GetUserCampaignDataWithCompany);
			_mockCompanyListProvider.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test 1");

			//Act
			var actual = _target.GetUserCampaigns(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(GetUserCampaignDataWithCompany.Count, actual.TotalRecords);
			Assert.AreEqual(GetUserCampaignDataWithCompany.Count, actual.Campaigns.Count);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).AddedDate, actual.Campaigns.ElementAt(0).AddedDate);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).Comment, actual.Campaigns.ElementAt(0).Comment);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).AllowContactToUser, actual.Campaigns.ElementAt(0).AllowContactToUser);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).Country, actual.Campaigns.ElementAt(0).Country);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).Language, actual.Campaigns.ElementAt(0).Language);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).Score, actual.Campaigns.ElementAt(0).Score);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).Url, actual.Campaigns.ElementAt(0).Url);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).CompanyId, actual.Campaigns.ElementAt(0).CompanyId);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).CompanyName, actual.Campaigns.ElementAt(0).CompanyName);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).ContactInfo, actual.Campaigns.ElementAt(0).ContactInfo);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).UserId, actual.Campaigns.ElementAt(0).UserId);
			Assert.AreEqual(GetUserCampaignDataWithCompany.ElementAt(0).UserName, actual.Campaigns.ElementAt(0).UserName);
			Assert.AreEqual("First", actual.Campaigns.ElementAt(0).UsageType);
		}

		/// <summary>
		/// Scenario: Test "GetUserCampaigns" method when user has selected company or segment for data but there is no data in the database.
		/// Expectation: Result should be match with expected result. 
		///</summary>
		[TestMethod]
		public void GetUserCampaignWithNoDataWithSelectedCompanyTest()
		{
			//Arrange
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
			_mockNpsCampaignProvider.Setup(x => x.GetUserNpsCampaigns(It.IsAny<NpsDashboardRequest>())).Returns(new List<CampaignData>());

			//Act
			var actual = _target.GetUserCampaigns(new NpsDashboardRequest { UserId = 2, CompanyId = 102, StartDate = new DateTime(2019, 10, 01, 10, 39, 14), EndDate = new DateTime(2019, 10, 19, 10, 39, 14) });

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(0, actual.TotalRecords);
		}

		/// <summary>
		/// Scenario: Test "GetUserCampaigns" method when user has segment for data but there are not companies in selected customer segment.
		/// Expectation: Result should be match with expected result. 
		///</summary>
		[TestMethod]
		public void GetUserCampaignWithSelectedCustomerSegmentHaveNoDataTest()
		{
			//Arrange
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
			_mockNpsCampaignProvider.Setup(x => x.GetUserNpsCampaigns(It.IsAny<NpsDashboardRequest>())).Returns(new List<CampaignData>());

			//Act
			var actual = _target.GetUserCampaigns(new NpsDashboardRequest { UserId = 2, CustomerSegmentId = 12, StartDate = new DateTime(2019, 10, 01, 10, 39, 14), EndDate = new DateTime(2019, 10, 19, 10, 39, 14) });

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(0, actual.TotalRecords);
		}

		/// <summary>
		/// Scenario: Test method for verifying nullable. 
		/// Expectation: Result should not be null and response as expected.
		///</summary>
		[TestMethod]
		public void GetGeneralStatisticsNullTest()
		{
			//Act
			var actual = _target.GetGeneralStatistics(null);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsFalse(actual.IsResponse);
		}

		/// <summary>
		/// Scenario: Test "GetGeneralStatistics" method for get the general NPS statistics of the company With company admin role and allow nps dashboard.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetGeneralStatisticsWithCompanyAdminTest()
		{
			//Arrange
			var request = new NpsDashboardRequest { UserId = 202, CompanyId = 742, IsCompanyAdmin = true, StartDate = new DateTime(2019, 10, 01, 10, 39, 14), EndDate = new DateTime(2019, 10, 19, 10, 39, 14) };
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.CompanyAdministrator });
			_mockCompanyListProvider.Setup(x => x.IsAllowNpsDashboardToCompanyAdmin(It.IsAny<int>())).Returns(true);
			_mockNpsCampaignStatisticProvider.Setup(x => x.GetGeneralStatistics(It.IsAny<NpsDashboardRequest>())).Returns(GeneralStatisticsWithCompanyAdminData);

			//Act
			var actual = _target.GetGeneralStatistics(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.IsResponse);
			Assert.AreEqual(8, actual.CompanyFinalResponses);
			Assert.AreEqual(17, actual.CompanyFinalScore);
			Assert.AreEqual(8, actual.CurrentMonthImpressions);
			Assert.AreEqual(0, actual.CurrentMonthResponses);
			Assert.AreEqual(0, actual.CurrentMonthScore);
			Assert.AreEqual(27, actual.CurrentMonthScoreForCompanies);
			Assert.AreEqual(63, actual.CurrentYearImpressions);
			Assert.AreEqual(5, actual.CurrentYearResponses);
			Assert.AreEqual(-20, actual.CurrentYearScore);
			Assert.AreEqual(5, actual.CurrentYearScoreForCompanies);
			Assert.AreEqual(10, actual.FinalResponses);
			Assert.AreEqual(29, actual.FinalScore);
			Assert.AreEqual(0, actual.MonthResponses);
			Assert.AreEqual(8, actual.YearResponses);
		}

		/// <summary>
		/// Scenario: Test "GetGeneralStatistics" method for get the general NPS statistics of the company With company admin role and disallow nps dashboard.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		[TestMethod]
		public void GetGeneralStatisticsWithDisallowNpsDashboardToCompanyAdminTest()
		{
			//Arrange
			var request = new NpsDashboardRequest { UserId = 1202, CompanyId = 748, StartDate = new DateTime(2019, 10, 01, 10, 39, 14), EndDate = new DateTime(2019, 10, 19, 10, 39, 14) };
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.CompanyAdministrator });
			_mockCompanyListProvider.Setup(x => x.IsAllowNpsDashboardToCompanyAdmin(It.IsAny<int>())).Returns(false);

			//Act
			var actual = _target.GetGeneralStatistics(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsFalse(actual.IsResponse);
		}

		/// <summary>
		/// Scenario: Test "GetGeneralStatistics" method for get the general NPS statistics from the database.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetGeneralStatisticsTest()
		{
			//Arrange
			var request = new NpsDashboardRequest { UserId = 2, StartDate = new DateTime(2019, 10, 01, 10, 39, 14), EndDate = new DateTime(2019, 10, 19, 10, 39, 14) };
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
			_mockNpsCampaignStatisticProvider.Setup(x => x.GetGeneralStatistics(It.IsAny<NpsDashboardRequest>())).Returns(GeneralStatisticsData);

			//Act
			var actual = _target.GetGeneralStatistics(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.IsResponse);
			Assert.AreEqual(0, actual.CompanyFinalResponses);
			Assert.AreEqual(0, actual.CompanyFinalScore);
			Assert.AreEqual(158, actual.CurrentMonthImpressions);
			Assert.AreEqual(11, actual.CurrentMonthResponses);
			Assert.AreEqual(27, actual.CurrentMonthScore);
			Assert.AreEqual(0, actual.CurrentMonthScoreForCompanies);
			Assert.AreEqual(540, actual.CurrentYearImpressions);
			Assert.AreEqual(42, actual.CurrentYearResponses);
			Assert.AreEqual(17, actual.CurrentYearScore);
			Assert.AreEqual(0, actual.CurrentYearScoreForCompanies);
			Assert.AreEqual(10, actual.FinalResponses);
			Assert.AreEqual(29, actual.FinalScore);
			Assert.AreEqual(7, actual.MonthResponses);
			Assert.AreEqual(8, actual.YearResponses);
		}

		/// <summary>
		/// Scenario: Test "GetGeneralStatistics" method for get the general NPS statistics of the company from the database.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetGeneralStatisticsWithCompanyIdTest()
		{
			//Arrange
			var request = new NpsDashboardRequest { UserId = 2, CompanyId = 742, StartDate = new DateTime(2019, 10, 01, 10, 39, 14), EndDate = new DateTime(2019, 10, 19, 10, 39, 14) };
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
			_mockNpsCampaignStatisticProvider.Setup(x => x.GetGeneralStatistics(It.IsAny<NpsDashboardRequest>())).Returns(GeneralStatisticWithCompanyData);

			//Act
			var actual = _target.GetGeneralStatistics(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.IsResponse);
			Assert.AreEqual(0, actual.CompanyFinalResponses);
			Assert.AreEqual(0, actual.CompanyFinalScore);
			Assert.AreEqual(125, actual.CurrentMonthImpressions);
			Assert.AreEqual(10, actual.CurrentMonthResponses);
			Assert.AreEqual(20, actual.CurrentMonthScore);
			Assert.AreEqual(0, actual.CurrentMonthScoreForCompanies);
			Assert.AreEqual(320, actual.CurrentYearImpressions);
			Assert.AreEqual(31, actual.CurrentYearResponses);
			Assert.AreEqual(26, actual.CurrentYearScore);
			Assert.AreEqual(0, actual.CurrentYearScoreForCompanies);
			Assert.AreEqual(9, actual.FinalResponses);
			Assert.AreEqual(31, actual.FinalScore);
			Assert.AreEqual(8, actual.MonthResponses);
			Assert.AreEqual(10, actual.YearResponses);
		}

		/// <summary>
		/// Scenario: Test "GetGeneralStatistics" method for get the general NPS statistics of the companies by customer segment id from the database.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetGeneralStatisticsWithCustomerSegmentIdTest()
		{
			//Arrange
			var request = new NpsDashboardRequest { UserId = 2, CustomerSegmentId = 7, StartDate = new DateTime(2019, 10, 01, 10, 39, 14), EndDate = new DateTime(2019, 10, 19, 10, 39, 14) };
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
			_mockNpsCampaignStatisticProvider.Setup(x => x.GetGeneralStatistics(It.IsAny<NpsDashboardRequest>())).Returns(GeneralStatisticWithCustomerSegmentData);

			//Act
			var actual = _target.GetGeneralStatistics(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.IsResponse);
			Assert.AreEqual(0, actual.CompanyFinalResponses);
			Assert.AreEqual(0, actual.CompanyFinalScore);
			Assert.AreEqual(150, actual.CurrentMonthImpressions);
			Assert.AreEqual(11, actual.CurrentMonthResponses);
			Assert.AreEqual(27, actual.CurrentMonthScore);
			Assert.AreEqual(0, actual.CurrentMonthScoreForCompanies);
			Assert.AreEqual(477, actual.CurrentYearImpressions);
			Assert.AreEqual(37, actual.CurrentYearResponses);
			Assert.AreEqual(22, actual.CurrentYearScore);
			Assert.AreEqual(0, actual.CurrentYearScoreForCompanies);
			Assert.AreEqual(8, actual.FinalResponses);
			Assert.AreEqual(32, actual.FinalScore);
			Assert.AreEqual(7, actual.MonthResponses);
			Assert.AreEqual(8, actual.YearResponses);
		}

		/// <summary>
		/// Scenario: Test "GetCompanyNetPromoterScore" method for the company net promoter score details With company admin role and allow nps dashboard.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetCompanyNetPromoterScoreWithCompanyAdminTest()
		{
			//Arrange
			var request = new NpsDashboardRequest
			{
				UserId = 202,
				CompanyId = 12,
				StartDate = new DateTime(2019, 10, 08, 00, 00, 00),
				EndDate = new DateTime(2019, 11, 09, 00, 00, 00)
			};
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.CompanyAdministrator });
			_mockCompanyListProvider.Setup(x => x.IsAllowNpsDashboardToCompanyAdmin(It.IsAny<int>())).Returns(true);
			_mockNpsCampaignStatisticProvider.Setup(x => x.GetCompanyNetPromoterScore(It.IsAny<NpsDashboardRequest>())).Returns(CompanyNetPromoterScoreData);
			_mockCompanyListProvider.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Moon Company");

			//Act
			var actual = _target.GetCompanyNetPromoterScore(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(CompanyNetPromoterScore.Count, actual.Count);
			Assert.AreEqual(CompanyNetPromoterScore.ElementAt(0).CompanyName, actual.ElementAt(0).CompanyName);
			Assert.AreEqual(CompanyNetPromoterScore.ElementAt(0).Promoters, actual.ElementAt(0).Promoters);
			Assert.AreEqual(CompanyNetPromoterScore.ElementAt(0).Passives, actual.ElementAt(0).Passives);
			Assert.AreEqual(CompanyNetPromoterScore.ElementAt(0).Detractors, actual.ElementAt(0).Detractors);
			Assert.AreEqual(CompanyNetPromoterScore.ElementAt(0).Impressions, actual.ElementAt(0).Impressions);
			Assert.AreEqual(CompanyNetPromoterScore.ElementAt(0).Responses, actual.ElementAt(0).Responses);
			Assert.AreEqual(CompanyNetPromoterScore.ElementAt(0).Score, actual.ElementAt(0).Score);
			Assert.AreEqual(CompanyNetPromoterScore.ElementAt(0).ResponseRate, actual.ElementAt(0).ResponseRate);
		}

		/// <summary>
		/// Scenario: Test "GetCompanyNetPromoterScore" method for the company net promoter score details With company admin role and disallow nps dashboard.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		[TestMethod]
		public void GetCompanyNetPromoterScoreWithDisallowNpsDashboardToCompanyAdminTest()
		{
			//Arrange
			var request = new NpsDashboardRequest { UserId = 1202, CompanyId = 102 };
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.CompanyAdministrator });
			_mockCompanyListProvider.Setup(x => x.IsAllowNpsDashboardToCompanyAdmin(It.IsAny<int>())).Returns(false);

			//Act
			var actual = _target.GetCompanyNetPromoterScore(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(0, actual.Count);
		}

		/// <summary>
		/// Scenario: Test "GetCompanyNetPromoterScore" method for the company net promoter score details.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetCompanyNetPromoterScoresTest()
		{
			//Arrange
			var request = new NpsDashboardRequest
			{
				UserId = 2,
				CompanyId = 2,
				StartDate = new DateTime(2019, 10, 08, 00, 00, 00),
				EndDate = new DateTime(2019, 11, 09, 00, 00, 00)
			};
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
			_mockNpsCampaignStatisticProvider.Setup(x => x.GetCompanyNetPromoterScore(It.IsAny<NpsDashboardRequest>())).Returns(CompanyNetPromoterScoreData);
			_mockCompanyListProvider.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Moon Company");

			//Act
			var actual = _target.GetCompanyNetPromoterScore(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(CompanyNetPromoterScore.Count, actual.Count);
			Assert.AreEqual(CompanyNetPromoterScore.ElementAt(0).CompanyName, actual.ElementAt(0).CompanyName);
			Assert.AreEqual(CompanyNetPromoterScore.ElementAt(0).Promoters, actual.ElementAt(0).Promoters);
			Assert.AreEqual(CompanyNetPromoterScore.ElementAt(0).Passives, actual.ElementAt(0).Passives);
			Assert.AreEqual(CompanyNetPromoterScore.ElementAt(0).Detractors, actual.ElementAt(0).Detractors);
			Assert.AreEqual(CompanyNetPromoterScore.ElementAt(0).Impressions, actual.ElementAt(0).Impressions);
			Assert.AreEqual(CompanyNetPromoterScore.ElementAt(0).Responses, actual.ElementAt(0).Responses);
			Assert.AreEqual(CompanyNetPromoterScore.ElementAt(0).Score, actual.ElementAt(0).Score);
			Assert.AreEqual(CompanyNetPromoterScore.ElementAt(0).ResponseRate, actual.ElementAt(0).ResponseRate);
		}

		/// <summary>
		/// Scenario: Test method for verifying nullable.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetCompanyNetPromoterScoresNullTest()
		{
			// Act
			var actual = _target.GetCompanyNetPromoterScore(null);

			// Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(0, actual.Count);
		}

		/// <summary>
		/// Scenario: Test "GetCompanyNetPromoterScore" method for the company net promoter score details with null..
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
		[TestMethod]
		public void GetCompanyNetPromoterScoreWithNullTest()
		{
			//Arrange
			var request = new NpsDashboardRequest
			{
				UserId = 2,
				CompanyId = 2,
				StartDate = new DateTime(2019, 10, 08, 00, 00, 00),
				EndDate = new DateTime(2019, 11, 09, 00, 00, 00)
			};
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
			_mockNpsCampaignStatisticProvider.Setup(x => x.GetCompanyNetPromoterScore(It.IsAny<NpsDashboardRequest>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });

			//Act
			var actual = _target.GetCompanyNetPromoterScore(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(0, actual.Count);
		}

		/// <summary>
		/// Scenario: Test the company net promoter score without company identifier.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetCompanyNetPromoterScoreWithoutCompanyIdTest()
		{
			//Arrange
			var request = new NpsDashboardRequest
			{
				UserId = 2,
				StartDate = new DateTime(2019, 10, 08, 00, 00, 00),
				EndDate = new DateTime(2019, 11, 09, 00, 00, 00)
			};
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });

			//Act
			var actual = _target.GetCompanyNetPromoterScore(request);

			// Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(0, actual.Count);
		}

		/// <summary>
		/// Scenario: Test method for verifying nullable. 
		/// Expectation: Result should not be null and response as expected.
		///</summary>
		[TestMethod]
		public void GetNetPromoterScoreChartDataNullTest()
		{
			//Act
			var actual = _target.GetNetPromoterScoreChartData(null);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsFalse(actual.IsResponse);
			Assert.AreEqual(0, actual.Detractors.Count);
			Assert.AreEqual(0, actual.Impressions.Count);
			Assert.AreEqual(0, actual.Passives.Count);
			Assert.AreEqual(0, actual.Promoters.Count);
			Assert.AreEqual(0, actual.Responses.Count);
			Assert.AreEqual(0, actual.Scores.Count);
			Assert.AreEqual(0, actual.Years.Count);
			Assert.AreEqual(0, actual.TotalScore.Count);
		}

		/// <summary>
		/// Scenario: Test "GetNetPromoterScoreChartData" method for get month wise the NPS data to represent chart.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetNetPromoterScoreChartDataTest()
		{
			//Arrange
			var request = new NpsDashboardRequest
			{
				UserId = 2,
				ReportPeriod = ReportPeriod.Month,
				StartDate = new DateTime(2019, 10, 01, 00, 00, 00),
				EndDate = new DateTime(2019, 10, 31, 00, 00, 00)
			};
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
			_mockNpsQueryGenerator.Setup(x => x.GenerateReportPeriod(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>())).Returns(GeneratedQueryMonthlyNetPromoterScoreChartsData);
			_mockNpsCampaignStatisticProvider.Setup(x => x.GetNetPromoterScoreChartData(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>())).Returns(NetPromoterScoreChartsResponseForMonthData);

			//Act
			var actual = _target.GetNetPromoterScoreChartData(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.IsResponse);
			Assert.AreEqual(NetPromoterScoreChartsResponseForMonth.Detractors.ElementAt(0), actual.Detractors.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForMonth.Impressions.ElementAt(0), actual.Impressions.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForMonth.Passives.ElementAt(0), actual.Passives.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForMonth.Promoters.ElementAt(0), actual.Promoters.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForMonth.Responses.ElementAt(0), actual.Responses.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForMonth.Scores.ElementAt(0), actual.Scores.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForMonth.Years.ElementAt(0), actual.Years.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForMonth.TotalScore.ElementAt(0), actual.TotalScore.ElementAt(0));
		}

		/// <summary>
		/// Scenario: Test "GetNetPromoterScoreChartData" method for get quarter wise the NPS data to represent chart.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetNetPromoterScoreChartDataForQuarterTest()
		{
			//Arrange
			var request = new NpsDashboardRequest
			{
				UserId = 2,
				ReportPeriod = ReportPeriod.Quarter,
				StartDate = new DateTime(2019, 10, 01, 00, 00, 00),
				EndDate = new DateTime(2019, 10, 31, 00, 00, 00)
			};
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
			_mockNpsQueryGenerator.Setup(x => x.GenerateReportPeriod(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>())).Returns(GeneratedQueryQuarterlyNetPromoterScoreChartsData);
			_mockNpsCampaignStatisticProvider.Setup(x => x.GetNetPromoterScoreChartData(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>())).Returns(NetPromoterScoreChartsDataForQuarterData);

			//Act
			var actual = _target.GetNetPromoterScoreChartData(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.IsResponse);
			Assert.AreEqual(NetPromoterScoreChartsResponseForQuarter.Detractors.ElementAt(0), actual.Detractors.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForQuarter.Impressions.ElementAt(0), actual.Impressions.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForQuarter.Passives.ElementAt(0), actual.Passives.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForQuarter.Promoters.ElementAt(0), actual.Promoters.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForQuarter.Responses.ElementAt(0), actual.Responses.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForQuarter.Scores.ElementAt(0), actual.Scores.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForQuarter.TotalScore.ElementAt(0), actual.TotalScore.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForQuarter.Years.ElementAt(0), actual.Years.ElementAt(0));
		}

		/// <summary>
		/// Scenario: Test "GetNetPromoterScoreChartData" method for get year wise the NPS data to represent chart.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetNetPromoterScoreChartDataForYearTest()
		{
			//Arrange
			var request = new NpsDashboardRequest
			{
				UserId = 2,
				ReportPeriod = ReportPeriod.Year,
				StartDate = new DateTime(2019, 10, 01, 00, 00, 00),
				EndDate = new DateTime(2019, 10, 31, 00, 00, 00)
			};
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
			_mockNpsQueryGenerator.Setup(x => x.GenerateReportPeriod(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>())).Returns(GeneratedQueryYearlyNetPromoterScoreChartsData);
			_mockNpsCampaignStatisticProvider.Setup(x => x.GetNetPromoterScoreChartData(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>())).Returns(NetPromoterScoreChartsResponseForYearData);

			//Act
			var actual = _target.GetNetPromoterScoreChartData(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.IsResponse);
			Assert.AreEqual(NetPromoterScoreChartsResponseForYear.Detractors.ElementAt(0), actual.Detractors.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYear.Impressions.ElementAt(0), actual.Impressions.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYear.Passives.ElementAt(0), actual.Passives.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYear.Promoters.ElementAt(0), actual.Promoters.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYear.Responses.ElementAt(0), actual.Responses.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYear.Scores.ElementAt(0), actual.Scores.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYear.TotalScore.ElementAt(0), actual.TotalScore.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYear.Years.ElementAt(0), actual.Years.ElementAt(0));
		}

		/// <summary>
		/// Scenario: Test "GetNetPromoterScoreChartData" method for get year wise with company tag the NPS data to represent chart.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetNetPromoterScoreChartDataWithCompanyTest()
		{
			//Arrange
			var request = new NpsDashboardRequest
			{
				UserId = 2,
				CompanyId = 2,
				ReportPeriod = ReportPeriod.Year,
				StartDate = new DateTime(2019, 10, 01, 00, 00, 00),
				EndDate = new DateTime(2019, 10, 31, 00, 00, 00)
			};
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
			_mockNpsQueryGenerator.Setup(x => x.GenerateReportPeriod(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>())).Returns(NetPromoterScoreChartsDataForYearWithCompanyQuery);
			_mockNpsCampaignStatisticProvider.Setup(x => x.GetNetPromoterScoreChartData(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>())).Returns(NetPromoterScoreChartsResponseForYearWithCompanyData);

			//Act
			var actual = _target.GetNetPromoterScoreChartData(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.IsResponse);
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.Detractors.ElementAt(0), actual.Detractors.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.Impressions.ElementAt(0), actual.Impressions.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.Passives.ElementAt(0), actual.Passives.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.Promoters.ElementAt(0), actual.Promoters.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.Responses.ElementAt(0), actual.Responses.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.Scores.ElementAt(0), actual.Scores.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.Years.ElementAt(0), actual.Years.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.TotalScore.ElementAt(0), actual.TotalScore.ElementAt(0));
		}

		/// <summary>
		/// Scenario: Test "GetNetPromoterScoreChartData" method when user has selected company or segment for data but there is no company have unique key. 
		/// Expectation: Result should be match with expected result. 
		///</summary>
		[TestMethod]
		public void GetNetPromoterScoreChartDataWithEmptyQueryTest()
		{
			//Arrange
			var request = new NpsDashboardRequest
			{
				UserId = 2,
				CompanyId = 10,
				ReportPeriod = ReportPeriod.Year,
				StartDate = new DateTime(2019, 10, 01, 00, 00, 00),
				EndDate = new DateTime(2019, 10, 31, 00, 00, 00)
			};
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });

			//Act
			var actual = _target.GetNetPromoterScoreChartData(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsFalse(actual.IsResponse);
			Assert.AreEqual(0, actual.Detractors.Count);
			Assert.AreEqual(0, actual.Impressions.Count);
			Assert.AreEqual(0, actual.Passives.Count);
			Assert.AreEqual(0, actual.Promoters.Count);
			Assert.AreEqual(0, actual.Responses.Count);
		}

		/// <summary>
		/// Scenario: Test "GetNetPromoterScoreChartData" method for get the NPS data to represent chart With company admin role and allow nps dashboard.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetNetPromoterScoreChartDataWithCompanyAdminTest()
		{
			//Arrange
			var request = new NpsDashboardRequest
			{
				UserId = 202,
				CompanyId = 12,
				ReportPeriod = ReportPeriod.Year,
				StartDate = new DateTime(2019, 10, 01, 00, 00, 00),
				EndDate = new DateTime(2019, 10, 31, 00, 00, 00)
			};
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.CompanyAdministrator });
			_mockCompanyListProvider.Setup(x => x.IsAllowNpsDashboardToCompanyAdmin(It.IsAny<int>())).Returns(true);
			_mockNpsQueryGenerator.Setup(x => x.GenerateReportPeriod(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>())).Returns(NetPromoterScoreChartsDataForYearWithCompanyQuery);
			_mockNpsCampaignStatisticProvider.Setup(x => x.GetNetPromoterScoreChartData(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>())).Returns(NetPromoterScoreChartsResponseForYearWithCompanyData);

			//Act
			var actual = _target.GetNetPromoterScoreChartData(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.IsResponse);
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.Detractors.ElementAt(0), actual.Detractors.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.Impressions.ElementAt(0), actual.Impressions.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.Passives.ElementAt(0), actual.Passives.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.Promoters.ElementAt(0), actual.Promoters.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.Responses.ElementAt(0), actual.Responses.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.Scores.ElementAt(0), actual.Scores.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.Years.ElementAt(0), actual.Years.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.TotalScore.ElementAt(0), actual.TotalScore.ElementAt(0));
		}

		/// <summary>
		/// Scenario: Test "GetNetPromoterScoreChartData" method for get the NPS data to represent chart With company admin role and disallow nps dashboard.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		[TestMethod]
		public void GetNetPromoterScoreChartDataWithDisallowNpsDashboardToCompanyAdminTest()
		{
			//Arrange
			var request = new NpsDashboardRequest { UserId = 1202, CompanyId = 102 };
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.CompanyAdministrator });
			_mockCompanyListProvider.Setup(x => x.IsAllowNpsDashboardToCompanyAdmin(It.IsAny<int>())).Returns(false);

			//Act
			var actual = _target.GetNetPromoterScoreChartData(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsFalse(actual.IsResponse);
		}

		/// <summary>
		/// Scenario: Test "GetNetPromoterScoreChartData" method for get the NPS data to represent chart with week report period.
		/// Expectation: Result should not be null and response with empty dictionary.
		/// </summary>
		[TestMethod]
		public void GetNetPromoterScoreChartDataWithWeekReportPeriodTest()
		{
			//Arrange
			var request = new NpsDashboardRequest { ReportPeriod = ReportPeriod.Week, UserId = 1202, CompanyId = 102 };
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.CompanyAdministrator });
			_mockCompanyListProvider.Setup(x => x.IsAllowNpsDashboardToCompanyAdmin(It.IsAny<int>())).Returns(true);
			_mockNpsQueryGenerator.Setup(x => x.GenerateReportPeriod(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>())).Returns(new List<DatePeriod>());

			//Act
			var actual = _target.GetNetPromoterScoreChartData(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsFalse(actual.IsResponse);
		}

		/// <summary>
		/// Scenario: Test "GetNetPromoterScoreChartData" method when user has selected segment for data but there are not companies in selected customer segment.
		/// Expectation: Result should be match with expected result. 
		///</summary>
		[TestMethod]
		public void GetNetPromoterScoreChartDataWithSelectedCustomerSegmentHaveNoDataTest()
		{
			//Arrange
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
			_mockCompanyListProvider.Setup(x => x.IsAllowNpsDashboardToCompanyAdmin(It.IsAny<int>())).Returns(true);
			_mockCompanyListProvider.Setup(x => x.GetCompanyIdsByCustomerSegmentId(It.IsAny<long>())).Returns(new List<int>());

			//Act
			var actual = _target.GetNetPromoterScoreChartData(new NpsDashboardRequest { UserId = 2, CustomerSegmentId = 12, ReportPeriod = ReportPeriod.Month, StartDate = new DateTime(2019, 10, 01, 10, 39, 14), EndDate = new DateTime(2019, 10, 19, 10, 39, 14) });

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsFalse(actual.IsResponse);
		}

		/// <summary>
		/// Scenario: Test "GetNetPromoterScoreChartData" method for get the NPS data to represent chart With customer segment id nps dashboard.
		/// Expectation: Result should not be null and response as expected.
		/// </summary>
		[TestMethod]
		public void GetNetPromoterScoreChartDataWithCustomerSegmentIdTest()
		{
			//Arrange
			var request = new NpsDashboardRequest
			{
				UserId = 202,
				CustomerSegmentId = 12,
				ReportPeriod = ReportPeriod.Year,
				StartDate = new DateTime(2019, 10, 01, 00, 00, 00),
				EndDate = new DateTime(2019, 10, 31, 00, 00, 00)
			};
			_mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
			_mockCompanyListProvider.Setup(x => x.IsAllowNpsDashboardToCompanyAdmin(It.IsAny<int>())).Returns(true);
			_mockCompanyListProvider.Setup(x => x.GetCompanyIdsByCustomerSegmentId(It.IsAny<long>())).Returns(new List<int> { 742 });
			_mockNpsQueryGenerator.Setup(x => x.GenerateReportPeriod(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>())).Returns(NetPromoterScoreChartsDataForYearWithCompanyQuery);
			_mockNpsCampaignStatisticProvider.Setup(x => x.GetNetPromoterScoreChartData(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>())).Returns(NetPromoterScoreChartsResponseForYearWithCompanyData);

			//Act
			var actual = _target.GetNetPromoterScoreChartData(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.IsResponse);
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.Detractors.ElementAt(0), actual.Detractors.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.Impressions.ElementAt(0), actual.Impressions.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.Passives.ElementAt(0), actual.Passives.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.Promoters.ElementAt(0), actual.Promoters.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.Responses.ElementAt(0), actual.Responses.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.Scores.ElementAt(0), actual.Scores.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.Years.ElementAt(0), actual.Years.ElementAt(0));
			Assert.AreEqual(NetPromoterScoreChartsResponseForYearWithCompany.TotalScore.ElementAt(0), actual.TotalScore.ElementAt(0));
		}

		#endregion

		#region Testdata

		/// <summary>
		/// Gets the get user campaign data with company.
		/// </summary>
		/// <value>
		/// The get user campaign data with company.
		/// </value>
		private static ICollection<CampaignData> GetUserCampaignDataWithCompany => new List<CampaignData>
		{
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 16, 17, 39, 14),
				Comment = "l",
				CompanyId = 1,
				CompanyName = "Test 1",
				AllowContactToUser = false,
				ContactInfo = "test@test.com",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 5,
				Url = "https://www.legalintelligence.com/search?q=Contracting&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 14, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 10,
				Url = "https://www.legalintelligence.com/search?q=maurik%2C%20aa%202018&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.Intermediate
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 14, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language  = "nl-NL",
				Score = 0,
				Url ="https://www.legalintelligence.com/search?q=HR%2026%20februari%202016%2C%20ECLI%3ANL%3AHR%3A2016%3A340%2C%20NJ%202017%2F214%2C%20m.nt.%20HBK&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.Mature
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 14, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 7,
				Url = "https://www.legalintelligence.com/search?q=asser%207-I&sort=RELEVANCE_DESC",
				UserId = 1,
				UserName = "Test User",
				UsageType = NpsUsageType.First
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 13, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 7,
				Url = "https://www.legalintelligence.com/search?q=wet%20oneerlijke%20handelspraktijken%20landbouw%20en%20voedselvoorzieningen&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 11, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-nl",
				Score = 10,
				Url = "https://www.legalintelligence.com/search?q=ORAC&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 8, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 6,
				Url = "https://www.legalintelligence.com/search?q=Stichting%20bevordering%20kwaliteit%20leefomgeving%20Schiphol&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 3, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 8,
				Url = "https://www.legalintelligence.com/search?q=de%20ondernemingsraad&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			}
		};

		/// <summary>
		/// Gets the get user campaign data.
		/// </summary>
		/// <value>
		/// The get user campaign data.
		/// </value>
		private static ICollection<CampaignData> GetUserCampaignData => new List<CampaignData>
		{
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 18, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 10,
				Url = "https://www.legalintelligence.com/search?q=Invordering%20dwangsom&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 18, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 8,
				Url = "https://www.legalintelligence.com/search?q=richtlijn%202019%2F770&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.Intermediate

			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 18, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 8,
				Url = "https://www.legalintelligence.com/search?q=euthanasie&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.Mature
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 18, 17, 39, 14),
				Comment = "1",
				CompanyId = 1,
				CompanyName = "Test 1",
				AllowContactToUser = false,
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 9,
				Url = "https://www.legalintelligence.com/search?q=kinderopvangtoeslag%20terugvordering&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 17, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 8,
				Url = "https://www.legalintelligence.com/search?q=fonogrammenproducentendeel&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 17, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "en-US",
				Score = 7,
				Url = "https://www.legalintelligence.com/search?q=overschrijding%20redelijke%20termijn&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 16, 17, 39, 14),
				Comment = ".",
				CompanyId = 1,
				CompanyName = "Test 1",
				AllowContactToUser = false,
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 5,
				Url = "https://www.legalintelligence.com/search?q=Pfas&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 16, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 8,
				Url = "https://www.legalintelligence.com/search?q=TAP%202017&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 16, 17, 39, 14),
				Comment = "l",
				CompanyId = 1,
				CompanyName = "Test 1",
				AllowContactToUser = false,
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 5,
				Url = "https://www.legalintelligence.com/search?q=Contracting&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 15, 17, 39, 14),
				Comment = "Ideale zoekmachine voor alle juridische vragen.",
				CompanyId = 1,
				CompanyName = "Test 1",
				AllowContactToUser = false,
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 7,
				Url = "https://www.legalintelligence.com/search?q=verhuiskosten%20letselschade&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 15, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 8,
				Url = "https://www.legalintelligence.com/search?q=voorvraag%20voorwaardelijk%20290&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 14, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 10,
				Url = "https://www.legalintelligence.com/search?q=maurik%2C%20aa%202018&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 14, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 0,
				Url = "https://www.legalintelligence.com/search?q=HR%2026%20februari%202016%2C%20ECLI%3ANL%3AHR%3A2016%3A340%2C%20NJ%202017%2F214%2C%20m.nt.%20HBK&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 14, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 7,
				Url = "https://www.legalintelligence.com/search?q=asser%207-I&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 13, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 7,
				Url = "https://www.legalintelligence.com/search?q=wet%20oneerlijke%20handelspraktijken%20landbouw%20en%20voedselvoorzieningen&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 12, 17, 39, 14),
				Comment = "overzichtelijk",
				CompanyId = 1,
				CompanyName = "Test 1",
				AllowContactToUser = false,
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 10,
				Url = "https://www.legalintelligence.com/search?q=woonbond&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 11, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-nl",
				Score = 10,
				Url = "https://www.legalintelligence.com/search?q=ORAC&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 09, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-nl",
				Score = 8,
				Url = "https://www.legalintelligence.com/search?q=DSM%20richtlijn&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			},
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 09, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "be",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "en-US",
				Score = 7,
				Url = "https://www.legalintelligence.com/search?q=Merkenrecht&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			}
			,
			new CampaignData
			{
				AddedDate = new DateTime(2019, 10, 09, 17, 39, 14),
				CompanyId = 1,
				CompanyName = "Test 1",
				Country = "nl",
				DateAdded = new DateTime(2020, 3, 11, 17, 39, 14),
				Language = "nl-NL",
				Score = 8,
				Url = "https://www.legalintelligence.com/search?q=datumstempel%20vergeten%20beschikking%20%20&sort=RELEVANCE_DESC",
				UsageType = NpsUsageType.First
			}
		};

		/// <summary>
		/// Gets the general statistics with company admin data.
		/// </summary>
		/// <value>
		/// The general statistics with company admin data.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
		private static DataSet GeneralStatisticsWithCompanyAdminData
		{
			get
			{
				var generalStatistics = new DataSet { Locale = CultureInfo.InvariantCulture };
				var dataTable1 = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
				dataTable1.Clear();
				dataTable1.Columns.Add("Promoters", typeof(int));
				dataTable1.Columns.Add("Detractors", typeof(int));
				dataTable1.Columns.Add("Passives", typeof(int));
				dataTable1.Columns.Add("Impressions", typeof(int));
				dataTable1.Columns.Add("Responses", typeof(int));
				var dataRow = dataTable1.NewRow();
				dataRow["Promoters"] = 114;
				dataRow["Detractors"] = 22;
				dataRow["Passives"] = 118;
				dataRow["Impressions"] = 3246;
				dataRow["Responses"] = 317;
				dataTable1.Rows.Add(dataRow);
				generalStatistics.Tables.Add(dataTable1);
				var dataTable2 = new DataTable("Table2") { Locale = CultureInfo.InvariantCulture };
				dataTable2.Clear();
				dataTable2.Columns.Add("Promoters", typeof(int));
				dataTable2.Columns.Add("Detractors", typeof(int));
				dataTable2.Columns.Add("Passives", typeof(int));
				dataTable2.Columns.Add("Impressions", typeof(int));
				dataTable2.Columns.Add("Responses", typeof(int));
				var dataRow2 = dataTable2.NewRow();
				dataRow2["Promoters"] = 0;
				dataRow2["Detractors"] = 0;
				dataRow2["Passives"] = 0;
				dataRow2["Impressions"] = 8;
				dataRow2["Responses"] = 0;
				dataTable2.Rows.Add(dataRow2);
				generalStatistics.Tables.Add(dataTable2);
				var dataTable3 = new DataTable("Table3") { Locale = CultureInfo.InvariantCulture };
				dataTable3.Clear();
				dataTable3.Columns.Add("Promoters", typeof(int));
				dataTable3.Columns.Add("Detractors", typeof(int));
				dataTable3.Columns.Add("Passives", typeof(int));
				dataTable3.Columns.Add("Impressions", typeof(int));
				dataTable3.Columns.Add("Responses", typeof(int));
				var dataRow3 = dataTable3.NewRow();
				dataRow3["Promoters"] = 2;
				dataRow3["Detractors"] = 3;
				dataRow3["Passives"] = 0;
				dataRow3["Impressions"] = 63;
				dataRow3["Responses"] = 5;
				dataTable3.Rows.Add(dataRow3);
				generalStatistics.Tables.Add(dataTable3);
				var dataTable4 = new DataTable("Table4") { Locale = CultureInfo.InvariantCulture };
				dataTable4.Clear();
				dataTable4.Columns.Add("Promoters", typeof(int));
				dataTable4.Columns.Add("Detractors", typeof(int));
				dataTable4.Columns.Add("Passives", typeof(int));
				dataTable4.Columns.Add("Impressions", typeof(int));
				dataTable4.Columns.Add("Responses", typeof(int));
				var dataRow4 = dataTable4.NewRow();
				dataRow4["Promoters"] = 8;
				dataRow4["Detractors"] = 7;
				dataRow4["Passives"] = 4;
				dataRow4["Impressions"] = 233;
				dataRow4["Responses"] = 19;
				dataTable4.Rows.Add(dataRow4);
				generalStatistics.Tables.Add(dataTable4);
				var dataTable5 = new DataTable("Table5") { Locale = CultureInfo.InvariantCulture };
				dataTable5.Clear();
				dataTable5.Columns.Add("Promoters", typeof(int));
				dataTable5.Columns.Add("Detractors", typeof(int));
				dataTable5.Columns.Add("Passives", typeof(int));
				dataTable5.Columns.Add("Impressions", typeof(int));
				dataTable5.Columns.Add("Responses", typeof(int));
				var dataRow5 = dataTable5.NewRow();
				dataRow5["Promoters"] = 3;
				dataRow5["Detractors"] = 0;
				dataRow5["Passives"] = 8;
				dataRow5["Impressions"] = 158;
				dataRow5["Responses"] = 11;
				dataTable5.Rows.Add(dataRow5);
				generalStatistics.Tables.Add(dataTable5);
				var dataTable6 = new DataTable("Table6") { Locale = CultureInfo.InvariantCulture };
				dataTable6.Clear();
				dataTable6.Columns.Add("Promoters", typeof(int));
				dataTable6.Columns.Add("Detractors", typeof(int));
				dataTable6.Columns.Add("Passives", typeof(int));
				dataTable6.Columns.Add("Impressions", typeof(int));
				dataTable6.Columns.Add("Responses", typeof(int));
				var dataRow6 = dataTable6.NewRow();
				dataRow6["Promoters"] = 14;
				dataRow6["Detractors"] = 7;
				dataRow6["Passives"] = 21;
				dataRow6["Impressions"] = 540;
				dataRow6["Responses"] = 42;
				dataTable6.Rows.Add(dataRow6);
				generalStatistics.Tables.Add(dataTable6);
				return generalStatistics;
			}
		}

		/// <summary>
		/// Gets the general statistics data.
		/// </summary>
		/// <value>
		/// The general statistics data.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
		private static DataSet GeneralStatisticsData
		{
			get
			{
				var generalStatistics = new DataSet { Locale = CultureInfo.InvariantCulture };
				var dataTable1 = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
				dataTable1.Clear();
				dataTable1.Columns.Add("Promoters", typeof(int));
				dataTable1.Columns.Add("Detractors", typeof(int));
				dataTable1.Columns.Add("Passives", typeof(int));
				dataTable1.Columns.Add("Impressions", typeof(int));
				dataTable1.Columns.Add("Responses", typeof(int));
				var dataRow = dataTable1.NewRow();
				dataRow["Promoters"] = 114;
				dataRow["Detractors"] = 22;
				dataRow["Passives"] = 118;
				dataRow["Impressions"] = 3246;
				dataRow["Responses"] = 317;
				dataTable1.Rows.Add(dataRow);
				generalStatistics.Tables.Add(dataTable1);
				var dataTable2 = new DataTable("Table2") { Locale = CultureInfo.InvariantCulture };
				dataTable2.Clear();
				dataTable2.Columns.Add("Promoters", typeof(int));
				dataTable2.Columns.Add("Detractors", typeof(int));
				dataTable2.Columns.Add("Passives", typeof(int));
				dataTable2.Columns.Add("Impressions", typeof(int));
				dataTable2.Columns.Add("Responses", typeof(int));
				var dataRow2 = dataTable2.NewRow();
				dataRow2["Promoters"] = 3;
				dataRow2["Detractors"] = 0;
				dataRow2["Passives"] = 8;
				dataRow2["Impressions"] = 158;
				dataRow2["Responses"] = 11;
				dataTable2.Rows.Add(dataRow2);
				generalStatistics.Tables.Add(dataTable2);
				var dataTable3 = new DataTable("Table3") { Locale = CultureInfo.InvariantCulture };
				dataTable3.Clear();
				dataTable3.Columns.Add("Promoters", typeof(int));
				dataTable3.Columns.Add("Detractors", typeof(int));
				dataTable3.Columns.Add("Passives", typeof(int));
				dataTable3.Columns.Add("Impressions", typeof(int));
				dataTable3.Columns.Add("Responses", typeof(int));
				var dataRow3 = dataTable3.NewRow();
				dataRow3["Promoters"] = 14;
				dataRow3["Detractors"] = 7;
				dataRow3["Passives"] = 21;
				dataRow3["Impressions"] = 540;
				dataRow3["Responses"] = 42;
				dataTable3.Rows.Add(dataRow3);
				generalStatistics.Tables.Add(dataTable3);
				return generalStatistics;
			}
		}

		/// <summary>
		/// Gets the general statistic with company data.
		/// </summary>
		/// <value>
		/// The general statistic with company data.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
		private static DataSet GeneralStatisticWithCompanyData
		{
			get
			{
				var generalStatistics = new DataSet { Locale = CultureInfo.InvariantCulture };
				var dataTable1 = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
				dataTable1.Clear();
				dataTable1.Columns.Add("Promoters", typeof(int));
				dataTable1.Columns.Add("Detractors", typeof(int));
				dataTable1.Columns.Add("Passives", typeof(int));
				dataTable1.Columns.Add("Impressions", typeof(int));
				dataTable1.Columns.Add("Responses", typeof(int));
				var dataRow = dataTable1.NewRow();
				dataRow["Promoters"] = 40;
				dataRow["Detractors"] = 9;
				dataRow["Passives"] = 52;
				dataRow["Impressions"] = 1168;
				dataRow["Responses"] = 101;
				dataTable1.Rows.Add(dataRow);
				generalStatistics.Tables.Add(dataTable1);
				var dataTable2 = new DataTable("Table2") { Locale = CultureInfo.InvariantCulture };
				dataTable2.Clear();
				dataTable2.Columns.Add("Promoters", typeof(int));
				dataTable2.Columns.Add("Detractors", typeof(int));
				dataTable2.Columns.Add("Passives", typeof(int));
				dataTable2.Columns.Add("Impressions", typeof(int));
				dataTable2.Columns.Add("Responses", typeof(int));
				var dataRow2 = dataTable2.NewRow();
				dataRow2["Promoters"] = 2;
				dataRow2["Detractors"] = 0;
				dataRow2["Passives"] = 8;
				dataRow2["Impressions"] = 125;
				dataRow2["Responses"] = 10;
				dataTable2.Rows.Add(dataRow2);
				generalStatistics.Tables.Add(dataTable2);
				var dataTable3 = new DataTable("Table3") { Locale = CultureInfo.InvariantCulture };
				dataTable3.Clear();
				dataTable3.Columns.Add("Promoters", typeof(int));
				dataTable3.Columns.Add("Detractors", typeof(int));
				dataTable3.Columns.Add("Passives", typeof(int));
				dataTable3.Columns.Add("Impressions", typeof(int));
				dataTable3.Columns.Add("Responses", typeof(int));
				var dataRow3 = dataTable3.NewRow();
				dataRow3["Promoters"] = 11;
				dataRow3["Detractors"] = 3;
				dataRow3["Passives"] = 17;
				dataRow3["Impressions"] = 320;
				dataRow3["Responses"] = 31;
				dataTable3.Rows.Add(dataRow3);
				generalStatistics.Tables.Add(dataTable3);
				return generalStatistics;
			}
		}

		/// <summary>
		/// Gets the general statistic with customer segment data.
		/// </summary>
		/// <value>
		/// The general statistic with customer segment data.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
		private static DataSet GeneralStatisticWithCustomerSegmentData
		{
			get
			{
				var generalStatistics = new DataSet { Locale = CultureInfo.InvariantCulture };
				var dataTable1 = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
				dataTable1.Clear();
				dataTable1.Columns.Add("Promoters", typeof(int));
				dataTable1.Columns.Add("Detractors", typeof(int));
				dataTable1.Columns.Add("Passives", typeof(int));
				dataTable1.Columns.Add("Impressions", typeof(int));
				dataTable1.Columns.Add("Responses", typeof(int));
				var dataRow = dataTable1.NewRow();
				dataRow["Promoters"] = 56;
				dataRow["Detractors"] = 11;
				dataRow["Passives"] = 73;
				dataRow["Impressions"] = 1655;
				dataRow["Responses"] = 140;
				dataTable1.Rows.Add(dataRow);
				generalStatistics.Tables.Add(dataTable1);
				var dataTable2 = new DataTable("Table2") { Locale = CultureInfo.InvariantCulture };
				dataTable2.Clear();
				dataTable2.Columns.Add("Promoters", typeof(int));
				dataTable2.Columns.Add("Detractors", typeof(int));
				dataTable2.Columns.Add("Passives", typeof(int));
				dataTable2.Columns.Add("Impressions", typeof(int));
				dataTable2.Columns.Add("Responses", typeof(int));
				var dataRow2 = dataTable2.NewRow();
				dataRow2["Promoters"] = 3;
				dataRow2["Detractors"] = 0;
				dataRow2["Passives"] = 8;
				dataRow2["Impressions"] = 150;
				dataRow2["Responses"] = 11;
				dataTable2.Rows.Add(dataRow2);
				generalStatistics.Tables.Add(dataTable2);
				var dataTable3 = new DataTable("Table3") { Locale = CultureInfo.InvariantCulture };
				dataTable3.Clear();
				dataTable3.Columns.Add("Promoters", typeof(int));
				dataTable3.Columns.Add("Detractors", typeof(int));
				dataTable3.Columns.Add("Passives", typeof(int));
				dataTable3.Columns.Add("Impressions", typeof(int));
				dataTable3.Columns.Add("Responses", typeof(int));
				var dataRow3 = dataTable3.NewRow();
				dataRow3["Promoters"] = 12;
				dataRow3["Detractors"] = 4;
				dataRow3["Passives"] = 21;
				dataRow3["Impressions"] = 477;
				dataRow3["Responses"] = 37;
				dataTable3.Rows.Add(dataRow3);
				generalStatistics.Tables.Add(dataTable3);
				return generalStatistics;
			}
		}

		/// <summary>
		/// Gets the company net promoter score data.
		/// </summary>
		/// <value>
		/// The company net promoter score data.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
		private static DataSet CompanyNetPromoterScoreData
		{
			get
			{
				var companyNetPromoterScore = new DataSet { Locale = CultureInfo.InvariantCulture };
				var dataTable1 = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
				dataTable1.Clear();
				dataTable1.Columns.Add("Promoters", typeof(int));
				dataTable1.Columns.Add("Detractors", typeof(int));
				dataTable1.Columns.Add("Passives", typeof(int));
				dataTable1.Columns.Add("Impressions", typeof(int));
				dataTable1.Columns.Add("Responses", typeof(int));
				var dataRow = dataTable1.NewRow();
				dataRow["Promoters"] = 111;
				dataRow["Detractors"] = 22;
				dataRow["Passives"] = 110;
				dataRow["Impressions"] = 3094;
				dataRow["Responses"] = 306;
				dataTable1.Rows.Add(dataRow);
				companyNetPromoterScore.Tables.Add(dataTable1);
				return companyNetPromoterScore;
			}
		}

		/// <summary>
		/// Gets the company net promoter scores.
		/// </summary>
		/// <value>
		/// The company net promoter scores.
		/// </value>
		private static ICollection<CompanyNetPromoterScoreData> CompanyNetPromoterScore => new List<CompanyNetPromoterScoreData>
		{
			new CompanyNetPromoterScoreData { CompanyName = "Moon Company", Detractors = 22, Impressions = 3094, Passives = 110, Promoters = 111 , Responses = 306   , Score = 29}
		};

		/// <summary>
		/// Gets the generated query monthly net promoter score charts data.
		/// </summary>
		/// <value>
		/// The generated query monthly net promoter score charts data.
		/// </value>
		private static ICollection<DatePeriod> GeneratedQueryMonthlyNetPromoterScoreChartsData => new List<DatePeriod>
		{
			new DatePeriod {StartDate = new DateTime(2019, 10, 01, 00, 00, 00), EndDate = new DateTime(2019, 10, 31, 00, 00, 00), DisplayReportPeriod = "2019-10"}
		};

		/// <summary>
		/// Gets the net promoter score charts response for month data.
		/// </summary>
		/// <value>
		/// The net promoter score charts response for month data.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
		private static DataSet NetPromoterScoreChartsResponseForMonthData
		{
			get
			{
				var netPromoterScoreChartsResponseForMonth = new DataSet { Locale = CultureInfo.InvariantCulture };
				var dataTable1 = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
				dataTable1.Clear();
				dataTable1.Columns.Add("ReportPeriod", typeof(string));
				dataTable1.Columns.Add("Promoters", typeof(int));
				dataTable1.Columns.Add("Detractors", typeof(int));
				dataTable1.Columns.Add("Passives", typeof(int));
				dataTable1.Columns.Add("Impressions", typeof(int));
				dataTable1.Columns.Add("Responses", typeof(int));
				var dataRow = dataTable1.NewRow();
				dataRow["ReportPeriod"] = "2019-10";
				dataRow["Promoters"] = 8;
				dataRow["Detractors"] = 6;
				dataRow["Passives"] = 15;
				dataRow["Impressions"] = 294;
				dataRow["Responses"] = 29;
				dataTable1.Rows.Add(dataRow);
				netPromoterScoreChartsResponseForMonth.Tables.Add(dataTable1);
				return netPromoterScoreChartsResponseForMonth;
			}
		}

		/// <summary>
		/// Gets the net promoter score charts response for month.
		/// </summary>
		/// <value>
		/// The net promoter score charts response for month.
		/// </value>
		private static NetPromoterScoreChartResponse NetPromoterScoreChartsResponseForMonth => new NetPromoterScoreChartResponse
		{
			Detractors = { 6 },
			Impressions = { 294 },
			Passives = { 15 },
			Promoters = { 8 },
			Responses = { 29 },
			Scores = { 7 },
			TotalScore = { 29 },
			Years = { "2019-10" },
			ReportPeriodType = "ReportPeriod_Month"
		};

		/// <summary>
		/// Gets the generated query quarterly net promoter score charts data.
		/// </summary>
		/// <value>
		/// The generated query quarterly net promoter score charts data.
		/// </value>
		private static ICollection<DatePeriod> GeneratedQueryQuarterlyNetPromoterScoreChartsData => new List<DatePeriod>
		{
			new DatePeriod {StartDate = new DateTime(2019, 10, 01, 00, 00, 00),EndDate = new DateTime(2019, 10, 31, 00, 00, 00), DisplayReportPeriod = "2019-04"}
		};

		/// <summary>
		/// Gets the net promoter score charts data for quarter data.
		/// </summary>
		/// <value>
		/// The net promoter score charts data for quarter data.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
		private static DataSet NetPromoterScoreChartsDataForQuarterData
		{
			get
			{
				var netPromoterScoreChartsResponseForQuarter = new DataSet { Locale = CultureInfo.InvariantCulture };
				var dataTable1 = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
				dataTable1.Clear();
				dataTable1.Columns.Add("ReportPeriod", typeof(string));
				dataTable1.Columns.Add("Promoters", typeof(int));
				dataTable1.Columns.Add("Detractors", typeof(int));
				dataTable1.Columns.Add("Passives", typeof(int));
				dataTable1.Columns.Add("Impressions", typeof(int));
				dataTable1.Columns.Add("Responses", typeof(int));
				var dataRow = dataTable1.NewRow();
				dataRow["ReportPeriod"] = "2019-04";
				dataRow["Promoters"] = 8;
				dataRow["Detractors"] = 6;
				dataRow["Passives"] = 15;
				dataRow["Impressions"] = 294;
				dataRow["Responses"] = 29;
				dataTable1.Rows.Add(dataRow);
				netPromoterScoreChartsResponseForQuarter.Tables.Add(dataTable1);
				return netPromoterScoreChartsResponseForQuarter;
			}
		}

		/// <summary>
		/// Gets the net promoter score charts response for quarter.
		/// </summary>
		/// <value>
		/// The net promoter score charts response for quarter.
		/// </value>
		private static NetPromoterScoreChartResponse NetPromoterScoreChartsResponseForQuarter => new NetPromoterScoreChartResponse
		{
			Detractors = { 6 },
			Impressions = { 294 },
			Passives = { 15 },
			Promoters = { 8 },
			Responses = { 29 },
			Scores = { 7 },
			TotalScore = { 29 },
			Years = { "2019-04" },
			ReportPeriodType = "ReportPeriod_Quarter"
		};

		/// <summary>
		/// Gets the generated query yearly net promoter score charts data.
		/// </summary>
		/// <value>
		/// The generated query yearly net promoter score charts data.
		/// </value>
		private static ICollection<DatePeriod> GeneratedQueryYearlyNetPromoterScoreChartsData => new List<DatePeriod>
		{
			 new DatePeriod {StartDate = new DateTime(2019, 10, 01, 00, 00, 00),EndDate = new DateTime(2019, 10, 31, 00, 00, 00), DisplayReportPeriod = "2019"}
		};

		/// <summary>
		/// Gets the net promoter score charts response for year data.
		/// </summary>
		/// <value>
		/// The net promoter score charts response for year data.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
		private static DataSet NetPromoterScoreChartsResponseForYearData
		{
			get
			{
				var netPromoterScoreChartsResponseForYear = new DataSet { Locale = CultureInfo.InvariantCulture };
				var dataTable1 = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
				dataTable1.Clear();
				dataTable1.Columns.Add("ReportPeriod", typeof(string));
				dataTable1.Columns.Add("Promoters", typeof(int));
				dataTable1.Columns.Add("Detractors", typeof(int));
				dataTable1.Columns.Add("Passives", typeof(int));
				dataTable1.Columns.Add("Impressions", typeof(int));
				dataTable1.Columns.Add("Responses", typeof(int));
				var dataRow = dataTable1.NewRow();
				dataRow["ReportPeriod"] = "2019";
				dataRow["Promoters"] = 2;
				dataRow["Detractors"] = 1;
				dataRow["Passives"] = 3;
				dataRow["Impressions"] = 49;
				dataRow["Responses"] = 6;
				dataTable1.Rows.Add(dataRow);
				netPromoterScoreChartsResponseForYear.Tables.Add(dataTable1);
				return netPromoterScoreChartsResponseForYear;
			}
		}

		/// <summary>
		/// Gets the net promoter score charts response for year.
		/// </summary>
		/// <value>
		/// The net promoter score charts response for year.
		/// </value>
		private static NetPromoterScoreChartResponse NetPromoterScoreChartsResponseForYear => new NetPromoterScoreChartResponse
		{
			Detractors = { 1 },
			Impressions = { 49 },
			Passives = { 3 },
			Promoters = { 2 },
			Responses = { 6 },
			Scores = { 17 },
			TotalScore = { 6 },
			Years = { "2019" },
			ReportPeriodType = "ReportPeriod_Year"
		};

		/// <summary>
		/// Gets the net promoter score charts data for year with company query.
		/// </summary>
		/// <value>
		/// The net promoter score charts data for year with company query.
		/// </value>
		private static ICollection<DatePeriod> NetPromoterScoreChartsDataForYearWithCompanyQuery => new List<DatePeriod>
		{
			new DatePeriod {StartDate = new DateTime(2019, 10, 01, 00, 00, 00),EndDate = new DateTime(2019, 10, 31, 00, 00, 00), DisplayReportPeriod = "2019"}
		};

		/// <summary>
		/// Gets the net promoter score charts response for year with company data.
		/// </summary>
		/// <value>
		/// The net promoter score charts response for year with company data.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
		private static DataSet NetPromoterScoreChartsResponseForYearWithCompanyData
		{
			get
			{
				var netPromoterScoreChartsResponseForYearWithCompany = new DataSet { Locale = CultureInfo.InvariantCulture };
				var dataTable1 = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
				dataTable1.Clear();
				dataTable1.Columns.Add("ReportPeriod", typeof(string));
				dataTable1.Columns.Add("Promoters", typeof(int));
				dataTable1.Columns.Add("Detractors", typeof(int));
				dataTable1.Columns.Add("Passives", typeof(int));
				dataTable1.Columns.Add("Impressions", typeof(int));
				dataTable1.Columns.Add("Responses", typeof(int));
				var dataRow = dataTable1.NewRow();
				dataRow["ReportPeriod"] = "2019";
				dataRow["Promoters"] = 4;
				dataRow["Detractors"] = 4;
				dataRow["Passives"] = 10;
				dataRow["Impressions"] = 178;
				dataRow["Responses"] = 18;
				dataTable1.Rows.Add(dataRow);
				netPromoterScoreChartsResponseForYearWithCompany.Tables.Add(dataTable1);
				return netPromoterScoreChartsResponseForYearWithCompany;
			}
		}

		/// <summary>
		/// Gets the net promoter score charts response for year with company.
		/// </summary>
		/// <value>
		/// The net promoter score charts response for year with company.
		/// </value>
		private static NetPromoterScoreChartResponse NetPromoterScoreChartsResponseForYearWithCompany => new NetPromoterScoreChartResponse
		{
			Detractors = { 4 },
			Impressions = { 178 },
			Passives = { 10 },
			Promoters = { 4 },
			Responses = { 18 },
			Scores = { 0 },
			TotalScore = { 18 },
			Years = { "2019" },
			ReportPeriodType = "ReportPeriod_Year"
		};

		#endregion
	}
}