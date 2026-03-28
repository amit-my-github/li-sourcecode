using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Search.ResultSharing;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace LI.BusinessLayer.Test.Mail
{
    /// <summary>
    /// Email sender test class
    /// </summary>
    [TestClass]
    public class EmailSenderTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IEmailSender _target;

        /// <summary>
        /// The mock document share
        /// </summary>
        private Mock<IDocumentShare> _mockDocumentShare;

        /// <summary>
        /// The mock user email history manager
        /// </summary>
        private Mock<IUserEmailHistoryManager> _mockUserEmailHistoryManager;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock dossier note management
        /// </summary>
        private Mock<IDossierNoteManagement> _mockDossierNoteManagement;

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
            _mockDocumentShare = new Mock<IDocumentShare>();
            _mockUserEmailHistoryManager = new Mock<IUserEmailHistoryManager>();
            _mockLogger = new Mock<ILogger>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockDossierNoteManagement = new Mock<IDossierNoteManagement>();
            _target = new EmailSender(subSiteCode, _mockDocumentShare.Object, _mockUserEmailHistoryManager.Object, _mockLogger.Object, _mockSubSiteInformation.Object, _mockDossierNoteManagement.Object)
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
        /// Scenario: When there is response with empty documents.
        /// Expectation: Returns document not found status.
        /// </summary>
        [TestMethod]
        public void SendWhenResponseDocumentsAreEmptyTest()
        {
            //Arrange
            const string expectedSearchResponseStatus = ResponseStatus.DocumentNotFound;
            var request = EmailSearchResultRequest;
            var response = SearchResponse;
            response.Documents.Clear();

            //Act
            var actualSearchResponseStatus = _target.Send(request, response);

            //Assert
            Assert.IsNotNull(actualSearchResponseStatus);
            Assert.AreEqual(expectedSearchResponseStatus, actualSearchResponseStatus);
        }

        /// <summary>
        /// Scenario: When there is request with documents.
        /// Expectation: Returns response with documents.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendTest()
        {
            //Arrange
            ICollection<string> actualReceipients = null;
            const string expectedSearchResponseStatus = ResponseStatus.Success;
            var request = EmailSearchResultRequest;
            var response = SearchResponse;
            var actualFirstDocumentIdToShare = string.Empty;
            long? actualLastDocumentIdToShare = 0;
            var actualUserId = 0;

            var expectedFirstEmailAddress = EmailSearchResultRequest.Recipients.First();
            var expectedUserId = EmailSearchResultRequest.UserId;
            var expectedEmailAddressCount = EmailSearchResultRequest.Recipients.Count;
            var expectedFirstDocumentIdForShare = EmailSearchResultRequest.SelectedDocuments.First().DocumentId;
            var expectedLastDocumentIdForShare = EmailSearchResultRequest.SelectedDocuments.Last().DocumentId;
            var expectedLogsCount = EmailSearchResultRequest.SelectedDocuments.Count;

            _mockDocumentShare.Setup(x => x.Share(request, response.Documents)).Callback((EmailSearchResultRequest emailrequest, ICollection<Model.BusinessModel.SearchV2.Document> documents) =>
            {
                actualFirstDocumentIdToShare = documents.First().Id;
                actualLastDocumentIdToShare = documents.Last().DossierSearchInformation.NoteId;
            });
            _mockUserEmailHistoryManager.Setup(x => x.Update(It.IsAny<List<string>>(), It.IsAny<int>())).Callback((ICollection<string> emailCollection, int userId) =>
            {
                actualReceipients = emailCollection;
                actualUserId = userId;
            });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockDossierNoteManagement.Setup(x => x.GetUuidForPendingNote(It.IsAny<int>())).Returns("497f3fde-4008-45aa-a9db-7db1958a44c7");
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            
            //Act
            var actualSearchResponseStatus = _target.Send(request, response);

            //Assert
            _mockDocumentShare.Verify(x => x.Share(request, response.Documents), Times.Once);
            _mockUserEmailHistoryManager.Verify(x => x.Update(It.IsAny<List<string>>(), It.IsAny<int>()), Times.Once);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(expectedLogsCount));
            Assert.IsNotNull(actualSearchResponseStatus);
            Assert.AreEqual(expectedSearchResponseStatus, actualSearchResponseStatus);
            Assert.IsNotNull(actualReceipients);
            Assert.AreEqual(expectedEmailAddressCount, actualReceipients.Count);
            Assert.AreEqual(expectedFirstEmailAddress, actualReceipients.First());
            Assert.AreEqual(expectedUserId, actualUserId);
            Assert.AreEqual(expectedFirstDocumentIdForShare, actualFirstDocumentIdToShare);
            Assert.AreEqual(expectedLastDocumentIdForShare, actualLastDocumentIdToShare.ToString());
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the email search result request from basic search.
        /// </summary>
        /// <value>
        /// The email search result request from basic search.
        /// </value>
        private static EmailSearchResultRequest EmailSearchResultRequest
        {
            get
            {
                var request = new EmailSearchResultRequest
                {
                    IsEmailToOwner = true,
                    EmailSubject = "Sharing documents",
                    DossierId = 0,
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
        /// Gets the request document.
        /// </summary>
        /// <value>
        /// The request document.
        /// </value>
        private static ICollection<EmailResultDocumentMetadata> RequestDocument => new Collection<EmailResultDocumentMetadata>
        {
            new EmailResultDocumentMetadata {DocumentId = "20000001", SpecialDocumentType = null, IsPendingNote = null},
            new EmailResultDocumentMetadata {DocumentId = "20000002", SpecialDocumentType = null, IsPendingNote = null},
            new EmailResultDocumentMetadata {DocumentId = "20000003", SpecialDocumentType = null, IsPendingNote = null},
            new EmailResultDocumentMetadata {DocumentId = "101", SpecialDocumentType = DossierDocumentType.Note, IsPendingNote = true}
        };
        
        /// <summary>
        /// Gets the search response.
        /// </summary>
        /// <value>
        /// The search response.
        /// </value>
        private static SearchResponse SearchResponse
        {
            get
            {
                var response = new SearchResponse();
                AddNormalDocument(response.Documents);
                return response;
            }
        }

        /// <summary>
        /// Adds the normal document.
        /// </summary>
        /// <param name="resultDocuments">The result documents.</param>
        private static void AddNormalDocument(ICollection<Model.BusinessModel.SearchV2.Document> resultDocuments)
        {
            resultDocuments.Add(new Model.BusinessModel.SearchV2.Document { Id = "20000001", ResultDocumentType = ResultDocumentType.Default });
            resultDocuments.Add(new Model.BusinessModel.SearchV2.Document { Id = "20000002", ResultDocumentType = ResultDocumentType.Default });
            resultDocuments.Add(new Model.BusinessModel.SearchV2.Document { Id = "20000003", ResultDocumentType = ResultDocumentType.Default });
            resultDocuments.Add(new Model.BusinessModel.SearchV2.Document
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
            });
        }

        /// <summary>
        /// Gets the site information dto.
        /// </summary>
        /// <value>
        /// The site information dto.
        /// </value>
        private static SiteInformationDTO SiteInformationDto => new SiteInformationDTO { ID = 1, Code = SubSiteCode.LegalIntelligence };

        #endregion

    }
}
