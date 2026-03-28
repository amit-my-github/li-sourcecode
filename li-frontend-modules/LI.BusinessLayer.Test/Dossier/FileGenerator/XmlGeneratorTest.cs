using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Dossier.FileGenerator;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Dossier.FileGenerator
{
    /// <summary>
    /// Test class for xml generation
    /// </summary>
    [TestClass]
    public class XmlGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IXmlGenerator _target;

        /// <summary>
        /// The mock dossier permalink
        /// </summary>
        private Mock<IDossierPermalink> _mockDossierPermalink;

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
            _mockDossierPermalink = new Mock<IDossierPermalink>();
            _mockDossierPermalink.SetupAllProperties();
            _target = new XmlGenerator("LI", _mockDossierPermalink.Object)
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
        /// Scenario: Generate xml document for dossier using NSP mechanism but passes null as argument.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GenerateXmlDocumentNullTest()
        {
            //Act
            var actual = _target.GenerateDocument(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length == 0);
        }

        /// <summary>
        /// Scenario: Generate xml document for dossier using NSP mechanism but documents are not found.
        /// Expectation: Result should not be null and return the xml bytes with no documents.
        /// </summary>
        [TestMethod]
        public void GenerateXmlWithNoDocumentTest()
        {
            //Arrange
            const int expectedByteArrayCount = 53;
            var dossierData = DossierData;
            dossierData.Documents.Clear();

            //Act
            var actual = _target.GenerateDocument(dossierData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedByteArrayCount, actual.Length);
        }

        /// <summary>
        /// Scenario: Generate xml document for dossier using NSP mechanism.
        /// Expectation: Result should not be null and returns byte array of document.
        /// </summary>
        [TestMethod]
        public void GenerateXmlDocumentTest()
        {
            //Arrange 
            const int expectedByteArrayCount = 3029;

            //Act
            var actual = _target.GenerateDocument(DossierData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedByteArrayCount, actual.Length);
        }

        /// <summary>
        /// Scenario: Generate xml document for single result using NSP mechanism.
        /// Expectation: Result should not be null and returns byte array of document.
        /// </summary>
        [TestMethod]
        public void GenerateXmlForSingleDocumentV2Test()
        {
            //Arrange 
            const int expectedByteArrayCount = 1342;
            var dossierData = DossierData;
            dossierData.Documents.Clear();
            dossierData.Documents.Add(Documents.ElementAt(2));
            _mockDossierPermalink.SetupSequence(x => x.GetDocumentPermalink(It.IsAny<string>())).Returns("https://localhost/LIWeb/documents/13216313?srcfrm=Dossiers").Returns("https://localhost/LIWeb/documents/13216310?srcfrm=Dossiers");

            //Act
            var actual = _target.GenerateDocument(dossierData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedByteArrayCount, actual.Length);
        }

        /// <summary>
        /// Scenario: Generate xml document from dossier which contains document, note and source.
        /// Expectation: Result should not be null and returns byte array of document.
        /// </summary>
        [TestMethod]
        public void GenerateXmlFromDossierWhichContainsDocumentAndNoteAndSourceTest()
        {
            //Arrange
            const int expectedByteArrayCount = 1211;
            var dossierData = DossierData;
            dossierData.Documents.Clear();
            dossierData.Documents.AddRange(CombinedResultOfDocumentAndNoteAndSource);
            _mockDossierPermalink.SetupSequence(x => x.GetDocumentPermalink(It.IsAny<string>())).Returns("https://localhost/LIWeb/documents/12192277?srcfrm=Dossiers").Returns("https://localhost/LIWeb/permalink%3fsource%3dOmtremt+verwijzing");
            _mockDossierPermalink.Setup(x => x.GetDossierNotePermalink(It.IsAny<string>())).Returns("https://localhost/LIWeb/permalink?dnid=c3da0dec-b24a-43ae-b508-a87b8f7a8826");

            //Act
            var actual = _target.GenerateDocument(dossierData);

            //Assert
            Assert.IsNotNull(actual);
            _mockDossierPermalink.Verify(x => x.GetDocumentPermalink(It.IsAny<string>()), Times.Exactly(2));
            _mockDossierPermalink.Verify(x => x.GetDossierNotePermalink(It.IsAny<string>()), Times.Once);
            Assert.AreEqual(expectedByteArrayCount, actual.Length);
        }

        /// <summary>
        /// Scenario: Generate xml document from citation dossier.
        /// Expectation: Result should not be null and returns byte array of document.
        /// </summary>
        [TestMethod]
        public void GenerateXmlDocumentFromCitationDossierTest()
        {
            //Arrange 
            const int expectedByteArrayCount = 3259;

            //Act
            var actual = _target.GenerateDocument(CitationDossierData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedByteArrayCount, actual.Length);
        }


        #endregion

        #region TestData

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        public static DossierData DossierData
        {
            get
            {
                var dossierData = new DossierData { CompanyId = 1, UserId = 1, DossierId = 1, ResultCount = 10, OwnerName = "TestOwner", DossierInformation = DossierInformation, CurrentDate = new DateTime(2018, 08, 13) };
                dossierData.Documents.AddRange(Documents);
                return dossierData;
            }

        }

        /// <summary>
        /// Gets the dossier information.
        /// </summary>
        /// <value>
        /// The dossier information.
        /// </value>
        private static DossierMetadata DossierInformation
        {
            get
            {
                var dossierInformation = new DossierMetadata
                {
                    Id = 1981,
                    Name = "Nieuwsbrief Nysing - Sectie Aansprakelijkheid, Verzekering & Vervoer,Nieuwsbrief Nysing - Sectie Aan",
                    Note = "This is test.This is test.This is test.This is test.This is test.This is test.This is test.",
                    DossierType = string.Empty
                };
                return dossierInformation;
            }
        }

        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        private static ICollection<Model.BusinessModel.SearchV2.Document> Documents
        {
            get
            {
                var documents = new List<Model.BusinessModel.SearchV2.Document>
                {
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "12192277",
                        Title = "Rechtspraak.nl - ECLI:NL:RBAMS:2015:2442 - Rechtbank Amsterdam - 15-04-2015 ",
                        Url = "documents/12192277?srcfrm=Dossiers",
                        OriginalUrl = "https://www.legalintelligence.com/protectedcontent/sdu/12678.pdf"
                    },
                   new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "12192278",
                        Title = "Rechtspraak.nl - ECLI:NL:RBAMS:2015:2443 - Rechtbank Amsterdam - 15-04-2015 ",
                        Summary = "Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af. ",
                        Url = "documents/12192278?srcfrm=Dossiers",
                        OriginalUrl = "https://zoek.officielebekendmakingen.nl/kst-34231-10.html"
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "12192279",
                        Title = "Rechtspraak.nl - ECLI:NL:RBAMS:2015:2444 - Rechtbank Amsterdam - 15-04-2015 ",
                        Url = "documents/12192279?srcfrm=Dossiers",
                        Summary = "Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af. ",
                        OriginalUrl = "https://www.abc.com?document=12192279",
                        Jurisdiction = "Test Jurisdiction",
                        DocumentType = "Toezichthouders",
                        LawArea = new[] {"Arbeids/Sociaal Recht (o.m. BW 7.10)"},
                        IssuingInstitution = "ACM",
                        CaseNumber = "NL-1479-147/E",
                        PublicationNumber = "789-E-78H",
                        NumericPublicationDate = 20150218,
                        NumericEnactmentDate = 20150218,
                        NumericDateAdded = 20150218,
                        Sources = new[] {"ABM","Test"}
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        NumericDateAdded = 20150218,
                        DisplaySubtitle = "Tijdschriften - Onbekend - 18-02-2015",
                        DisplayTitle = "Test",
                        DocumentType = "Toezichthouders",
                        Id = "11589816",
                        IssuingInstitution = "ACM",
                        Jurisdiction = "Nederland",
                        LawArea = new[] {"Arbeids/Sociaal Recht (o.m. BW 7.10)"},
                        NumericPublicationDate = 20150218,
                        ResultDocumentType = "DEFAULT",
                        Title = "Test",
                        Url = "documents/11589816"
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        NumericDateAdded = 20120216,
                        DisplaySubtitle = "Nieuws - Onbekend - 15-02-2012",
                        DisplayTitle = "Commissariaat voor de Media - Test",
                        DocumentType = "Toezichthouders",
                        Id = "7792222",
                        IssuingInstitution = "Commissariaat voor de Media",
                        Jurisdiction = "Nederland",
                        LawArea = new[] {"QYE"},
                        OriginalUrl = "http://wetten.overheid.nl/BWBR0001840",
                        NumericPublicationDate = 20120215,
                        ResultDocumentType = "DEFAULT",
                        Title = "Commissariaat voor de Media - Test",
                        Url = "documents/7792222"
                    }
                };
                return documents;
            }
        }

        /// <summary>
        /// Gets the document and note and source.
        /// </summary>
        /// <value>
        /// The document and note and source.
        /// </value>
        public static ICollection<Model.BusinessModel.SearchV2.Document> CombinedResultOfDocumentAndNoteAndSource
        {
            get
            {
                var documents = new List<Model.BusinessModel.SearchV2.Document>
                {
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "12192277",
                        Title = "Rechtspraak.nl - ECLI:NL:RBAMS:2015:2442 - Rechtbank Amsterdam - 15-04-2015 ",
                        Url = "documents/12192277?srcfrm=Dossiers",
                        OriginalUrl = "https://www.legalintelligence.com/protectedcontent/sdu/12678.pdf",
                        ResultDocumentType = ResultDocumentType.Default,
                        DisplaySummary = "Test"
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "5325",
                        DisplayTitle = "Notities: Test Note pdf",
                        DisplaySubtitle = "Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af.",
                        DocumentType = "Notities",
                        Jurisdiction = "Intern",
                        DossierSearchInformation = new DossierSearchInformation
                        {
                            DossierDocumentId = 163700,
                            DossierSortingPriority = 5,
                            NoteId = 5325,
                            NoteUuid = "c3da0dec-b24a-43ae-b508-a87b8f7a8826",
                            DossierNoteUrl = "http://www.dossierNote1.comx"
                        },
                        Url = "",
                        ResultDocumentType = ResultDocumentType.DossierNote,
                        DisplaySummary = "<strong>Test 1 pdf: Lorem Ipsum is simply dummy text of the printing and typesetting industry.</strong>"
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "18303334",
                        Title = "Omtremt verwijzing",
                        Sources = new[] {"Omtremt verwijzing"},
                        Url = "",
                        ResultDocumentType = ResultDocumentType.Source,
                        DisplaySummary = "<strong>Test 1 pdf: Lorem Ipsum is simply dummy text of the printing and typesetting industry.</strong>"
                    }
                };
                return documents;
            }
        }
        
        /// <summary>
        /// Gets the citation dossier data.
        /// </summary>
        /// <value>
        /// The citation dossier data.
        /// </value>
        private static DossierData CitationDossierData
        {
            get
            {
                var dossierData = new DossierData { CompanyId = 1, UserId = 1, DossierId = 1, ResultCount = 10, OwnerName = "TestOwner", DossierInformation = CitationDossierInformation, CurrentDate = new DateTime(2018, 08, 13) };
                var documents = Documents;
                documents.First().HasAccess = false;
                dossierData.Documents.AddRange(documents);
                return dossierData;
            }
        }

        /// <summary>
        /// Gets the citation dossier information.
        /// </summary>
        /// <value>
        /// The citation dossier information.
        /// </value>
        private static DossierMetadata CitationDossierInformation
        {
            get
            {
                var dossierInformation = new DossierMetadata
                {
                    Id = 1981,
                    Name = "Citation-Dossier-Test",
                    DossierType = DossierType.Citation
                };
                return dossierInformation;
            }
        }

        #endregion
    }
}