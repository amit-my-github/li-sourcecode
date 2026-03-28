using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Documents.DocumentAnnotationHighlightedText;
using LI.ServiceProxy.Document;
using LI.Web.Controllers.Document;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Core.Security;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Model.Document;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel.Document;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Document
{
    /// <summary>
    /// Document annotation highlighted text controller test class
    /// </summary>
    [TestClass]
    public class DocumentAnnotationHighlightedTextControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private DocumentAnnotationHighlightedTextController _target;

        /// <summary>
        /// The mock document open service manager
        /// </summary>
        private IDocumentAnnotationHighlightedTextServiceProxy _mockDocumentAnnotationHighlightedTextService;

        /// <summary>
        /// The mock logging service proxy
        /// </summary>
        private ILoggingManager _mockLoggingManager;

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
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDocumentAnnotationHighlightedTextService = MockRepository.GenerateMock<IDocumentAnnotationHighlightedTextServiceProxy>();
            _mockLoggingManager = MockRepository.GenerateMock<ILoggingManager>();
            _target = new DocumentAnnotationHighlightedTextController
            {
                DocumentAnnotationHighlightedTextService = _mockDocumentAnnotationHighlightedTextService,
                LogManager = _mockLoggingManager
            };
            CommonFunction.ShowDocumentHighlightedAnnotation = MockFeature;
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
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange 
            var request = new HighlightedAnnotationRequest
            {
                Source = "25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019",
                ReturnUrl = "https://localhost/liweb/sources?fq=Source_HF%3A0%7C450_Overheidspublicaties&fq=LawArea%3AAlgemeen",
            };
            _mockDocumentAnnotationHighlightedTextService.Expect(x => x.GetSourceIdBySource("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019")).Return(11165).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            SessionManager.UserId = TestUserData.UserId;
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "192.168.10.000" } };
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/LIWeb/?fq=25%20jaar%20Awb%20In%20eenheid%20en%20verscheidenheid%20-%20druk%3A%201%20-%202019&ru=https://localhost/liweb/sources?fq=Source_HF%3A0%7C450_Overheidspublicaties&fq=LawArea%3AAlgemeen", UriKind.Absolute));
            context.Stub(x => x.Request).Return(mockRequest);
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as DocumentHighlightViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(request.Source, viewModel.Source);
            Assert.AreEqual(11165, viewModel.SourceId);
            Assert.AreEqual("https://localhost/liweb/sources?fq=Source_HF%3A0%7C450_Overheidspublicaties&fq=LawArea%3AAlgemeen", viewModel.ReturnUrl);
        }

        /// <summary>
        /// Scenario: Test Index action without url request.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void IndexWithoutUrlTest()
        {
            //Arrange 
            var request = new HighlightedAnnotationRequest
            {
                Source = "25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019"
            };
            _mockDocumentAnnotationHighlightedTextService.Expect(x => x.GetSourceIdBySource("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019")).Return(11165).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            SessionManager.UserId = TestUserData.UserId;
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as DocumentHighlightViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(request.Source, viewModel.Source);
            Assert.AreEqual(11165, viewModel.SourceId);
        }

        /// <summary>
        /// Scenario: Test method when feature is not active for user.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void IndexFeatureIsDisableTest()
        {
            //Arrange
            var request = new HighlightedAnnotationRequest
            {
                Source = "25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019"
            };
            MockFeature.Expect(x => x.IsEnable()).Return(false);
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as DocumentHighlightViewModel;
            Assert.AreEqual(TextResources.NoAccessErrorSub, viewModel.ValidationMessage);
        }

        /// <summary>
        /// Scenario: Test Index action When no source requested.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void IndexWithoutSourceTest()
        {
            //Act
            var actual = _target.Index(new HighlightedAnnotationRequest()) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as DocumentHighlightViewModel;
            Assert.IsNotNull(viewModel);
        }

        /// <summary>
        /// Scenario: Test Index action When null requested.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void IndexNullRequestTest()
        {
            //Act
            var actual = _target.Index(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test "Save" action method to save document annotation highlighted text with source with signed-in user test.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void SaveDocumentAnnotationHighlightedTextTest()
        {
            //Arrange
            var request = new DocumentAnnotationHighlightedTextRequest
            {
                SourceId = 11165,
                PageNumber = 39,
                AnnotationId = "c6cd8174-4d40-bd31-78f9-57b22770c064",
                HighlightedText = "Artikel 107, tweede lid, van de Grondwet"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            _mockDocumentAnnotationHighlightedTextService.Expect(x => x.Save(request)).Return(true).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);

            //Act
            var actual = _target.Save(DocumentHighlightedAnnotationRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test "Save" action method with null request
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void SaveDocumentAnnotationHighlightedTextWithNullRequestTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            MockFeature.Expect(x => x.IsEnable()).Return(true);

            //Act
            var actual = _target.Save(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test "Save" action method without source id request
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void SaveDocumentAnnotationHighlightedTextWithoutSourceIdTest()
        {
            //Arrange
            var request = DocumentHighlightedAnnotationRequest;
            request.SourceId = 0;
            SessionManager.UserId = TestUserData.UserId;
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test "Search" action method to get the document annotation highlighted texts when feature enable test.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentAnnotationTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            _mockDocumentAnnotationHighlightedTextService.Expect(x => x.GetDocumentAnnotationHighlightedTexts(DocumentAnnotationHighlightedTextRequest)).Return(DocumentAnnotationHighlightedTextResponse).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);

            //Act
            var actual = _target.Search(HighlightedAnnotationViewModel);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.GetObject<bool>("success"));
            var response = actual.GetObject<DocumentAnnotationHighlightedTextResponse>("response");
            Assert.IsNotNull(response);
            Assert.AreEqual(DocumentAnnotationHighlightedTextResponse.AnnotationHighlightedTexts.Count, response.AnnotationHighlightedTexts.Count);
            Assert.AreEqual(DocumentAnnotationHighlightedTextResponse.Navigation.Count, response.Navigation.Count);
            Assert.AreEqual(DocumentAnnotationHighlightedTextResponse.Breadcrumb.Count, response.Breadcrumb.Count);
            Assert.AreEqual(6, response.AnnotationHighlightedTexts.Count);
            Assert.AreEqual("ff648eaf-010e-5910 - 7610 - 6fa144704fb8", response.AnnotationHighlightedTexts.ElementAt(0).AnnotationId);
            Assert.AreEqual("Benthams ideale koepelgevangenis waarin een bewaker vanuit het centrum alziend toezicht houdt op de gevangenen", response.AnnotationHighlightedTexts.ElementAt(0).HighlightedText);
            Assert.AreEqual(1, response.AnnotationHighlightedTexts.ElementAt(0).Id);
            Assert.AreEqual(11165, response.AnnotationHighlightedTexts.ElementAt(0).SourceId);
            Assert.AreEqual(37, response.AnnotationHighlightedTexts.ElementAt(0).PageNumber);
            Assert.AreEqual("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019", response.AnnotationHighlightedTexts.ElementAt(0).Source);
            Assert.AreEqual(7, response.Navigation.Count);
            Assert.AreEqual("Verzekerd van toezicht - druk: 2 - 2010", response.Navigation.ElementAt(0).DisplayText);
            Assert.AreEqual(10704, response.Navigation.ElementAt(0).Value);
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentAnnotationWithNullRequestTest()
        {
            //Act
            var actual = _target.Search(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: User search with unavailable the document annotation highlighted texts.
        /// Expectation: Actual values should return success as false.
        /// </summary>
        [TestMethod]
        public void SearchWithNoDataFoundTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            _mockDocumentAnnotationHighlightedTextService.Expect(x => x.GetDocumentAnnotationHighlightedTexts(DocumentAnnotationHighlightedTextRequest)).Return(null).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Search(HighlightedAnnotationViewModel);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test search method when exception was raised.
        /// Expectation: Result should not be null and returns the error message.
        /// </summary> 
        [TestMethod]
        public void SearchExceptionTest()
        {
            //Arrange
            _mockDocumentAnnotationHighlightedTextService.Expect(x => x.GetDocumentAnnotationHighlightedTexts(null)).Throw(new HttpException("invalid data")).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            MockLoggingManager.Expect(x => x.LogException(null, null)).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Search(HighlightedAnnotationViewModel);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.ClientSideApplicationErrorMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: User clicks on preview icon which have values. 
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetPreviewTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            _mockDocumentAnnotationHighlightedTextService.Expect(x => x.GetPreview(DocumentAnnotationHighlightedTextPreviewRequest)).Return(DocumentAnnotationHighlightedTextPreviewResponse).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.GetPreview(HighlightedAnnotationPreviewRequest);

            //Assert
            Assert.IsNotNull(actual);
            var response = actual.GetObject<DocumentAnnotationHighlightedTextPreviewResponse>("response");
            Assert.IsNotNull(response);
            Assert.AreEqual(DocumentAnnotationHighlightedTextPreviewResponse.AddedDate, response.AddedDate);
            Assert.AreEqual("Wolters Kluwer", response.Publisher);
            Assert.AreEqual("25 jaar Awb In eenheid en verscheidenheid - druk: [...]", response.Title);
            Assert.AreEqual("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019", response.DisplayCode);
            Assert.AreEqual("9789013152944", response.IsbnIssn);
            Assert.AreEqual(5, response.Authors.Count());
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Actual values should return success, selfRedirect and pageRefresh value as false.
        /// </summary>
        [TestMethod]
        public void GetPreviewWithNullRequestTest()
        {
            // Arrange
            _mockDocumentAnnotationHighlightedTextService.Expect(x => x.GetPreview(null)).Return(null).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            SessionManager.UserId = TestUserData.UserId;
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.GetPreview(HighlightedAnnotationPreviewRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test "Delete" action method with null request
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void DeleteDocumentAnnotationHighlightedTextWithNullRequestTest()
        {
            //Act
            var actual = _target.Delete(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: When requested to delete.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void DeleteDocumentAnnotationHighlightedTextTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            var sourceId = DeleteDocumentHighlightedAnnotationRequest.SourceId;
            var annotationId = DeleteDocumentHighlightedAnnotationRequest.AnnotationId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            _mockDocumentAnnotationHighlightedTextService.Expect(x => x.Delete(TestUserData.UserId, sourceId, annotationId)).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);

            //Act
            var actual = _target.Delete(DeleteDocumentHighlightedAnnotationRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test "Delete" action method without source id request
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void DeleteDocumentAnnotationHighlightedTextWithoutSourceIdTest()
        {
            //Arrange
            var request = DeleteDocumentHighlightedAnnotationRequest;
            request.SourceId = 0;
            SessionManager.UserId = TestUserData.UserId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            MockFeature.Expect(x => x.IsEnable()).Return(true);

            //Act
            var actual = _target.Delete(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsFalse((bool)actual.Data);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the document highlighted annotation request.
        /// </summary>
        /// <value>
        /// The document highlighted annotation request.
        /// </value>
        private static DocumentHighlightedAnnotationRequest DocumentHighlightedAnnotationRequest => new DocumentHighlightedAnnotationRequest
        {
            SourceId = 11165,
            PageNumber = 39,
            AnnotationId = "c6cd8174-4d40-bd31-78f9-57b22770c064",
            HighlightedText = "Artikel 107, tweede lid, van de Grondwet"
        };

        /// <summary>
        /// Gets the document annotation highlighted text request.
        /// </summary>
        /// <value>
        /// The document annotation highlighted text request.
        /// </value>
        private static DocumentAnnotationHighlightedTextRequest DocumentAnnotationHighlightedTextRequest => new DocumentAnnotationHighlightedTextRequest
        {
            StartOffset = 20,
            SourceId = 11165,
            SearchText = string.Empty
        };

        /// <summary>
        /// Gets the highlighted annotation view model.
        /// </summary>
        /// <value>
        /// The highlighted annotation view model.
        /// </value>
        private static DocumentHighlightViewModel HighlightedAnnotationViewModel => new DocumentHighlightViewModel
        {
            StartOffset = 20,
            SourceId = 11165,
            SearchText = string.Empty
        };

        /// <summary>
        /// Gets the document annotation highlighted text response.
        /// </summary>
        /// <value>
        /// The document annotation highlighted text response.
        /// </value>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Search.SourceSearch.SourceBreadcrumb.set_Text(System.String)")]
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Awb")]
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "druk")]
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "eenheid")]
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "verscheidenheid")]
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "jaar")]
        private static DocumentAnnotationHighlightedTextResponse DocumentAnnotationHighlightedTextResponse
        {
            get
            {
                var documentAnnotationHighlightedTextResponse = new DocumentAnnotationHighlightedTextResponse();
                documentAnnotationHighlightedTextResponse.AnnotationHighlightedTexts.AddRange(DocumentAnnotationHighlightedTextDetails);
                documentAnnotationHighlightedTextResponse.Breadcrumb.Add(new LI.Model.BusinessModel.Search.SourceSearch.SourceBreadcrumb
                {
                    Index = 0,
                    IsNegative = false,
                    Text = "25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019",
                    Type = "NAVIGATION"
                });
                documentAnnotationHighlightedTextResponse.Navigation.AddRange(NavigationItems);
                documentAnnotationHighlightedTextResponse.Count = 6;
                documentAnnotationHighlightedTextResponse.Status = ResponseStatus.Success;
                return documentAnnotationHighlightedTextResponse;
            }
        }

        /// <summary>
        /// Gets the document annotation highlighted text details.
        /// </summary>
        /// <value>
        /// The document annotation highlighted text details.
        /// </value>
        private static ICollection<DocumentAnnotationHighlightedTextDetail> DocumentAnnotationHighlightedTextDetails => new List<DocumentAnnotationHighlightedTextDetail>
        {
            new DocumentAnnotationHighlightedTextDetail
            {
                AddedDate = new DateTime(2023, 08, 31, 0, 0, 0, DateTimeKind.Unspecified),
                AnnotationId = "ff648eaf-010e-5910 - 7610 - 6fa144704fb8",
                DossierNoteId = null,
                DossierNoteText = null,
                HighlightedText = "Benthams ideale koepelgevangenis waarin een bewaker vanuit het centrum alziend toezicht houdt op de gevangenen",
                Id = 1,
                PageNumber = 37,
                Source = "25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019",
                SourceId = 11165
            },
            new DocumentAnnotationHighlightedTextDetail
            {
                Id = 2,
                SourceId = 11639,
                PageNumber = 51,
                HighlightedText = "art. 4:202 lid 3 jo. art. 4:211 lid 3 BW",
                AnnotationId = "ce960ba9-07b5-ffed-e6ea-40de98518e9b",
                Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1",
                AddedDate = new DateTime(2023, 08, 30, 0, 0, 0, DateTimeKind.Unspecified),
                DossierNoteId = 10923,
                DossierNoteText = "<span>Dieben, E.M.; Hart 't, F.M.A., <em>Klantbelang Centraal - druk: 1 - 2012</em>, Paris, 2012</span><p> Klantbelang Centraal maakt deel uit van de Financieel Juridische Reeks. De reeks bevat financieeljuridische uitgaven waarin de wet- en regelgeving op toegankelijke wijze wordt uitgediept.</p>"
            },
            new DocumentAnnotationHighlightedTextDetail
            {
                Id = 3,
                SourceId = 100173,
                PageNumber = 64,
                HighlightedText = "De rechtbank en het hof Den Haag hebben Urgenda",
                AnnotationId = "28040b01-3cbe-df6a-ca64-26e15bdb746f",
                AddedDate = new DateTime(2023, 08, 28, 0, 0, 0, DateTimeKind.Unspecified),
                DossierNoteId = null,
                DossierNoteText = null,
                Source = "2030: Het juridische instrumentarium voor mitigatie van klimaatverandering, energietransitie en adaptatie in Nederland - druk: 1 - 2020"
            },
            new DocumentAnnotationHighlightedTextDetail
            {
                Id = 4,
                SourceId = 106809,
                PageNumber = 470,
                HighlightedText = "Goederenrechtelijke",
                AnnotationId = "f1d87377-8487-25f1-4b95-5aa0b74f8531",
                AddedDate = new DateTime(2023, 08, 28, 0, 0, 0, DateTimeKind.Unspecified),
                DossierNoteId = null,
                DossierNoteText = null,
                Source = "Goederenrecht - druk: 7 - 2022"
            },
            new DocumentAnnotationHighlightedTextDetail
            {
                Id = 5,
                SourceId = 11018,
                PageNumber = 3,
                HighlightedText = "Bundel samengesteld onder redactie van Mr. E.M. Dieben Mr. F.M.A. ’t Hart Mr. E.M. (Eva) Dieben is werkzaam als senior jurist ‘regulatory’ bij AEGON NV Mr. F.M.A. (Frank) ’t Hart is als advocaat verbonden aan Hart advocaten N.V. te Amsterdam",
                AnnotationId = "2010d50d-a39b-b54f-8065-ce12640105c0",
                AddedDate = new DateTime(2023, 08, 25, 0, 0, 0, DateTimeKind.Unspecified),
                DossierNoteId = null,
                DossierNoteText = null,
                Source = "Klantbelang Centraal - druk: 1 - 2012"
            },
            new DocumentAnnotationHighlightedTextDetail
            {
                Id = 6,
                SourceId = 10704,
                PageNumber = 8,
                HighlightedText = "tweede",
                AnnotationId = "68f45079-b8d6-6eb0-4d46-18f26fef2029",
                AddedDate = new DateTime(2023, 08, 22, 0, 0, 0, DateTimeKind.Unspecified),
                DossierNoteId = null,
                DossierNoteText = null,
                Source = "Verzekerd van toezicht - druk: 2 - 2010"
            }
        };

        /// <summary>
        /// Gets the navigation items.
        /// </summary>
        /// <value>
        /// The navigation items.
        /// </value>
        private static ICollection<NavigationItem> NavigationItems => new List<NavigationItem>
        {
            new NavigationItem
            {
                DisplayText = "Verzekerd van toezicht - druk: 2 - 2010",
                IsSelected = false,
                Value = 10704
            },
            new NavigationItem
            {
                DisplayText = "Klantbelang Centraal - druk: 1 - 2012",
                IsSelected = false,
                Value = 11018
            },
            new NavigationItem
            {
                DisplayText = "25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019",
                IsSelected = false,
                Value = 11165
            },
            new NavigationItem
            {
                DisplayText = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1",
                IsSelected = false,
                Value = 11639
            },
            new NavigationItem
            {
                DisplayText = "De Koning in het Nederlandse staatsrecht - druk: 1 - 2005",
                IsSelected = false,
                Value = 11658
            },
            new NavigationItem
            {
                DisplayText = "2030: Het juridische instrumentarium voor mitigatie van klimaatverandering, energietransitie en adaptatie in Nederland - druk: 1 - 2020",
                IsSelected = false,
                Value = 100173
            },
            new NavigationItem
            {
                DisplayText = "Goederenrecht - druk: 7 - 2022",
                IsSelected = false,
                Value = 106809
            }
        };

        /// <summary>
        /// Gets the highlighted annotation preview request.
        /// </summary>
        /// <value>
        /// The highlighted annotation preview request.
        /// </value>
        private static DocumentHighlightViewModel HighlightedAnnotationPreviewRequest => new DocumentHighlightViewModel
        {
            SourceId = 11165,
            AnnotationId = "ff648eaf-010e-5910 - 7610 - 6fa144704fb8"
        };

        /// <summary>
        /// Gets the document annotation highlighted text preview request.
        /// </summary>
        /// <value>
        /// The document annotation highlighted text preview request.
        /// </value>
        private static DocumentAnnotationHighlightedTextPreviewRequest DocumentAnnotationHighlightedTextPreviewRequest => new DocumentAnnotationHighlightedTextPreviewRequest
        {
            UserId = 114978,
            SourceId = 11165,
            AnnotationId = "ff648eaf-010e-5910 - 7610 - 6fa144704fb8"
        };

        /// <summary>
        /// Gets the delete document highlighted annotation request.
        /// </summary>
        /// <value>
        /// The delete document highlighted annotation request.
        /// </value>
        private static DocumentHighlightedAnnotationRequest DeleteDocumentHighlightedAnnotationRequest => new DocumentHighlightedAnnotationRequest
        {
            SourceId = 11165,
            AnnotationId = "ff648eaf-010e-5910 - 7610 - 6fa144704fb8"
        };

        /// <summary>
        /// Gets the document annotation highlighted text preview response.
        /// </summary>
        /// <value>
        /// The document annotation highlighted text preview response.
        /// </value>
        private static DocumentAnnotationHighlightedTextPreviewResponse DocumentAnnotationHighlightedTextPreviewResponse => new DocumentAnnotationHighlightedTextPreviewResponse
        {
            AddedDate = "",
            Publisher = "Wolters Kluwer",
            Title = "25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019",
            DisplayCode = "25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019",
            IsbnIssn = "9789013152944",
            Authors = new List<string> { "Barkhuysen, T.", "Marseille, A.T.", "Peters, J.A.F.", "Schlössels, R.J.N.", "Ouden den, W." },
            FormattedPublicationDate = "12-02-2019"
        };

        #endregion
    }
}
