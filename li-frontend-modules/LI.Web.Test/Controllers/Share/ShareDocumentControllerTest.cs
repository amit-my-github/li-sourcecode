using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search;
using LI.Core.Security;
using LI.Model.BusinessModel.Search;
using LI.Web.Controllers.Share;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Model;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Share
{
    /// <summary>
    /// Share document controller test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ShareDocumentControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ShareDocumentController _target;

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
            _target = new ShareDocumentController
            {
                LoggingService = MockLoggingServiceProxy,
                NoteService = MockNoteServiceProxy,
                UserManagementService = MockUserManagementServiceProxy,
                ResultSenderService = MockResultSenderServiceProxy,
                DossierManagementService = MockDossierManagementServiceProxy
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
        /// Scenario: User shares document with facebook social media and Title is getting empty in request.
        /// Expectation: User will get failure message. 
        /// </summary>
        [TestMethod]
        public void SocialMediaShareWithoutTitleTest()
        {
            var expectedStatus = ResponseStatus.Invalid;
            var socialMediaShareRequest = new SocialMediaShareRequest
            {
                ShareType = CommonConstants.Facebook,
                Url = "https://localhost/LIWeb/documents/11375797?srcfrm=basic+search&stext=recht",
                DocumentId = "1"
            };

            //Act
            var actual = _target.SocialMediaShare(socialMediaShareRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Json result is null");
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(expectedStatus, actual.Data.ToString());
        }

        /// <summary>
        /// Scenario: User shares document from document preview with facebook social media.
        /// Expectation: User will redirect to facebook page. 
        /// </summary>
        [TestMethod]
        public void SocialMediaFacebookShareTest()
        {
            //Arrange
            const string expectedUrl = @"https://www.facebook.com/dialog/feed?app_id=369765153071433;link=https%3a%2f%2flocalhost%2fLIWeb%2fdocuments%2f11375797%3fsrcfrm%3dbasic%2bsearch%26stext%3drecht;description=Rechtspraak.nl+-+ECLI%3aNL%3aGHARL%3a2014%3a7794+-+Gerechtshof+Arnhem-Leeuwarden+-+09-10-2014;redirect_uri=https%3a%2f%2flocalhost%2fLIWeb%2faccesstoken%2ffacebookfeedback";
            var socialMediaShareRequest = new SocialMediaShareRequest
            {
                ShareType = CommonConstants.Facebook,
                Title = "Rechtspraak.nl - ECLI:NL:GHARL:2014:7794 - Gerechtshof Arnhem-Leeuwarden - 09-10-2014",
                Url = "https://localhost/LIWeb/documents/11375797?srcfrm=basic+search&stext=recht",
                DocumentId = "1"
            };
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            //Act
            var actual = _target.SocialMediaShare(socialMediaShareRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Json result is null");
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(expectedUrl, actual.GetObject<string>("response"));
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: User shares document from document preview with facebook social media for pending note.
        /// Expectation: User will redirect to facebook page. 
        /// </summary>
        [TestMethod]
        public void SocialMediaFacebookShareForPendingNoteTest()
        {
            //Arrange
            const string expectedUrl = @"https://www.facebook.com/dialog/feed?app_id=369765153071433;link=https%3a%2f%2flocalhost%2fLIWeb%2fdocuments%2f11375797%3fsrcfrm%3dbasic%2bsearch%26stext%3drecht;description=Rechtspraak.nl+-+ECLI%3aNL%3aGHARL%3a2014%3a7794+-+Gerechtshof+Arnhem-Leeuwarden+-+09-10-2014;redirect_uri=https%3a%2f%2flocalhost%2fLIWeb%2faccesstoken%2ffacebookfeedback";
            var socialMediaShareRequest = new SocialMediaShareRequest
            {
                ShareType = CommonConstants.Facebook,
                Title = "Rechtspraak.nl - ECLI:NL:GHARL:2014:7794 - Gerechtshof Arnhem-Leeuwarden - 09-10-2014",
                Url = "https://localhost/LIWeb/documents/11375797?srcfrm=basic+search&stext=recht",
                DocumentId = "1",
                IsPendingNote = true
            };
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();
            MockNoteServiceProxy.Expect(x => x.GetUuidForPendingNote(1)).Return("a6bdcf18-1127-4998-823a-c6dfc2fb4e9e").IgnoreArguments();

            //Act
            var actual = _target.SocialMediaShare(socialMediaShareRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Json result is null");
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(expectedUrl, actual.GetObject<string>("response"));
            MockLoggingServiceProxy.VerifyAllExpectations();
            MockNoteServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: User shares document from document preview with twitter social media.
        /// Expectation: User will redirect to twitter page. 
        /// </summary>
        [TestMethod]
        public void SocialMediaTwitterShareTest()
        {
            //Arrange
            const string expectedUrl = @"https://twitter.com/intent/tweet?url=https%3a%2f%2flocalhost%2fLIWeb%2fdocuments%2f7581364%3fsrcfrm%3dbasic%2bsearch%26stext%3d%252c%2bZakelijke%2brechten;text=Groene+Serie+Zakelijke+rechten%2c+4-5+Gereserveerd+bij%3a+Burgerlijk+Wetboek+Boek+5%2c+Artikel+109+%5bSplitsing%5d";
            var socialMediaShareRequest = new SocialMediaShareRequest
            {
                ShareType = CommonConstants.Twitter,
                Title = "Groene Serie Zakelijke rechten, 4-5 Gereserveerd bij: Burgerlijk Wetboek Boek 5, Artikel 109 [Splitsing]",
                Url = "https://localhost/LIWeb/documents/7581364?srcfrm=basic+search&stext=%2c+Zakelijke+rechten",
                DocumentId = "2"
            };
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            //Act
            var actual = _target.SocialMediaShare(socialMediaShareRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Json result is null");
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(expectedUrl, actual.GetObject<string>("response"));
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: User shares document from document preview with linkedin social media.
        /// Expectation: User will redirect to linkedin page. 
        /// </summary>
        [TestMethod]
        public void SocialMediaLinkedInShareTest()
        {
            //Arrange
            const string expectedUrl = @"http://www.linkedin.com/shareArticle?mini=true;url=https%3a%2f%2flocalhost%2fLIWeb%2fdocuments%2f7580313%3fsrcfrm%3dbasic%2bsearch%26stext%3d%252c%2bZakelijke%2brechten&amp;title=Groene+Serie+Zakelijke+rechten%2c+23+Een+zakelijk+recht+bij%3a+Burgerlijk+Wetboek+Boek+5%2c+Artikel+1+%5bAlg%5b...%5d";
            var socialMediaShareRequest = new SocialMediaShareRequest
            {
                ShareType = CommonConstants.LinkedIn,
                Title = "Groene Serie Zakelijke rechten, 23 Een zakelijk recht bij: Burgerlijk Wetboek Boek 5, Artikel 1 [Alg[...]",
                Url = "https://localhost/LIWeb/documents/7580313?srcfrm=basic+search&stext=%2c+Zakelijke+rechten",
                DocumentId = "3"
            };
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            //Act
            var actual = _target.SocialMediaShare(socialMediaShareRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Json result is null");
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(expectedUrl, actual.GetObject<string>("response"));
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Shares the search result common test.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="shareOrExportType">Type of the share or export</param>
        /// <param name="documentId">The document identifier.</param>
        private void ShareSearchResultCommonTest(List<ShareSocialMediaViewModel> model, string shareOrExportType, string documentId)
        {
            //Arrange
            var shareSearchResultRequest = new ShareSearchResultRequest { ShareSocialMediaViewModel = model, SelectedDocId = documentId, Hash = DataValidator.GetHash(documentId), ShareOrExportType = shareOrExportType, IsExportSubDossierCall = true, SubDossierId = 1 };

            //Act
            var actual = _target.ShareSearchResult(shareSearchResultRequest) as PartialViewResult;

            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as ShareSearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(documentId, viewModel.SelectedDocId);
            Assert.AreEqual(shareOrExportType, viewModel.ShareOrExportType);
        }

        /// <summary>
        /// Scenario: User clicks on pdf link from dossier preview.
        /// Expectation: Shared dossier light box will display. 
        /// </summary>
        [TestMethod]
        public void ShareSearchResultDossierTest()
        {
            ShareSearchResultCommonTest(new List<ShareSocialMediaViewModel>(), DocumentExportType.DossierExportPdf, "785");
        }

        /// <summary>
        /// Scenario: User clicks on xml link from dossier preview.
        /// Expectation: Shared dossier light box will display. 
        /// </summary>
        [TestMethod]
        public void ShareSearchResultExportXmlDossierTest()
        {
            ShareSearchResultCommonTest(new List<ShareSocialMediaViewModel>(), DocumentExportType.DossierExportXml, "785");
        }

        /// <summary>
        /// Scenario: User is in search result page and select multiple documents.
        /// Expectation: Shared dossier light box will display. 
        /// </summary>
        [TestMethod]
        public void ShareSearchResultWithMultipleDocumentsTest()
        {
            ShareSearchResultCommonTest(TestData.ShareSocialMediaViewModelWithMultipleDocuments, DocumentExportType.ShareFromSocialMedia, "785");
        }

        /// <summary>
        /// Scenario: User is in search result page and he clicks on share link from document preview
        /// Expectation: Shared dossier light box will display. 
        /// </summary>
        [TestMethod]
        public void ShareSearchResultTest()
        {
            ShareSearchResultCommonTest(TestData.ShareSocialMediaViewModel, DocumentExportType.ShareFromSocialMedia, "785");
        }


        /// <summary>
        /// Scenario: User clicks on pdf link from dossier preview but dossier id and hash value is different.
        /// Expectation: Shared dossier light box will display. 
        /// </summary>
        [TestMethod]
        public void ShareSearchResultDossierWithInvalidHashValueTest()
        {
            //Arrange
            var model = new List<ShareSocialMediaViewModel>();
            var shareSearchResultRequest = new ShareSearchResultRequest {SelectedDocId = "999", ShareSocialMediaViewModel = model, Hash = DataValidator.GetHash("998"), SubDossierId = 1 };

            //Act

            var actual = _target.ShareSearchResult(shareSearchResultRequest) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User is in dossier result page and he clicks on share link from dossier note preview
        /// Expectation: Shared dossier light box will display. 
        /// </summary>
        [TestMethod]
        public void ShareSearchResultWithDossierNoteTest()
        {
            //Arrange
            const string expectedUrl = "https://localhost/LIWeb/Permalink?dnid=5edead66-d998-4d50-9082-cf1646623785";
            MockNoteServiceProxy.Expect(x => x.GetDossierNotePermalinkByNoteId(0)).Return(expectedUrl).IgnoreArguments();
            var model = TestData.ShareSocialMediaViewModelList;
            var shareSearchResultRequest = new ShareSearchResultRequest { ShareSocialMediaViewModel = model, Hash = "", ShareOrExportType = DocumentExportType.ShareFromSocialMedia, IsExportSubDossierCall = false, SubDossierId = 1 };

            //Act
            var actual = _target.ShareSearchResult(shareSearchResultRequest) as PartialViewResult;

            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as ShareSearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(DocumentExportType.ShareFromSocialMedia, viewModel.ShareOrExportType);
            Assert.AreEqual(TestData.ShareSocialMediaViewModelList[0].DocumentId, viewModel.ShareSocialMediaRequestViewModel.DocumentId);
            Assert.AreEqual(TestData.ShareSocialMediaViewModelList[0].Title, viewModel.ShareSocialMediaRequestViewModel.Title);
            Assert.AreEqual(expectedUrl, viewModel.ShareSocialMediaRequestViewModel.Url);
        }

        /// <summary>
        /// Scenario: User shares document from document preview from search result page.
        /// Expectation: Selected document shared successfully and lightbox will close. 
        /// </summary>
        [TestMethod]
        public void ShareTest()
        {
            //Arrange
            MockResultSenderServiceProxy.Expect(x => x.Send(null)).Return(ResponseStatus.Success).IgnoreArguments();
            var request = new ShareResultRequest
            {
                EmailRequest = TestData.EmailResultRequestModel,
                EmailSubject = "Test Email",
                EmailGreeting = "Hello",
                EmailSignature = "Regards /n xyz",
                IsSendCopyToYourself = true,
                OtherEmailAddress = "testuser@test.comx",
                EmailList = TestData.CopyToItemList,
                IsShareEmail = true,
                DossierId = null,
                Hash = ""
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.Share(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(true, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: User shares document from document preview from search result page.
        /// Expectation: Selected document shared successfully and lightbox will close. 
        /// </summary>
        [TestMethod]
        public void ShareWithDocumentNotFoundTest()
        {
            //Arrange
            MockResultSenderServiceProxy.Expect(x => x.Send(null)).Return(ResponseStatus.DocumentNotFound).IgnoreArguments();
            var request = new ShareResultRequest
            {
                EmailRequest = TestData.EmailResultRequestModel,
                EmailSubject = "Test Email",
                EmailGreeting = "Hello",
                EmailSignature = "Regards /n xyz",
                IsSendCopyToYourself = true,
                OtherEmailAddress = "testuser@test.comx",
                EmailList = TestData.CopyToItemList,
                IsShareEmail = true,
                DossierId = null,
                Hash = ""
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.Share(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.ExportDossierToPdfNoDocumentFoundOrNoAccessMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: User shares document from document preview from search result page but he does not have access to share.
        /// Expectation: Test method should return bad request status code. 
        /// </summary>
        [TestMethod]
        public void ShareWithNoAccessTest()
        {
            //Arrange
            MockResultSenderServiceProxy.Expect(x => x.Send(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();
            var request = new ShareResultRequest
            {
                EmailRequest = TestData.EmailResultRequestModel,
                EmailSubject = "Test Email",
                EmailGreeting = "Hello",
                EmailSignature = "Regards \n xyz",
                IsSendCopyToYourself = true,
                OtherEmailAddress = "testuser@test.comx",
                EmailList = TestData.CopyToItemList,
                IsShareEmail = true,
                DossierId = null,
                Hash = ""
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.Share(request) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User shares dossier which he does not has any access from dossier preview from dossier overview page. User clicks on pdf link from dossier perview.
        /// Expectation: Shared dossier light box will display error message with no access. 
        /// </summary>
        [TestMethod]
        public void ShareDossierDocumentTest()
        {
            //Arrange
            MockDossierManagementServiceProxy.Expect(x => x.ExportDossier(null)).Return(ResponseStatus.DocumentNotFound).IgnoreArguments();
            var request = new ShareResultRequest
            {
                EmailRequest = null,
                EmailSubject = "Test Email",
                EmailText = "This is Test email data",
                IsSendCopyToYourself = false,
                OtherEmailAddress = "testuser@test.comx, ",
                IsShareEmail = false,
                DossierId = 1950,
                Hash = DataValidator.GetHash("1950")
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.Share(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.ExportDossierToPdfNoDocumentFoundOrNoAccessMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Share with null request.
        /// Expectation: Result should be as expected. 
        /// </summary>
        [TestMethod]
        public void ShareWithNullRequest()
        {
            //Arrange
            const int expectedStatusCode = (int)HttpStatusCode.BadRequest;

            //Act
            var actual = _target.Share(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatusCode, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Share without email addresses in request.
        /// Expectation: Result should be as expected. 
        /// </summary>
        [TestMethod]
        public void ShareWithoutEmail()
        {
            //Act
            var actual = _target.Share(new ShareResultRequest()) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.SearchResultsEmailSearchResultsEmailNotBlank, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: User wants to generate the pdf of the dossier document but dossier is empty and dossier is shared by another user.
        /// Expectation: Result should not be null and return with error message of no document found.
        /// </summary>
        [TestMethod]
        public void ShareDossierDocumentWhenNoDocumentFoundTest()
        {
            //Arrange
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            MockDossierManagementServiceProxy.Expect(x => x.ExportDossier(null)).Return(ResponseStatus.DocumentNotFound).IgnoreArguments();
            var request = new ShareResultRequest
            {
                EmailRequest = null,
                EmailSubject = "Test Email",
                EmailText = "This is Test email data",
                IsSendCopyToYourself = false,
                OtherEmailAddress = "testuser@test.comx",
                IsShareEmail = false,
                DossierId = 1950,
                Hash = DataValidator.GetHash("1950")
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.Share(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.ExportDossierToPdfNoDocumentFoundOrNoAccessMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: User wants to generate the pdf of the dossier document but user has no access to the dossier and dossier is shared by another user.
        /// Expectation: Result should not be null and return with error message of no access.
        /// </summary>
        [TestMethod]
        public void ShareDossierDocumentWhenNoAccessTest()
        {
            //Arrange
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            MockDossierManagementServiceProxy.Expect(x => x.ExportDossier(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();
            var request = new ShareResultRequest
            {
                EmailRequest = null,
                EmailSubject = "Test Email",
                EmailText = "This is Test email data",
                IsSendCopyToYourself = false,
                OtherEmailAddress = "testuser@test.comx",
                IsShareEmail = false,
                DossierId = 1950,
                Hash = DataValidator.GetHash("1950")
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.Share(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.NoAccess, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: User wants to generate the pdf of the dossier document but user has no access to the dossier and dossier is shared by another user.
        /// Expectation: Result should not be null and return with error message of no access.
        /// </summary>
        [TestMethod]
        public void ShareDossierDocumentWhenSuccessTest()
        {
            //Arrange
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            MockDossierManagementServiceProxy.Expect(x => x.ExportDossier(null)).Return(ResponseStatus.Success).IgnoreArguments();
            var request = new ShareResultRequest
            {
                EmailRequest = null,
                EmailSubject = "Test Email",
                EmailText = "This is Test email data",
                IsSendCopyToYourself = false,
                OtherEmailAddress = "testuser@test.comx",
                IsShareEmail = false,
                DossierId = 1950,
                Hash = DataValidator.GetHash("1950")
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.Share(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: User shares dossier from dossier preview from dossier overview page. User clicks on pdf link from dossier perview. But dossier id and hash value is different
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void ShareDossierDocumentWithInvalidHashValueTest()
        {
            //Arrange
            var request = new ShareResultRequest
            {
                EmailRequest = null,
                EmailSubject = "Test Email",
                EmailText = "This is Test email data",
                IsSendCopyToYourself = false,
                OtherEmailAddress = "testuser@test.comx",
                IsShareEmail = false,
                DossierId = 1248,
                Hash = DataValidator.GetHash("1264")
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.Share(request) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User shares dossier from dossier preview from dossier overview page. User clicks on pdf link from dossier perview. But email address is wrong
        /// Expectation: Shared dossier light box will display error message with wrong email address. 
        /// </summary>
        [TestMethod]
        public void ShareDossierDocumentWithInvalidEmailAddressTest()
        {
            //Arrange
            var request = new ShareResultRequest
            {
                EmailRequest = null,
                EmailSubject = "Test Email",
                EmailText = "This is Test email data",
                IsSendCopyToYourself = false,
                OtherEmailAddress = "testuser.comx",
                IsShareEmail = false,
                DossierId = 2450,
                Hash = DataValidator.GetHash("2450")
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.Share(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.SearchResultsEmailSearchResultsEmailIsValidation, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: User shares dossier from dossier preview from dossier overview page. User clicks on pdf link from dossier perview.
        /// Expectation: Selected dossier shared successfully and lightbox will close.
        /// </summary>
        [TestMethod]
        public void ShareDossierDocumentWithSuccessTest()
        {
            //Arrange
            MockDossierManagementServiceProxy.Expect(x => x.ExportDossier(null)).Return(ResponseStatus.Success).IgnoreArguments();
            var request = new ShareResultRequest
            {
                EmailRequest = null,
                EmailSubject = "Test Email",
                EmailText = "This is Test email data",
                IsSendCopyToYourself = false,
                OtherEmailAddress = "testuser@test.comx",
                IsShareEmail = false,
                DossierId = 2045,
                Hash = DataValidator.GetHash("2045")
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.Share(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(true, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: User shares document from search result page and user not enter greeting and signature text.
        /// Expectation: Selected document shared successfully and lightbox will close. 
        /// </summary>
        [TestMethod]
        public void ShareWhenEmptyGreetingAndSignatureTextTest()
        {
            //Arrange
            MockResultSenderServiceProxy.Expect(x => x.Send(null)).Return(ResponseStatus.Success).IgnoreArguments();
            var request = new ShareResultRequest
            {
                IsSendCopyToYourself = true,
                IsShareEmail = true,
                EmailRequest = new EmailSearchResultRequest
                {
                    SearchType = Web.Core.General.WebConstants.SearchType.BasicSearch,
                    IsEmailToOwner = true
                }
            };
            request.EmailRequest.SelectedDocuments.AddRange(new List<EmailResultDocumentMetadata> { new EmailResultDocumentMetadata { DocumentId = "4235365" } });

            //Act
            var actual = _target.Share(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(true, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test method for DeleteRecentEmailAddress for null email address.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void DeleteRecentEmailAddressWithNullTest()
        {
            //Act
            var actual = _target.DeleteRecentEmailAddress(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for DeleteRecentEmailAddress.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void DeleteRecentEmailAddressForSuccessTest()
        {
            //Arrange
            const string email = "abc@xx.comx";
            const int userId = 115946;
            SessionManager.UserId = 115946;
            MockUserManagementServiceProxy.Expect(x => x.DeleteRecentEmailAddress(userId, email)).Return(ResponseStatus.Success);

            //Act
            var actual = _target.DeleteRecentEmailAddress(email) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.IsFalse(actual.GetObject<bool>("selfRedirect"));
            Assert.IsFalse(actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test method for DeleteRecentEmailAddress.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void DeleteRecentEmailAddressForNotFoundTest()
        {
            //Arrange
            const string email = "abc@xx.comx";
            const int userId = 115946;
            SessionManager.UserId = 115946;
            MockUserManagementServiceProxy.Expect(x => x.DeleteRecentEmailAddress(userId, email)).Return(ResponseStatus.NotFound);

            //Act
            var actual = _target.DeleteRecentEmailAddress(email) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.IsFalse(actual.GetObject<bool>("selfRedirect"));
            Assert.IsFalse(actual.GetObject<bool>("pageRefresh"));
        }

        #endregion
    }
}
