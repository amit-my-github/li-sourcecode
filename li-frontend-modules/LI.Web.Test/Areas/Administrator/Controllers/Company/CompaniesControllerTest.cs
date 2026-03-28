using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Publisher;
using LI.Web.Areas.Administrator.Controllers.Company;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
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
using System.Web;
using System.Web.Mvc;
using CompanyDetails = LI.Model.BusinessModel.Company.CompanyDetail;

namespace LI.Web.Test.Areas.Administrator.Controllers.Company
{
	/// <summary>
	/// Companies controller test class
	/// </summary>
	[TestClass]
	public class CompaniesControllerTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The target controller
		/// </summary>
		private CompaniesController _target;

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
			_target = new CompaniesController
			{
				CompanyManagementService = MockCompanyManagementServiceProxy,
				PublisherService = MockPublishersServiceProxy,
				LanguageService = MockLanguageServiceProxy,
				CompanySettingManagementService = MockCompanySettingServiceProxy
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

		#region Method

		/// <summary>
		/// Scenario: Test Index action.
		/// Expectation: Result should not be null.
		/// </summary>
		[TestMethod]
		public void IndexTest()
		{
			//Arrange
			MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyStatisticsDataCounts()).Return(CompanyStatisticsDataCounts).IgnoreArguments();

			//Act
			var actual = _target.Index() as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var model = actual.Model as CompanyStatisticsCountsViewModel;
			Assert.IsNotNull(model, "Model should not be null");
			Assert.AreEqual(CompanyStatisticsDataCounts.BlockedUsers, model.BlockedUsers);
			Assert.AreEqual(CompanyStatisticsDataCounts.DeactivatedUsers, model.DeactivatedUsers);
			Assert.AreEqual(CompanyStatisticsDataCounts.ExpiredCustomers, model.ExpiredCustomers);
			Assert.AreEqual(CompanyStatisticsDataCounts.GovernmentCustomers, model.GovernmentCustomers);
			Assert.AreEqual(CompanyStatisticsDataCounts.GovernmentUsers, model.GovernmentUsers);
			Assert.AreEqual(CompanyStatisticsDataCounts.LastUsedUsers, model.LastUsedUsers);
			Assert.AreEqual(CompanyStatisticsDataCounts.LoggedInUsers, model.LoggedInUsers);
			Assert.AreEqual(CompanyStatisticsDataCounts.NotYetActiveCustomers, model.NotYetActiveCustomers);
			Assert.AreEqual(CompanyStatisticsDataCounts.NotYetActiveUsers, model.NotYetActiveUsers);
			Assert.AreEqual(CompanyStatisticsDataCounts.PilotCustomers, model.PilotCustomers);
			Assert.AreEqual(CompanyStatisticsDataCounts.PilotUsers, model.PilotUsers);
			Assert.AreEqual(CompanyStatisticsDataCounts.PublishersCustomers, model.PublishersCustomers);
		}

		/// <summary>
		/// Scenario: Test GetCompanyList action with search text
		/// Expectation: Result should return success and company list response model data 
		/// </summary>
		[TestMethod]
		public void GetCompanyListTest()
		{
			// Arrange
			var companyListRequest = new CompanyListRequest
			{
				SearchText = "legal",
				SortOrder = CompanyListSortOrder.CompanyName,
				StartOffset = 0
			};
			var expectedCompanyList = (List<CompanyData>)CompanyListResponse.CompanyList;
			MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyList(null)).Return(CompanyListResponse).IgnoreArguments();

			//Act
			var actual = _target.GetCompanyList(companyListRequest) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual(true, actual.GetObject<bool>("success"));
			Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
			Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
			var actualCompanyListResponse = actual.GetObject<CompanyListResponse>("response");
			Assert.AreEqual(CompanyListResponse.TotalResult, actualCompanyListResponse.TotalResult);
			Assert.AreEqual(CompanyListResponse.CompanyList.Count, actualCompanyListResponse.CompanyList.Count);
			var actualCompanyList = (List<CompanyData>)actualCompanyListResponse.CompanyList;
			Assert.AreEqual(expectedCompanyList[0].CompanyName, actualCompanyList[0].CompanyName);
			Assert.AreEqual(expectedCompanyList[0].Status, actualCompanyList[0].Status);
		}

		/// <summary>
		/// Scenario: Test GetRecentlyViewedCompanies action (while page load)
		/// Expectation: Result should return success and company list response model data 
		/// </summary>
		[TestMethod]
		public void GetRecentlyViewedCompaniesTest()
		{
			//Arrange
			MockCompanyManagementServiceProxy.Expect(x => x.GetRecentlyViewedCompanies(0)).Return(CompanyData).IgnoreArguments();

			//Act
			var actual = _target.GetRecentlyViewedCompanies() as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual(true, actual.GetObject<bool>("success"));
			Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
			Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
			var actualCompanyDataResponse = actual.GetObject<List<CompanyData>>("response");
			Assert.AreEqual(CompanyData.Count, actualCompanyDataResponse.Count);
			Assert.AreEqual(CompanyData[0].CompanyName, actualCompanyDataResponse[0].CompanyName);
			Assert.AreEqual(CompanyData[0].Status, actualCompanyDataResponse[0].Status);
		}

		/// <summary>
		/// Scenario: Test Create action.
		/// Expectation: Result should not be null.
		/// </summary>
		[TestMethod]
		public void CreateTest()
		{
			//Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.GetCustomerSegments()).Return(GetCustomerSegments).IgnoreArguments();
			MockLanguageServiceProxy.Expect(x => x.GetAllLanguages()).Return(CompanyLanguageAccesses).IgnoreArguments();

			//Act
			var actual = _target.Create() as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.IsPublisher, viewModel.IsPublisher, "IsPublisher is not equal");
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.PublisherId, viewModel.PublisherId, "Invalid PublisherId");
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.SendUserMailsAfterDays, viewModel.SendUserMailsAfterDays, "Invalid SendUserMailsAfterDays");
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CustomerSegmentItems.Count, viewModel.CustomerSegmentItems.Count, "CustomerSegmentsGroup count is not equal");
			CollectionAssert.AreEqual(ExpectedCreateCompanyDetailViewModel.CustomerSegmentItems.Select(x => x.Group.Name).ToList(), viewModel.CustomerSegmentItems.Select(x => x.Group.Name).ToList(), "Customer segments group(s) name not match.");
			CollectionAssert.AreEqual(ExpectedCreateCompanyDetailViewModel.CustomerSegmentItems.Select(x => x.Value).ToList(), viewModel.CustomerSegmentItems.Select(x => x.Value).ToList(), "Customer segments Id not match.");
			CollectionAssert.AreEqual(ExpectedCreateCompanyDetailViewModel.CustomerSegmentItems.Select(x => x.Text).ToList(), viewModel.CustomerSegmentItems.Select(x => x.Text).ToList(), "Customer segment(s) not match.");
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CompanyOptions.NotifyInternalNews, viewModel.CompanyOptions.NotifyInternalNews, "NotifyInternalNews is not equal");
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CompanyOptions.IsUseKluwerEip, viewModel.CompanyOptions.IsUseKluwerEip, "IsUseKluwerEip is not equal");
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CompanyOptions.IsAllowReportingToPublisher, viewModel.CompanyOptions.IsAllowReportingToPublisher, "IsAllowReportingToPublisher is not equal");
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CompanyLanguageAccesses.Count, viewModel.CompanyLanguageAccesses.Count);
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CompanyLanguageAccesses[0].Name, viewModel.CompanyLanguageAccesses[0].Name);
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CompanyLanguageAccesses[0].IsDefault, viewModel.CompanyLanguageAccesses[0].IsDefault);
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CompanyLanguageAccesses[0].IsAccess, viewModel.CompanyLanguageAccesses[0].IsAccess);
		}

		/// <summary>
		/// Scenario: Test Edit action.
		/// Expectation: Result should not be null and selected company page will open with edit option
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[TestMethod]
		public void EditTest()
		{
			//Arrange
			const int companyId = 1;
			MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyData(companyId, 1)).Return(CompanyDetail).IgnoreArguments();
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.GetCustomerSegments()).Return(GetCustomerSegments).IgnoreArguments();
			MockLanguageServiceProxy.Expect(x => x.GetAllLanguages()).Return(CompanyLanguageAccesses).IgnoreArguments();

			// Act
			var actual = _target.Edit(companyId, Convert.ToString(MessageType.Success, CultureInfo.InvariantCulture)) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(ExpectedEditCompanyDetailViewModel.IsPublisher, viewModel.IsPublisher, "IsPublisher is not equal");
			Assert.AreEqual(ExpectedEditCompanyDetailViewModel.PublisherId, viewModel.PublisherId, "Invalid PublisherId");
			Assert.AreEqual(ExpectedEditCompanyDetailViewModel.SendUserMailsAfterDays, viewModel.SendUserMailsAfterDays, "Invalid SendUserMailsAfterDays");
			Assert.AreEqual(ExpectedEditCompanyDetailViewModel.CompanyOptions.NotifyInternalNews, viewModel.CompanyOptions.NotifyInternalNews, "NotifyInternalNews is not equal");
			Assert.AreEqual(ExpectedEditCompanyDetailViewModel.CompanyOptions.IsUseKluwerEip, viewModel.CompanyOptions.IsUseKluwerEip, "IsUseKluwerEip is not equal");
			CollectionAssert.AreEqual(ExpectedCreateCompanyDetailViewModel.CustomerSegmentItems.Select(x => x.Group.Name).ToList(), viewModel.CustomerSegmentItems.Select(x => x.Group.Name).ToList(), "Customer segments group(s) name not match");
			CollectionAssert.AreEqual(ExpectedCreateCompanyDetailViewModel.CustomerSegmentItems.Select(x => x.Text).ToList(), viewModel.CustomerSegmentItems.Select(x => x.Text).ToList(), "Customer segments name is not match");
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CompanyLanguageAccesses.Count, viewModel.CompanyLanguageAccesses.Count);
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CompanyLanguageAccesses[0].Name, viewModel.CompanyLanguageAccesses[0].Name);
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CompanyLanguageAccesses[0].IsDefault, viewModel.CompanyLanguageAccesses[0].IsDefault);
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CompanyLanguageAccesses[0].IsAccess, viewModel.CompanyLanguageAccesses[0].IsAccess);
		}

		/// <summary>
		/// Scenario: Test Edit action with null company data.
		/// Expectation: Result should not be null and selected company page will open with edit option
		/// </summary>
		[TestMethod]
		public void EditNullCompanyDataTest()
		{
			//Arrange
			const int companyId = 1;
			MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyData(companyId, 1)).Return(null).IgnoreArguments();

			// Act
			var actual = _target.Edit(companyId, Convert.ToString(MessageType.Success, CultureInfo.InvariantCulture)) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test Edit action with companyid equal to zero.
		/// Expectation: Result should not be null and selected company page will open with edit option
		/// </summary>
		[TestMethod]
		public void EditZeroCompanyIdTest()
		{
			//Arrange
			const int companyId = 0;

			// Act
			var actual = _target.Edit(companyId, Convert.ToString(MessageType.Success, CultureInfo.InvariantCulture)) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test delete company logo action 
		/// Expectation: Result should not be null.
		/// </summary>
		[TestMethod]
		public void DeleteCompanyLogoTest()
		{
			// Arrange
			const int companyId = 1;
			MockCompanyManagementServiceProxy.Expect(x => x.DeleteCompanyLogo(companyId, 1)).Return(ResponseStatus.Success).IgnoreArguments();

			//Act
			var actual = _target.DeleteCompanyLogo(companyId, 1) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Data, "Data should not be null");
			Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
		}

		/// <summary>
		/// Scenario: Test delete companylogo action 
		/// Expectation: Test method should return bad request status code.
		/// </summary>
		[TestMethod]
		public void DeleteCompanyLogoBadRequestTest()
		{
			// Arrange
			const int companyId = -1;
			MockCompanyManagementServiceProxy.Expect(x => x.DeleteCompanyLogo(companyId, 1)).Return(ResponseStatus.Failure).IgnoreArguments();

			//Act
			var actual = _target.DeleteCompanyLogo(companyId, 1) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
		}

		/// <summary>
		/// Scenario: Test to update company action
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void UpdateTest()
		{
			//Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponse).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyDataSiteIds(1)).Return(new List<int>(new[] { 1, 2 }));

			// Act
			var actual = _target.Edit(1, EditCompanyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.IsPublisher, viewModel.IsPublisher, "IsPublisher is not equal");
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.PublisherId, viewModel.PublisherId, "Invalid PublisherId");
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.SendUserMailsAfterDays, viewModel.SendUserMailsAfterDays, "Invalid SendUserMailsAfterDays");
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CompanyOptions.NotifyInternalNews, viewModel.CompanyOptions.NotifyInternalNews, "NotifyInternalNews is not equal");
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CompanyOptions.IsUseKluwerEip, viewModel.CompanyOptions.IsUseKluwerEip, "IsUseKluwerEip is not equal");
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CompanyLanguageAccesses.Count, viewModel.CompanyLanguageAccesses.Count);
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CompanyLanguageAccesses[0].Name, viewModel.CompanyLanguageAccesses[0].Name);
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CompanyLanguageAccesses[0].IsDefault, viewModel.CompanyLanguageAccesses[0].IsDefault);
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CompanyLanguageAccesses[0].IsAccess, viewModel.CompanyLanguageAccesses[0].IsAccess);
		}

		/// <summary>
		/// Scenario: Test to edit company action with no access
		/// Expectation: Method should return no access.
		/// </summary>
		[TestMethod]
		public void EditNoAccessTest()
		{
			//Arrange
			var companyDetailViewModel = new CompanyDetailViewModel
			{
				Id = 1,
				Name = "Test",
				PrimaryContact = new CompanyPrimaryContactDetailViewModel
				{
					Name = "test",
					Address = "New",
					City = "Ahmedabad",
					EmailAddress = "test@tes.com",
					FunctionArea = "test",
					PhoneNo = "111111",
					Postcode = "380021"
				},
				LoggedInUserId = 1,
				MaxUsers = 10,
				ContractStartDate = "06-10-2015",
				ContractEndDate = "03-01-2016",
				PublisherId = 0
			};
			companyDetailViewModel.SubSiteAccessViewModel.AddRange(new List<SubSiteAccessViewModel> { new SubSiteAccessViewModel
			{
				IsAccess = true,
				SubSiteId = 1,
				ThemeColor = "#fffff",
				SubSiteName = "test"
			} });
			companyDetailViewModel.CompanyLanguageAccesses.AddRange(CompanyLanguageAccesses);
			 MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			_target.ModelState.AddModelError("Max users", @"Max users should not be null");

			// Act
			var actual = _target.Edit(78, companyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual);
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
		}

		/// <summary>
		/// Scenario: Test to update company action
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void EditForEmptyCompanyTypeTest()
		{
			//Arrange
			var companyDetailViewModel = new CompanyDetailViewModel
			{
				Id = 1,
				Name = "test",
				PrimaryContact = new CompanyPrimaryContactDetailViewModel
				{
					Name = "test",
					Address = "New",
					City = "Ahmedabad",
					EmailAddress = "test@tes.com",
					FunctionArea = "test",
					PhoneNo = "111111",
					Postcode = "380021"
				},
				LoggedInUserId = 1,
				MaxUsers = 10,
				ContractStartDate = "06-10-2015",
				ContractEndDate = "03-01-2016",
				PublisherId = 0,
				BillingEmailAddress = "user1@abc.comx",
				SendUserMailsAfterDays = 10,
				PilotType = PilotType.Internal
			};
			companyDetailViewModel.SubSiteAccessViewModel.AddRange(new List<SubSiteAccessViewModel> { new SubSiteAccessViewModel
			{
				IsAccess = true,
				SubSiteId = 1,
				ThemeColor = "#fffff",
				SubSiteName = "test"
			} });
			companyDetailViewModel.CompanyLanguageAccesses.AddRange(CompanyLanguageAccesses);
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponse).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyDataSiteIds(1)).Return(new List<int>(new[] { 1, 2 }));

			// Act
			var actual = _target.Edit(1, companyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.IsPublisher, viewModel.IsPublisher, "IsPublisher is not equal");
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.PublisherId, viewModel.PublisherId, "Invalid PublisherId");
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.SendUserMailsAfterDays, viewModel.SendUserMailsAfterDays, "Invalid SendUserMailsAfterDays");
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CompanyLanguageAccesses.Count, viewModel.CompanyLanguageAccesses.Count);
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CompanyLanguageAccesses[0].Name, viewModel.CompanyLanguageAccesses[0].Name);
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CompanyLanguageAccesses[0].IsDefault, viewModel.CompanyLanguageAccesses[0].IsDefault);
			Assert.AreEqual(ExpectedCreateCompanyDetailViewModel.CompanyLanguageAccesses[0].IsAccess, viewModel.CompanyLanguageAccesses[0].IsAccess);
		}

		/// <summary>
		/// Scenario: Test to update company action
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void AddTest()
		{
			//Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Add(CompanyDetail)).Return(CompanyEditResponse).IgnoreArguments();

			// Act
			var actual = _target.Edit(null, AddCompanyDetailViewModel) as RedirectToRouteResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsNotNull(actual.Permanent);
			Assert.AreEqual("Edit", actual.RouteValues["Action"]);
		}

		/// <summary>
		/// Scenario: Test edit company action 
		/// Expectation: Result should be model not valid error.
		/// </summary>
		[TestMethod]
		public void EditInvalidModelTest()
		{
			// Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponse).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyDataSiteIds(1)).Return(new List<int>(new[] { 1, 2 }));

			// Act
			var actual = _target.Edit(1, EditCompanyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
		}

		/// <summary>
		/// Scenario: Test is verifying invalid billing email address.
		/// Expectation: Result should be model not valid error.
		/// </summary>
		[TestMethod]
		public void EditInvalidBillingMailTest()
		{
			// Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponse).IgnoreArguments();
			var editCompanyModel = EditCompanyDetailViewModel;
			editCompanyModel.BillingEmailAddress = editCompanyModel.BillingEmailAddress + "user2@abc.coxm.";

			// Act
			var actual = _target.Edit(1, editCompanyModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(TextResources.InvalidBillingEmail, viewModel.FrontEndActionMessageViewModel.Message);
		}

		/// <summary>
		/// Scenario: Test to update company action with invalid contract start date.
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void UpdateInvalidContractStartDateTest()
		{
			//Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponse).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.GetCustomerSegments()).Return(GetCustomerSegments).IgnoreArguments();

			// Act
			var actual = _target.Edit(1, InvalidCompanyContractStartDateCompanyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.IsTrue(viewModel.CustomerSegmentItems.HasItem());
			Assert.AreEqual(2, viewModel.CustomerSegmentItems.Count);
		}

		/// <summary>
		/// Scenario:  Test Edit action with invalid self service email suffix for company details.
		/// Expectation: Method should return error message.
		/// </summary>
		[TestMethod]
		public void EditInvalidSelfServiceEmailSuffixesTest()
		{
			//Arrange
			var invalidSelfServiceEmailSuffixCompanyDetailViewModel = EditCompanyDetailViewModel;
			invalidSelfServiceEmailSuffixCompanyDetailViewModel.SelfServiceEmailSuffixes = "test.com,new.cotesttesttesttesttesttest123test456testtest668testtesttesttesttesttesttesttesttesttesttesttesttesttesttest123test456testtest668testtesttesttesttesttesttest123test456testtest668testtesttesttesttesttesttest123test456testtest668testtesttesttesttest";
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();

			// Act
			var actual = _target.Edit(1, invalidSelfServiceEmailSuffixCompanyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(TextResources.AdminCompanyDetailInvalidSelfServiceEmailSuffixMessage, viewModel.FrontEndActionMessageViewModel.Message);
		}

		/// <summary>
		/// Scenario: Test to update company action with invalid contract end date.
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void UpdateInvalidContractEndDateTest()
		{
			//Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponse).IgnoreArguments();

			// Act
			var actual = _target.Edit(1, InvalidCompanyContractEndDateCompanyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
		}

		/// <summary>
		/// Scenario: Test to update company action with empty file name.
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void UpdateEmptyFileNameTest()
		{
			//Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponse).IgnoreArguments();

			// Act
			var actual = _target.Edit(1, EmptyFileNameCompanyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
		}

		/// <summary>
		/// Scenario: Test to update company action when publisher already exists.
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void UpdatePublisherAlreadyExistsTest()
		{
			//Arrange
			var companyDetailViewModel = new CompanyDetailViewModel
			{
				Id = 1,
				ContractStartDate = "06-10-2015",
				ContractEndDate = "03-01-2016",
				Name = "Test"
			};
			companyDetailViewModel.CompanyLanguageAccesses.AddRange(CompanyLanguageAccesses);
			companyDetailViewModel.SubSiteAccessViewModel.AddRange(new List<SubSiteAccessViewModel> { new SubSiteAccessViewModel
			{
				IsAccess = true,
				SubSiteId = 1,
				ThemeColor = "#fffff",
				SubSiteName = "test"
			} });
			var response = new CompanyEditResponse
			{
				CompanyId = 1,
				Status = ResponseStatus.PublisherAlreadyExist
			};
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(response).IgnoreArguments();

			// Act
			var actual = _target.Edit(1, companyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
		}

		/// <summary>
		/// Scenario: Test to update company action with empty file name.
		/// Expectation: Method should return success
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
		[TestMethod]
		public void UpdateSapIdRequiredTest()
		{
			//Arrange
			var companyDetailViewModel = new CompanyDetailViewModel
			{
				Id = 1,
				ContractStartDate = "06-10-2015",
				ContractEndDate = "03-01-2016",
				Name = "Test"
			};
			companyDetailViewModel.CompanyLanguageAccesses.AddRange(CompanyLanguageAccesses);
			companyDetailViewModel.SubSiteAccessViewModel.AddRange(new List<SubSiteAccessViewModel> { new SubSiteAccessViewModel
			{
				IsAccess = true,
				SubSiteId = 1,
				ThemeColor = "#fffff",
				SubSiteName = "test"
			} });
			var response = new CompanyEditResponse
			{
				CompanyId = 1,
				Status = ResponseStatus.SapIdRequired
			};
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(response).IgnoreArguments();

			// Act
			var actual = _target.Edit(1, companyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
		}

		/// <summary>
		/// Scenario: Test to update company action with site access false.
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void UpdateSubSiteAccessFalseTest()
		{
			//Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponse).IgnoreArguments();

			// Act
			var actual = _target.Edit(1, SubsiteAccessFalseCompanyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
		}
		/// <summary>
		/// Scenario: Test RemoveCompanies action with list of company details view model.
		/// Expectation: Result should return partial view along with company action viewmodel.
		/// </summary>
		[TestMethod]
		public void RemoveCompaniesTest()
		{
			//Act
			var actual = _target.RemoveCompanies(CompanyDetailsViewModel) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var actualCompanyActionViewModel = actual.Model as CompanyActionViewModel;
			Assert.IsNotNull(actualCompanyActionViewModel, "Result should not be null");
			Assert.AreEqual(CompanyActionViewModel.CompanyIds[0], actualCompanyActionViewModel.CompanyIds[0]);
			Assert.AreEqual(CompanyActionViewModel.DisplayText, actualCompanyActionViewModel.DisplayText);
		}

		/// <summary>
		/// Scenario: Test RemoveSelectedCompanies action with company ids.
		/// Expectation: Result should return success.
		/// </summary>
		[TestMethod]
		public void RemoveSelectedCompaniesTest()
		{
			//Act
			var companyIds = new List<int>(new[] { 1, 2 });
			var removeCompanyRequest = new RemoveCompanyRequest
			{
				CompanyIds = companyIds,
				LoggedInUserId = 1
			};
			MockCompanyManagementServiceProxy.Expect(x => x.DeleteCompanies(removeCompanyRequest)).Return(ResponseStatus.Success).IgnoreArguments();

			//Act
			var actual = _target.RemoveSelectedCompanies(companyIds);

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual(true, actual.GetObject<bool>("success"));
			Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
			Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
		}

		/// <summary>
		/// Scenario: Test RemoveSelectedCompanies action with company ids.
		/// Expectation: Result should return fail.
		/// </summary>
		[TestMethod]
		public void RemoveSelectedCompaniesFailTest()
		{
			//Act
			var companyIds = new List<int>(new[] { 1, 2 });
			var removeCompanyRequest = new RemoveCompanyRequest
			{
				CompanyIds = companyIds,
				LoggedInUserId = 1
			};
			MockCompanyManagementServiceProxy.Expect(x => x.DeleteCompanies(removeCompanyRequest)).Return(ResponseStatus.Failure).IgnoreArguments();

			//Act
			var actual = _target.RemoveSelectedCompanies(companyIds);

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual(false, actual.GetObject<bool>("success"));
			Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
			Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
		}

		/// <summary>
		/// Scenario: Test to update company action with invalid date.
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void InvalidDateTest()
		{
			//Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponseInvalidDate).IgnoreArguments();

			// Act
			var actual = _target.Edit(1, EditCompanyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(ExpectedEditCompanyDetailViewModel.Id, viewModel.Id, "Id is not equal");
		}

		/// <summary>
		/// Scenario: Test to update company action with site selection false.
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void CheckAtleastOneSiteSelectionTest()
		{
			//Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponseSelectAtleastOneSubSite).IgnoreArguments();

			// Act
			var actual = _target.Edit(1, EditCompanyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(ExpectedEditCompanyDetailViewModel.Id, viewModel.Id, "Id is not equal");
		}

		/// <summary>
		/// Scenario: Test to update company action with helpdesk email required status.
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void HelpdeskEmailRequiredTest()
		{
			//Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponseHelpdeskEmailRequired).IgnoreArguments();

			// Act
			var actual = _target.Edit(1, EditCompanyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(ExpectedEditCompanyDetailViewModel.Id, viewModel.Id, "Id is not equal");
		}

		/// <summary>
		/// Scenario: Test to update company action with helpdesk feedback status.
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void HelpdeskFeedbackTextRequiredTest()
		{
			//Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponseHelpdeskFeedbackTextRequired).IgnoreArguments();

			// Act
			var actual = _target.Edit(1, EditCompanyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(ExpectedEditCompanyDetailViewModel.Id, viewModel.Id, "Id is not equal");
		}

		/// <summary>
		/// Scenario: Test to update company action with invalid ip address status.
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void InvalidIpAddressTest()
		{
			//Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponseInvalidIpAddress).IgnoreArguments();

			// Act
			var actual = _target.Edit(1, EditCompanyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(ExpectedEditCompanyDetailViewModel.Id, viewModel.Id, "Id is not equal");
		}

		/// <summary>
		/// Scenario: Test to update company action with self service email suffix required status.
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void SelfServiceEmailSuffixRequiredTest()
		{
			//Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponseSelfServiceEmailSuffixRequired).IgnoreArguments();

			// Act
			var actual = _target.Edit(1, EditCompanyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(ExpectedEditCompanyDetailViewModel.Id, viewModel.Id, "Id is not equal");
		}

		/// <summary>
		/// Scenario: Test to update company action with invalid domain address status.
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void InvalidDomainAddressTest()
		{
			//Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponseInvalidDomainAddress).IgnoreArguments();

			// Act
			var actual = _target.Edit(1, EditCompanyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(ExpectedEditCompanyDetailViewModel.Id, viewModel.Id, "Id is not equal");
		}

		/// <summary>
		/// Scenario: Test to update company action with user mailing required status.
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void SendUserMailingRequiredTest()
		{
			//Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponseSendUserMailingRequired).IgnoreArguments();

			// Act
			var actual = _target.Edit(1, EditCompanyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(ExpectedEditCompanyDetailViewModel.Id, viewModel.Id, "Id is not equal");
		}

		/// <summary>
		/// Scenario: Test to update company action with invalid max user status.
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void InvalidMaxUserTest()
		{
			//Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponseInvalidMaxUser).IgnoreArguments();

			// Act
			var actual = _target.Edit(1, EditCompanyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(ExpectedEditCompanyDetailViewModel.Id, viewModel.Id, "Id is not equal");
		}

		/// <summary>
		/// Scenario: Test to update company action with publisher required status.
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void PublisherRequiredTest()
		{
			//Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponsePublisherRequired).IgnoreArguments();

			// Act
			var actual = _target.Edit(1, EditCompanyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(ExpectedEditCompanyDetailViewModel.Id, viewModel.Id, "Id is not equal");
		}

		/// <summary>
		/// Scenario: Test to update company action with duplicate company name.
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void DuplicateTest()
		{
			//Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponseDuplicate).IgnoreArguments();

			// Act
			var actual = _target.Edit(1, EditCompanyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(ExpectedEditCompanyDetailViewModel.Id, viewModel.Id, "Id is not equal");
		}

		/// <summary>
		/// Scenario: Test to update company action with max limit reached status.
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void MaxLimitReachedTest()
		{
			//Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponseMaxLimitReached).IgnoreArguments();

			// Act
			var actual = _target.Edit(1, EditCompanyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(ExpectedEditCompanyDetailViewModel.Id, viewModel.Id, "Id is not equal");
		}

		/// <summary>
		/// Scenario: Test to update company action with seld service email suffix exist status.
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void SelfServiceEmailSuffixExistTest()
		{
			//Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponseSelfServiceEmailSuffixExist).IgnoreArguments();

			// Act
			var actual = _target.Edit(1, EditCompanyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(ExpectedEditCompanyDetailViewModel.Id, viewModel.Id, "Id is not equal");
		}


		/// <summary>
		/// Scenario: Test to preview color selection when all colors passed
		/// Expectation: Method should return primary color, secondary color and secondary fore color in view as passed
		/// </summary>
		[TestMethod]
		public void PreviewColorSelectionTest()
		{
			//Arrange
			const string expectedCompanyPrimaryColor = "#cc0000";
			const string expectedCompanySecondaryColor = "#cc0000";
			const string expectedCompanySecondaryForeColor = "#000000";
			var model = new PreviewColorSelectionViewModel { PrimaryColor = expectedCompanyPrimaryColor, SecondaryColor = expectedCompanySecondaryColor, SecondaryForeColor = expectedCompanySecondaryForeColor, SubSiteId = 1 };

			// Act
			var actual = _target.PreviewColorSelection(model) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var previewColorSelectionViewModel = actual.Model as PreviewColorSelectionViewModel;
			Assert.IsNotNull(previewColorSelectionViewModel, "view Model should not be null");
			Assert.AreEqual(expectedCompanyPrimaryColor, previewColorSelectionViewModel.PrimaryColor, "PrimaryColor is not equal");
			Assert.AreEqual(expectedCompanySecondaryColor, previewColorSelectionViewModel.SecondaryColor, "SecondaryColor is not equal");
			Assert.AreEqual(expectedCompanySecondaryForeColor, previewColorSelectionViewModel.SecondaryForeColor, "SecondaryForeColor is not equal");
		}

		/// <summary>
		/// Scenario: Test to preview color selection when no color passed
		/// Expectation: Method should return default colors for subsite
		/// </summary>
		[TestMethod]
		public void PreviewColorSelectionWithDefaultColorTest()
		{
			//Arrange
			const string expectedCompanyPrimaryColor = ThemeColor.LegalIntelligencePrimary;
			const string expectedCompanySecondaryColor = ThemeColor.LegalIntelligenceSecondary;
			const string expectedCompanySecondaryForeColor = ThemeColor.LegalIntelligenceSecondaryForeColor;
			var model = new PreviewColorSelectionViewModel { SubSiteId = 1 };

			// Act
			var actual = _target.PreviewColorSelection(model) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var previewColorSelectionViewModel = actual.Model as PreviewColorSelectionViewModel;
			Assert.IsNotNull(previewColorSelectionViewModel, "view Model should not be null");
			Assert.AreEqual(expectedCompanyPrimaryColor, previewColorSelectionViewModel.PrimaryColor, "PrimaryColor is not equal");
			Assert.AreEqual(expectedCompanySecondaryColor, previewColorSelectionViewModel.SecondaryColor, "SecondaryColor is not equal");
			Assert.AreEqual(expectedCompanySecondaryForeColor, previewColorSelectionViewModel.SecondaryForeColor, "SecondaryForeColor is not equal");
		}

		/// <summary>
		/// Scenario: Test is verifying default language.
		/// Expectation: Result should be model not valid error.
		/// </summary>
		[TestMethod]
		public void EditDefaultLanguageNotSelectedTest()
		{
			// Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponse).IgnoreArguments();
			var editCompanyModel = EditCompanyDetailViewModel;
			editCompanyModel.CompanyLanguageAccesses.RemoveRange(0, 1);
			editCompanyModel.CompanyLanguageAccesses.AddRange(new List<CompanyLanguageAccess>
			{
				new CompanyLanguageAccess {IsAccess = true, IsDefault = false, LanguageId = 1, Name = "Dutch (Netherlands) / nl-NL", CultureCode = CultureCode.DutchNetherlands},
				new CompanyLanguageAccess {IsAccess = true, IsDefault = false, LanguageId = 2, Name = "English (United States) / en-US", CultureCode = CultureCode.EnglishUnitedStates}
			});

			// Act
			var actual = _target.Edit(1, editCompanyModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(TextResources.AdminCompanyDetailSelectDefaultLanguageMessage, viewModel.FrontEndActionMessageViewModel.Message);
		}

		/// <summary>
		/// Scenario: Test to update company action with alumni company type exist.
		/// Expectation: Method should return success
		/// </summary>
		[TestMethod]
		public void AlumniTypeAlreadyExistsTest()
		{
			//Arrange
			MockPublishersServiceProxy.Expect(x => x.GetAllPublishers()).Return(PublisherDetail).IgnoreArguments();
			MockCompanyManagementServiceProxy.Expect(x => x.Update(CompanyDetail)).Return(CompanyEditResponseAlumniTypeAlreadyExists).IgnoreArguments();

			// Act
			var actual = _target.Edit(1, EditCompanyDetailViewModel) as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var viewModel = actual.Model as CompanyDetailViewModel;
			Assert.IsNotNull(viewModel, "view Model should not be null");
			Assert.AreEqual(ExpectedEditCompanyDetailViewModel.Id, viewModel.Id, "Id is not equal");
		}

		/// <summary>
		/// Scenario: Test to get Logo Image
		/// Expectation: Expected result should be Image File.
		/// </summary>
		[TestMethod]
		public void GetLogoImageTest()
		{
			//Arrange
			var logoData = new Logo
			{
				LogoImage = new byte[] { 100, 32, 31, 24 },
				LogoImageContentType = ".jpg"
			};
			SessionManager.CompanyId = TestUserData.CompanyId;
			MockCompanySettingServiceProxy.Expect(x => x.GetLogo(1, 2)).Return(logoData).IgnoreArguments();

			//Act
			var actualResult = _target.GetLogoImage(1, 2) as FileContentResult;

			//Assert
			Assert.IsNotNull(actualResult, "Result should not be null");
		}

		#endregion

		#region Test Data

		/// <summary>
		/// Gets the company list response.
		/// </summary>
		/// <value>
		/// The company list response.
		/// </value>
		private static CompanyListResponse CompanyListResponse
		{
			get
			{
				var companyListResponse = new CompanyListResponse
				{
					TotalResult = 1,
					CompanyList = CompanyData
				};
				return companyListResponse;
			}
		}

		/// <summary>
		/// Gets the company data.
		/// </summary>
		/// <value>
		/// The company data.
		/// </value>
		private static List<CompanyData> CompanyData
		{
			get
			{
				return new List<CompanyData>
				{
					 new CompanyData
					 {
						CompanyId = 2,
						CompanyName = "Legal Intelligence",
						CompanyType = CompanyType.Regular,
						MaximumUser = 200,
						NumberOfDaysToCompleteContract = 312,
						Status = CompanyStatus.Valid,
						TotalFreeUser = 5,
						TotalPaidUser = 184,
						ContractEndDate = Convert.ToDateTime("9/8/2016 12:00:00 AM", CultureInfo.InvariantCulture),
						ContractStartDate = Convert.ToDateTime("6/2/2011 12:00:00 AM", CultureInfo.InvariantCulture)
					 }
				};

			}
		}

		/// <summary>
		/// Gets the company statistics data counts.
		/// </summary>
		/// <value>
		/// The company statistics data counts.
		/// </value>
		private static CompanyStatisticsDataCounts CompanyStatisticsDataCounts
		{
			get
			{
				return new CompanyStatisticsDataCounts { BlockedUsers = 5, DeactivatedUsers = 3, ExpiredCustomers = 9, GovernmentCustomers = 5, GovernmentUsers = 9, LastUsedUsers = 3, LoggedInUsers = 3, NotYetActiveCustomers = 5, NotYetActiveUsers = 6, PilotCustomers = 6, PilotUsers = 3, PublishersCustomers = 3, RegularCustomers = 1, PublishersUsers = 2, RegularUsers = 5, StudentUsers = 3, TotalCustomerCount = 10, TotalUserCount = 10, UnconfirmedUsers = 5, UniversitiesCustomers = 1, UniversitiesUsers = 2 };
			}
		}

		/// <summary>
		/// Gets the company details view model.
		/// </summary>
		/// <value>
		/// The company details view model.
		/// </value>
		private static List<CompanyDetailsViewModel> CompanyDetailsViewModel
		{
			get
			{
				return new List<CompanyDetailsViewModel>
				{
					new CompanyDetailsViewModel { Id = 1, Name = "test" }
				};
			}
		}

		/// <summary>
		/// Gets the company action view model.
		/// </summary>
		/// <value>
		/// The company action view model.
		/// </value>
		private static CompanyActionViewModel CompanyActionViewModel
		{
			get
			{
				return new CompanyActionViewModel { CompanyIds = new List<int>(new[] { 1 }), DisplayText = "test" };
			}
		}

		/// <summary>
		/// Gets the expected create company detail view model.
		/// </summary>
		/// <value>
		/// The expected create company detail view model.
		/// </value>
		private static CompanyDetailViewModel ExpectedCreateCompanyDetailViewModel
		{
			get
			{
				var companyData = new CompanyDetailViewModel
				{
					IsPublisher = false,
					IsAllowAccessToPublisherSubscriptionApi = false,
					IsHelpdesk = false,
					PublisherId = 0,
					CompanyOptions = new CompanyOptionViewModel
					{
						NotifyInternalNews = true,
						IsUseKluwerEip = true,
						IsAllowAccountDeactivation = true,
						IsDisplayKnowhowOnPhp = true,
						IsAllowReportingToPublisher = true
					},
					SendUserMailsAfterDays = 10,
					CustomerSegmentId = 10
				};
				companyData.SubSiteAccessViewModel.AddRange(new List<SubSiteAccessViewModel> { new SubSiteAccessViewModel() });
				companyData.CustomerSegmentItems.AddRange(GetCustomerSegmentsSelect);
				companyData.CompanyLanguageAccesses.AddRange(CompanyLanguageAccesses);
				return companyData;
			}
		}

		/// <summary>
		/// Gets the get customer segments.
		/// </summary>
		/// <value>
		/// The get customer segments.
		/// </value>
		private static ICollection<CustomerSegment> GetCustomerSegments
		{
			get
			{
				var customerSegment = new List<CustomerSegment>
				{
					new CustomerSegment
					{
						Id = 10,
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
				return customerSegment.ToList();
			}
		}

		/// <summary>
		/// Gets the expected edit company detail view model.
		/// </summary>
		/// <value>
		/// The expected edit company detail view model.
		/// </value>
		private static CompanyDetailViewModel ExpectedEditCompanyDetailViewModel
		{
			get
			{
				var companyData = new CompanyDetailViewModel
				{
					Id = 1,
					IsPublisher = true,
					IsAllowAccessToPublisherSubscriptionApi = true,
					IsHelpdesk = true,
					PublisherId = 10,
					CompanyOptions = new CompanyOptionViewModel
					{
						NotifyInternalNews = true,
						IsUseKluwerEip = true,
						IsAllowAccountDeactivation = true,
						IsDisplayKnowhowOnPhp = true
					},
					SendUserMailsAfterDays = 10,
					CustomerSegmentId = 10

				};
				companyData.SubSiteAccessViewModel.AddRange(new List<SubSiteAccessViewModel> { new SubSiteAccessViewModel() });
				companyData.CustomerSegmentItems.AddRange(GetCustomerSegmentsSelect);
				return companyData;
			}
		}

		/// <summary>
		/// Gets the get customer segments select.
		/// </summary>
		/// <value>
		/// The get customer segments select.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Mvc.SelectListItem.set_Text(System.String)")]
		private static List<SelectListItem> GetCustomerSegmentsSelect
		{
			get
			{
				var customerSegment = new List<SelectListItem>
				{
					new SelectListItem()
					{
						Group = new SelectListGroup()
						{
							Name = "Tax"
						},
						Text = @"Tax Large",
						Value = 10.ToString(CultureInfo.InvariantCulture)
					},
					 new SelectListItem()
					{
						Group = new SelectListGroup()
						{
							Name = "Others"
						},
						Text = @"Bookstore",
						Value = 10.ToString(CultureInfo.InvariantCulture)
					}
				};
				return customerSegment;
			}
		}

		/// <summary>
		/// Gets the publisher detail.
		/// </summary>
		/// <value>
		/// The publisher detail.
		/// </value>
		private static List<PublisherDetail> PublisherDetail
		{
			get
			{
				return new List<PublisherDetail>
					{
						new PublisherDetail {Id = 1, Name = "test"}
					};
			}
		}

		/// <summary>
		/// Gets the company detail.
		/// </summary>
		/// <value>
		/// The company detail.
		/// </value>
		private static CompanyDetails CompanyDetail
		{
			get
			{
				var companyData = new CompanyDetails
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
					CustomerSegmentId = 10
				};
				companyData.CompanySubSiteAccess.AddRange(SubSiteAccesses);
				companyData.SelfServiceEmailSuffixes.AddRange(EmailSuffixes);
				companyData.CustomerSegmentsGroup.AddRange(GetCustomerSegments);
				companyData.CompanyLanguageAccesses.AddRange(CompanyLanguageAccesses);
				return companyData;
			}
		}

		/// <summary>
		/// Gets the primary contact details.
		/// </summary>
		/// <value>
		/// The primary contact details.
		/// </value>
		private static CompanyContactDetail PrimaryContactDetails
		{
			get
			{
				return new CompanyContactDetail
				{
					Name = "harshad",
					FunctionArea = "Test",
					PhoneNo = "111",
					EmailAddress = "harshad@test.com",
					Postcode = "380025",
					City = "Ahmedabad"
				};
			}
		}

		/// <summary>
		/// Gets the company option.
		/// </summary>
		/// <value>
		/// The company option.
		/// </value>
		private static CompanyOption CompanyOption
		{
			get
			{
				return new CompanyOption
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
					IsAllowAccountDeactivation = false,
					AllowInterCompanyDossierSharing = true
				};
			}
		}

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
		private static List<CompanySubSiteAccess> SubSiteAccesses
		{
			get
			{
				return new List<CompanySubSiteAccess>
					{
					   new CompanySubSiteAccess {ThemeColor = "#ff0000",SubSiteId = 1,SecondaryThemeColor = "#ff0099", SecondaryThemeForeColor = "#ffffff",IsLogoExists = true},
					   new CompanySubSiteAccess {ThemeColor = "#00ff04",SubSiteId = 2,IsLogoExists = true}
					};
			}
		}

		/// <summary>
		/// Gets the company edit response.
		/// </summary>
		/// <value>
		/// The company edit response.
		/// </value>
		private static CompanyEditResponse CompanyEditResponse
		{
			get
			{
				return new CompanyEditResponse
				{
					CompanyId = 1,
					Status = ResponseStatus.Success
				};
			}
		}

		/// <summary>
		/// Gets the edit company detail view model.
		/// </summary>
		/// <value>
		/// The edit company detail view model.
		/// </value>
		private static CompanyDetailViewModel EditCompanyDetailViewModel
		{
			get
			{
				var companyDetailViewModel = new CompanyDetailViewModel
				{
					Id = 1,
					Name = "test",
					PrimaryContact = new CompanyPrimaryContactDetailViewModel
					{
						Name = "test",
						Address = "New",
						City = "Ahmedabad",
						EmailAddress = "test@tes.com",
						FunctionArea = "test",
						PhoneNo = "111111",
						Postcode = "380021"
					},
					LoggedInUserId = 1,
					MaxUsers = 10,
					CompanyType = CompanyType.Regular,
					ContractAgreements = "test",
					ContractStartDate = "06-10-2015",
					ContractEndDate = "03-01-2016",
					IsPublisher = false,
					IsAllowAccessToPublisherSubscriptionApi = false,
					IsHelpdesk = false,
					PublisherId = 0,
					CompanyOptions = new CompanyOptionViewModel
					{
						NotifyInternalNews = true,
						IsUseKluwerEip = true,
						IsAllowAccountDeactivation = true,
						IsDisplayKnowhowOnPhp = true
					},
					SendUserMailsAfterDays = 10,
					CustomerSegmentId = 10,
					BillingEmailAddress = "user1@abc.comx,"
				};
				companyDetailViewModel.SubSiteAccessViewModel.AddRange(new List<SubSiteAccessViewModel> { new SubSiteAccessViewModel
				{
					IsAccess = true,
					SubSiteId = 1,
					ThemeColor = "#fffff",
					SubSiteName = "test"
				} });
				companyDetailViewModel.CompanyLanguageAccesses.AddRange(CompanyLanguageAccesses);
				return companyDetailViewModel;
			}
		}

		/// <summary>
		/// Gets the add company detail view model.
		/// </summary>
		/// <value>
		/// The add company detail view model.
		/// </value>
		private static CompanyDetailViewModel AddCompanyDetailViewModel
		{
			get
			{
				var companyDetailViewModel = new CompanyDetailViewModel
				{
					Name = "test",
					PrimaryContact = new CompanyPrimaryContactDetailViewModel
					{
						Name = "test",
						Address = "New",
						City = "Ahmedabad",
						EmailAddress = "test@tes.com",
						FunctionArea = "test",
						PhoneNo = "111111",
						Postcode = "380021"
					},
					LoggedInUserId = 1,
					MaxUsers = 10,
					CompanyType = CompanyType.Regular,
					ContractAgreements = "test",
					ContractStartDate = "06-10-2015",
					ContractEndDate = "03-01-2016",
					IsPublisher = false,
					IsAllowAccessToPublisherSubscriptionApi = false,
					IsHelpdesk = false,
					PublisherId = 0,
					CompanyOptions = new CompanyOptionViewModel
					{
						NotifyInternalNews = true,
						IsUseKluwerEip = true,
						IsAllowAccountDeactivation = true,
						IsDisplayKnowhowOnPhp = true
					},
					SendUserMailsAfterDays = 10,
					SelfServiceEmailSuffixes = "test.com,new.com",
				};
				companyDetailViewModel.CompanyLanguageAccesses.AddRange(CompanyLanguageAccesses);
				companyDetailViewModel.SubSiteAccessViewModel.AddRange(new List<SubSiteAccessViewModel> { new SubSiteAccessViewModel
				{
					IsAccess = true,
					SubSiteId = 1,
					ThemeColor = "#fffff",
					SubSiteName = "test",
					File = GetFile()
				} });
				return companyDetailViewModel;
			}
		}

		/// <summary>
		/// Gets the invalid company contract start date company detail view model.
		/// </summary>
		/// <value>
		/// The invalid company contract start date company detail view model.
		/// </value>
		private static CompanyDetailViewModel InvalidCompanyContractStartDateCompanyDetailViewModel
		{
			get
			{
				var companyDetailViewModel = new CompanyDetailViewModel
				{
					Id = 1,
					ContractStartDate = "06-10-20152",
				};
				companyDetailViewModel.SubSiteAccessViewModel.AddRange(new List<SubSiteAccessViewModel> {new SubSiteAccessViewModel
				{
					IsAccess = true,
					SubSiteId = 1,
					ThemeColor = "#fffff",
					SubSiteName = "test",
					IsLogoExists = true
				} });
				return companyDetailViewModel;
			}
		}

		/// <summary>
		/// Gets the invalid company contract end date company detail view model.
		/// </summary>
		/// <value>
		/// The invalid company contract end date company detail view model.
		/// </value>
		private static CompanyDetailViewModel InvalidCompanyContractEndDateCompanyDetailViewModel
		{
			get
			{
				var companyDetailViewModel = new CompanyDetailViewModel
				{
					Id = 1,
					ContractStartDate = "06-10-2015",
					ContractEndDate = "03-01-20165",
				};
				companyDetailViewModel.SubSiteAccessViewModel.AddRange(new List<SubSiteAccessViewModel> { new SubSiteAccessViewModel
				{
					IsAccess = true,
					SubSiteId = 1,
					ThemeColor = "#fffff",
					SubSiteName = "test",
					IsLogoExists = true
				} });
				return companyDetailViewModel;
			}
		}

		/// <summary>
		/// Gets the empty file name company detail view model.
		/// </summary>
		/// <value>
		/// The empty file name company detail view model.
		/// </value>
		private static CompanyDetailViewModel EmptyFileNameCompanyDetailViewModel
		{
			get
			{
				var companyDetailViewModel =  new CompanyDetailViewModel
				{
					Id = 1,
					ContractStartDate = "06-10-2015",
					ContractEndDate = "03-01-2016",
				};
				companyDetailViewModel.SubSiteAccessViewModel.AddRange(new List<SubSiteAccessViewModel> { new SubSiteAccessViewModel
				{
					IsAccess = true,
					SubSiteId = 1,
					ThemeColor = "#fffff",
					SubSiteName = "test",
					IsLogoExists = true,
					File = GetFileWithoutFileName()
				} });
				return companyDetailViewModel;
			}
		}

		/// <summary>
		/// Gets the subsite access false company detail view model.
		/// </summary>
		/// <value>
		/// The subsite access false company detail view model.
		/// </value>
		private static CompanyDetailViewModel SubsiteAccessFalseCompanyDetailViewModel
		{
			get
			{
				var companyDetailViewModel = new CompanyDetailViewModel
				{
					Id = 1,
					ContractStartDate = "06-10-2015",
					ContractEndDate = "03-01-2016",
				};
				companyDetailViewModel.SubSiteAccessViewModel.AddRange(new List<SubSiteAccessViewModel>{ new SubSiteAccessViewModel
				{
					IsAccess = false,
					SubSiteId = 1,
					ThemeColor = "#fffff",
					SubSiteName = "test"
				} });
				return companyDetailViewModel;
			}
		}

		/// <summary>
		/// Gets the company edit response invalid date.
		/// </summary>
		/// <value>
		/// The company edit response invalid date.
		/// </value>
		private static CompanyEditResponse CompanyEditResponseInvalidDate
		{
			get
			{
				return new CompanyEditResponse
				{
					CompanyId = 1,
					Status = ResponseStatus.InvalidDate
				};
			}
		}

		/// <summary>
		/// Gets the company edit response select atleast one sub site.
		/// </summary>
		/// <value>
		/// The company edit response select atleast one sub site.
		/// </value>
		private static CompanyEditResponse CompanyEditResponseSelectAtleastOneSubSite
		{
			get
			{
				return new CompanyEditResponse
				{
					CompanyId = 1,
					Status = ResponseStatus.SelectAtleastOneSubSite
				};
			}
		}

		/// <summary>
		/// Gets the company edit response helpdesk email required.
		/// </summary>
		/// <value>
		/// The company edit response helpdesk email required.
		/// </value>
		private static CompanyEditResponse CompanyEditResponseHelpdeskEmailRequired
		{
			get
			{
				return new CompanyEditResponse
				{
					CompanyId = 1,
					Status = ResponseStatus.HelpdeskEmailRequired
				};
			}
		}

		/// <summary>
		/// Gets the company edit response helpdesk feedback text required.
		/// </summary>
		/// <value>
		/// The company edit response helpdesk feedback text required.
		/// </value>
		private static CompanyEditResponse CompanyEditResponseHelpdeskFeedbackTextRequired
		{
			get
			{
				return new CompanyEditResponse
				{
					CompanyId = 1,
					Status = ResponseStatus.HelpdeskFeedbackTextRequired
				};
			}
		}

		/// <summary>
		/// Gets the company edit response invalid ip address.
		/// </summary>
		/// <value>
		/// The company edit response invalid ip address.
		/// </value>
		private static CompanyEditResponse CompanyEditResponseInvalidIpAddress
		{
			get
			{
				return new CompanyEditResponse
				{
					CompanyId = 1,
					Status = ResponseStatus.InvalidIpAddress
				};
			}
		}

		/// <summary>
		/// Gets the company edit response self service email suffix required.
		/// </summary>
		/// <value>
		/// The company edit response self service email suffix required.
		/// </value>
		private static CompanyEditResponse CompanyEditResponseSelfServiceEmailSuffixRequired
		{
			get
			{
				return new CompanyEditResponse
				{
					CompanyId = 1,
					Status = ResponseStatus.SelfServiceEmailSuffixRequired
				};
			}
		}
		/// <summary>
		/// Gets the company edit response invalid domain address.
		/// </summary>
		/// <value>
		/// The company edit response invalid domain address.
		/// </value>
		private static CompanyEditResponse CompanyEditResponseInvalidDomainAddress
		{
			get
			{
				return new CompanyEditResponse
				{
					CompanyId = 1,
					Status = ResponseStatus.InvalidDomainAddress
				};
			}
		}

		/// <summary>
		/// Gets the company edit response send user mailing required.
		/// </summary>
		/// <value>
		/// The company edit response send user mailing required.
		/// </value>
		private static CompanyEditResponse CompanyEditResponseSendUserMailingRequired
		{
			get
			{
				return new CompanyEditResponse
				{
					CompanyId = 1,
					Status = ResponseStatus.SendUserMailingRequired
				};
			}
		}

		/// <summary>
		/// Gets the company edit response invalid maximum user.
		/// </summary>
		/// <value>
		/// The company edit response invalid maximum user.
		/// </value>
		private static CompanyEditResponse CompanyEditResponseInvalidMaxUser
		{
			get
			{
				return new CompanyEditResponse
				{
					CompanyId = 1,
					Status = ResponseStatus.InvalidMaxUser
				};
			}
		}

		/// <summary>
		/// Gets the company edit response publisher required.
		/// </summary>
		/// <value>
		/// The company edit response publisher required.
		/// </value>
		private static CompanyEditResponse CompanyEditResponsePublisherRequired
		{
			get
			{
				return new CompanyEditResponse
				{
					CompanyId = 1,
					Status = ResponseStatus.PublisherRequired
				};
			}
		}

		/// <summary>
		/// Gets the company edit response duplicate.
		/// </summary>
		/// <value>
		/// The company edit response duplicate.
		/// </value>
		private static CompanyEditResponse CompanyEditResponseDuplicate
		{
			get
			{
				return new CompanyEditResponse
				{
					CompanyId = 1,
					Status = ResponseStatus.Duplicate
				};
			}
		}

		/// <summary>
		/// Gets the company edit response alumni type already exists.
		/// </summary>
		/// <value>
		/// The company edit response alumni type already exists.
		/// </value>
		private static CompanyEditResponse CompanyEditResponseAlumniTypeAlreadyExists
		{
			get
			{
				return new CompanyEditResponse
				{
					CompanyId = 1,
					Status = ResponseStatus.AlumniTypeAlreadyExists
				};
			}
		}

		/// <summary>
		/// Gets the company edit response maximum limit reached.
		/// </summary>
		/// <value>
		/// The company edit response maximum limit reached.
		/// </value>
		private static CompanyEditResponse CompanyEditResponseMaxLimitReached
		{
			get
			{
				return new CompanyEditResponse
				{
					CompanyId = 1,
					Status = ResponseStatus.MaxLimitReached
				};
			}
		}

		/// <summary>
		/// Gets the company edit response self service email suffix exist.
		/// </summary>
		/// <value>
		/// The company edit response self service email suffix exist.
		/// </value>
		private static CompanyEditResponse CompanyEditResponseSelfServiceEmailSuffixExist
		{
			get
			{
				return new CompanyEditResponse
				{
					CompanyId = 1,
					Status = ResponseStatus.SelfServiceEmailSuffixExist
				};
			}
		}

		/// <summary>
		/// Gets the http postbase file.
		/// </summary>
		/// <value>
		/// The http postbase file.
		/// </value>
		private static HttpPostedFileBase GetFile()
		{
			var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
			file1Mock.Stub(x => x.FileName).Return("file1.png");
			file1Mock.Stub(x => x.ContentLength).Return(110888);
			file1Mock.Stub(x => x.ContentType).Return("image/png");
			file1Mock.Stub(x => x.InputStream.Length).Return(110888);
			return file1Mock;
		}

		/// <summary>
		/// Gets the name of the file without file.
		/// </summary>
		/// <returns></returns>
		private static HttpPostedFileBase GetFileWithoutFileName()
		{
			var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
			file1Mock.Stub(x => x.FileName).Return("test.pngyy");
			file1Mock.Stub(x => x.ContentLength).Return(110888);
			file1Mock.Stub(x => x.ContentType).Return("image/pngyy");
			file1Mock.Stub(x => x.InputStream.Length).Return(110888);
			return file1Mock;
		}

		/// <summary>
		/// Gets the company language accesses.
		/// </summary>
		/// <value>
		/// The company language accesses.
		/// </value>
		private static ICollection<CompanyLanguageAccess> CompanyLanguageAccesses => new List<CompanyLanguageAccess>
		{
			new CompanyLanguageAccess {IsAccess = true, IsDefault = true, LanguageId = 1, Name = "Dutch (Netherlands) / nl-NL", CultureCode = CultureCode.DutchNetherlands},
			new CompanyLanguageAccess {IsAccess = true, IsDefault = false, LanguageId = 2, Name = "English (United States) / en-US", CultureCode = CultureCode.EnglishUnitedStates}
		};

		#endregion
	}
}
