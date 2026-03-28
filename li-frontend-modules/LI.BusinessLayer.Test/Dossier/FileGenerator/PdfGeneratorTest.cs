using LI.BusinessLayer.Company;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Dossier.FileGenerator;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.IO;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using ICompanyRepository = LI.Data.Repository.Company.ICompanyRepository;
using IDossierNoteRepository = LI.Data.Repository.Dossier.IDossierNoteRepository;
using PdfGenerator = LI.BusinessLayer.Dossier.FileGenerator.PdfGenerator;

namespace LI.BusinessLayer.Test.Dossier.FileGenerator
{
  /// <summary>
  /// Test class for pdf generation
  /// </summary>
  [TestClass]
    public class PdfGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IFileGenerator _target;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock dossier note repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        /// <summary>
        /// The mock company detail repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyDetailRepository;

        /// <summary>
        /// The mock customer sso details repository
        /// </summary>
        private Mock<ICustomerSsoDetailsRepository> _mockCustomerSsoDetailsRepository;

        /// <summary>
        /// The mock file wrapper
        /// </summary>
        private Mock<IFileWrapper> _mockFileWrapper;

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
            _mockCompanyDetailRepository = new Mock<ICompanyRepository>();
            _mockCompanyDetailRepository.SetupAllProperties();
            _mockDossierNoteRepository = new Mock<IDossierNoteRepository>();
            _mockDossierNoteRepository.SetupAllProperties();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCompanyRepository.SetupAllProperties();
            _mockCustomerSsoDetailsRepository = new Mock<ICustomerSsoDetailsRepository>();
            _mockFileWrapper = new Mock<IFileWrapper>();
            var pdfHeaderFooter = new PdfHeaderFooter("LI", new DossierPermalink("LI"), _mockCompanyDetailRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            var pdfBody = new PdfBody("LI", new DossierPermalink("LI"), _mockDossierNoteRepository.Object, new CompanyDetail("LI", _mockCompanyDetailRepository.Object, _mockCustomerSsoDetailsRepository.Object), _mockFileWrapper.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _target = new PdfGenerator("LI", pdfHeaderFooter, pdfBody, _mockFileWrapper.Object)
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
        /// Scenario: Generate pdf document for null.
        /// Expectation: The result should Empty.
        /// </summary>
        [TestMethod]
        public void GenerateDocumentForEmptyResultTest()
        {
            //Act
            var actual = _target.GenerateDocument(null);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Generate pdf document without html template content.
        /// Expectation: The result should Empty.
        /// </summary>
        [TestMethod]
        public void GenerateDocumentWithoutHtmlTemplateContentTest()
        {
            //Arrange
            _mockFileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(false);

            //Act
            var actual = _target.GenerateDocument(DossierData);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Generate pdf document for dossier.
        /// Expectation: Result should not be null and returns byte array of document.
        /// </summary>
        [TestMethod]
        public void GenerateDocumentTest()
        {
            //Arrange
            _mockCompanyDetailRepository.Setup(x => x.GetCompanyLogoByUserId(It.IsAny<int>(), It.IsAny<string>())).Returns(Common.TestData.LogoImage);
            _mockDossierNoteRepository.Setup(x => x.GetUuid(It.IsAny<long>())).Returns(UuId);
            _mockCompanyDetailRepository.Setup(x => x.GetCompanyThemeColor(It.IsAny<int>(), It.IsAny<string>())).Returns("#CC0000");
            _mockFileWrapper.Setup(x => x.ReadAllText(It.IsAny<string>())).Returns(PdfDossierHtml);
            _mockFileWrapper.SetupSequence(x => x.Exists(It.IsAny<string>())).Returns(true).Returns(false).Returns(false).Returns(false);

            //Act
            var actual = _target.GenerateDocument(DossierData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Generate pdf document from citation dossier.
        /// Expectation: Result should not be null and returns byte array of document.
        /// </summary>
        [TestMethod]
        public void GenerateDocumentFromCitationDossierTest()
        {
            //Arrange
            _mockCompanyDetailRepository.Setup(x => x.GetCompanyLogoByUserId(It.IsAny<int>(), It.IsAny<string>())).Returns(Common.TestData.LogoImage);
            _mockDossierNoteRepository.Setup(x => x.GetUuid(It.IsAny<long>())).Returns(UuId);
            _mockCompanyDetailRepository.Setup(x => x.GetCompanyThemeColor(It.IsAny<int>(), It.IsAny<string>())).Returns("#CC0000");
            _mockFileWrapper.Setup(x => x.ReadAllText(It.IsAny<string>())).Returns(PdfDossierHtml);
            _mockFileWrapper.SetupSequence(x => x.Exists(It.IsAny<string>())).Returns(true).Returns(false).Returns(false).Returns(false);

            //Act
            var actual = _target.GenerateDocument(CitationDossierData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Generate pdf document for collection.
        /// Expectation: Result should not be null and returns byte array of document.
        /// </summary>
        [TestMethod]
        public void GenerateDocumentForCollectionTest()
        {
            //Arrange 
            var newsletterData = DossierData;
            newsletterData.DossierInformation.DossierType = DossierType.Collection;
            _mockCompanyDetailRepository.Setup(x => x.GetCompanyLogoByUserId(It.IsAny<int>(), It.IsAny<string>())).Returns(Common.TestData.LogoImage);
            _mockDossierNoteRepository.Setup(x => x.GetUuid(It.IsAny<long>())).Returns(UuId);
            _mockCompanyDetailRepository.Setup(x => x.GetCompanyThemeColor(It.IsAny<int>(), It.IsAny<string>())).Returns(string.Empty);
            _mockFileWrapper.SetupSequence(x => x.Exists(It.IsAny<string>())).Returns(true).Returns(false).Returns(false).Returns(false);
            _mockFileWrapper.Setup(x => x.ReadAllText(It.IsAny<string>())).Returns(PdfDossierHtml);

            //Act
            var actual = _target.GenerateDocument(newsletterData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Generate pdf document for single result
        /// Expectation: Result should not be null and returns byte array of document.
        /// </summary>
        [TestMethod]
        public void GenerateDocumentForSingleResultTest()
        {
            //Arrange 
            var dossierData = DossierData;
            dossierData.Documents.Clear();
            dossierData.Documents.Add(Documents.ElementAt(2));
            _mockCompanyDetailRepository.Setup(x => x.GetCompanyLogoByUserId(It.IsAny<int>(), It.IsAny<string>())).Returns(Common.TestData.LogoImageNull);
            _mockCompanyDetailRepository.Setup(x => x.GetCompanyThemeColor(It.IsAny<int>(), It.IsAny<string>())).Returns(string.Empty);
            _mockFileWrapper.SetupSequence(x => x.Exists(It.IsAny<string>())).Returns(true).Returns(false);
            _mockFileWrapper.Setup(x => x.ReadAllText(It.IsAny<string>())).Returns(PdfDossierHtml);

            //Act
            var actual = _target.GenerateDocument(dossierData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Generate pdf document for single dossier dossier note.
        /// Expectation: Result should not be null and returns byte array of document.
        /// </summary>
        [TestMethod]
        public void GenerateDocumentForDossierNoteTest()
        {
            //Arrange 
            var dossierData = DossierData;
            dossierData.Documents.Clear();
            dossierData.Documents.Add(DossierNote);
            _mockCompanyDetailRepository.Setup(x => x.GetCompanyLogoByUserId(It.IsAny<int>(), It.IsAny<string>())).Returns(Common.TestData.LogoImageNull);
            _mockCompanyDetailRepository.Setup(x => x.GetCompanyThemeColor(It.IsAny<int>(), It.IsAny<string>())).Returns(string.Empty);
            _mockFileWrapper.SetupSequence(x => x.Exists(It.IsAny<string>())).Returns(true).Returns(false).Returns(false);
            _mockFileWrapper.Setup(x => x.ReadAllText(It.IsAny<string>())).Returns(PdfDossierHtml);

            //Act
            var actual = _target.GenerateDocument(dossierData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Generate pdf document from dossier which contains document, note and source.
        /// Expectation: Result should not be null and returns byte array of document.
        /// </summary>
        [TestMethod]
        public void GenerateDocumentFromDossierWhichContainsDocumentAndNoteAndSourceTest()
        {
            //Arrange
            var combinedDossierData = DossierData;
            combinedDossierData.Documents.Clear();
            combinedDossierData.Documents.AddRange(XmlGeneratorTest.CombinedResultOfDocumentAndNoteAndSource);
            _mockCompanyDetailRepository.Setup(x => x.GetCompanyLogoByUserId(It.IsAny<int>(), It.IsAny<string>())).Returns(Common.TestData.LogoImage);
            _mockCompanyDetailRepository.Setup(x => x.GetCompanyThemeColor(It.IsAny<int>(), It.IsAny<string>())).Returns("#CC0000");
            _mockFileWrapper.SetupSequence(x => x.Exists(It.IsAny<string>())).Returns(true).Returns(false);
            _mockFileWrapper.Setup(x => x.ReadAllText(It.IsAny<string>())).Returns(PdfDossierHtml);

            //Act
            var actual = _target.GenerateDocument(combinedDossierData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the uu identifier.
        /// </summary>
        /// <value>
        /// The uu identifier.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "UuId"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Uu"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Uu")]
        private static string UuId => "b421793e-5e5a-4d66-9afc-84d727b883dc";

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        private static DossierData DossierData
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
        /// Gets the dossier note.
        /// </summary>
        /// <value>
        /// The dossier note.
        /// </value>
        private static Model.BusinessModel.SearchV2.Document DossierNote
        {
            get
            {
                return new Model.BusinessModel.SearchV2.Document
                {
                    Id = "5325",
                    DisplayTitle = "Notities: Test Note pdf",
                    DisplaySubtitle = "Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af.",
                    ResultDocumentType = ResultDocumentType.DossierNote,
                    DocumentType = "Notities",
                    Jurisdiction = "Intern",
                    DisplaySummary = "<strong>Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af.</strong>",
                    DossierSearchInformation = new DossierSearchInformation
                    {
                        DossierDocumentId = 163700,
                        DossierSortingPriority = 5,
                        NoteId = 5325,
                        NoteUuid = "8ee2de-78rebd-7848eed",
                        DossierNoteUrl = "http://www.dossierNote1.comx"
                    }
                };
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
                        Id = "20373153",
                        DisplayTitle = "Rechtspraak.nl - ECLI:NL:RBAMS:2015:2442 - Rechtbank Amsterdam - 15-04-2015 ",
                        DisplaySubtitle = "Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af. " +
                                          "Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af. " +
                                          "Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af. " +
                                          "Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af. " +
                                          "Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af. " +
                                          "Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af. " +
                                          "Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af. ",
                        Url = "documents/20373153?srcfrm=Dossiers",
                        ResultDocumentType = ResultDocumentType.Default,
                        Sources = new[] {"ABM", "Test"},
                        SearchNumber = "157dehfd",
                        PublicationNumber = "MNieuws",
                        NumericPublicationDate = 20180817,
                        LawArea = new[] {"Arbeids/Sociaal Recht (o.m. BW 7.10)"},
                        Jurisdiction = "Test Jurisdiction",
                        IssuingInstitution = "ACM",
                        DocumentType = "Nieuws",
                        NumericDateAdded = 20180821,
                        DossierSearchInformation = new DossierSearchInformation
                        {
                            DocumentVisibility = "Default",
                            DossierDocumentId = 163662,
                            DossierSortingPriority = 1,
                            DocumentAddedDate = DateTime.Now,
                            DossierNoteUrl = "http://www.dossierNote.comx"
                        },
                        DisplaySummary = "<strong>Test 1 pdf: Lorem Ipsum is simply dummy text of the printing and typesetting industry.</strong>"
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "20408767",
                        DisplayTitle = "Notities: Test pdf",
                        DisplaySubtitle = "Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af. " +
                                          "Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af. " +
                                          "Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af. " +
                                          "Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af. " +
                                          "Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af. " +
                                          "Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af. " +
                                          "Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af. ",
                        ResultDocumentType = ResultDocumentType.DossierNote,
                        DocumentType = "Notities",
                        Jurisdiction = "Intern",
                        Summary = "Test",
                        DossierSearchInformation = new DossierSearchInformation
                        {
                            DossierDocumentId = 163660,
                            DossierSortingPriority = 2,
                            SubDossierId = 1662,
                            SubDossierLevelId = 1,
                            DocumentAddedDate = DateTime.Now,
                            DocumentVisibility = "DEFAULT",
                            NoteId = 5325,
                            NoteUuid = "8ee2de-78rebd-7848eed",
                            DossierNoteUrl = "http://www.dossierNote.comx"
                        }
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "-1",
                        ResultDocumentType = ResultDocumentType.SubDossier,
                        DisplayTitle = "Sub Dossier Pdf test",
                        DossierSearchInformation = new DossierSearchInformation
                        {
                            DossierDocumentId = 163661,
                            DossierSortingPriority = 3,
                            SubDossierId = 2672,
                            SubDossierLevelId = 1
                        },
                        DisplaySummary = "<strong>Test 1 pdf: Lorem Ipsum is simply dummy text of the printing and typesetting industry.</strong>"
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "20400804",
                        DisplayTitle = "Rechtspraak.nl - ECLI:NL:RBAMS:2015:2772 - Rechtbank Amsterdam - 15-04-2015 ",
                        DisplaySubtitle = "Flitskrediet en Litouws recht en consumentenbesch Lorem Ipsum is simply dummy text of the printing and typesetting industry.Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum" +
                                          "Lorem Ipsum is simply dummy text of the printing and typesetting industry.Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum" +
                                          "Lorem Ipsum is simply dummy text of the printing and typesetting industry.Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum" +
                                          "Lorem Ipsum is simply dummy text of the printing and typesetting industry.Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum" +
                                          "Lorem Ipsum is simply dummy text of the printing and typesetting industry.Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum",
                        Url = "documents/20400804?srcfrm=Dossiers",
                        Summary = "Flitskrediet en Litouws recht en consumentenbesch",
                        Sources = new[] {"ABM", "Test"},
                        SearchNumber = "157dehfd",
                        PublicationNumber = "MNieuws",
                        NumericPublicationDate = 20180822,
                        LawArea = new[] {"Arbeids/Sociaal Recht (o.m. BW 7.10)"},
                        Jurisdiction = "Nederland",
                        IssuingInstitution = "Rechtbank limburg",
                        DocumentType = "Rechtspraak",
                        NumericDateAdded = 20180823,
                        ResultDocumentType = ResultDocumentType.Default,
                        DossierSearchInformation = new DossierSearchInformation
                        {
                            DocumentVisibility = "DEFAULT",
                            DossierDocumentId = 163663,
                            DossierSortingPriority = 4
                        }
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "20400805",
                        DisplayTitle = "Rechtspraak.nl - ECLI:NL:RBAMS:2015:2772 - Rechtbank Amsterdam - 15-04-2015 ",
                        DisplaySubtitle = "Flitskrediet en Litouws recht en consumentenbesch Lorem Ipsum is simply dummy text of the printing and typesetting industry.Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum" +
                                          "Lorem Ipsum is simply dummy text of the printing and typesetting industry.Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum" +
                                          "Lorem Ipsum is simply dummy text of the printing and typesetting industry.Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum" +
                                          "Lorem Ipsum is simply dummy text of the printing and typesetting industry.Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum" +
                                          "Lorem Ipsum is simply dummy text of the printing and typesetting industry.Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum",
                        Summary = "Flitskrediet en Litouws recht en consumentenbesch",
                        Sources = new[] {"ABM", "Test"},
                        SearchNumber = "157dehfd",
                        PublicationNumber = "MNieuws",
                        NumericPublicationDate = 20180822,
                        LawArea = new[] {"Arbeids/Sociaal Recht (o.m. BW 7.10)"},
                        Jurisdiction = "Nederland",
                        IssuingInstitution = "Rechtbank limburg",
                        DocumentType = "Rechtspraak",
                        NumericDateAdded = 20180823,
                        ResultDocumentType = ResultDocumentType.Default,
                        DossierSearchInformation = new DossierSearchInformation
                        {
                            DocumentVisibility = "DEFAULT",
                            DossierDocumentId = 163663,
                            DossierSortingPriority = 4
                        }
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "5325",
                        DisplayTitle = "Notities: Test Note pdf",
                        DisplaySubtitle = "Eiseres legt - samengevat - aan haar vordering tot vernietiging van een arbitraal vonnis ten grondslag dat het scheidsgerecht zich niet aan zijn opdracht heeft gehouden, alsmede dat het bestreden vonnis niet met redenen is omkleed, zoals bedoeld in artikel 1065 lid 1 onder c en d Wetboek van Burgerlijke Rechtsvordering. De rechtbank wijst de vordering af.",
                        ResultDocumentType = ResultDocumentType.DossierNote,
                        DocumentType = "Notities",
                        Jurisdiction = "Intern",
                        DossierSearchInformation = new DossierSearchInformation
                        {
                            DossierDocumentId = 163700,
                            DossierSortingPriority = 5,
                            NoteId = 5325,
                            NoteUuid = "8ee2de-78rebd-7848eed",
                            DossierNoteUrl = "http://www.dossierNote1.comx"
                        },
                        DisplaySummary = "<strong>Test 1 pdf: Lorem Ipsum is simply dummy text of the printing and typesetting industry.</strong>"
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "-1",
                        ResultDocumentType = ResultDocumentType.SubDossier,
                        DisplayTitle = "Sub Dossier Pdf test 1",
                        DossierSearchInformation = new DossierSearchInformation
                        {
                            DossierDocumentId = 163662,
                            DossierSortingPriority = 3,
                            SubDossierId = 2673,
                            SubDossierLevelId = 2
                        },
                        Summary = "Test"
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "-1",
                        ResultDocumentType = ResultDocumentType.SubDossier,
                        DisplayTitle = "Sub Dossier Pdf test 2",
                        DossierSearchInformation = new DossierSearchInformation
                        {
                            DossierDocumentId = 163663,
                            DossierSortingPriority = 4,
                            SubDossierId = 2674,
                            SubDossierLevelId = 3
                        },
                        Summary = "Test"
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "-1",
                        ResultDocumentType = ResultDocumentType.SubDossier,
                        DisplayTitle = "Sub Dossier Pdf test 3",
                        DossierSearchInformation = new DossierSearchInformation
                        {
                            DossierDocumentId = 163664,
                            DossierSortingPriority = 5,
                            SubDossierId = 2675,
                            SubDossierLevelId = 4
                        },
                        DisplaySummary = "<strong>Test 1 pdf: Lorem Ipsum is simply dummy text of the printing and typesetting industry.</strong>"
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "2910",
                        DisplayTitle = "Blog - BirdBuzz ",
                        DisplaySubtitle = "Blogs - Diversen",
                        Summary = "Bird & Bird levert niet alleen juridische dienstverlening op maat aan haar cliënten, maar deelt ook kennis via tijdschriften.",
                        PublicationNumber = "MNieuws",
                        NumericPublicationDate = 20180822,
                        LawArea = new[] {"Algemeen"},
                        Jurisdiction = "Nederland",
                        IssuingInstitution = "Rechtbank limburg",
                        NumericDateAdded = 20180823,
                        ResultDocumentType = ResultDocumentType.Source,
                        DossierSearchInformation = new DossierSearchInformation
                        {
                            DocumentVisibility = "SOURCE",
                            DossierDocumentId = 163663,
                            DossierSortingPriority = 4
                        }
                    }
                };
                documents.ElementAt(0).DossierSearchInformation.AttachedNotes.Add(new DossierNote
                {
                    Id = 5326,
                    DocumentId = "20408768",
                    DossierNoteUrl = "https://www.abc.com",
                    Subtitle = "Test pdf: Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum" +
                               "Test pdf: Lorem Ipsum is simply dummy text of the printing and typesetting industry.Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum" +
                               "Test pdf: Lorem Ipsum is simply dummy text of the printing and typesetting industry.Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum",
                    Title = "Test attached note",
                    IsPendingNote = false,
                    DisplaySummary = "<strong>Test 1 pdf: Lorem Ipsum is simply dummy text of the printing and typesetting industry.</strong>"
                });
                documents.ElementAt(4).DossierSearchInformation.AttachedNotes.Add(new DossierNote
                {
                    Id = 5328,
                    DocumentId = "20408770",
                    DossierNoteUrl = "https://www.abcdef.com",
                    Subtitle = "Test 1 pdf: Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum",
                    Title = "Test attached note 1",
                    IsPendingNote = false,
                    DisplaySummary = "<strong>Test 1 pdf: Lorem Ipsum is simply dummy text of the printing and typesetting industry.</strong>"
                });
                return documents;
            }
        }

        /// <summary>
        /// Gets the PDF dossier HTML
        /// </summary>
        /// <value>
        /// The PDF dossier HTML.
        /// </value>
        private static string PdfDossierHtml
        {
            get
            {
                const string htmlString = "<!DOCTYPE html> <html lang=\"en\" xmlns=\"http://www.w3.org/1999/xhtml\"><head> <style> html body {font-family: Arial, sans-serif !important; color: #000000;font-size: 12pt !important;font-weight: normal;}html { width: 94%;}p, li {letter-spacing: 0.50pt;} @page { margin-top: 100pt; margin-right: 30pt; margin-left: 30pt; margin-bottom: 38pt; @top-right { content: \"{DOSSIER_DATE}\"; font-size: 12px; font-family: Arial, Helvetica, sans-serif !important; color: #000000; } @top-left { content: \"{DOSSIER_NAME}\"; background-image: url(\"{DOSSIER_LOGO_IMAGE}\");background-repeat: no-repeat; background-position: left 90px; font-size: 12px; font-family: Arial, Helvetica, sans-serif !important; color: #000000; } @bottom-right { color: #000000; font-family: Arial, sans-serif; margin-bottom: 16px; content: \"{DOSSIER_PDF_PAGE} \" counter(page) \" {OF}  \" counter(pages); font-size: 12px; }} </style></head><body><div>{DOSSIER_BODY}</div></body></html>";
                return htmlString;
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