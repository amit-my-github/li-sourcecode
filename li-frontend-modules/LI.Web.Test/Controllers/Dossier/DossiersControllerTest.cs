using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Core.Security.Cryptography;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.Model.BusinessModel.User;
using LI.Resources.Localization;
using LI.Web.Controllers.Dossier;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Dossier
{
	/// <summary>
	/// Test class for Dossiers controller 
	/// </summary>
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
	[TestClass]
	public class DossiersControllerTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The target controller
		/// </summary>
		private DossiersController _target;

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
		[TestInitialize]
		public void MyTestInitialize()
		{
			InitializeTest();
			_target = new DossiersController
			{
				DossierManagementService = MockDossierManagementServiceProxy,
				NewsletterService = MockNewsletterServiceProxy,
				SourceService = MockSourceServiceProxy,
				WebsiteTourService = MockWebsiteTourServiceProxy,
				UserPreferencesServiceProxy = MockUserPreferencesServiceProxy,
				LoggingService = MockLoggingServiceProxy,
				CrabRequestHandler = MockCrabRequestHandler,
				FileUploader = MockFileUploader,
				CitationService = MockCitationService
			};
			CommonFunction.NpsFeedbackCampaignManager = MockNpsFeedbackCampaignManager;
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
		/// Expectation: Result should not be null.
		/// </summary>
		[TestMethod]
		public void IndexTest()
		{
			//Act
			var actual = _target.Index(null, string.Empty, null, string.Empty) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
		}

		/// <summary>
		/// Scenario: Test Index action when Dossiers tour is auto-triggered.
		/// Expectation: Result should not be null and match with expectation.
		/// </summary>
		[TestMethod]
		public void IndexWithAutoTriggerDossiersTourTest()
		{
			//Arrange
			MockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.Dossiers)).Return(true).IgnoreArguments();
			SessionManager.UserId = 1;
			const bool expectedAutoLaunchDossiersTour = true;

			//Act
			var actual = _target.Index(null, string.Empty, null, string.Empty) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var model = (DossiersViewModel)actual.Model;
			Assert.AreEqual(expectedAutoLaunchDossiersTour, model.AutoLaunchDossiersTour);
		}

		/// <summary>
		/// Scenario: Test Index action when Dossiers tour is not auto-triggered.
		/// Expectation: Result should not be null and match with expectation.
		/// </summary>
		[TestMethod]
		public void IndexWithoutAutoTriggerDossiersTourTest()
		{
			//Arrange
			MockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.Dossiers)).Return(false).IgnoreArguments();

			SessionManager.UserId = 1;
			const bool expectedAutoLaunchDossiersTour = false;

			//Act
			var actual = _target.Index(null, string.Empty, null, string.Empty) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var model = (DossiersViewModel)actual.Model;
			Assert.AreEqual(expectedAutoLaunchDossiersTour, model.AutoLaunchDossiersTour);
		}

		/// <summary>
		/// Scenario: Test Index action when Newsletters tour is auto-triggered.
		/// Expectation: Result should not be null and match with expectation.
		/// </summary>
		[TestMethod]
		public void IndexWithAutoTriggerNewslettersTourTest()
		{
			//Arrange
			MockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.Newsletters)).Return(true);
			SessionManager.UserId = 1;
			const bool expectedAutoLaunchDossiersTour = false;
			const bool expectedAutoLaunchNewslettersTour = true;

			//Act
			var actual = _target.Index(null, string.Empty, null, string.Empty) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var model = (DossiersViewModel)actual.Model;
			Assert.AreEqual(expectedAutoLaunchDossiersTour, model.AutoLaunchDossiersTour);
			Assert.AreEqual(expectedAutoLaunchNewslettersTour, model.AutoLaunchNewslettersTour);
		}

		/// <summary>
		/// Scenario: Test Index action for dossier tour test.
		/// Expectation: Result should not be null and match with expectation.
		/// </summary>
		[TestMethod]
		public void IndexWithoutNewDesignPageFeatureDossiersTourTest()
		{
			//Arrange
			SessionManager.UserId = 1;
			const bool expectedAutoLaunchDossiersTour = false;

			//Act
			var actual = _target.Index(null, string.Empty, null, string.Empty) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var model = (DossiersViewModel)actual.Model;
			Assert.AreEqual(expectedAutoLaunchDossiersTour, model.AutoLaunchDossiersTour);
		}

		/// <summary>
		/// Scenario: Test Index action when user stop tour in session.
		/// Expectation: Result should not be null and match with expectation.
		/// </summary>
		[TestMethod]
		public void IndexWithoutIsAutoLaunchDossiersTourCheckDoneTourTest()
		{
			//Arrange
			SessionManager.IsAutoLaunchDossiersTourCheckDone = true;
			SessionManager.UserId = 1;
			const bool expectedAutoLaunchDossiersTour = false;

			//Act
			var actual = _target.Index(null, string.Empty, null, string.Empty) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var model = (DossiersViewModel)actual.Model;
			Assert.AreEqual(expectedAutoLaunchDossiersTour, model.AutoLaunchDossiersTour);
		}

		/// <summary>
		/// Scenario: Test Index action when li admin has triggered nps manually.
		/// Expectation: Result should not be null and match with expectation.
		/// </summary>
		[TestMethod]
		public void IndexWithNpsTriggeredManuallyTest()
		{
			//Arrange
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
			MockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.Dossiers)).Return(false).IgnoreArguments();

			//Act
			var actual = _target.Index(true, "first", true, string.Empty) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var model = (DossiersViewModel)actual.Model;
			Assert.IsTrue(model.IsTriggeredManually);
			Assert.IsNotNull(model.NpsUsageType);
			Assert.AreEqual("FIRST", model.NpsUsageType);
			Assert.IsFalse(model.AutoLaunchDossiersTour);
			Assert.IsTrue(model.IsNpsStored);
		}

		/// <summary>
		/// Scenario: Test Index action when li admin has triggered nps manually without nps usage type.
		/// Expectation: Result should not be null and match with expectation.
		/// </summary>
		[TestMethod]
		public void IndexWithNpsTriggeredManuallyWithoutNpsUsageTypeTest()
		{
			//Arrange
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
			MockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.Dossiers)).Return(false).IgnoreArguments();

			//Act
			var actual = _target.Index(true, null, false, string.Empty) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var model = (DossiersViewModel)actual.Model;
			Assert.IsTrue(model.IsTriggeredManually);
			Assert.IsNull(model.NpsUsageType);
			Assert.IsFalse(model.AutoLaunchDossiersTour);
			Assert.IsFalse(model.IsNpsStored);
		}

		/// <summary>
		/// Scenario: Test Index action when non li admin has triggered nps manually.
		/// Expectation: Result should not be null and match with expectation.
		/// </summary>
		[TestMethod]
		public void IndexWithNpsTriggeredManuallyNonLIAdminTest()
		{
			//Arrange
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
			MockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.Dossiers)).Return(false).IgnoreArguments();

			//Act
			var actual = _target.Index(true, "first", true, string.Empty) as ViewResult;

			//Assert
			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var model = (DossiersViewModel)actual.Model;
			Assert.IsFalse(model.IsTriggeredManually);
			Assert.IsNull(model.NpsUsageType);
			Assert.IsFalse(model.AutoLaunchDossiersTour);
		}

		/// <summary>
		/// Scenario: Test public dossiers action when user request for public dossier list.
		/// Expectation: Result should not be null and match with expectation.
		/// </summary>
		[TestMethod]
		public void PublicDossiersTest()
		{
			//Act
			var actual = _target.PublicDossiers() as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var model = (DossiersViewModel)actual.Model;
			Assert.IsTrue(model.IsPublicDossierRequest);
		}

		/// <summary>
		/// Scenario: Test SearchDossier action 
		/// Expectation: dossier list should not be null.
		/// </summary>
		[TestMethod]
		public void SearchDossierTest()
		{
			// Arrange
			var response = TestData.DossierListResponseData(true);
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierList(null)).Return(response).IgnoreArguments();
			MockUserPreferencesServiceProxy.Expect(x => x.SaveDossierSortingPreference(null)).IgnoreArguments();

			// Act
			var actual = _target.SearchDossier(TestData.DossierListRequestViewModelData(true)) as JsonResult;

			// Assert
			CheckSearchDossierResponse(actual, response);
		}

		/// <summary>
		/// Scenario: Test SearchDossier action 
		/// Expectation: Searches the dossier with no sort preference change test.
		/// </summary>
		[TestMethod]
		public void SearchDossierWithNoSortPreferenceChangeTest()
		{
			// Arrange
			SessionManager.DossierSortingPreference = "name";
			var response = TestData.DossierListResponseData(true);
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierList(null)).Return(response).IgnoreArguments();
			MockUserPreferencesServiceProxy.Expect(x => x.SaveDossierSortingPreference(null)).IgnoreArguments().Repeat.Never();

			// Act
			var actual = _target.SearchDossier(TestData.DossierListRequestViewModelData(true)) as JsonResult;

			// Assert
			MockUserPreferencesServiceProxy.VerifyAllExpectations();
			CheckSearchDossierResponse(actual, response);
		}

		/// <summary>
		/// Scenario: Test SearchDossier action without navigation 
		/// Expectation: dossier list should not be null and navigation should be null
		/// </summary>
		[TestMethod]
		public void SearchDossierWithoutNavigationTest()
		{
			// Arrange
			var response = TestData.DossierListResponseData(true);
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierList(null)).Return(response).IgnoreArguments();

			// Act
			var actual = _target.SearchDossier(TestData.DossierListRequestViewModelData(false)) as JsonResult;

			//Assert
			CheckSearchDossierResponse(actual, response);
		}

		/// <summary>
		/// Scenario: Test SearchDossier action for null navigation in response 
		/// Expectation: dossier list should not be null and navigation should be null
		/// </summary>
		[TestMethod]
		public void SearchDossierWitNullNavigation()
		{
			// Arrange
			var response = TestData.DossierListResponseData(false);
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierList(null)).Return(response).IgnoreArguments();

			// Act
			var actual = _target.SearchDossier(TestData.DossierListRequestViewModelData(false)) as JsonResult;

			//Assert
			CheckSearchDossierResponse(actual, response, false);
		}

		/// <summary>
		/// Scenario: Test SearchDossier action 
		/// Expectation: dossier list should not be null.
		/// </summary>
		[TestMethod]
		public void SearchArchiveDossiersTest()
		{
			// Arrange
			var response = TestData.ArchiveDossiersListResponseData(true);
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierList(null)).Return(response).IgnoreArguments();
			MockUserPreferencesServiceProxy.Expect(x => x.SaveDossierSortingPreference(null)).IgnoreArguments();

			// Act
			var actual = _target.SearchDossier(TestData.DossierListRequestViewModelData(true)) as JsonResult;

			// Assert
			CheckSearchDossierResponse(actual, response);
		}

		/// <summary>
		/// Scenario: Test GetDossierPreview action 
		/// Expectation: dossier preview response should not be null.
		/// </summary>
		[TestMethod]
		public void GetDossierPreviewTest()
		{
			// Arrange
			var response = TestData.DossierPreviewResponse;
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierPreview(null)).Return(response).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.CompanyId = TestUserData.CompanyId;
			const bool expectedShowChangeFeatures = false;
			const bool expectedShowPdf = false;
			const bool expectedShowXml = false;
			const bool expectedShowDelete = false;
			const string expectedSharedUsers = "testuser1, testuser2, testuser3";
			const string expectedSharing = "Gedeeld (eigenaar) (Delen)";
			const string expectedOwner = "Test User (Eigenaar)";
			const string expectedDossierPermalinkUrl = "https://localhost/LIWeb/Dossiers/";
			const bool expectedShowSharingLink = true;
			MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

			//Act 
			var actual = _target.GetDossierPreview(1470, DataValidator.GetHash("1470")) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			var jsonToken = actual.Parse();
			Assert.AreEqual(response.Remarks, jsonToken.GetObject<string>("Remarks"), "Invalid Remark");
			Assert.AreEqual(expectedShowSharingLink, jsonToken.GetObject<bool>("ShowShare"), "Invalid ShowShare");
			Assert.AreEqual(expectedShowChangeFeatures, jsonToken.GetObject<bool>("ShowChangeFeatures"), "Invalid ShowChangeFeatures");
			Assert.AreEqual(expectedShowPdf, jsonToken.GetObject<bool>("ShowPdf"), "Invalid ShowPdf");
			Assert.AreEqual(expectedShowXml, jsonToken.GetObject<bool>("ShowXml"), "Invalid ShowXml");
			Assert.AreEqual(expectedShowDelete, jsonToken.GetObject<bool>("ShowDelete"), "Invalid ShowDelete");
			Assert.AreEqual(response.ShowChangeOwner, jsonToken.GetObject<bool>("ShowChangeOwner"), "Invalid ShowChangeOwner");
			Assert.AreEqual(response.ShowTagLink, jsonToken.GetObject<bool>("ShowTagLink"), "Invalid ShowTagLink");
			Assert.AreEqual(response.ShowPublicDossierLink, jsonToken.GetObject<bool>("ShowPublicDossierLink"), "Invalid ShowPublicDossierLink");
			Assert.AreEqual(expectedSharedUsers, jsonToken.GetObject<string>("SharedUsers"), "Invalid SharedUsers");
			Assert.AreEqual(expectedSharing, jsonToken.GetObject<string>("Sharing"), "Invalid Sharing");
			Assert.AreEqual(expectedOwner, jsonToken.GetObject<string>("Owner"), "Invalid Owner");
			Assert.AreEqual(expectedDossierPermalinkUrl, jsonToken.GetObject<string>("DossierPermalinkUrl"), "Invalid DossierPermalinkUrl");
		}

		/// <summary>
		/// Scenario: Test GetDossierPreview action which shared with many users 
		/// Expectation: dossier preview response should not be null.
		/// </summary>
		[TestMethod]
		public void GetDossierPreviewSharedWithManyUsersTest()
		{
			// Arrange
			var response = TestData.DossierPreviewResponseSharedWithManyUsers;
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierPreview(null)).Return(response).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.CompanyId = TestUserData.CompanyId;
			const bool expectedShowChangeFeatures = false;
			const bool expectedShowPdf = false;
			const bool expectedShowXml = false;
			const bool expectedShowDelete = false;
			var expectedSharedUsers = "testuser1, testuser2, testuser3, testuser4, testuser5, testuser6, testuser7, testuser8, testuser9, testuser10, testuser11" + TextResourceManager.GetResource(TextResourceKeys.AndMoreUsers, CultureCode.DutchNetherlands);
			const string expectedSharing = "Gedeeld (eigenaar) (Delen)";
			const string expectedOwner = "Test User (Eigenaar)";
			const string expectedDossierPermalinkUrl = "https://localhost/LIWeb/Dossiers/";
			const bool expectedShowSharingLink = true;

			//Act 
			var actual = _target.GetDossierPreview(1470, DataValidator.GetHash("1470")) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			var jsonToken = actual.Parse();
			Assert.AreEqual(response.Remarks, jsonToken.GetObject<string>("Remarks"), "Invalid Remark");
			Assert.AreEqual(expectedShowSharingLink, jsonToken.GetObject<bool>("ShowShare"), "Invalid ShowShare");
			Assert.AreEqual(expectedShowChangeFeatures, jsonToken.GetObject<bool>("ShowChangeFeatures"), "Invalid ShowChangeFeatures");
			Assert.AreEqual(expectedShowPdf, jsonToken.GetObject<bool>("ShowPdf"), "Invalid ShowPdf");
			Assert.AreEqual(expectedShowXml, jsonToken.GetObject<bool>("ShowXml"), "Invalid ShowXml");
			Assert.AreEqual(expectedShowDelete, jsonToken.GetObject<bool>("ShowDelete"), "Invalid ShowDelete");
			Assert.AreEqual(response.ShowChangeOwner, jsonToken.GetObject<bool>("ShowChangeOwner"), "Invalid ShowChangeOwner");
			Assert.AreEqual(response.ShowTagLink, jsonToken.GetObject<bool>("ShowTagLink"), "Invalid ShowTagLink");
			Assert.AreEqual(response.ShowPublicDossierLink, jsonToken.GetObject<bool>("ShowPublicDossierLink"), "Invalid ShowPublicDossierLink");
			Assert.AreEqual(expectedSharedUsers, jsonToken.GetObject<string>("SharedUsers"), "Invalid SharedUsers");
			Assert.AreEqual(expectedSharing, jsonToken.GetObject<string>("Sharing"), "Invalid Sharing");
			Assert.AreEqual(expectedOwner, jsonToken.GetObject<string>("Owner"), "Invalid Owner");
			Assert.AreEqual(expectedDossierPermalinkUrl, jsonToken.GetObject<string>("DossierPermalinkUrl"), "Invalid DossierPermalinkUrl");
		}

		/// <summary>
		/// Scenario: Test GetDossierPreview action which shared to another company users 
		/// Expectation: dossier preview response should not be null.
		/// </summary>
		[TestMethod]
		public void GetDossierPreviewSharedToAnotherCompanyUsersTest()
		{
			// Arrange
			var response = TestData.DossierPreviewResponseSharedWithAnotherCompanyUsers;
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierPreview(null)).Return(response).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.CompanyId = TestUserData.CompanyId;
			const bool expectedShowChangeFeatures = false;
			const bool expectedShowPdf = false;
			const bool expectedShowXml = false;
			const bool expectedShowDelete = false;
			const string expectedSharedUsers = "dossier shared with 3 other people";
			const string expectedSharing = "Gedeeld (eigenaar) (Delen)";
			const string expectedOwner = "Test User (Eigenaar)";
			const string expectedDossierPermalinkUrl = "https://localhost/LIWeb/Dossiers/";
			const bool expectedShowSharingLink = true;

			//Act 
			var actual = _target.GetDossierPreview(1470, DataValidator.GetHash("1470")) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			var jsonToken = actual.Parse();
			Assert.AreEqual(response.Remarks, jsonToken.GetObject<string>("Remarks"), "Invalid Remark");
			Assert.AreEqual(expectedShowSharingLink, jsonToken.GetObject<bool>("ShowShare"), "Invalid ShowShare");
			Assert.AreEqual(expectedShowChangeFeatures, jsonToken.GetObject<bool>("ShowChangeFeatures"), "Invalid ShowChangeFeatures");
			Assert.AreEqual(expectedShowPdf, jsonToken.GetObject<bool>("ShowPdf"), "Invalid ShowPdf");
			Assert.AreEqual(expectedShowXml, jsonToken.GetObject<bool>("ShowXml"), "Invalid ShowXml");
			Assert.AreEqual(expectedShowDelete, jsonToken.GetObject<bool>("ShowDelete"), "Invalid ShowDelete");
			Assert.AreEqual(response.ShowChangeOwner, jsonToken.GetObject<bool>("ShowChangeOwner"), "Invalid ShowChangeOwner");
			Assert.AreEqual(response.ShowTagLink, jsonToken.GetObject<bool>("ShowTagLink"), "Invalid ShowTagLink");
			Assert.AreEqual(response.ShowPublicDossierLink, jsonToken.GetObject<bool>("ShowPublicDossierLink"), "Invalid ShowPublicDossierLink");
			Assert.AreEqual(expectedSharedUsers, jsonToken.GetObject<string>("SharedUsers"), "Invalid SharedUsers");
			Assert.AreEqual(expectedSharing, jsonToken.GetObject<string>("Sharing"), "Invalid Sharing");
			Assert.AreEqual(expectedOwner, jsonToken.GetObject<string>("Owner"), "Invalid Owner");
			Assert.AreEqual(expectedDossierPermalinkUrl, jsonToken.GetObject<string>("DossierPermalinkUrl"), "Invalid DossierPermalinkUrl");
		}

		/// <summary>
		/// Scenario: Test GetDossierPreview action for external dossier
		/// Expectation: dossier preview response should not be null.
		/// </summary>
		[TestMethod]
		public void GetDossierPreviewForExternalDossierTest()
		{
			// Arrange
			var response = TestData.DossierPreviewResponseWithExternalDossier;
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierPreview(null)).Return(response).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.CompanyId = TestUserData.CompanyId;
			const bool expectedShowChangeFeatures = false;
			const bool expectedShowPdf = false;
			const bool expectedShowXml = false;
			const bool expectedShowDelete = false;
			const string expectedSharedUsers = "dossier shared with 3 other people";
			const string expectedSharing = "";
			const string expectedOwner = "Test User (Eigenaar)";
			const string expectedDossierPermalinkUrl = "https://localhost/LIWeb/Dossiers/";
			const bool expectedShowSharingLink = true;

			//Act 
			var actual = _target.GetDossierPreview(1470, DataValidator.GetHash("1470")) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			var jsonToken = actual.Parse();
			Assert.AreEqual(response.Remarks, jsonToken.GetObject<string>("Remarks"), "Invalid Remark");
			Assert.AreEqual(expectedShowSharingLink, jsonToken.GetObject<bool>("ShowShare"), "Invalid ShowShare");
			Assert.AreEqual(expectedShowChangeFeatures, jsonToken.GetObject<bool>("ShowChangeFeatures"), "Invalid ShowChangeFeatures");
			Assert.AreEqual(expectedShowPdf, jsonToken.GetObject<bool>("ShowPdf"), "Invalid ShowPdf");
			Assert.AreEqual(expectedShowXml, jsonToken.GetObject<bool>("ShowXml"), "Invalid ShowXml");
			Assert.AreEqual(expectedShowDelete, jsonToken.GetObject<bool>("ShowDelete"), "Invalid ShowDelete");
			Assert.AreEqual(response.ShowChangeOwner, jsonToken.GetObject<bool>("ShowChangeOwner"), "Invalid ShowChangeOwner");
			Assert.AreEqual(response.ShowTagLink, jsonToken.GetObject<bool>("ShowTagLink"), "Invalid ShowTagLink");
			Assert.AreEqual(response.ShowPublicDossierLink, jsonToken.GetObject<bool>("ShowPublicDossierLink"), "Invalid ShowPublicDossierLink");
			Assert.AreEqual(expectedSharedUsers, jsonToken.GetObject<string>("SharedUsers"), "Invalid SharedUsers");
			Assert.AreEqual(expectedSharing, jsonToken.GetObject<string>("Sharing"), "Invalid Sharing");
			Assert.AreEqual(expectedOwner, jsonToken.GetObject<string>("Owner"), "Invalid Owner");
			Assert.AreEqual(expectedDossierPermalinkUrl, jsonToken.GetObject<string>("DossierPermalinkUrl"), "Invalid DossierPermalinkUrl");
		}

		/// <summary>
		/// Scenario: Test GetDossierPreview action for logged in user not as dossier owner
		/// Expectation: user should get change feature rights
		/// </summary>
		[TestMethod]
		public void GetDossierPreviewWithNotSameUserIdTest()
		{
			// Arrange
			var response = TestData.DossierPreviewResponseWithNotSameUserId;
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierPreview(null)).Return(response).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.CompanyId = TestUserData.CompanyId;
			SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator };
			const bool expectedShowChangeFeatures = true;
			const bool expectedShowPdf = true;
			const bool expectedShowXml = true;
			const bool expectedShowDelete = true;
			var expectedSharedUsers = "testuser1, testuser2, testuser3, testuser4, testuser5, testuser6, testuser7, testuser8, testuser9, testuser10" + TextResourceManager.GetResource(TextResourceKeys.AndMoreUsers, CultureCode.DutchNetherlands);
			const string expectedOwner = "Test User (Eigenaar)";
			const string expectedDossierPermalinkUrl = "https://localhost/LIWeb/Dossiers/";
			const bool expectedShowSharingLink = false;

			//Act 
			var actual = _target.GetDossierPreview(1470, DataValidator.GetHash("1470")) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			var jsonToken = actual.Parse();

			Assert.AreEqual(response.Remarks, jsonToken.GetObject<string>("Remarks"), "Invalid Remark");
			Assert.AreEqual(expectedShowSharingLink, jsonToken.GetObject<bool>("ShowShare"), "Invalid ShowShare");
			Assert.AreEqual(expectedShowChangeFeatures, jsonToken.GetObject<bool>("ShowChangeFeatures"), "Invalid ShowChangeFeatures");
			Assert.AreEqual(expectedShowPdf, jsonToken.GetObject<bool>("ShowPdf"), "Invalid ShowPdf");
			Assert.AreEqual(expectedShowXml, jsonToken.GetObject<bool>("ShowXml"), "Invalid ShowXml");
			Assert.AreEqual(expectedShowDelete, jsonToken.GetObject<bool>("ShowDelete"), "Invalid ShowDelete");
			Assert.AreEqual(response.ShowChangeOwner, jsonToken.GetObject<bool>("ShowChangeOwner"), "Invalid ShowChangeOwner");
			Assert.AreEqual(response.ShowTagLink, jsonToken.GetObject<bool>("ShowTagLink"), "Invalid ShowTagLink");
			Assert.AreEqual(response.ShowPublicDossierLink, jsonToken.GetObject<bool>("ShowPublicDossierLink"), "Invalid ShowPublicDossierLink");
			Assert.AreEqual(expectedSharedUsers, jsonToken.GetObject<string>("SharedUsers"), "Invalid SharedUsers");
			Assert.AreEqual(expectedOwner, jsonToken.GetObject<string>("Owner"), "Invalid Owner");
			Assert.AreEqual(expectedDossierPermalinkUrl, jsonToken.GetObject<string>("DossierPermalinkUrl"), "Invalid DossierPermalinkUrl");
		}

		/// <summary>
		/// Scenario: Test GetDossierPreview action for dossier not shared to anyone
		/// Expectation: dossier preview response should not be null and shared list should be null
		/// </summary>
		[TestMethod]
		public void GetDossierPreviewNotSharedToAnyoneTest()
		{
			// Arrange
			var response = TestData.DossierPreviewResponseNotSharedToAnyone;
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierPreview(null)).Return(response).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.CompanyId = TestUserData.CompanyId;
			const bool expectedShowChangeFeatures = false;
			const bool expectedShowPdf = false;
			const bool expectedShowXml = false;
			const bool expectedShowDelete = false;
			const string expectedOwner = "Test User (Eigenaar)";
			const string expectedDossierPermalinkUrl = "https://localhost/LIWeb/Dossiers/";
			const bool expectedShowSharingLink = true;

			//Act 
			var actual = _target.GetDossierPreview(1470, DataValidator.GetHash("1470")) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			var jsonToken = actual.Parse();
			Assert.AreEqual(response.Remarks, jsonToken.GetObject<string>("Remarks"), "Invalid Remark");
			Assert.AreEqual(expectedShowSharingLink, jsonToken.GetObject<bool>("ShowShare"), "Invalid ShowShare");
			Assert.AreEqual(expectedShowChangeFeatures, jsonToken.GetObject<bool>("ShowChangeFeatures"), "Invalid ShowChangeFeatures");
			Assert.AreEqual(expectedShowPdf, jsonToken.GetObject<bool>("ShowPdf"), "Invalid ShowPdf");
			Assert.AreEqual(expectedShowXml, jsonToken.GetObject<bool>("ShowXml"), "Invalid ShowXml");
			Assert.AreEqual(expectedShowDelete, jsonToken.GetObject<bool>("ShowDelete"), "Invalid ShowDelete");
			Assert.AreEqual(response.ShowChangeOwner, jsonToken.GetObject<bool>("ShowChangeOwner"), "Invalid ShowChangeOwner");
			Assert.AreEqual(response.ShowTagLink, jsonToken.GetObject<bool>("ShowTagLink"), "Invalid ShowTagLink");
			Assert.AreEqual(response.ShowPublicDossierLink, jsonToken.GetObject<bool>("ShowPublicDossierLink"), "Invalid ShowPublicDossierLink");
			Assert.IsNull(jsonToken.GetObject<string>("SharedUsers"), "Invalid SharedUsers");
			Assert.AreEqual(expectedOwner, jsonToken.GetObject<string>("Owner"), "Invalid Owner");
			Assert.AreEqual(expectedDossierPermalinkUrl, jsonToken.GetObject<string>("DossierPermalinkUrl"), "Invalid DossierPermalinkUrl");
		}

		/// <summary>
		/// Scenario: Test GetDossierPreview action for no access to dossier 
		/// Expectation: Method should return bad request
		/// </summary>
		[TestMethod]
		public void GetDossierPreviewForNoAccessTest()
		{
			// Arrange
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierPreview(null)).Return(TestData.DossierPreviewResponseWithNoAccess).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.CompanyId = TestUserData.CompanyId;

			//Act 
			var actual = _target.GetDossierPreview(1470, DataValidator.GetHash("1470")) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test GetDossierPreview action for dossier shared to me
		/// Expectation: user should get change feature rights
		/// </summary>
		[TestMethod]
		public void DossierPreviewResponseWithTomeSharedAsUser()
		{
			// Arrange
			var response = TestData.DossierPreviewResponseWithTomeSharedAsUser;
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierPreview(null)).Return(response).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.CompanyId = TestUserData.CompanyId;
			SessionManager.UserRoles = new List<string> { UserRole.LegalIntelligenceAdministrator };
			const bool expectedShowChangeFeatures = true;
			const bool expectedShowPdf = true;
			const bool expectedShowXml = true;
			const bool expectedShowDelete = true;
			var expectedSharedUsers = "testuser1, testuser2, testuser3, testuser4, testuser5, testuser6, testuser7, testuser8, testuser9, testuser10" + TextResourceManager.GetResource(TextResourceKeys.AndMoreUsers, CultureCode.DutchNetherlands);
			const string expectedOwner = "Test User (Eigenaar)";
			const string expectedDossierPermalinkUrl = "https://localhost/LIWeb/Dossiers/";
			const bool expectedShowSharingLink = false;

			//Act 
			var actual = _target.GetDossierPreview(1470, DataValidator.GetHash("1470")) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			var jsonToken = actual.Parse();
			Assert.AreEqual(response.Remarks, jsonToken.GetObject<string>("Remarks"), "Invalid Remark");
			Assert.AreEqual(expectedShowSharingLink, jsonToken.GetObject<bool>("ShowShare"), "Invalid ShowShare");
			Assert.AreEqual(expectedShowChangeFeatures, jsonToken.GetObject<bool>("ShowChangeFeatures"), "Invalid ShowChangeFeatures");
			Assert.AreEqual(expectedShowPdf, jsonToken.GetObject<bool>("ShowPdf"), "Invalid ShowPdf");
			Assert.AreEqual(expectedShowXml, jsonToken.GetObject<bool>("ShowXml"), "Invalid ShowXml");
			Assert.AreEqual(expectedShowDelete, jsonToken.GetObject<bool>("ShowDelete"), "Invalid ShowDelete");
			Assert.AreEqual(response.ShowChangeOwner, jsonToken.GetObject<bool>("ShowChangeOwner"), "Invalid ShowChangeOwner");
			Assert.AreEqual(response.ShowTagLink, jsonToken.GetObject<bool>("ShowTagLink"), "Invalid ShowTagLink");
			Assert.AreEqual(response.ShowPublicDossierLink, jsonToken.GetObject<bool>("ShowPublicDossierLink"), "Invalid ShowPublicDossierLink");
			Assert.AreEqual(expectedSharedUsers, jsonToken.GetObject<string>("SharedUsers"), "Invalid SharedUsers");
			Assert.AreEqual(expectedOwner, jsonToken.GetObject<string>("Owner"), "Invalid Owner");
			Assert.AreEqual(expectedDossierPermalinkUrl, jsonToken.GetObject<string>("DossierPermalinkUrl"), "Invalid DossierPermalinkUrl");
		}

		/// <summary>
		/// Scenario: Test GetDossierPreview action for passing invalid hash
		/// Expectation: Method should return bad request
		/// </summary>
		[TestMethod]
		public void GetDossierPreviewForIncorrectHash()
		{
			//Act 
			var actual = _target.GetDossierPreview(1470, DataValidator.GetHash("1")) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test load delete dossier action
		/// Expectation: Result should not be null.
		/// </summary>
		[TestMethod]
		public void LoadDeleteDossierTest()
		{
			// Act
			var actual = _target.LoadDeleteDossier(TestData.DeleteMultipleDossierViewModel) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as DeleteDossierViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.IsNotNull(viewModel.SelectedDossiers, "Selected Items should not be null");
			Assert.IsNotNull(viewModel.PrivateNoteDossiers, "PrivateNoteDossiers should not be null");
		}

		/// <summary>
		/// Scenario: Test method for LoadDeleteDossier with sharing type private.
		/// Expectation: Test method should return DeleteDossierViewModel with message showing dossier as private 
		/// </summary>
		[TestMethod]
		public void LoadDeleteDossierWithSharingTypePrivateTest()
		{
			// Arrange
			var dossierId = 1470L;
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierDeleteOptions(null)).Return(new DeleteDossierResponse { PrivateNoteDossierIds = new List<long> { dossierId } }).IgnoreArguments();
			MockDossierManagementServiceProxy.Expect(x => x.GetSharingInformation(0, 0)).Return(DossierDataPrivate).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;

			//Act
			var actual = _target.LoadDeleteDossier(TestData.DeleteDossierViewModel) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual);
			var viewModel = actual.Model as DeleteDossierViewModel;
			Assert.IsNotNull(viewModel);
			Assert.IsNotNull(viewModel.SelectedDossiers);
			Assert.IsTrue(viewModel.SelectedDossiers.Count == 1);
			Assert.AreEqual(dossierId, viewModel.SelectedDossiers.First().DossierId);
			Assert.IsNotNull(viewModel.PrivateNoteDossiers);
			Assert.IsTrue(viewModel.PrivateNoteDossiers.Count == 1);
			Assert.AreEqual(dossierId, viewModel.PrivateNoteDossiers.First().Key);
			Assert.AreEqual("You are removing a dossier. This action can not be undone. Are you sure?", viewModel.Message);
		}

		/// <summary>
		/// Scenario: Test method for LoadDeleteDossier with sharing type shared.
		/// Expectation: Test method should return DeleteDossierViewModel with message showing dossier as shared 
		/// </summary>
		[TestMethod]
		public void LoadDeleteDossierWithSharingTypeSharedTest()
		{
			// Arrange
			MockDossierManagementServiceProxy.Expect(x => x.GetSharingInformation(0, 0)).Return(DossierDataShared).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;

			//Act
			var actual = _target.LoadDeleteDossier(TestData.DeleteDossierViewModel) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual);
			var viewModel = actual.Model as DeleteDossierViewModel;
			Assert.IsNotNull(viewModel);
			Assert.AreEqual("You are removing a dossier. This action can not be undone. Are you sure?  Note: This dossier is shared with one or more users. After delete, the users with whom the dossier is shared will no longer have access on the dossier.", viewModel.Message);
		}

		/// <summary>
		/// Scenario: Test method for LoadDeleteDossier with sharing type shared user.
		/// Expectation: Test method should return DeleteDossierViewModel with message showing dossier as shared user
		/// </summary>
		[TestMethod]
		public void LoadDeleteDossierWithSharingTypeSharedUserTest()
		{
			// Arrange
			MockDossierManagementServiceProxy.Expect(x => x.GetSharingInformation(0, 0)).Return(DossierDataSharedUser).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;

			//Act
			var actual = _target.LoadDeleteDossier(TestData.DeleteDossierViewModel) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual);
			var viewModel = actual.Model as DeleteDossierViewModel;
			Assert.IsNotNull(viewModel);
			Assert.AreEqual("This dossier is shared with you. Deleting dossier would remove your access on this dossier.This action can not be undone. Are you sure?", viewModel.Message);
		}
		/// <summary>
		/// Scenario: Test delete dossier action
		/// Expectation: Method should return success 
		/// </summary>
		[TestMethod]
		public void DeleteDossierTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.DeleteDossier(null)).Return(ResponseStatus.Success).IgnoreArguments();

			// Act
			var actual = _target.DeleteDossier(TestData.DeleteDossierViewModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
		}

		/// <summary>
		/// Scenario: Test delete dossier action for unsuccessful attempt
		/// Expectation: Method should return bad request
		/// </summary>
		[TestMethod]
		public void DeleteDossierFailureTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.DeleteDossier(null)).Return(ResponseStatus.Failure).IgnoreArguments();

			// Act
			var actual = _target.DeleteDossier(TestData.DeleteDossierViewModel) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test LoadEditDossier action 
		/// Expectation: Response should not be null.
		/// </summary>
		[TestMethod]
		public void LoadEditDossierTest()
		{
			//Arrange
			SessionManager.UserId = TestUserData.UserId;
			const int dossierId = 1297;
			var hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));
			var response = TestData.ChangeDossierResponse;
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierForUpdate(0, 0)).Return(response).IgnoreArguments();

			// Act
			var actual = _target.LoadEditDossier(dossierId, hash) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as EditDossierViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(dossierId, viewModel.DossierId, "Invalid DossierId");
			Assert.AreEqual(response.Remarks, viewModel.Remarks, "Invalid Remarks");
			Assert.AreEqual(response.Name, viewModel.Name, "Invalid Name");
			Assert.AreEqual(hash, viewModel.Hash, "Invalid Hash");
			Assert.AreEqual(response.OwnerId, viewModel.OwnerId, "Invalid OwnerId");
		}

		/// <summary>
		/// Scenario: Test LoadEditDossier action for passing invalid hash
		/// Expectation: Method should return bad request
		/// </summary>
		[TestMethod]
		public void LoadEditDossierForInvalidHashTest()
		{
			// Act
			var actual = _target.LoadEditDossier(1297, DataValidator.GetHash("1")) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test LoadEditDossier action for not logged in user
		/// Expectation: Method should return success as false
		/// </summary>
		[TestMethod]
		public void LoadEditDossierForNotLoggedInUserTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierForUpdate(0, 0)).Return(TestData.ChangeDossierResponse).IgnoreArguments();

			// Act
			var actual = _target.LoadEditDossier(1297, DataValidator.GetHash("1297")) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
		}

		/// <summary>
		/// Scenario: Test SaveEditDossier action for successful attempt
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void EditDossierSuccessTest()
		{
			//Arrange
			var response = TestData.EditDossierViewModel;
			MockDossierManagementServiceProxy.Expect(x => x.UpdateDossier(null)).Return(ResponseStatus.Success).IgnoreArguments();

			//Act
			var actual = _target.SaveEditDossier(response) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(response.DossierId, actual.GetObject<long>("response.DossierId"), "Invalid DossierId");
			Assert.AreEqual(response.Remarks, actual.GetObject<string>("response.Remarks"), "Invalid Remarks");
			Assert.AreEqual(response.Name, actual.GetObject<string>("response.Name"), "Invalid Name");
			Assert.AreEqual(response.OwnerId, actual.GetObject<int>("response.OwnerId"), "Invalid OwnerId");
			Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
			Assert.AreEqual(TextResources.EditDossierDossierUpdated, actual.GetObject<string>("response.FrontEndActionMessageViewModel.Message"), "Invalid Message");
		}

		/// <summary>
		/// Scenario: Test SaveEditDossier action for not found dossier
		/// Expectation: Method should return message for not found dossier
		/// </summary>
		[TestMethod]
		public void EditDossierNotFoundDossierTest()
		{
			//Arrange
			var response = TestData.EditDossierViewModel;
			MockDossierManagementServiceProxy.Expect(x => x.UpdateDossier(null)).Return(ResponseStatus.NotFound).IgnoreArguments();

			//Act
			var actual = _target.SaveEditDossier(response) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(response.DossierId, actual.GetObject<long>("response.DossierId"), "Invalid DossierId");
			Assert.AreEqual(response.Remarks, actual.GetObject<string>("response.Remarks"), "Invalid Remarks");
			Assert.AreEqual(response.Name, actual.GetObject<string>("response.Name"), "Invalid Name");
			Assert.AreEqual(response.OwnerId, actual.GetObject<int>("response.OwnerId"), "Invalid OwnerId");
			Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
			Assert.AreEqual(TextResources.EditDossierNotFound, actual.GetObject<string>("response.FrontEndActionMessageViewModel.Message"), "Invalid Message");
		}

		/// <summary>
		/// Scenario: Test SaveEditDossier action for no access to dossier 
		/// Expectation: Method should return bad request
		/// </summary>
		[TestMethod]
		public void EditDossierForNoAccessTest()
		{
			//Arrange
			var response = TestData.EditDossierViewModel;
			MockDossierManagementServiceProxy.Expect(x => x.UpdateDossier(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();

			//Act
			var actual = _target.SaveEditDossier(response) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test SaveEditDossier action for invalid hash
		/// Expectation: Method should return bad request
		/// </summary>
		[TestMethod]
		public void EditDossierForInvalidHashTest()
		{
			//Act
			var actual = _target.SaveEditDossier(TestData.EditDossierViewModelInvalidHash) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test SaveEditDossier  action for invalid data to fail validation
		/// Expectation: Method should return bad request
		/// </summary>
		[TestMethod]
		public void EditDossierForInvalidModelTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.UpdateDossier(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();
			ValidateModel(_target, TestData.EditDossierViewModelInvalidModel);

			//Act
			var actual = _target.SaveEditDossier(TestData.EditDossierViewModelInvalidModel) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test LoadTagDossier  action
		/// Expectation: Result should not be null 
		/// </summary>
		[TestMethod]
		public void LoadTagDossierTest()
		{
			//Arrange
			var request = TestData.TagViewModelDossier;
			var response = TestData.DossierTagResponse;
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierTagDetails(0, 0)).Return(response).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;

			// Act
			var actual = _target.LoadTagDossier(TestData.TagViewModelDossier) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as TagDossierViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(request.DossierId, viewModel.DossierId, "Invalid DossierId");
			Assert.AreEqual(response.Name, viewModel.DossierName, "Invalid DossierName");
			Assert.AreEqual(request.Hash, viewModel.Hash, "Invalid Hash");
			Assert.IsNotNull(viewModel.TagItemsViewModels, "TagItemsViewModels should not be null");
		}

		/// <summary>
		/// Scenario: Test LoadTagDossier  action for invalid hash
		/// Expectation: Method should return bad request
		/// </summary>
		[TestMethod]
		public void LoadTagDossierForInvalidHashTest()
		{
			// Act
			var actual = _target.LoadTagDossier(TestData.TagViewModelDossierInvalidHash) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test SaveTagDossier action
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void SaveTagDossierTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.SaveDossierTagRequest(TestData.DossierTagRequestData))
									.Return(ResponseStatus.Success).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;

			// Act
			var actual = _target.SaveTagDossier(TestData.TagDossierViewModelData) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
		}

		/// <summary>
		/// Scenario: Test SaveTagDossier  action for invalid hash
		/// Expectation: Method should return bad request
		/// </summary>
		[TestMethod]
		public void SaveTagDossierForInvalidHashTest()
		{
			// Act
			var actual = _target.SaveTagDossier(TestData.TagViewModelDossierInvalidHash) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test SaveTagDossier action for no access
		/// Expectation: Method should return bad request
		/// </summary>
		[TestMethod]
		public void SaveTagDossierForNoAccessTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.SaveDossierTagRequest(TestData.DossierTagRequestData))
								   .Return(ResponseStatus.NoAccess).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;

			// Act
			var actual = _target.SaveTagDossier(TestData.TagDossierViewModelData) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test SaveTagDossier action for reaching tag max length
		/// Expectation: Method should return message for max length reached 
		/// </summary>
		[TestMethod]
		public void SaveTagDossierForTagMaxLengthReachedTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.SaveDossierTagRequest(TestData.DossierTagRequestData)).Return(ResponseStatus.Success).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;

			// Act
			var actual = _target.SaveTagDossier(TagDossierViewModelDataForTagMaxLengthReached) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
			Assert.AreEqual(TextResources.TagMessageTagNameMoreThanMaxLength, actual.GetObject<string>("response"), "Invalid Message");
		}

		/// <summary>
		/// Scenario: Test SaveTagDossier action for duplicate tags
		/// Expectation: Method should return message for duplicate tags
		/// </summary>
		[TestMethod]
		public void SaveTagDossierForDuplicateTagsTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.SaveDossierTagRequest(TestData.DossierTagRequestData)).Return(ResponseStatus.Success).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;

			// Act
			var actual = _target.SaveTagDossier(TestData.DuplicateTagsDossierViewModelData) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
			Assert.AreEqual(TextResources.TagMessageDuplicateTagName, actual.GetObject<string>("response"), "Invalid Message");
		}

		/// <summary>
		/// Scenario: Test SaveTagDossier action for same tag and message
		/// Expectation: Method should return message for same tag and message
		/// </summary>
		[TestMethod]
		public void SaveTagDossierForSameTagAndMessageTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.SaveDossierTagRequest(TestData.DossierTagRequestData)).Return(ResponseStatus.Success).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;


			// Act
			var actual = _target.SaveTagDossier(TestData.DuplicateTagAndMessageDossierViewModelData) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
			Assert.AreEqual(TextResources.TagMessageTagNameAlreadyExist, actual.GetObject<string>("response"), "Invalid Message");
		}

		/// <summary>
		/// Scenario: Test SaveTagDossier action for no logged in user
		/// Expectation: Method should return success as false
		/// </summary>
		[TestMethod]
		public void SaveTagDossierForNoLoggedInUserTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.SaveDossierTagRequest(TestData.DossierTagRequestData)).Return(ResponseStatus.Success).IgnoreArguments();

			// Act
			var actual = _target.SaveTagDossier(TestData.TagDossierViewModelData) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
		}

		/// <summary>
		/// Scenario: Test MoveToMyDossier action for successful attempt
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void MoveToMyDossierTest()
		{
			// Arrange
			MockDossierManagementServiceProxy.Expect(x => x.UpdateShareDossier(TestData.UpdateShareDossierData)).Return(ResponseStatus.Success).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;

			//Act
			var actual = _target.MoveToMyDossier(1470, DataValidator.GetHash("1470")) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
		}

		/// <summary>
		/// Scenario: Test MoveToMyDossier  action for invalid hash
		/// Expectation: Method should return bad request
		/// </summary>
		[TestMethod]
		public void MoveToMyDossierForInvalidHashTest()
		{
			//Act
			var actual = _target.MoveToMyDossier(1470, DataValidator.GetHash("1")) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test MoveToMyDossier  action for no access
		/// Expectation: Method should return bad request
		/// </summary>
		[TestMethod]
		public void MoveToMyDossierForNoAccessTest()
		{
			// Arrange
			MockDossierManagementServiceProxy.Expect(x => x.UpdateShareDossier(TestData.UpdateShareDossierData)).Return(ResponseStatus.NoAccess).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;

			//Act
			var actual = _target.MoveToMyDossier(1470, DataValidator.GetHash("1470")) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test LoadChangeDossierOwner action
		/// Expectation: Result should not be null
		/// </summary>
		[TestMethod]
		public void LoadChangeDossierOwnerTest()
		{
			//Arrange
			var response = TestData.DossierOwnerResponseData;
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierOwnerInformation(null)).Return(response).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;

			// Act
			var actual = _target.LoadChangeDossierOwner(TestData.DossierIds) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as ChangeDossierOwnerViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.IsNotNull(viewModel.DossierOwnerResponses, "DossierOwnerResponses should not be null");
			Assert.AreEqual(response.Count, viewModel.DossierOwnerResponses.Count, "Invalid Count");
		}

		/// <summary>
		/// Scenario: Test SaveChangeDossierOwner action for successful attempt
		/// Expectation: Method should return message for success
		/// </summary>
		[TestMethod]
		public void SaveChangeDossierOwnerTest()
		{
			// Arrange
			SessionManager.UserId = TestUserData.UserId;
			MockDossierManagementServiceProxy.Expect(x => x.ChangeDossierOwner(TestData.ChangeDossierOwnerRequestData)).Return(ResponseStatus.Success).IgnoreArguments();

			// Act
			var actual = _target.SaveChangeDossierOwner(TestData.DossierOwnerListModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
		}

		/// <summary>
		/// Scenario: Test SaveChangeDossierOwner  action for no access
		/// Expectation: Method should return bad request
		/// </summary>
		[TestMethod]
		public void SaveChangeDossierOwnerForNoAccessTest()
		{
			// Arrange
			SessionManager.UserId = TestUserData.UserId;
			MockDossierManagementServiceProxy.Expect(x => x.ChangeDossierOwner(TestData.ChangeDossierOwnerRequestData)).Return(ResponseStatus.NoAccess).IgnoreArguments();

			// Act
			var actual = _target.SaveChangeDossierOwner(TestData.DossierOwnerListModel) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test SaveChangeDossierOwner action for no logged in user
		/// Expectation: Method should return status as false
		/// </summary>
		[TestMethod]
		public void ChangeDossierOwnerForNoLoggedInUserNull()
		{
			// Act
			var actual = _target.SaveChangeDossierOwner(TestData.DossierOwnerListModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
		}

		/// <summary>
		/// Scenario: Test LoadAddDossiersOnHomepage action 
		/// Expectation: Result should not be null
		/// </summary>
		[TestMethod]
		public void LoadAddDossiersOnHomepageTest()
		{
			// Arrange
			var response = TestData.AddDossierOnHomepageResponse;
			SessionManager.UserId = TestUserData.UserId;
			MockDossierManagementServiceProxy.Expect(x => x.CheckHomepageStatusForDossiers(null)).Return(response).IgnoreArguments();

			//Act
			var actual = _target.LoadAddDossiersOnHomepage(TestData.SelectedDossierIds) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as AddSelectedDossiersOnHomepageViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(response.AllReadyAddedDossierItems.Count, viewModel.AllReadyAddedDossierItems.Count, "Invalid AllReadyAddedDossierItems Count");
			Assert.AreEqual(response.NewDossierItems.Count, viewModel.NewDossierItems.Count, "Invalid NewDossierItems Count");
			Assert.AreEqual(3, viewModel.NewDossierItems.Values.Count, "Invalid NewDossierItems.Values Count");
			Assert.AreEqual(2, viewModel.AllReadyAddedDossierItems.Values.Count, "Invalid AllReadyAddedDossierItems.Values Count");
			Assert.AreEqual(2, viewModel.Status.Count, ResponseStatus.MultipleAddItemsOnHomepageConfirmation);
		}
		/// <summary>
		/// Scenario: Test LoadAddDossiersOnHomepage action for no access
		/// Expectation: Result should not be null
		/// </summary>
		[TestMethod]
		public void LoadAddDossiersOnHomepageNoAccessTest()
		{
			// Arrange
			var response = TestData.AddDossierOnHomepageResponse;
			response.Status.Clear();
			response.Status.Add(ResponseStatus.NoAccess);
			SessionManager.UserId = TestUserData.UserId;
			MockDossierManagementServiceProxy.Expect(x => x.CheckHomepageStatusForDossiers(null)).Return(response).IgnoreArguments();

			//Act
			var actual = _target.LoadAddDossiersOnHomepage(TestData.SelectedDossierIds) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test LoadAddDossiersOnHomepage action for null selected list
		/// Expectation: Method should return null view model
		/// </summary>
		[TestMethod]
		public void LoadNullSelectedDossiersOnHomepageTest()
		{
			//Act
			var actual = _target.LoadAddDossiersOnHomepage(null) as PartialViewResult;

			//Arrange
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNull(actual.Model, "Model should be null");
		}

		/// <summary>
		/// Scenario: Test AddDossiersOnHomepage  action 
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void AddDossiersOnHomepageTest()
		{
			// Arrange
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.CompanyId = TestUserData.CompanyId;
			MockDossierManagementServiceProxy.Expect(x => x.AddDossiersOnHomepage(null)).Return(ResponseStatus.Success).IgnoreArguments();

			//Act
			var actual = _target.AddDossiersOnHomepage(TestData.SelectedDossierIds) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
		}

		/// <summary>
		/// Scenario: Test AddDossiersOnHomepage  action for null selected list
		/// Expectation:  Method should return status as false
		/// </summary>
		[TestMethod]
		public void AddNullDossiersOnHomepageTest()
		{
			//Act
			var actual = _target.AddDossiersOnHomepage(null) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
		}

		/// <summary>
		/// Scenario: Test AddDossiersOnHomepage action for no access
		/// Expectation: Method should return bad request
		/// </summary>
		[TestMethod]
		public void AddDossiersOnHomepageForNoAccessTest()
		{
			// Arrange
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.CompanyId = TestUserData.CompanyId;
			MockDossierManagementServiceProxy.Expect(x => x.AddDossiersOnHomepage(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();

			//Act
			var actual = _target.AddDossiersOnHomepage(TestData.SelectedDossierIds) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test DossierCopyDocumentInfo  action 
		/// Expectation: Result should not be null
		/// </summary>
		[TestMethod]
		public void DossierCopyDocumentInfoTest()
		{
			//Act
			var response = TestData.DocumentInfoLink;
			var actual = _target.DossierCopyDocumentInfo(response) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CopyDocumentInfoViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(response, viewModel.DocumentInfo);
		}

		/// <summary>
		/// Scenario: Test SaveDocument action for max documents limit reached
		/// Expectation: Method should return message for max documents limit reached
		/// </summary>
		[TestMethod]
		public void SaveDocumentWithPostDataWithMaxDocumentReached()
		{
			//Arrange
			var response = TestData.SaveDocumentInDossierSave;
			MockDossierManagementServiceProxy.Expect(x => x.SaveDocumentsInDossier(null)).Return(MaxDocumentsReachedResponse).IgnoreArguments();
			SessionManager.CompanyId = TestUserData.CompanyId;
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.UserEmailAddress = TestUserData.Email;
			SessionManager.CompanyName = TestUserData.CompanyName;

			//Act
			var actual = _target.SaveDocument(response) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
			Assert.AreEqual("Het maximum aantal dossier is in gebruik", actual.GetObject<string>("response.FrontEndActionMessageViewModel.Message"), "Invalid Message");
		}

		/// <summary>
		/// Scenario: Test SaveDocument action for duplicate document not allowed
		/// Expectation:  Method should return message for duplicate document not allowed
		/// </summary>
		[TestMethod]
		public void SaveDocumentWhenDuplicateDocumentInDossierNotAllowTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.SaveDocumentsInDossier(null)).Return(DuplicateDocumentNotAllowedResponse).IgnoreArguments();
			SessionManager.CompanyId = TestUserData.CompanyId;
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.UserEmailAddress = TestUserData.Email;
			SessionManager.CompanyName = TestUserData.CompanyName;

			//Act
			var actual = _target.SaveDocument(TestData.SaveDocumentInDossierSave) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(TextResources.SaveDocumentInDossierDuplicateDossierDocMain, actual.GetObject<string>("response.FrontEndActionMessageViewModel.Message"), "Invalid Message");
		}

		/// <summary>
		/// Scenario: Test SaveDocument  action for duplicate document allowed
		/// Expectation:  Method should return message for duplicate document allowed
		/// </summary>
		[TestMethod]
		public void SaveDocumentWhenDuplicateDocumentInDossierAllowTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.SaveDocumentsInDossier(null)).Return(DuplicateDocumentAllowedResponse).IgnoreArguments();
			SessionManager.CompanyId = TestUserData.CompanyId;
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.UserEmailAddress = TestUserData.Email;
			SessionManager.CompanyName = TestUserData.CompanyName;

			//Act
			var actual = _target.SaveDocument(TestData.SaveDocumentInDossierSave) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual("DocumentText have been saved successfully. Some were ignored because they have already been added. DocumentText zijn toegevoegd aan:", actual.GetObject<string>("response.FrontEndActionMessageViewModel.Message"), "Invalid Message");
		}

		/// <summary>
		/// Scenario: Test SaveDocument  action when document already exist in dossier and note is entered
		/// Expectation:  Method should return message for document already exist and note is attached
		/// </summary>
		[TestMethod]
		public void SaveDocumentWithDocumentExistButNoteAttachedTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.SaveDocumentsInDossier(null)).Return(DocumentExistButNoteAttachedResponse).IgnoreArguments();
			SessionManager.CompanyId = TestUserData.CompanyId;
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.UserEmailAddress = TestUserData.Email;
			SessionManager.CompanyName = TestUserData.CompanyName;

			//Act
			var actual = _target.SaveDocument(TestData.SaveDocumentInDossierSave) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(ResponseStatus.DocumentExistButNoteAttached, actual.GetObject<string>("response.FrontEndActionMessageViewModel.Message"), "Invalid Message");
		}

		/// <summary>
		/// Scenario: Test SaveDocument  action for null model
		/// Expectation:  Method should return success as false
		/// </summary>
		[TestMethod]
		public void SaveDocumentWithPostDataWithModelNull()
		{
			//Act
			var actual = _target.SaveDocument(null) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test SaveDocument  action for successful attempt
		/// Expectation:  Method should return success
		/// </summary>
		[TestMethod]
		public void SaveDocumentWithPostDataWithSuccessTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.SaveDocumentsInDossier(null)).Return(SuccessResponse).IgnoreArguments();

			//Act
			SessionManager.CompanyId = TestUserData.CompanyId;
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.UserEmailAddress = TestUserData.Email;
			SessionManager.CompanyName = TestUserData.CompanyName;
			var actual = _target.SaveDocument(TestData.SaveDocumentInDossierSave) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
		}

		/// <summary>
		/// Scenario: Test SaveDocument  action for successful attempt
		/// Expectation:  Method should return success
		/// </summary>
		[TestMethod]
		public void SaveDocumentForCollectionTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.SaveDocumentsInDossier(null)).Return(SuccessResponse).IgnoreArguments();

			//Act
			SessionManager.CompanyId = TestUserData.CompanyId;
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.UserEmailAddress = TestUserData.Email;
			SessionManager.CompanyName = TestUserData.CompanyName;
			var actual = _target.SaveDocument(TestData.SaveDocumentInDossierViewModelForCollection) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
		}

		/// <summary>
		/// Scenario: Test SaveDocument  action for no access
		/// Expectation: Method should return bad request
		/// </summary>
		[TestMethod]
		public void SaveDocumentWithPostDataForNoAccessTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.SaveDocumentsInDossier(null)).Return(NoAccessResponse).IgnoreArguments();

			//Act
			SessionManager.CompanyId = TestUserData.CompanyId;
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.UserEmailAddress = TestUserData.Email;
			SessionManager.CompanyName = TestUserData.CompanyName;
			var actual = _target.SaveDocument(TestData.SaveDocumentInDossierSave) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test SaveDocument  action for invalid data to fail validation
		/// Expectation: Method should return bad request
		/// </summary>
		[TestMethod]
		public void SaveDocumentWithPostDataForInvalidModelTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.SaveDocumentsInDossier(null)).Return(NoAccessResponse).IgnoreArguments();
			ValidateModel(_target, TestData.SaveDocumentInDossierIdNotFound);

			//Act
			var actual = _target.SaveDocument(TestData.SaveDocumentInDossierIdNotFound) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: When user want to save source in collection but source doesn't have document id.
		/// Expectation: Result should not be null and return message "SaveDocumentInDossier_OneOrMoreSources_NotSaved"
		/// </summary>
		[TestMethod]
		public void SaveSourcesInCollectionWhenSourceDocumentIdNotExist()
		{
			//Arrange
			SessionManager.CompanyId = TestUserData.CompanyId;
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.UserEmailAddress = TestUserData.Email;
			SessionManager.CompanyName = TestUserData.CompanyName;
			MockDossierManagementServiceProxy.Expect(x => x.SaveDocumentsInDossier(null)).Return(InvalidResponse).IgnoreArguments();

			//Act
			var actual = _target.SaveDocument(TestData.SaveDocumentInDossierSave) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			Assert.AreEqual(false, actual.GetObject<bool>("success"));
			Assert.AreEqual(TextResources.SaveDocumentInDossierOneOrMoreSourcesNotSaved, actual.GetObject<string>("response.FrontEndActionMessageViewModel.Message"));
		}

		/// <summary>
		/// Scenario: Test GetExistingDossiers  action
		/// Expectation:  Dossier list should not be null
		/// </summary>
		[TestMethod]
		public void GetExistingDossiersTest()
		{
			//Arrange
			var response = TestData.ExistingDossiersResponse;
			MockFeature.Expect(x => x.IsEnable()).Return(true);
			MockDossierManagementServiceProxy.Expect(x => x.GetExistingDossiersList(0, 0, false, true))
									   .Return(TestData.ExistingDossiersResponse)
									   .IgnoreArguments();

			//Act
			var actual = _target.GetExistingDossiers(TestData.SaveDocumentInDossierViewModel) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as SaveDocumentInDossierViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.IsNotNull(viewModel.ExistingDossiers, "ExistingDossiers should not be null");
			Assert.IsNotNull(viewModel.ExistingDossiers.ExistingRecentDossiers, "ExistingRecentDossiers should not be null");
			Assert.AreEqual(response.ExistingRecentDossiers.Count, viewModel.ExistingDossiers.ExistingRecentDossiers.Count, "Invalid ExistingRecentDossiers Count");
			Assert.IsNotNull(viewModel.ExistingDossiers.ExistingOtherDossiers, "ExistingOtherDossiers should not be null");
			Assert.AreEqual(response.ExistingOtherDossiers.Count, viewModel.ExistingDossiers.ExistingOtherDossiers.Count, "Invalid ExistingOtherDossiers Count");
			MockDossierManagementServiceProxy.VerifyAllExpectations();
		}

		/// <summary>
		/// Scenario: Test CreateNewDossier  action
		/// Expectation: Result should not be null
		/// </summary>
		[TestMethod]
		public void CreateNewDossiersTest()
		{
			//Arrange
			var response = TestData.CreateNewFileDossier;

			//Act
			var actual = _target.CreateNewDossier(response) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as SaveDocumentInDossierViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(response.CompanyId, viewModel.CompanyId, "Invalid CompanyId");
			Assert.AreEqual(response.DossierId, viewModel.DossierId, "Invalid DossierId");
			Assert.AreEqual(response.DocumentId, viewModel.DocumentId, "Invalid DocumentId");
			Assert.AreEqual(response.DossierName, viewModel.DossierName, "Invalid DossierName");
			Assert.IsNotNull(viewModel.DossierDocuments, "DossierDocuments should not be null");
			Assert.IsNotNull(viewModel.ExistingDossiers, "ExistingDossiers should not be null");
			Assert.AreEqual(response.DossierDocuments.Count, viewModel.DossierDocuments.Count, "Invalid DossierDocuments count");
			Assert.IsNotNull(viewModel.ExistingDossiers.ExistingRecentDossiers, "ExistingRecentDossiers should not be null");
			Assert.AreEqual(response.ExistingDossiers.ExistingRecentDossiers.Count, viewModel.ExistingDossiers.ExistingRecentDossiers.Count, "Invalid ExistingRecentDossiers count");
			Assert.IsNotNull(viewModel.ExistingDossiers.ExistingOtherDossiers, "ExistingOtherDossiers should not be null");
			Assert.AreEqual(response.ExistingDossiers.ExistingOtherDossiers.Count, viewModel.ExistingDossiers.ExistingOtherDossiers.Count, "Invalid ExistingOtherDossiers count");
		}

		/// <summary>
		/// Scenario: Test CreateNewDossier  action for null document id 
		/// Expectation:  Method should return consider it as empty dossier
		/// </summary>
		[TestMethod]
		public void CreateNewDossiersWithDocumentIdNullTest()
		{
			//Arrange
			var response = TestData.CreateNewFileDossierDocumentIdNull;
			const bool expectedIsEmptyDossier = true;

			//Act
			var actual = _target.CreateNewDossier(response) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as SaveDocumentInDossierViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(viewModel.CompanyId, response.CompanyId, "Invalid CompanyId");
			Assert.AreEqual(response.CompanyId, viewModel.CompanyId, "Invalid CompanyId");
			Assert.AreEqual(response.DossierId, viewModel.DossierId, "Invalid DossierId");
			Assert.AreEqual(response.DocumentId, viewModel.DocumentId, "Invalid DocumentId");
			Assert.AreEqual(expectedIsEmptyDossier, viewModel.IsEmptyDossier, "Invalid IsEmptyDossier");
			Assert.AreEqual(response.DossierName, viewModel.DossierName, "Invalid DossierName");
			Assert.IsNull(viewModel.DossierDocuments, "DossierDocuments should not be null");
			Assert.IsNotNull(viewModel.ExistingDossiers, "ExistingDossiers should not be null");
			Assert.IsNotNull(viewModel.ExistingDossiers.ExistingRecentDossiers, "ExistingRecentDossiers should not be null");
			Assert.AreEqual(response.ExistingDossiers.ExistingRecentDossiers.Count, viewModel.ExistingDossiers.ExistingRecentDossiers.Count, "Invalid ExistingRecentDossiers count");
			Assert.IsNotNull(viewModel.ExistingDossiers.ExistingOtherDossiers, "ExistingOtherDossiers should not be null");
			Assert.AreEqual(response.ExistingDossiers.ExistingOtherDossiers.Count, viewModel.ExistingDossiers.ExistingOtherDossiers.Count, "Invalid ExistingOtherDossiers count");

		}

		/// <summary>
		/// Scenario: Test CreateNewDossier post  action for maximum document limit reached
		/// Expectation:  Method should return message for for maximum document limit reached
		/// </summary>
		[TestMethod]
		public void CreateNewDossierPostMaxDocumentReachedTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.CreateNewDossier(null)).Return(new CreateDossierResponse { Status = ResponseStatus.MaxDocumentsReached }).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;

			//Act
			var actual = _target.CreateNewDossierPost(TestData.SaveDocumentInDossierViewModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(TextResources.SaveDocumentInDossierMaxDossierMain, actual.GetObject<string>("response.FrontEndActionMessageViewModel.Message"), "Invalid Message");
		}

		/// <summary>
		/// Scenario: Test CreateNewDossier post action for successful attempt
		/// Expectation:  Method should return success message
		/// </summary>
		[TestMethod]
		public void CreateNewDossierPostSuccessTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.CreateNewDossier(null)).Return(new CreateDossierResponse { Status = ResponseStatus.Success }).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;

			//Act
			var actual = _target.CreateNewDossierPost(TestData.SaveDocumentInDossierViewModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual("dossier toegevoegd :", actual.GetObject<string>("response.FrontEndActionMessageViewModel.Message"), "Invalid Message");
		}

		/// <summary>
		/// Scenario: Test CreateNewDossier post action for collection
		/// Expectation:  Method should return success message
		/// </summary>
		[TestMethod]
		public void CreateNewDossierPostSuccessForCollectionTest()
		{
			//Arrange
			MockFeature.Expect(x => x.IsEnable()).Return(true);
			MockDossierManagementServiceProxy.Expect(x => x.CreateNewDossier(null)).Return(new CreateDossierResponse { Status = ResponseStatus.Success }).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;

			//Act
			var actual = _target.CreateNewDossierPost(TestData.SaveDocumentInDossierViewModelForCollection) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual("collectie toegevoegd :", actual.GetObject<string>("response.FrontEndActionMessageViewModel.Message"), "Invalid Message");
		}

		/// <summary>
		/// Scenario: Test CreateNewDossier post action for null model
		/// Expectation:  Method should return success as false
		/// </summary>
		[TestMethod]
		public void CreateNewDossierPostModelNullTest()
		{
			//Act
			var actual = _target.CreateNewDossierPost(null) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test CreateNewDossier post action for invalid data to fail validation
		/// Expectation: Method should return bad request
		/// </summary>
		[TestMethod]
		public void CreateNewDossierPostInvalidModelTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.CreateNewDossier(null)).Return(new CreateDossierResponse { Status = ResponseStatus.Success }).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;
			ValidateModel(_target, TestData.SaveDocumentInDossierIdNotFound);

			//Act
			var actual = _target.CreateNewDossierPost(TestData.SaveDocumentInDossierIdNotFound) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test LoadShareDossierAccess action for group sharing
		/// Expectation: Result should not be null and sharing type should be group
		/// </summary>
		[TestMethod]
		public void LoadShareDossierAccessGroupSharingTypeTest()
		{
			// Arrange
			const long dossierId = 1326;
			const bool isSharingChanged = false;
			var hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));
			const long expectedDossierId = 1326;
			const bool expectedSendEmail = false;
			var response = TestData.SharedDossierResponseDataCompanyGroup;
			MockDossierManagementServiceProxy.Expect(x => x.GetSharedDossierDetails(0, 0)).Return(response).IgnoreArguments();

			//Act
			var actual = _target.LoadShareDossierAccess(dossierId, isSharingChanged, hash) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as ShareDossierAccessViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			AssertDossierShare(response, hash, viewModel, expectedDossierId, expectedSendEmail);
			Assert.AreEqual(SharingTypes.Group, viewModel.SharingType, "Invalid SharingType");
		}

		/// <summary>
		/// Scenario: Test LoadShareDossierAccess action for private dossier
		/// Expectation: Result should not be null and sharing type should be private
		/// </summary>
		[TestMethod]
		public void LoadShareDossierAccessPrivateTypeTest()
		{
			// Arrange
			const long dossierId = 1326;
			const bool isSharingChanged = false;
			var hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));
			const long expectedDossierId = 1326;
			const bool expectedSendEmail = true;
			var response = TestData.SharedDossierResponseDataPrivate;
			MockDossierManagementServiceProxy.Expect(x => x.GetSharedDossierDetails(0, 0)).Return(response).IgnoreArguments();

			//Act
			var actual = _target.LoadShareDossierAccess(dossierId, isSharingChanged, hash) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as ShareDossierAccessViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			AssertDossierShare(response, hash, viewModel, expectedDossierId, expectedSendEmail);
			Assert.AreEqual(SharingTypes.Private, viewModel.SharingType, "Invalid SharingType");
		}

		/// <summary>
		/// Scenario: Test LoadShareDossierAccess action for company sharing
		/// Expectation: Result should not be null and sharing type should be company 
		/// </summary>
		[TestMethod]
		public void LoadShareDossierAccessCompanyShareTest()
		{
			// Arrange
			const long dossierId = 1326;
			const bool isSharingChanged = false;
			var hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));
			const long expectedDossierId = 1326;
			const bool expectedSendEmail = true;
			const string expectedCompanyAccessType = "W";
			var response = TestData.SharedDossierResponseDataCompanyShare;
			MockDossierManagementServiceProxy.Expect(x => x.GetSharedDossierDetails(0, 0)).Return(response).IgnoreArguments();

			//Act
			var actual = _target.LoadShareDossierAccess(dossierId, isSharingChanged, hash) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as ShareDossierAccessViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			AssertDossierShare(response, hash, viewModel, expectedDossierId, expectedSendEmail);
			Assert.AreEqual(expectedCompanyAccessType, viewModel.CompanyAccessType, "Invalid CompanyAccessType");
			Assert.AreEqual(SharingTypes.Company, viewModel.SharingType, "Invalid SharingType");
		}

		/// <summary>
		/// Scenario: Test LoadShareDossierAccess action for invalid hash
		/// Expectation: Method should return bad request
		/// </summary>
		[TestMethod]
		public void LoadShareDossierAccessForInvalidHashTest()
		{
			// Arrange
			const long dossierId = 1326;
			const bool isSharingChanged = false;
			var hash = DataValidator.GetHash("1327");

			//Act
			var actual = _target.LoadShareDossierAccess(dossierId, isSharingChanged, hash) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test bad request with LoadShareDossierAccess action for company sharing.
		/// Expectation: Result should match all expectations.
		/// </summary>
		[TestMethod]
		public void LoadShareDossierAccessWithInvalidRequestTest()
		{
			// Arrange
			const long dossierId = 1326;
			const bool isSharingChanged = false;
			var hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));
			MockDossierManagementServiceProxy.Expect(x => x.GetSharedDossierDetails(0, 0)).Return(null).IgnoreArguments();

			//Act
			var actual = _target.LoadShareDossierAccess(dossierId, isSharingChanged, hash) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>   
		/// Scenario: Test SaveShareDossierAccess action for invalid hash
		/// Expectation: Method should return bad request
		/// </summary>
		[TestMethod]
		public void SaveShareDossierAccessForInvalidHashTest()
		{
			// Arrange
			var shareDossierAccessViewModel = new ShareDossierAccessViewModel
			{
				DossierId = 1326,
				Hash = DataValidator.GetHash("1327")
			};

			//Act
			var actual = _target.SaveShareDossierAccess(shareDossierAccessViewModel) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test SaveShareDossierAccess action for private sharing
		/// Expectation: Result should return success
		/// </summary>
		[TestMethod]
		public void SaveShareDossierAccessWithPrivateSharingTest()
		{
			// Arrange
			var shareDossierAccessViewModel = new ShareDossierAccessViewModel
			{
				DossierId = 1326,
				Hash = DataValidator.GetHash("1326"),
				SharingType = SharingTypes.Private,
				IsSendNotificationEmailToUser = false,
				IsEmailVerified = true
			};

			MockDossierManagementServiceProxy.Expect(x => x.SaveSharedDossierRequest(null)).Return(TestData.SaveSharedDossierResponseData).IgnoreArguments();

			//Act
			var actual = _target.SaveShareDossierAccess(shareDossierAccessViewModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
		}

		/// <summary>
		/// Scenario: Test SaveShareDossierAccess action for read only group access
		/// Expectation: Result should return success
		/// </summary>
		[TestMethod]
		public void SaveShareDossierAccessWithGroupSharingWithReadOnlyAccessTest()
		{
			// Arrange
			var shareDossierAccessViewModel = new ShareDossierAccessViewModel
			{
				DossierId = 1326,
				Hash = DataValidator.GetHash("1326"),
				SharingType = SharingTypes.Group,
				IsSendNotificationEmailToUser = false,
				IsEmailVerified = true,
				SharingList = Mapper.Map<ICollection<UserSharingData>, ICollection<UserSharingDataViewModel>>(TestData.UserSharingData).ToList()
			};
			MockDossierManagementServiceProxy.Expect(x => x.SaveSharedDossierRequest(null)).Return(TestData.SaveSharedDossierResponseData).IgnoreArguments();

			//Act
			var actual = _target.SaveShareDossierAccess(shareDossierAccessViewModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
		}

		/// <summary>
		/// Scenario: Test SaveShareDossierAccess action for allowing send email with company level sharing for university
		/// Expectation: Result should return success
		/// </summary>
		[TestMethod]
		public void SaveShareDossierAccessSendEmailWithCompanyLevelSharingForUniversityTest()
		{
			// Arrange
			var shareDossierAccessViewModel = new ShareDossierAccessViewModel
			{
				DossierId = 1326,
				Hash = DataValidator.GetHash("1326"),
				SharingType = SharingTypes.Company,
				IsSendNotificationEmailToUser = true,
				IsEmailVerified = true,
				IsUniversity = true
			};

			MockDossierManagementServiceProxy.Expect(x => x.SaveSharedDossierRequest(null)).Return(TestData.SaveSharedDossierResponseData).IgnoreArguments();

			//Act
			var actual = _target.SaveShareDossierAccess(shareDossierAccessViewModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
		}

		/// <summary>
		/// Scenario: Test SaveShareDossierAccess action for user has no access on dossier
		/// Expectation: method should return bad request
		/// </summary>
		[TestMethod]
		public void SaveShareDossierAccessWhenUserHasNoAccessOnDossierTest()
		{
			// Arrange
			var shareDossierAccessViewModel = new ShareDossierAccessViewModel
			{
				DossierId = 1326,
				Hash = DataValidator.GetHash("1326"),
				SharingType = SharingTypes.Private,
				IsSendNotificationEmailToUser = false,
				IsEmailVerified = true
			};
			MockDossierManagementServiceProxy.Expect(x => x.SaveSharedDossierRequest(null)).Return(TestData.SaveSharedDossierResponseFailureData).IgnoreArguments();

			//Act
			var actual = _target.SaveShareDossierAccess(shareDossierAccessViewModel) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test load newsletter distribution list for invalid hash
		/// Expectation: method should return bad request
		/// </summary>
		[TestMethod]
		public void LoadNewsletterDistributionListForInvalidHashTest()
		{
			//Act
			var actual = _target.LoadNewsletterDistributionList(1, "invalid") as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test load newsletter distribution list for invalid hash
		/// Expectation: Result should not be null
		/// </summary>
		[TestMethod]
		public void LoadNewsletterDistributionListTest()
		{
			// Arrange
			SessionManager.CompanyId = TestUserData.CompanyId;
			MockNewsletterServiceProxy.Expect(x => x.GetNewsletterDistributionDetails(0)).Return(TestData.NewsletterDistributionResponseData).IgnoreArguments();

			//Act
			var actual = _target.LoadNewsletterDistributionList(1, DataValidator.GetHash("1")) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as NewsletterRecipientViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.IsNotNull(viewModel.Recipients);
			Assert.IsNotNull(viewModel.SubscriptionType);
			Assert.IsNotNull(viewModel.SubscribeFrom);
			Assert.AreEqual("12-12-2018", viewModel.SubscribeFrom);
			Assert.AreEqual(NewsletterSubscriptionType.Month, viewModel.SubscriptionType);
		}

		/// <summary>
		/// Scenario: Test load newsletter distribution list for invalid hash
		/// Expectation: Result should not be null
		/// </summary>
		[TestMethod]
		public void LoadNewsletterDistributionListWhenRequestedDossierNotFoundTest()
		{
			// Arrange
			SessionManager.CompanyId = TestUserData.CompanyId;
			MockNewsletterServiceProxy.Expect(x => x.GetNewsletterDistributionDetails(0)).Return(null).IgnoreArguments();

			//Act
			var actual = _target.LoadNewsletterDistributionList(1, DataValidator.GetHash("1")) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test save newsletter recipient access for invalid hash
		/// Expectation: method should return bad request
		/// </summary>
		[TestMethod]
		public void SaveNewsletterRecipientAccessForInvalidHashTest()
		{
			//Arrange
			var request = new NewsletterRecipientViewModel
			{
				NewsletterId = 1,
				Hash = ""
			};
			//Act
			var actual = _target.SaveNewsletterRecipientAccess(request) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test save newsletter recipient access for company distribution
		/// Expectation: result should not be null
		/// </summary>
		[TestMethod]
		public void SaveNewsletterRecipientAccessForCompanyDistributionTest()
		{
			//Arrange
			var request = new NewsletterRecipientViewModel
			{
				NewsletterId = 1,
				Hash = DataValidator.GetHash("1"),
				DistributionType = SharingTypes.Company,
				SubscribeFrom = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
				SubscriptionType = NewsletterSubscriptionType.Week
			};
			MockNewsletterServiceProxy.Expect(x => x.SaveNewsletterDistribution(null)).Return(ResponseStatus.Success).IgnoreArguments();

			//Act
			var actual = _target.SaveNewsletterRecipientAccess(request) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
		}

		/// <summary>
		/// Scenario: Test save newsletter recipient access for group distribution
		/// Expectation: result should not be null
		/// </summary>
		[TestMethod]
		public void SaveNewsletterRecipientAccessForGroupDistributionTest()
		{
			//Arrange
			var request = new NewsletterRecipientViewModel
			{
				NewsletterId = 1,
				Hash = DataValidator.GetHash("1"),
				DistributionType = SharingTypes.Group,
				SubscribeFrom = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
				SubscriptionType = NewsletterSubscriptionType.None,
				UserDistribution = TestData.UserSharingDataViewModelData
			};
			MockNewsletterServiceProxy.Expect(x => x.SaveNewsletterDistribution(null)).Return(ResponseStatus.Success).IgnoreArguments();

			//Act
			var actual = _target.SaveNewsletterRecipientAccess(request) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
		}

		/// <summary>
		/// Scenario: Test save newsletter recipient access for private distribution
		/// Expectation: result should not be null
		/// </summary>
		[TestMethod]
		public void SaveNewsletterRecipientAccessForPrivateDistributionTest()
		{
			//Arrange
			var request = new NewsletterRecipientViewModel
			{
				NewsletterId = 1,
				Hash = DataValidator.GetHash("1"),
				SubscribeFrom = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
				SubscriptionType = NewsletterSubscriptionType.None
			};
			MockNewsletterServiceProxy.Expect(x => x.SaveNewsletterDistribution(null)).Return(ResponseStatus.Success).IgnoreArguments();
			//Act
			var actual = _target.SaveNewsletterRecipientAccess(request) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
		}

		/// <summary>
		/// Scenario: Test save newsletter recipient access for no access
		/// Expectation: method should return bad request
		/// </summary>
		[TestMethod]
		public void SaveNewsletterRecipientAccessForNoAccessTest()
		{
			//Arrange
			var request = new NewsletterRecipientViewModel
			{
				NewsletterId = 1,
				Hash = DataValidator.GetHash("1"),
				SubscribeFrom = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
				SubscriptionType = NewsletterSubscriptionType.None
			};
			MockNewsletterServiceProxy.Expect(x => x.SaveNewsletterDistribution(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();

			//Act
			var actual = _target.SaveNewsletterRecipientAccess(request) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test save newsletter recipient access with external recipients
		/// Expectation: method should return not allowed
		/// </summary>
		[TestMethod]
		public void SaveNewsletterRecipientAccessWithExternalRecipients()
		{
			//Arrange
			var request = new NewsletterRecipientViewModel
			{
				NewsletterId = 1,
				Hash = DataValidator.GetHash("1"),
				IsAddExternalRecipient = true,
				SubscribeFrom = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
				SubscriptionType = NewsletterSubscriptionType.None,
				Recipients = new List<string> { "test1@test.comx", "test2@test.comx" }
			};
			MockNewsletterServiceProxy.Expect(x => x.SaveNewsletterDistribution(null)).Return(ResponseStatus.NotAllowed).IgnoreArguments();

			//Act
			var actual = _target.SaveNewsletterRecipientAccess(request) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
			Assert.AreEqual(TextResources.AddRecipientSomeEmailAreInvalid, actual.GetObject<string>("response"));
		}

		/// <summary>
		/// Scenario: Test save newsletter recipient access with no email exist
		/// Expectation: method should return no email exist
		/// </summary>
		[TestMethod]
		public void SaveNewsletterRecipientAccessWithEmailNotExist()
		{
			//Arrange
			var request = new NewsletterRecipientViewModel
			{
				NewsletterId = 1,
				Hash = DataValidator.GetHash("1"),
				IsAddExternalRecipient = true,
				SubscribeFrom = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
				SubscriptionType = NewsletterSubscriptionType.None
			};
			request.Recipients.AddRange(new List<string> { "test1@test.comx" });
			MockNewsletterServiceProxy.Expect(x => x.SaveNewsletterDistribution(null)).Return(ResponseStatus.EmailNotExist).IgnoreArguments();

			//Act
			var actual = _target.SaveNewsletterRecipientAccess(request) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
			Assert.AreEqual(TextResources.SharingNewsletterDistributionEmailNotExistMessage, actual.GetObject<string>("response"));
		}

		/// <summary>
		/// Scenario: Test save newsletter recipient access with external recipients for invalid email address
		/// Expectation: method should return message email not valid
		/// </summary>
		[TestMethod]
		public void SaveNewsletterRecipientAccessWithExternalRecipientsInvalidEmail()
		{
			//Arrange
			var request = new NewsletterRecipientViewModel
			{
				NewsletterId = 1,
				Hash = DataValidator.GetHash("1"),
				IsAddExternalRecipient = true,
				SubscribeFrom = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
				SubscriptionType = NewsletterSubscriptionType.None,
				Recipients = new List<string> { "test1@test.comx", "test2@test" }
			};

			//Act
			var actual = _target.SaveNewsletterRecipientAccess(request) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
			Assert.AreEqual(TextResources.InvalidEmail, actual.GetObject<string>("response"));
		}

		/// <summary>
		/// Scenario: Test save newsletter recipient access with subscription date invalid test.
		/// Expectation: Returns error message of subscription date invalid.
		/// </summary>
		[TestMethod]
		public void SaveNewsletterRecipientAccessSubscriptionDateInvalidTest()
		{
			//Arrange
			var request = new NewsletterRecipientViewModel
			{
				NewsletterId = 1,
				Hash = DataValidator.GetHash("1"),
				IsAddExternalRecipient = true,
				SubscribeFrom = "00000",
				SubscriptionType = NewsletterSubscriptionType.None,
				IsEditMode = false,
				Recipients = new List<string> { "test1@test.comx", "test2@test" }
			};

			//Act
			var actual = _target.SaveNewsletterRecipientAccess(request) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(false, actual.GetObject<bool>("success"));
			Assert.AreEqual(TextResources.NewsletterSubscriptionDateInvalidMessage, actual.GetObject<string>("response"));
		}

		/// <summary>
		/// Scenario: Test save newsletter recipient access with subscription date is empty but subscription type is weekly.
		/// Expectation: Returns error message of subscription date required.
		/// </summary>
		[TestMethod]
		public void SaveNewsletterRecipientAccessSubscriptionDateRequiredTest()
		{
			//Arrange
			var request = new NewsletterRecipientViewModel
			{
				NewsletterId = 1,
				Hash = DataValidator.GetHash("1"),
				IsAddExternalRecipient = true,
				SubscriptionType = NewsletterSubscriptionType.Week,
				IsEditMode = false,
				Recipients = new List<string> { "test1@test.comx", "test2@test" }
			};

			//Act
			var actual = _target.SaveNewsletterRecipientAccess(request) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(false, actual.GetObject<bool>("success"));
			Assert.AreEqual(TextResources.NewsletterSubscriptionDateRequireMessage, actual.GetObject<string>("response"));
		}

		/// <summary>
		/// Scenario: Test save newsletter recipient access with subscription date is not equal to current date and subscription type is weekly.
		/// Expectation: Returns error message of subscription date should be greater than or equal to current date.
		/// </summary>
		[TestMethod]
		public void SaveNewsletterRecipientAccessSubscriptionMustBeGreaterThanCurrentDateTest()
		{
			//Arrange
			var request = new NewsletterRecipientViewModel
			{
				NewsletterId = 1,
				Hash = DataValidator.GetHash("1"),
				IsAddExternalRecipient = true,
				SubscribeFrom = DateTime.Today.AddDays(-1).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
				SubscriptionType = NewsletterSubscriptionType.Week,
				IsEditMode = false,
				Recipients = new List<string> { "test1@test.comx", "test2@test" }
			};

			//Act
			var actual = _target.SaveNewsletterRecipientAccess(request) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(false, actual.GetObject<bool>("success"));
			Assert.AreEqual(TextResources.NewsletterSubscriptionDateGreaterThanMessage, actual.GetObject<string>("response"));
		}

		/// <summary>
		/// Scenario: Test save newsletter recipient access with edit mode.
		/// Expectation: Returns true as success.
		/// </summary>
		[TestMethod]
		public void SaveNewsletterRecipientAccessEditSubscriptionTest()
		{
			//Arrange
			var request = new NewsletterRecipientViewModel
			{
				NewsletterId = 1,
				Hash = DataValidator.GetHash("1"),
				DistributionType = SharingTypes.Company,
				SubscribeFrom = DateTime.Today.AddDays(-1).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
				SubscriptionType = NewsletterSubscriptionType.Week,
				IsEditMode = true,
				PreviousSubscribeDate = DateTime.Today.AddDays(-1).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture)
			};
			MockNewsletterServiceProxy.Expect(x => x.SaveNewsletterDistribution(null)).Return(ResponseStatus.Success).IgnoreArguments();

			//Act
			var actual = _target.SaveNewsletterRecipientAccess(request) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(true, actual.GetObject<bool>("success"));
		}

		/// <summary>
		/// Scenario: Test save newsletter recipient access with edit mode and date change
		/// Expectation: Returns false as success.
		/// </summary>
		[TestMethod]
		public void SaveNewsletterRecipientAccessEditSubscriptionEditModeTest()
		{
			//Arrange
			var request = new NewsletterRecipientViewModel
			{
				NewsletterId = 1,
				Hash = DataValidator.GetHash("1"),
				DistributionType = SharingTypes.Company,
				SubscribeFrom = DateTime.Today.AddDays(-1).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
				SubscriptionType = NewsletterSubscriptionType.Week,
				IsEditMode = true
			};

			//Act
			var actual = _target.SaveNewsletterRecipientAccess(request) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(false, actual.GetObject<bool>("success"));
		}

		/// <summary>
		/// Scenario: Test save newsletter recipient access with edit mode and sharing type is private.
		/// Expectation: 
		/// </summary>
		[TestMethod]
		public void SaveNewsletterRecipientAccessEditSubscriptionWithPrivateSharingTest()
		{
			//Arrange
			var request = new NewsletterRecipientViewModel
			{
				NewsletterId = 1,
				Hash = DataValidator.GetHash("1"),
				DistributionType = SharingTypes.Private,
				IsEditMode = true,
				SubscriptionType = NewsletterSubscriptionType.None
			};
			MockNewsletterServiceProxy.Expect(x => x.SaveNewsletterDistribution(null)).Return(ResponseStatus.Success).IgnoreArguments();

			//Act
			var actual = _target.SaveNewsletterRecipientAccess(request) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(true, actual.GetObject<bool>("success"));
		}

		/// <summary>
		/// Scenario: Test ConfirmAccess method with no access on dossier
		/// Expectation: Method should retun no access status
		/// </summary>
		[TestMethod]
		public void ConfirmAccessNoAccessStatusTest()
		{
			//Arrange 
			var request = new ConfirmShareRequest { DossierId = 123, UserId = 456 };
			MockDossierManagementServiceProxy.Expect(x => x.ConfirmDossierShareRequest(request)).Return(ResponseStatus.NoAccess).IgnoreArguments();

			//Act
			var actual = _target.ConfirmAccess(123) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");

			var viewModel = actual.Model as ConfirmAccessViewModel;
			Assert.IsNotNull(viewModel, "Viewmodel should not be null");
			Assert.IsNotNull(viewModel.StatusMessage, "Status message should not be null");
			Assert.AreEqual(TextResources.DossierNotAccessibleText, viewModel.StatusMessage.Message);
			Assert.AreEqual(MessageType.Warning, viewModel.StatusMessage.MessageType);
			Assert.AreEqual(123, viewModel.DossierId);
		}

		/// <summary>
		/// Scenario: Test ConfirmAccess method with already confirmed dossier
		/// Expectation: Method should retun already confirmed status
		/// </summary>
		[TestMethod]
		public void ConfirmAccessAlreadyConfirmedStatusTest()
		{
			//Arrange 
			var request = new ConfirmShareRequest { DossierId = 123, UserId = 456 };
			MockDossierManagementServiceProxy.Expect(x => x.ConfirmDossierShareRequest(request)).Return(ResponseStatus.AlreadyConfirmed).IgnoreArguments();

			//Act
			var actual = _target.ConfirmAccess(123) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");

			var viewModel = actual.Model as ConfirmAccessViewModel;
			Assert.IsNotNull(viewModel, "Viewmodel should not be null");
			Assert.IsNotNull(viewModel.StatusMessage, "Status message should not be null");
			Assert.AreEqual(TextResources.DossierAlreadyConfirmedText, viewModel.StatusMessage.Message);
			Assert.AreEqual(MessageType.Success, viewModel.StatusMessage.MessageType);
			Assert.AreEqual(123, viewModel.DossierId);
		}

		/// <summary>
		/// Scenario: Test ConfirmAccess method with confirmed dossier
		/// Expectation: Method should retun confirmed status
		/// </summary>
		[TestMethod]
		public void ConfirmAccessConfirmedStatusTest()
		{
			//Arrange 
			var request = new ConfirmShareRequest { DossierId = 123, UserId = 456 };
			MockDossierManagementServiceProxy.Expect(x => x.ConfirmDossierShareRequest(request)).Return(ResponseStatus.Success).IgnoreArguments();

			//Act
			var actual = _target.ConfirmAccess(123) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as ConfirmAccessViewModel;
			Assert.IsNotNull(viewModel, "Viewmodel should not be null");
			Assert.IsNotNull(viewModel.StatusMessage, "Status message should not be null");
			Assert.AreEqual(TextResources.DossierShareConfirmedText, viewModel.StatusMessage.Message);
			Assert.AreEqual(MessageType.Success, viewModel.StatusMessage.MessageType);
			Assert.AreEqual(123, viewModel.DossierId);
		}

		/// <summary>   
		/// Scenario: Test SaveShareDossierAccess action for external company sharing
		/// Expectation: Method should return dossier sharing some email address are invalid error status
		/// </summary>
		[TestMethod]
		public void SaveShareDossierAccessForNotAllowedExternalCompanySharingStatusTest()
		{
			// Arrange
			MockDossierManagementServiceProxy.Expect(x => x.SaveSharedDossierRequest(null)).Return(TestData.SaveSharedDossierResponseNotAllowedStatus).IgnoreArguments();

			//Act
			var actual = _target.SaveShareDossierAccess(TestData.ShareDossierAccessViewModelRequest) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			var jsonToken = actual.Parse();
			var frontEndActionMessageViewModel = jsonToken.GetObject<FrontEndActionMessageViewModel>("response.FrontEndActionMessageViewModel");
			Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
			Assert.AreEqual(MessageType.Error, frontEndActionMessageViewModel.MessageType);
			Assert.AreEqual(TextResources.DossierSharingSomeEmailAddressAreInvalid, frontEndActionMessageViewModel.Message);
		}

		/// <summary>   
		/// Scenario: Test SaveShareDossierAccess action for external company sharing
		/// Expectation: Method should return email not exist error status
		/// </summary>
		[TestMethod]
		public void SaveShareDossierAccessForEmailNotExistExternalCompanySharingStatusTest()
		{
			// Arrange
			MockDossierManagementServiceProxy.Expect(x => x.SaveSharedDossierRequest(null)).Return(TestData.SaveSharedDossierResponseEmailNotExistStatus).IgnoreArguments();

			//Act
			var actual = _target.SaveShareDossierAccess(TestData.ShareDossierAccessViewModelRequest) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			var jsonToken = actual.Parse();
			var frontEndActionMessageViewModel = jsonToken.GetObject<FrontEndActionMessageViewModel>("response.FrontEndActionMessageViewModel");
			Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
			Assert.AreEqual(MessageType.Error, frontEndActionMessageViewModel.MessageType);
			Assert.AreEqual(TextResources.DossierSharingEmailNotExist, frontEndActionMessageViewModel.Message);
		}

		/// <summary>   
		/// Scenario: Test SaveShareDossierAccess action for external company sharing
		/// Expectation: Method should return invitation emails sent successfully success status
		/// </summary>
		[TestMethod]
		public void SaveShareDossierAccessForInvitationEmailsSentSuccessfullyExternalCompanySharingStatusTest()
		{
			// Arrange
			MockDossierManagementServiceProxy.Expect(x => x.SaveSharedDossierRequest(null)).Return(TestData.SaveSharedDossierResponseInvitationEmailsSentSuccessfullyStatus).IgnoreArguments();

			//Act
			var actual = _target.SaveShareDossierAccess(TestData.ShareDossierAccessViewModelRequest) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			var jsonToken = actual.Parse();
			var frontEndActionMessageViewModel = jsonToken.GetObject<FrontEndActionMessageViewModel>("response.FrontEndActionMessageViewModel");
			Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
			Assert.AreEqual(MessageType.Success, frontEndActionMessageViewModel.MessageType);
			Assert.AreEqual(TextResources.DossierSharingEmailRequestSentSuccessfully, frontEndActionMessageViewModel.Message);
		}

		/// <summary>   
		/// Scenario: Test SaveShareDossierAccess action for external company sharing
		/// Expectation: Method should return Corrigeer het adres en verstuur opnieuw error status
		/// </summary>
		[TestMethod]
		public void SaveShareDossierAccessForInvalidEmailTest()
		{
			// Arrange
			MockDossierManagementServiceProxy.Expect(x => x.SaveSharedDossierRequest(null)).Return(TestData.SaveSharedDossierResponseInvitationEmailsSentSuccessfullyStatus).IgnoreArguments();

			//Act
			var actual = _target.SaveShareDossierAccess(TestData.ShareDossierAccessViewModelWithInvalidSharingListRequest) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			var jsonToken = actual.Parse();
			var frontEndActionMessageViewModel = jsonToken.GetObject<FrontEndActionMessageViewModel>("response.FrontEndActionMessageViewModel");
			Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
			Assert.AreEqual(MessageType.Error, frontEndActionMessageViewModel.MessageType);
			Assert.AreEqual(TextResources.InvalidEmail, frontEndActionMessageViewModel.Message);
		}

		/// <summary>
		/// Scenario: Test accept grant dossier share for successful attempt
		/// Expectation: Status should be success
		/// </summary>
		[TestMethod]
		public void AcceptGrantAccessTest()
		{
			//Arrange 
			var request = new GrantDossierShareRequest { DossierId = 123, UserId = 456 };
			MockDossierManagementServiceProxy.Expect(x => x.GrantDossierShareRequest(request)).Return(ResponseStatus.Success).IgnoreArguments();
			SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator };
			const int userId = 456;

			//Act
			var actual = _target.AcceptGrantAccess(123, CryptoServiceProvider.EncryptAES(userId.ToString(CultureInfo.InvariantCulture))) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as GrantAccessViewModel;
			Assert.IsNotNull(viewModel, "Viewmodel should not be null");
			Assert.IsNotNull(viewModel.StatusMessage, "Status message should not be null");
			Assert.AreEqual(TextResources.GrantDossierShareSharingApproved, viewModel.StatusMessage.Message, "Status messages are not equal");
			Assert.AreEqual(MessageType.Success, viewModel.StatusMessage.MessageType, "Message types are not equal");
		}

		/// <summary>
		/// Scenario: Test grant dossier share when already approved
		/// Expectation: Status should be already approved
		/// </summary>
		[TestMethod]
		public void AcceptGrantAccessForAlreadyApprovedTest()
		{
			//Arrange 
			var request = new GrantDossierShareRequest { DossierId = 123, UserId = 456 };
			MockDossierManagementServiceProxy.Expect(x => x.GrantDossierShareRequest(request)).Return(ResponseStatus.AlreadyApproved).IgnoreArguments();
			SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator };
			const int userId = 456;

			//Act
			var actual = _target.AcceptGrantAccess(123, CryptoServiceProvider.EncryptAES(userId.ToString(CultureInfo.InvariantCulture))) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as GrantAccessViewModel;
			Assert.IsNotNull(viewModel, "Viewmodel should not be null");
			Assert.IsNotNull(viewModel.StatusMessage, "Status message should not be null");
			Assert.AreEqual(TextResources.GrantDossierShareAlreadyApproved, viewModel.StatusMessage.Message, "Status messages are not equal");
			Assert.AreEqual(MessageType.Warning, viewModel.StatusMessage.MessageType, "Message types are not equal");
		}

		/// <summary>
		/// Scenario: Test grant dossier share when already rejected
		/// Expectation: Status should be already rejected
		/// </summary>
		[TestMethod]
		public void AcceptGrantAccessForAlreadyRejectedTest()
		{
			//Arrange 
			var request = new GrantDossierShareRequest { DossierId = 123, UserId = 456 };
			MockDossierManagementServiceProxy.Expect(x => x.GrantDossierShareRequest(request)).Return(ResponseStatus.AlreadyRejected).IgnoreArguments();
			SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator };
			const int userId = 456;

			//Act
			var actual = _target.AcceptGrantAccess(123, CryptoServiceProvider.EncryptAES(userId.ToString(CultureInfo.InvariantCulture))) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as GrantAccessViewModel;
			Assert.IsNotNull(viewModel, "Viewmodel should not be null");
			Assert.IsNotNull(viewModel.StatusMessage, "Status message should not be null");
			Assert.AreEqual(TextResources.GrantDossierShareAlreadyRejected, viewModel.StatusMessage.Message, "Status messages are not equal");
			Assert.AreEqual(MessageType.Warning, viewModel.StatusMessage.MessageType, "Message types are not equal");
		}

		/// <summary>
		/// Scenario: Test grant dossier share when data is not accessible 
		/// Expectation: Status should be no access
		/// </summary>
		[TestMethod]
		public void AcceptGrantAccessForNotAccessibleTest()
		{
			//Arrange 
			var request = new GrantDossierShareRequest { DossierId = 123, UserId = 456 };
			MockDossierManagementServiceProxy.Expect(x => x.GrantDossierShareRequest(request)).Return(ResponseStatus.NoAccess).IgnoreArguments();
			SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator };
			const int userId = 456;

			//Act
			var actual = _target.AcceptGrantAccess(123, CryptoServiceProvider.EncryptAES(userId.ToString(CultureInfo.InvariantCulture))) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as GrantAccessViewModel;
			Assert.IsNotNull(viewModel, "Viewmodel should not be null");
			Assert.IsNotNull(viewModel.StatusMessage, "Status message should not be null");
			Assert.AreEqual(TextResources.DossierNotAccessibleText, viewModel.StatusMessage.Message, "Status messages are not equal");
			Assert.AreEqual(MessageType.Warning, viewModel.StatusMessage.MessageType, "Message types are not equal");
		}

		/// <summary>
		/// Scenario: Test grant dossier share for not authorize user 
		/// Expectation: Status should be no access
		/// </summary>
		[TestMethod]
		public void AcceptGrantAccessForNotAuthorizeUserTest()
		{
			//Arrange 
			const int userId = 456;

			//Act
			var actual = _target.AcceptGrantAccess(123, CryptoServiceProvider.EncryptAES(userId.ToString(CultureInfo.InvariantCulture))) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as GrantAccessViewModel;
			Assert.IsNotNull(viewModel, "Viewmodel should not be null");
			Assert.IsNotNull(viewModel.StatusMessage, "Status message should not be null");
			Assert.AreEqual(TextResources.DossierNotAccessibleText, viewModel.StatusMessage.Message, "Status messages are not equal");
			Assert.AreEqual(MessageType.Warning, viewModel.StatusMessage.MessageType, "Message types are not equal");
		}

		/// <summary>
		/// Scenario: Test reject grant dossier share for successful attempt
		/// Expectation: Status should be success
		/// </summary>
		[TestMethod]
		public void RejectGrantAccessTest()
		{
			//Arrange 
			var request = new GrantDossierShareRequest { DossierId = 123, UserId = 456 };
			MockDossierManagementServiceProxy.Expect(x => x.GrantDossierShareRequest(request)).Return(ResponseStatus.Success).IgnoreArguments();
			SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator };
			const int userId = 456;

			//Act
			var actual = _target.RejectGrantAccess(123, CryptoServiceProvider.EncryptAES(userId.ToString(CultureInfo.InvariantCulture))) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as GrantAccessViewModel;
			Assert.IsNotNull(viewModel, "Viewmodel should not be null");
			Assert.IsNotNull(viewModel.StatusMessage, "Status message should not be null");
			Assert.AreEqual(TextResources.GrantDossierShareSharingRejected, viewModel.StatusMessage.Message, "Status messages are not equal");
			Assert.AreEqual(MessageType.Success, viewModel.StatusMessage.MessageType, "Message types are not equal");
		}

		/// <summary>
		/// Scenario: Test reject grant dossier share when already approved
		/// Expectation: Status should be already approved
		/// </summary>
		[TestMethod]
		public void RejectGrantAccessForAlreadyApprovedTest()
		{
			//Arrange 
			var request = new GrantDossierShareRequest { DossierId = 123, UserId = 456 };
			MockDossierManagementServiceProxy.Expect(x => x.GrantDossierShareRequest(request)).Return(ResponseStatus.AlreadyApproved).IgnoreArguments();
			SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator };
			const int userId = 456;

			//Act
			var actual = _target.RejectGrantAccess(123, CryptoServiceProvider.EncryptAES(userId.ToString(CultureInfo.InvariantCulture))) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as GrantAccessViewModel;
			Assert.IsNotNull(viewModel, "Viewmodel should not be null");
			Assert.IsNotNull(viewModel.StatusMessage, "Status message should not be null");
			Assert.AreEqual(TextResources.GrantDossierShareAlreadyApproved, viewModel.StatusMessage.Message, "Status messages are not equal");
			Assert.AreEqual(MessageType.Warning, viewModel.StatusMessage.MessageType, "Message types are not equal");
		}

		/// <summary>
		/// Scenario: Test reject grant dossier share when already rejected
		/// Expectation: Status should be already rejected
		/// </summary>
		[TestMethod]
		public void RejectGrantAccessForAlreadyRejectedTest()
		{
			//Arrange 
			var request = new GrantDossierShareRequest { DossierId = 123, UserId = 456 };
			MockDossierManagementServiceProxy.Expect(x => x.GrantDossierShareRequest(request)).Return(ResponseStatus.AlreadyRejected).IgnoreArguments();
			SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator };
			const int userId = 456;

			//Act
			var actual = _target.RejectGrantAccess(123, CryptoServiceProvider.EncryptAES(userId.ToString(CultureInfo.InvariantCulture))) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as GrantAccessViewModel;
			Assert.IsNotNull(viewModel, "Viewmodel should not be null");
			Assert.IsNotNull(viewModel.StatusMessage, "Status message should not be null");
			Assert.AreEqual(TextResources.GrantDossierShareAlreadyRejected, viewModel.StatusMessage.Message, "Status messages are not equal");
			Assert.AreEqual(MessageType.Warning, viewModel.StatusMessage.MessageType, "Message types are not equal");
		}

		/// <summary>
		/// Scenario: Test reject grant dossier share when data is not accessible 
		/// Expectation: Status should be no access
		/// </summary>
		[TestMethod]
		public void RejectGrantAccessForNotAccessibleTest()
		{
			//Arrange 
			var request = new GrantDossierShareRequest { DossierId = 123, UserId = 456 };
			MockDossierManagementServiceProxy.Expect(x => x.GrantDossierShareRequest(request)).Return(ResponseStatus.NoAccess).IgnoreArguments();
			SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator };
			const int userId = 456;

			//Act
			var actual = _target.RejectGrantAccess(123, CryptoServiceProvider.EncryptAES(userId.ToString(CultureInfo.InvariantCulture))) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as GrantAccessViewModel;
			Assert.IsNotNull(viewModel, "Viewmodel should not be null");
			Assert.IsNotNull(viewModel.StatusMessage, "Status message should not be null");
			Assert.AreEqual(TextResources.DossierNotAccessibleText, viewModel.StatusMessage.Message, "Status messages are not equal");
			Assert.AreEqual(MessageType.Warning, viewModel.StatusMessage.MessageType, "Message types are not equal");
		}

		/// <summary>
		/// Scenario: Test reject grant dossier share for not authorize user 
		/// Expectation: Status should be no access
		/// </summary>
		[TestMethod]
		public void RejectGrantAccessForNotAuthorizeUserTest()
		{
			//Arrange 
			const int userId = 456;

			//Act
			var actual = _target.RejectGrantAccess(123, CryptoServiceProvider.EncryptAES(userId.ToString(CultureInfo.InvariantCulture))) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as GrantAccessViewModel;
			Assert.IsNotNull(viewModel, "Viewmodel should not be null");
			Assert.IsNotNull(viewModel.StatusMessage, "Status message should not be null");
			Assert.AreEqual(TextResources.DossierNotAccessibleText, viewModel.StatusMessage.Message, "Status messages are not equal");
			Assert.AreEqual(MessageType.Warning, viewModel.StatusMessage.MessageType, "Message types are not equal");
		}
		/// <summary>
		/// Checks the search dossier response.
		/// </summary>
		/// <param name="actual">The actual.</param>
		/// <param name="response">The response.</param>
		/// <param name="isNavigationExist">The is navigation exist.</param>
		private static void CheckSearchDossierResponse(JsonResult actual, DossierResponse response, bool isNavigationExist = true)
		{
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Result data should not be null");
			var jsonToken = actual.Parse();
			var dossierItems = jsonToken.GetObject<List<DossierItem>>("response.DossierItems");
			Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
			Assert.AreEqual(response.Count, jsonToken.GetObject<int>("response.Count"));
			Assert.AreEqual(response.DossierItems.Count, dossierItems.Count);
			if (isNavigationExist)
			{
				var dossierNavigation = jsonToken.GetObject<List<DossierNavigation>>("response.DossierNavigation");
				Assert.AreEqual(response.DossierNavigation.Count, dossierNavigation.Count);
			}
		}

		/// <summary>
		/// Asserts the dossier share.
		/// </summary>
		/// <param name="response">The response.</param>
		/// <param name="hash">The hash.</param>
		/// <param name="viewModel">The view model.</param>
		/// <param name="expectedDossierId">The expected dossier identifier.</param>
		/// <param name="expectedSendEmail">if set to <c>true</c> [expected send email].</param>
		private static void AssertDossierShare(SharedDossierResponse response, string hash, ShareDossierAccessViewModel viewModel, long expectedDossierId, bool expectedSendEmail)
		{
			Assert.AreEqual(hash, viewModel.Hash, "Invalid Hash");
			Assert.AreEqual(expectedDossierId, viewModel.DossierId, "Invalid DossierId");
			Assert.AreEqual(response.DossierName, viewModel.DossierName, "Invalid DossierId");
			Assert.AreEqual(expectedSendEmail, viewModel.IsSendNotificationEmailToUser, "Invalid IsSendNotificationEmailToUser");
			Assert.AreEqual(response.IsShowOnPublicDossier, viewModel.IsPublicDossier, "Invalid IsPublicDossier");
			Assert.AreEqual(response.DossierType, viewModel.DossierType, "Invalid DossierType");
			Assert.AreEqual(response.IsUniversity, viewModel.IsUniversity, "Invalid IsUniversity");
			Assert.AreEqual(response.IsGovernmentCompany, viewModel.IsGovernmentCompany, "Invalid company type");
		}

		/// <summary>
		/// Scenario: Test FillSourceDocumentId with null request
		/// Expectation: Actual output should be null
		/// </summary>
		[TestMethod]
		public void FillSourceDocumentIdNullTest()
		{
			//Arrange 
			var po = new PrivateObject(_target);

			//Act
			var actual = po.Invoke("FillSourceDocumentId", new object[] { null }, CultureInfo.InvariantCulture) as List<DossierDocument>;

			//Assert
			Assert.IsNull(actual);
		}

		/// <summary>
		/// Scenario: Test FillSourceDocumentId with invalid request
		/// Expectation: Actual output should be same as request
		/// </summary>
		[TestMethod]
		public void FillSourceDocumentIdInvalidSourceTest()
		{
			//Arrange 
			MockSourceServiceProxy.Expect(x => x.GetSourceDocumentId(null)).Return(null).IgnoreArguments();
			var request = new List<DossierDocument> { new DossierDocument { SourceId = 123 } };
			var po = new PrivateObject(_target);

			//Act
			var actual = po.Invoke("FillSourceDocumentId", new object[] { request }, CultureInfo.InvariantCulture) as List<DossierDocument>;

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(request.Count, actual.Count);
			Assert.AreEqual(request[0].DocumentId, actual[0].DocumentId);
		}

		/// <summary>
		/// Scenario: Test FillSourceDocumentId with valid source
		/// Expectation: Output should contains expected source document id
		/// </summary>
		[TestMethod]
		public void FillSourceDocumentIdValidSourceTest()
		{
			//Arrange 
			MockSourceServiceProxy.Expect(x => x.GetSourceDocumentId(null)).Return(new List<SourceItem> { new SourceItem { DocumentId = "123" } }).IgnoreArguments();
			var po = new PrivateObject(_target);

			//Act
			var actual = po.Invoke("FillSourceDocumentId", new object[] { new List<DossierDocument> { new DossierDocument { SourceId = 123 } } }, CultureInfo.InvariantCulture) as List<DossierDocument>;

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(1, actual.Count);
			Assert.AreEqual("123", actual[0].DocumentId);
		}

		/// <summary>
		/// Scenario: Test the action/method when User pass invalid object as null which does not have access. 
		/// Expectation: Test method should return bad request status code.
		/// </summary>
		[TestMethod]
		public void GetDossierOptionWithBadRequestStatusTest()
		{
			//Act
			var actual = _target.GetDossierOption(null) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
		}

		/// <summary>
		/// Scenario: Test the action/method action when user pass null object. 
		/// Expectation: Test method should return bad request status code.
		/// </summary>
		[TestMethod]
		public void GetDossierOptionWithNullReturnTest()
		{
			//Arrange
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.CompanyId = TestUserData.CompanyId;
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierOption(null)).Return(null).IgnoreArguments();
			const bool expectedResponce = false;

			//Act
			var actual = _target.GetDossierOption(DossierOptionRequest) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual(expectedResponce, actual.Data);
		}

		/// <summary>
		/// Scenario: Test the action/method when user pass valid object for get data 
		/// Expectation: Result should not be null and returns should be DossierOptionResponse as success with list of documents
		/// </summary>
		[TestMethod]
		public void GetDossierOptionTest()
		{
			//Arrange
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.CompanyId = TestUserData.CompanyId;
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierOption(null)).Return(DossierOptionResponse).IgnoreArguments();

			//Act
			var actual = _target.GetDossierOption(DossierOptionRequest) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var dossierOptionResponse = actual.GetObject<DossierOptionResponse>("dossierPreview");
			Assert.IsNotNull(dossierOptionResponse);
			Assert.AreNotEqual(0, dossierOptionResponse.DossierOptionResponseMetadata.Count, "Data must be greater than 0");
			Assert.AreEqual(dossierOptionResponse.DossierOptionResponseMetadata.Count, DossierOptionResponse.DossierOptionResponseMetadata.Count);
			Assert.AreEqual(dossierOptionResponse.DossierOptionResponseMetadata.First().ShowAddToHomepage, DossierOptionResponse.DossierOptionResponseMetadata.First().ShowAddToHomepage);
			Assert.AreEqual(dossierOptionResponse.DossierOptionResponseMetadata.First().ShowChangeFeatures, DossierOptionResponse.DossierOptionResponseMetadata.First().ShowChangeFeatures);
			Assert.AreEqual(dossierOptionResponse.DossierOptionResponseMetadata.First().ShowChangeOwner, DossierOptionResponse.DossierOptionResponseMetadata.First().ShowChangeOwner);
			Assert.AreEqual(dossierOptionResponse.DossierOptionResponseMetadata.First().ShowDelete, DossierOptionResponse.DossierOptionResponseMetadata.First().ShowDelete);
			Assert.AreEqual(dossierOptionResponse.DossierOptionResponseMetadata.First().ShowPdf, DossierOptionResponse.DossierOptionResponseMetadata.First().ShowPdf);
			Assert.AreEqual(dossierOptionResponse.DossierOptionResponseMetadata.First().ShowPublicDossierLink, DossierOptionResponse.DossierOptionResponseMetadata.First().ShowPublicDossierLink);
			Assert.AreEqual(dossierOptionResponse.DossierOptionResponseMetadata.First().ShowShare, DossierOptionResponse.DossierOptionResponseMetadata.First().ShowShare);
			Assert.AreEqual(dossierOptionResponse.DossierOptionResponseMetadata.First().ShowTagLink, DossierOptionResponse.DossierOptionResponseMetadata.First().ShowTagLink);
		}

		/// <summary>
		/// Scenario: Test GetExistingDossiersForCollectionDossierTypeTest  action for collect data of collection dossiertype.
		/// Expectation: Dossier list should not be null
		/// </summary>
		[TestMethod]
		public void GetExistingDossiersForCollectionDossierTypeTest()
		{
			//Arrange
			var saveDocumentInDossierViewModel = new SaveDocumentInDossierViewModel
			{
				DossierName = "09032014_Dossier_1",
				DocumentId = "01515444",
				CompanyId = TestUserData.CompanyId,
				CurrentlyOpenedDossierId = 11,
				DossierId = 2504,
				DossierRemarks = "09032014_Dossier_Remark",
				DossierDocuments = TestData.DossierDocumentWithSourceDocumentType,
				ExistingDossiers = ExistingDossiersDocumentResponse,
				DossierType = DossierType.Collection
			};
			var response = ExistingDossiersDocumentResponse;
			MockFeature.Expect(x => x.IsEnable()).Return(true);
			MockDossierManagementServiceProxy.Expect(x => x.GetExistingDossiersList(0, 0, true, false))
									   .Return(ExistingDossiersDocumentResponse)
									   .IgnoreArguments();

			//Act
			var actual = _target.GetExistingDossiers(saveDocumentInDossierViewModel) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as SaveDocumentInDossierViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.IsNotNull(viewModel.ExistingDossiers, "ExistingDossiers should not be null");
			Assert.IsNotNull(viewModel.ExistingDossiers.ExistingRecentDossiers, "ExistingRecentDossiers should not be null");
			Assert.AreEqual(response.ExistingRecentDossiers.Count, viewModel.ExistingDossiers.ExistingRecentDossiers.Count, "Invalid ExistingRecentDossiers Count");
			Assert.IsNotNull(viewModel.ExistingDossiers.ExistingOtherDossiers, "ExistingOtherDossiers should not be null");
			Assert.AreEqual(response.ExistingOtherDossiers.Count, viewModel.ExistingDossiers.ExistingOtherDossiers.Count, "Invalid ExistingOtherDossiers Count");
			Assert.AreEqual(response.ExistingOtherDossiers[0].Hash, viewModel.ExistingDossiers.ExistingOtherDossiers[0].Hash);
			Assert.AreEqual(response.ExistingRecentDossiers[0].Hash, viewModel.ExistingDossiers.ExistingRecentDossiers[0].Hash);
			MockDossierManagementServiceProxy.VerifyAllExpectations();
		}

		/// <summary>
		/// Scenario: Test GetExistingDossiersForNullDossierDocumentsTest action for null dossier documents when bookmarklet use.
		/// Expectation: Dossier list should not be null
		/// </summary>
		[TestMethod]
		public void GetExistingDossiersForNullDossierDocumentsTest()
		{
			//Arrange
			var saveDocumentInDossierViewModel = new SaveDocumentInDossierViewModel
			{
				DossierName = null,
				DocumentId = null,
				CompanyId = TestUserData.CompanyId,
				CurrentlyOpenedDossierId = 0,
				DossierId = 0,
				DossierRemarks = "09032014_Dossier_Remark",
				DossierDocuments = null,
				ExistingDossiers = null,
				DossierType = null
			};
			var response = TestData.ExistingDossiersResponse;
			MockFeature.Expect(x => x.IsEnable()).Return(true);
			MockDossierManagementServiceProxy.Expect(x => x.GetExistingDossiersList(0, 0, false, false))
									   .Return(TestData.ExistingDossiersResponse)
									   .IgnoreArguments();

			//Act
			var actual = _target.GetExistingDossiers(saveDocumentInDossierViewModel) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as SaveDocumentInDossierViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.IsNotNull(viewModel.ExistingDossiers, "ExistingDossiers should not be null");
			Assert.IsNotNull(viewModel.ExistingDossiers.ExistingRecentDossiers, "ExistingRecentDossiers should not be null");
			Assert.AreEqual(response.ExistingRecentDossiers.Count, viewModel.ExistingDossiers.ExistingRecentDossiers.Count, "Invalid ExistingRecentDossiers Count");
			Assert.IsNotNull(viewModel.ExistingDossiers.ExistingOtherDossiers, "ExistingOtherDossiers should not be null");
			Assert.AreEqual(response.ExistingOtherDossiers.Count, viewModel.ExistingDossiers.ExistingOtherDossiers.Count, "Invalid ExistingOtherDossiers Count");
			MockDossierManagementServiceProxy.VerifyAllExpectations();
		}

		/// <summary>
		/// Scenario: Test GetExistingDossiers action while moving only notes from dossier result page inside existing dossier or collection.
		/// Expectation: Dossier list should not be null and match with expectation.
		/// </summary>
		[TestMethod]
		public void GetExistingDossiersToMoveOnlyNotesFromDossierResultTest()
		{
			//Arrange
			var saveDocumentInDossierViewModel = new SaveDocumentInDossierViewModel
			{
				CurrentlyOpenedDossierId = 11,
				DossierDocuments = DossierDocumentsWithOnlyNotes
			};
			var response = ExistingDossiersDocumentResponseForAddingNotesOnly;
			MockDossierManagementServiceProxy.Expect(x => x.GetExistingDossiersList(0, saveDocumentInDossierViewModel.CurrentlyOpenedDossierId, true, false)).Return(ExistingDossiersDocumentResponseForAddingNotesOnly).IgnoreArguments();

			//Act
			var actual = _target.GetExistingDossiers(saveDocumentInDossierViewModel) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as SaveDocumentInDossierViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.IsNotNull(viewModel.ExistingDossiers, "ExistingDossiers should not be null");
			Assert.IsNotNull(viewModel.ExistingDossiers.ExistingRecentDossiers, "ExistingRecentDossiers should not be null");
			Assert.AreEqual(response.ExistingRecentDossiers.Count, viewModel.ExistingDossiers.ExistingRecentDossiers.Count, "Invalid ExistingRecentDossiers Count");
			Assert.IsNotNull(viewModel.ExistingDossiers.ExistingOtherDossiers, "ExistingOtherDossiers should not be null");
			Assert.AreEqual(response.ExistingOtherDossiers.Count, viewModel.ExistingDossiers.ExistingOtherDossiers.Count, "Invalid ExistingOtherDossiers Count");
			MockDossierManagementServiceProxy.VerifyAllExpectations();
		}

		/// <summary>
		/// Scenario: When user wants to send the newsletter but the passed hash value doesn't matches with the hash value of the given dossier id.
		/// Expectation: Result should not be null and returns 400 or bad request as message.
		/// </summary>
		[TestMethod]
		public void SaveSendNewsletterBadRequestTest()
		{
			//Arrange
			var newsletterRecipientViewModel = new NewsletterRecipientViewModel
			{
				NewsletterId = 2699,
				IsPreview = true,
				Hash = DataValidator.GetHash("2688"),
				ParentNewsletterId = 77895
			};

			//Act
			var actual = _target.SaveSendNewsletter(newsletterRecipientViewModel) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
		}

		/// <summary>
		/// Scenario: When user wants to send the newsletter but having no access to dossier.
		/// Expectation: Result should not be null and returns badrequest as message
		/// </summary>
		[TestMethod]
		public void SaveSendNewsletterNoAccessTest()
		{
			//Arrange
			const long dossierId = 2699;
			var newsletterRecipientViewModel = new NewsletterRecipientViewModel
			{
				NewsletterId = dossierId,
				IsPreview = true,
				Hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture)),
				ParentNewsletterId = 77895,
				DistributionType = SharingTypes.Private
			};
			MockDossierManagementServiceProxy.Expect(x => x.SendNewsletter(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();

			//Act
			var actual = _target.SaveSendNewsletter(newsletterRecipientViewModel) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
		}

		/// <summary>
		/// Scenario: When user wants to send the newsletter but having no documents
		/// Expectation: Result should not be null and returns false as success.
		/// </summary>
		[TestMethod]
		public void SaveSendNewsletterDocumentNotFoundTest()
		{
			//Arrange
			const long dossierId = 2699;
			var newsletterRecipientViewModel = new NewsletterRecipientViewModel
			{
				NewsletterId = dossierId,
				IsPreview = true,
				Hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture)),
				ParentNewsletterId = 77895,
				DistributionType = SharingTypes.Private
			};
			MockDossierManagementServiceProxy.Expect(x => x.SendNewsletter(null)).Return(ResponseStatus.DocumentNotFound).IgnoreArguments();

			//Act
			var actual = _target.SaveSendNewsletter(newsletterRecipientViewModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			Assert.AreEqual(false, actual.GetObject<bool>("success"));
			Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
		}

		/// <summary>
		/// Scenario: When user wants to send the newsletter but view model request validation fail
		/// Expectation: Result should not be null and returns false as success and return message NewsletterSubscriptionDateRequireMessage
		/// </summary>
		[TestMethod]
		public void SaveSendNewsletterViewModelValidationFailTest()
		{
			//Arrange
			const long dossierId = 2699;
			var newsletterRecipientViewModel = new NewsletterRecipientViewModel
			{
				NewsletterId = dossierId,
				IsPreview = true,
				Hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture)),
				ParentNewsletterId = 77895,
				DistributionType = SharingTypes.Private,
				IsAddExternalRecipient = true
			};

			//Act
			var actual = _target.SaveSendNewsletter(newsletterRecipientViewModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			Assert.AreEqual(false, actual.GetObject<bool>("success"));
			Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
			Assert.AreEqual(TextResources.NewsletterSubscriptionDateRequireMessage, actual.GetObject<string>("response"));
		}

		/// <summary>
		/// Scenario: When user wants to send the newsletter and preview needed
		/// Expectation: Result should not be null and returns true as success and message SendNewsletterPreviewSuccess
		/// </summary>
		[TestMethod]
		public void SaveSendNewsletterSuccessWithPreviewTest()
		{
			//Arrange
			const long dossierId = 2699;
			var newsletterRecipientViewModel = new NewsletterRecipientViewModel
			{
				NewsletterId = dossierId,
				IsPreview = true,
				Hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture)),
				ParentNewsletterId = 77895,
				DistributionType = SharingTypes.Private
			};
			MockDossierManagementServiceProxy.Expect(x => x.SendNewsletter(null)).Return(ResponseStatus.Success).IgnoreArguments();

			//Act
			var actual = _target.SaveSendNewsletter(newsletterRecipientViewModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			Assert.AreEqual(true, actual.GetObject<bool>("success"));
			Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
			Assert.AreEqual(TextResources.SendNewsletterPreviewSuccess, actual.GetObject<string>("response"));
		}

		/// <summary>
		/// Scenario: When user wants to send the newsletter and no preview needed
		/// Expectation: Result should not be null and returns true as success and page will refresh
		/// </summary>
		[TestMethod]
		public void SaveSendNewsletterSuccessWithNoPreviewTest()
		{
			//Arrange
			const long dossierId = 2699;
			var newsletterRecipientViewModel = new NewsletterRecipientViewModel
			{
				NewsletterId = dossierId,
				IsPreview = false,
				Hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture)),
				ParentNewsletterId = 77895,
				DistributionType = SharingTypes.Company,
				SubscriptionType = NewsletterSubscriptionType.None
			};
			MockDossierManagementServiceProxy.Expect(x => x.SendNewsletter(null)).Return(ResponseStatus.Success).IgnoreArguments();

			//Act
			var actual = _target.SaveSendNewsletter(newsletterRecipientViewModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			Assert.AreEqual(true, actual.GetObject<bool>("success"));
			Assert.AreEqual(true, actual.GetObject<bool>("pageRefresh"));
		}

		/// <summary>
		/// Scenario: When user wants to send the newsletter but some exception occur
		/// Expectation: Result should not be null and returns false as success
		/// </summary>
		[TestMethod]
		public void SaveSendNewsletterFailedTest()
		{
			//Arrange
			const long dossierId = 2699;
			var newsletterRecipientViewModel = new NewsletterRecipientViewModel
			{
				NewsletterId = dossierId,
				IsPreview = true,
				Hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture)),
				ParentNewsletterId = 77895,
				DistributionType = SharingTypes.Private
			};
			MockDossierManagementServiceProxy.Expect(x => x.SendNewsletter(null)).Return(string.Empty).IgnoreArguments();

			//Act
			var actual = _target.SaveSendNewsletter(newsletterRecipientViewModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			Assert.AreEqual(false, actual.GetObject<bool>("success"));
		}

		/// <summary>
		/// Scenario: When user wants to send the newsletter.
		/// Expectation: Result should not be null and returns true as success and page will refresh
		/// </summary>
		[TestMethod]
		public void SaveSendNewsletterSuccessTest()
		{
			//Arrange
			const long dossierId = 2699;
			var newsletterRecipientViewModel = new NewsletterRecipientViewModel
			{
				NewsletterId = dossierId,
				IsPreview = false,
				Hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture)),
				ParentNewsletterId = 77895,
				DistributionType = SharingTypes.Company,
				SubscriptionType = NewsletterSubscriptionType.None
			};
			MockDossierManagementServiceProxy.Expect(x => x.SendNewsletter(null)).Return(ResponseStatus.Success).IgnoreArguments();
			SessionManager.UserId = 1;

			//Act
			var actual = _target.SaveSendNewsletter(newsletterRecipientViewModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			Assert.AreEqual(true, actual.GetObject<bool>("success"));
			Assert.AreEqual(true, actual.GetObject<bool>("pageRefresh"));
		}

		/// <summary>
		/// Scenario: When user wants to send the newsletter and no recipient is added.
		/// Expectation: Result should not be null and returns false as success.
		/// </summary>
		[TestMethod]
		public void SaveSendNewsletterNoRecipientTest()
		{
			//Arrange
			const long dossierId = 2699;
			var newsletterRecipientViewModel = new NewsletterRecipientViewModel
			{
				NewsletterId = dossierId,
				IsPreview = false,
				Hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture)),
				ParentNewsletterId = 77895,
				DistributionType = SharingTypes.Company,
				SubscriptionType = NewsletterSubscriptionType.None
			};
			MockDossierManagementServiceProxy.Expect(x => x.SendNewsletter(null)).Return(ResponseStatus.UserNotFound).IgnoreArguments();
			SessionManager.UserId = 1;

			//Act
			var actual = _target.SaveSendNewsletter(newsletterRecipientViewModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			Assert.AreEqual(false, actual.GetObject<bool>("success"));
			Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
		}

		/// <summary>
		/// Scenario: When user wants to send the newsletter to external user but enters invalid email which doesn't exist in LI.
		/// Expectation: Result should not be null and returns false as success and return message AddRecipientSomeEmailAreInvalid
		/// </summary>
		[TestMethod]
		public void SaveSendNewsletterWithInvalidEmailTest()
		{
			//Arrange
			const long dossierId = 2699;
			var newsletterRecipientViewModel = new NewsletterRecipientViewModel
			{
				NewsletterId = dossierId,
				IsPreview = true,
				Hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture)),
				ParentNewsletterId = 77895,
				DistributionType = SharingTypes.Private
			};
			MockDossierManagementServiceProxy.Expect(x => x.SendNewsletter(null)).Return(ResponseStatus.NotAllowed).IgnoreArguments();

			//Act
			var actual = _target.SaveSendNewsletter(newsletterRecipientViewModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			Assert.AreEqual(false, actual.GetObject<bool>("success"));
			Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
			Assert.AreEqual(TextResources.AddRecipientSomeEmailAreInvalid, actual.GetObject<string>("response"));
		}

		/// <summary>
		/// Scenario: When user click on the send button after deleting all the recipients.
		/// Expectation: Result should not be null and returns false as success and return message SharingNewsletterDistributionEmailNotExistMessage
		/// </summary>
		[TestMethod]
		public void SaveSendNewsletterAfterDeletingAllRecipientsTest()
		{
			//Arrange
			const long dossierId = 2699;
			var newsletterRecipientViewModel = new NewsletterRecipientViewModel
			{
				NewsletterId = dossierId,
				IsPreview = true,
				Hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture)),
				ParentNewsletterId = 77895,
				DistributionType = SharingTypes.Private
			};
			MockDossierManagementServiceProxy.Expect(x => x.SendNewsletter(null)).Return(ResponseStatus.EmailNotExist).IgnoreArguments();

			//Act
			var actual = _target.SaveSendNewsletter(newsletterRecipientViewModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			Assert.AreEqual(false, actual.GetObject<bool>("success"));
			Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
			Assert.AreEqual(TextResources.SharingNewsletterDistributionEmailNotExistMessage, actual.GetObject<string>("response"));
		}

		/// <summary>
		/// Scenario: Test GetLastDossierIdByUserId action for last dossier id by logging user
		/// Expectation: response should not be null and get dossier id.
		/// </summary>
		[TestMethod]
		public void GetLastDossierIdByUserIdTest()
		{
			// Arrange
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.CompanyId = TestUserData.CompanyId;
			MockDossierManagementServiceProxy.Expect(x => x.GetLastDossierIdByUserId(0)).Return(6110).IgnoreArguments();
			const long expetedDossierId = 6110;

			//Act 
			var actual = _target.GetLastDossierId() as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			Assert.AreEqual(expetedDossierId, actual.Data);
		}

		/// <summary>
		/// Scenario: When user want to delete the dossier from the homepage but passes null as argument.
		/// Expectation: Response should not be null and return bad request status code.
		/// </summary>
		[TestMethod]
		public void LoadRemoveDossierFromHomepageNullTest()
		{
			//Act
			var actual = _target.LoadRemoveDossierFromHomepage(null) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
		}

		/// <summary>
		/// Scenario: When user want to delete the dossier from the homepage and open the lightbox for confirmation.
		/// Expectation: Response should not be null and returns partial view with appropriate view model.
		/// </summary>
		[TestMethod]
		public void LoadRemoveDossierFromHomepageTest()
		{
			//Arrange
			var removeDossierFromHomepage = new RemoveDossierFromHomepage
			{
				Id = 4487,
				Name = "Dossier A",
				Hash = DataValidator.GetHash("4487")
			};

			//Act
			var actual = _target.LoadRemoveDossierFromHomepage(removeDossierFromHomepage) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual);
			var viewModel = actual.Model as RemoveDossierFromHomepageViewModel;
			Assert.IsNotNull(viewModel);
			Assert.AreEqual(viewModel.Id, removeDossierFromHomepage.Id);
			Assert.AreEqual(viewModel.Name, removeDossierFromHomepage.Name);
			Assert.AreEqual(viewModel.Hash, removeDossierFromHomepage.Hash);
		}

		/// <summary>
		/// Scenario: When user want to delete the dossier from the homepage but invalid data as argument.
		/// Expectation: Response should not be null and return bad request status code.
		/// </summary>
		[TestMethod]
		public void RemoveSelectedDossierFromHomepageNullTest()
		{
			//Arrange
			var removeDossierFromHomepageViewModel = new RemoveDossierFromHomepageViewModel
			{
				Id = 4487,
				Name = "Dossier A",
				Hash = DataValidator.GetHash("4488")
			};

			//Act
			var actual = _target.RemoveSelectedDossierFromHomepage(removeDossierFromHomepageViewModel) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
		}

		/// <summary>
		/// Scenario: When user want to delete the dossier from the homepage but is already deleted by other user.
		/// Expectation: Result should match with all expectation.
		/// </summary>
		[TestMethod]
		public void RemoveSelectedDossierFromHomepageWhichAlreadyMarkDeletedTest()
		{
			//Arrange
			var removeDossierFromHomepageViewModel = new RemoveDossierFromHomepageViewModel
			{
				Id = 4487,
				Name = "Dossier A",
				Hash = DataValidator.GetHash("4487")
			};
			MockDossierManagementServiceProxy.Expect(x => x.RemoveDossierFromHomepage(null)).Return(ResponseStatus.NotFound).IgnoreArguments();

			//Act
			var actual = _target.RemoveSelectedDossierFromHomepage(removeDossierFromHomepageViewModel) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
		}

		/// <summary>
		/// Scenario: When user want to delete the dossier from the homepage and user don't have rights to do so.
		/// Expectation: Response should not be null and return false as success result and message DossierNotAccessibleText
		/// </summary>
		[TestMethod]
		public void RemoveSelectedDossierFromHomepageNoAccessTest()
		{
			//Arrange
			var removeDossierFromHomepageViewModel = new RemoveDossierFromHomepageViewModel
			{
				Id = 4487,
				Name = "Dossier A",
				Hash = DataValidator.GetHash("4487")
			};
			MockDossierManagementServiceProxy.Expect(x => x.RemoveDossierFromHomepage(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();

			//Act
			var actual = _target.RemoveSelectedDossierFromHomepage(removeDossierFromHomepageViewModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			var viewModel = actual.Data as RemoveDossierFromHomepageResponseViewModel;
			Assert.IsNotNull(viewModel);
			Assert.AreEqual(false, viewModel.IsSuccess);
			Assert.AreEqual(TextResources.DossierNotAccessibleText, viewModel.Message);
		}

		/// <summary>
		/// Scenario: When user want to delete the dossier from the homepage and it is successfully deleted.
		/// Expectation: Response should not be null and return true as success result.
		/// </summary>
		[TestMethod]
		public void RemoveSelectedDossierFromHomepageTest()
		{
			//Arrange
			var removeDossierFromHomepageViewModel = new RemoveDossierFromHomepageViewModel
			{
				Id = 4487,
				Name = "Dossier A",
				Hash = DataValidator.GetHash("4487")
			};
			MockDossierManagementServiceProxy.Expect(x => x.RemoveDossierFromHomepage(null)).Return(ResponseStatus.Success).IgnoreArguments();

			//Act
			var actual = _target.RemoveSelectedDossierFromHomepage(removeDossierFromHomepageViewModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			var viewModel = actual.Data as RemoveDossierFromHomepageResponseViewModel;
			Assert.IsNotNull(viewModel);
			Assert.AreEqual(true, viewModel.IsSuccess);
		}

		/// <summary>
		/// Scenario: Test method to get user's dossier list based on secondary search text. 
		/// Expectation: Result should not be null and return all dossier names as per user's input. 
		/// </summary>
		[TestMethod]
		public void AutoCompleteDossierListSuccessTest()
		{
			// Arrange
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierNames(null, 0, 2)).Return(DossierNamesList).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;
			const string query = "est";

			//Act
			var actual = _target.AutoCompleteDossierList(query) as JsonNetActionResult;

			//Assert
			Assert.IsNotNull(actual);
			var model = actual.Data as AutoCompleteResultsAdvance;
			Assert.IsNotNull(model);
			Assert.IsNotNull(model.Suggestions);
			Assert.AreEqual(2, model.Suggestions.Count);
			Assert.AreEqual("est", model.Query);
			Assert.AreEqual("DTEST", model.Suggestions[0].Value);
			Assert.AreEqual("DTEST; Editie 29-05-2020", model.Suggestions[1].Value);
		}

		/// <summary>
		/// Scenario: Test method is verifying empty list response when search text is empty.  
		/// Expectation: Result should be empty list.
		/// </summary>
		[TestMethod]
		public void AutoCompleteDossierListNoDataFoundTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.GetDossierNames(null, 0, 2)).Return(null).IgnoreArguments();
			const string query = "NK";

			//Act
			var actual = _target.AutoCompleteDossierList(query) as JsonNetActionResult;

			//Assert
			Assert.IsNotNull(actual);
			var model = actual.Data as AutoCompleteResultsAdvance;
			Assert.IsNotNull(model);
			Assert.IsNotNull(model.Suggestions);
			Assert.AreEqual(0, model.Suggestions.Count);
		}

		/// <summary>
		/// Scenario: Tests the Saves the document open partial view result.
		/// Expectation:Result should not be null
		/// </summary>
		[TestMethod]
		public void SaveDocumentOpenPartialViewResultTest()
		{
			//Arrange
			var response = SaveDocumentInDossierViewModel;
			MockDossierManagementServiceProxy.Expect(x => x.GetExistingDossiersSummary(0, 0, true)).IgnoreArguments();

			//Act
			var actual = _target.SaveDocumentInDossier(response) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as SaveDocumentInDossierViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(response.CompanyId, viewModel.CompanyId, "Invalid CompanyId");
			Assert.AreEqual(response.DossierId, viewModel.DossierId, "Invalid DossierId");
			Assert.AreEqual(response.DocumentId, viewModel.DocumentId, "Invalid DocumentId");
			Assert.IsNotNull(viewModel.DossierDocuments, "DossierDocuments should not be null");
			Assert.AreEqual(response.DossierDocuments.Count, viewModel.DossierDocuments.Count, "Invalid DossierDocuments count");
			Assert.IsNotNull(viewModel.ExistingDossiersSummary, "ExistingDossiersSummary should not be null");
		}

		/// <summary>
		/// Scenario: Test CreateNewDossier post  action for maximum dossier limit reached
		/// Expectation:  Method should return message for maximum dossier limit reached
		/// </summary>
		[TestMethod]
		public void CreateNewDossierPostMaxDossierReachedTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.CreateNewDossier(null)).Return(new CreateDossierResponse { Status = ResponseStatus.MaxDossiersReached }).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;

			//Act
			var actual = _target.CreateNewDossierPost(TestData.SaveDocumentInDossierViewModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(TextResources.DossiersMaximumLimitReachedMessage, actual.GetObject<string>("response.FrontEndActionMessageViewModel.Message"), "Invalid Message");
		}

		/// <summary>
		/// Scenario: Test CreateNewDossier post action when requested with null value
		/// Expectation:  Result should match all expectations.
		/// </summary>
		[TestMethod]
		public void CreateNewDossierWithBadRequestTest()
		{
			//Arrange
			MockDossierManagementServiceProxy.Expect(x => x.CreateNewDossier(null)).Return(null).IgnoreArguments();
			SessionManager.UserId = TestUserData.UserId;

			//Act
			var actual = _target.CreateNewDossierPost(TestData.SaveDocumentInDossierViewModel) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
		}

		/// <summary>
		/// Scenario: Test SaveDocument action for max dossiers limit reached
		/// Expectation: Method should return message for max dossiers limit reached
		/// </summary>
		[TestMethod]
		public void SaveDocumentWithPostDataWithMaxDossiersLimitReached()
		{
			//Arrange
			var response = TestData.MaximumDossierLimitReached;
			MockDossierManagementServiceProxy.Expect(x => x.SaveDocumentsInDossier(null)).Return(MaxDossiersReachedResponse).IgnoreArguments();
			SessionManager.CompanyId = TestUserData.CompanyId;
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.UserEmailAddress = TestUserData.Email;
			SessionManager.CompanyName = TestUserData.CompanyName;

			//Act
			var actual = _target.SaveDocument(response) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
			Assert.AreEqual(TextResources.DossiersMaximumLimitReachedMessage, actual.GetObject<string>("response.FrontEndActionMessageViewModel.Message"), "Invalid Message");
		}


		/// <summary>
		/// Scenario: This test method is verifying the functionality of upload citation.
		/// Expectation: Expected message should be same as "File size exceeded" 
		/// </summary>
		[TestMethod]
		public void FileUploadHandlerFileSizeExceededTest()
		{
			// Assert
			MockAppSettingManager.Expect(x => x.GetKeyInternal("CitationExtractionMaximumFileSize", 5)).Return(5).Repeat.Any();

			//Act
			var actual = _target.FileUploadHandler(GetDummyFile(), "Citation", true) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(TextResources.CitationExtractorFileSizeExceeded, actual.GetObject<string>("FrontEndActionMessageViewModel.Message"), "Invalid Message");
		}

		/// <summary>
		/// Scenario: This test method is verifying the functionality of upload citation.
		/// Expectation: Expected message should be same as "Invalid File type" 
		/// </summary>
		[TestMethod]
		public void FileUploadHandlerInvalidFileTypeTest()
		{
			//Act
			var actual = _target.FileUploadHandler(GetDummyTxtFile(), "Citation", false) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(TextResources.CitationExtractorInvalidFileType, actual.GetObject<string>("FrontEndActionMessageViewModel.Message"), "Invalid Message");
		}

		/// <summary>
		/// Scenario: This test method is verifying the functionality of upload citation.
		/// Expectation: Expected message should be same as "File mandatory" 
		/// </summary>
		[TestMethod]
		public void FileUploadHandlerFileMandatoryTest()
		{
			//Act
			var actual = _target.FileUploadHandler(null, "Citation", false) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(TextResources.CitationExtractorFileMandatory, actual.GetObject<string>("FrontEndActionMessageViewModel.Message"), "Invalid Message");
		}

		/// <summary>
		/// Scenario: This test method is verifying the functionality of upload citation.
		/// Expectation: Expected message should be same as "Dossier name is mandatory" 
		/// </summary>
		[TestMethod]
		public void FileUploadHandlerDossierNameTest()
		{
			//Act
			var actual = _target.FileUploadHandler(null, string.Empty, true) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(TextResources.CitationExtractorDossierNameMandatory, actual.GetObject<string>("FrontEndActionMessageViewModel.Message"), "Invalid Message");
		}

		/// <summary>
		/// Scenario: This test method is verifying the functionality of upload citation.
		/// Expectation: Expected message should be same as "Something went wrong!" 
		/// </summary>
		[TestMethod]
		public void FileUploadHandlerInvalidResponseTest()
		{
			//Arrange
			MockCitationService.Expect(x => x.CreateCitationAcknowledgment(null)).Return(new CitationExtractionResponse { Status = ResponseStatus.Invalid }).IgnoreArguments();

			//Act
			var actual = _target.FileUploadHandler(GetBookPdfDocumentFile(), "Citation", false) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(TextResources.InvalidResponseMessage, actual.GetObject<string>("FrontEndActionMessageViewModel.Message"), "Invalid Message");
		}

		/// <summary>
		/// Scenario: This test method is verifying the functionality of upload citation.
		/// Expectation: Expected Response status should be "Successful"
		/// </summary>
		[TestMethod]
		public void FileUploadHandlerTest()
		{
			//Arrange
			MockCitationService.Expect(x => x.CreateCitationAcknowledgment(null)).Return(new CitationExtractionResponse { Status = ResponseStatus.Success }).IgnoreArguments();
			MockCrabRequestHandler.Expect(x => x.PostFile(string.Empty, null, string.Empty, string.Empty)).Return(ResponseStatus.Success).IgnoreArguments();
			MockFileUploader.Expect(x => x.Upload(null)).IgnoreArguments().Return("https://files.legalintelligence.com/remote.php/dav/files/LI_Process_Data/TST_FE_UPLOAD/832/Citations/8de781c2-0e50-4062-b05a-8512f600c5c2.pdf");

			//Act
			var actual = _target.FileUploadHandler(GetBookPdfDocumentFile(), "Citation", true) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			var viewModel = actual.Data as FileUploadHandlerViewModel;
			Assert.IsNotNull(viewModel);
			Assert.AreEqual(true, viewModel.Success);
		}

		/// <summary>
		/// Scenario: This test method is verifying the functionality of upload citation for empty file.
		/// Expectation: Expected Response status should not be success.
		/// </summary>
		[TestMethod]
		public void FileUploadHandlerForEmptyFileTest()
		{
			//Arrange
			MockCitationService.Expect(x => x.CreateCitationAcknowledgment(null)).Return(new CitationExtractionResponse { Status = ResponseStatus.Success }).IgnoreArguments();
			MockFileUploader.Expect(x => x.Upload(null)).IgnoreArguments().Throw(new WebException("Server not reachable."));

			//Act
			var actual = _target.FileUploadHandler(GetEmptyFile(), "Citation", false) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			var viewModel = actual.Data as FileUploadHandlerViewModel;
			Assert.IsNotNull(viewModel);
			Assert.AreEqual(false, viewModel.Success);
		}

		/// <summary>
		/// Scenario: This test method is verifying the functionality of upload citation when server not reachable while uploading document..
		/// Expectation: Result should match with all expectations.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(WebException))]
		public void FileUploadHandlerThrowsExceptionTest()
		{
			//Arrange
			MockCitationService.Expect(x => x.CreateCitationAcknowledgment(null)).Return(new CitationExtractionResponse { Status = ResponseStatus.Success }).IgnoreArguments();
			MockCrabRequestHandler.Expect(x => x.PostFile(string.Empty, null, string.Empty, string.Empty)).Return(ResponseStatus.Success).IgnoreArguments();
			MockFileUploader.Expect(x => x.Upload(null)).IgnoreArguments().Throw(new WebException("Server not reachable."));

			//Act
			var actual = _target.FileUploadHandler(GetBookPdfDocumentFile(), "Citation", false) as JsonResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.Data);
			var viewModel = actual.Data as FileUploadHandlerViewModel;
			Assert.IsNotNull(viewModel);
			Assert.AreEqual(false, viewModel.Success);
		}

		/// <summary>
		/// Scenario: When user wants to upload file for citation process.
		/// Expectation: Result should match the expectations.
		/// </summary>
		[TestMethod]
		public void LoadUploadFileHandlerTest()
		{
			//Act
			var actual = _target.LoadUploadFileHandler() as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.ViewName);
			Assert.IsNull(actual.Model);
		}

		/// <summary>   
		/// Scenario: Test SaveShareDossierAccess action for private note exist.
		/// Expectation: Result should be same as expected.
		/// </summary>
		[TestMethod]
		public void SaveShareDossierAccessForPrivateNoteExistStatusTest()
		{
			// Arrange
			MockDossierManagementServiceProxy.Expect(x => x.SaveSharedDossierRequest(null)).Return(TestData.SaveSharedDossierResponsePrivateNoteExistStatus).IgnoreArguments();

			//Act
			var actual = _target.SaveShareDossierAccess(TestData.ShareDossierAccessViewModelRequest) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			var jsonToken = actual.Parse();
			var frontEndActionMessageViewModel = jsonToken.GetObject<FrontEndActionMessageViewModel>("response.FrontEndActionMessageViewModel");
			Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
			Assert.AreEqual(MessageType.Error, frontEndActionMessageViewModel.MessageType);
			Assert.AreEqual(TextResources.DossierResultsShareSharingChanged, frontEndActionMessageViewModel.Message);
		}

		/// <summary>   
		/// Scenario: Test SaveShareDossierAccess action for private note exist with sharing change.
		/// Expectation: Result should be same as expected.
		/// </summary>
		[TestMethod]
		public void SaveShareDossierAccessForPrivateNoteExistStatusWithSharingChangeTest()
		{
			// Arrange
			var response = TestData.SaveSharedDossierResponsePrivateNoteExistStatus;
			response.IsSharingChange = true;
			MockDossierManagementServiceProxy.Expect(x => x.SaveSharedDossierRequest(null)).Return(response).IgnoreArguments();

			//Act
			var actual = _target.SaveShareDossierAccess(TestData.ShareDossierAccessViewModelRequest) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			var jsonToken = actual.Parse();
			var frontEndActionMessageViewModel = jsonToken.GetObject<FrontEndActionMessageViewModel>("response.FrontEndActionMessageViewModel");
			Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
			Assert.AreEqual(MessageType.Error, frontEndActionMessageViewModel.MessageType);
			Assert.AreEqual(TextResources.DossierResultsShareSharingChanged, frontEndActionMessageViewModel.Message);
		}

		/// <summary>   
		/// Scenario: Test SaveShareDossierAccess action for external company sharing
		/// Expectation: Method should return dossier sharing some email address are invalid error status
		/// </summary>
		[TestMethod]
		public void SaveShareDossierAccessForSuccessStatusTest()
		{
			// Arrange
			MockDossierManagementServiceProxy.Expect(x => x.SaveSharedDossierRequest(null)).Return(TestData.SaveSharedDossierResponseSuccessStatus).IgnoreArguments();

			//Act
			var actual = _target.SaveShareDossierAccess(TestData.ShareDossierAccessViewModelRequest) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
		}

		/// <summary>
		/// Scenario: Test LoadChangeDossierOwner action method when company type is alumni.
		/// Expectation: Result should be same as expected.
		/// </summary>
		[TestMethod]
		public void LoadChangeDossierOwnerWhenAlumniCompanyTest()
		{
			//Arrange
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.CompanyType = CompanyType.Alumni;

			// Act
			var actual = _target.LoadChangeDossierOwner(TestData.DossierIds) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test SaveChangeDossierOwner action method when company type is alumni.
		/// Expectation: Result should be same as expected.
		/// </summary>
		[TestMethod]
		public void SaveChangeDossierOwnerWhenAlumniCompanyTest()
		{
			// Arrange
			SessionManager.UserId = TestUserData.UserId;
			SessionManager.CompanyType = CompanyType.Alumni;

			// Act
			var actual = _target.SaveChangeDossierOwner(TestData.DossierOwnerListModel) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test LoadShareDossierAccess action method when company type is alumni.
		/// Expectation: Result should be same as expected.
		/// </summary>
		[TestMethod]
		public void LoadShareDossierAccessWhenAlumniCompanyTest()
		{
			// Arrange
			SessionManager.CompanyType = CompanyType.Alumni;

			//Act
			var actual = _target.LoadShareDossierAccess(1, false, DataValidator.GetHash("1")) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test load newsletter distribution list when company type is alumni.
		/// Expectation: Result should be same as expected.
		/// </summary>
		[TestMethod]
		public void LoadNewsletterDistributionListWhenAlumniCompanyTest()
		{
			// Arrange
			SessionManager.CompanyId = TestUserData.CompanyId;
			SessionManager.CompanyType = CompanyType.Alumni;

			//Act
			var actual = _target.LoadNewsletterDistributionList(1, DataValidator.GetHash("1")) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test save newsletter recipient access when company type is alumni.
		/// Expectation: Result should be same as expected.
		/// </summary>
		[TestMethod]
		public void SaveNewsletterRecipientAccessWhenAlumniCompanyTest()
		{
			//Arrange
			var request = new NewsletterRecipientViewModel
			{
				NewsletterId = 1,
				Hash = DataValidator.GetHash("1"),
				DistributionType = SharingTypes.Company,
				SubscribeFrom = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
				SubscriptionType = NewsletterSubscriptionType.Week
			};
			SessionManager.CompanyType = CompanyType.Alumni;

			//Act
			var actual = _target.SaveNewsletterRecipientAccess(request) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>   
		/// Scenario: Test SaveShareDossierAccess action when company type is alumni.
		/// Expectation: Result should be same as expected.
		/// </summary>
		[TestMethod]
		public void SaveShareDossierAccessWhenAlumniCompanyTest()
		{
			// Arrange
			var shareDossierAccessViewModel = new ShareDossierAccessViewModel
			{
				DossierId = 1326,
				Hash = DataValidator.GetHash("1326")
			};
			SessionManager.CompanyType = CompanyType.Alumni;

			//Act
			var actual = _target.SaveShareDossierAccess(shareDossierAccessViewModel) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test method save send newsletter when company type is alumni.
		/// Expectation: Result should be same as expected.
		/// </summary>
		[TestMethod]
		public void SaveSendNewsletterWhenAlumniCompanyTest()
		{
			//Arrange
			var newsletterRecipientViewModel = new NewsletterRecipientViewModel
			{
				NewsletterId = 2699,
				IsPreview = true,
				Hash = DataValidator.GetHash("2699"),
				ParentNewsletterId = 77895
			};
			SessionManager.CompanyType = CompanyType.Alumni;

			//Act
			var actual = _target.SaveSendNewsletter(newsletterRecipientViewModel) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: This test method is to verify the functionality of export file.
		/// Expectation: Expected Response status should be "Successful"
		/// </summary>
		[TestMethod]
		public void ExportTest()
		{
			//Arrange
			MockCitationService.Expect(x => x.Export(null)).Return(new CitationsExportResponse { Status = ResponseStatus.Success, FileData = new byte[55675] }).IgnoreArguments();
			
			//Act
			var actual = _target.Export("abh2345k-dj45-ju98-y88u-28df0ba06b8e");

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(Infrastructure.Results.ContentResult.GetContentType("application/pdf"), actual.ContentType);
			Assert.IsTrue(actual.FileContents.Length > 0);
		}

		/// <summary>
		/// Scenario: This test method is to verify the functionality of export file with null response.
		/// Expectation: Expected Response status should be "Successful"
		/// </summary>
		[TestMethod]
		public void ExportWithNullResponseTest()
		{
			//Arrange
			MockCitationService.Expect(x => x.Export(null)).IgnoreArguments();

			//Act
			var actual = _target.Export("abh2345k-dj45-ju98-y88u-28df0ba06b8e");

			//Assert
			Assert.IsNull(actual);
		}

		/// <summary>
		/// Scenario: When user wants to download file.
		/// Expectation: Result should match the expectations.
		/// </summary>
		[TestMethod]
		public void LoadDownloadFileHandlerTest()
		{
			//Assert
			MockCitationService.Expect(x => x.ValidateRequest(0, string.Empty)).Return(ResponseStatus.Success).IgnoreArguments();

			//Act
			var actual = _target.LoadDownloadFileHandler("abh2345k-dj45-ju98-y88u-28df0ba06b8e") as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.ViewName);
			var viewModel = actual.Model as CitationExtractionViewModel;
			Assert.IsNotNull(viewModel);
			Assert.IsTrue(viewModel.IsRequestValid);
		}

		/// <summary>
		/// Scenario: When user wants to download file but user doesn't have access .
		/// Expectation: Result should match the expectations.
		/// </summary>
		[TestMethod]
		public void LoadDownloadFileHandlerWhenNoAccessTest()
		{
			//Assert
			MockCitationService.Expect(x => x.ValidateRequest(0, string.Empty)).Return(ResponseStatus.NoAccess).IgnoreArguments();

			//Act
			var actual = _target.LoadDownloadFileHandler("abh2345k-dj45-ju98-y88u-28df0ba06b8e") as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.ViewName);
			var viewModel = actual.Model as CitationExtractionViewModel;
			Assert.IsNotNull(viewModel);
			Assert.IsFalse(viewModel.IsRequestValid);
		}

		/// <summary>
		/// Scenario: When user wants to upload file for citation process when user doesn't have access .
		/// Expectation: Result should match the expectations.
		/// </summary>
		[TestMethod]
		public void LoadDownloadFileHandlerWhenNoDocumentNotAvailableTest()
		{
			//Assert
			MockCitationService.Expect(x => x.ValidateRequest(0, string.Empty)).Return(ResponseStatus.DocumentNotFound).IgnoreArguments();

			//Act
			var actual = _target.LoadDownloadFileHandler("abh2345k-dj45-ju98-y88u-28df0ba06b8e") as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.ViewName);
			var viewModel = actual.Model as CitationExtractionViewModel;
			Assert.IsNotNull(viewModel);
			Assert.IsFalse(viewModel.IsRequestValid);
		}

		/// <summary>
		/// Scenario: When user wants to download file but user doesn't have access .
		/// Expectation: Result should match the expectations.
		/// </summary>
		[TestMethod]
		public void LoadDownloadFileHandlerForInvalidDataTest()
		{
			//Assert
			MockCitationService.Expect(x => x.ValidateRequest(0, string.Empty)).Return(ResponseStatus.Invalid).IgnoreArguments();

			//Act
			var actual = _target.LoadDownloadFileHandler("abh2345k-dj45-ju98-y88u-28df0ba06b8e") as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsNotNull(actual.ViewName);
			var viewModel = actual.Model as CitationExtractionViewModel;
			Assert.IsNotNull(viewModel);
			Assert.IsFalse(viewModel.IsRequestValid);
		}

		#endregion

		#region TestData

		/// <summary>
		/// Gets the dossier data private.
		/// </summary>
		/// <value>
		/// The dossier data private.
		/// </value>
		private static SharingInformation DossierDataPrivate
		{
			get
			{
				var sharingInformation = new SharingInformation
				{
					SharingType = 2501,
					UserId = 1
				};
				return sharingInformation;
			}
		}

		/// <summary>
		/// Gets the dossier data shared.
		/// </summary>
		/// <value>
		/// The dossier data shared.
		/// </value>
		private static SharingInformation DossierDataShared
		{
			get
			{
				var sharingInformation = new SharingInformation
				{
					SharingType = 2504,
					UserId = 1
				};
				return sharingInformation;
			}
		}

		/// <summary>
		/// Gets the dossier data shared user.
		/// </summary>
		/// <value>
		/// The dossier data shared user.
		/// </value>
		private static SharingInformation DossierDataSharedUser
		{
			get
			{
				var sharingInformation = new SharingInformation
				{
					SharingType = 2504,
					UserId = 11
				};
				return sharingInformation;
			}
		}

		/// <summary>
		/// Gets the tag dossier view model data for tag maximum length reached.
		/// </summary>
		/// <value>
		/// The tag dossier view model data for tag maximum length reached.
		/// </value>
		public static TagDossierViewModel TagDossierViewModelDataForTagMaxLengthReached
		{
			get
			{
				var tagViewModel = new TagDossierViewModel
				{
					DossierId = 1460,
					Hash = DataValidator.GetHash("1460"),
					DossierName = "dossier 1",
					AddTags = "Tag 1Tag 2Tag 3Tag 4Tag 5Tag 6Tag 7Tag 8Tag 9Tag 10Tag 11Tag 12Tag 13Tag 14Tag 15Tag 16Tag 17Tag 18Tag 19Tag 20Tag 21Tag 22Tag 23Tag 24Tag 25Tag 26Tag 27Tag 28Tag 29Tag 30Tag 31Tag 32Tag 33Tag 34Tag 35Tag 36Tag 37Tag 38Tag 39Tag 40",
					TagItemsViewModels = TagItemsViewModels
				};
				tagViewModel.SelectedTagsItem.AddRange(SelectedTagsItem);
				return tagViewModel;
			}
		}

		/// <summary>
		/// Gets the selected tags item.
		/// </summary>
		/// <value>
		/// The selected tags item.
		/// </value>
		public static ICollection<int> SelectedTagsItem
		{
			get
			{
				var tags = new List<int> { 1, 2, 3 };
				return tags;
			}
		}

		/// <summary>
		/// Gets the tag items view models.
		/// </summary>
		/// <value>
		/// The tag items view models.
		/// </value>
		public static IEnumerable<SelectionItemsViewModel> TagItemsViewModels
		{
			get
			{
				var tagItemsViewModels = new List<SelectionItemsViewModel>();
				var item = new SelectionItemsViewModel
				{
					Id = 1,
					IsSelected = true,
					Name = "Tag"
				};
				tagItemsViewModels.Add(item);
				return tagItemsViewModels;
			}
		}

		/// <summary>
		/// Gets the dossier option request.
		/// </summary>
		/// <value>
		/// The dossier option request.
		/// </value>
		private static DossierOptionViewModel DossierOptionRequest
		{
			get
			{
				var dossierOptionRequest = new DossierOptionViewModel();
				dossierOptionRequest.DossierIds.AddRange(new List<long> { 4677, 4552, 4650, 4651 });
				return dossierOptionRequest;
			}
		}

		/// <summary>
		/// Gets the dossier option response.
		/// </summary>
		/// <value>
		/// The dossier option response.
		/// </value>
		private static DossierOptionResponse DossierOptionResponse
		{
			get
			{
				var dossierOptionResponse = new DossierOptionResponse();
				dossierOptionResponse.DossierOptionResponseMetadata.AddRange(new List<DossierOptionResponseMetadata>
				{
					new DossierOptionResponseMetadata
					{
						DossierId = 4677,  ShowChangeOwner = false, ShowDelete = true, ShowPublicDossierLink = false, ShowAddToHomepage = true, ShowChangeFeatures = true, ShowPdf = false, ShowTagLink = true, ShowShare = true
					},
					new DossierOptionResponseMetadata
					{
						DossierId = 4552, ShowChangeOwner = false, ShowDelete = true, ShowPublicDossierLink = false, ShowAddToHomepage = true, ShowChangeFeatures = true, ShowPdf = false, ShowTagLink = true, ShowShare = true
					},
					new DossierOptionResponseMetadata
					{
						DossierId = 4650, ShowChangeOwner = false, ShowDelete = true, ShowPublicDossierLink = false, ShowAddToHomepage = true, ShowChangeFeatures = true, ShowPdf = true, ShowTagLink = true, ShowShare = true
					},
					new DossierOptionResponseMetadata
					{
						DossierId = 4651, ShowChangeOwner = false, ShowDelete = true, ShowPublicDossierLink = false, ShowAddToHomepage = true, ShowChangeFeatures = true, ShowPdf = true, ShowTagLink = true, ShowShare = true
					}
				});
				return dossierOptionResponse;
			}
		}

		/// <summary>
		/// Gets the existing dossiers document response.
		/// </summary>
		/// <value>
		/// The existing dossiers document response.
		/// </value>
		public static ExistingDossiersData ExistingDossiersDocumentResponse
		{
			get
			{
				var existingDossierData = new ExistingDossiersData();
				var recentDossiers = new List<ExistingDossiersResponse>
					{
						new ExistingDossiersResponse
							{
							   DossierId = 1,
							   Name = "Dossier Test"
							},
						new ExistingDossiersResponse
							{
								DossierId = 2,
							   Name = "Upload Dossier Test"
							},
					};
				existingDossierData.ExistingRecentDossiers = recentDossiers;

				var otherDossiers = new List<ExistingDossiersResponse>
					{
						new ExistingDossiersResponse
							{
							   DossierId = 3,
							   Name = "Dossier Test"
							},
						new ExistingDossiersResponse
							{
								DossierId = 4,
							   Name = "Upload Dossier Test"
							},
					};
				existingDossierData.ExistingOtherDossiers = otherDossiers;
				return existingDossierData;
			}
		}

		/// <summary>
		/// Gets the existing dossiers document response when adding notes only.
		/// </summary>
		/// <value>
		/// The existing dossiers document response when adding notes only.
		/// </value>
		public static ExistingDossiersData ExistingDossiersDocumentResponseForAddingNotesOnly
		{
			get
			{
				var existingDossierData = new ExistingDossiersData();
				var recentDossiers = new List<ExistingDossiersResponse>
					{
						new ExistingDossiersResponse
							{
							   DossierId = 12356,
							   Name = "Basic Dossier - 1"
							},
						new ExistingDossiersResponse
							{
								DossierId = 12356,
							   Name = "Collection Dossier - 1 "
							},
					};
				existingDossierData.ExistingRecentDossiers = recentDossiers;

				var otherDossiers = new List<ExistingDossiersResponse>
					{
						new ExistingDossiersResponse
							{
							   DossierId = 12356,
							   Name = "Basic Dossier - 2"
							},
						new ExistingDossiersResponse
							{
								DossierId = 12356,
							   Name = "Collection Dossier - 2"
							},
					};
				existingDossierData.ExistingOtherDossiers = otherDossiers;
				return existingDossierData;
			}
		}

		/// <summary>
		/// Gets the dossier documents with only notes.
		/// </summary>
		/// <value>
		/// The dossier documents with only notes.
		/// </value>
		private static List<DossierDocument> DossierDocumentsWithOnlyNotes
		{
			get
			{
				var dossierNotes = new List<DossierDocument>
				{
					new DossierDocument
					{
						DocumentType = DossierDocumentType.Note,
						DossierNoteId = 1001
					},
					new DossierDocument
					{
						DocumentType = DossierDocumentType.Note,
						DossierNoteId = 1002
					},
					new DossierDocument
					{
						DocumentType = DossierDocumentType.Note,
						DossierNoteId = 1003
					},
					new DossierDocument
					{
						DocumentType = DossierDocumentType.Note,
						DossierNoteId = 1004
					},
					new DossierDocument
					{
						DocumentType = DossierDocumentType.Note,
						DossierNoteId = 1005
					},
				};
				return dossierNotes;
			}
		}

		/// <summary>
		/// Gets the dossier names list.
		/// </summary>
		/// <value>
		/// The dossier names list.
		/// </value>
		private static ICollection<string> DossierNamesList => new List<string> { "DTEST", "DTEST; Editie 29-05-2020" };

		/// <summary>
		/// Gets the save document in dossier view model.
		/// </summary>
		/// <value>
		/// The save document in dossier view model.
		/// </value>
		private static SaveDocumentInDossierViewModel SaveDocumentInDossierViewModel
		{
			get
			{
				var saveDocumentInDossierViewModel = new SaveDocumentInDossierViewModel
				{
					DocumentId = "01515444",
					CompanyId = TestUserData.CompanyId,
					CurrentlyOpenedDossierId = 11,
					DossierId = 2504,
					DossierDocuments = DossierDocuments,
					DossierType = DossierType.Collection
				};
				return saveDocumentInDossierViewModel;
			}
		}

		/// <summary>
		/// Gets the dossier documents.
		/// </summary>
		/// <value>
		/// The dossier documents.
		/// </value>
		private static List<DossierDocument> DossierDocuments
		{
			get
			{
				var userSharingDataListData = new List<DossierDocument>
				{
					new DossierDocument
					{
						DocumentType = DossierDocumentType.Source,
						DocumentId = "12355",
						DossierNoteId = 29746
					},
					new DossierDocument
					{
						DocumentType = DossierDocumentType.Note,
						DocumentId = "12355",
						DossierNoteId = 29746
					}
				};
				return userSharingDataListData;
			}
		}

		/// <summary>
		/// Gets the success response.
		/// </summary>
		/// <value>
		/// The success response.
		/// </value>
		private static AddDocumentInDossierResponse SuccessResponse
		{
			get
			{
				return new AddDocumentInDossierResponse
				{
					DossierId = 1,
					Status = ResponseStatus.Success
				};
			}
		}

		/// <summary>
		/// Gets the no access response.
		/// </summary>
		/// <value>
		/// The no access response.
		/// </value>
		private static AddDocumentInDossierResponse NoAccessResponse
		{
			get
			{
				return new AddDocumentInDossierResponse
				{
					DossierId = 1,
					Status = ResponseStatus.NoAccess
				};
			}
		}

		/// <summary>
		/// Gets the invalid response.
		/// </summary>
		/// <value>
		/// The invalid response.
		/// </value>
		private static AddDocumentInDossierResponse InvalidResponse
		{
			get
			{
				return new AddDocumentInDossierResponse
				{
					DossierId = 1,
					Status = ResponseStatus.Invalid
				};
			}
		}

		/// <summary>
		/// Gets the maximum documents reached response.
		/// </summary>
		/// <value>
		/// The maximum documents reached response.
		/// </value>
		private static AddDocumentInDossierResponse MaxDocumentsReachedResponse
		{
			get
			{
				return new AddDocumentInDossierResponse
				{
					DossierId = 1,
					Status = ResponseStatus.MaxDocumentsReached
				};
			}
		}

		/// <summary>
		/// Gets the maximum dossiers reached response.
		/// </summary>
		/// <value>
		/// The maximum dossiers reached response.
		/// </value>
		private static AddDocumentInDossierResponse MaxDossiersReachedResponse
		{
			get
			{
				return new AddDocumentInDossierResponse
				{
					DossierId = 1,
					Status = ResponseStatus.MaxDossiersReached
				};
			}
		}

		/// <summary>
		/// Gets the duplicate document not allowed response.
		/// </summary>
		/// <value>
		/// The duplicate document not allowed response.
		/// </value>
		private static AddDocumentInDossierResponse DuplicateDocumentNotAllowedResponse
		{
			get
			{
				return new AddDocumentInDossierResponse
				{
					DossierId = 1,
					Status = ResponseStatus.DuplicateDocumentNotAllowed
				};
			}
		}

		/// <summary>
		/// Gets the duplicate document allowed response.
		/// </summary>
		/// <value>
		/// The duplicate document allowed response.
		/// </value>
		private static AddDocumentInDossierResponse DuplicateDocumentAllowedResponse
		{
			get
			{
				return new AddDocumentInDossierResponse
				{
					DossierId = 1,
					Status = ResponseStatus.DuplicateDocumentAllowed
				};
			}
		}

		/// <summary>
		/// Gets the document exist but note attached response.
		/// </summary>
		/// <value>
		/// The document exist but note attached response.
		/// </value>
		private static AddDocumentInDossierResponse DocumentExistButNoteAttachedResponse
		{
			get
			{
				return new AddDocumentInDossierResponse
				{
					DossierId = 1,
					Status = ResponseStatus.DocumentExistButNoteAttached
				};
			}
		}

		/// <summary>
		/// Gets the book PDF document file.
		/// </summary>
		/// <returns>
		/// Returns HTTP posted file base
		/// </returns>
		private static HttpPostedFileBase GetBookPdfDocumentFile()
		{
			var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
			file1Mock.Stub(x => x.FileName).Return("Kluwer-Book.pdf");
			file1Mock.Stub(x => x.ContentType).Return(ContentType.Pdf);
			file1Mock.Stub(x => x.ContentLength).Return(400);
			using (var st = new MemoryStream(TestData.ReadDocument("LI.Web.Test.TestResources.LibraryBook.Kluwer-Book.pdf")))
			{
				file1Mock.Stub(x => x.InputStream).Return(st);
			}
			return file1Mock;
		}

		/// <summary>
		/// Gets the dummy file.
		/// </summary>
		/// <returns>
		/// Returns HTTP posted file base
		/// </returns>
		private static HttpPostedFileBase GetDummyFile()
		{
			var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
			file1Mock.Stub(x => x.FileName).Return("Kluwer-Book.pdf");
			file1Mock.Stub(x => x.ContentType).Return(ContentType.Pdf);
			file1Mock.Stub(x => x.ContentLength).Return(6 * 1024 * 1024);
			file1Mock.Stub(x => x.InputStream.Length).Return(6 * 1024 * 1024);
			return file1Mock;
		}

		/// <summary>
		/// Gets the dummy text file.
		/// </summary>
		/// <returns></returns>
		private static HttpPostedFileBase GetDummyTxtFile()
		{
			var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
			file1Mock.Stub(x => x.FileName).Return("Kluwer-Book.txt");
			file1Mock.Stub(x => x.ContentType).Return(ContentType.Text);
			file1Mock.Stub(x => x.ContentLength).Return(1);
			file1Mock.Stub(x => x.InputStream.Length).Return(1);
			return file1Mock;
		}

		/// <summary>
		/// Gets the empty file.
		/// </summary>
		/// <returns>
		/// Returns HTTP posted file base
		/// </returns>
		private static HttpPostedFileBase GetEmptyFile()
		{
			var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
			file1Mock.Stub(x => x.FileName).Return("Kluwer-Book.pdf");
			file1Mock.Stub(x => x.ContentType).Return(ContentType.Pdf);
			file1Mock.Stub(x => x.ContentLength).Return(0);
			file1Mock.Stub(x => x.InputStream.Length).Return(1);
			return file1Mock;
		}

		#endregion
	}
}