using LI.BusinessLayer.Document;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using IDossierDocumentProvider = LI.BusinessLayer.Document.IDossierDocumentProvider;

namespace LI.BusinessLayer.Test.Mail
{
    /// <summary>
    /// Result sender test class
    /// </summary>
    [TestClass]
    public class ResultSenderTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IResultSender _target;
        
        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The mock document provider
        /// </summary>
        private Mock<IDocumentProvider> _mockDocumentProvider;

        /// <summary>
        /// The mock dossier document provider
        /// </summary>
        private Mock<IDossierDocumentProvider> _mockDossierDocumentProvider;

        /// <summary>
        /// The mock email sender
        /// </summary>
        private Mock<IEmailSender> _mockEmailSender;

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
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockDossierAuthorization = new Mock<IDossierAuthorization>();
            _mockDocumentProvider = new Mock<IDocumentProvider>();
            _mockDossierDocumentProvider = new Mock<IDossierDocumentProvider>();
            _mockEmailSender = new Mock<IEmailSender>();
            _target = new ResultSender(subSiteCode, _mockDossierAuthorization.Object, _mockDocumentProvider.Object, _mockDossierDocumentProvider.Object, _mockEmailSender.Object)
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
        /// Scenario: When there is null request.
        /// Expectation: Returns invalid status.
        /// </summary>
        [TestMethod]
        public void SendWithNullDataTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Invalid;

            //Act
            var actual = _target.Send(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }
        
        /// <summary>
        /// Scenario: When there are documents from dossier result page and dossier is not authorized to user.
        /// Expectation: Returns status as no access.
        /// </summary>
        [TestMethod]
        public void SendWithUnauthorizedDossierAccessTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NoAccess;
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Access)).Returns(false);

            //Act
            var actual = _target.Send(DossierEmailSearchResultRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: When user request with unknown documents.
        /// Expectation: Returns status as document not found.
        /// </summary>
        [TestMethod]
        public void SendWithBasicSearchRequestWithUnknownDocumentsTest()
        {
            //Arrange
            const string expectedResponseStatus = ResponseStatus.DocumentNotFound;
            var response = new SearchResponse();
            _mockDocumentProvider.Setup(x => x.Search(It.IsAny<EmailSearchResultRequest>())).Returns(response);
            _mockDossierDocumentProvider.Setup(x => x.Process(It.IsAny<EmailSearchResultRequest>(), It.IsAny<SearchResponse>())).Verifiable();
            _mockEmailSender.Setup(x => x.Send(It.IsAny<EmailSearchResultRequest>(), It.IsAny<SearchResponse>())).Returns(ResponseStatus.DocumentNotFound);

            //Act
            var actualResponseStatus = _target.Send(EmailSearchResultRequestFromBasicSearch);

            //Assert
            Assert.AreEqual(true, !string.IsNullOrWhiteSpace(actualResponseStatus));
            _mockDossierDocumentProvider.Verify(x => x.Process(It.IsAny<EmailSearchResultRequest>(), It.IsAny<SearchResponse>()), Times.Once);
            Assert.AreEqual(expectedResponseStatus, actualResponseStatus);
        }

        /// <summary>
        /// Scenario: When user request with documents and is valid request.
        /// Expectation: Returns status as success.
        /// </summary>
        [TestMethod]
        public void SendWithBasicSearchRequestTest()
        {
            //Arrange
            const string expectedResponseStatus = ResponseStatus.Success;
            _mockDocumentProvider.Setup(x => x.Search(It.IsAny<EmailSearchResultRequest>())).Returns(BasicSearchResponse);
            _mockDossierDocumentProvider.Setup(x => x.Process(It.IsAny<EmailSearchResultRequest>(), It.IsAny<SearchResponse>())).Verifiable();
            _mockEmailSender.Setup(x => x.Send(It.IsAny<EmailSearchResultRequest>(), It.IsAny<SearchResponse>())).Returns(ResponseStatus.Success);

            //Act
            var actualResponseStatus = _target.Send(EmailSearchResultRequestFromBasicSearch);

            //Assert
            Assert.AreEqual(true, !string.IsNullOrWhiteSpace(actualResponseStatus));
            _mockDossierDocumentProvider.Verify(x => x.Process(It.IsAny<EmailSearchResultRequest>(), It.IsAny<SearchResponse>()), Times.Once);
            Assert.AreEqual(expectedResponseStatus, actualResponseStatus);
        }

        /// <summary>
        /// Scenario: When user request with documents and is valid request from dossier result page.
        /// Expectation: Returns status as success.
        /// </summary>
        [TestMethod]
        public void SendWithDossierSearchRequestTest()
        {
            //Arrange
            const string expectedResponseStatus = ResponseStatus.Success;
            var actualDocumentCountInSearchResponse = 0;
            var expectedDocumentCountInSearchResponse = DossierSearchResponse.Documents.Count;
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Access)).Returns(true);
            _mockDocumentProvider.Setup(x => x.Search(It.IsAny<EmailSearchResultRequest>())).Returns(DossierSearchResponse);
            _mockDossierDocumentProvider.Setup(x => x.Process(It.IsAny<EmailSearchResultRequest>(), It.IsAny<SearchResponse>())).Callback((EmailSearchResultRequest request, SearchResponse response) =>
            {
                actualDocumentCountInSearchResponse = response.Documents.Count;
            });
            _mockEmailSender.Setup(x => x.Send(It.IsAny<EmailSearchResultRequest>(), It.IsAny<SearchResponse>())).Returns(ResponseStatus.Success);

            //Act
            var actualResponseStatus = _target.Send(DossierEmailSearchResultRequest);

            //Assert
            Assert.AreEqual(true, !string.IsNullOrWhiteSpace(actualResponseStatus));
            _mockDossierDocumentProvider.Verify(x => x.Process(It.IsAny<EmailSearchResultRequest>(), It.IsAny<SearchResponse>()), Times.Once);
            Assert.AreEqual(expectedResponseStatus, actualResponseStatus);
            Assert.AreEqual(expectedDocumentCountInSearchResponse, actualDocumentCountInSearchResponse);
        }
        #endregion

        #region Test Data

        /// <summary>
        /// Gets the unauthorized dossier email search result request.
        /// </summary>
        /// <value>
        /// The unauthorized dossier email search result request.
        /// </value>
        private static EmailSearchResultRequest DossierEmailSearchResultRequest
        {
            get
            {
                var request = new EmailSearchResultRequest
                {
                    IsEmailToOwner = true,
                    EmailSubject = "Sharing documents",
                    DossierId = 5,
                    SearchType = SearchType.Dossier,
                    DocumentPlaceholder = Core.Common.Constants.Placeholder.EmailDocuments,
                    CompanyThemePath = "https://localhost/LIWeb/Content/Themes/Red/Images/",
                    UserId = 114907,
                    CompanyId = 0,
                    Department = "Company department",
                    FunctionArea = "This department manage company employees.",
                    HasRecentEmailListChecked = true,
                    HasOtherEmailAddress = true,
                    EmailGreeting = "Hi, ",
                    EmailSignature = "Thank you"
                };
                request.SelectedDocuments.Add(new EmailResultDocumentMetadata { DocumentId = "5001", SpecialDocumentType = DossierDocumentType.Note, IsPendingNote = true });
                request.SelectedDocuments.Add(new EmailResultDocumentMetadata { DocumentId = "12523554", SpecialDocumentType = DossierDocumentType.Note, IsPendingNote = false });
                request.SelectedDocuments.AddRange(RequestDocument);
                request.Recipients.AddRange(new Collection<string> { "newEmail@sender.comx", "alreadyExistEmail@sender.comx" });
                return request;
            }
        }

        /// <summary>
        /// Gets the request document.
        /// </summary>
        /// <value>
        /// The request document.
        /// </value>
        private static ICollection<EmailResultDocumentMetadata> RequestDocument => new Collection<EmailResultDocumentMetadata>
        {
            new EmailResultDocumentMetadata {DocumentId = "20000001", SpecialDocumentType = null, IsPendingNote = null},
            new EmailResultDocumentMetadata {DocumentId = "20000002", SpecialDocumentType = null, IsPendingNote = null},
            new EmailResultDocumentMetadata {DocumentId = "20000003", SpecialDocumentType = null, IsPendingNote = null}
        };
        
        /// <summary>
        /// Gets the email search result request from basic search.
        /// </summary>
        /// <value>
        /// The email search result request from basic search.
        /// </value>
        private static EmailSearchResultRequest EmailSearchResultRequestFromBasicSearch
        {
            get
            {
                var request = new EmailSearchResultRequest
                {
                    IsEmailToOwner = true,
                    EmailSubject = "Sharing documents",
                    DossierId = 0,
                    SearchType = SearchType.Basic,
                    DocumentPlaceholder = Core.Common.Constants.Placeholder.EmailDocuments,
                    CompanyThemePath = "https://localhost/LIWeb/Content/Themes/Red/Images/",
                    UserId = 114907,
                    CompanyId = 0,
                    Department = "Company department",
                    FunctionArea = "This department manage company employees.",
                    HasRecentEmailListChecked = true,
                    HasOtherEmailAddress = true,
                    EmailGreeting = "Hi, ",
                    EmailSignature = "Thank you"
                };
                request.SelectedDocuments.AddRange(RequestDocument);
                request.Recipients.AddRange(new Collection<string> { "newEmail@sender.comx", "alreadyExistEmail@sender.comx" });
                return request;
            }
        }

        /// <summary>
        /// Searches the response.
        /// </summary>
        /// <value>Returns search response.</value>
        private static SearchResponse BasicSearchResponse
        {
            get
            {
                var response = new SearchResponse();
                response.Documents.Add(new Model.BusinessModel.SearchV2.Document {Id = "20000001", ResultDocumentType = ResultDocumentType.Default});
                response.Documents.Add(new Model.BusinessModel.SearchV2.Document {Id = "20000002", ResultDocumentType = ResultDocumentType.Default});
                response.Documents.Add(new Model.BusinessModel.SearchV2.Document {Id = "20000003", ResultDocumentType = ResultDocumentType.Default});
                return response;
            }
        }

        /// <summary>
        /// Dossiers the search response.
        /// </summary>
        /// <value>Returns dossier search response.</value>
        private static SearchResponse DossierSearchResponse
        {
            get
            {
                var dossierResultDocuments = new Collection<Model.BusinessModel.SearchV2.Document> {new Model.BusinessModel.SearchV2.Document {Id = "12523554", ResultDocumentType = ResultDocumentType.DossierNote}};
                dossierResultDocuments.AddRange(BasicSearchResponse.Documents);
                var response = new SearchResponse();
                response.Documents.AddRange(dossierResultDocuments);
                return response;
            }
        }

        #endregion

    }
}
