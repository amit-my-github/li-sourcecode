using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Digibieb;
using LI.Web.Areas.Administrator.Controllers.Library;
using LI.Web.Areas.Administrator.ViewModel.Digibieb;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using AlertSearchInformation = LI.Core.Common.Constants.AlertSearchInformation;
using SearchType = LI.Core.Common.Constants.SearchType;

namespace LI.Web.Test.Areas.Administrator.Controllers.Library
{
    /// <summary>
    /// Library alert controller test class
    /// </summary>
    [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class LibraryAlertControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private LibraryAlertController _target;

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
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "Controller is already disposed in MyTestCleanup method.")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new LibraryAlertController
            {
                LibraryAlertManagerService = MockLibraryAlertManagerServiceProxy,
                AlertServiceProxy = MockAlertServiceProxy,
                LoggingService = MockLoggingServiceProxy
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
            _target.Dispose();
        }

        #endregion

        #region Method

        /// <summary>
        /// Scenario: Test method is verifying LoadAlert . 
        /// Expectation: Return libraryAlertViewModel model
        /// </summary>
        [TestMethod]
        public void LoadAlertNullTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });

            //Act
            var actual = _target.LoadAlert(null) as PartialViewResult;


            //Assert
            Assert.IsNotNull(actual);
            var data = actual.Model as LibraryAlertViewModel;
            Assert.IsNotNull(data);
        }

        /// <summary>
        /// Scenario: Test method is verifying library alert save functionality.
        /// Expectation: Expected response should be successfull.
        /// </summary>
        [TestMethod]
        public void LibraryAlertSaveTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 1;
            var searchInfo = new SearchInformation
            {
                SortBy = LibrarySortOrder.SourceTitle,
                SearchText = "recht"
            };
            var libraryAlertViewModel = new AlertViewModel
            {
                Name = "Library Alert",
                IsEmail = true,
                Frequency = "N",
                SearchInfo = searchInfo,
                SearchType = SearchType.Library,
                Remarks = "Test Remarks",
                Day = string.Empty,
                IsSeparateCc = false
            };
            var request = new SaveAlertRequest
            {
                Name = libraryAlertViewModel.Name.Trim(),
                IsEmail = libraryAlertViewModel.IsEmail,
                Frequency = libraryAlertViewModel.Frequency,
                CompanyId = SessionManager.CompanyId.Value,
                SearchType = SearchType.Library,
                UserId = SessionManager.UserId.Value
            };
            MockLibraryAlertManagerServiceProxy.Expect(x => x.SaveLibraryAlert(request)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveAlert(libraryAlertViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test method is verifying library alert save functionality.
        /// Expectation: Expected response should be MaxLimitReached.
        /// </summary>
        [TestMethod]
        public void LibraryAlertSaveMaxLimitReachedTest()
        {
            //Arrange

            SessionManager.UserId = 1;
            SessionManager.CompanyId = 1;
            var searchInfo = new SearchInformation
            {
                SortBy = TextSearchSortOrder.RelevanceDesc,
                SearchText = "recht",
            };
            var libraryAlertViewModel = new AlertViewModel
            {
                Name = "Library Alert",
                IsEmail = true,
                Frequency = "N",
                SearchInfo = searchInfo,
                SearchType = SearchType.Library,
                Remarks = "Test Remarks",
                Day = string.Empty,
                IsSeparateCc = false
            };
            var request = new SaveAlertRequest
            {
                Name = libraryAlertViewModel.Name.Trim(),
                IsEmail = libraryAlertViewModel.IsEmail,
                Frequency = libraryAlertViewModel.Frequency,
                CompanyId = SessionManager.CompanyId.Value,
                SearchType = SearchType.Library,
                UserId = SessionManager.UserId.Value
            };
            MockLibraryAlertManagerServiceProxy.Expect(x => x.SaveLibraryAlert(request)).Return(ResponseStatus.MaxLimitReached).IgnoreArguments();

            //Act
            var actual = _target.SaveAlert(libraryAlertViewModel) as JsonResult;


            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<AlertViewModel>("response");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.AreEqual(ResponseStatus.MaxLimitReached, alertViewModel.Response);

        }

        /// <summary>
        /// Scenario: Test method is verifying library alert save functionality.
        /// Expectation: Expected response should be NoAccess.
        /// </summary>
        [TestMethod]
        public void LibraryAlertSaveNoAccessTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 1;
            var searchInfo = new SearchInformation
            {
                SortBy = TextSearchSortOrder.RelevanceDesc,
                SearchText = "recht",
            };
            var libraryAlertViewModel = new AlertViewModel
            {
                Name = "Library Alert",
                IsEmail = true,
                Frequency = "N",
                SearchInfo = searchInfo,
                SearchType = SearchType.Library,
                Remarks = "Test Remarks",
                Day = string.Empty,
                IsSeparateCc = false
            };
            var request = new SaveAlertRequest
            {
                Name = libraryAlertViewModel.Name.Trim(),
                IsEmail = libraryAlertViewModel.IsEmail,
                Frequency = libraryAlertViewModel.Frequency,
                CompanyId = SessionManager.CompanyId.Value,
                SearchType = SearchType.Library,
                UserId = SessionManager.UserId.Value
            };
            MockLibraryAlertManagerServiceProxy.Expect(x => x.SaveLibraryAlert(request)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.SaveAlert(libraryAlertViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");

        }

        /// <summary>
        /// Scenario: Test method is verifying library alert save functionality.
        /// Expectation: Expected response should be successfull.
        /// </summary>
        [TestMethod]
        public void LibraryAlertWeeklyTest()
        {
            //Arrange

            SessionManager.UserId = 1;
            SessionManager.CompanyId = 1;
            var searchInfo = new SearchInformation
            {
                SortBy = LibrarySortOrder.PublicationDateDesc,
                SearchText = "recht",
            };
            var libraryAlertViewModel = new AlertViewModel
            {
                Name = "Library Alert",
                IsEmail = true,
                Frequency = "W",
                SearchInfo = searchInfo,
                SearchType = SearchType.Library,
                Remarks = "Test Remarks",
                Day = "7",
                IsSeparateCc = false,
                Filters = new List<string>() { "Publisher:Kluwer" }
            };
            var request = new SaveAlertRequest
            {
                Name = libraryAlertViewModel.Name.Trim(),
                IsEmail = libraryAlertViewModel.IsEmail,
                Frequency = libraryAlertViewModel.Frequency,
                CompanyId = SessionManager.CompanyId.Value,
                SearchType = SearchType.Library,
                UserId = SessionManager.UserId.Value
            };
            MockLibraryAlertManagerServiceProxy.Expect(x => x.SaveLibraryAlert(request)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveAlert(libraryAlertViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");

        }

        /// <summary>
        /// Scenario: Test method is verifying library alert edit functionality.
        /// Expectation: Expected response should be successfull.
        /// </summary>
        [TestMethod]
        public void LibraryAlertEditWeeklyTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 1;
            var searchInfo = new SearchInformation
            {
                SortBy = string.Empty,
                SearchText = string.Empty
            };
            var libraryAlertViewModel = new AlertViewModel
            {
                Id = 1,
                IsEdit = true,
                Name = "Library Alert",
                IsEmail = true,
                Frequency = "W",
                SearchInfo = searchInfo,
                SearchType = SearchType.Library,
                Remarks = "Test Remarks",
                Day = "7",
                IsSeparateCc = false,
                Filters = new List<string> { "Publisher:Kluwer" }
            };
            var request = new SaveAlertRequest
            {
                Name = libraryAlertViewModel.Name.Trim(),
                IsEmail = libraryAlertViewModel.IsEmail,
                Frequency = libraryAlertViewModel.Frequency,
                CompanyId = SessionManager.CompanyId.Value,
                SearchType = SearchType.Library,
                UserId = SessionManager.UserId.Value
            };
            MockLibraryAlertManagerServiceProxy.Expect(x => x.SaveLibraryAlert(request)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveAlert(libraryAlertViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<AlertViewModel>("response");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.AreEqual(ResponseStatus.Success, alertViewModel.Response);

        }

        /// <summary>
        /// Scenario: Test method is verifying library alert save functionality.
        /// Expectation: Expected response should null.
        /// </summary>
        [TestMethod]
        public void LibraryAlertSaveNullTest()
        {
            //Act
            var actual = _target.SaveAlert(null) as JsonResult;

            //Assert
            Assert.IsNull(actual, "Result should  be null");
        }

        /// <summary>
        /// Scenario: Test method is verifying library alert save functionality for invalid model state.
        /// Expectation: Response should be as expected.
        /// </summary>
        [TestMethod]
        public void LibraryAlertSaveInvalidModelTest()
        {
            //Arrange
            _target.ModelState.AddModelError("SearchType", @"invalid search type variable");
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 1;
            var searchInfo = new SearchInformation
            {
                SortBy = LibrarySortOrder.SourceTitle,
                SearchText = "recht"
            };
            var libraryAlertViewModel = new AlertViewModel
            {
                Name = "Library Alert",
                IsEmail = true,
                Frequency = "N",
                SearchInfo = searchInfo,
                SearchType = SearchType.Library,
                Remarks = "Test Remarks",
                Day = string.Empty,
                IsSeparateCc = false
            };

            //Act
            var actual = _target.SaveAlert(libraryAlertViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.IsFalse(actual.GetObject<bool>("selfRedirect"));
            Assert.IsFalse(actual.GetObject<bool>("pageRefresh"));
            var alertViewModel = actual.GetObject<AlertViewModel>("response");
            Assert.AreEqual(MessageType.Error, alertViewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.SaveAlertInvalidData, alertViewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method is verifying library alert save popup window functionality.
        /// Expectation: Expected response should be successfull.
        /// </summary>
        [TestMethod]
        public void LoadLibraryAlertSavePopupWindowTest()
        {
            //Arrange

            SessionManager.UserId = 1;
            SessionManager.CompanyId = 1;
            var request = new Web.Areas.Administrator.Models.DigibiebBookshopRequest
            {
                SearchText = "*",
                Sort = LibrarySortOrder.PublicationDateDesc
            };
            request.NavigationFilters.AddRange(new List<string> { "Publisher:Kluwer", "LawArea:Algemeen" });

            //Act
            var actual = _target.LoadAlert(request) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.Model as LibraryAlertViewModel;
            Assert.IsNotNull(alertViewModel, "View model should not be null");
            Assert.AreEqual(2, alertViewModel.Filters.Count, "Filter count should be same");
            Assert.AreEqual("*", alertViewModel.SearchText, "Search text should be same");
            Assert.AreEqual(LibrarySortOrder.PublicationDateDesc, alertViewModel.Sort);
        }

        /// <summary>
        /// Scenario: Test method for GetLibraryAlertInformation action with alertid, isedit as libraryAlertViewModel.
        /// Expectation: View model should return name,remark,frequency etc.
        /// </summary>
        [TestMethod]
        public void GetLibraryAlertInformationTest()
        {
            // Arrange
            MockLibraryAlertManagerServiceProxy.Expect(x => x.GetLibraryAlertInformation(0, 0)).Return(AlertInformationResponse).IgnoreArguments();
            var request = AlertViewModel;
            request.IsEdit = true;

            //Act
            var actual = _target.GetLibraryAlertInformation(request) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as LibraryAlertViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(AlertInformationResponse.Name, viewModel.Name, "Invalid name");
            Assert.AreEqual(AlertInformationResponse.Remarks, viewModel.Remarks, "Invalid Remarks");
            Assert.IsTrue(viewModel.IsEmail, "Invalid send alert email flag");
            Assert.AreEqual(AlertInformationResponse.Frequency, viewModel.Frequency, "Frequency should be same");
        }

        /// <summary>
        /// Scenario: Test method for null handaling
        /// Expectation: Response should be null.
        /// </summary>
        [TestMethod]
        public void GetLibraryAlertInformationNullTest()
        {
            // Arrange
            MockLibraryAlertManagerServiceProxy.Expect(x => x.GetLibraryAlertInformation(0, 0)).Return(null).IgnoreArguments();
            var request = AlertViewModel;
            request.IsEdit = true;

            //Act
            var actual = _target.GetLibraryAlertInformation(request) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as LibraryAlertViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.IsNull(viewModel.Name);
        }

        /// <summary>
        /// Scenario: User pass invalid alert id which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void GetLibraryAlertInformationWithBadRequestStatusTest()
        {
            // Arrange
            MockLibraryAlertManagerServiceProxy.Expect(x => x.GetLibraryAlertInformation(0, 0)).Return(AlertInformationResponseWithNoAccessStatus).IgnoreArguments();

            //Act
            var actual = _target.GetLibraryAlertInformation(AlertViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: AlertId null test. 
        /// Expectation: Test method should return null.
        /// </summary>
        [TestMethod]
        public void GetLibraryAlertInformationWithAlertIdTest()
        {
            // Arrange
            MockLibraryAlertManagerServiceProxy.Expect(x => x.GetLibraryAlertInformation(0, 0)).Return(AlertInformationResponseWithNoAccessStatus).IgnoreArguments();

            //Act
            var actual = _target.GetLibraryAlertInformation(AlertViewModel) as PartialViewResult;

            //Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Scenario: Test method for OpenLibraryAlertConfirmation with DeleteLibraryAlertViewModel.
        /// Expectation: Test method should return DeleteAlertViewModel with equal selected alerts count.Also DeleteAlertViewModel should contains same key,value
        /// </summary>
        [TestMethod]
        public void LoadDeleteAlertTest()
        {
            //Arrange
            const int alertId = 6590;

            //Act
            var actual = _target.OpenLibraryAlertDeleteConfirmation(DeleteAlertViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DeleteLibraryAlertViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(DeleteAlertViewModel.SelectedAlerts.Count, viewModel.SelectedAlerts.Count);
            Assert.IsTrue(viewModel.SelectedAlerts.ContainsValue(DeleteAlertViewModel.SelectedAlerts[alertId]));
        }

        /// <summary>
        /// Scenario: Test method for RemoveLibraryAlerts action with selected alert items and userid test. 
        /// Expectation: Test method should return success status as true. 
        /// </summary>
        [TestMethod]
        public void RemoveLibraryAlertsTest()
        {
            // Arrange
            var requestData = new DeleteDigibiebAlertRequest
            {
                UserId = SessionManager.UserId ?? 0
            };
            requestData.AlertIds.AddRange(DeleteAlertViewModel.SelectedAlerts.Keys.ToList());
            MockLibraryAlertManagerServiceProxy.Expect(x => x.RemoveLibraryAlerts(requestData)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.UserId = 1;

            //Act
            var actual = _target.RemoveLibraryAlerts(DeleteAlertViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"), "Invalid result status");
        }

        /// <summary>
        /// Scenario: User wants to delete alert with invalid alert id which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void RemoveLibraryAlertsWithBadRequestStatusTest()
        {
            // Arrange
            var requestData = new DeleteDigibiebAlertRequest
            {
                UserId = SessionManager.UserId ?? 0
            };
            requestData.AlertIds.AddRange(DeleteAlertViewModel.SelectedAlerts.Keys.ToList());
            MockLibraryAlertManagerServiceProxy.Expect(x => x.RemoveLibraryAlerts(requestData)).Return(ResponseStatus.NoAccess).IgnoreArguments();
            SessionManager.UserId = 1;

            //Act
            var actual = _target.RemoveLibraryAlerts(DeleteAlertViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: User pass invalid alert id which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void GetLibraryAlertPreviewWithBadRequestStatusTest()
        {
            // Arrange
            var request = new AlertPreviewRequest
            {
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0,
                AlertId = 1,
                PageSize = 12,
                PreviewRequestedBy = SessionManager.UserId
            };
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(request)).Return(AlertPreviewResponseWithNoAccessStatus).IgnoreArguments();
            const int alertId = 8124;

            //Act
            var actual = _target.GetLibraryAlertPreview(alertId) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for GetAlertPreview action with alertid .
        /// Expectation: Actual values should return frequency as daily basis and remarks should not be empty. ShowEmailOnOff,IsSendAlertEmail flag should be true and ShowChangeOwner flag should be false. AlertInfo count should be same as AlertPreviewResponse in test data.
        /// </summary>
        [TestMethod]
        public void GetLibraryAlertPreviewWithDailyFrequencyTest()
        {
            // Arrange
            var request = new AlertPreviewRequest
            {
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0,
                AlertId = 1,
                PageSize = 12,
                PreviewRequestedBy = SessionManager.UserId
            };
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(request)).Return(AlertPreviewResponseWithDailyFrequency).IgnoreArguments();
            const int alertId = 6640;
            SessionManager.UserId = 1;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            //Act
            var actual = _target.GetLibraryAlertPreview(alertId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(AlertPreviewResponseWithDailyFrequency.Remarks, actual.GetObject<string>("Remarks"));
            Assert.AreEqual(TextResources.AlertPreviewDaily, actual.GetObject<string>("Frequency"));
            Assert.IsTrue(actual.GetObject<bool>("IsSendAlertEmail"));
        }

        /// <summary>
        /// Scenario: Test method for GetAlertPreview action with alertid .
        /// Expectation: Actual values should return frequency as daily basis and remarks should not be empty. ShowEmailOnOff,IsSendAlertEmail flag should be true and ShowChangeOwner flag should be false. AlertInfo count should be same as AlertPreviewResponse in test data.
        /// </summary>
        [TestMethod]
        public void GetLibraryAlertPreviewFrequencyTest()
        {
            // Arrange
            var request = new AlertPreviewRequest
            {
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0,
                AlertId = 1,
                PageSize = 12,
                PreviewRequestedBy = SessionManager.UserId
            };
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(request)).Return(AlertPreviewResponse).IgnoreArguments();
            const int alertId = 6640;
            SessionManager.UserId = 1;

            //Act
            var actual = _target.GetLibraryAlertPreview(alertId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(AlertPreviewResponse.Remarks, actual.GetObject<string>("Remarks"));
            Assert.AreEqual(TextResources.AlertPreviewDaily, actual.GetObject<string>("Frequency"));
            Assert.IsTrue(actual.GetObject<bool>("IsSendAlertEmail"));
        }

        /// <summary>
        /// Scenario: Test method for GetLibraryAlertsSent action with alertid, pageindex as jsonResult.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void GetLibraryAlertsSentDetailsBadRequestStatusTest()
        {
            // Arrange
            MockLibraryAlertManagerServiceProxy.Expect(x => x.GetLibraryAlertsSentDetails(0, 0, 0, 10)).Return(null).IgnoreArguments();
            const int alertId = 8124;

            //Act
            var actual = _target.GetLibraryAlertsSentDetails(alertId, 1, 12) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for GetLibraryAlertsSent action with alertid, pageindex and hash as jsonResult.
        /// Expectation: Json result should alert sent detail list  and also days list.
        /// </summary>
        [TestMethod]
        public void GetAlertsSentDetailsTest()
        {
            // Arrange
            MockLibraryAlertManagerServiceProxy.Expect(x => x.GetLibraryAlertsSentDetails(8124, 0, 0, 10)).Return(AwarenessSentResponse).IgnoreArguments();
            const int alertId = 8124;
            const int pageIndex = 0;

            //Act
            var actual = _target.GetLibraryAlertsSentDetails(alertId, pageIndex, 12) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var sentAlertInfo = actual.GetObject<List<SentAlert>>("SentAlertsInfo");
            Assert.AreEqual(sentAlertInfo.Count, AwarenessSentResponse.SentAlerts.Count);
            Assert.AreEqual("b49b0b5c-8142-4859-a058-353f5358e2a2", sentAlertInfo[0].ViewId);
            Assert.AreEqual("d4eb3cdb-ec1b-44a4-aeb0-9790a4ce05e9", sentAlertInfo[1].ViewId);
        }

        /// <summary>
        /// Scenario: Test method for Index.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Act
            var actual = _target.Index(AlertSortOrder.DateDesc) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as LibraryAlertListViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(AlertSortOrder.DateDesc, model.Sort);
        }

        /// <summary>
        /// Scenario: Test method for Index.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void IndexInvalidSortTest()
        {
            //Arrange
            var sort = "xyz";

            //Act
            var actual = _target.Index(sort) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as LibraryAlertListViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(AlertSortOrder.Name, model.Sort);
        }

        /// <summary>
        /// Scenario: Test is specifying get library alerts action for specific company.
        /// Expectation: Retrieving library alert list.
        /// </summary>
        [TestMethod]
        public void LibraryAlertsTest()
        {
            //Act
            var actual = _target.Index(null) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as LibraryAlertListViewModel;
            Assert.IsNotNull(model);
        }

        /// <summary>
        /// Scenario: Test is specifying get library alerts action for specific company.
        /// Expectation: Retrieving library alert list.
        /// </summary>
        [TestMethod]
        public void GetLibraryAlertsTest()
        {
            //Act
            var alerts = new List<AlertData>();
            alerts.AddRange(from DataRow dataRow in GetAlertsData.Tables[0].Rows
                            select new AlertData
                            {
                                Id = dataRow.Field<int>("Id"),
                                Name = dataRow.Field<string>("Name"),
                                SearchType = dataRow.Field<string>("SearchType"),
                                TotalEmailSent = dataRow.Field<int>("AlertsSent"),
                                SearchText = string.Empty,
                                Shared = dataRow.Field<int>("Shared"),
                                DateCreated = dataRow.Field<DateTime>("DateCreated")
                            });
            AlertResponse alertResponse = new AlertResponse
            {
                Count = 1
            };
            alertResponse.Alerts.AddRange(alerts);
            var request = new DigibiebAlertListRequest
            {
                UserId = 1,
                PageNumber = 1,
                SearchText = string.Empty
            };
            MockLibraryAlertManagerServiceProxy.Expect(x => x.GetLibraryAlerts(request)).Return(alertResponse).IgnoreArguments();

            var actual = _target.LoadLibraryAlerts(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as LibraryAlertListViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(1, model.Count);
            Assert.AreEqual("Test Alert", model.DigibiebAlerts.ElementAt(0).Name);
        }

        /// <summary>
        /// Scenario: Test method for GetAlertPreview action with alertid.
        /// Expectation: Actual values should return frequency as Not applicable Individual alerts by edition
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewWithNotApplicableFrequencyTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(AlertPreviewResponseWithinApplicableFrequency).IgnoreArguments();
            const int alertId = 7124;
            SessionManager.UserId = 1;

            //Act
            var actual = _target.GetLibraryAlertPreview(alertId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(TextResources.AlertPreviewInapplicable, actual.GetObject<string>("Frequency"));
        }

        /// <summary>
        /// Scenario: Test method for GetLibraryAlertPreview action with alert id.
        /// Expectation: Actual values should return Sharing as shared to individual users or departments.
        /// </summary>
        [TestMethod]
        public void GetLibraryAlertPreviewWithSharedToDepartmentTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(TestData.AlertPreviewResponseWithSharedToDepartment).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            const int alertId = 2548;

            //Act
            var actual = _target.GetLibraryAlertPreview(alertId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("Gedeeld (eigenaar) (Delen)", actual.GetObject<string>("Sharing"));
        }

        /// <summary>
        /// Scenario: Test method for GetLibraryAlertPreview action with alert id.
        /// Expectation: Actual values should return Sharing as not shared to anyone.
        /// </summary>
        [TestMethod]
        public void GetLibraryAlertPreviewWithWithNotSharedToAnyoneTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(TestData.AlertPreviewResponseWithNotSharedToAnyone).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            const int alertId = 7845;

            //Act
            var actual = _target.GetLibraryAlertPreview(alertId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("Niet gedeeld (Delen)", actual.GetObject<string>("Sharing"));
        }

        /// <summary>
        /// Scenario: Test method for GetLibraryAlertPreview action with shared user count with another company.
        /// Expectation: Actual values should return updated shared users as string also showNewSinceLastAlertSent should be true
        /// </summary>
        [TestMethod]
        public void GetLibraryAlertPreviewWithoutSharedUserTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(TestData.AlertPreviewResponseWithoutSharedUsers).IgnoreArguments();
            const int alertId = 2154;
            var updatedSharedUsers = string.Format(CultureInfo.InvariantCulture, TextResources.AlertPreviewSharedWithAnotherCompany, TestData.AlertPreviewResponseWithoutSharedUsers.SharedUsers);
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.GetLibraryAlertPreview(alertId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(updatedSharedUsers, actual.GetObject<string>("SharedUsers"));
            Assert.IsTrue(actual.GetObject<bool>("ShowNewSinceLastAlertSent"));
        }

        /// <summary>
        /// Scenario: Test method for GetLibraryAlertPreview action with out shared users.
        /// Expectation: Actual values should return updated shared users list as string also showNewSinceLastAlertSent should be true
        /// </summary>
        [TestMethod]
        public void GetLibraryAlertPreviewWithSharedUserTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(TestData.AlertPreviewResponseWithSharedUsers).IgnoreArguments();
            const int alertId = 2154;
            var updatedSharedUsers = string.Join(", ", TestData.AlertPreviewResponseWithSharedUsers.SharedUsers) + TextResources.AndMoreUsers;
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.GetLibraryAlertPreview(alertId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(updatedSharedUsers, actual.GetObject<string>("SharedUsers"));
            Assert.IsTrue(actual.GetObject<bool>("ShowNewSinceLastAlertSent"));
        }

        /// <summary>
        /// Scenario: Test method for GetLibraryAlertPreview action with alert id.
        /// Expectation: Actual values should return updated shared users list as string also showNewSinceLastAlertSent should be true
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewWithUpdatedSharedUsersListTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(TestData.AlertPreviewResponseWithShareUsersList).IgnoreArguments();
            const int alertId = 2154;
            var updatedSharedUsers = string.Join(", ", TestData.AlertPreviewResponseWithShareUsersList.SharedUsers);
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.GetLibraryAlertPreview(alertId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(updatedSharedUsers, actual.GetObject<string>("SharedUsers"));
            Assert.IsTrue(actual.GetObject<bool>("ShowNewSinceLastAlertSent"));
        }

        /// <summary>
        /// Scenario: Test method for GetLibraryAlertPreview action with alert id.
        /// Expectation: Actual values should return shared users list
        /// </summary>
        [TestMethod]
        public void GetLibraryAlertPreviewWithSharedUsersListTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(AlertPreviewResponseWithShareUsers).IgnoreArguments();
            const int alertId = 1245;
            SessionManager.UserId = TestUserData.UserId;
            var sharedUsers = string.Join(", ", AlertPreviewResponseWithShareUsers.SharedUsers.Take(10).ToList()) + TextResources.AndMoreUsers;

            //Act
            var actual = _target.GetLibraryAlertPreview(alertId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(sharedUsers, actual.GetObject<string>("SharedUsers"));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the alert preview response with in applicable frequency.
        /// </summary>
        /// <value>
        /// The alert preview response with in applicable frequency.
        /// </value>
        private static AlertPreviewResponse AlertPreviewResponseWithinApplicableFrequency
        {
            get
            {
                var alertPreviewResponse = new AlertPreviewResponse
                {
                    SearchType = SearchType.Library,
                    IsSendAlertEmail = false,
                    Status = ResponseStatus.Success
                };
                return alertPreviewResponse;
            }
        }

        /// <summary>
        /// Gets the get alerts data.
        /// </summary>
        /// <value>
        /// The get alerts data.
        /// </value>
        private static DataSet GetAlertsData
        {
            get
            {
                var data = new DataSet("AlertDataSet") { Locale = CultureInfo.InvariantCulture };
                using (var alertTable = new DataTable("AlertDataTable"))
                {
                    alertTable.Locale = CultureInfo.InvariantCulture;
                    alertTable.Columns.Add("Id", typeof(int));
                    alertTable.Columns.Add("Name", typeof(string));
                    alertTable.Columns.Add("SearchType", typeof(string));
                    alertTable.Columns.Add("Shared", typeof(int));
                    alertTable.Columns.Add("AlertsSent", typeof(int));
                    alertTable.Columns.Add("SearchInfo", typeof(string));
                    alertTable.Columns.Add("FilterQueries", typeof(string));
                    alertTable.Columns.Add("DateCreated", typeof(DateTime));
                    var alertRow = alertTable.NewRow();
                    alertRow["Id"] = "1";
                    alertRow["Name"] = "Test Alert";
                    alertRow["SearchType"] = "Library";
                    alertRow["SearchInfo"] = "<all><ComprehensiveSearch><searchtext><![CDATA[*cmp]]></searchtext><Nottext><![CDATA[rd]]></Nottext><TitleText><![CDATA[*tlt]]></TitleText><CSAuthorText><![CDATA[*aut]]></CSAuthorText><IsExtended>False</IsExtended><SortBy>score</SortBy><BreadCrumb><![CDATA[Alle resultaten > Nederland/Officiële publicaties > Kamerstukken > Rijksoverheid]]></BreadCrumb><CSBreadcrumb><![CDATA[[{\"Filters\":[\"Jurisdiction_HF:1 | 010_Nederland | 020_Verdragen\"]},{\"Filters\":[\"Jurisdiction_HF:1 | 010_Nederland | 010_Rechtspraak\",\"IssuingInstitution_HF:0 | 002_Gerechtshoven\"]},{\"Filters\":[\"Jurisdiction_HF:1 | 015_Europa | 100_Overig\",\"Annotated:/*Niet geannoteerd*/False\",\"LawArea:Grondrechten\"]}]]]></CSBreadcrumb></ComprehensiveSearch></all>";
                    alertRow["FilterQueries"] = "<filterqueries><query><fq><![CDATA[Jurisdiction_HF:1|010_Nederland|010_Rechtspraak]]></fq></query><query><fq><![CDATA[PublicationYearGroup:2010-heden]]></fq></query><query><fq><![CDATA[Source_HF:0|200_Tijdschriften]]></fq></query><query><nofq><![CDATA[Source:NJ]]></nofq></query></filterqueries>";
                    alertRow["Shared"] = "10";
                    alertRow["AlertsSent"] = "3";
                    alertRow["DateCreated"] = "2010-01-01 00:00:00.000";
                    alertTable.Rows.Add(alertRow);
                    data.Tables.Add(alertTable);
                    using (var countTable = new DataTable("AlertCountTable"))
                    {
                        countTable.Locale = CultureInfo.InvariantCulture;
                        countTable.Columns.Add("Count", typeof(int));
                        var countRow = countTable.NewRow();
                        countRow["Count"] = 1;
                        countTable.Rows.Add(countRow);
                        data.Tables.Add(countTable);
                    }
                }
                return data;
            }
        }

        /// <summary>
        /// Gets or sets the sent alerts details.
        /// </summary>
        /// <value>
        /// The sent alerts details.
        /// </value>
        private static AwarenessSentResponse AwarenessSentResponse
        {
            get
            {
                var awarenessSentResponse = new AwarenessSentResponse();
                awarenessSentResponse.SentAlerts.AddRange(SentAlertDetails);
                awarenessSentResponse.TotalAwarenessSent = 2;
                return awarenessSentResponse;

            }
        }

        /// <summary>
        /// Gets or sets the sent alerts.
        /// </summary>
        /// <value>
        /// The sent alerts.
        /// </value>
        private static ICollection<SentAlert> SentAlertDetails
        {
            get
            {
                var sentAlertResponse = new List<SentAlert>
                {
                    new SentAlert { Count = 1, ReplayAlertUrl = "", TimeSent = DateTime.Now, ViewId = "b49b0b5c-8142-4859-a058-353f5358e2a2" },
                    new SentAlert { Count = 2, ReplayAlertUrl = "", TimeSent = DateTime.Now, ViewId = "d4eb3cdb-ec1b-44a4-aeb0-9790a4ce05e9" }
                };
                return sentAlertResponse;

            }
        }

        /// <summary>
        /// Gets the alert preview response with daily frequency.
        /// </summary>
        /// <value>
        /// The alert preview response with daily frequency.
        /// </value>
        private static AlertPreviewResponse AlertPreviewResponseWithDailyFrequency
        {
            get
            {
                var alertPreviewResponse = new AlertPreviewResponse
                {
                    Remarks = "New Note",
                    Frequency = AlertFrequency.Daily,
                    Owner = "Test user",
                    ShowChangeOwner = false,
                    IsSharedAlert = false,
                    OwnerUserId = 11741,
                    IsSendAlertEmail = true,
                    ShowEmailOnOff = true,
                    Status = ResponseStatus.Success,
                    TotalMailSent = 1,
                    LastViewId = "b49b0b5c-8142-4859-a058-353f5358e2a2"
                };
                alertPreviewResponse.AlertInfo.AddRange(AlertInfo);
                return alertPreviewResponse;
            }
        }

        /// <summary>
        /// Gets the alert preview response.
        /// </summary>
        /// <value>
        /// The alert preview response .
        /// </value>
        private static AlertPreviewResponse AlertPreviewResponse
        {
            get
            {
                var alertPreviewResponse = new AlertPreviewResponse
                {
                    Remarks = "New Note",
                    Frequency = AlertFrequency.Daily,
                    Owner = "Test user",
                    ShowChangeOwner = false,
                    IsSharedAlert = false,
                    OwnerUserId = 11741,
                    IsSendAlertEmail = true,
                    ShowEmailOnOff = true,
                    Status = ResponseStatus.Success,
                    TotalMailSent = 1,
                    LastViewId = "b49b0b5c-8142-4859-a058-353f5358e2a2"
                };
                return alertPreviewResponse;
            }
        }

        /// <summary>
        /// Gets the alert preview response with no access status.
        /// </summary>
        /// <value>
        /// The alert preview response with no access status.
        /// </value>
        private static AlertPreviewResponse AlertPreviewResponseWithNoAccessStatus
        {
            get
            {
                var alertPreviewResponse = new AlertPreviewResponse
                {
                    Status = ResponseStatus.NoAccess
                };
                return alertPreviewResponse;
            }
        }

        /// <summary>
        /// Gets the delete alert view model.
        /// </summary>
        /// <value>
        /// The delete alert view model.
        /// </value>
        private static DeleteLibraryAlertViewModel DeleteAlertViewModel
        {
            get
            {
                var deleteAlertViewModel = new DeleteLibraryAlertViewModel();
                deleteAlertViewModel.SelectedAlerts.AddRange(SelectedAlerts);
                return deleteAlertViewModel;
            }
        }

        /// <summary>
        /// Gets the selected alerts.
        /// </summary>
        /// <value>
        /// The selected alerts.
        /// </value>
        private static Dictionary<int, string> SelectedAlerts
        {
            get
            {
                var selectedAlerts = new Dictionary<int, string>
                    {
                        {6590, "Library-Alert"}
                    };
                return selectedAlerts;
            }
        }

        /// <summary>
        /// Gets the alert information response.
        /// </summary>
        /// <value>
        /// The alert information response.
        /// </value>
        private static AlertInformationResponse AlertInformationResponse
        {
            get
            {
                var alertInformationResponse = new AlertInformationResponse
                {
                    Name = "Civiel recht",
                    Remarks = "New Note",
                    IsEmail = true,
                    Frequency = "N",
                };
                return alertInformationResponse;
            }
        }



        /// <summary>
        /// Gets the alert information response with no access status.
        /// </summary>
        /// <value>
        /// The alert information response with no access status.
        /// </value>
        private static AlertInformationResponse AlertInformationResponseWithNoAccessStatus
        {
            get
            {
                var alertInformationResponse = new AlertInformationResponse
                {
                    Status = ResponseStatus.NoAccess
                };
                return alertInformationResponse;
            }
        }

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static IDictionary<string, ICollection<string>> AlertInfo
        {
            get
            {
                var alertInfo = new Dictionary<string, ICollection<string>>
                {
                    {AlertSearchInformation.SearchType, AlertInfoForSearchType},
                    {AlertSearchInformation.SearchFor, AlertInfoForSearchFor},

                };
                return alertInfo;
            }
        }

        /// <summary>
        /// Gets the type of the alert information for search.
        /// </summary>
        /// <value>
        /// The type of the alert information for search.
        /// </value>
        private static List<string> AlertInfoForSearchType
        {
            get
            {
                var alertSearchType = new List<string>
                    {
                        "Uitgebreid"
                    };
                return alertSearchType;
            }
        }

        /// <summary>
        /// Gets the alert information for search for.
        /// </summary>
        /// <value>
        /// The alert information for search for.
        /// </value>
        private static List<string> AlertInfoForSearchFor
        {
            get
            {
                var alertSearchFor = new List<string>
                    {
                        "NewsLetter(23-12-2013)"
                    };
                return alertSearchFor;
            }
        }

        /// <summary>
        /// Gets the alert view model.
        /// </summary>
        /// <value>
        /// The alert view model.
        /// </value>
        public static LibraryAlertViewModel AlertViewModel
        {
            get
            {
                var alertViewModel = new LibraryAlertViewModel
                {
                    Id = 7075,
                };
                return alertViewModel;
            }
        }

        /// <summary>
        /// Gets the alert preview response with share users.
        /// </summary>
        /// <value>
        /// The alert preview response with share users.
        /// </value>
        private static AlertPreviewResponse AlertPreviewResponseWithShareUsers
        {
            get
            {
                var alertPreviewResponse = new AlertPreviewResponse
                {
                    IsSendAlertEmail = true,
                    TotalMailSent = 5,
                    LastViewId = "20d9f571-2721-4495-96ac-3a665b906e8c",
                    Status = ResponseStatus.Success
                };
                alertPreviewResponse.SharedUsers.AddRange(SharedUsersForAlertPreview);
                return alertPreviewResponse;
            }
        }

        /// <summary>
        /// Gets the shared users for alert preview.
        /// </summary>
        /// <value>
        /// The shared users for alert preview.
        /// </value>
        private static List<string> SharedUsersForAlertPreview
        {
            get
            {
                var sharedUsers = new List<string>
                {
                    "Test User 1",
                    "Test User 2",
                    "Test User 3",
                    "Test User 4",
                    "Test User 5",
                    "Test User 6",
                    "Test User 7",
                    "Test User 8",
                    "Test User 9",
                    "Test User 10",
                    "Test User 11",
                    "Test User 12",
                };
                return sharedUsers;
            }
        }        

        #endregion
    }
}
