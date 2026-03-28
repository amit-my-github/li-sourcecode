using LI.BusinessLayer.Mail;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Content;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using EmailTemplate = LI.Model.BusinessModel.General.EmailTemplate;

namespace LI.BusinessLayer.Test.User
{
	/// <summary>
	/// User preferences manager test class
	/// </summary>
	[TestClass]
	public class UserPreferencesManagerTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The target
		/// </summary>
		private IUserPreferencesManager _target;

		/// <summary>
		/// The user preference unit of work
		/// </summary>
		private IUserPreferenceUnitOfWork _userPreferenceUnitOfWork;

		/// <summary>
		/// The mock user preferences repository
		/// </summary>
		private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

		/// <summary>
		/// The mock application user repository
		/// </summary>
		private Mock<IAppUserRepository> _mockAppUserRepository;

		/// <summary>
		/// The mock content repository
		/// </summary>
		private Mock<IContentRepository> _mockContentRepository;

		/// <summary>
		/// The mock customer sso repository
		/// </summary>
		private Mock<ICustomerSsoDetailsRepository> _mockCustomerSsoDetailsRepository;

		/// <summary>
		/// The mock customer email suffix repository
		/// </summary>
		private Mock<ICustomerEmailSuffixRepository> _mockCustomerEmailSuffixRepository;

		/// <summary>
		/// The mock mail manager
		/// </summary>
		private Mock<IMailManager> _mockMailManager;

		/// <summary>
		/// The mock homepage widget position manager
		/// </summary>
		private Mock<IHomepageWidgetPositionManager> _mockHomepageWidgetPositionManager;

		/// <summary>
		/// The mock homepage dossier repository
		/// </summary>
		private Mock<IHomepageDossierRepository> _mockHomepageDossierRepository;

		/// <summary>
		/// The mock homepage awareness repository
		/// </summary>
		private Mock<IHomepageAwarenessRepository> _mockHomepageAwarenessRepository;

		/// <summary>
		/// The mock homepage bronnen repository
		/// </summary>
		private Mock<IHomepageBronnenRepository> _mockHomepageBronnenRepository;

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
			_mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
			_mockAppUserRepository = new Mock<IAppUserRepository>();
			_mockContentRepository = new Mock<IContentRepository>();
			_mockCustomerSsoDetailsRepository = new Mock<ICustomerSsoDetailsRepository>();
			_mockCustomerEmailSuffixRepository = new Mock<ICustomerEmailSuffixRepository>();
			_mockMailManager = new Mock<IMailManager>();
			_mockContentRepository.SetupAllProperties();
			_mockUserPreferencesRepository.SetupAllProperties();
			_mockHomepageWidgetPositionManager = new Mock<IHomepageWidgetPositionManager>();
			_mockHomepageDossierRepository = new Mock<IHomepageDossierRepository>();
			_mockHomepageAwarenessRepository = new Mock<IHomepageAwarenessRepository>();
			_mockHomepageBronnenRepository = new Mock<IHomepageBronnenRepository>();
			_userPreferenceUnitOfWork = new UserPreferenceUnitOfWork(_mockUserPreferencesRepository.Object, _mockAppUserRepository.Object, _mockContentRepository.Object, _mockCustomerSsoDetailsRepository.Object, _mockCustomerEmailSuffixRepository.Object, _mockHomepageAwarenessRepository.Object, _mockHomepageDossierRepository.Object, _mockHomepageBronnenRepository.Object);
			_target = new UserPreferencesManager(SubSiteCode.LegalIntelligence, _userPreferenceUnitOfWork, _mockHomepageWidgetPositionManager.Object, _mockMailManager.Object)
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
		/// Scenario: Request to save user's source page sorting preference.
		/// Expectation: The save source page sorting preference function should call to save sort value.
		/// </summary>
		[TestMethod]
		public void SaveSourcePageSortingPreferenceTest()
		{
			//Arrange
			_mockUserPreferencesRepository.Setup(x => x.SaveSourcePageSortingPreference(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
			var request = new UserPreferenceRequest { UserId = 1, SortingBronnen = "NAME" };

			//Act
			_target.SaveSourcePageSortingPreference(request);

			//Assert
			_mockUserPreferencesRepository.Verify();
		}

		/// <summary>
		/// Scenario: Request to save user's source page sorting preference but passes null
		/// Expectation: The save source page sorting preference function should not be call to save sort value.
		/// </summary>
		[TestMethod]
		public void SaveSourcePageSortingPreferenceWithNullTest()
		{
			//Act
			_target.SaveSourcePageSortingPreference(null);

			//Assert
			_mockUserPreferencesRepository.Verify(x => x.SaveSourcePageSortingPreference(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Test method to save user preference data when new user is created.
		/// Expectation: The save user preference data.
		/// </summary>
		[TestMethod]
		public void SaveUserPreferencesTest()
		{
			//Arrange
			_mockUserPreferencesRepository.Setup(x => x.SaveUserPreferences(It.IsAny<UserPreference>())).Verifiable();
			_mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserPreference);

			//Act
			_target.SaveUserPreferences(113724);

			//Assert
			_mockUserPreferencesRepository.Verify();
		}

		/// <summary>
		/// Scenario: Request to save user's multi view preference
		/// Expectation: Result should be success.
		/// </summary>
		[TestMethod]
		public void SaveMultiviewOptionPreferenceTest()
		{
			//Arrange
			var request = new UserPreferenceRequest
			{
				UserId = 1,
				MultiviewOptionPreference = "Test multi view option preference"
			};
			const string status = ResponseStatus.Success;
			_mockUserPreferencesRepository.Setup(x => x.SaveMultiviewOptionPreference(It.IsAny<int>(), It.IsAny<string>())).Verifiable();

			//Act
			var actual = _target.SaveMultiviewOptionPreference(request);

			//Assert
			Assert.AreEqual(status, actual);
			_mockUserPreferencesRepository.Verify(x => x.SaveMultiviewOptionPreference(It.IsAny<int>(), It.IsAny<string>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to get the widgets list according to user preference.
		/// Expectation: Result should be true.
		/// </summary>
		[TestMethod]
		public void GetWidgetsTest()
		{
			//Arrange
			var userId = 11245;
			_mockUserPreferencesRepository.Setup(x => x.GetUserPreference(It.IsAny<int>())).Returns(UserPreferenceForDisplayWidget).Verifiable();

			//Act
			var actual = _target.GetWidgetsOnPhpList(userId);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(true, actual.SendInternalNewsEmailForNewsCategory);
			Assert.AreEqual(false, actual.SendInternalNewsEmailForContentCategory);
			Assert.AreEqual(true, actual.SendInternalNewsEmailForWebsiteCategory);
			Assert.AreEqual(false, actual.SendInternalNewsEmailForReleaseCategory);
			Assert.AreEqual(false, actual.SendCombineAlertEmail);
			Assert.AreEqual(false, actual.IsShowCustomFilterWidgetOnPhp);
			Assert.AreEqual(true, actual.IsShowAlertWidgetOnPhp);
			Assert.AreEqual(true, actual.IsShowDossierWidgetOnPhp);
			Assert.AreEqual(true, actual.IsShowSourceWidgetOnPhp);
			Assert.AreEqual(true, actual.IsShowRssFeedWidgetOnPhp);
			Assert.AreEqual(false, actual.IsShowResultNumber);
			Assert.AreEqual(true, actual.IsShowCustomLinkWidgetOnPhp);
			_mockUserPreferencesRepository.Verify();
		}

		/// <summary>
		/// Scenario: User open user settings after login into the application and passes zero as userid
		/// Expectation: Result should be null
		/// </summary>
		[TestMethod]
		public void GetUserProfileNullTest()
		{
			//Act
			var actual = _target.GetUserProfile(0);

			//Assert
			Assert.IsNull(actual);
		}

		/// <summary>
		/// Scenario: User open user settings after login into the application first time and passes valid user id
		/// Expectation: Result should not be null and returns the default user preference response
		/// </summary>
		[TestMethod]
		public void GetUserProfileDefaultPreferenceTest()
		{
			//Arrange
			const int userId = 113724;
			_mockAppUserRepository.Setup(x => x.UserDetails(It.IsAny<int>())).Returns(UserManagementTestData.UserDetailDataSet);
			_mockUserPreferencesRepository.Setup(x => x.GetUserPreference(It.IsAny<int>())).Returns((UserPreference)null);
			_mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserPreference).Verifiable();

			//Act
			var actual = _target.GetUserProfile(userId);

			//Assert
			Assert.IsNotNull(actual);
			var userPreferenceResponse = actual.UserPreferenceResponse;
			Assert.IsNotNull(userPreferenceResponse);
			var dataRow = UserManagementTestData.UserDetailDataSet.Tables[0].Rows[0];
			Assert.AreEqual(actual.FullName, dataRow.Field<string>("FullName"));
			Assert.AreEqual(actual.Telephone, dataRow.Field<string>("Telephone"));
			Assert.AreEqual(actual.CompanyName, dataRow.Field<string>("CompanyName"));
			Assert.AreEqual(actual.Email, dataRow.Field<string>("Email"));
			Assert.AreEqual(actual.NotifyInternalNews, dataRow.Field<bool>("NotifyInternalNews"));
			Assert.AreEqual(actual.DisplayKnowhowOnPhp, dataRow.Field<bool>("IsDisplayKnowhowOnPhp"));
			CompareUserPreferenceResults(userPreferenceResponse, UserPreference);
		}

		/// <summary>
		/// Scenario: User open user settings after login into the application and passes valid user id
		/// Expectation: Result should not be null and returns the default user preference response
		/// </summary>
		[TestMethod]
		public void GetUserProfileUserPreferenceTest()
		{
			//Arrange
			const int userId = 113724;
			_mockAppUserRepository.Setup(x => x.UserDetails(It.IsAny<int>())).Returns(UserManagementTestData.UserDetailDataSet);
			_mockUserPreferencesRepository.Setup(x => x.GetUserPreference(It.IsAny<int>())).Returns(UserPreference).Verifiable();

			//Act
			var actual = _target.GetUserProfile(userId);

			//Assert
			Assert.IsNotNull(actual);
			var userPreferenceResponse = actual.UserPreferenceResponse;
			Assert.IsNotNull(userPreferenceResponse);
			var dataRow = UserManagementTestData.UserDetailDataSet.Tables[0].Rows[0];
			Assert.AreEqual(actual.FullName, dataRow.Field<string>("FullName"));
			Assert.AreEqual(actual.Telephone, dataRow.Field<string>("Telephone"));
			Assert.AreEqual(actual.CompanyName, dataRow.Field<string>("CompanyName"));
			Assert.AreEqual(actual.Email, dataRow.Field<string>("Email"));
			Assert.AreEqual(actual.NotifyInternalNews, dataRow.Field<bool>("NotifyInternalNews"));
			Assert.AreEqual(actual.DisplayKnowhowOnPhp, dataRow.Field<bool>("IsDisplayKnowhowOnPhp"));
			CompareUserPreferenceResults(userPreferenceResponse, UserPreference);
		}

		/// <summary>
		/// Scenario: User want to save the settings but passes null as argument.
		/// Expectation: Result should not be null and return "Failure" as status
		/// </summary>
		[TestMethod]
		public void UpdateFailureWhenNullTest()
		{
			//Act
			var actual = _target.Update(null);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.Failure, actual.Status);
		}

		/// <summary>
		/// Scenario: User want to change the email address and after entering new email address user press on save button
		/// Expectation: Result should not be null and return "Change" as result
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[TestMethod]
		public void UpdateChangeEmailTest()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
			_mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns((CustomerSSODetailDTO)null);
			_mockAppUserRepository.Setup(x => x.IsEmailAlreadyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
			_mockAppUserRepository.Setup(x => x.UpdateNameAndTelephone(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Verifiable();
			_mockAppUserRepository.Setup(x => x.UpdateEmail(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
			_mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
			_mockUserPreferencesRepository.Setup(x => x.Update(It.IsAny<UserPreference>())).Verifiable();
			_mockHomepageAwarenessRepository.Setup(x => x.RemoveUnpinnedHomepageAwarenessSuggestion(It.IsAny<int>())).Verifiable();
			_mockHomepageBronnenRepository.Setup(x => x.RemoveUnpinnedHomepageBronnenSuggestion(It.IsAny<int>())).Verifiable();
			_mockHomepageDossierRepository.Setup(x => x.RemoveUnpinnedHomepageDossierSuggestion(It.IsAny<int>())).Verifiable();
			_mockUserPreferencesRepository.Setup(x => x.GetUserPreference(It.IsAny<int>())).Returns(UserPreference);

			//Act
			var actual = _target.Update(UpdateUserProfileRequest);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.Change, actual.Status);
			_mockAppUserRepository.Verify();
			_mockUserPreferencesRepository.Verify();
			_mockHomepageAwarenessRepository.Verify();
			_mockHomepageBronnenRepository.Verify();
			_mockHomepageDossierRepository.Verify();
			_mockMailManager.Verify();
		}

		/// <summary>
		/// Scenario: User want to change the email address and but new email domain is not registered with the LI.
		/// Expectation: Result should not be null and return "SsoEmailDomainInvalid" as result
		/// </summary>
		[TestMethod]
		public void UpdateSsoEmailDomainInvalidTest()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
			_mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetail);
			_mockCustomerEmailSuffixRepository.Setup(x => x.GetCustomerEmailSuffixes(It.IsAny<int>())).Returns((ICollection<CustomerEmailSuffix>)null);

			//Act
			var actual = _target.Update(UpdateUserProfileRequest);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.SsoEmailDomainInvalid, actual.Status);
			_mockAppUserRepository.Verify();
			_mockCustomerSsoDetailsRepository.Verify();
			_mockCustomerEmailSuffixRepository.Verify();
		}

		/// <summary>
		/// Scenario: User want to change the email address and but email id already exist.
		/// Expectation: Result should not be null and return "Failure" as result
		/// </summary>
		[TestMethod]
		public void UpdateFailureTest()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
			_mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns((CustomerSSODetailDTO)null);
			_mockAppUserRepository.Setup(x => x.IsEmailAlreadyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

			//Act
			var actual = _target.Update(UpdateUserProfileRequest);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.EmailAlreadyExist, actual.Status);
			_mockAppUserRepository.Verify();
			_mockCustomerSsoDetailsRepository.Verify();
		}

		/// <summary>
		/// Scenario: User want to change preferences
		/// Expectation: Result should not be null and return "Success" as result
		/// </summary>
		[TestMethod]
		public void UpdateSuccessTest()
		{
			//Arrange
			var updateUserProfileRequest = UpdateUserProfileRequest;
			updateUserProfileRequest.IsEmailUpdated = false;
			_mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
			_mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns((CustomerSSODetailDTO)null);
			_mockAppUserRepository.Setup(x => x.IsEmailAlreadyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
			_mockAppUserRepository.Setup(x => x.UpdateNameAndTelephone(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Verifiable();
			_mockUserPreferencesRepository.Setup(x => x.Update(It.IsAny<UserPreference>())).Verifiable();
			_mockHomepageAwarenessRepository.Setup(x => x.RemoveUnpinnedHomepageAwarenessSuggestion(It.IsAny<int>())).Verifiable();
			_mockHomepageBronnenRepository.Setup(x => x.RemoveUnpinnedHomepageBronnenSuggestion(It.IsAny<int>())).Verifiable();
			_mockHomepageDossierRepository.Setup(x => x.RemoveUnpinnedHomepageDossierSuggestion(It.IsAny<int>())).Verifiable();
			_mockUserPreferencesRepository.Setup(x => x.GetUserPreference(It.IsAny<int>())).Returns(UserPreference);

			//Act
			var actual = _target.Update(updateUserProfileRequest);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.Success, actual.Status);
			_mockAppUserRepository.Verify();
			_mockUserPreferencesRepository.Verify();
			_mockHomepageAwarenessRepository.Verify();
			_mockHomepageBronnenRepository.Verify();
			_mockHomepageDossierRepository.Verify();
		}

		/// <summary>
		/// Scenario: Updates the success test with default language.
		/// Expectation: Result should not be null and return "Success" as result
		/// </summary>
		[TestMethod]
		public void UpdateSuccessTestWithNullDefaultLanguage()
		{
			//Arrange
			var updateUserProfileRequest = UpdateUserProfileRequestWithDefaultLanguage;
			updateUserProfileRequest.IsEmailUpdated = false;
			_mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
			_mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns((CustomerSSODetailDTO)null);
			_mockAppUserRepository.Setup(x => x.IsEmailAlreadyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
			_mockAppUserRepository.Setup(x => x.UpdateNameAndTelephone(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Verifiable();
			_mockUserPreferencesRepository.Setup(x => x.Update(It.IsAny<UserPreference>())).Verifiable();
			_mockHomepageAwarenessRepository.Setup(x => x.RemoveUnpinnedHomepageAwarenessSuggestion(It.IsAny<int>())).Verifiable();
			_mockHomepageBronnenRepository.Setup(x => x.RemoveUnpinnedHomepageBronnenSuggestion(It.IsAny<int>())).Verifiable();
			_mockHomepageDossierRepository.Setup(x => x.RemoveUnpinnedHomepageDossierSuggestion(It.IsAny<int>())).Verifiable();
			_mockUserPreferencesRepository.Setup(x => x.GetUserPreference(It.IsAny<int>())).Returns(UserPreference);

			//Act
			var actual = _target.Update(updateUserProfileRequest);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.Success, actual.Status);
			_mockAppUserRepository.Verify();
			_mockUserPreferencesRepository.Verify();
			_mockHomepageAwarenessRepository.Verify();
			_mockHomepageBronnenRepository.Verify();
			_mockHomepageDossierRepository.Verify();
		}

		/// <summary>
		/// Scenario: User want to change preferences when php feature is on and change user layout
		/// Expectation: Result should not be null and return "Success" as result
		/// </summary>
		[TestMethod]
		public void UpdateSuccessWhenUserChangePhpLayoutTest()
		{
			//Arrange
			var updateUserProfileRequest = UpdateUserProfileRequest;
			updateUserProfileRequest.IsEmailUpdated = false;
			updateUserProfileRequest.UserPreferenceRequest.IsShowThreeColumnsOnPhp = false;
			_mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
			_mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns((CustomerSSODetailDTO)null);
			_mockAppUserRepository.Setup(x => x.IsEmailAlreadyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
			_mockAppUserRepository.Setup(x => x.UpdateNameAndTelephone(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Verifiable();
			_mockUserPreferencesRepository.Setup(x => x.Update(It.IsAny<UserPreference>())).Verifiable();
			_mockHomepageAwarenessRepository.Setup(x => x.RemoveUnpinnedHomepageAwarenessSuggestion(It.IsAny<int>())).Verifiable();
			_mockHomepageBronnenRepository.Setup(x => x.RemoveUnpinnedHomepageBronnenSuggestion(It.IsAny<int>())).Verifiable();
			_mockHomepageDossierRepository.Setup(x => x.RemoveUnpinnedHomepageDossierSuggestion(It.IsAny<int>())).Verifiable();
			_mockUserPreferencesRepository.Setup(x => x.GetUserPreference(It.IsAny<int>())).Returns(UserPreference);

			//Act
			var actual = _target.Update(updateUserProfileRequest);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.Success, actual.Status);
			_mockAppUserRepository.Verify();
			_mockUserPreferencesRepository.Verify();
			_mockHomepageAwarenessRepository.Verify();
			_mockHomepageBronnenRepository.Verify();
			_mockHomepageDossierRepository.Verify();
		}

		/// <summary>
		/// Compares the user preference results.
		/// </summary>
		/// <param name="actualResult">The actual result.</param>
		/// <param name="expectedResult">The expected result.</param>
		private static void CompareUserPreferenceResults(UserPreferenceResponse actualResult, UserPreference expectedResult)
		{
			Assert.AreEqual(expectedResult.SendCombineAlertEmail, actualResult.SendCombineAlertEmail);
			Assert.AreEqual(expectedResult.IsShowThreeColumnsOnPhp, actualResult.IsShowThreeColumnsOnPhp);
			Assert.AreEqual(expectedResult.IsShowInternalKnowhowWidgetOnPhp, actualResult.IsShowInternalKnowhowWidgetOnPhp);
			Assert.AreEqual(expectedResult.IsShowSourceWidgetOnPhp, actualResult.IsShowSourceWidgetOnPhp);
			Assert.AreEqual(expectedResult.IsShowAlertWidgetOnPhp, actualResult.IsShowAlertWidgetOnPhp);
			Assert.AreEqual(expectedResult.IsShowDossierWidgetOnPhp, actualResult.IsShowDossierWidgetOnPhp);
			Assert.AreEqual(expectedResult.IsShowLastSearchWidgetOnPhp, actualResult.IsShowLastSearchWidgetOnPhp);
			Assert.AreEqual(expectedResult.IsShowCustomFilterWidgetOnPhp, actualResult.IsShowCustomFilterWidgetOnPhp);
			Assert.AreEqual(expectedResult.IsShowRssFeedWidgetOnPhp, actualResult.IsShowRssFeedWidgetOnPhp);
			Assert.AreEqual(expectedResult.IsShowResultNumber, actualResult.IsShowResultNumber);
			Assert.AreEqual(expectedResult.IsShowPhpSuggestion, actualResult.IsShowPhpSuggestion);
			Assert.AreEqual(expectedResult.SendInternalNewsEmailForNewsCategory, actualResult.SendInternalNewsEmailForNewsCategory);
			Assert.AreEqual(expectedResult.SendInternalNewsEmailForContentCategory, actualResult.SendInternalNewsEmailForContentCategory);
			Assert.AreEqual(expectedResult.SendInternalNewsEmailForWebsiteCategory, actualResult.SendInternalNewsEmailForWebsiteCategory);
			Assert.AreEqual(expectedResult.SendInternalNewsEmailForReleaseCategory, actualResult.SendInternalNewsEmailForReleaseCategory);
			Assert.AreEqual(expectedResult.WettenDocumentOpenPreference, actualResult.WettenDocumentOpenPreference);
			Assert.AreEqual(expectedResult.RechtspraakDocumentOpenPreference, actualResult.RechtspraakDocumentOpenPreference);
		}

		/// <summary>
		/// Scenario: Request to save user's Dossier page sorting preference.
		/// Expectation: The save Dossier page sorting preference function should call to save sort value.
		/// </summary>
		[TestMethod]
		public void SaveDossierPageSortingPreferenceTest()
		{
			//Arrange
			_mockUserPreferencesRepository.Setup(x => x.SaveDossierPageSortingPreference(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
			var request = new UserPreferenceRequest { UserId = 1, SortingDossier = "NAME" };

			//Act
			_target.SaveDossierSortingPreference(request);

			//Assert
			_mockUserPreferencesRepository.Verify();
		}

		/// <summary>
		/// Scenario: Request to save user's Dossier page sorting preference but passes null
		/// Expectation: The save Dossier page sorting preference function should not be call to save sort value.
		/// </summary>
		[TestMethod]
		public void SaveDossierPageSortingPreferenceWithNullTest()
		{
			//Act
			_target.SaveDossierSortingPreference(null);

			//Assert
			_mockUserPreferencesRepository.Verify(x => x.SaveDossierPageSortingPreference(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Request to save user's Alert page sorting preference.
		/// Expectation: The save Alert page sorting preference function should call to save sort value.
		/// </summary>
		[TestMethod]
		public void SaveAlertPageSortingPreferenceTest()
		{
			//Arrange
			_mockUserPreferencesRepository.Setup(x => x.SaveAlertPageSortingPreference(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
			var request = new UserPreferenceRequest { UserId = 1, SortingAlert = "NAME" };

			//Act
			_target.SaveAlertSortingPreference(request);

			//Assert
			_mockUserPreferencesRepository.Verify();
		}

		/// <summary>
		/// Scenario: Request to save user's Alert page sorting preference but passes null
		/// Expectation: The save Alert page sorting preference function should not be call to save sort value.
		/// </summary>
		[TestMethod]
		public void SaveAlertPageSortingPreferenceWithNullTest()
		{
			//Act
			_target.SaveAlertSortingPreference(null);

			//Assert
			_mockUserPreferencesRepository.Verify(x => x.SaveAlertPageSortingPreference(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
		}


		/// <summary>
		/// scenario: Updates the user email with status success
		/// Expectation: Result should not be null and return "Success" as result
		/// </summary>
		[TestMethod]
		public void UpdateUserEmailWithSuccessTest()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
			_mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns((CustomerSSODetailDTO)null);
			_mockCustomerEmailSuffixRepository.Setup(x => x.GetCustomerEmailSuffixes(It.IsAny<int>())).Returns((ICollection<CustomerEmailSuffix>)null);
			_mockAppUserRepository.Setup(x => x.IsEmailAlreadyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
			_mockAppUserRepository.Setup(x => x.UpdateEmail(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
			_mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

			//Act
			var actual = _target.UpdateUserEmail(EmailVerificationData);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.Success, actual);
			_mockAppUserRepository.Verify();
			_mockMailManager.Verify();
		}

		/// <summary>
		/// scenario: Updates the user email with status email already exist
		/// Expectation: Result should not be null and return "EmailAlreadyExist" as result
		/// </summary>
		[TestMethod]
		public void UpdateUserEmailWithEmailAlreadyExistTest()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
			_mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns((CustomerSSODetailDTO)null);
			_mockCustomerEmailSuffixRepository.Setup(x => x.GetCustomerEmailSuffixes(It.IsAny<int>())).Returns((ICollection<CustomerEmailSuffix>)null);
			_mockAppUserRepository.Setup(x => x.IsEmailAlreadyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

			//Act
			var actual = _target.UpdateUserEmail(EmailVerificationData);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.EmailAlreadyExist, actual);
		}

		/// <summary>
		/// scenario: Updates the user email with status sso email domain invalid 
		/// Expectation: Result should not be null and return "SsoEmailDomainInvalid" as result
		/// </summary>
		[TestMethod]
		public void UpdateUserEmailWithSsoEmailDomainInvalidTest()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
			_mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetail);
			_mockCustomerEmailSuffixRepository.Setup(x => x.GetCustomerEmailSuffixes(It.IsAny<int>())).Returns((ICollection<CustomerEmailSuffix>)null);
			_mockAppUserRepository.Setup(x => x.IsEmailAlreadyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

			//Act
			var actual = _target.UpdateUserEmail(EmailVerificationData);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.SsoEmailDomainInvalid, actual);
		}

		/// <summary>
		/// scenario: Updates the user email with status success
		/// Expectation: Result should not be null and return "Success" as result
		/// </summary>
		[TestMethod]
		public void UpdateUserEmailWithEmailSuffixTest()
		{
			//Arrange
			var data = new List<CustomerEmailSuffix>
			{
				new CustomerEmailSuffix
				{
					CompID = 1,
					EmailSuffix ="maulilisso.comx",
					ID = 1
				}
			};
			_mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
			_mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetail);
			_mockCustomerEmailSuffixRepository.Setup(x => x.GetCustomerEmailSuffixes(It.IsAny<int>())).Returns(data);
			_mockAppUserRepository.Setup(x => x.IsEmailAlreadyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

			//Act
			var actual = _target.UpdateUserEmail(EmailVerificationData);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.Success, actual);
		}


		/// <summary>
		/// Scenario: Test method to set user preference of wetten document open with invalid user identifier.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
		[TestMethod]
		public void SetWettenDocumentOpenPreferenceWithInvalidUserIdentifierTest()
		{
			//Act
			_target.SetWettenDocumentOpenPreference(0);

			//Assert
			_mockUserPreferencesRepository.Verify(x => x.SetWettenDocumentOpenPreference(It.IsAny<int>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Test method to set user preference of wetten document open.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
		[TestMethod]
		public void SetWettenDocumentOpenPreferenceTest()
		{
			//Act
			_target.SetWettenDocumentOpenPreference(1);

			//Assert
			_mockUserPreferencesRepository.Verify(x => x.SetWettenDocumentOpenPreference(It.IsAny<int>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to update user preference of wetten document open with invalid preference.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
		[TestMethod]
		public void UpdateWettenDocumentOpenPreferenceWithInvalidPreferenceTest()
		{
			//Act
			var actual = _target.UpdateWettenDocumentOpenPreference(new DocumentOpenPreferenceRequest { UserId = 114907, Preference = "ABC" });

			//Assert
			Assert.AreEqual(ResponseStatus.Invalid, actual);
			_mockUserPreferencesRepository.Verify(x => x.UpdateWettenDocumentOpenPreference(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Test method to update user preference of wetten document open.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
		[TestMethod]
		public void UpdateWettenDocumentOpenPreferenceTest()
		{
			//Act
			var actual = _target.UpdateWettenDocumentOpenPreference(new DocumentOpenPreferenceRequest { UserId = 114907, Preference = DocumentOpenPreferenceType.InView });

			//Assert
			Assert.AreEqual(ResponseStatus.Success, actual);
			_mockUserPreferencesRepository.Verify(x => x.UpdateWettenDocumentOpenPreference(It.IsAny<int>(), It.IsAny<string>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to set user preference of nps email unsubscribe.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void SetNpsEmailUnsubscribedTest()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetCompanyIdByUserId(It.IsAny<int>())).Returns(832);
			_mockAppUserRepository.Setup(x => x.IsValidUser(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

			//Act
			var actual = _target.SetNpsEmailUnsubscribed(124532);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.Success, actual);
			_mockUserPreferencesRepository.Verify(x => x.SetNpsEmailUnsubscribed(It.IsAny<int>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to set user preference of nps email unsubscribe for invalid user.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void SetNpsEmailUnsubscribedForInvalidUserTest()
		{
			//Arrange
			_mockAppUserRepository.Setup(x => x.GetCompanyIdByUserId(It.IsAny<int>())).Returns(832);
			_mockAppUserRepository.Setup(x => x.IsValidUser(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

			//Act
			var actual = _target.SetNpsEmailUnsubscribed(125433);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.Failure, actual);
			_mockUserPreferencesRepository.Verify(x => x.SetNpsEmailUnsubscribed(It.IsAny<int>()), Times.Never);
		}

		#endregion

		#region Test Data

		/// <summary>
		/// Gets the user preference.
		/// </summary>
		/// <value>
		/// The user preference.
		/// </value>
		public static UserPreference UserPreference
		{
			get
			{
				return new UserPreference
				{
					UserID = 113724,
					SendCombineAlertEmail = false,
					IsShowThreeColumnsOnPhp = true,
					IsShowInternalKnowhowWidgetOnPhp = true,
					IsShowSourceWidgetOnPhp = true,
					IsShowAlertWidgetOnPhp = true,
					IsShowDossierWidgetOnPhp = true,
					IsShowLastSearchWidgetOnPhp = true,
					IsShowCustomFilterWidgetOnPhp = true,
					IsShowRssFeedWidgetOnPhp = true,
					IsShowResultNumber = true,
					IsShowPhpSuggestion = true,
					SendInternalNewsEmailForNewsCategory = true,
					SendInternalNewsEmailForContentCategory = false,
					SendInternalNewsEmailForWebsiteCategory = true,
					SendInternalNewsEmailForReleaseCategory = false,
					DefaultLanguage = CultureCode.DutchNetherlands,
					WettenDocumentOpenPreference = DocumentOpenPreferenceType.LegalIntelligence,
					RechtspraakDocumentOpenPreference = DocumentOpenPreferenceType.LegalIntelligence
				};
			}
		}

		/// <summary>
		/// Gets the user preference for display widget.
		/// </summary>
		/// <value>
		/// The user preference for display widget.
		/// </value>
		public static UserPreference UserPreferenceForDisplayWidget
		{
			get
			{
				return new UserPreference
				{
					UserID = 11245,
					SendCombineAlertEmail = false,
					IsShowCustomFilterWidgetOnPhp = false,
					IsShowAlertWidgetOnPhp = true,
					IsShowDossierWidgetOnPhp = true,
					IsShowSourceWidgetOnPhp = true,
					IsShowRssFeedWidgetOnPhp = true,
					IsShowCustomLinkWidgetOnPhp = true,
					SendInternalNewsEmailForNewsCategory = true,
					SendInternalNewsEmailForContentCategory = false,
					SendInternalNewsEmailForWebsiteCategory = true,
					SendInternalNewsEmailForReleaseCategory = false
				};
			}
		}

		/// <summary>
		/// Gets the update user profile request.
		/// </summary>
		/// <value>
		/// The update user profile request.
		/// </value>
		public static UpdateUserProfileRequest UpdateUserProfileRequest
		{
			get
			{
				var updateUserProfileRequest = new UpdateUserProfileRequest
				{
					FullName = "Test User",
					Telephone = "1324567890",
					Email = "testuser@legalintelligence.com",
					UserPreferenceRequest = UserPreferenceRequest,
					EmailTemplateData = EmailTemplate,
					IsEmailUpdated = true,
					Url = "http://10.0.1.213/LIWeb/",
				};
				return updateUserProfileRequest;
			}
		}

		/// <summary>
		/// Gets the user preference request.
		/// </summary>
		/// <value>
		/// The user preference request.
		/// </value>
		public static UserPreferenceRequest UserPreferenceRequest
		{
			get
			{
				var userPreferenceRequest = new UserPreferenceRequest
				{
					IsSendCombineAlertEmail = true,
					IsShowThreeColumnsOnPhp = true,
					IsShowInternalKnowhowWidgetOnPhp = true,
					IsShowSourceWidgetOnPhp = true,
					IsShowAlertWidgetOnPhp = true,
					IsShowDossierWidgetOnPhp = true,
					IsShowLastSearchWidgetOnPhp = true,
					IsShowCustomFilterWidgetOnPhp = true,
					IsShowRssFeedWidgetOnPhp = true,
					IsShowCustomLinkWidgetOnPhp = true,
					IsSendInternalNewsEmailForNewsCategory = true,
					IsSendInternalNewsEmailForWebsiteCategory = true,
					IsSendInternalNewsEmailForContentCategory = false,
					IsSendInternalNewsEmailForReleaseCategory = false,
					DefaultLanguage = CultureCode.DutchNetherlands
				};
				return userPreferenceRequest;
			}
		}

		/// <summary>
		/// Gets the update user profile request with default language.
		/// </summary>
		/// <value>
		/// The update user profile request with default language.
		/// </value>
		private static UpdateUserProfileRequest UpdateUserProfileRequestWithDefaultLanguage
		{
			get
			{
				var updateUserProfileRequest = new UpdateUserProfileRequest
				{
					FullName = "Test User",
					Telephone = "1324567890",
					Email = "testuser@legalintelligence.com",
					UserPreferenceRequest = UserPreferenceRequestWithDefaultLanguage,
					EmailTemplateData = EmailTemplate,
					IsEmailUpdated = true,
					Url = "http://10.0.1.213/LIWeb/",
				};
				return updateUserProfileRequest;
			}
		}

		/// <summary>
		/// Gets the user preference request with default language.
		/// </summary>
		/// <value>
		/// The user preference request with default language.
		/// </value>
		private static UserPreferenceRequest UserPreferenceRequestWithDefaultLanguage
		{
			get
			{
				var userPreferenceRequest = new UserPreferenceRequest
				{
					IsSendCombineAlertEmail = true,
					IsShowThreeColumnsOnPhp = true,
					IsShowInternalKnowhowWidgetOnPhp = true,
					IsShowSourceWidgetOnPhp = true,
					IsShowAlertWidgetOnPhp = true,
					IsShowDossierWidgetOnPhp = true,
					IsShowLastSearchWidgetOnPhp = true,
					IsShowCustomFilterWidgetOnPhp = true,
					IsShowRssFeedWidgetOnPhp = true,
					IsShowCustomLinkWidgetOnPhp = true,
					IsSendInternalNewsEmailForNewsCategory = true,
					IsSendInternalNewsEmailForWebsiteCategory = true,
					IsSendInternalNewsEmailForContentCategory = false,
					IsSendInternalNewsEmailForReleaseCategory = false,
					DefaultLanguage = string.Empty
				};
				return userPreferenceRequest;
			}
		}

		/// <summary>
		/// Gets the email template.
		/// </summary>
		/// <value>
		/// The email template.
		/// </value>
		public static EmailTemplate EmailTemplate
		{
			get
			{
				var globalPlaceholders = new Dictionary<string, string>
					{
						{"test GlobalPlaceholders1", "GlobalPlaceholders 1"},
						{"test GlobalPlaceholders2", "GlobalPlaceholders 2"}
					};

				var innerTemplatePlaceholders = new Dictionary<string, string>
					{
						{"test innerTemplatePlaceholders1", "innerTemplatePlaceholders 1"},
						{"test innerTemplatePlaceholders2", "innerTemplatePlaceholders 2"}
					};

				var templatePlaceholders = new Dictionary<string, Dictionary<string, string>>
					{
						{"test templatePlaceholders1 ", innerTemplatePlaceholders}
					};

				var emailTemplate = new EmailTemplate

				{
					GlobalPlaceholders = globalPlaceholders,
					TemplatePlaceholders = templatePlaceholders
				};
				return emailTemplate;
			}
		}

		/// <summary>
		/// Gets the customer sso detail.
		/// </summary>
		/// <value>
		/// The customer sso detail.
		/// </value>
		private static CustomerSSODetailDTO CustomerSsoDetail
		{
			get
			{
				return new CustomerSSODetailDTO
				{
					UseAlternativeUserIdentification = true,
					ValidateEmailDomain = true
				};
			}
		}

		/// <summary>
		/// Gets the email verification data
		/// </summary>
		/// <value>
		/// The email verification data
		/// </value>
		private static EmailVerificationRequest EmailVerificationData
		{
			get
			{
				return new EmailVerificationRequest
				{
					Email = "maulisso@maulilisso.comx",
					EmailTemplateData = null,
					Url = "http://10.0.1.213/LIWeb/",
					UserId = 115706
				};
			}
		}

		#endregion
	}
}