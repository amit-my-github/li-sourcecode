using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Search.ResultSharing;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Search.ResultSharing
{
    /// <summary>
    /// Html generator test class 
    /// </summary>
    [TestClass]
    public class HtmlGeneratorTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHtmlGenerator _target;

        /// <summary>
        /// The mock dossier note repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        /// <summary>
        /// The mock dossier permalink
        /// </summary>
        private Mock<IDossierPermalink> _mockDossierPermalink;
        
        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock accessible document provider
        /// </summary>
        private Mock<IAccessibleDocumentProvider> _mockAccessibleDocumentProvider;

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
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDossierNoteRepository = new Mock<IDossierNoteRepository>();
            _mockDossierNoteRepository.SetupAllProperties();
            _mockDossierPermalink = new Mock<IDossierPermalink>();
            _mockDossierPermalink.SetupAllProperties();
            _mockLogger = new Mock<ILogger>();
            _mockLogger.SetupAllProperties();
            _mockAccessibleDocumentProvider = new Mock<IAccessibleDocumentProvider>();
            _mockAccessibleDocumentProvider.SetupAllProperties();
            _target = new HtmlGenerator("LI", _mockDossierNoteRepository.Object, _mockDossierPermalink.Object, _mockLogger.Object, _mockAccessibleDocumentProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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
        /// Scenario: Test Generate method with shared user.
        /// Expectation: Result should not be empty and return generated html string. 
        ///</summary>
        [TestMethod]
        public void GenerateTest()
        {
            //Arrange 
            _mockDossierNoteRepository.Setup(x => x.GetUuids(It.IsAny<List<long>>())).Returns(NoteUuids);
            _mockDossierNoteRepository.Setup(x => x.GetUuid(It.IsAny<long>())).Returns("63fbdf15-8d59-441a-b17b-a8d4976d72d7");
            var shareData = new DocumentShareData
            {
                EmailSearchResultRequest = new EmailSearchResultRequest { UserId = 1 }
            };
            shareData.Documents.AddRange(ShareDocuments);

            //Act
            var actual = _target.Generate(shareData);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Generate the html of single document.
        /// Expectation: Result should not be empty and return generated html string without numbering of results. 
        ///</summary>
        [TestMethod]
        public void GenerateForSingleDocumentTest()
        {
            //Arrange 
            _mockDossierNoteRepository.Setup(x => x.GetUuids(It.IsAny<List<long>>())).Returns(NoteUuids);
            var shareData = new DocumentShareData
            {
                EmailSearchResultRequest = new EmailSearchResultRequest {UserId = 1}
            };
            shareData.Documents.Add(ShareSingleDocument);

            //Act
            var actual = _target.Generate(shareData);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Generate the html of documents with no documents.
        /// Expectation: Result should be empty. 
        ///</summary>
        [TestMethod]
        public void GenerateWithNoDocumentsTest()
        {
            //Act
            var actual = _target.Generate(DocumentShareData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(string.Empty, actual, "Html strings are not empty");
        }

        /// <summary>
        /// Scenario: Generate the html of documents with no documents.
        /// Expectation: Result should be empty. 
        ///</summary>
        [TestMethod]
        public void GenerateWithNullTest()
        {
            //Act
            var actual = _target.Generate(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(string.Empty, actual, "Html strings are not empty");
        }

        /// <summary>
        /// Scenario: Test Generate method with shared user.
        /// Expectation: Result should not be empty and return generated html string. 
        ///</summary>
        [TestMethod]
        public void GenerateTestWithSharedUser()
        {
            //Arrange 
            _mockDossierNoteRepository.Setup(x => x.GetUuids(It.IsAny<List<long>>())).Returns(NoteUuids);
            _mockDossierNoteRepository.Setup(x => x.GetUuid(It.IsAny<long>())).Returns("63fbdf15-8d59-441a-b17b-a8d4976d72d7");
            _mockAccessibleDocumentProvider.Setup(x => x.GetDocumentIds(It.IsAny<ICollection<string>>(), It.IsAny<int>())).Returns(DocumentIds);
            var shareData = new DocumentShareData
            {
                SharedUserId = 1,
                EmailSearchResultRequest = new EmailSearchResultRequest { UserId = 1 }
            };
            shareData.Documents.AddRange(ShareDocuments);

            //Act
            var actual = _target.Generate(shareData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Contains("Test Note"));
            Assert.IsTrue(actual.Contains("Test Document 1"));
            Assert.IsTrue(actual.Contains("Test Document 2"));
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the share documents.
        /// </summary>
        /// <value>
        /// The share documents.
        /// </value>
        private static List<Model.BusinessModel.SearchV2.Document> ShareDocuments
        {
            get
            {
                var response = new List<Model.BusinessModel.SearchV2.Document> 
                    {
                       new Model.BusinessModel.SearchV2.Document
                           {
                               ResultDocumentType = ResultDocumentType.DossierNote,
                               DossierSearchInformation =  new DossierSearchInformation {NoteId = 1},
                               DisplayTitle = "Test Note",
                               DisplaySubtitle = "This is test note."
                           },
                        new Model.BusinessModel.SearchV2.Document
                           {
                               DisplayTitle = "Test Document 1",
                               DisplaySubtitle = "This is test document 1.",
                               Url = "documents/13216313?srcfrm=Dossiers"
                           },
                        new Model.BusinessModel.SearchV2.Document
                           {
                               DisplayTitle = "Test Document 2",
                               DisplaySubtitle = "This is test document 2.",
                               Url = "documents/13216709?srcfrm=Dossiers",
                               DossierSearchInformation = GetDossierSearchInformation
                           }
                    };
                return response;
            }
        }

        /// <summary>
        /// Gets the share single document.
        /// </summary>
        /// <value>
        /// The share single document.
        /// </value>
        private static Model.BusinessModel.SearchV2.Document ShareSingleDocument
        {
            get
            {
                var response = new Model.BusinessModel.SearchV2.Document
                {
                    DisplayTitle = "Test",
                    DisplaySubtitle = "This is test",
                    Url = "documents/13216709?srcfrm=Dossiers",
                    DossierSearchInformation = GetDossierSearchInformation
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the get dossier search information.
        /// </summary>
        /// <value>
        /// The get dossier search information.
        /// </value>
        private static DossierSearchInformation GetDossierSearchInformation
        {
            get
            {
                var searchInformation =  new DossierSearchInformation();
                searchInformation.AttachedNotes.Clear();
                searchInformation.AttachedNotes.AddRange(new List<DossierNote>
                                   {
                                       new DossierNote
                                           {
                                               Title = "AttachNote",
                                               Subtitle = "This is attachnote",
                                               Id = 2
                                           }
                                   });
                return searchInformation;
            }
        }

        /// <summary>
        /// Gets the note uuids.
        /// </summary>
        /// <value>
        /// The note uuids.
        /// </value>
        private static Dictionary<long, string> NoteUuids
        {
            get
            {
                var response = new Dictionary<long, string> 
                    {
                       {1,"b421793e-5e5a-4d66-9afc-84d727b883dc"},
                       {2,"63fbdf15-8d59-441a-b17b-a8d4976d72d7"}
                    };
                return response;
            }
        }

        /// <summary>
        /// Gets the document share data.
        /// </summary>
        /// <value>
        /// The document share data.
        /// </value>
        private static DocumentShareData DocumentShareData
        {
            get
            {
                var response = new DocumentShareData
                    {
                        Uuid = "c0dadae1-cd28-4e89-b49d-06d6362db170",
                        Email = "test@test.comx",
                        EmailSearchResultRequest = new EmailSearchResultRequest { UserId = 1 }
                    };
                return response;
            }
        }

        /// <summary>
        /// Gets the document ids.
        /// </summary>
        /// <value>
        /// The document ids.
        /// </value>
        private static ICollection<string> DocumentIds =>
            new List<string>
            {
                "1", "2"
            };

        #endregion
    }
}