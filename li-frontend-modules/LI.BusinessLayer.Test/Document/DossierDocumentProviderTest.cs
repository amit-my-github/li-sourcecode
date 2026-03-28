using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using IDossierDocumentProvider = LI.BusinessLayer.Document.IDossierDocumentProvider;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Dossier document provider test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class DossierDocumentProviderTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierDocumentProvider _target;

        /// <summary>
        /// The mock dossier document parser
        /// </summary>
        private Mock<IDossierDocumentParser> _mockDossierDocumentParser;

        /// <summary>
        /// The mock dossier pending document
        /// </summary>
        private Mock<IDossierPendingDocument> _mockDossierPendingDocument;

        /// <summary>
        /// The mock document searcher
        /// </summary>
        private Mock<IDocumentSearcher> _mockDocumentSearcher;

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
            _mockDossierDocumentParser = new Mock<IDossierDocumentParser>();
            _mockDossierPendingDocument = new Mock<IDossierPendingDocument>();
            _mockDocumentSearcher = new Mock<IDocumentSearcher>();
            _target = new BusinessLayer.Document.DossierDocumentProvider(subSiteCode, _mockDossierDocumentParser.Object, _mockDossierPendingDocument.Object, _mockDocumentSearcher.Object)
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
        /// Scenario: When user request from dossier result and having few records which are pending notes.
        /// Expectation: Expectation should match with response documents.
        /// </summary>
        [TestMethod]
        public void ProcessWithMoreProcessedDocumentsTest()
        {
            //Arrange
            var request = GetEmailSearchResultRequestWithMoreNotes(false);
            var response = GetDossierSearchResponse(false);
            var expectedFirstDocumentId = PendingNoteDocuments.First().Id;
            var expectedLastDocumentId = GetDossierResultDocuments(true).Last().Id;
            _mockDossierDocumentParser.Setup(x => x.ParseDossierDocuments(It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>(), It.IsAny<long>())).Verifiable();
            _mockDocumentSearcher.Setup(x => x.SetAttachedNotes(It.IsAny<DossierDocumentSearchRequest>())).Verifiable();
            _mockDossierPendingDocument.Setup(x => x.GetPendingDocuments(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<ICollection<long>>())).Returns(PendingNoteDocuments);

            //Act
            _target.Process(request, response);
            
            //Assert
            Assert.AreEqual(request.SelectedDocuments.Count, response.Documents.Count);
            _mockDossierDocumentParser.Verify(x => x.ParseDossierDocuments(It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>(), It.IsAny<long>()), Times.Once);
            _mockDocumentSearcher.Verify(x => x.SetAttachedNotes(It.IsAny<DossierDocumentSearchRequest>()), Times.Once);
            Assert.AreEqual(expectedFirstDocumentId, response.Documents.First().Id);
            Assert.AreEqual(expectedLastDocumentId, response.Documents.Last().Id);
        }

        /// <summary>
        /// Scenario: When user request from dossier result and having more records which are pending notes.
        /// Expectation: Expectation should match with response documents.
        /// </summary>
        [TestMethod]
        public void ProcessWithMoreNonProcessedDocumentsTest()
        {
            //Arrange
            var request = GetEmailSearchResultRequestWithMoreNotes(true);
            var response = GetDossierSearchResponse(true);
            var expectedFirstDocumentId = PendingNoteDocuments.First().Id;
            var expectedLastDocumentId = GetDossierResultDocuments(true).Last().Id;
            _mockDossierDocumentParser.Setup(x => x.ParseDossierDocuments(It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>(), It.IsAny<long>())).Verifiable();
            _mockDocumentSearcher.Setup(x => x.SetAttachedNotes(It.IsAny<DossierDocumentSearchRequest>())).Verifiable();
            _mockDossierPendingDocument.Setup(x => x.GetPendingDocuments(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<ICollection<long>>())).Returns(PendingNoteDocuments);
            
            //Act
            _target.Process(request, response);

            //Assert
            Assert.AreEqual(request.SelectedDocuments.Count, response.Documents.Count);
            _mockDossierDocumentParser.Verify(x => x.ParseDossierDocuments(It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>(), It.IsAny<long>()), Times.Once);
            _mockDocumentSearcher.Verify(x => x.SetAttachedNotes(It.IsAny<DossierDocumentSearchRequest>()), Times.Once);
            Assert.AreEqual(expectedFirstDocumentId, response.Documents.First().Id);
            Assert.AreEqual(expectedLastDocumentId, response.Documents.Last().Id);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the email search result request.
        /// </summary>
        /// <value>
        /// The email search result request.
        /// </value>
        private static EmailSearchResultRequest EmailSearchResultRequest
        {
            get
            {
                var request = new EmailSearchResultRequest
                {
                    IsEmailToOwner = true,
                    EmailSubject = "Sharing documents",
                    DossierId = 112,
                    SearchType = SearchType.Dossier,
                    DocumentPlaceholder = Placeholder.EmailDocuments,
                    CompanyThemePath = "https://localhost/LIWeb/Content/Themes/Red/Images/",
                    UserId = 114907,
                    CompanyId = 729,
                    Department = "Company department",
                    FunctionArea = "This department manage company employees.",
                    HasRecentEmailListChecked = true,
                    HasOtherEmailAddress = true,
                    EmailGreeting = "Hi, ",
                    EmailSignature = "Thank you"
                };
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
        /// Gets the email search result request with more notes.
        /// </summary>
        /// <returns></returns>
        /// <value>
        /// The email search result request with more notes.
        /// </value>
        private static EmailSearchResultRequest GetEmailSearchResultRequestWithMoreNotes(bool isRequestMorePendingDocument)
        {
            var emailDossierResultSharingRequest = EmailSearchResultRequest;
            emailDossierResultSharingRequest.SelectedDocuments.AddRange(new List<EmailResultDocumentMetadata>
            {
                new EmailResultDocumentMetadata {DocumentId = "101", IsPendingNote = true, SpecialDocumentType = DossierDocumentType.Note},
                new EmailResultDocumentMetadata {DocumentId = "102", IsPendingNote = true, SpecialDocumentType = DossierDocumentType.Note}
            });
            if (!isRequestMorePendingDocument)
            {
                emailDossierResultSharingRequest.SelectedDocuments.AddRange(RequestDocument);
            }
            emailDossierResultSharingRequest.SelectedDocuments.Add(new EmailResultDocumentMetadata {DocumentId = "20000004", IsPendingNote = false, SpecialDocumentType = DossierDocumentType.Note});
            return emailDossierResultSharingRequest;
        }

        /// <summary>
        /// Dossiers the search response.
        /// </summary>
        /// <value>Returns dossier search response.</value>
        private static SearchResponse GetDossierSearchResponse(bool isRequestMorePendingDocument)
        {
            var response = new SearchResponse();
            var dossierResultDocuments = GetDossierResultDocuments(isRequestMorePendingDocument);
            response.Documents.AddRange(dossierResultDocuments);
            return response;
        }

        /// <summary>
        /// Gets the dossier result documents.
        /// </summary>
        /// <value>
        /// The dossier result documents.
        /// </value>
        private static Collection<Model.BusinessModel.SearchV2.Document> GetDossierResultDocuments(bool isRequestMorePendingDocument)
        {
            var dossierResultDocuments = new Collection<Model.BusinessModel.SearchV2.Document>();
            if (!isRequestMorePendingDocument)
            {
                dossierResultDocuments.Add(new Model.BusinessModel.SearchV2.Document { Id = "20000001", ResultDocumentType = ResultDocumentType.Default });
                dossierResultDocuments.Add(new Model.BusinessModel.SearchV2.Document { Id = "20000002", ResultDocumentType = ResultDocumentType.Default });
                dossierResultDocuments.Add(new Model.BusinessModel.SearchV2.Document { Id = "20000003", ResultDocumentType = ResultDocumentType.Default });
            }
            dossierResultDocuments.Add(new Model.BusinessModel.SearchV2.Document { Id = "20000004", ResultDocumentType = ResultDocumentType.DossierNote });
            return dossierResultDocuments;
        }


        /// <summary>
        /// Gets the pending note documents.
        /// </summary>
        /// <value>
        /// The pending note documents.
        /// </value>
        private static ICollection<Model.BusinessModel.SearchV2.Document> PendingNoteDocuments
        {
            get
            {
                var pendingDocuments = new Collection<Model.BusinessModel.SearchV2.Document>
                {
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "497f3fde-4008-45aa-a9db-7db1958a44c7",
                        Title = "Notitie: Pending note title-1",
                        DisplayTitle = "Notitie: Pending note display title-1",
                        DisplaySubtitle = "21-12-2018 - Pending note display sub-title-1",
                        ResultDocumentType = ResultDocumentType.DossierNote,
                        DossierSearchInformation = new DossierSearchInformation
                        {
                            NoteId = 101,
                            DossierNoteUrl = "https://www.google.com",
                            DossierDocumentId = 500001,
                            DossierSortingPriority = 7,
                            IsPendingNote = true
                        }
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "497f3fde-4008-45aa-a9db-7db1958a44c7",
                        Title = "Notitie: Pending note title-2",
                        DisplayTitle = "Notitie: Pending note display title-2",
                        DisplaySubtitle = "21-12-2018 - Pending note display sub-title-2",
                        ResultDocumentType = ResultDocumentType.DossierNote,
                        DossierSearchInformation = new DossierSearchInformation
                        {
                            NoteId = 102,
                            DossierNoteUrl = "https://www.google.com",
                            DossierDocumentId = 500002,
                            DossierSortingPriority = 8,
                            IsPendingNote = true
                        }
                    }
                };
                return pendingDocuments;
            }
        }

        #endregion

    }
}
