using LI.BusinessLayer.Document.HighlightedAnnotation;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Repository.Document;
using LI.Model.BusinessModel.Documents.DocumentAnnotationHighlightedText;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Document.HighlightedAnnotation
{
    /// <summary>
    /// Document annotation highlighted text provider test class
    /// </summary>
    [TestClass]
    public class DocumentAnnotationHighlightedTextProviderTest : TestBase
    {
        #region Member veriables

        /// <summary>
        /// The target
        /// </summary>
        private DocumentAnnotationHighlightedTextProvider _target;

        /// <summary>
        /// The mock document annotation highlighted text repository
        /// </summary>
        private Mock<IDocumentAnnotationHighlightedTextRepository> _mockDocumentAnnotationHighlightedTextRepository;

        /// <summary>
        /// The mock source provider
        /// </summary>
        private Mock<ISourceProvider> _mockSourceProvider;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDocumentAnnotationHighlightedTextRepository = new Mock<IDocumentAnnotationHighlightedTextRepository>();
            _mockSourceProvider = new Mock<ISourceProvider>();
            _target = new DocumentAnnotationHighlightedTextProvider(SubSiteCode.LegalIntelligence, _mockDocumentAnnotationHighlightedTextRepository.Object, _mockSourceProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// The test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test "GetDocumentAnnotationHighlightedTexts" method to get the document annotation highlighted texts test.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetDocumentAnnotationHighlightedTextsTest()
        {
            //Arrange
            _mockDocumentAnnotationHighlightedTextRepository.Setup(x => x.GetMappedSourceCountByUserId(It.IsAny<int>())).Returns(GetMappedSourceCountByUserId);
            _mockDocumentAnnotationHighlightedTextRepository.Setup(x => x.GetDocumentAnnotationHighlightedTexts(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetDocumentAnnotationHighlightedTexts);
            _mockSourceProvider.SetupSequence(x => x.GetSourceDetails(It.IsAny<List<int>>())).Returns(SolrDocuments).Returns(SolrDocuments);

            //Act
            var actual = _target.GetDocumentAnnotationHighlightedTexts(DocumentAnnotationHighlightedTextRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.AnnotationHighlightedTexts);
            Assert.IsTrue(actual.AnnotationHighlightedTexts.Count > 0);
            Assert.AreEqual(6, actual.AnnotationHighlightedTexts.Count);
            Assert.AreEqual("ff648eaf-010e-5910 - 7610 - 6fa144704fb8", actual.AnnotationHighlightedTexts.ElementAt(0).AnnotationId);
            Assert.AreEqual("Benthams ideale koepelgevangenis waarin een bewaker vanuit het centrum alziend toezicht houdt op de gevangenen", actual.AnnotationHighlightedTexts.ElementAt(0).HighlightedText);
            Assert.AreEqual(1, actual.AnnotationHighlightedTexts.ElementAt(0).Id);
            Assert.AreEqual(114978, actual.AnnotationHighlightedTexts.ElementAt(0).UserId);
            Assert.AreEqual(11165, actual.AnnotationHighlightedTexts.ElementAt(0).SourceId);
            Assert.AreEqual(37, actual.AnnotationHighlightedTexts.ElementAt(0).PageNumber);
            Assert.AreEqual("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019", actual.AnnotationHighlightedTexts.ElementAt(0).Source);
            Assert.AreEqual(11107, actual.AnnotationHighlightedTexts.ElementAt(0).DossierNoteId);
            Assert.AreEqual("Barkhuysen, T.; Marseille, A.T.; Peters, J.A.F.; Schlössels, R.J.N.; Ouden den, W., 25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019, Wolters Kluwer, 2019. \"et gaat daarbij echter om een juridisering de goede kant op, met een rechtsregel die zich richt ‘op de burger zoals die echt bestaat’. Zo kan afstand worden genomen van burgeronvriendelijke adagia zoals lex dura, regel = regel etc., en wordt juridische ruimte geschapen voor werkelijk maatwerk op basis van een realistisch burgerbeeld. Als de nieuwe burger dan wordt aangeduid als responsieve burger, breng ik graag het offer van een nieuw juichwoord.\"", actual.AnnotationHighlightedTexts.ElementAt(0).DossierNoteText);
            Assert.AreEqual(8, actual.Navigation.Count);
            Assert.AreEqual("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019", actual.Navigation.ElementAt(0).DisplayText);
            Assert.AreEqual(11165, actual.Navigation.ElementAt(0).Value);
            Assert.IsTrue(actual.Navigation.ElementAt(0).IsSelected);
        }

        /// <summary>
        /// Scenario: Test method when no document found in solr for navigation.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetDocumentAnnotationHighlightedTextsWhenNoDataFoundInSolrForNavigationTest()
        {
            //Arrange
            _mockDocumentAnnotationHighlightedTextRepository.Setup(x => x.GetMappedSourceCountByUserId(It.IsAny<int>())).Returns(GetMappedSourceCountByUserId);
            _mockDocumentAnnotationHighlightedTextRepository.Setup(x => x.GetDocumentAnnotationHighlightedTexts(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetDocumentAnnotationHighlightedTexts);
            _mockSourceProvider.SetupSequence(x => x.GetSourceDetails(It.IsAny<List<int>>())).Returns((ICollection<SolrDocument>)null).Returns(SolrDocuments);

            //Act
            var actual = _target.GetDocumentAnnotationHighlightedTexts(DocumentAnnotationHighlightedTextRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.AnnotationHighlightedTexts);
            Assert.IsFalse(actual.AnnotationHighlightedTexts.Count > 0);
            Assert.IsNotNull(actual.Navigation);
            Assert.IsFalse(actual.Navigation.Count > 0);
        }

        /// <summary>
        /// Scenario: Test method when no data found in database.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetDocumentAnnotationHighlightedTextsWhenNoDataFoundInTableTest()
        {
            //Arrange
            _mockDocumentAnnotationHighlightedTextRepository.Setup(x => x.GetMappedSourceCountByUserId(It.IsAny<int>())).Returns(GetMappedSourceCountByUserId);
            _mockDocumentAnnotationHighlightedTextRepository.Setup(x => x.GetDocumentAnnotationHighlightedTexts(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns((DataSet)null);
            _mockSourceProvider.SetupSequence(x => x.GetSourceDetails(It.IsAny<List<int>>())).Returns(SolrDocuments).Returns(SolrDocuments);

            //Act
            var actual = _target.GetDocumentAnnotationHighlightedTexts(DocumentAnnotationHighlightedTextRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.AnnotationHighlightedTexts);
            Assert.IsFalse(actual.AnnotationHighlightedTexts.Count > 0);
            Assert.AreEqual(8, actual.Navigation.Count);
            Assert.AreEqual("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019", actual.Navigation.ElementAt(0).DisplayText);
            Assert.AreEqual(11165, actual.Navigation.ElementAt(0).Value);
            Assert.IsTrue(actual.Navigation.ElementAt(0).IsSelected);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentAnnotationHighlightedTexts" method when no source ids found from database.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetDocumentAnnotationHighlightedTextsWhenNoSourceIdsFoundTest()
        {
            //Arrange
            _mockDocumentAnnotationHighlightedTextRepository.Setup(x => x.GetMappedSourceCountByUserId(It.IsAny<int>())).Returns((DataSet)null);
            _mockDocumentAnnotationHighlightedTextRepository.Setup(x => x.GetDocumentAnnotationHighlightedTexts(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetDocumentAnnotationHighlightedTexts);
            _mockSourceProvider.SetupSequence(x => x.GetSourceDetails(It.IsAny<List<int>>())).Returns(SolrDocuments).Returns(SolrDocuments);

            //Act
            var actual = _target.GetDocumentAnnotationHighlightedTexts(DocumentAnnotationHighlightedTextRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.AnnotationHighlightedTexts);
            Assert.IsFalse(actual.AnnotationHighlightedTexts.Count > 0);
            Assert.IsNotNull(actual.Navigation);
            Assert.IsFalse(actual.Navigation.Count > 0);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentAnnotationHighlightedTexts" method to get the document annotation highlighted texts without user identifier test
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetDocumentAnnotationHighlightedTextsWithoutUserIdTest()
        {
            //Arrange
            var request = DocumentAnnotationHighlightedTextRequest;
            request.UserId = 0;

            //Act
            var actual = _target.GetDocumentAnnotationHighlightedTexts(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.AnnotationHighlightedTexts);
            Assert.IsFalse(actual.AnnotationHighlightedTexts.Count > 0);
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentAnnotationHighlightedTextsWithNullRequestTest()
        {
            //Act
            var actual = _target.GetDocumentAnnotationHighlightedTexts(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.AnnotationHighlightedTexts);
            Assert.IsFalse(actual.AnnotationHighlightedTexts.Count > 0);
        }

        /// <summary>
        /// Scenario: Test "GetSourceIdsByUserId" method to get the source ids with user identifier test
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetSourceIdsByUserIdTest()
        {
            //Arrange
            var userId = 114978;
            _mockDocumentAnnotationHighlightedTextRepository.Setup(x => x.GetMappedSourceCountByUserId(It.IsAny<int>())).Returns(GetMappedSourceCountByUserId);

            //Act
            var actual = _target.GetSourceIdsByUserId(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(8, actual.Count);
            Assert.AreEqual(11165, actual.ElementAt(0));
            _mockDocumentAnnotationHighlightedTextRepository.Verify(x => x.GetMappedSourceCountByUserId(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "GetSourceIdsByUserId" method to get the source ids with zero user identifier test
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetSourceIdsByUserIdWithZeroUserIdTest()
        {
            //Arrange
            var userId = 0;

            //Act
            var actual = _target.GetSourceIdsByUserId(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockDocumentAnnotationHighlightedTextRepository.Verify(x => x.GetMappedSourceCountByUserId(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "GetSourceIdsByUserId" method to get the source ids when no record found from database.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetSourceIdsByUserIdWhenNoRecordTest()
        {
            //Arrange
            var userId = 114978;
            _mockDocumentAnnotationHighlightedTextRepository.Setup(x => x.GetMappedSourceCountByUserId(It.IsAny<int>())).Returns((DataSet)null);

            //Act
            var actual = _target.GetSourceIdsByUserId(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockDocumentAnnotationHighlightedTextRepository.Verify(x => x.GetMappedSourceCountByUserId(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "GetSourceIdBySource" method to get source id by source.
        /// Expectation: It should return source id.
        /// </summary>
        [TestMethod]
        public void GetSourceIdBySourceTest()
        {
            //Arrange
            _mockSourceProvider.Setup(x => x.GetSourceIdBySource(It.IsAny<string>())).Returns(11165);

            //Act
            var actual = _target.GetSourceIdBySource("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(11165, actual);
        }

        /// <summary>
        /// Scenario: Test "GetSourceIdBySource" method to get source id by source where no source found.
        /// Expectation: It should be null.
        /// </summary>
        [TestMethod]
        public void GetSourceIdBySourceWithNoRecordTest()
        {
            //Arrange
            _mockSourceProvider.Setup(x => x.GetSourceIdBySource(It.IsAny<string>())).Returns((int?)null);

            //Act
            var actual = _target.GetSourceIdBySource("25 jaar Awb In eenheid en verscheidenheid");

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetSourceIdBySource" method to get source id by source with empty source where no source found.
        /// Expectation: It should be null.
        /// </summary>
        [TestMethod]
        public void GetSourceIdBySourceWithEmptySourceTest()
        {
            //Arrange
            _mockSourceProvider.Setup(x => x.GetSourceIdBySource(It.IsAny<string>())).Returns((int?)null);

            //Act
            var actual = _target.GetSourceIdBySource(string.Empty);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the document annotation highlighted text request.
        /// </summary>
        /// <value>
        /// The document annotation highlighted text request.
        /// </value>
        private static DocumentAnnotationHighlightedTextRequest DocumentAnnotationHighlightedTextRequest => new DocumentAnnotationHighlightedTextRequest
        {
            UserId = 114978,
            StartOffset = 20,
            SourceId = 11165,
            SearchText = "AW"
        };

        /// <summary>
        /// Gets the get mapped source count by user identifier.
        /// </summary>
        /// <value>
        /// The get mapped source count by user identifier.
        /// </value>
        private static DataSet GetMappedSourceCountByUserId
        {
            get
            {
                var getMappedSourceCountByUserId = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
                dataTable.Clear();
                dataTable.Columns.Add("SourceId", typeof(int));
                dataTable.Columns.Add("Counts", typeof(int));
                var dataRow = dataTable.NewRow();
                dataRow["SourceId"] = 11165;
                dataRow["Counts"] = 23;
                dataTable.Rows.Add(dataRow);
                var dataRow1 = dataTable.NewRow();
                dataRow1["SourceId"] = 11639;
                dataRow1["Counts"] = 9;
                dataTable.Rows.Add(dataRow1);
                var dataRow2 = dataTable.NewRow();
                dataRow2["SourceId"] = 100173;
                dataRow2["Counts"] = 6;
                dataTable.Rows.Add(dataRow2);
                var dataRow3 = dataTable.NewRow();
                dataRow3["SourceId"] = 106809;
                dataRow3["Counts"] = 3;
                dataTable.Rows.Add(dataRow3);
                var dataRow4 = dataTable.NewRow();
                dataRow4["SourceId"] = 11018;
                dataRow4["Counts"] = 7;
                dataTable.Rows.Add(dataRow4);
                var dataRow5 = dataTable.NewRow();
                dataRow5["SourceId"] = 10704;
                dataRow5["Counts"] = 2;
                dataTable.Rows.Add(dataRow5);
                var dataRow6 = dataTable.NewRow();
                dataRow6["SourceId"] = 14424;
                dataRow6["Counts"] = 2;
                dataTable.Rows.Add(dataRow6);
                var dataRow7 = dataTable.NewRow();
                dataRow7["SourceId"] = 11658;
                dataRow7["Counts"] = 9;
                dataTable.Rows.Add(dataRow7);
                getMappedSourceCountByUserId.Tables.Add(dataTable);
                return getMappedSourceCountByUserId;
            }
        }

        /// <summary>
        /// Gets the solr documents.
        /// </summary>
        /// <value>
        /// The solr documents.
        /// </value>
        private static ICollection<SolrDocument> SolrDocuments => new List<SolrDocument>
        {
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.SourceId, 10704),
                    new DocumentField(SearchIndex.Source, new[] {"Verzekerd van toezicht - druk: 2 - 2010"})
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.SourceId, 11018),
                    new DocumentField(SearchIndex.Source, new[] {"Klantbelang Centraal - druk: 1 - 2012"})
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.SourceId, 11165),
                    new DocumentField(SearchIndex.Source, new[] {"25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019"})
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.SourceId, 11639),
                    new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"})
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.SourceId, 11658),
                    new DocumentField(SearchIndex.Source, new[] {"De Koning in het Nederlandse staatsrecht - druk: 1 - 2005"})
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.SourceId, 14424),
                    new DocumentField(SearchIndex.Source, new[] {"Uniform Aanbestedingsreglement (UAR) - druk: onbekend - 2002"})
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.SourceId, 100173),
                    new DocumentField(SearchIndex.Source, new[] {"2030: Het juridische instrumentarium voor mitigatie van klimaatverandering, energietransitie en adaptatie in Nederland - druk: 1 - 2020"})
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.SourceId, 106809),
                    new DocumentField(SearchIndex.Source, new[] {"Goederenrecht - druk: 7 - 2022"})
                }
            }
        };

        /// <summary>
        /// Gets the get document annotation highlighted texts.
        /// </summary>
        /// <value>
        /// The get document annotation highlighted texts.
        /// </value>
        private static DataSet GetDocumentAnnotationHighlightedTexts
        {
            get
            {
                var documentAnnotationHighlightedTextData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
                dataTable.Clear();
                dataTable.Columns.Add("Id", typeof(long));
                dataTable.Columns.Add("UserId", typeof(int));
                dataTable.Columns.Add("SourceId", typeof(int));
                dataTable.Columns.Add("PageNumber", typeof(int));
                dataTable.Columns.Add("HighlightedText", typeof(string));
                dataTable.Columns.Add("AnnotationId", typeof(string));
                dataTable.Columns.Add("AddedDate", typeof(DateTime));
                dataTable.Columns.Add("DossierNoteId", typeof(long));
                dataTable.Columns.Add("DossierNoteText", typeof(string));
                dataTable.Columns.Add("TotalRows", typeof(int));
                var dataRow = dataTable.NewRow();
                dataRow["Id"] = 1;
                dataRow["UserId"] = 114978;
                dataRow["SourceId"] = 11165;
                dataRow["PageNumber"] = 37;
                dataRow["HighlightedText"] = "Benthams ideale koepelgevangenis waarin een bewaker vanuit het centrum alziend toezicht houdt op de gevangenen";
                dataRow["AnnotationId"] = "ff648eaf-010e-5910 - 7610 - 6fa144704fb8";
                dataRow["AddedDate"] = new DateTime(2023, 08, 31, 0, 0, 0, DateTimeKind.Unspecified);
                dataRow["DossierNoteId"] = 11107;
                dataRow["DossierNoteText"] = "<span>Barkhuysen, T.; Marseille, A.T.; Peters, J.A.F.; Schlössels, R.J.N.; Ouden den, W., <em>25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019</em>, Wolters Kluwer, 2019. </span><p>\"et gaat daarbij echter om een juridisering de goede kant op, met een rechtsregel die zich richt ‘op de burger zoals die echt bestaat’. Zo kan afstand worden genomen van burgeronvriendelijke adagia zoals lex dura, regel = regel etc., en wordt juridische ruimte geschapen voor werkelijk maatwerk op basis van een realistisch burgerbeeld. Als de nieuwe burger dan wordt aangeduid als responsieve burger, breng ik graag het offer van een nieuw juichwoord.\"</p>";
                dataRow["TotalRows"] = 6;
                dataTable.Rows.Add(dataRow);
                var dataRow1 = dataTable.NewRow();
                dataRow1["Id"] = 2;
                dataRow1["UserId"] = 114978;
                dataRow1["SourceId"] = 11639;
                dataRow1["PageNumber"] = 51;
                dataRow1["HighlightedText"] = "art. 4:202 lid 3 jo. art. 4:211 lid 3 BW";
                dataRow1["AnnotationId"] = "ce960ba9-07b5-ffed-e6ea-40de98518e9b";
                dataRow1["AddedDate"] = new DateTime(2023, 08, 30, 0, 0, 0, DateTimeKind.Unspecified);
                dataRow1["DossierNoteId"] = 10923;
                dataRow1["DossierNoteText"] = "<span>Dieben, E.M.; Hart 't, F.M.A., <em>Klantbelang Centraal - druk: 1 - 2012</em>, Paris, 2012</span><p>\"Klantbelang Centraal maakt deel uit van de Financieel Juridische Reeks. De reeks bevat financieeljuridische uitgaven waarin de wet- en regelgeving op toegankelijke wijze wordt uitgediept.\"</p>";
                dataRow1["TotalRows"] = 6;
                dataTable.Rows.Add(dataRow1);
                var dataRow2 = dataTable.NewRow();
                dataRow2["Id"] = 3;
                dataRow2["UserId"] = 114978;
                dataRow2["SourceId"] = 100173;
                dataRow2["PageNumber"] = 64;
                dataRow2["HighlightedText"] = "De rechtbank en het hof Den Haag hebben Urgenda";
                dataRow2["AnnotationId"] = "28040b01-3cbe-df6a-ca64-26e15bdb746f";
                dataRow2["AddedDate"] = new DateTime(2023, 08, 28, 0, 0, 0, DateTimeKind.Unspecified);
                dataRow2["DossierNoteId"] = DBNull.Value;
                dataRow2["DossierNoteText"] = DBNull.Value;
                dataRow2["TotalRows"] = 6;
                dataTable.Rows.Add(dataRow2);
                var dataRow3 = dataTable.NewRow();
                dataRow3["Id"] = 4;
                dataRow3["UserId"] = 114978;
                dataRow3["SourceId"] = 106809;
                dataRow3["PageNumber"] = 470;
                dataRow3["HighlightedText"] = "Goederenrechtelijke";
                dataRow3["AnnotationId"] = "f1d87377-8487-25f1-4b95-5aa0b74f8531";
                dataRow3["AddedDate"] = new DateTime(2023, 08, 28, 0, 0, 0, DateTimeKind.Unspecified);
                dataRow3["DossierNoteId"] = DBNull.Value;
                dataRow3["DossierNoteText"] = DBNull.Value;
                dataRow3["TotalRows"] = 6;
                dataTable.Rows.Add(dataRow3);
                var dataRow4 = dataTable.NewRow();
                dataRow4["Id"] = 5;
                dataRow4["UserId"] = 114978;
                dataRow4["SourceId"] = 11018;
                dataRow4["PageNumber"] = 3;
                dataRow4["HighlightedText"] = "Bundel samengesteld onder redactie van Mr. E.M. Dieben Mr. F.M.A. ’t Hart Mr. E.M. (Eva) Dieben is werkzaam als senior jurist ‘regulatory’ bij AEGON NV Mr. F.M.A. (Frank) ’t Hart is als advocaat verbonden aan Hart advocaten N.V. te Amsterdam";
                dataRow4["AnnotationId"] = "2010d50d-a39b-b54f-8065-ce12640105c0";
                dataRow4["AddedDate"] = new DateTime(2023, 08, 25, 0, 0, 0, DateTimeKind.Unspecified);
                dataRow4["DossierNoteId"] = DBNull.Value;
                dataRow4["DossierNoteText"] = DBNull.Value;
                dataRow4["TotalRows"] = 6;
                dataTable.Rows.Add(dataRow4);
                var dataRow5 = dataTable.NewRow();
                dataRow5["Id"] = 6;
                dataRow5["UserId"] = 114978;
                dataRow5["SourceId"] = 10704;
                dataRow5["PageNumber"] = 8;
                dataRow5["HighlightedText"] = "tweede";
                dataRow5["AnnotationId"] = "68f45079-b8d6-6eb0-4d46-18f26fef2029";
                dataRow5["AddedDate"] = new DateTime(2023, 08, 22, 0, 0, 0, DateTimeKind.Unspecified);
                dataRow5["DossierNoteId"] = DBNull.Value;
                dataRow5["DossierNoteText"] = DBNull.Value;
                dataRow5["TotalRows"] = 6;
                dataTable.Rows.Add(dataRow5);
                documentAnnotationHighlightedTextData.Tables.Add(dataTable);
                return documentAnnotationHighlightedTextData;
            }
        }

        #endregion
    }
}
