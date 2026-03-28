using LI.BusinessLayer.Company;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using CompanyDetails = LI.Model.BusinessModel.Company.CompanyDetail;

namespace LI.BusinessLayer.Test.Company
{
	/// <summary>
	/// Company logger test class
	/// </summary>
	[TestClass]
	public class CompanyLoggerTest : TestBase
	{
		#region Member Variables

		/// <summary>
		/// The target
		/// </summary>
		private ICompanyLogger _target;

		/// <summary>
		/// The mock company repository
		/// </summary>
		private Mock<ICompanyRepository> _mockCompanyRepository;

		/// <summary>
		/// The mock application user repository
		/// </summary>
		private Mock<IAppUserRepository> _mockAppUserRepository;

		/// <summary>
		/// The mock sub site information
		/// </summary>
		private Mock<ISubSiteInformation> _mockSubSiteInformation;

		/// <summary>
		/// The mock logger
		/// </summary>
		private Mock<ILogger> _mockLogger;

		/// <summary>
		/// The company unit of work
		/// </summary>
		private ICompanyUnitOfWork _companyUnitOfWork;

		/// <summary>
		/// The mock publisher repository
		/// </summary>
		private Mock<IPublisherRepository> _mockPublisherRepository;

		/// <summary>
		/// The mock company language access repository
		/// </summary>
		private Mock<ICompanyLanguageAccessRepository> _mockCompanyLanguageAccessRepository;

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
		/// Initializes the test
		/// </summary>
		[TestInitialize]
		public void MyTestInitialize()
		{
			InitializeTest();
			_mockCompanyRepository = new Mock<ICompanyRepository>();
			_mockAppUserRepository = new Mock<IAppUserRepository>();
			_mockSubSiteInformation = new Mock<ISubSiteInformation>();
			_mockPublisherRepository = new Mock<IPublisherRepository>();
			_mockLogger = new Mock<ILogger>();
			_mockCompanyLanguageAccessRepository = new Mock<ICompanyLanguageAccessRepository>();
			_companyUnitOfWork = new CompanyUnitOfWork(null, _mockCompanyRepository.Object, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, _mockAppUserRepository.Object, null, null, null, null, null, null, null, null, null, null, _mockPublisherRepository.Object, null, null, null, null, null, null, null, null, null, _mockCompanyLanguageAccessRepository.Object);
			_target = new CompanyLogger(SubSiteCode.LegalIntelligence, _mockLogger.Object, _mockSubSiteInformation.Object, _companyUnitOfWork)
			{
				UiCultureCode = CultureCode.DutchNetherlands
			};
		}

		/// <summary>
		/// Clean up the test
		/// </summary>
		[TestCleanup]
		public void MyTestCleanup()
		{
			CleanupTest();
		}

		#endregion

		#region Methods

		/// <summary>
		/// Scenario: Test method to add log for multiple delete users.
		/// Expectation: The LogForMultipleDeleteUser function should call repository method from business class and log for delete multiple users.
		/// </summary>
		[TestMethod]
		public void LogForMultipleDeleteUserTest()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetUserDataForRemoveCompany(It.IsAny<List<int>>())).Returns(UsersData);
			_mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(LoggedInUserData);
			_mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns(CompanyName);
			_mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(2);
			_mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(1);
			_mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);
			_mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

			//Act
			_target.LogForMultipleDeleteUser(CompanyIds, LoggedInUserId);

			//Assert
			_mockLogger.Verify();
		}

		/// <summary>
		/// Scenario: Test method to add log for multiple delete companies.
		/// Expectation: The LogForDeleteCompanies function should call repository method from business class and log for delete multiple companies.
		/// </summary>
		[TestMethod]
		public void LogForDeleteCompaniesTest()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(LoggedInUserData);
			_mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns(CompanyName);
			_mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(2);
			_mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(1);
			_mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);
			_mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

			//Act
			_target.LogForDeleteCompanies(CompanyIds, LoggedInUserId);

			//Assert
			_mockLogger.Verify();
		}

		/// <summary>
		/// Scenario: Test method to add log for add new company.
		/// Expectation: The ChangesMadeForAddCompany function should call repository method from business class and log for add new company.
		/// </summary>
		[TestMethod]
		public void ChangesMadeForAddCompanyTest()
		{
			//Act
			var actual = _target.ChangesMadeForAddCompany(CompanyDetail);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(AddCompanyChangeMade, actual, "Add company change made string is not equal");
		}

		/// <summary>
		/// Scenario: Test method to add log for add new company.
		/// Expectation: The ChangesMadeForAddCompany function should call repository method from business class and log for add new company.
		/// </summary>
		[TestMethod]
		public void ChangesMadeForAddCompanyEmptyContractAgreementsTest()
		{
			//Act
			var actual = _target.ChangesMadeForAddCompany(CompanyDetailEmptyContractAgreements);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(AddCompanyChangeMadeForEmptyContractAgreements, actual, "Add company change made string is not equal");
		}

		/// <summary>
		/// Scenario: Test method to add log for add/update company.
		/// Expectation: The CompanyLogging function should call repository method from business class and log for add/update company.
		/// </summary>
		[TestMethod]
		public void CompanyLoggingTest()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(LoggedInUserData);
			_mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
			_mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(2);
			_mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(1);
			_mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);
			_mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
			_mockPublisherRepository.SetupSequence(x => x.GetPublisherName(It.IsAny<int>())).Returns("BJU").Returns("Kluwer");

			//Act
			_target.CompanyLogging(false, string.Empty, CompanyDetail, Company);

			//Assert
			_mockLogger.Verify();
		}

		/// <summary>
		/// Scenario: Test method to add log for add/update company.
		/// Expectation: The CompanyLogging function should call repository method from business class and log for add/upadate company.
		/// </summary>
		[TestMethod]
		public void CompanyLoggingTestForMaxUserChange()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(LoggedInUserData);
			_mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
			_mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(2);
			_mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(1);
			_mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);
			_mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

			//Act
			_target.CompanyLogging(false, string.Empty, CompanyDetail, ChangeMaxUserCompany);

			//Assert
			_mockLogger.Verify();
		}

		/// <summary>
		/// Scenario: Test method to add log for add/update company.
		/// Expectation: The CompanyLogging function should call repository method from business class and log for add/upadate company.
		/// </summary>
		[TestMethod]
		public void CompanyLoggingTestForContractStartDateChange()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(LoggedInUserData);
			_mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
			_mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(2);
			_mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(1);
			_mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);
			_mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

			//Act
			_target.CompanyLogging(false, string.Empty, CompanyDetail, ChangeContractStartDateCompany);

			//Assert
			_mockLogger.Verify();
		}

		/// <summary>
		/// Scenario: Test method to add log for add/update company.
		/// Expectation: The CompanyLogging function should call repository method from business class and log for add/upadate company.
		/// </summary>
		[TestMethod]
		public void CompanyLoggingTestForContractEndDateChange()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(LoggedInUserData);
			_mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
			_mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(2);
			_mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(1);
			_mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);
			_mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

			//Act
			_target.CompanyLogging(false, string.Empty, CompanyDetail, ChangeContractEndDateCompany);

			//Assert
			_mockLogger.Verify();
		}

		/// <summary>
		/// Scenario: Test method to add log for add/update company.
		/// Expectation: The CompanyLogging function should call repository method from business class and log for add/upadate company.
		/// </summary>
		[TestMethod]
		public void CompanyLoggingTestForPilotTypeChange()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(LoggedInUserData);
			_mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
			_mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(2);
			_mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(1);
			_mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);
			_mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

			//Act
			_target.CompanyLogging(false, string.Empty, CompanyDetail, ChangePilotType);

			//Assert
			_mockLogger.Verify();
		}

		/// <summary>
		/// Scenario: Test method to add log for add/update company.
		/// Expectation: The CompanyLogging function should call repository method from business class and log for add/upadate company.
		/// </summary>
		[TestMethod]
		public void CompanyLoggingTestForCompanyTypeChange()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(LoggedInUserData);
			_mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
			_mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(2);
			_mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(1);
			_mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);
			_mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

			//Act
			_target.CompanyLogging(false, string.Empty, CompanyDetail, ChangeCompanyType);

			//Assert
			_mockLogger.Verify();
		}

		/// <summary>
		/// Scenario: Test method to add log for add/update company.
		/// Expectation: The CompanyLogging function should call repository method from business class and log for add/upadate company.
		/// </summary>
		[TestMethod]
		public void CompanyLoggingTestForContractAgreementsChange()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(LoggedInUserData);
			_mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
			_mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(2);
			_mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(1);
			_mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);
			_mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

			//Act
			_target.CompanyLogging(false, string.Empty, CompanyDetail, ChangeContractAgreementsCompany);

			//Assert
			_mockLogger.Verify();
		}

		/// <summary>
		/// Scenario: Test method to add log for add/update company.
		/// Expectation: The CompanyLogging function should call repository method from business class and log for add/upadate company.
		/// </summary>
		[TestMethod]
		public void CompanyLoggingTestForPrimaryContactNameChange()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(LoggedInUserData);
			_mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
			_mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(2);
			_mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(1);
			_mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);
			_mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

			//Act
			_target.CompanyLogging(false, string.Empty, CompanyDetail, ChangePrimaryContactNameCompany);

			//Assert
			_mockLogger.Verify();
		}

		/// <summary>
		/// Scenario: Test method to add log for add/update company.
		/// Expectation: The CompanyLogging function should call repository method from business class and log for add/upadate company.
		/// </summary>
		[TestMethod]
		public void CompanyLoggingTestForPrimaryContactPhoneNoChange()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(LoggedInUserData);
			_mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
			_mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(2);
			_mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(1);
			_mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);
			_mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

			//Act
			_target.CompanyLogging(false, string.Empty, CompanyDetail, ChangePrimaryContactPhoneCompany);

			//Assert
			_mockLogger.Verify();
		}

		/// <summary>
		/// Scenario: Test method to add log for add/update company.
		/// Expectation: The CompanyLogging function should call repository method from business class and log for add/upadate company.
		/// </summary>
		[TestMethod]
		public void CompanyLoggingTestForPrimaryContactAddressChange()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(LoggedInUserData);
			_mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
			_mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(2);
			_mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(1);
			_mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);
			_mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

			//Act
			_target.CompanyLogging(false, string.Empty, CompanyDetail, ChangePrimaryContactAddressCompany);

			//Assert
			_mockLogger.Verify();
		}

		/// <summary>
		/// Scenario: Test method to add log for add/update company.
		/// Expectation: The CompanyLogging function should call repository method from business class and log for add/upadate company.
		/// </summary>
		[TestMethod]
		public void CompanyLoggingTestForPrimaryContactEmailAddressChange()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(LoggedInUserData);
			_mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
			_mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(2);
			_mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(1);
			_mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);
			_mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

			//Act
			_target.CompanyLogging(false, string.Empty, CompanyDetail, ChangePrimaryContactEmailAddressCompany);

			//Assert
			_mockLogger.Verify();
		}

		/// <summary>
		/// Scenario: Test method to add log for add/update company.
		/// Expectation: The CompanyLogging function should call repository method from business class and log for add/upadate company.
		/// </summary>
		[TestMethod]
		public void CompanyLoggingTestForPrimaryContactFunctionAreaChange()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(LoggedInUserData);
			_mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
			_mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(2);
			_mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(1);
			_mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);
			_mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

			//Act
			_target.CompanyLogging(false, string.Empty, CompanyDetail, ChangePrimaryContactFunctionAreaCompany);

			//Assert
			_mockLogger.Verify();
		}

		/// <summary>
		/// Scenario: Test method to add log for add/update company.
		/// Expectation: The CompanyLogging function should call repository method from business class and log for add/upadate company.
		/// </summary>
		[TestMethod]
		public void CompanyLoggingTestForPrimaryContactPostcodeChange()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(LoggedInUserData);
			_mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
			_mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(2);
			_mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(1);
			_mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(LegalIntelligenceDto);
			_mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

			//Act
			_target.CompanyLogging(false, string.Empty, CompanyDetail, ChangePrimaryContactPostcodeCompany);

			//Assert
			_mockLogger.Verify();
		}

		#endregion

		#region Test Data

		private static List<AppUserDTO> UsersData => new List<AppUserDTO>
		{
			new AppUserDTO{UserID = 1,FullName = "Harshad Rathod",Email = "harshad.rathod@gatewaytechnolabs.co.in",CompanyName = "test", CompID = 526},
			new AppUserDTO{UserID = 2,FullName = "Harshad",Email = "harshad.rathod@gatewaytechnolabs.com",CompanyName = "test123", CompID = 1}
		};

		/// <summary>
		/// Gets the logged in user data.
		/// </summary>
		/// <value>
		/// The logged in user data.
		/// </value>
		private static AppUserDTO LoggedInUserData => new AppUserDTO { UserID = 1, FullName = "Harshad Rathod", Email = "harshad.rathod@gatewaytechnolabs.co.in", CompanyName = "test", CompID = 526 };

		private static string CompanyName => "test company";

		/// <summary>
		/// Gets the legal intelligence dto.
		/// </summary>
		/// <value>
		/// The legal intelligence dto.
		/// </value>
		private static SiteInformationDTO LegalIntelligenceDto
		{
			get
			{
				var siteInfo = new SiteInformationDTO
				{
					ID = 1,
					Name = "Legal Intelligence",
					Code = "LI",
					DefaultTheme = "Red",
					IsDefault = true
				};
				return siteInfo;
			}
		}

		/// <summary>
		/// Gets the logged in user identifier.
		/// </summary>
		/// <value>
		/// The logged in user identifier.
		/// </value>
		private static int LoggedInUserId => 1;

		/// <summary>
		/// Gets the company ids.
		/// </summary>
		/// <value>
		/// The company ids.
		/// </value>
		private static List<int> CompanyIds => new List<int>
		{
			1,
			2
		};

		/// <summary>
		/// Gets the company detail.
		/// </summary>
		/// <value>
		/// The company detail.
		/// </value>
		public static CompanyDetails CompanyDetail
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "Aggreements",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOption,
					LoggedInUserId = 1,
					PilotType = PilotType.Customer,
					BillingInformation = BillingInformation
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				data.CompanyLanguageAccesses.AddRange(CompanyLanguageAccessList);
				return data;
			}
		}

		/// <summary>
		/// Gets the company detail empty contract agreements.
		/// </summary>
		/// <value>
		/// The company detail empty contract agreements.
		/// </value>
		public static CompanyDetails CompanyDetailEmptyContractAgreements
		{
			get
			{
				var data = new CompanyDetails
				{
					Id = 1,
					Name = "test",
					PrimaryContact = PrimaryContactDetails,
					CompanyType = CompanyType.Regular,
					ContractStartDate = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractEndDate = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
					ContractAgreements = "",
					MaxUsers = 10,
					IsPublisher = true,
					PublisherId = 10,
					IsAllowAccessToPublisherSubscriptionApi = true,
					WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
					IsHelpdesk = true,
					HelpdeskEmail = "test@test.com",
					FeedbackText = "test feedback",
					SendUserMailsAfterDays = 10,
					CompanyOptions = CompanyOption,
					LoggedInUserId = 1,
					PilotType = PilotType.Customer,
					BillingInformation = BillingInformation
				};
				data.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				data.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				return data;
			}
		}

		/// <summary>
		/// Gets the primary contact details.
		/// </summary>
		/// <value>
		/// The primary contact details.
		/// </value>
		private static CompanyContactDetail PrimaryContactDetails => new CompanyContactDetail
		{
			Name = "harshad",
			FunctionArea = "Test",
			PhoneNo = "111",
			EmailAddress = "harshad@test.com",
			Postcode = "380025",
			City = "Ahmedabad",
			Address = "GTL"
		};

		/// <summary>
		/// Gets the company option.
		/// </summary>
		/// <value>
		/// The company option.
		/// </value>
		private static CompanyOption CompanyOption => new CompanyOption
		{
			SendBlockNotification = true,
			EnableEnhancedInternalKnowhowAccess = true,
			IsDisplayKnowhowOnPhp = true,
			IsSendUserMailsForPilot = true,
			IsExcludeKluwerAccessRightsCheck = true,
			IsAllowInternalContent = true,
			IsAllowSelfService = true,
			EnableHelpdeskChat = true,
			IsAllowReportingToPublisher = true,
			IsNoAutocorrectKluwerAccessRights = true,
			NotifyInternalNews = true,
			IsUseKluwerEip = true,
			IsMailtoAdmins = true,
			IsAllowAccountDeactivation = true,
			AllowInterCompanyDossierSharing = true,
			LogVisitedDocumentAndSource = true
		};

		/// <summary>
		/// Gets the email suffixes.
		/// </summary>
		/// <value>
		/// The email suffixes.
		/// </value>
		private static List<string> EmailSuffixes
		{
			get
			{
				var emailSuffixes = new List<string>
					{
						"test.com",
						"new.com"
					};
				return emailSuffixes;
			}
		}

		/// <summary>
		/// Gets the sub site accesses.
		/// </summary>
		/// <value>
		/// The sub site accesses.
		/// </value>
		private static List<CompanySubSiteAccess> SubSiteAccesses => new List<CompanySubSiteAccess>
		{
			new CompanySubSiteAccess {ThemeColor = "#ff0000",SubSiteId = 1},
			new CompanySubSiteAccess {ThemeColor = "#00ff04",SubSiteId = 2}
		};

		/// <summary>
		/// Gets the add company change made.
		/// </summary>
		/// <value>
		/// The add company change made.
		/// </value>
		private static string AddCompanyChangeMade => "Add company <<LF>> LI contract details:  <<LF>> [Start-date]: " + new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified).ToString(CultureInfo.InvariantCulture) + ", [End-date]:" + new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified).ToString(CultureInfo.InvariantCulture) + ", [Max users]: 10, [Contract notes]: Aggreements <<LF>> Customer type details:  <<LF>> [Company type]: REGULAR, [Pilot type]: CUSTOMER <<LF>> Primary contact details:  <<LF>> [Name]: harshad, [Function]: Test, [Telephone]: 111, [E-mail address]: harshad@test.com, [Post address]: GTL, [Postcode]: 380025, [Town]: Ahmedabad <<LF>> Billing information: <<LF>> [Post address]: Test address1, [Postcode]: 1234, [Town]: Test city1, [E-mail address]: test1@user.comx <<LF>> Company indicator details for add new company:  <<LF>> [Notify admin of blocked users indicator]: On <<LF>> [Enhanced internal know how access indicator]: On <<LF>> [Display knowhow on php indicator]: On <<LF>> [Allow self registration indicator]: On <<LF>> [Send user mailing indicator]: On <<LF>> [No kluwer access rights check indicator]: On <<LF>> [Allow internal content indicator]: On <<LF>> [Helpdesk chat indicator]: On <<LF>> [Reporting to publishers indicator]: On <<LF>> [No auto-correct kluwer access rights indicator]: On <<LF>> [Notify users of internal news indicator]: On <<LF>> [Use kluwer EIP indicator]: On <<LF>> [Copy account mails to administrators indicator]: On <<LF>> [Allow account deactivation indicator]: On <<LF>> [Allow inter company dossier sharing indicator]: On <<LF>> [Log visited document and source indicator]: On <<LF>> ";

		/// <summary>
		/// Gets the add company change made for empty contract agreements.
		/// </summary>
		/// <value>
		/// The add company change made for empty contract agreements.
		/// </value>
		private static string AddCompanyChangeMadeForEmptyContractAgreements => "Add company <<LF>> LI contract details:  <<LF>> [Start-date]: " + new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified).ToString(CultureInfo.InvariantCulture) + ", [End-date]:" + new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified).ToString(CultureInfo.InvariantCulture) + ", [Max users]: 10 <<LF>>  <<LF>> Customer type details:  <<LF>> [Company type]: REGULAR, [Pilot type]: CUSTOMER <<LF>> Primary contact details:  <<LF>> [Name]: harshad, [Function]: Test, [Telephone]: 111, [E-mail address]: harshad@test.com, [Post address]: GTL, [Postcode]: 380025, [Town]: Ahmedabad <<LF>> Billing information: <<LF>> [Post address]: Test address1, [Postcode]: 1234, [Town]: Test city1, [E-mail address]: test1@user.comx <<LF>> Company indicator details for add new company:  <<LF>> [Notify admin of blocked users indicator]: On <<LF>> [Enhanced internal know how access indicator]: On <<LF>> [Display knowhow on php indicator]: On <<LF>> [Allow self registration indicator]: On <<LF>> [Send user mailing indicator]: On <<LF>> [No kluwer access rights check indicator]: On <<LF>> [Allow internal content indicator]: On <<LF>> [Helpdesk chat indicator]: On <<LF>> [Reporting to publishers indicator]: On <<LF>> [No auto-correct kluwer access rights indicator]: On <<LF>> [Notify users of internal news indicator]: On <<LF>> [Use kluwer EIP indicator]: On <<LF>> [Copy account mails to administrators indicator]: On <<LF>> [Allow account deactivation indicator]: On <<LF>> [Allow inter company dossier sharing indicator]: On <<LF>> [Log visited document and source indicator]: On <<LF>> ";

		/// <summary>
		/// Gets the company.
		/// </summary>
		/// <value>
		/// The company.
		/// </value>
		private static Data.Entity.Company Company => new Data.Entity.Company
		{
			CompID = 1,
			Name = "test",
			ConPerName = "harshad",
			PriContPerFunction = "Test1",
			PhoneNo = "1111",
			PriContPerEmailAdd = "harshadtest@test.com",
			Postcode = "380023",
			City = "Baroda",
			Contract_Start = new DateTime(2016, 06, 01, 00, 00, 00, DateTimeKind.Unspecified),
			Contract_End = new DateTime(2020, 11, 01, 00, 00, 00, DateTimeKind.Unspecified),
			MaxUsers = 20,
			ContractAgreements = "Test aggreements",
			IsPublisher = false,
			PublisherID = 11,
			WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.5",
			IsHelpdesk = false,
			HelpdeskEmail = "new@test.com",
			FeedbackText = "new feedback",
			SendBlockNotification = false,
			EnableEnhancedInternalKnowHowAccess = false,
			IsDisplayKnowhowOnPhp = false,
			IsSendUserMailsForPilot = false,
			SendUserMailsAfterDays = 20,
			IsExcludeKluwerAccessRightsCheck = false,
			IsAllowAccessToPublisherSubscriptionApi = false,
			IsAllowInternalContent = false,
			AllowSelfService = false,
			EnableHelpDeskChat = false,
			IsReportingtoPublisher = false,
			IsNoAutocorrectKluwerAccessRights = false,
			NotifyInternalNews = false,
			IsUseKluwerEIP = false,
			IsMailtoAdmins = false,
			IsAllowAccountDeactivation = false,
			AllowInterCompanyDossierSharing = false,
			PilotType = PilotType.Internal,
			InvoiceAddress = "Test address",
			InvoicePostCode = "123",
			InvoiceCity = "Test city",
			InvoiceEmailAddress = "test@user.comx"
		};

		/// <summary>
		/// Gets the company data.
		/// </summary>
		/// <value>
		/// The company data.
		/// </value>
		private static CompanyDTO CompanyData => new CompanyDTO
		{
			IsMailtoAdmins = true,
			Name = "HarshadTest",
			Contract_Start = new DateTime(2015, 06, 10, 00, 00, 00, DateTimeKind.Unspecified),
			Contract_End = new DateTime(2020, 01, 01, 00, 00, 00, DateTimeKind.Unspecified),
			SubscriptionType = null,
			CompanyType = "REGULAR",
			MaxUsers = 100
		};

		/// <summary>
		/// Gets the change contract agreements company.
		/// </summary>
		/// <value>
		/// The change contract agreements company.
		/// </value>
		private static Data.Entity.Company ChangeContractAgreementsCompany => new Data.Entity.Company
		{
			CompID = 1,
			Name = "test",
			ConPerName = "harshad",
			PriContPerFunction = "Test",
			PhoneNo = "111",
			PriContPerEmailAdd = "harshad@test.com",
			Postcode = "380025",
			City = "Ahmedabad",
			Contract_Start = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
			Contract_End = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
			MaxUsers = 10,
			ContractAgreements = "Contract Aggreements",
			IsPublisher = true,
			PublisherID = 10,
			WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
			IsHelpdesk = true,
			HelpdeskEmail = "test@test.com",
			FeedbackText = "test feedback",
			SendBlockNotification = true,
			EnableEnhancedInternalKnowHowAccess = true,
			IsDisplayKnowhowOnPhp = true,
			IsSendUserMailsForPilot = true,
			SendUserMailsAfterDays = 10,
			IsExcludeKluwerAccessRightsCheck = true,
			IsAllowAccessToPublisherSubscriptionApi = true,
			IsAllowInternalContent = true,
			AllowSelfService = true,
			EnableHelpDeskChat = true,
			IsReportingtoPublisher = true,
			IsNoAutocorrectKluwerAccessRights = true,
			NotifyInternalNews = true,
			IsUseKluwerEIP = true,
			IsMailtoAdmins = true,
			IsAllowAccountDeactivation = true,
			AllowInterCompanyDossierSharing = true
		};

		/// <summary>
		/// Gets the change maximum user company.
		/// </summary>
		/// <value>
		/// The change maximum user company.
		/// </value>
		private static Data.Entity.Company ChangeMaxUserCompany => new Data.Entity.Company
		{
			CompID = 1,
			Name = "test",
			ConPerName = "harshad",
			PriContPerFunction = "Test",
			PhoneNo = "111",
			PriContPerEmailAdd = "harshad@test.com",
			Postcode = "380025",
			City = "Ahmedabad",
			Contract_Start = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
			Contract_End = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
			MaxUsers = 20,
			ContractAgreements = "Aggreements",
			IsPublisher = true,
			PublisherID = 20,
			WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
			IsHelpdesk = true,
			HelpdeskEmail = "test@test.com",
			FeedbackText = "test feedback",
			SendBlockNotification = true,
			EnableEnhancedInternalKnowHowAccess = true,
			IsDisplayKnowhowOnPhp = true,
			IsSendUserMailsForPilot = true,
			SendUserMailsAfterDays = 10,
			IsExcludeKluwerAccessRightsCheck = true,
			IsAllowAccessToPublisherSubscriptionApi = true,
			IsAllowInternalContent = true,
			AllowSelfService = true,
			EnableHelpDeskChat = true,
			IsReportingtoPublisher = true,
			IsNoAutocorrectKluwerAccessRights = true,
			NotifyInternalNews = true,
			IsUseKluwerEIP = true,
			IsMailtoAdmins = true,
			IsAllowAccountDeactivation = true,
			AllowInterCompanyDossierSharing = true,
			PilotType = PilotType.Customer,
			InvoiceAddress = "Test address1",
			InvoiceCity = "Test city1",
			InvoicePostCode = "123",
			InvoiceEmailAddress = "test@user.comx"
		};

		/// <summary>
		/// Gets the change contract start date company.
		/// </summary>
		/// <value>
		/// The change contract start date company.
		/// </value>
		private static Data.Entity.Company ChangeContractStartDateCompany => new Data.Entity.Company
		{
			CompID = 1,
			Name = "test",
			ConPerName = "harshad",
			PriContPerFunction = "Test",
			PhoneNo = "111",
			PriContPerEmailAdd = "harshad@test.com",
			Postcode = "380025",
			City = "Ahmedabad",
			Contract_Start = new DateTime(2016, 06, 01, 00, 00, 00, DateTimeKind.Unspecified),
			Contract_End = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
			MaxUsers = 10,
			ContractAgreements = "Aggreements",
			IsPublisher = true,
			PublisherID = 20,
			WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
			IsHelpdesk = true,
			HelpdeskEmail = "test@test.com",
			FeedbackText = "test feedback",
			SendBlockNotification = true,
			EnableEnhancedInternalKnowHowAccess = true,
			IsDisplayKnowhowOnPhp = true,
			IsSendUserMailsForPilot = true,
			SendUserMailsAfterDays = 10,
			IsExcludeKluwerAccessRightsCheck = true,
			IsAllowAccessToPublisherSubscriptionApi = true,
			IsAllowInternalContent = true,
			AllowSelfService = true,
			EnableHelpDeskChat = true,
			IsReportingtoPublisher = true,
			IsNoAutocorrectKluwerAccessRights = true,
			NotifyInternalNews = true,
			IsUseKluwerEIP = true,
			IsMailtoAdmins = true,
			IsAllowAccountDeactivation = true,
			AllowInterCompanyDossierSharing = true,
			PilotType = PilotType.Customer,
			InvoiceAddress = "Test address1",
			InvoiceCity = "Test city",
			InvoicePostCode = "1234",
			InvoiceEmailAddress = "test@user.comx"
		};

		/// <summary>
		/// Gets the change contract end date company.
		/// </summary>
		/// <value>
		/// The change contract end date company.
		/// </value>
		private static Data.Entity.Company ChangeContractEndDateCompany => new Data.Entity.Company
		{
			CompID = 1,
			Name = "test",
			ConPerName = "harshad",
			PriContPerFunction = "Test",
			PhoneNo = "111",
			PriContPerEmailAdd = "harshad@test.com",
			Postcode = "380025",
			City = "Ahmedabad",
			Contract_Start = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
			Contract_End = new DateTime(2020, 11, 01, 00, 00, 00, DateTimeKind.Unspecified),
			MaxUsers = 10,
			ContractAgreements = "Aggreements",
			IsPublisher = true,
			PublisherID = 20,
			WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
			IsHelpdesk = true,
			HelpdeskEmail = "test@test.com",
			FeedbackText = "test feedback",
			SendBlockNotification = true,
			EnableEnhancedInternalKnowHowAccess = true,
			IsDisplayKnowhowOnPhp = true,
			IsSendUserMailsForPilot = true,
			SendUserMailsAfterDays = 10,
			IsExcludeKluwerAccessRightsCheck = true,
			IsAllowAccessToPublisherSubscriptionApi = true,
			IsAllowInternalContent = true,
			AllowSelfService = true,
			EnableHelpDeskChat = true,
			IsReportingtoPublisher = true,
			IsNoAutocorrectKluwerAccessRights = true,
			NotifyInternalNews = true,
			IsUseKluwerEIP = true,
			IsMailtoAdmins = true,
			IsAllowAccountDeactivation = true,
			AllowInterCompanyDossierSharing = true,
			PilotType = PilotType.Customer,
			InvoiceAddress = "Test address1",
			InvoiceCity = "Test city1",
			InvoicePostCode = "1234",
			InvoiceEmailAddress = "test@user.comx"
		};

		/// <summary>
		/// Gets the change primary contact name company.
		/// </summary>
		/// <value>
		/// The change primary contact name company.
		/// </value>
		private static Data.Entity.Company ChangePrimaryContactNameCompany => new Data.Entity.Company
		{
			CompID = 1,
			Name = "test",
			ConPerName = "New test",
			PriContPerFunction = "Test",
			PhoneNo = "111",
			PriContPerEmailAdd = "harshad@test.com",
			Postcode = "380025",
			City = "Ahmedabad",
			Contract_Start = new DateTime(2016, 06, 01, 00, 00, 00, DateTimeKind.Unspecified),
			Contract_End = new DateTime(2020, 11, 01, 00, 00, 00, DateTimeKind.Unspecified),
			MaxUsers = 10,
			ContractAgreements = "Contract Aggreements",
			IsPublisher = true,
			PublisherID = 20,
			WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
			IsHelpdesk = true,
			HelpdeskEmail = "test@test.com",
			FeedbackText = "test feedback",
			SendBlockNotification = true,
			EnableEnhancedInternalKnowHowAccess = true,
			IsDisplayKnowhowOnPhp = true,
			IsSendUserMailsForPilot = true,
			SendUserMailsAfterDays = 10,
			IsExcludeKluwerAccessRightsCheck = true,
			IsAllowAccessToPublisherSubscriptionApi = true,
			IsAllowInternalContent = true,
			AllowSelfService = true,
			EnableHelpDeskChat = true,
			IsReportingtoPublisher = true,
			IsNoAutocorrectKluwerAccessRights = true,
			NotifyInternalNews = true,
			IsUseKluwerEIP = true,
			IsMailtoAdmins = true,
			IsAllowAccountDeactivation = true,
			AllowInterCompanyDossierSharing = true
		};

		/// <summary>
		/// Gets the change primary contact phone company.
		/// </summary>
		/// <value>
		/// The change primary contact phone company.
		/// </value>
		private static Data.Entity.Company ChangePrimaryContactPhoneCompany => new Data.Entity.Company
		{
			CompID = 1,
			Name = "test",
			ConPerName = "harshad",
			PriContPerFunction = "Test1",
			PhoneNo = "111134",
			PriContPerEmailAdd = "harshadtest@test.com",
			Postcode = "380023",
			City = "Ahmedabad",
			Contract_Start = new DateTime(2016, 06, 01, 00, 00, 00, DateTimeKind.Unspecified),
			Contract_End = new DateTime(2020, 11, 01, 00, 00, 00, DateTimeKind.Unspecified),
			MaxUsers = 20,
			ContractAgreements = "Test aggreements",
			IsPublisher = false,
			PublisherID = 11,
			WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.5",
			IsHelpdesk = false,
			HelpdeskEmail = "new@test.com",
			FeedbackText = "new feedback",
			SendBlockNotification = false,
			EnableEnhancedInternalKnowHowAccess = false,
			IsDisplayKnowhowOnPhp = false,
			IsSendUserMailsForPilot = false,
			SendUserMailsAfterDays = 20,
			IsExcludeKluwerAccessRightsCheck = false,
			IsAllowAccessToPublisherSubscriptionApi = false,
			IsAllowInternalContent = false,
			AllowSelfService = false,
			EnableHelpDeskChat = false,
			IsReportingtoPublisher = false,
			IsNoAutocorrectKluwerAccessRights = false,
			NotifyInternalNews = false,
			IsUseKluwerEIP = false,
			IsMailtoAdmins = false,
			IsAllowAccountDeactivation = false,
			AllowInterCompanyDossierSharing = false
		};

		/// <summary>
		/// Gets the change primary contact address company.
		/// </summary>
		/// <value>
		/// The change primary contact address company.
		/// </value>
		private static Data.Entity.Company ChangePrimaryContactAddressCompany => new Data.Entity.Company
		{
			CompID = 1,
			Name = "test",
			ConPerName = "New test",
			PriContPerFunction = "Test",
			PhoneNo = "12345678",
			PriContPerEmailAdd = "harshad@test.com",
			Postcode = "380025",
			City = "Surat",
			Contract_Start = new DateTime(2016, 06, 01, 00, 00, 00, DateTimeKind.Unspecified),
			Contract_End = new DateTime(2020, 11, 01, 00, 00, 00, DateTimeKind.Unspecified),
			MaxUsers = 10,
			ContractAgreements = "Contract Aggreements",
			IsPublisher = true,
			PublisherID = 20,
			WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
			IsHelpdesk = true,
			HelpdeskEmail = "test@test.com",
			FeedbackText = "test feedback",
			SendBlockNotification = true,
			EnableEnhancedInternalKnowHowAccess = true,
			IsDisplayKnowhowOnPhp = true,
			IsSendUserMailsForPilot = true,
			SendUserMailsAfterDays = 10,
			IsExcludeKluwerAccessRightsCheck = true,
			IsAllowAccessToPublisherSubscriptionApi = true,
			IsAllowInternalContent = true,
			AllowSelfService = true,
			EnableHelpDeskChat = true,
			IsReportingtoPublisher = true,
			IsNoAutocorrectKluwerAccessRights = true,
			NotifyInternalNews = true,
			IsUseKluwerEIP = true,
			IsMailtoAdmins = true,
			IsAllowAccountDeactivation = true,
			AllowInterCompanyDossierSharing = true
		};

		/// <summary>
		/// Gets the change primary contact email address company.
		/// </summary>
		/// <value>
		/// The change primary contact email address company.
		/// </value>
		private static Data.Entity.Company ChangePrimaryContactEmailAddressCompany => new Data.Entity.Company
		{
			CompID = 1,
			Name = "test",
			ConPerName = "harshad",
			Address = "GTL",
			PriContPerFunction = "Test1",
			PhoneNo = "111",
			PriContPerEmailAdd = "harshadtest@test.com",
			Postcode = "380023",
			City = "Ahmedabad",
			Contract_Start = new DateTime(2016, 06, 01, 00, 00, 00, DateTimeKind.Unspecified),
			Contract_End = new DateTime(2020, 11, 01, 00, 00, 00, DateTimeKind.Unspecified),
			MaxUsers = 20,
			ContractAgreements = "Test aggreements",
			IsPublisher = false,
			PublisherID = 11,
			WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.5",
			IsHelpdesk = false,
			HelpdeskEmail = "new@test.com",
			FeedbackText = "new feedback",
			SendBlockNotification = false,
			EnableEnhancedInternalKnowHowAccess = false,
			IsDisplayKnowhowOnPhp = false,
			IsSendUserMailsForPilot = false,
			SendUserMailsAfterDays = 20,
			IsExcludeKluwerAccessRightsCheck = false,
			IsAllowAccessToPublisherSubscriptionApi = false,
			IsAllowInternalContent = false,
			AllowSelfService = false,
			EnableHelpDeskChat = false,
			IsReportingtoPublisher = false,
			IsNoAutocorrectKluwerAccessRights = false,
			NotifyInternalNews = false,
			IsUseKluwerEIP = false,
			IsMailtoAdmins = false,
			IsAllowAccountDeactivation = false,
			AllowInterCompanyDossierSharing = false
		};

		/// <summary>
		/// Gets the change primary contact function area company.
		/// </summary>
		/// <value>
		/// The change primary contact function area company.
		/// </value>
		private static Data.Entity.Company ChangePrimaryContactFunctionAreaCompany => new Data.Entity.Company
		{
			CompID = 1,
			Name = "test",
			ConPerName = "harshad",
			PriContPerFunction = "Test1",
			PhoneNo = "111",
			PriContPerEmailAdd = "harshad@test.com",
			Postcode = "380023",
			City = "Ahmedabad",
			Address = "GTL",
			Contract_Start = new DateTime(2016, 06, 01, 00, 00, 00, DateTimeKind.Unspecified),
			Contract_End = new DateTime(2020, 11, 01, 00, 00, 00, DateTimeKind.Unspecified),
			MaxUsers = 20,
			ContractAgreements = "Test aggreements",
			IsPublisher = false,
			PublisherID = 11,
			WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.5",
			IsHelpdesk = false,
			HelpdeskEmail = "new@test.com",
			FeedbackText = "new feedback",
			SendBlockNotification = false,
			EnableEnhancedInternalKnowHowAccess = false,
			IsDisplayKnowhowOnPhp = false,
			IsSendUserMailsForPilot = false,
			SendUserMailsAfterDays = 20,
			IsExcludeKluwerAccessRightsCheck = false,
			IsAllowAccessToPublisherSubscriptionApi = false,
			IsAllowInternalContent = false,
			AllowSelfService = false,
			EnableHelpDeskChat = false,
			IsReportingtoPublisher = false,
			IsNoAutocorrectKluwerAccessRights = false,
			NotifyInternalNews = false,
			IsUseKluwerEIP = false,
			IsMailtoAdmins = false,
			IsAllowAccountDeactivation = false,
			AllowInterCompanyDossierSharing = false
		};

		/// <summary>
		/// Gets the change primary contact postcode company.
		/// </summary>
		/// <value>
		/// The change primary contact postcode company.
		/// </value>
		private static Data.Entity.Company ChangePrimaryContactPostcodeCompany => new Data.Entity.Company
		{
			CompID = 1,
			Name = "test",
			ConPerName = "harshad",
			PriContPerFunction = "Test",
			PhoneNo = "111",
			PriContPerEmailAdd = "harshad@test.com",
			Address = "GTL",
			Postcode = "380023",
			City = "Ahmedabad",
			Contract_Start = new DateTime(2016, 06, 01, 00, 00, 00, DateTimeKind.Unspecified),
			Contract_End = new DateTime(2020, 11, 01, 00, 00, 00, DateTimeKind.Unspecified),
			MaxUsers = 20,
			ContractAgreements = "Test aggreements",
			IsPublisher = false,
			PublisherID = 11,
			WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.5",
			IsHelpdesk = false,
			HelpdeskEmail = "new@test.com",
			FeedbackText = "new feedback",
			SendBlockNotification = false,
			EnableEnhancedInternalKnowHowAccess = false,
			IsDisplayKnowhowOnPhp = false,
			IsSendUserMailsForPilot = false,
			SendUserMailsAfterDays = 20,
			IsExcludeKluwerAccessRightsCheck = false,
			IsAllowAccessToPublisherSubscriptionApi = false,
			IsAllowInternalContent = false,
			AllowSelfService = false,
			EnableHelpDeskChat = false,
			IsReportingtoPublisher = false,
			IsNoAutocorrectKluwerAccessRights = false,
			NotifyInternalNews = false,
			IsUseKluwerEIP = false,
			IsMailtoAdmins = false,
			IsAllowAccountDeactivation = false,
			AllowInterCompanyDossierSharing = false
		};

		/// <summary>
		/// Gets the type of the change pilot.
		/// </summary>
		/// <value>
		/// The type of the change pilot.
		/// </value>
		private static Data.Entity.Company ChangePilotType => new Data.Entity.Company
		{
			CompID = 1,
			Name = "test",
			ConPerName = "harshad",
			PriContPerFunction = "Test",
			PhoneNo = "111",
			PriContPerEmailAdd = "harshad@test.com",
			Postcode = "380025",
			City = "Ahmedabad",
			Contract_Start = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
			Contract_End = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
			MaxUsers = 10,
			ContractAgreements = "Aggreements",
			IsPublisher = true,
			PublisherID = 20,
			WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
			IsHelpdesk = true,
			HelpdeskEmail = "test@test.com",
			FeedbackText = "test feedback",
			SendBlockNotification = true,
			EnableEnhancedInternalKnowHowAccess = true,
			IsDisplayKnowhowOnPhp = true,
			IsSendUserMailsForPilot = true,
			SendUserMailsAfterDays = 10,
			IsExcludeKluwerAccessRightsCheck = true,
			IsAllowAccessToPublisherSubscriptionApi = true,
			IsAllowInternalContent = true,
			AllowSelfService = true,
			EnableHelpDeskChat = true,
			IsReportingtoPublisher = true,
			IsNoAutocorrectKluwerAccessRights = true,
			NotifyInternalNews = true,
			IsUseKluwerEIP = true,
			IsMailtoAdmins = true,
			IsAllowAccountDeactivation = true,
			AllowInterCompanyDossierSharing = true,
			PilotType = PilotType.Internal,
			CompanyType = CompanyType.Regular
		};

		/// <summary>
		/// Gets the type of the change company.
		/// </summary>
		/// <value>
		/// The type of the change company.
		/// </value>
		private static Data.Entity.Company ChangeCompanyType => new Data.Entity.Company
		{
			CompID = 1,
			Name = "test",
			ConPerName = "harshad",
			PriContPerFunction = "Test",
			PhoneNo = "111",
			PriContPerEmailAdd = "harshad@test.com",
			Postcode = "380025",
			City = "Ahmedabad",
			Contract_Start = new DateTime(2016, 05, 01, 00, 00, 00, DateTimeKind.Unspecified),
			Contract_End = new DateTime(2020, 12, 01, 00, 00, 00, DateTimeKind.Unspecified),
			MaxUsers = 10,
			ContractAgreements = "Aggreements",
			IsPublisher = true,
			PublisherID = 20,
			WhitelistedIpAddressForPublisherSubscriptionApi = "10.0.0.3",
			IsHelpdesk = true,
			HelpdeskEmail = "test@test.com",
			FeedbackText = "test feedback",
			SendBlockNotification = true,
			EnableEnhancedInternalKnowHowAccess = true,
			IsDisplayKnowhowOnPhp = true,
			IsSendUserMailsForPilot = true,
			SendUserMailsAfterDays = 10,
			IsExcludeKluwerAccessRightsCheck = true,
			IsAllowAccessToPublisherSubscriptionApi = true,
			IsAllowInternalContent = true,
			AllowSelfService = true,
			EnableHelpDeskChat = true,
			IsReportingtoPublisher = true,
			IsNoAutocorrectKluwerAccessRights = true,
			NotifyInternalNews = true,
			IsUseKluwerEIP = true,
			IsMailtoAdmins = true,
			IsAllowAccountDeactivation = true,
			AllowInterCompanyDossierSharing = true,
			PilotType = PilotType.Internal,
			CompanyType = CompanyType.Publisher
		};

		/// <summary>
		/// Gets the company language access list.
		/// </summary>
		/// <value>
		/// The company language access list.
		/// </value>
		private static ICollection<CompanyLanguageAccess> CompanyLanguageAccessList => new List<CompanyLanguageAccess>
		{
			new CompanyLanguageAccess { IsDefault = true, LanguageId = 1, Name = "Dutch (Netherlands) / nl-NL", CultureCode = CultureCode.DutchNetherlands},
			new CompanyLanguageAccess { IsDefault = false, LanguageId = 2, Name = "English (United States) / en-US", CultureCode = CultureCode.EnglishUnitedStates}
		};

		/// <summary>
		/// Gets the billing information.
		/// </summary>
		/// <value>
		/// The billing information.
		/// </value>
		private static BillingInformation BillingInformation => new BillingInformation
		{
			Address = "Test address1",
			Postcode = "1234",
			City = "Test city1",
			EmailAddress = "test1@user.comx"
		};

		#endregion
	}
}
