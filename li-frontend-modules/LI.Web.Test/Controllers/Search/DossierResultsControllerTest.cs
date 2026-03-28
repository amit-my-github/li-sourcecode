using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Core.Text;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using LI.ServiceProxy.Dossier;
using LI.ServiceProxy.Search;
using LI.Web.Controllers.Search;
using LI.Web.Core.Configuration;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Model;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using LI.Web.ViewModel.Document;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Search
{
    /// <summary>
    /// Dossier Result controller test class
    /// </summary>
    [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class DossierResultsControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private DossierResultsController _target;

        /// <summary>
        /// The mock dossier note status updater service proxy
        /// </summary>
        private IDossierNoteStatusUpdaterServiceProxy _mockDossierNoteStatusUpdaterServiceProxy;

        /// <summary>
        /// The mock dossier search service proxy
        /// </summary>
        private IDossierSearchServiceProxy _mockDossierSearchServiceProxy;

        /// <summary>
        /// The mock text search service proxy
        /// </summary>
        private ITextSearchServiceProxy _mockTextSearchServiceProxy;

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
            _mockDossierNoteStatusUpdaterServiceProxy = MockRepository.GenerateMock<IDossierNoteStatusUpdaterServiceProxy>();
            _mockDossierSearchServiceProxy = MockRepository.GenerateMock<IDossierSearchServiceProxy>();
            _mockTextSearchServiceProxy = MockRepository.GenerateMock<ITextSearchServiceProxy>();
            _target = new DossierResultsController
            {
                DossierManagementService = MockDossierManagementServiceProxy,
                SubDossierService = MockSubDossierServiceProxy,
                NoteService = MockNoteServiceProxy,
                LogManager = MockLoggingManager,
                AlertService = MockAlertServiceProxy,
                DossierNoteStatusUpdaterServiceProxy = _mockDossierNoteStatusUpdaterServiceProxy,
                DossierSearchServiceProxy = _mockDossierSearchServiceProxy,
                TextSearchService = _mockTextSearchServiceProxy,
                LoggingService = MockLoggingServiceProxy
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

        #region Method

        /// <summary>
        /// Scenario: Test for index method.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            var request = new DossierResultsRequest { DossierId = 4542 };
            SessionManager.UserId = TestUserData.UserId;
            _mockDossierNoteStatusUpdaterServiceProxy.Expect(x => x.Update(0)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as DossierResultsViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.DossierSearchRequestViewModel);
        }

        /// <summary>
        /// Scenario: Test Index action for null
        /// Expectation: Result should not be null and return BadRequest code
        /// </summary>
        [TestMethod]
        public void IndexBadRequestTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.Index(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User clicks on dossier note preview icon
        /// Expectation: Dossier note preview with details should appear
        /// </summary>
        [TestMethod]
        public void GetDossierNotePreviewTest()
        {
            // Arrange
            var response = TestData.DossierNotePreviewResponse;
            MockNoteServiceProxy.Expect(x => x.GetDossierNotePreview(null)).Return(response).IgnoreArguments();
            const int dossierNoteId = 1618;
            const int dossierId = 838;
            var hash = DataValidator.GetHash("838");
            SessionManager.UserId = TestUserData.UserId;
            const bool expectedIsDisplayMoreTagLink = false;
            var dossierNoteAddedBy = string.Concat(TextResources.DossierResultNotePreviewCreatedBy, " ", response.DossierNoteAddedBy);
            var lastModifiedByUser = string.Concat(TextResources.DossierResultNotePreviewLastUpdatedBy, " ", response.LastModifiedByUser);
            var dateAdded = string.Concat(CultureManager.GetShortDate(response.DateAdded), " (", TextResources.DossierResultNotePreviewCreatedDate, ")");
            var dateModified = response.DateModified.HasValue ? string.Concat(CultureManager.GetShortDate(response.DateModified.Value), " (", TextResources.DossierResultNotePreviewLastUpdatedDate, ")") : string.Empty;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            // Act
            var actual = _target.GetDossierNotePreview(dossierId, dossierNoteId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            var viewModel = actual.GetObject<DossierNotePreviewResponseViewModel>("response");
            Assert.AreEqual(response.DossierId, viewModel.DossierId);
            Assert.AreEqual(response.DossierDocId, viewModel.DossierDocId);
            Assert.AreEqual(dossierNoteAddedBy, viewModel.DossierNoteAddedBy);
            Assert.AreEqual(lastModifiedByUser, viewModel.LastModifiedByUser);
            Assert.AreEqual(response.DossierNoteUserId, viewModel.DossierNoteUserId);
            Assert.AreEqual(dateAdded, viewModel.DateAdded);
            Assert.AreEqual(dateModified, viewModel.DateModified);
            Assert.AreEqual(response.Name, viewModel.Name);
            Assert.AreEqual(response.Status, viewModel.Status);
            Assert.AreEqual(expectedIsDisplayMoreTagLink, viewModel.IsDisplayMoreTagLink);
            Assert.AreEqual(response.UniqueId, viewModel.UniqueId);
            Assert.AreEqual(response.Tags.Count, viewModel.Tags.Count);
        }

        /// <summary>
        /// Scenario: User clicks on dossier note preview icon having no access to that dossier
        /// Expectation: Result should not be null and return 400 i.e BadRequest
        /// </summary>
        [TestMethod]
        public void GetDossierNotePreviewNoAccessTest()
        {
            // Arrange
            var dossierNotePreviewResponse = new DossierNotePreviewResponse { AuthorizationStatus = ResponseStatus.NoAccess };
            MockNoteServiceProxy.Expect(x => x.GetDossierNotePreview(null)).Return(dossierNotePreviewResponse).IgnoreArguments();
            const int dossierNoteId = 1618;
            const int dossierId = 838;
            var hash = DataValidator.GetHash("838");
            SessionManager.UserId = TestUserData.UserId;

            // Act
            var actual = _target.GetDossierNotePreview(dossierId, dossierNoteId, hash) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User request for dossier note preview with invalid hash value with respect to dossier
        /// Expectation: Result should not be null and return 400 i.e BadRequest
        /// </summary>
        [TestMethod]
        public void GetDossierNotePreviewWithInvalidHashCodeTest()
        {
            // Arrange
            const int dossierId = 838;
            const int dossierNoteId = 1618;
            const string hash = "fj548481848GGF";

            // Act
            var actual = _target.GetDossierNotePreview(dossierId, dossierNoteId, hash) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User request for dossier note preview with no userId in session
        /// Expectation: Result should not be null and return success as false in json result
        /// </summary>
        [TestMethod]
        public void GetDossierNotePreviewWithNoSessionUserIdTest()
        {
            // Arrange
            const int dossierId = 4875;
            const int dossierNoteId = 7878;
            var hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));

            // Act
            var actual = _target.GetDossierNotePreview(dossierId, dossierNoteId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: User request for sub dossier preview with invalid hash value with respect to dossier
        /// Expectation: Result should not be null and return 400 i.e BadRequest
        /// </summary>
        [TestMethod]
        public void GetSubDossierPreviewBadRequestTest()
        {
            // Arrange
            const int dossierId = 4875;
            const int dossierNoteId = 7878;
            const string hash = "sgfefr224351dd";
            // Act
            var actual = _target.GetSubDossierPreview(dossierId, dossierNoteId, hash, null, null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User request for sub dossier preview with no userId in session
        /// Expectation: Result should not be null and return success as false in json result
        /// </summary>
        [TestMethod]
        public void GetSubDossierPreviewWithNoSessionUserIdTest()
        {
            // Arrange
            const int dossierId = 4875;
            const int subDossierDocumentId = 7878;
            var hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));
            SessionManager.CompanyId = TestUserData.CompanyId;

            // Act
            var actual = _target.GetSubDossierPreview(subDossierDocumentId, dossierId, hash, null, null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: User request for sub dossier preview with no company id in session
        /// Expectation: Result should not be null and return success as false in json result
        /// </summary>
        [TestMethod]
        public void GetSubDossierPreviewWithNoSessionCompanyIdTest()
        {
            // Arrange
            const int dossierId = 4875;
            const int subDossierDocumentId = 7878;
            var hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));
            SessionManager.UserId = TestUserData.UserId;

            // Act
            var actual = _target.GetSubDossierPreview(subDossierDocumentId, dossierId, hash, null, null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: User request for sub dossier preview 
        /// Expectation: Result should not be null and return success as true with appropriate view model
        /// </summary>
        [TestMethod]
        public void GetSubDossierPreviewSuccessTest()
        {
            // Arrange
            const int dossierId = 4875;
            const int subDossierDocumentId = 7878;
            var expectedPermalinkUrl = "Dossiers/" + dossierId.ToString(CultureInfo.InvariantCulture) + "?/subdossierid=" + subDossierDocumentId.ToString(CultureInfo.InvariantCulture);
            var hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            var alertInformation = new Dictionary<string, ICollection<string>>
                {
                    {
                        "SEARCH_FOR", new List<string> {"recht"}
                    } };

            var subDossierPreviewResponse = new SubDossierPreviewResponse { DossierId = dossierId, PermalinkUrl = "Dossiers/" + dossierId.ToString(CultureInfo.InvariantCulture) + "?/subdossierid=" + subDossierDocumentId.ToString(CultureInfo.InvariantCulture), SubDossierId = subDossierDocumentId, LinkedOnDate = new DateTime(2022, 04, 18, 14, 17, 04), LastNewsletterSentOn = new DateTime(2022, 06, 18, 14, 17, 04) };
            subDossierPreviewResponse.AlertInfo.AddRange(alertInformation);
            subDossierPreviewResponse.LinkedAlerts.AddRange(ResponseLinkedAlerts);
            var subDossierPreviewRequest = new SubDossierPreviewRequest { SubDossierDocumentId = subDossierDocumentId, UserId = TestUserData.UserId };
            MockSubDossierServiceProxy.Expect(x => x.GetSubDossierPreview(subDossierPreviewRequest)).Return(subDossierPreviewResponse).IgnoreArguments();
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            // Act
            var actual = _target.GetSubDossierPreview(subDossierDocumentId, dossierId, hash, null, null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            var model = jsonToken.GetObject<SubDossierPreviewResponseViewModel>("response");
            Assert.AreEqual(dossierId, model.DossierId);
            Assert.AreEqual(subDossierDocumentId, model.SubDossierId);
            Assert.AreEqual(expectedPermalinkUrl, model.PermalinkUrl);
        }

        /// <summary>
        /// Scenario: User clicks on "Maak notitie los" link from dossier note preview and changed dossier id value which does not match with hash.
        /// Expectation: method should return bad request
        /// </summary>
        [TestMethod]
        public void LoadDetachDossierNoteWithBadRequestTest()
        {
            //Act
            var actual = _target.LoadDetachDossierNote(TestData.DetachDossierNoteViewModelWithInvalidHash) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: User clicks on "Maak notitie los" link from dossier note preview.
        /// Expectation: method should return detach dossier note view model with removing "Notitie:" value
        /// </summary>
        [TestMethod]
        public void LoadDetachDossierNoteTest()
        {
            //Arrange
            var expectedTitle = TestData.DetachDossierNoteViewModel.Title.Remove(0, 10);

            //Act
            var actual = _target.LoadDetachDossierNote(TestData.DetachDossierNoteViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DetachDossierNoteViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.IsNotNull(expectedTitle, viewModel.Title);
        }

        /// <summary>
        /// Scenario: User clicks on delete icon from document preview.
        /// Expectation: Method should return delete document in dossier view model with partial view
        /// </summary>
        [TestMethod]
        public void LoadDeleteDocumentInDossierTest()
        {
            //Act
            var actual = _target.LoadDeleteDocumentInDossier(TestData.DeleteDocumentInDossierViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DeleteDocumentInDossierViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
        }

        /// <summary>
        /// Scenario: User clicks on delete icon from document preview and change hash value.
        /// Expectation: Document preview with bad request message should appear
        /// </summary>
        [TestMethod]
        public void LoadDeleteDocumentInDossierWithBadRequestStatusTest()
        {
            //Act
            var actual = _target.LoadDeleteDocumentInDossier(TestData.DeleteDocumentInDossierViewModelWithInvalidHash) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User wants to delete the dossier and Hash value doesnot matches with dossier id or passes null as argument
        /// Expectation: Result should not be null and return Badrequest as output
        /// </summary>
        [TestMethod]
        public void DeleteDocumentInDossierBadRequestTest()
        {
            //Act
            var actual = _target.DeleteDocumentInDossier(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User wants to delete the dossier and no userid or companyid exist is the session or DossierDocuments is not equal to null
        /// Expectation: Result should not be null and returns false as success in Json format
        /// </summary>
        [TestMethod]
        public void DeleteDocumentInDossierFailTest()
        {
            //Arrange
            const int dossierId = 4875;
            var hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));
            var deleteDocumentRequest = new DeleteDocumentRequest { DossierId = dossierId, CompanyId = TestUserData.CompanyId, Hash = hash, UserId = TestUserData.UserId };

            //Act
            var actual = _target.DeleteDocumentInDossier(deleteDocumentRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: User wants to delete the dossier 
        /// Expectation: Result should not be null and returns true as success in Json format
        /// </summary>
        [TestMethod]
        public void DeleteDocumentInDossierSuccessTest()
        {
            //Arrange
            const int dossierId = 4875;
            var hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));
            var deleteDocumentRequest = new DeleteDocumentRequest
            {
                DossierId = dossierId,
                CompanyId = TestUserData.CompanyId,
                Hash = hash,
                UserId = TestUserData.UserId
            };
            deleteDocumentRequest.DossierDocuments.AddRange(DossierDocuments);
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserId = TestUserData.UserId;
            MockDossierManagementServiceProxy.Expect(x => x.DeleteDossierDocument(deleteDocumentRequest)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.DeleteDocumentInDossier(deleteDocumentRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.AreEqual(true, jsonToken.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: User wants to delete the dossier and status is not returned as success
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void DeleteDocumentInDossierNotSuccessTest()
        {
            //Arrange
            const int dossierId = 4875;
            var hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));
            var deleteDocumentRequest = new DeleteDocumentRequest
            {
                DossierId = dossierId,
                CompanyId = TestUserData.CompanyId,
                Hash = hash,
                UserId = TestUserData.UserId
            };
            deleteDocumentRequest.DossierDocuments.AddRange(DossierDocuments);
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserId = TestUserData.UserId;
            MockDossierManagementServiceProxy.Expect(x => x.DeleteDossierDocument(deleteDocumentRequest)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.DeleteDocumentInDossier(deleteDocumentRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
            Assert.AreEqual(false, jsonToken.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: User clicks on edit icon from note preview.
        /// Expectation: Method should return dossier note view model with edit note partial view
        /// </summary>
        [TestMethod]
        public void LoadDossierNoteTest()
        {
            //Arrange
            var response = TestData.DossierNoteResponse;
            var dossierNoteRequest = new DossierNoteDetailRequest
            {
                NoteId = 0,
                Mode = string.Empty,
                DossierId = 0,
                UserId = 0,
                CompanyId = 0
            };
            MockNoteServiceProxy.Expect(x => x.GetDossierNoteDetails(dossierNoteRequest)).Return(TestData.DossierNoteResponse).IgnoreArguments();

            //Act
            var actual = _target.LoadDossierNote(TestData.DossierNoteViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DossierNoteViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(response.Title, viewModel.Title);
            Assert.AreEqual(response.Text, viewModel.Text);
        }

        /// <summary>
        /// Scenario: User clicks on delete icon from note preview and change hash value when no access status is there.
        /// Expectation: Note preview with bad request message should appear
        /// </summary>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Dossier.DossierNoteResponse.set_Text(System.String)")]
        [TestMethod]
        public void LoadDossierNoteWithNoAccessStatusTest()
        {
            var response = new DossierNoteResponse
            {
                Title = "Note Response",
                DocumentId = "63875",
                Text = "Test Dossier Data",
                Status = ResponseStatus.NoAccess
            };
            var dossierNoteRequest = new DossierNoteDetailRequest
            {
                NoteId = 0,
                Mode = string.Empty,
                DossierId = 0,
                UserId = 0,
                CompanyId = 0
            };
            MockNoteServiceProxy.Expect(x => x.GetDossierNoteDetails(dossierNoteRequest)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.LoadDossierNote(TestData.DossierNoteViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User clicks on delete icon from note preview and change hash value.
        /// Expectation: Note preview with bad request message should appear
        /// </summary>
        [TestMethod]
        public void LoadDossierNoteWithBadRequestStatusTest()
        {
            //Act
            var actual = _target.LoadDossierNote(TestData.DossierNoteViewModelWithInvalidHash) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User clicks on delete icon from sub dossier preview.
        /// Expectation: Method should return sub dossier view model with delete confirmation
        /// </summary>
        [TestMethod]
        public void LoadSubDossierDeleteTest()
        {
            //Arrange
            const int dossierId = 2154;
            const int dossierDocId = 56265;
            var hashValue = DataValidator.GetHash("2154");
            var expectedValue = TestData.SubDossierViewModel;

            //Act
            var actual = _target.LoadSubDossierDelete(dossierId, dossierDocId, hashValue) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as SubDossierViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(expectedValue.DossierId, viewModel.DossierId);
            Assert.AreEqual(expectedValue.DossierDocId, viewModel.DossierDocId);
        }

        /// <summary>
        /// Scenario: User clicks on delete icon from sub dossier preview.
        /// Expectation: Method should return bad request as a message
        /// </summary>
        [TestMethod]
        public void LoadSubDossierDeleteWithBadRequestStatusTest()
        {
            //Arrange
            const int dossierId = 2154;
            const int dossierDocId = 56265;
            var hashValue = DataValidator.GetHash("2155");

            //Act
            var actual = _target.LoadSubDossierDelete(dossierId, dossierDocId, hashValue) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User user want to delete the sub dossier 
        /// Expectation: Result should not be null and return success 
        /// </summary>
        [TestMethod]
        public void SubDossierDeleteSuccessTest()
        {
            //Arrange
            const int dossierId = 2154;
            const int dossierDocId = 56265;
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            var hashValue = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));
            MockSubDossierServiceProxy.Expect(x => x.DeleteSubDossier(null)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SubDossierDelete(dossierId, dossierDocId, hashValue) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.AreEqual(false, jsonToken.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(true, jsonToken.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: User user want to delete the sub dossier and hash value of given dossier id doesnot match with the hash value given
        /// Expectation: Result should not be null and return BadRequest as a message
        /// </summary>
        [TestMethod]
        public void SubDossierDeleteBadRequestTest()
        {
            //Arrange
            const int dossierId = 2154;
            const int dossierDocId = 56265;
            var hashValue = DataValidator.GetHash("2155");

            //Act
            var actual = _target.SubDossierDelete(dossierId, dossierDocId, hashValue) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User click on copy link from dossier note preview. 
        /// Expectation: Expected result should be display the url.
        /// </summary>
        [TestMethod]
        public void DossierNoteCopyInfoTest()
        {
            //Arrange
            const string expectedUrl = "http://10.0.1.213/LIWeb/Permalink?dnid=71183466-be99-43dc-8ab1-ab6cd0e2e6e6";

            //Act
            var actual = _target.DossierNoteCopyInfo(expectedUrl) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as CopyDocumentInfoViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(expectedUrl, viewModel.DocumentInfo);
        }

        /// <summary>
        /// Scenario: Test to get the options with null request. 
        /// Expectation: Result should match with our expectation.
        /// </summary>
        [TestMethod]
        public void GetDossierResultOptionWithNullRequest()
        {
            //Act
            var actual = _target.GetDossierResultOption(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: Test to get the options with invalid dossier request. 
        /// Expectation: Result should match with our expectation.
        /// </summary>
        [TestMethod]
        public void GetDossierResultOptionWithNoAccessTest()
        {
            //Arrange
            var invalidHash = DataValidator.GetHash("4901");
            var dossierResultOptionRequest = GetDossierResultOptionRequest(true);
            dossierResultOptionRequest.DossierHash = invalidHash;

            //Act
            var actual = _target.GetDossierResultOption(dossierResultOptionRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: Test to get the options without user identifier. 
        /// Expectation: Result should not be null and match with our expectation.
        /// </summary>
        [TestMethod]
        public void GetDossierResultOptionWithoutUserIdTest()
        {
            //Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            var dossierResultOptionRequest = GetDossierResultOptionRequest(true, false, true);
            var dossierResultOptionResponse = GetDossierResultOptionResponse();
            MockDossierManagementServiceProxy.Expect(x => x.GetDossierResultOption(null)).Return(dossierResultOptionResponse).IgnoreArguments();

            //Act
            var actual = _target.GetDossierResultOption(dossierResultOptionRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Data);
        }

        /// <summary>
        /// Scenario: Test to get the options without company identifier with sources and notes in request. 
        /// Expectation: Result should not be null and match with our expectation.
        /// </summary>
        [TestMethod]
        public void GetDossierResultOptionWithoutCompanyIdWithSourcesAndNotesInRequestTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            var dossierResultOptionRequest = GetDossierResultOptionRequest(false, true, true);
            var dossierResultOptionResponse = GetDossierResultOptionResponse(false, false, true);
            var expectedFirstNoteOptionResponse = dossierResultOptionResponse.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.First();
            MockDossierManagementServiceProxy.Expect(x => x.GetDossierResultOption(null)).Return(dossierResultOptionResponse).IgnoreArguments();

            //Act
            var actual = _target.GetDossierResultOption(dossierResultOptionRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreNotEqual(false, actual.Data);

            var actualDossierResultOptionResponse = (DossierResultOptionResponse)actual.Data;
            Assert.AreEqual(0, actualDossierResultOptionResponse.DocumentOptionResponse.DocumentOptionResponseMetadata.Count);

            Assert.IsNotNull(actualDossierResultOptionResponse.DossierNoteOptionResponse);
            Assert.AreEqual(2, actualDossierResultOptionResponse.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.Count);
            var actualFirstNoteOptionResponse = actualDossierResultOptionResponse.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.First();
            Assert.AreEqual(expectedFirstNoteOptionResponse.DossierNoteId, actualFirstNoteOptionResponse.DossierNoteId);
            Assert.AreEqual(expectedFirstNoteOptionResponse.NoteUrl, actualFirstNoteOptionResponse.NoteUrl);
            Assert.AreEqual(expectedFirstNoteOptionResponse.Status, actualFirstNoteOptionResponse.Status);
            Assert.AreEqual(expectedFirstNoteOptionResponse.UniqueId, actualFirstNoteOptionResponse.UniqueId);
        }

        /// <summary>
        /// Scenario: Test to get the options of douments and notes. 
        /// Expectation: Result should not be null and match with our expectation.
        /// </summary>
        [TestMethod]
        public void GetDossierResultOptionWithDocumentsAndNotesTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            var dossierResultOptionRequest = GetDossierResultOptionRequest(true, false, true);
            var dossierResultOptionResponse = GetDossierResultOptionResponse(true, false, true);
            var expectedFirstDocumentOptionResponse = dossierResultOptionResponse.DocumentOptionResponse.DocumentOptionResponseMetadata.First();
            var expectedFirstNoteOptionResponse = dossierResultOptionResponse.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.First();
            MockDossierManagementServiceProxy.Expect(x => x.GetDossierResultOption(null)).Return(dossierResultOptionResponse).IgnoreArguments();

            //Act
            var actual = _target.GetDossierResultOption(dossierResultOptionRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreNotEqual(false, actual.Data);

            var actualDossierResultOptionResponse = (DossierResultOptionResponse)actual.Data;
            Assert.IsNotNull(actualDossierResultOptionResponse.DocumentOptionResponse);
            Assert.AreEqual(5, actualDossierResultOptionResponse.DocumentOptionResponse.DocumentOptionResponseMetadata.Count);
            var actualFirstDocumentOptionResponse = actualDossierResultOptionResponse.DocumentOptionResponse.DocumentOptionResponseMetadata.First();
            Assert.AreEqual(expectedFirstDocumentOptionResponse.DocumentId, actualFirstDocumentOptionResponse.DocumentId);
            Assert.AreEqual(expectedFirstDocumentOptionResponse.PermalinkUrl, actualFirstDocumentOptionResponse.PermalinkUrl);
            Assert.AreEqual(expectedFirstDocumentOptionResponse.RelatedDossierCount, actualFirstDocumentOptionResponse.RelatedDossierCount);
            Assert.AreEqual(expectedFirstDocumentOptionResponse.ShowInOriginalSource, actualFirstDocumentOptionResponse.ShowInOriginalSource);
            Assert.AreEqual(expectedFirstDocumentOptionResponse.Source, actualFirstDocumentOptionResponse.Source);
            Assert.AreEqual(expectedFirstDocumentOptionResponse.WithoutFallbackUrl, actualFirstDocumentOptionResponse.WithoutFallbackUrl);
            Assert.AreEqual(expectedFirstDocumentOptionResponse.WithoutHighlightingUrl, actualFirstDocumentOptionResponse.WithoutHighlightingUrl);
            Assert.AreEqual(0, actualDossierResultOptionResponse.DocumentOptionResponse.DocumentOptionResponseMetadata.Count(x => x.DocumentId == null));

            Assert.IsNotNull(actualDossierResultOptionResponse.DossierNoteOptionResponse);
            Assert.AreEqual(2, actualDossierResultOptionResponse.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.Count);
            var actualFirstNoteOptionResponse = actualDossierResultOptionResponse.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.First();
            Assert.AreEqual(expectedFirstNoteOptionResponse.DossierNoteId, actualFirstNoteOptionResponse.DossierNoteId);
            Assert.AreEqual(expectedFirstNoteOptionResponse.NoteUrl, actualFirstNoteOptionResponse.NoteUrl);
            Assert.AreEqual(expectedFirstNoteOptionResponse.Status, actualFirstNoteOptionResponse.Status);
            Assert.AreEqual(expectedFirstNoteOptionResponse.UniqueId, actualFirstNoteOptionResponse.UniqueId);
        }

        /// <summary>
        /// Scenario: Test to get the options of sources and notes. 
        /// Expectation: Result should not be null and match with our expectation.
        /// </summary>
        [TestMethod]
        public void GetDossierResultOptionWithSourceAndNotesTest()
        {
            //Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserId = TestUserData.UserId;
            var dossierResultOptionRequest = GetDossierResultOptionRequest(false, true, true);
            var dossierResultOptionResponse = GetDossierResultOptionResponse(false, true, true);
            var expectedFirstSourceOptionResponse = dossierResultOptionResponse.DocumentOptionResponse.DocumentOptionResponseMetadata.First();
            var expectedFirstNoteOptionResponse = dossierResultOptionResponse.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.First();
            MockDossierManagementServiceProxy.Expect(x => x.GetDossierResultOption(null)).Return(dossierResultOptionResponse).IgnoreArguments();

            //Act
            var actual = _target.GetDossierResultOption(dossierResultOptionRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreNotEqual(false, actual.Data);

            var actualDossierResultOptionResponse = (DossierResultOptionResponse)actual.Data;
            Assert.IsNotNull(actualDossierResultOptionResponse.DocumentOptionResponse);
            Assert.AreEqual(0, actualDossierResultOptionResponse.DocumentOptionResponse.DocumentOptionResponseMetadata.Count(x => x.DocumentId != null));
            Assert.AreEqual(5, actualDossierResultOptionResponse.DocumentOptionResponse.DocumentOptionResponseMetadata.Count);
            var actualFirstSourceOptionResponse = actualDossierResultOptionResponse.DocumentOptionResponse.DocumentOptionResponseMetadata.First();
            Assert.AreEqual(expectedFirstSourceOptionResponse.Source, actualFirstSourceOptionResponse.Source);
            Assert.AreEqual(expectedFirstSourceOptionResponse.RelatedDossierCount, actualFirstSourceOptionResponse.RelatedDossierCount);
            Assert.AreEqual(expectedFirstSourceOptionResponse.ShowInOriginalSource, actualFirstSourceOptionResponse.ShowInOriginalSource);
            Assert.IsNull(expectedFirstSourceOptionResponse.DocumentId);
            Assert.IsNull(expectedFirstSourceOptionResponse.PermalinkUrl);
            Assert.IsNull(expectedFirstSourceOptionResponse.WithoutFallbackUrl);
            Assert.IsNull(expectedFirstSourceOptionResponse.WithoutHighlightingUrl);

            Assert.IsNotNull(actualDossierResultOptionResponse.DossierNoteOptionResponse);
            Assert.AreEqual(2, actualDossierResultOptionResponse.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.Count);
            var actualFirstNoteOptionResponse = actualDossierResultOptionResponse.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.First();
            Assert.AreEqual(expectedFirstNoteOptionResponse.DossierNoteId, actualFirstNoteOptionResponse.DossierNoteId);
            Assert.AreEqual(expectedFirstNoteOptionResponse.NoteUrl, actualFirstNoteOptionResponse.NoteUrl);
            Assert.AreEqual(expectedFirstNoteOptionResponse.Status, actualFirstNoteOptionResponse.Status);
            Assert.AreEqual(expectedFirstNoteOptionResponse.UniqueId, actualFirstNoteOptionResponse.UniqueId);
        }

        /// <summary>
        /// Scenario: Test to get the options of notes. 
        /// Expectation: Result should not be null and match with our expectation.
        /// </summary>
        [TestMethod]
        public void GetDossierResultOptionWithNotesTest()
        {
            //Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserId = TestUserData.UserId;
            var dossierResultOptionRequest = GetDossierResultOptionRequest(false, false, true);
            var dossierResultOptionResponse = GetDossierResultOptionResponse(false, false, true);
            dossierResultOptionResponse.DocumentOptionResponse = null;
            var expectedFirstNoteOptionResponse = dossierResultOptionResponse.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.First();
            MockDossierManagementServiceProxy.Expect(x => x.GetDossierResultOption(null)).Return(dossierResultOptionResponse).IgnoreArguments();

            //Act
            var actual = _target.GetDossierResultOption(dossierResultOptionRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreNotEqual(false, actual.Data);

            var actualDossierResultOptionResponse = (DossierResultOptionResponse)actual.Data;
            Assert.IsNull(actualDossierResultOptionResponse.DocumentOptionResponse);
            Assert.IsNotNull(actualDossierResultOptionResponse.DossierNoteOptionResponse);
            Assert.AreEqual(2, actualDossierResultOptionResponse.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.Count);
            var actualFirstNoteOptionResponse = actualDossierResultOptionResponse.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.First();
            Assert.AreEqual(expectedFirstNoteOptionResponse.DossierNoteId, actualFirstNoteOptionResponse.DossierNoteId);
            Assert.AreEqual(expectedFirstNoteOptionResponse.NoteUrl, actualFirstNoteOptionResponse.NoteUrl);
            Assert.AreEqual(expectedFirstNoteOptionResponse.Status, actualFirstNoteOptionResponse.Status);
            Assert.AreEqual(expectedFirstNoteOptionResponse.UniqueId, actualFirstNoteOptionResponse.UniqueId);
        }

        /// <summary>
        /// Scenario: Test to get the options without sources and notes in request. 
        /// Expectation: Result should have only document options.
        /// </summary>
        [TestMethod]
        public void GetDossierResultOptionWithoutNotesTest()
        {
            //Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserId = TestUserData.UserId;
            var dossierResultOptionRequest = GetDossierResultOptionRequest(true);
            var dossierResultOptionResponse = GetDossierResultOptionResponse(true);
            var expectedFirstDocumentOptionResponse = dossierResultOptionResponse.DocumentOptionResponse.DocumentOptionResponseMetadata.First();
            MockDossierManagementServiceProxy.Expect(x => x.GetDossierResultOption(null)).Return(dossierResultOptionResponse).IgnoreArguments();

            //Act
            var actual = _target.GetDossierResultOption(dossierResultOptionRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreNotEqual(false, actual.Data);

            var actualDossierResultOptionResponse = (DossierResultOptionResponse)actual.Data;
            Assert.IsNotNull(actualDossierResultOptionResponse.DocumentOptionResponse);
            Assert.AreEqual(5, actualDossierResultOptionResponse.DocumentOptionResponse.DocumentOptionResponseMetadata.Count);
            var actualFirstDocumentOptionResponse = actualDossierResultOptionResponse.DocumentOptionResponse.DocumentOptionResponseMetadata.First();
            Assert.AreEqual(expectedFirstDocumentOptionResponse.DocumentId, actualFirstDocumentOptionResponse.DocumentId);
            Assert.AreEqual(expectedFirstDocumentOptionResponse.PermalinkUrl, actualFirstDocumentOptionResponse.PermalinkUrl);
            Assert.AreEqual(expectedFirstDocumentOptionResponse.RelatedDossierCount, actualFirstDocumentOptionResponse.RelatedDossierCount);
            Assert.AreEqual(expectedFirstDocumentOptionResponse.ShowInOriginalSource, actualFirstDocumentOptionResponse.ShowInOriginalSource);
            Assert.AreEqual(expectedFirstDocumentOptionResponse.Source, actualFirstDocumentOptionResponse.Source);
            Assert.AreEqual(expectedFirstDocumentOptionResponse.WithoutFallbackUrl, actualFirstDocumentOptionResponse.WithoutFallbackUrl);
            Assert.AreEqual(expectedFirstDocumentOptionResponse.WithoutHighlightingUrl, actualFirstDocumentOptionResponse.WithoutHighlightingUrl);
            Assert.AreEqual(0, actualDossierResultOptionResponse.DocumentOptionResponse.DocumentOptionResponseMetadata.Count(x => x.DocumentId == null));
            Assert.IsNull(actualDossierResultOptionResponse.DossierNoteOptionResponse);
        }

        /// <summary>
        /// Scenario: User clicks on unassigned subdossier preview icon in header part
        /// Expectation: Unassigned subdossier preview with details should appear
        /// </summary>
        [TestMethod]
        public void GetUnassignedSubDossierPreviewTest()
        {
            // Arrange
            const int selectedDossierId = 838;
            const int subDossierDoucmentId = -1;
            var hash = DataValidator.GetHash("838");
            const string expectedDossierPermalinkUrl = "Dossiers/838?subdossierid=-1";

            // Act
            var actual = _target.GetUnassignedSubDossierPreview(subDossierDoucmentId, selectedDossierId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonToken = actual.Parse();
            var model = jsonToken.GetObject<SubDossierPreviewResponseViewModel>("response");
            Assert.AreEqual(selectedDossierId, model.DossierId);
            Assert.AreEqual(subDossierDoucmentId, model.SubDossierId);
            Assert.AreEqual(expectedDossierPermalinkUrl, model.PermalinkUrl);
        }

        /// <summary>
        /// Scenario: User clicks on unassigned sub dossier preview icon in header part with invalid hash
        /// Expectation: Bad request message should appear
        /// </summary>
        [TestMethod]
        public void GetUnassignedSubDossierPreviewWithInvalidHashTest()
        {
            // Arrange
            const int selectedDossierId = 838;
            const int subDossierDoucmentId = -1;
            var hash = DataValidator.GetHash("111");

            // Act
            var actual = _target.GetUnassignedSubDossierPreview(subDossierDoucmentId, selectedDossierId, hash) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User save dossier note with invalid model data.
        /// Expectation: Bad request message should appear
        /// </summary>
        [TestMethod]
        public void SaveDossierNoteInvalidModelTest()
        {
            // Arrange
            _target.ModelState.AddModelError("Title", @"invalid title");
            var dossierNoteViewModel = new DossierNoteViewModel
            {
                Title = "",
                DossierId = 1
            };

            // Act
            var actual = _target.SaveDossierNote(dossierNoteViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User save dossier note with invalid data.
        /// Expectation: Bad request message should appear
        /// </summary>
        [TestMethod]
        public void SaveDossierNoteInvalidDataTest()
        {
            // Arrange
            var dossierNoteViewModel = new DossierNoteViewModel
            {
                Title = "title1",
                Url = "//demo"
            };

            // Act
            var actual = _target.SaveDossierNote(dossierNoteViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User save dossier note with invalid publication date.
        /// Expectation: Actual values should return success value as false.
        /// </summary>
        [TestMethod]
        public void SaveDossierNoteWithInvalidPublicationDateTest()
        {
            // Arrange
            var dossierNoteViewModel = TestData.DossierNoteViewModel;
            dossierNoteViewModel.PublicationDate = "01/01/2016";

            // Act
            var actual = _target.SaveDossierNote(dossierNoteViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data);
            var dossierNoteResponseViewModel = actual.Data as DossierNoteResponseViewModel;
            Assert.IsNotNull(dossierNoteResponseViewModel);
            Assert.AreEqual(false, dossierNoteResponseViewModel.IsSuccess);
            Assert.AreEqual(true, dossierNoteResponseViewModel.IsInvalidDate);
        }

        /// <summary>
        /// Scenario: User save dossier note with valid data.
        /// Expectation: Actual values should return success value as true.
        /// </summary>
        [TestMethod]
        public void SaveDossierNoteTest()
        {
            // Arrange
            SessionManager.CompanyId = 2;
            SessionManager.UserId = 1002;
            SessionManager.CompanyName = "GWN";
            SessionManager.UserEmailAddress = TestUserData.Email;
            var response = new SaveDossierNoteResponse { Status = "SUCCESS", NoteId = 3357 };
            var dossierNoteViewModel = TestData.DossierNoteViewModel;
            dossierNoteViewModel.Url = "\\demo";
            MockNoteServiceProxy.Expect(x => x.SaveDossierNote(null)).Return(response).IgnoreArguments();
            string noteIdHash = DataValidator.GetHash(TestData.DossierNoteViewModel.NoteId.Value.ToString(CultureInfo.InvariantCulture));

            // Act
            var actual = _target.SaveDossierNote(dossierNoteViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data);
            var dossierNoteResponseViewModel = actual.Data as DossierNoteResponseViewModel;
            Assert.IsNotNull(dossierNoteResponseViewModel);
            Assert.AreEqual(true, dossierNoteResponseViewModel.IsSuccess);
            Assert.AreEqual(noteIdHash, dossierNoteResponseViewModel.SaveDossierNoteResponse.Hash);
        }

        /// <summary>
        /// Scenario: User save dossier note with valid publication date.
        /// Expectation: Method should return success value as true.
        /// </summary>
        [TestMethod]
        public void SaveDossierNoteWithValidPublicationDateTest()
        {
            // Arrange
            SessionManager.CompanyId = 2;
            SessionManager.UserId = 1002;
            SessionManager.CompanyName = "GWN";
            SessionManager.UserEmailAddress = TestUserData.Email;
            var dossierNoteViewModel = TestData.DossierNoteViewModel;
            dossierNoteViewModel.Url = "";
            dossierNoteViewModel.PublicationDate = "11-02-2010";
            var response = new SaveDossierNoteResponse { Status = "SUCCESS" };
            MockNoteServiceProxy.Expect(x => x.SaveDossierNote(null)).Return(response).IgnoreArguments();

            // Act
            var actual = _target.SaveDossierNote(dossierNoteViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            var dossierNoteResponseViewModel = actual.Data as DossierNoteResponseViewModel;
            Assert.IsNotNull(dossierNoteResponseViewModel);
            Assert.AreEqual(true, dossierNoteResponseViewModel.IsSuccess);
        }

        /// <summary>
        /// Scenario: User save dossier note with valid data when time out occured.
        /// Expectation: Method should return resonse as time out.
        /// </summary>
        [TestMethod]
        public void SaveDossierNoteForTimeoutExceptionTest()
        {
            // Arrange
            SessionManager.CompanyId = 23;
            SessionManager.UserId = 1022;
            SessionManager.CompanyName = "GWN1";
            SessionManager.UserEmailAddress = TestUserData.Email;
            var dossierNoteViewModel = TestData.DossierNoteViewModel;
            dossierNoteViewModel.Url = "\\demo";
            MockNoteServiceProxy.Expect(x => x.SaveDossierNote(null)).Throw(new HttpException("the operation has timed out")).IgnoreArguments();
            MockLoggingManager.Expect(x => x.LogException(null, null)).IgnoreArguments();

            // Act
            var actual = _target.SaveDossierNote(dossierNoteViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data);
            var dossierNoteResponseViewModel = actual.Data as DossierNoteResponseViewModel;
            Assert.IsNotNull(dossierNoteResponseViewModel);
            Assert.AreEqual(false, dossierNoteResponseViewModel.IsSuccess);
            Assert.AreEqual(true, dossierNoteResponseViewModel.IsTimeout);
        }

        /// <summary>
        /// Scenario: User save dossier note when exception comes.
        /// Expectation: Method should return failure in status.
        /// </summary>
        [TestMethod]
        public void SaveDossierNoteForGeneralExceptionTest()
        {
            // Arrange
            SessionManager.CompanyId = 25;
            SessionManager.UserId = 1222;
            SessionManager.CompanyName = "GWN1";
            SessionManager.UserEmailAddress = TestUserData.Email;
            var dossierNoteViewModel = TestData.DossierNoteViewModel;
            dossierNoteViewModel.Url = "\\demo";
            MockNoteServiceProxy.Expect(x => x.SaveDossierNote(null)).Throw(new HttpException("invalid data")).IgnoreArguments();
            MockLoggingManager.Expect(x => x.LogException(null, null)).IgnoreArguments();

            // Act
            var actual = _target.SaveDossierNote(dossierNoteViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data);
            var dossierNoteResponseViewModel = actual.Data as DossierNoteResponseViewModel;
            Assert.IsNotNull(dossierNoteResponseViewModel);
            Assert.AreEqual(false, dossierNoteResponseViewModel.IsSuccess);
        }

        /// <summary>
        /// Scenario: When user wants to link alert to dossier from dossier list page.
        /// Expectation: Method should return successs in status and gets already linked alerts and alert list.
        /// </summary>
        [TestMethod]
        public void LoadLinkAlertToDossierTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            var dossierAlertMappingInformationResponse = DossierAlertMappingInformationResponse;
            dossierAlertMappingInformationResponse.DossierName = "New Dossier";
            var requestData = new DossierAlertMappingInformationRequest
            {
                DossierId = LinkedAlertToDossierViewModel.DossierId,
                UserId = TestUserData.UserId
            };
            MockAlertServiceProxy.Expect(x => x.GetDossierAlertMapping(requestData)).Return(dossierAlertMappingInformationResponse).IgnoreArguments();
            const int expectedLinkedAlertId = 2;

            //Act
            var actual = _target.LoadLinkAlertToDossier(LinkedAlertToDossierViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var linkAlertDossierViewModel = actual.Model as LinkAlertDossierViewModel;
            Assert.IsNotNull(linkAlertDossierViewModel, "View model should not be null");
            Assert.AreEqual(5, linkAlertDossierViewModel.AlertList.Count);
            Assert.IsNotNull(linkAlertDossierViewModel.LinkedAlerts, "Linked alert should not be null");
            Assert.AreEqual(1, linkAlertDossierViewModel.LinkedAlerts.Count);
            Assert.AreEqual(expectedLinkedAlertId, linkAlertDossierViewModel.LinkedAlerts.First().AlertId);
        }

        /// <summary>
        /// Scenario: When user open linked alert newsletter ligthbox.
        /// Expectation: Method should return successs in status.
        /// </summary>
        [TestMethod]
        public void LoadLinkAlertToSubDossierTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            var requestData = new DossierAlertMappingInformationRequest
            {
                DossierId = LinkAlertDossierViewModel.DossierId,
                SubDossierId = LinkAlertDossierViewModel.SubDossierId,
                UserId = TestUserData.UserId
            };
            MockAlertServiceProxy.Expect(x => x.GetDossierAlertMapping(requestData)).Return(DossierAlertMappingInformationResponse).IgnoreArguments();

            //Act
            var actual = _target.LoadLinkAlertToDossier(LinkedAlertToSubDossierViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as LinkAlertDossierViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
        }

        /// <summary>
        /// Scenario: When user open linked alert newsletter ligthbox.
        /// Expectation: Method should return bad request in status.
        /// </summary>
        [TestMethod]
        public void LoadLinkAlertToSubDossierHashTest()
        {
            // Act
            var actual = _target.LoadLinkAlertToDossier(LinkAlertDossierViewModelInvalidHash) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user open linked alert  newsletter ligthbox.
        /// Expectation: Method should return error in status.
        /// </summary>
        [TestMethod]
        public void LoadLinkAlertToSubDossierAlreadyMappedUserTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            var requestData = new DossierAlertMappingInformationRequest
            {
                DossierId = LinkAlertDossierViewModel.DossierId,
                SubDossierId = LinkAlertDossierViewModel.SubDossierId,
                UserId = TestUserData.UserId
            };
            MockAlertServiceProxy.Expect(x => x.GetDossierAlertMapping(requestData)).Return(DossierAlertMappingInformationResponseAlreadyMappedUser).IgnoreArguments();

            //Act
            var actual = _target.LoadLinkAlertToDossier(LinkedAlertToSubDossierViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as LinkAlertDossierViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
        }

        /// <summary>
        /// Scenario: When user click on save button linked alert newsletter ligthbox.
        /// Expectation: Method should return success in status.
        /// </summary>
        [TestMethod]
        public void SaveLinkAlertToSubDossierTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            var requestData = new DossierAlertMappingRequest
            {
                MappedBy = TestUserData.UserId,
                DossierId = LinkAlertDossierViewModel.DossierId,
                SubDossierId = LinkAlertDossierViewModel.SubDossierId,
                DossierDocumentId = 1
            };
            requestData.LinkedAlerts.AddRange(ResponseLinkedAlerts);
            MockAlertServiceProxy.Expect(x => x.SaveDossierAlertMapping(requestData)).Return(DossierAlertMappingResponse).IgnoreArguments();

            //Act
            var actual = _target.SaveLinkAlertToDossier(LinkAlertDossierViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonToken = actual.Parse();
            var model = jsonToken.GetObject<DossierAlertMappingResponse>("response");
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Success, model.Status);
        }

        /// <summary>
        /// Scenario: When user click on save button linked alert newsletter ligthbox.
        /// Expectation: Method should return error message.
        /// </summary>
        [TestMethod]
        public void SaveLinkAlertToSubDossierWithNoAccessTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            var requestData = new DossierAlertMappingRequest
            {
                MappedBy = TestUserData.UserId,
                DossierId = LinkAlertDossierViewModel.DossierId,
                SubDossierId = LinkAlertDossierViewModel.SubDossierId,
                DossierDocumentId = 1
            };
            requestData.LinkedAlerts.AddRange(ResponseLinkedAlerts);
            MockAlertServiceProxy.Expect(x => x.SaveDossierAlertMapping(requestData)).Return(DossierAlertMappingResponseNoAccess).IgnoreArguments();

            //Act
            var actual = _target.SaveLinkAlertToDossier(LinkAlertDossierViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonToken = actual.Parse();
            var model = jsonToken.GetObject<LinkAlertDossierViewModel>("response");
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(TextResources.InvalidData, model.FrontEndActionMessageViewModel.Message);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: When user click on save button  linked alert newsletter ligthbox.
        /// Expectation: Method should return badrequest in status.
        /// </summary>
        [TestMethod]
        public void SaveLinkAlertToSubDossierHashTest()
        {
            // Act
            var actual = _target.SaveLinkAlertToDossier(LinkAlertDossierViewModelInvalidHash) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user click on save button  linked alert newsletter ligthbox.
        /// Expectation: Method should return badrequest in status.
        /// </summary>
        [TestMethod]
        public void SaveLinkAlertToSubDossierInvalidResponseTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            var requestData = new DossierAlertMappingRequest
            {
                MappedBy = TestUserData.UserId,
                DossierId = LinkAlertDossierViewModel.DossierId,
                SubDossierId = LinkAlertDossierViewModel.SubDossierId,
                DossierDocumentId = 1
            };
            MockAlertServiceProxy.Expect(x => x.SaveDossierAlertMapping(requestData)).Return(DossierAlertMappingResponseInvalid).IgnoreArguments();

            // Act
            var actual = _target.SaveLinkAlertToDossier(LinkAlertDossierViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user click on save button  linked alert newsletter ligthbox.
        /// Expectation: Method should return error in status.
        /// </summary>
        [TestMethod]
        public void SaveLinkAlertToSubDossierAlreadyMappedUserTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            var requestData = new DossierAlertMappingRequest
            {
                MappedBy = TestUserData.UserId,
                DossierId = LinkAlertDossierViewModel.DossierId,
                SubDossierId = LinkAlertDossierViewModel.SubDossierId,
                DossierDocumentId = 1
            };
            requestData.LinkedAlerts.AddRange(ResponseLinkedAlerts);
            MockAlertServiceProxy.Expect(x => x.SaveDossierAlertMapping(requestData)).Return(DossierAlertMappingResponseAlreadyMapped).IgnoreArguments();

            //Act
            var actual = _target.SaveLinkAlertToDossier(LinkAlertDossierViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonToken = actual.Parse();
            var model = jsonToken.GetObject<LinkAlertDossierViewModel>("response");
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(TextResources.LinkAlertSubDossierSubDossierCannotBeLinkedToAlert, model.FrontEndActionMessageViewModel.Message);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: When user click on save button  linked alert newsletter ligthbox.
        /// Expectation: Method should return badrequest in status.
        /// </summary>
        [TestMethod]
        public void SaveLinkAlertToDossierTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            var response = new DossierAlertMappingResponse()
            {
                Status = ResponseStatus.NotFound,
                DocumentData = null
            };
            var requestData = new DossierAlertMappingRequest
            {
                MappedBy = TestUserData.UserId,
                DossierId = LinkAlertDossierViewModel.DossierId,
                SubDossierId = LinkAlertDossierViewModel.SubDossierId,
                DossierDocumentId = 1
            };
            MockAlertServiceProxy.Expect(x => x.SaveDossierAlertMapping(requestData)).Return(response).IgnoreArguments();

            // Act
            var actual = _target.SaveLinkAlertToDossier(LinkAlertDossierViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user want to move the sub dossier to another dossier with invalid hash key w.r.t dossier id
        /// Expectation: Result should not be null and returns BadRequest (400) as message
        /// </summary>
        [TestMethod]
        public void SaveMoveSubDossierBadRequestTest()
        {
            //Arrange
            const long dossierId = 4346;
            var hashValue = DataValidator.GetHash("4347");
            var moveSubDossierRequest = new MoveSubDossierRequest
            {
                DossierDocumentId = 11063,
                DossierId = dossierId,
                IsReorderSubDossier = false,
                ParentDossierDocumentId = 11048,
                Position = "last",
                ReferenceId = 11048,
                UserId = 114754
            };

            //Act
            var actual = _target.SaveMoveSubDossier(moveSubDossierRequest, hashValue) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user want to move the sub dossier to another dossier consisting the same name dossier as that of dossier to be moved
        /// Expectation: Result should not be null and returns false as success
        /// </summary>
        [TestMethod]
        public void SaveMoveSubDossierDuplicateTest()
        {
            //Arrange
            const long dossierId = 4346;
            var hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));
            var moveSubDossierRequest = new MoveSubDossierRequest
            {
                DossierDocumentId = 11063,
                DossierId = dossierId,
                IsReorderSubDossier = false,
                ParentDossierDocumentId = 11048,
                Position = "last",
                ReferenceId = 11048,
                UserId = 114754
            };
            MockSubDossierServiceProxy.Expect(x => x.MoveSubDossier(moveSubDossierRequest)).Return(ResponseStatus.DuplicateDossierName).IgnoreArguments();

            //Act
            var actual = _target.SaveMoveSubDossier(moveSubDossierRequest, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
            Assert.AreEqual(false, jsonToken.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, jsonToken.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: When user want to move the sub dossier to another dossier when model state is invalid.
        /// Expectation: Result should not be null and returns false as success
        /// </summary>
        [TestMethod]
        public void SaveMoveSubDossierModelInvalidTest()
        {
            //Arrange
            var hash = DataValidator.GetHash(4346.ToString(CultureInfo.InvariantCulture));
            var moveSubDossierRequest = new MoveSubDossierRequest
            {
                DossierId = -1,
                DossierDocumentId = 11063,
            };

            //Act
            var actual = _target.SaveMoveSubDossier(moveSubDossierRequest, hash) as JsonResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user want to move the sub dossier to another dossier when model state is invalid.
        /// Expectation: Result should not be null and returns false as success
        /// </summary>
        [TestMethod]
        public void SaveMoveSubDossierForSuccessResponseTest()
        {
            //Arrange
            const long dossierId = 4346;
            var hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));
            var moveSubDossierRequest = new MoveSubDossierRequest
            {
                DossierDocumentId = 11063,
                DossierId = dossierId,
                IsReorderSubDossier = false,
                ParentDossierDocumentId = 11048,
                Position = "last",
                ReferenceId = 11048,
                UserId = 114754
            };
            MockSubDossierServiceProxy.Expect(x => x.MoveSubDossier(moveSubDossierRequest)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveMoveSubDossier(moveSubDossierRequest, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.AreEqual(false, jsonToken.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(true, jsonToken.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: When user want save sub dossier and hash value of given dossier id doesn't match with the given hash value
        /// Expectation: Result should not be null and returns BadRequest 400 as a message
        /// </summary>
        [TestMethod]
        public void LoadSaveSubDossierBadRequestTest()
        {
            //Arrange
            const long dossierId = 4346;
            const long dossierDocumentId = 114754;
            var hashValue = DataValidator.GetHash("4347");

            //Act
            var actual = _target.LoadSaveSubDossier(true, dossierId, null, dossierDocumentId, hashValue) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user want save new sub dossier 
        /// Expectation: Result should not be null and redirect to partial view SaveSubDossier
        /// </summary>
        [TestMethod]
        public void LoadSaveSubDossierForAddSuccessTest()
        {
            //Arrange
            const long dossierId = 4346;
            const long dossierDocumentId = 114754;
            const bool isOpenInAddMode = true;
            var hashValue = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));

            //Act
            var actual = _target.LoadSaveSubDossier(isOpenInAddMode, dossierId, null, dossierDocumentId, hashValue) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as SubDossierViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(dossierId, viewModel.DossierId);
            Assert.AreEqual(isOpenInAddMode, viewModel.IsOpenInAddMode);
            Assert.AreEqual(0, viewModel.SubDossierId);
            Assert.AreEqual(dossierDocumentId, viewModel.DossierDocId);
        }

        /// <summary>
        /// Scenario: When user want edit sub dossier 
        /// Expectation: Result should not be null and redirect to partial view SaveSubDossier
        /// </summary>
        [TestMethod]
        public void LoadSaveSubDossierForEditSuccessTest()
        {
            //Arrange
            const long dossierId = 4366;
            const long dossierDocumentId = 114754;
            const bool isOpenInAddMode = false;
            SessionManager.UserId = TestUserData.UserId;
            const int userId = TestUserData.UserId;
            const string subDossiername = "Sub Dossier 1";
            const long subDossierId = 11036;
            var hashValue = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));
            MockSubDossierServiceProxy.Expect(x => x.GetSubDossierName(subDossierId, dossierId, userId)).Return(subDossiername).IgnoreArguments();

            //Act
            var actual = _target.LoadSaveSubDossier(isOpenInAddMode, dossierId, subDossierId, dossierDocumentId, hashValue) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as SubDossierViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(dossierId, viewModel.DossierId);
            Assert.AreEqual(isOpenInAddMode, viewModel.IsOpenInAddMode);
            Assert.AreEqual(subDossierId, viewModel.SubDossierId);
            Assert.AreEqual(dossierDocumentId, viewModel.DossierDocId);
            Assert.AreEqual(subDossiername, viewModel.SubDossierName);
        }

        /// <summary>
        /// Scenario: When user want edit sub dossier and user don't have access to that sub dossier 
        /// Expectation: Result should not be null and returns the BadRequest as message
        /// </summary>
        [TestMethod]
        public void LoadSaveSubDossierForEditBadRequestTest()
        {
            //Arrange
            const long dossierId = 4366;
            const long dossierDocumentId = 114754;
            const bool isOpenInAddMode = false;
            SessionManager.UserId = TestUserData.UserId;
            const int userId = TestUserData.UserId;
            const long subDossierId = 11036;
            var hashValue = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));
            MockSubDossierServiceProxy.Expect(x => x.GetSubDossierName(subDossierId, dossierId, userId)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.LoadSaveSubDossier(isOpenInAddMode, dossierId, subDossierId, dossierDocumentId, hashValue) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user want to save new sub dossier to dossier consisting the same name dossier 
        /// Expectation: Result should not be null and returns false as success
        /// </summary>
        [TestMethod]
        public void SaveSubDossierCreateDuplicateDossierTest()
        {
            //Arrange
            const long dossierId = 4346;
            var hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));
            var subDossierViewModel = new SubDossierViewModel { DossierId = dossierId, DossierDocId = 11036, Hash = hash, IsOpenInAddMode = true, SubDossierId = 0, SubDossierName = "Sub Dossier 1" };
            var createSubDossierRequest = new CreateSubDossierRequest
            {
                DossierId = dossierId,
                ParentDossierDocumentId = 0,
                SubDossierName = "Sub Dossier 1",
                CompanyId = TestUserData.CompanyId,
                UserId = TestUserData.UserId
            };
            var createSubDossierResponse = new CreateSubDossierResponse { Status = ResponseStatus.DuplicateDossierName };
            MockSubDossierServiceProxy.Expect(x => x.CreateSubDossier(createSubDossierRequest)).Return(createSubDossierResponse).IgnoreArguments();

            //Act
            var actual = _target.SaveSubDossier(subDossierViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
            Assert.AreEqual(false, jsonToken.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, jsonToken.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: When user want to save new sub dossier to dossier consisting the same name dossier 
        /// Expectation: Result should not be null and returns status as success
        /// </summary>
        [TestMethod]
        public void SaveSubDossierCreateDossierSuccessTest()
        {
            //Arrange
            const long dossierId = 4346;
            var hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));
            var subDossierViewModel = new SubDossierViewModel { DossierId = dossierId, DossierDocId = 11036, Hash = hash, IsOpenInAddMode = true, SubDossierId = 0, SubDossierName = "Sub Dossier 1" };
            var createSubDossierRequest = new CreateSubDossierRequest
            {
                DossierId = dossierId,
                ParentDossierDocumentId = 0,
                SubDossierName = "Sub Dossier 1",
                CompanyId = TestUserData.CompanyId,
                UserId = TestUserData.UserId
            };
            var createSubDossierResponse = new CreateSubDossierResponse { Status = ResponseStatus.Success };
            MockSubDossierServiceProxy.Expect(x => x.CreateSubDossier(createSubDossierRequest)).Return(createSubDossierResponse).IgnoreArguments();

            //Act
            var actual = _target.SaveSubDossier(subDossierViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.AreEqual(false, jsonToken.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(true, jsonToken.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: When user want to edit/rename sub dossier to dossier consisting the same name dossier 
        /// Expectation: Result should not be null and returns false as success
        /// </summary>
        [TestMethod]
        public void SaveSubDossierEditDuplicateDossierTest()
        {
            //Arrange
            const long dossierId = 4346;
            var hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));
            var subDossierViewModel = new SubDossierViewModel { DossierId = dossierId, DossierDocId = 11036, Hash = hash, IsOpenInAddMode = false, SubDossierId = 0, SubDossierName = "Sub Dossier 1" };
            var renameSubDossierRequest = new RenameSubDossierRequest
            {
                DossierId = dossierId,
                Name = "Sub Dossier 1",
                DossierDocumentId = 113064,
                CompanyId = TestUserData.CompanyId,
                UserId = TestUserData.UserId
            };
            var renameSubDossierResponse = new RenameSubDossierResponse { Status = ResponseStatus.DuplicateDossierName };
            MockSubDossierServiceProxy.Expect(x => x.RenameSubDossier(renameSubDossierRequest)).Return(renameSubDossierResponse).IgnoreArguments();

            //Act
            var actual = _target.SaveSubDossier(subDossierViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
            Assert.AreEqual(false, jsonToken.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, jsonToken.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: When user want to edit/rename sub dossier with success response
        /// Expectation: Result should not be null and returns as success
        /// </summary>
        [TestMethod]
        public void SaveSubDossierEditDossierSuccessTest()
        {
            //Arrange
            const long dossierId = 4346;
            var hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));
            var subDossierViewModel = new SubDossierViewModel { DossierId = dossierId, DossierDocId = 11036, Hash = hash, IsOpenInAddMode = false, SubDossierId = 0, SubDossierName = "Sub Dossier 1" };
            var renameSubDossierRequest = new RenameSubDossierRequest
            {
                DossierId = dossierId,
                Name = "Sub Dossier 1",
                DossierDocumentId = 113064,
                CompanyId = TestUserData.CompanyId,
                UserId = TestUserData.UserId
            };
            var renameSubDossierResponse = new RenameSubDossierResponse { Status = ResponseStatus.Success };
            MockSubDossierServiceProxy.Expect(x => x.RenameSubDossier(renameSubDossierRequest)).Return(renameSubDossierResponse).IgnoreArguments();

            //Act
            var actual = _target.SaveSubDossier(subDossierViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.AreEqual(false, jsonToken.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(true, jsonToken.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: When user want to save sub dossier with null data
        /// Expectation: Result should not be null and returns false as success
        /// </summary>
        [TestMethod]
        public void SaveSubDossierWithNullDataTest()
        {
            //Act
            var actual = _target.SaveSubDossier(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
            Assert.AreEqual(false, jsonToken.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, jsonToken.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: When user wants to sub dossier under another sub dossier
        /// Expectation: Result should not be null and returns true as success and appropriate response
        /// </summary>
        [TestMethod]
        public void GetSubDossierDetailsForMoveSuccessTest()
        {
            //Arrange
            const long dossierId = 4866;
            const long subDossierId = 110675;
            var hashValue = DataValidator.GetHash("4866");
            var subDossierDetailsForMoveResponse = new SubDossierDetailsForMoveResponse
            {
                SubDossierDepth = 1,
                SubDossierList = new List<SubDossierData>
                {
                    new SubDossierData { Id = 1871, SubDossierDocumentId = 110360, SubDossierLevel = 1, SubDossierTitle = "Sub Dossier 2" },
                    new SubDossierData { Id = 1872, SubDossierDocumentId = 110361, SubDossierLevel = 1, SubDossierTitle = "Sub Dossier 3" },
                    new SubDossierData { Id = 1873, SubDossierDocumentId = 110362, SubDossierLevel = 1, SubDossierTitle = "Sub Dossier 4" }
                }
            };
            MockSubDossierServiceProxy.Expect(x => x.GetSubDossierDetailsForMove(dossierId, subDossierId)).Return(subDossierDetailsForMoveResponse).IgnoreArguments();

            //Act
            var actual = _target.GetSubDossierDetailsForMove(dossierId, subDossierId, hashValue) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            var viewModel = actual.GetObject<SubDossierDetailsForMoveResponse>("response");
            Assert.AreEqual(subDossierDetailsForMoveResponse.SubDossierDepth, viewModel.SubDossierDepth);
            Assert.AreEqual(subDossierDetailsForMoveResponse.SubDossierList.Count, viewModel.SubDossierList.Count);
            Assert.AreEqual(subDossierDetailsForMoveResponse.SubDossierList.ElementAt(0).Id, viewModel.SubDossierList.ElementAt(0).Id);
            Assert.AreEqual(subDossierDetailsForMoveResponse.SubDossierList.ElementAt(0).SubDossierDocumentId, viewModel.SubDossierList.ElementAt(0).SubDossierDocumentId);
            Assert.AreEqual(subDossierDetailsForMoveResponse.SubDossierList.ElementAt(0).SubDossierLevel, viewModel.SubDossierList.ElementAt(0).SubDossierLevel);
            Assert.AreEqual(subDossierDetailsForMoveResponse.SubDossierList.ElementAt(0).SubDossierTitle, viewModel.SubDossierList.ElementAt(0).SubDossierTitle);
        }

        /// <summary>
        /// Scenario: When user open the dossier or sub dossier
        /// Expectation: Result should not be null and returns false as success 
        /// </summary>
        [TestMethod]
        public void GetPendingDocumentsFailTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            const long dossierId = 0;

            //Act
            var actual = _target.GetPendingDocuments(dossierId, DossierSortOrder.DateAddedDesc) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: When user open the dossier or sub dossier
        /// Expectation: Result should not be null and returns true as success and pending notes.
        /// </summary>
        [TestMethod]
        public void GetPendingDocumentsSuccessTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            const long dossierId = 7894;
            var pendingDocuments = new List<LI.Model.BusinessModel.SearchV2.Document>
            {
                new LI.Model.BusinessModel.SearchV2.Document { Id = "11", Title = "Note 1", DisplayTitle = "Note 1", DisplaySubtitle = "Sub note 1" },
                new LI.Model.BusinessModel.SearchV2.Document { Id = "12", Title = "Note 2", DisplayTitle = "Note 2", DisplaySubtitle = "Sub note 2" },
                new LI.Model.BusinessModel.SearchV2.Document { Id = "13", Title = "Note 3", DisplayTitle = "Note 3", DisplaySubtitle = "Sub note 3"  },
                new LI.Model.BusinessModel.SearchV2.Document { Id = "14", Title = "Note 4", DisplayTitle = "Note 4", DisplaySubtitle = "Sub note 4"  }
            };
            _mockDossierSearchServiceProxy.Expect(x => x.GetPendingDocuments(dossierId, TestUserData.UserId)).Return(pendingDocuments).IgnoreArguments();

            //Act
            var actual = _target.GetPendingDocuments(dossierId, TextSearchSortOrder.RelevanceDesc) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as ICollection<LI.Model.BusinessModel.SearchV2.Document>;
            Assert.IsNotNull(response);
            Assert.AreEqual(pendingDocuments.Count, response.Count);
            Assert.AreEqual(pendingDocuments.ElementAt(2).Id, response.ElementAt(2).Id);
            Assert.AreEqual(pendingDocuments.ElementAt(2).Title, response.ElementAt(2).Title);
            Assert.AreEqual(pendingDocuments.ElementAt(2).DisplayTitle, response.ElementAt(2).DisplayTitle);
            Assert.AreEqual(pendingDocuments.ElementAt(2).DisplaySubtitle, response.ElementAt(2).DisplaySubtitle);
        }

        /// <summary>
        /// Scenario: When user wants to move sub dossier to another sub dossier
        /// Expectation: Result should not be null and returns BadRequest (400) as a message
        /// </summary>
        [TestMethod]
        public void MoveToSubDossierBadRequestTest()
        {
            //Act
            var actual = _target.MoveToSubDossier(null, string.Empty) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user wants to move sub dossier to another sub dossier
        /// Expectation: Result should not be null and returns success as true in json format
        /// </summary>
        [TestMethod]
        public void MoveToSubDossierSuccessTest()
        {
            //Arrange
            var moveDossierDocumentRequest = new MoveDossierDocumentRequest { DossierId = 4347, DocumentId = "11066", IsTopLevel = false, UserId = TestUserData.UserId, SubDossierDocumentId = 11045 };
            MockDossierManagementServiceProxy.Expect(x => x.MoveToSubDossier(moveDossierDocumentRequest)).Return(true).IgnoreArguments();
            var hashValue = DataValidator.GetHash(moveDossierDocumentRequest.DossierId.ToString(CultureInfo.InvariantCulture));

            //Act
            var actual = _target.MoveToSubDossier(moveDossierDocumentRequest, hashValue) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: When user wants to reorder the sub dossier and hashvalue doesnot match with the corresponding dossier id.
        /// Expectation: Result should not be null and returns BadRequest as message
        /// </summary>
        [TestMethod]
        public void ReorderSubDossierBadRequestTest()
        {
            //Arrange
            var hashValue = DataValidator.GetHash("2688");
            var moveSubDossierRequest = new MoveSubDossierRequest { DossierId = 2689, DossierDocumentId = 110365, IsReorderSubDossier = true, ParentDossierDocumentId = 11475, Position = "last", ReferenceId = 11475, UserId = TestUserData.UserId };

            //Act
            var actual = _target.ReorderSubDossier(moveSubDossierRequest, hashValue) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user wants to reorder the sub dossier 
        /// Expectation: Result should not be null and returns true as success
        /// </summary>
        [TestMethod]
        public void ReorderSubDossierSuccessTest()
        {
            //Arrange
            var moveSubDossierRequest = new MoveSubDossierRequest { DossierId = 2689, DossierDocumentId = 110365, IsReorderSubDossier = true, ParentDossierDocumentId = 11475, Position = "last", ReferenceId = 11475, UserId = TestUserData.UserId };
            var hashValue = DataValidator.GetHash(moveSubDossierRequest.DossierId.ToString(CultureInfo.InvariantCulture));
            MockSubDossierServiceProxy.Expect(x => x.MoveSubDossier(moveSubDossierRequest)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.ReorderSubDossier(moveSubDossierRequest, hashValue) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: When user wants to reorder the sub dossier for empty model
        /// Expectation: Result should not be null and returns false as success
        /// </summary>
        [TestMethod]
        public void ReorderSubDossierForEmptyModelTest()
        {
            //Arrange
            var moveSubDossierRequest = new MoveSubDossierRequest { DossierId = 2689, DossierDocumentId = 110365, IsReorderSubDossier = true, ParentDossierDocumentId = 11475, Position = "last", ReferenceId = 110365, UserId = TestUserData.UserId };
            var hashValue = DataValidator.GetHash(moveSubDossierRequest.DossierId.ToString(CultureInfo.InvariantCulture));

            //Act
            var actual = _target.ReorderSubDossier(moveSubDossierRequest, hashValue) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
        }

        /// <summary>
        /// Scenario: When user wants to reorder the sub dossier 
        /// Expectation: Result should not be null and returns false as success
        /// </summary>
        [TestMethod]
        public void ReorderSubDossierForNotSuccessTest()
        {
            //Arrange
            var moveSubDossierRequest = new MoveSubDossierRequest { DossierId = 2689, DossierDocumentId = 110365, IsReorderSubDossier = true, ParentDossierDocumentId = 11475, Position = "last", ReferenceId = 11475, UserId = TestUserData.UserId };
            var hashValue = DataValidator.GetHash(moveSubDossierRequest.DossierId.ToString(CultureInfo.InvariantCulture));
            MockSubDossierServiceProxy.Expect(x => x.MoveSubDossier(moveSubDossierRequest)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.ReorderSubDossier(moveSubDossierRequest, hashValue) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user wants to attach note to document but hash value doesnot match with the given hash value of given dossier id
        /// Expectation: Result should not be null and returns badrequest as message
        /// </summary>
        [TestMethod]
        public void AttachNoteToDocumentBadRequestTest()
        {
            //Arrange
            const int dossierId = 4345;
            const int noteId = 454;
            const string documentId = "11457";
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserId = TestUserData.UserId;
            var hashValue = DataValidator.GetHash("4346");

            //Act
            var actual = _target.AttachNoteToDocument(dossierId, noteId, documentId, hashValue) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user wants to attach note to document but Session doesnot contain Userid or Company id
        /// Expectation: Result should not be null and returns false as success
        /// </summary>
        [TestMethod]
        public void AttachNoteToDocumentFailedTest()
        {
            //Arrange
            const int dossierId = 4345;
            const int noteId = 454;
            const string documentId = "11457";
            var hashValue = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));

            //Act
            var actual = _target.AttachNoteToDocument(dossierId, noteId, documentId, hashValue) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: When user wants to attach note to document 
        /// Expectation: Result should not be null and returns true as success
        /// </summary>
        [TestMethod]
        public void AttachNoteToDocumentSuccessTest()
        {
            //Arrange
            const int dossierId = 4345;
            const int noteId = 454;
            const string documentId = "11457";
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserId = TestUserData.UserId;
            var hashValue = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture));
            MockNoteServiceProxy.Expect(x => x.AttachDossierNote(null)).Return(ResponseDossierNote).IgnoreArguments();

            //Act
            var actual = _target.AttachNoteToDocument(dossierId, noteId, documentId, hashValue) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            var response = actual.GetObject<List<DossierNote>>("response");
            Assert.AreEqual(ResponseDossierNote.Count, response.Count);
            Assert.AreEqual(ResponseDossierNote.ElementAt(2).Id, response.ElementAt(2).Id);
            Assert.AreEqual(ResponseDossierNote.ElementAt(2).Title, response.ElementAt(2).Title);
            Assert.AreEqual(ResponseDossierNote.ElementAt(2).Subtitle, response.ElementAt(2).Subtitle);
        }

        /// <summary>
        /// Scenario: When user wants to tag documents but hash value doesnot match with the given hash value of given dossier id
        /// Expectation: Result should not be null and returns badrequest as message
        /// </summary>
        [TestMethod]
        public void LoadTagDocumentsInDossierBadRequestTest()
        {
            //Arrange
            var hashValue = DataValidator.GetHash("2688");
            var tagDocumentViewModel = new TagDocumentViewModel { DossierId = 4346, DocumentsId = new List<string> { "115036", "11452" }, DocumentTitle = "Document Title", ExistingTagItems = null, Hash = hashValue };

            //Act
            var actual = _target.LoadTagDocumentsInDossier(tagDocumentViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user wants to tag documents but user have no rights to access that document
        /// Expectation: Result should not be null and returns badrequest as message
        /// </summary>
        [TestMethod]
        public void LoadTagDocumentsInDossierNoAccessTest()
        {
            //Arrange
            var hashValue = DataValidator.GetHash("4346");
            var tagDocumentViewModel = new TagDocumentViewModel { DossierId = 4346, DocumentsId = new List<string> { "115036", "11452" }, DocumentTitle = "Document Title", ExistingTagItems = null, Hash = hashValue };
            SessionManager.UserId = TestUserData.UserId;
            MockDossierManagementServiceProxy.Expect(x => x.GetDocumentTagDetails(null)).Return(new DocumentTagResponse { Status = ResponseStatus.NoAccess }).IgnoreArguments();

            //Act
            var actual = _target.LoadTagDocumentsInDossier(tagDocumentViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user wants to tag documents 
        /// Expectation: Result should not be null and partial view "_TagDocuments.cshtml" load
        /// </summary>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.Model.TristateCheckBox.set_Text(System.String)")]
        [TestMethod]
        public void LoadTagDocumentsInDossierSuccessTest()
        {
            //Arrange
            var hashValue = DataValidator.GetHash("4346");
            var tagDocumentViewModel = new TagDocumentViewModel
            {
                DossierId = 4346,
                DocumentsId = new List<string> { "115036", "11452" },
                DocumentTitle = "Document Title",
                Hash = hashValue,
                ExistingTagItems = new List<TristateCheckBox> { new TristateCheckBox { State = 2, Text = "Dossier document", Value = "11045" } },
                OtherTagItems = new List<TristateCheckBox> { new TristateCheckBox { State = 1, Text = "Dossier other document", Value = "11047" } },
            };
            SessionManager.UserId = TestUserData.UserId;
            MockDossierManagementServiceProxy.Expect(x => x.GetDocumentTagDetails(null)).Return(new DocumentTagResponse { Status = ResponseStatus.Success, ExistingTagItems = new List<DocumentTags> { new DocumentTags { Id = 11047, Name = "Dossier other document" } }, OtherTagItems = new List<DocumentTags> { new DocumentTags { Id = 11045, Name = "Dossier document" } } }).IgnoreArguments();

            //Act
            var actual = _target.LoadTagDocumentsInDossier(tagDocumentViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as TagDocumentViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(tagDocumentViewModel.DossierId, viewModel.DossierId);
            Assert.AreEqual(tagDocumentViewModel.DocumentsId, viewModel.DocumentsId);
            Assert.AreEqual(tagDocumentViewModel.DocumentTitle, viewModel.DocumentTitle);
            Assert.AreEqual(tagDocumentViewModel.Hash, viewModel.Hash);
            Assert.AreEqual(tagDocumentViewModel.ExistingTagItems.Count, viewModel.ExistingTagItems.Count);
            Assert.AreEqual(tagDocumentViewModel.ExistingTagItems.Count, viewModel.ExistingTagItems.Count);
            Assert.AreEqual(tagDocumentViewModel.ExistingTagItems.ElementAt(0).Value, viewModel.ExistingTagItems.ElementAt(0).Value);
            Assert.AreEqual(tagDocumentViewModel.ExistingTagItems.ElementAt(0).Text, viewModel.ExistingTagItems.ElementAt(0).Text);
            Assert.AreEqual(tagDocumentViewModel.ExistingTagItems.ElementAt(0).State, viewModel.ExistingTagItems.ElementAt(0).State);
            Assert.AreEqual(tagDocumentViewModel.OtherTagItems.Count, viewModel.OtherTagItems.Count);
            Assert.AreEqual(tagDocumentViewModel.OtherTagItems.ElementAt(0).Value, viewModel.OtherTagItems.ElementAt(0).Value);
            Assert.AreEqual(tagDocumentViewModel.OtherTagItems.ElementAt(0).Text, viewModel.OtherTagItems.ElementAt(0).Text);
            Assert.AreEqual(tagDocumentViewModel.OtherTagItems.ElementAt(0).State, viewModel.OtherTagItems.ElementAt(0).State);
        }

        /// <summary>
        /// Scenario: When user wants to tag documents 
        /// Expectation: Result should not be null and partial view "_TagDocuments.cshtml" load
        /// </summary>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.Model.TristateCheckBox.set_Text(System.String)")]
        [TestMethod]
        public void LoadTagDocumentsInDossierSuccessForSelectedTagsTest()
        {
            //Arrange
            var hashValue = DataValidator.GetHash("4346");
            var tagDocumentViewModel = new TagDocumentViewModel
            {
                DossierId = 4346,
                DocumentsId = new List<string> { "115036", "11452" },
                DocumentTitle = "Document Title",
                Hash = hashValue,
                ExistingTagItems = new List<TristateCheckBox> { new TristateCheckBox { State = 2, Text = "Dossier document", Value = "11045" } },
                OtherTagItems = new List<TristateCheckBox> { new TristateCheckBox { State = 1, Text = "Dossier other document", Value = "11047" } },
            };
            SessionManager.UserId = TestUserData.UserId;
            MockDossierManagementServiceProxy.Expect(x => x.GetDocumentTagDetails(null)).Return(new DocumentTagResponse { Status = ResponseStatus.Success, ExistingTagItems = new List<DocumentTags> { new DocumentTags { Id = 11047, Name = "Dossier other document", IsPartialSelected = true, IsSelected = true } }, OtherTagItems = new List<DocumentTags> { new DocumentTags { Id = 11045, Name = "Dossier document", IsSelected = true } } }).IgnoreArguments();

            //Act
            var actual = _target.LoadTagDocumentsInDossier(tagDocumentViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as TagDocumentViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(tagDocumentViewModel.DossierId, viewModel.DossierId);
            Assert.AreEqual(tagDocumentViewModel.DocumentsId, viewModel.DocumentsId);
            Assert.AreEqual(tagDocumentViewModel.DocumentTitle, viewModel.DocumentTitle);
            Assert.AreEqual(tagDocumentViewModel.Hash, viewModel.Hash);
            Assert.AreEqual(tagDocumentViewModel.ExistingTagItems.Count, viewModel.ExistingTagItems.Count);
            Assert.AreEqual(tagDocumentViewModel.ExistingTagItems.Count, viewModel.ExistingTagItems.Count);
            Assert.AreEqual(tagDocumentViewModel.ExistingTagItems.ElementAt(0).Value, viewModel.ExistingTagItems.ElementAt(0).Value);
            Assert.AreEqual(tagDocumentViewModel.ExistingTagItems.ElementAt(0).Text, viewModel.ExistingTagItems.ElementAt(0).Text);
            Assert.AreEqual(tagDocumentViewModel.ExistingTagItems.ElementAt(0).State, viewModel.ExistingTagItems.ElementAt(0).State);
            Assert.AreEqual(tagDocumentViewModel.OtherTagItems.Count, viewModel.OtherTagItems.Count);
            Assert.AreEqual(tagDocumentViewModel.OtherTagItems.ElementAt(0).Value, viewModel.OtherTagItems.ElementAt(0).Value);
            Assert.AreEqual(tagDocumentViewModel.OtherTagItems.ElementAt(0).Text, viewModel.OtherTagItems.ElementAt(0).Text);
            Assert.AreEqual(tagDocumentViewModel.OtherTagItems.ElementAt(0).State, viewModel.OtherTagItems.ElementAt(0).State);
        }

        /// <summary>
        /// Scenario: Test search method with null test.
        /// Expectation: Result should not be null and returns false as success with validation message.
        /// </summary>
        [TestMethod]
        public void SearchWithInvalidDataTest()
        {
            //Act
            var actual = _target.Search(null);

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as ViewModel.Search.SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(false, viewModel.IsSuccess);
            Assert.IsNotNull(viewModel.ValidationMessage);
            Assert.AreEqual(TextResources.InvalidData, viewModel.ValidationMessage);
        }

        /// <summary>
        /// Scenario: Test search method for alert replay.
        /// Expectation: Result should not be null and returns the required values.
        /// </summary>
        [TestMethod]
        public void SearchForReplayAlertTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var searchRequest = new LI.Model.BusinessModel.SearchV2.SearchRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ViewId = "971f5f5f-dfe9-4cda-b71a-1ba80e20c144"
                },
                StartOffset = 0,
                SearchOption = new SearchOption
                {
                    PreventLogging = false,
                    IncludeSearchTypeInUrl = true
                },
                SearchLogging = new SearchLogging
                {
                    SearchAction = null
                }
            };
            var request = new DossierSearchRequestViewModel
            {
                ViewId = "971f5f5f-dfe9-4cda-b71a-1ba80e20c144"
            };
            var dossierMetadata = new DossierMetadata
            {
                DossierType = DossierType.Dossier,
                Id = 2457,
                IsPublicDossier = false,
                Name = "Test Dossier",
                Access = "Full",
                IsDossierCapacityFull = false,
                SharingInfo = SharingInfoTypes.Public
            };
            var alertDetail = new AlertDetail { Name = "Test Alert", Note = "This is test alert", SearchText = "recht", SearchType = "Dossiers" };
            _mockTextSearchServiceProxy.Expect(x => x.ReplayAlert(searchRequest)).Return(new SearchResponse { Count = 10, AlertDetail = alertDetail, DossierData = dossierMetadata }).IgnoreArguments();

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as ViewModel.Search.SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.IsNull(viewModel.ValidationMessage);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
            Assert.IsNotNull(viewModel.SearchResponse.DossierData);
            Assert.IsNotNull(viewModel.SearchResponse.AlertDetail);
            Assert.AreEqual("Test Alert", viewModel.SearchResponse.AlertDetail.Name);
            Assert.AreEqual("recht", viewModel.SearchResponse.AlertDetail.SearchText);
            Assert.AreEqual(TextResources.Dossier, viewModel.SearchResponse.AlertDetail.SearchType);
            Assert.AreEqual(dossierMetadata.DossierType, viewModel.SearchResponse.DossierData.DossierType);
            Assert.AreEqual(dossierMetadata.Id, viewModel.SearchResponse.DossierData.Id);
            Assert.AreEqual(dossierMetadata.Name, viewModel.SearchResponse.DossierData.Name);
        }

        /// <summary>
        /// Scenario: Test search method for alert replay but user having no access to dossier.
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SearchForReplayAlertWithDossierResultNoAccessTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var searchRequest = new LI.Model.BusinessModel.SearchV2.SearchRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ViewId = "971f5f5f-dfe9-4cda-b71a-1ba80e20c144"
                },
                StartOffset = 0,
                SearchOption = new SearchOption
                {
                    PreventLogging = false,
                    IncludeSearchTypeInUrl = true
                },
                SearchLogging = new SearchLogging
                {
                    SearchAction = null
                }
            };
            var request = new DossierSearchRequestViewModel
            {
                ViewId = "971f5f5f-dfe9-4cda-b71a-1ba80e20c144"
            };
            var alertDetail = new AlertDetail { Name = "Test Alert", Note = "This is test alert", SearchText = "recht", SearchType = "Dossiers" };
            _mockTextSearchServiceProxy.Expect(x => x.ReplayAlert(searchRequest)).Return(new SearchResponse { Count = 10, AlertDetail = alertDetail }).IgnoreArguments();

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual, "View result is not null");
            var viewModel = actual.Data as ViewModel.Search.SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(false, viewModel.IsSuccess);
            Assert.IsNotNull(viewModel.ErrorMessage);
            Assert.AreEqual(TextResources.DossierResultNoAccess, viewModel.ErrorMessage);
            Assert.IsNull(viewModel.ValidationMessage);
        }

        /// <summary>
        /// Scenario: Test search method for execute alert.
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchForAlertExecuteTest()
        {
            //Arrange
            var request = new DossierSearchRequestViewModel
            {
                AlertId = 1,
                ExecutionMode = AwarenessExecutionMode.Days,
                Days = 7,
                InitiatedFrom = RequestInitiator.PersonalHomepage
            };
            var alertDetail = new AlertDetail { Name = "Test Alert", Note = "This is test alert", SearchText = "recht", SearchType = SearchType.Dossier };
            _mockTextSearchServiceProxy.Expect(x => x.ExecuteAlert(SearchRequest)).Return(new SearchResponse { Count = 10, AlertDetail = alertDetail }).IgnoreArguments();

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as ViewModel.Search.SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.IsNull(viewModel.ValidationMessage);
            Assert.IsNull(viewModel.ErrorMessage);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
            Assert.IsNotNull(viewModel.SearchResponse.AlertDetail);
            Assert.AreEqual("Test Alert", viewModel.SearchResponse.AlertDetail.Name);
            Assert.AreEqual("recht", viewModel.SearchResponse.AlertDetail.SearchText);
            Assert.AreEqual(TextResources.Dossier, viewModel.SearchResponse.AlertDetail.SearchType);
        }

        /// <summary>
        /// Scenario: Test search method for execute alert with sitechanged validation
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchForAlertExecuteWithSiteChangedTest()
        {
            //Arrange
            var request = new DossierSearchRequestViewModel
            {
                AlertId = 1,
                ExecutionMode = AwarenessExecutionMode.Days,
                Days = 7,
                InitiatedFrom = RequestInitiator.PersonalHomepage
            };
            var alertDetail = new AlertDetail { Name = "Test Alert", Note = "This is test alert", SearchText = "recht", SearchType = SearchType.Dossier, IsSiteChanged = true };
            _mockTextSearchServiceProxy.Expect(x => x.ExecuteAlert(SearchRequest)).Return(new SearchResponse { Count = 10, AlertDetail = alertDetail }).IgnoreArguments();

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual, "View result is not null");
            var viewModel = actual.Data as ViewModel.Search.SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.IsNotNull(viewModel.ValidationMessage);
            Assert.AreEqual(TextResources.SearchResultsReplayAlertSiteChanged, viewModel.ValidationMessage);
            Assert.IsNull(viewModel.ErrorMessage);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
            Assert.IsNotNull(viewModel.SearchResponse.AlertDetail);
            Assert.AreEqual("Test Alert", viewModel.SearchResponse.AlertDetail.Name);
            Assert.AreEqual("recht", viewModel.SearchResponse.AlertDetail.SearchText);
            Assert.AreEqual(TextResources.Dossier, viewModel.SearchResponse.AlertDetail.SearchType);
        }

        /// <summary>
        /// Scenario: Test search method for execute alert for get alert criteria changed validation message.
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchForAlertExecuteWithAlertCriteriaChangedTest()
        {
            //Arrange
            var request = new DossierSearchRequestViewModel
            {
                AlertId = 1,
                ExecutionMode = AwarenessExecutionMode.Days,
                Days = 7,
                InitiatedFrom = RequestInitiator.PersonalHomepage
            };
            var alertDetail = new AlertDetail { Name = "Test Alert", Note = "This is test alert", SearchText = "recht", SearchType = SearchType.Dossier, IsAlertCriteriaChanged = true };
            _mockTextSearchServiceProxy.Expect(x => x.ExecuteAlert(SearchRequest)).Return(new SearchResponse { Count = 10, AlertDetail = alertDetail }).IgnoreArguments();

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as ViewModel.Search.SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.IsNotNull(viewModel.ValidationMessage);
            Assert.AreEqual(TextResources.SearchResultsReplayAlertCriteriaChanged, viewModel.ValidationMessage);
            Assert.IsNull(viewModel.ErrorMessage);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
            Assert.IsNotNull(viewModel.SearchResponse.AlertDetail);
            Assert.AreEqual("Test Alert", viewModel.SearchResponse.AlertDetail.Name);
            Assert.AreEqual("recht", viewModel.SearchResponse.AlertDetail.SearchText);
            Assert.AreEqual(TextResources.Dossier, viewModel.SearchResponse.AlertDetail.SearchType);
        }

        /// <summary>
        /// Scenario: Test search method for execute alert with search results replay alert denied
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchForAlertExecuteWithReplayAlertDeniedTest()
        {
            //Arrange
            var request = new DossierSearchRequestViewModel
            {
                AlertId = 1,
                ExecutionMode = AwarenessExecutionMode.Days,
                Days = 7,
                InitiatedFrom = RequestInitiator.PersonalHomepage
            };
            _mockTextSearchServiceProxy.Expect(x => x.ExecuteAlert(SearchRequest)).Return(new SearchResponse { Count = 0 }).IgnoreArguments();

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as ViewModel.Search.SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(false, viewModel.IsSuccess);
            Assert.IsNotNull(viewModel.ValidationMessage);
            Assert.AreEqual(TextResources.SearchResultsReplayAlertDenied, viewModel.ValidationMessage);
        }

        /// <summary>
        /// Scenario: Test search method for execute alert with dossier note.
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchForAlertExecuteWithDossierNoteTest()
        {
            //Arrange
            var request = new DossierSearchRequestViewModel
            {
                AlertId = 1,
                ExecutionMode = AwarenessExecutionMode.Days,
                Days = 7,
                InitiatedFrom = RequestInitiator.PersonalHomepage
            };
            var alertDetail = new AlertDetail { Name = "Test Alert", Note = "This is test alert", SearchText = "recht", SearchType = SearchType.Dossier };
            var dossierData = new DossierMetadata { Note = "Test Note", SharingInfo = SharingInfoTypes.SharedByMe };
            _mockTextSearchServiceProxy.Expect(x => x.ExecuteAlert(SearchRequest)).Return(new SearchResponse { Count = 10, AlertDetail = alertDetail, DossierData = dossierData }).IgnoreArguments();
            var formattedDossierNote = StringHelper.CheckMaxLengthAndApplyFormatText(dossierData.Note, ConfigurationParameter.MaxDossOverviewRemarksLength, false, ConfigurationParameter.IncreaseCharMaxLengthBy);

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as ViewModel.Search.SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.IsNull(viewModel.ValidationMessage);
            Assert.IsNull(viewModel.ErrorMessage);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
            Assert.IsNotNull(viewModel.SearchResponse.DossierData);
            Assert.AreEqual(formattedDossierNote.Item1, viewModel.SearchResponse.DossierData.Note);
            Assert.IsNotNull(viewModel.SearchResponse.DossierData.Note);
            Assert.IsNotNull(viewModel.SearchResponse.AlertDetail);
            Assert.AreEqual("Test Alert", viewModel.SearchResponse.AlertDetail.Name);
            Assert.AreEqual("recht", viewModel.SearchResponse.AlertDetail.SearchText);
            Assert.AreEqual(TextResources.Dossier, viewModel.SearchResponse.AlertDetail.SearchType);
        }

        /// <summary>
        /// Scenario: Test Search method with perform dossier search and user having no access to dossier
        /// Expectation: Result should not be null and returns validation message.
        /// </summary>
        [TestMethod]
        public void SearchWithPerformDossierSearchNoAccessTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var request = new DossierSearchRequestViewModel
            {
                InitiatedFrom = RequestInitiator.PersonalHomepage,
                DossierId = 4345,
                SubDossierId = 11475,
                SearchType = SearchType.Dossier
            };
            _mockDossierSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Status = ResponseStatus.NoAccess }).IgnoreArguments();

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as ViewModel.Search.SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.IsNotNull(viewModel.ValidationMessage);
            Assert.AreEqual(TextResources.DossierResultNoAccess, viewModel.ValidationMessage);
        }

        /// <summary>
        /// Scenario: Test search method for Dossier with perform dossier search.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SearchForDossierResultTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var request = new DossierSearchRequestViewModel
            {
                InitiatedFrom = RequestInitiator.PersonalHomepage,
                DossierId = 4345,
                SubDossierId = 11475,
                SearchType = SearchType.Dossier
            };
            var dossierMetadata = new DossierMetadata
            {
                DossierType = DossierType.Dossier,
                Id = 2457,
                IsPublicDossier = false,
                Name = "Test Dossier",
                Access = "Full",
                IsDossierCapacityFull = false,
                SharingInfo = SharingInfoTypes.SharedWithMe
            };
            _mockDossierSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 10, DossierData = dossierMetadata }).IgnoreArguments();

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as ViewModel.Search.SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.IsNull(viewModel.ValidationMessage);
            Assert.IsNull(viewModel.ErrorMessage);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
            Assert.IsNotNull(viewModel.SearchResponse.DossierData);
            Assert.IsNull(viewModel.SearchResponse.AlertDetail);
            Assert.AreEqual(dossierMetadata.Id, viewModel.SearchResponse.DossierData.Id);
            Assert.AreEqual(dossierMetadata.Name, viewModel.SearchResponse.DossierData.Name);
        }

        /// <summary>
        /// Scenario: Test search method with perform dossier search for dossier result reaches its maximum newsletter document limit.
        /// Expectation: Result should not be null and returns the error message.
        /// </summary> 
        [TestMethod]
        public void PerformDossierSearchForMaxNewsletterDocumentLimitTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var request = new DossierSearchRequestViewModel
            {
                InitiatedFrom = RequestInitiator.PersonalHomepage,
                DossierId = 4345,
                SearchType = SearchType.Dossier
            };
            var dossierData = new DossierMetadata { Note = "Test Note", IsDossierCapacityFull = true, SharingInfo = SharingInfoTypes.NotShared };
            _mockDossierSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 10, DossierData = dossierData }).IgnoreArguments();

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as ViewModel.Search.SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.IsNull(viewModel.ValidationMessage);
            Assert.IsNotNull(viewModel.ErrorMessage);
            Assert.AreEqual(TextResources.DossierResultMaxNewsletterDocumentLimit, viewModel.ErrorMessage);
        }

        /// <summary>
        /// Scenario: Test search method when exception was raised.
        /// Expectation: Result should not be null and returns the error message.
        /// </summary> 
        [TestMethod]
        public void SearchExceptionTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var request = new DossierSearchRequestViewModel
            {
                InitiatedFrom = RequestInitiator.PersonalHomepage,
                DossierId = 4345,
                SearchType = SearchType.Dossier
            };
            _mockDossierSearchServiceProxy.Expect(x => x.Execute(null)).Throw(new HttpException("invalid data")).IgnoreArguments();
            MockLoggingManager.Expect(x => x.LogException(null, null)).IgnoreArguments();

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as ViewModel.Search.SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.ErrorMessage);
            Assert.IsTrue(actual.GetObject<string>("ErrorMessage").IndexOf(TextResources.ClientSideApplicationErrorMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test search method when when solr exception
        /// Expectation: Result should not be null and returns the error message.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "queryparser"), SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "lucene"), SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "ParseException")]
        [TestMethod]
        public void SearchWhenSolrExceptionTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var request = new DossierSearchRequestViewModel
            {
                InitiatedFrom = RequestInitiator.PersonalHomepage,
                DossierId = 4345,
                SearchType = SearchType.Dossier
            };
            _mockDossierSearchServiceProxy.Expect(x => x.Execute(null)).Throw(new HttpException("org.apache.lucene.queryparser.classic.ParseException")).IgnoreArguments();
            MockLoggingManager.Expect(x => x.LogException(null, null)).IgnoreArguments();

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as ViewModel.Search.SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.ErrorMessage);
            Assert.IsTrue(actual.GetObject<string>("ErrorMessage").IndexOf(TextResources.SolrSearchParseErrorMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test search method with perform dossier search for zero search response.
        /// Expectation: Result should not be null and returns error message DossierResultNoResultExists.
        /// </summary> 
        [TestMethod]
        public void SearchWithPerformDossierSearchForZeroSearchResponseTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var request = new DossierSearchRequestViewModel
            {
                InitiatedFrom = RequestInitiator.PersonalHomepage,
                DossierId = 4345,
                SearchType = SearchType.Dossier
            };
            _mockDossierSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 0 }).IgnoreArguments();

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as ViewModel.Search.SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.IsNull(viewModel.ValidationMessage);
            Assert.IsNotNull(viewModel.ErrorMessage);
            Assert.AreEqual(TextResources.DossierResultNoResultExists, viewModel.ErrorMessage);
        }

        /// <summary>
        /// Scenario: When user wants to move attached dossier note  and hashvalue doesn't matches with the hashvalue of the given dossier id
        /// Expectation: Result should not be null and returns message BadRequest (400) 
        /// </summary>
        [TestMethod]
        public void MoveAttachedDossierNoteBadRequestTest()
        {
            //Arrange
            var moveDossierNoteRequest = new MoveDossierNoteRequest { DossierId = 4345, DocumentId = "11306", NoteId = 1147 };
            var hashValue = DataValidator.GetHash("4344");

            //Act
            var actual = _target.MoveAttachedDossierNote(moveDossierNoteRequest, hashValue) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user wants to move attached dossier note 
        /// Expectation: Result should not be null and returns true as success
        /// </summary>
        [TestMethod]
        public void MoveAttachedDossierNoteSuccessTest()
        {
            //Arrange
            var moveDossierNoteRequest = new MoveDossierNoteRequest { DossierId = 4345, DocumentId = "11306", NoteId = 1147 };
            var hashValue = DataValidator.GetHash(moveDossierNoteRequest.DossierId.ToString(CultureInfo.InvariantCulture));
            MockNoteServiceProxy.Expect(x => x.MoveAttachedDossierNote(moveDossierNoteRequest)).Return(true).IgnoreArguments().Repeat.Once();

            //Act
            var actual = _target.MoveAttachedDossierNote(moveDossierNoteRequest, hashValue) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            MockNoteServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: When user wants to move dossier document and hashvalue doesn't matches with the hashvalue of the given dossier id
        /// Expectation: Result should not be null and returns message BadRequest (400) 
        /// </summary>
        [TestMethod]
        public void MoveDossierDocumentBadRequestTest()
        {
            //Arrange
            var moveDossierDocumentRequest = new MoveDossierDocumentRequest { DossierId = 4345, DocumentId = "11306", IsTopLevel = false, SubDossierId = 11475 };
            moveDossierDocumentRequest.Documents.Add(new MoveDossierDocument { Id = "1453", SpecialType = "No" });
            var hashValue = DataValidator.GetHash("4344");

            //Act
            var actual = _target.MoveDossierDocument(moveDossierDocumentRequest, hashValue) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user wants to move dossier document
        /// Expectation: Result should not be null and returns true as success message
        /// </summary>
        [TestMethod]
        public void MoveDossierDocumentSuccessTest()
        {
            //Arrange
            var moveDossierDocumentRequest = new MoveDossierDocumentRequest { DossierId = 4345, DocumentId = "11306", IsTopLevel = false, SubDossierId = 11475 };
            moveDossierDocumentRequest.Documents.Add(new MoveDossierDocument { Id = "1453", SpecialType = "No" });
            var hashValue = DataValidator.GetHash(moveDossierDocumentRequest.DossierId.ToString(CultureInfo.InvariantCulture));
            SessionManager.UserId = TestUserData.UserId;
            MockDossierManagementServiceProxy.Expect(x => x.MoveDossierDocument(moveDossierDocumentRequest)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.MoveDossierDocument(moveDossierDocumentRequest, hashValue) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: When user wants to move dossier document with no access response
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void MoveDossierDocumentForNoAccessStatusTest()
        {
            //Arrange
            var moveDossierDocumentRequest = new MoveDossierDocumentRequest { DossierId = 4345, DocumentId = "11306", IsTopLevel = false, SubDossierId = 11475 };
            moveDossierDocumentRequest.Documents.Add(new MoveDossierDocument { Id = "1453", SpecialType = "No" });
            var hashValue = DataValidator.GetHash(moveDossierDocumentRequest.DossierId.ToString(CultureInfo.InvariantCulture));
            SessionManager.UserId = TestUserData.UserId;
            MockDossierManagementServiceProxy.Expect(x => x.MoveDossierDocument(moveDossierDocumentRequest)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.MoveDossierDocument(moveDossierDocumentRequest, hashValue) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user wants to detach the dossier note and hash value doesn't matches with the hash value of the given dossier id
        /// Expectation: Result should not be null and returns message BadRequest (400) 
        /// </summary>
        [TestMethod]
        public void SaveDetachDossierNoteTest()
        {
            //Arrange
            var request = new DossierNoteRequest
            {
                NoteId = 1235543,
                DossierId = 1470,
                Title = "Notitie: Test Note 1"
            };

            MockNoteServiceProxy.Expect(x => x.DetachDossierNote(request)).Return(new LI.Model.BusinessModel.SearchV2.Document { Id = "11", Title = "Notitie: Test Note 1", DisplayTitle = "Notitie: Test Note 1", DisplaySubtitle = "Detach note" }).IgnoreArguments();

            //Act
            var actual = _target.SaveDetachDossierNote(TestData.DetachDossierNoteViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(true, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: When user wants to detach the dossier note and hashvalue doesn't matches with the hashvalue of the given dossier id
        /// Expectation: Result should not be null and returns message BadRequest (400) 
        /// </summary>
        [TestMethod]
        public void SaveDetachDossierNoteBadRequestTest()
        {
            //Arrange
            var hashValue = DataValidator.GetHash("4344");
            var detachDossierNoteViewModel = new DetachDossierNoteViewModel { DossierId = 4345, Hash = hashValue, NoteId = 11457, Title = "This is main note" };

            //Act
            var actual = _target.SaveDetachDossierNote(detachDossierNoteViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When dossier search result page is opened and get the document count of sub dossier for its sub title but passes null as argument.
        /// Expectation: Result should not be null and return false as status.
        /// </summary>
        [TestMethod]
        public void GetSubDossierDocumentCountNullTest()
        {
            // Act
            var actual = _target.GetSubDossierDocumentCount(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("status"));
        }

        /// <summary>
        /// Scenario: When dossier search result page is opened and get the document count of sub dossier for its sub title.
        /// Expectation: Method should return success value with document and sub dossier count.
        /// </summary>
        [TestMethod]
        public void GetSubDossierDocumentCountTest()
        {
            // Arrange
            var searchRequest = new LI.Model.BusinessModel.SearchV2.SearchRequest
            {
                DossierId = 134,
                SubDossierId = 1223,
                UserId = 114754
            };
            var response = new SubDossierDocumentCountResponse { Status = "SUCCESS", DocumentCount = 1, SubDossierCount = 3 };
            _mockDossierSearchServiceProxy.Expect(x => x.GetSubDossierDocumentCount(searchRequest)).Return(response).IgnoreArguments();

            // Act
            var actual = _target.GetSubDossierDocumentCount(searchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var subDossierDocumentCountResponse = actual.GetObject<SubDossierDocumentCountResponse>("subdossierDocumentCountResponse");
            Assert.IsNotNull(subDossierDocumentCountResponse);
            Assert.AreEqual(3, subDossierDocumentCountResponse.SubDossierCount);
            Assert.AreEqual("SUCCESS", subDossierDocumentCountResponse.Status);
            Assert.AreEqual(1, subDossierDocumentCountResponse.DocumentCount);
        }

        /// <summary>
        /// Scenario: Test Index action when li admin has triggered nps manually.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithNpsTriggeredManuallyTest()
        {
            //Arrange
            var request = new DossierResultsRequest
            {
                DossierId = 4542,
                NpsUsageType = "first",
                EnableNpsManually = true,
                IsNpsStored = true
            };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = TestUserData.UserId;
            _mockDossierNoteStatusUpdaterServiceProxy.Expect(x => x.Update(0)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DossierResultsViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.DossierSearchRequestViewModel);
            Assert.IsTrue(viewModel.IsTriggeredManually);
            Assert.IsNotNull(viewModel.NpsUsageType);
            Assert.AreEqual("FIRST", viewModel.NpsUsageType);
            Assert.IsTrue(viewModel.IsNpsStored);
        }

        /// <summary>
        /// Scenario: Test Index action when li admin has triggered nps manually without nps usage type.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithNpsTriggeredManuallyWithoutNpsUsageTypeTest()
        {
            var request = new DossierResultsRequest
            {
                DossierId = 4542,
                EnableNpsManually = true,
                IsNpsStored = false
            };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = TestUserData.UserId;
            _mockDossierNoteStatusUpdaterServiceProxy.Expect(x => x.Update(0)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DossierResultsViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.DossierSearchRequestViewModel);
            Assert.IsTrue(viewModel.IsTriggeredManually);
            Assert.IsNull(viewModel.NpsUsageType);
            Assert.IsFalse(viewModel.IsNpsStored);
        }

        /// <summary>
        /// Scenario: Test Index action when non li admin has triggered nps manually.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithNpsTriggeredManuallyNonLIAdminTest()
        {
            //Arrange
            var request = new DossierResultsRequest
            {
                DossierId = 4542,
                NpsUsageType = "first",
                EnableNpsManually = true
            };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            SessionManager.UserId = TestUserData.UserId;
            _mockDossierNoteStatusUpdaterServiceProxy.Expect(x => x.Update(0)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DossierResultsViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.DossierSearchRequestViewModel);
            Assert.IsFalse(viewModel.IsTriggeredManually);
            Assert.IsNull(viewModel.NpsUsageType);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the search request.
        /// </summary>
        /// <value>
        /// The search request.
        /// </value>
        public static LI.Model.BusinessModel.SearchV2.SearchRequest SearchRequest => new LI.Model.BusinessModel.SearchV2.SearchRequest
        {
            UserId = 1,
            AlertSearch = new AlertSearch
            {
                AlertId = 1,
                ExecutionMode = AwarenessExecutionMode.Days,
                Days = 7,
                IsCallFromPhp = true
            },
            StartOffset = 0,
            SearchOption = new SearchOption
            {
                PreventLogging = false,
                IncludeSearchTypeInUrl = true
            },
            SearchLogging = new SearchLogging
            {
                SearchAction = null
            }
        };

        /// <summary>
        /// Gets the link alert dossier view model.
        /// </summary>
        /// <value>
        /// The link alert dossier view model.
        /// </value>
        public static LinkAlertDossierViewModel LinkAlertDossierViewModel
        {
            get
            {
                var linkAlertDossierViewModel = new LinkAlertDossierViewModel
                {
                    LinkedAlerts = LinkedAlerts,
                    AlertId = 1,
                    Hash = DataValidator.GetHash("1"),
                    DossierDocumentId = 1,
                    DossierId = 1,
                    SubDossierId = 1,
                    FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel(),
                    HeaderText = "Alert1",
                    DossierName = "SubDossier1"
                };
                linkAlertDossierViewModel.AlertList.AddRange(AlertList);
                return linkAlertDossierViewModel;
            }
        }

        /// <summary>
        /// Gets the linked alert to sub-dossier view model.
        /// </summary>
        /// <value>
        /// The linked alert to sub-dossier view model.
        /// </value>
        public static LinkAlertDossierViewModel LinkedAlertToSubDossierViewModel
        {
            get
            {
                var linkAlertDossierViewModel = new LinkAlertDossierViewModel
                {
                    LinkedAlerts = LinkedAlerts,
                    AlertId = 1,
                    Hash = DataValidator.GetHash("1"),
                    DossierDocumentId = 1,
                    DossierId = 1,
                    SubDossierId = 1,
                    FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel(),
                    HeaderText = "Alert1",
                    DossierName = "SubDossier1"
                };
                linkAlertDossierViewModel.AlertList.AddRange(Alerts);
                return linkAlertDossierViewModel;
            }
        }

        /// <summary>
        /// Gets the linked alert to dossier view model.
        /// </summary>
        /// <value>
        /// The linked alert to dossier view model.
        /// </value>
        public static LinkAlertDossierViewModel LinkedAlertToDossierViewModel
        {
            get
            {
                var linkAlertDossierViewModel = new LinkAlertDossierViewModel
                {
                    LinkedAlerts = LinkedAlerts,
                    FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel(),
                    HeaderText = "Linking alert",
                    DossierId = 4905,
                    Hash = DataValidator.GetHash("4905"),
                    DossierName = "New Dossier"
                };
                linkAlertDossierViewModel.AlertList.AddRange(Alerts);
                return linkAlertDossierViewModel;
            }
        }

        /// <summary>
        /// Gets the link alert dossier view model invalid hash.
        /// </summary>
        /// <value>
        /// The link alert dossier view model invalid hash.
        /// </value>
        public static LinkAlertDossierViewModel LinkAlertDossierViewModelInvalidHash
        {
            get
            {
                var linkAlertDossierViewModel = new LinkAlertDossierViewModel
                {
                    LinkedAlerts = LinkedAlerts,
                    AlertId = 1,
                    Hash = DataValidator.GetHash("1111"),
                    DossierDocumentId = 1,
                    DossierId = 1,
                    SubDossierId = 1,
                    FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel(),
                    HeaderText = "Alert1",
                    DossierName = "SubDossier1"
                };
                linkAlertDossierViewModel.AlertList.AddRange(AlertList);
                return linkAlertDossierViewModel;
            }
        }

        /// <summary>
        /// Gets the dossier alert mapping information response.
        /// </summary>
        /// <value>
        /// The dossier alert mapping information response.
        /// </value>
        public static DossierAlertMappingInformationResponse DossierAlertMappingInformationResponse
        {
            get
            {
                var dossierAlertMappingInformationResponse = new DossierAlertMappingInformationResponse()
                {
                    DossierName = "SubDossier1"
                };
                dossierAlertMappingInformationResponse.LinkedAlerts.AddRange(ResponseLinkedAlerts);
                dossierAlertMappingInformationResponse.Alerts.AddRange(AlertList);
                return dossierAlertMappingInformationResponse;
            }
        }

        /// <summary>
        /// Gets the dossier alert mapping information response already mapped user.
        /// </summary>
        /// <value>
        /// The dossier alert mapping information response already mapped user.
        /// </value>
        public static DossierAlertMappingInformationResponse DossierAlertMappingInformationResponseAlreadyMappedUser
        {
            get
            {
                var dossierAlertMappingInformationResponse = new DossierAlertMappingInformationResponse()
                {
                    DossierName = "SubDossier1"
                };
                dossierAlertMappingInformationResponse.LinkedAlerts.AddRange(ResponseLinkedAlerts);
                dossierAlertMappingInformationResponse.Alerts.AddRange(AlertList);
                return dossierAlertMappingInformationResponse;
            }
        }

        /// <summary>
        /// Gets the dossier alert mapping response.
        /// </summary>
        /// <value>
        /// The dossier alert mapping response.
        /// </value>
        public static DossierAlertMappingResponse DossierAlertMappingResponse => new DossierAlertMappingResponse()
        {
            Status = ResponseStatus.Success,
            DocumentData = new LI.Model.BusinessModel.Search.Document()
        };

        /// <summary>
        /// Gets the dossier alert mapping response invalid.
        /// </summary>
        /// <value>
        /// The dossier alert mapping response invalid.
        /// </value>
        public static DossierAlertMappingResponse DossierAlertMappingResponseInvalid => new DossierAlertMappingResponse()
        {
            Status = ResponseStatus.Invalid,
            DocumentData = null
        };

        /// <summary>
        /// Gets the dossier alert mapping response no access.
        /// </summary>
        /// <value>
        /// The dossier alert mapping response no access.
        /// </value>
        public static DossierAlertMappingResponse DossierAlertMappingResponseNoAccess => new DossierAlertMappingResponse()
        {
            Status = ResponseStatus.NoAccess,
            DocumentData = null
        };

        /// <summary>
        /// Gets the dossier alert mapping response alerad mapped.
        /// </summary>
        /// <value>
        /// The dossier alert mapping response alerad mapped.
        /// </value>
        public static DossierAlertMappingResponse DossierAlertMappingResponseAlreadyMapped => new DossierAlertMappingResponse()
        {
            Status = ResponseStatus.DossierHeaderAlertMappingAlreadyExist,
            DocumentData = new LI.Model.BusinessModel.Search.Document()
        };

        /// <summary>
        /// Gets the alert list.
        /// </summary>
        /// <value>
        /// The alert list.
        /// </value>
        public static Dictionary<int, string> AlertList
        {
            get
            {
                var alertList = new Dictionary<int, string>
                    {
                        {1, "Alert1"},
                        {2, "Alert2"},
                        {3, "Alert3"},
                    };

                return alertList;
            }
        }

        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <value>
        /// The alerts.
        /// </value>
        public static Dictionary<int, string> Alerts
        {
            get
            {
                var alertList = new Dictionary<int, string>
                    {
                        {10, "Alert10"}
                    };

                return alertList;
            }
        }

        /// <summary>
        /// Gets the linked alerts.
        /// </summary>
        /// <value>
        /// The linked alerts.
        /// </value>
        public static ICollection<LinkedAlertViewModel> LinkedAlerts => new List<LinkedAlertViewModel>
        {
            new LinkedAlertViewModel{AlertName = "Alert11", AlertId = 2, DossierAlertMapId = 1, AlertInfo = new List<string>(), Deleted = false, NewResults = 0}
        };

        /// <summary>
        /// Gets the response linked alerts.
        /// </summary>
        /// <value>
        /// The response linked alerts.
        /// </value>
        public static ICollection<DossierLinkedAlert> ResponseLinkedAlerts
        {
            get
            {
                var responseLinkedAlerts = new List<DossierLinkedAlert>
                {
                    new DossierLinkedAlert
                    {
                        AlertName = "Alert11",
                        AlertId = 2,
                        DossierAlertMapId = 1,
                        Deleted = false,
                        NewResults = 0
                    }

                };
                responseLinkedAlerts.ElementAt(0).AlertInfo.AddRange(new Dictionary<string, ICollection<string>>());
                return responseLinkedAlerts;
            }
        }

        /// <summary>
        /// Gets the response dossier note.
        /// </summary>
        /// <value>
        /// The response dossier note.
        /// </value>
        public static ICollection<DossierNote> ResponseDossierNote => new List<DossierNote>
        {
            new DossierNote {Id = 4758, DossierNoteUrl = "1475", DocumentId = "47589", IsPendingNote = true, Subtitle = "This is note 1", Title = "Note 1"},
            new DossierNote {Id = 4759, DossierNoteUrl = "1476", DocumentId = "47590", IsPendingNote = false, Subtitle = "This is note 2", Title = "Note 2"},
            new DossierNote {Id = 4760, DossierNoteUrl = "1477", DocumentId = "47591", IsPendingNote = true, Subtitle = "This is note 3", Title = "Note 3"},
            new DossierNote {Id = 4761, DossierNoteUrl = "1478", DocumentId = "47592", IsPendingNote = true, Subtitle = "This is note 4", Title = "Note 4"}
        };

        /// <summary>
        /// Gets the dossier result option request.
        /// </summary>
        /// <param name="isIncludeDocuments">True, if need to add documents in request.</param>
        /// <param name="isIncludeSources">True, if need to add sources in request.</param>
        /// <param name="isIncludeNotes">True, if need to add notes in request.</param>
        /// <returns>Returns request model of dossier result option.</returns>
        private static DossierResultOptionViewModel GetDossierResultOptionRequest(bool isIncludeDocuments = false, bool isIncludeSources = false, bool isIncludeNotes = false)
        {
            DossierResultOptionViewModel dossierResultOptionViewModel = null;
            if (isIncludeDocuments || isIncludeSources || isIncludeNotes)
            {
                dossierResultOptionViewModel = new DossierResultOptionViewModel { DossierId = 4900, DossierHash = DataValidator.GetHash("4900") };
                if (isIncludeDocuments)
                {
                    var documentOptionRequest = new DocumentOptionMetadata { DocumentId = "20347110", IsSourcePreview = false };
                    documentOptionRequest.Sources.Add("Overheid.nl");
                    dossierResultOptionViewModel.Documents.Add(documentOptionRequest);
                    documentOptionRequest = new DocumentOptionMetadata { DocumentId = "19397786", IsSourcePreview = false };
                    documentOptionRequest.Sources.Add("Overheid.nl - Lagere overheden");
                    dossierResultOptionViewModel.Documents.Add(documentOptionRequest);
                    documentOptionRequest = new DocumentOptionMetadata { DocumentId = "20397932", IsSourcePreview = false };
                    documentOptionRequest.Sources.Add("Rechtspraak.nl");
                    dossierResultOptionViewModel.Documents.Add(documentOptionRequest);
                    documentOptionRequest = new DocumentOptionMetadata { DocumentId = "20321740", IsSourcePreview = false };
                    documentOptionRequest.Sources.Add("Rechtspraak.nl");
                    dossierResultOptionViewModel.Documents.Add(documentOptionRequest);
                    documentOptionRequest = new DocumentOptionMetadata { DocumentId = "20312510", IsSourcePreview = false };
                    documentOptionRequest.Sources.Add("Overheid.nl");
                    dossierResultOptionViewModel.Documents.Add(documentOptionRequest);
                }
                if (isIncludeSources)
                {
                    var sourceOptionRequest = new DocumentOptionMetadata { DocumentId = null, IsSourcePreview = true };
                    sourceOptionRequest.Sources.Add("Compendium voor de Jaarrekening");
                    dossierResultOptionViewModel.Documents.Add(sourceOptionRequest);
                    sourceOptionRequest = new DocumentOptionMetadata { DocumentId = null, IsSourcePreview = true };
                    sourceOptionRequest.Sources.Add("Intellectuele eigendom");
                    dossierResultOptionViewModel.Documents.Add(sourceOptionRequest);
                    sourceOptionRequest = new DocumentOptionMetadata { DocumentId = null, IsSourcePreview = true };
                    sourceOptionRequest.Sources.Add("Praktijkgidsen Warenwet");
                    dossierResultOptionViewModel.Documents.Add(sourceOptionRequest);
                    sourceOptionRequest = new DocumentOptionMetadata { DocumentId = null, IsSourcePreview = true };
                    sourceOptionRequest.Sources.Add("Handboek voor de fiscaal adviseur in de agrarische sector");
                    dossierResultOptionViewModel.Documents.Add(sourceOptionRequest);
                    sourceOptionRequest = new DocumentOptionMetadata { DocumentId = null, IsSourcePreview = true };
                    sourceOptionRequest.Sources.Add("Fiscale beleggingsinstellingen");
                    dossierResultOptionViewModel.Documents.Add(sourceOptionRequest);
                }
                if (isIncludeNotes)
                {
                    dossierResultOptionViewModel.DossierNoteIds.AddRange(new List<long> { 5299, 5300 });
                }
            }
            return dossierResultOptionViewModel;
        }

        /// <summary>
        /// Gets the dossier result option response.
        /// </summary>
        /// <param name="isIncludeDocuments">if set to <c>true</c> [is include documents].</param>
        /// <param name="isIncludeSources">if set to <c>true</c> [is include sources].</param>
        /// <param name="isIncludeNotes">if set to <c>true</c> [is include notes].</param>
        /// <returns>Returns dossier result option response.</returns>
        private static DossierResultOptionResponse GetDossierResultOptionResponse(bool isIncludeDocuments = false, bool isIncludeSources = false, bool isIncludeNotes = false)
        {
            DossierResultOptionResponse dossierResultOptionResponse = null;
            if (isIncludeDocuments || isIncludeSources || isIncludeNotes)
            {
                dossierResultOptionResponse = new DossierResultOptionResponse { DocumentOptionResponse = GetDocumentOptionResponseData(isIncludeDocuments, isIncludeSources) };
                if (isIncludeNotes)
                {
                    dossierResultOptionResponse.DossierNoteOptionResponse = GetDossierNoteOptionResponse();
                }

            }
            return dossierResultOptionResponse;
        }

        /// <summary>
        /// Documents the option response data h.
        /// </summary>
        /// <param name="isIncludeDocument">True, if need to include documents.</param>
        /// <param name="isIncludeSource">True, if need to include sources.</param>
        /// <returns>Returns documents and source response data.</returns>
        private static DocumentOptionResponse GetDocumentOptionResponseData(bool isIncludeDocument = false, bool isIncludeSource = false)
        {
            var documentOptionResponse = new DocumentOptionResponse();
            if (isIncludeDocument)
            {
                documentOptionResponse.DocumentOptionResponseMetadata.AddRange(new List<DocumentOptionResponseMetadata> {
                            new DocumentOptionResponseMetadata {DocumentId = "19397786", Source = null, ShowInOriginalSource = false, PermalinkUrl = "documents/19397786", WithoutFallbackUrl = null, WithoutHighlightingUrl = "documents/19397786?srcfrm=Dossiers&hl=0", RelatedDossierCount = 3},
                            new DocumentOptionResponseMetadata {DocumentId = "20397932", Source = null, ShowInOriginalSource = false, PermalinkUrl = "documents/20397932", WithoutFallbackUrl = null, WithoutHighlightingUrl = "documents/20397932?srcfrm=Dossiers&hl=0", RelatedDossierCount = 2},
                            new DocumentOptionResponseMetadata {DocumentId = "20321740", Source = null, ShowInOriginalSource = false, PermalinkUrl = "documents/20321740", WithoutFallbackUrl = null, WithoutHighlightingUrl = "documents/20321740?srcfrm=Dossiers&hl=0", RelatedDossierCount = 4},
                            new DocumentOptionResponseMetadata {DocumentId = "20312510", Source = null, ShowInOriginalSource = false, PermalinkUrl = "documents/20312510", WithoutFallbackUrl = null, WithoutHighlightingUrl = "documents/20312510?srcfrm=Dossiers&hl=0", RelatedDossierCount = 5},
                            new DocumentOptionResponseMetadata {DocumentId = "20373153", Source = null, ShowInOriginalSource = false, PermalinkUrl = "documents/20373153", WithoutFallbackUrl = null, WithoutHighlightingUrl = "documents/20373153?srcfrm=Dossiers&hl=0", RelatedDossierCount = 2}
                        }
                );
            }
            if (isIncludeSource)
            {
                documentOptionResponse.DocumentOptionResponseMetadata.AddRange(new List<DocumentOptionResponseMetadata> {
                            new DocumentOptionResponseMetadata {DocumentId = null, Source = "Compendium voor de Jaarrekening", ShowInOriginalSource = true, RelatedDossierCount = 2},
                            new DocumentOptionResponseMetadata {DocumentId = null, Source = "Intellectuele eigendom", ShowInOriginalSource = false, RelatedDossierCount = 1},
                            new DocumentOptionResponseMetadata {DocumentId = null, Source = "Praktijkgidsen Warenwet", ShowInOriginalSource = false, RelatedDossierCount = 0},
                            new DocumentOptionResponseMetadata {DocumentId = null, Source = "Handboek voor de fiscaal adviseur in de agrarische sector", ShowInOriginalSource = false, RelatedDossierCount = 2},
                            new DocumentOptionResponseMetadata {DocumentId = null, Source = "Fiscale beleggingsinstellingen", ShowInOriginalSource = false, RelatedDossierCount = 5}
                        }
                );
            }
            return documentOptionResponse;
        }

        /// <summary>
        /// Gets the dossier note option response.
        /// </summary>
        /// <returns>Returns dossier notes option response.</returns>
        private static DossierNoteOptionResponse GetDossierNoteOptionResponse()
        {
            var dossierNoteOptionResponse = new DossierNoteOptionResponse();
            dossierNoteOptionResponse.DossierNoteOptionResponseMetadata.AddRange(new List<DossierNoteOptionResponseMetadata>
            {
                new DossierNoteOptionResponseMetadata { DossierNoteId = 5299, UniqueId = "9d73c6a4-4986-4603-ad4f-55e2ab2e976c", NoteUrl = "https://www.lipsum.com/aboutus", Status = "PENDING"},
                new DossierNoteOptionResponseMetadata { DossierNoteId = 5300, UniqueId = "ff2f52bb-1301-4e18-9a73-5b3ff1768aa1", NoteUrl = "https://www.lipsum.com", Status = "PROCESSED"}
            });
            return dossierNoteOptionResponse;
        }

        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <value>
        /// The dossier documents.
        /// </value>
        private static ICollection<DossierDocument> DossierDocuments
        {
            get
            {
                return new List<DossierDocument> {   new DossierDocument {DossierNoteId = 114786, IsPendingNote = false},
                    new DossierDocument {DocumentId = "4548962"},
                    new DossierDocument {DossierNoteId = 114786, IsPendingNote = true} };
            }
        }

        #endregion
    }
}