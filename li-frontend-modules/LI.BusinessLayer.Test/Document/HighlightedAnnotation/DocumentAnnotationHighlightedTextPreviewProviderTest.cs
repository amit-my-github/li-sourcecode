using LI.BusinessLayer.Document.HighlightedAnnotation;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Globalization;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Repository.Document;
using LI.Model.BusinessModel.Documents.DocumentAnnotationHighlightedText;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Document.HighlightedAnnotation
{
    /// <summary>
    /// Document annotation highlighted text preview provider test class
    /// </summary>
    [TestClass]
    public class DocumentAnnotationHighlightedTextPreviewProviderTest : TestBase
    {
        #region Member veriables

        /// <summary>
        /// The target
        /// </summary>
        private DocumentAnnotationHighlightedTextPreviewProvider _target;

        /// <summary>
        /// The mock document annotation highlighted text repository
        /// </summary>
        private Mock<IDocumentAnnotationHighlightedTextRepository> _mockDocumentAnnotationHighlightedTextRepository;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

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
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _target = new DocumentAnnotationHighlightedTextPreviewProvider(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object, _mockDocumentAnnotationHighlightedTextRepository.Object)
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
        /// Scenario: Test "GetPreview" method.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetPreviewTest()
        {
            //Arrange
            var addedDate = CultureHelper.GetShortDate(CultureCode.DutchNetherlands, DocumentAnnotationHighlightedText.AddedDate);
            _mockDocumentAnnotationHighlightedTextRepository.Setup(x => x.GetDocumentAnnotationHighlightedText(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(DocumentAnnotationHighlightedText);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);

            //Act
            var actual = _target.GetPreview(DocumentAnnotationHighlightedTextPreviewRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(addedDate, actual.AddedDate);
            Assert.AreEqual("Wolters Kluwer", actual.Publisher);
            Assert.AreEqual("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019", actual.Title);
            Assert.AreEqual("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019", actual.DisplayCode);
            Assert.AreEqual("9789013152944", actual.IsbnIssn);
            Assert.AreEqual(5, actual.Authors.Count());
        }

        /// <summary>
        /// Scenario: Test "GetPreview" method with zero source id found test.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetPreviewWithZeroSourceIdTest()
        {
            //Arrange
            var request = DocumentAnnotationHighlightedTextPreviewRequest;
            request.SourceId = 0;

            //Act
            var actual = _target.GetPreview(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetPreviewWithNullAnnotationIdTest()
        {
            //Arrange
            var request = DocumentAnnotationHighlightedTextPreviewRequest;
            request.AnnotationId = null;

            //Act
            var actual = _target.GetPreview(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetPreview" method with null or empty annotation id found test.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetPreviewWithNullRequestTest()
        {
            //Act
            var actual = _target.GetPreview(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method when no document found in solr.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetPreviewWhenNoDataFoundInSolrTest()
        {
            //Arrange 
            var addedDate = CultureHelper.GetShortDate(CultureCode.DutchNetherlands, DocumentAnnotationHighlightedText.AddedDate);
            _mockDocumentAnnotationHighlightedTextRepository.Setup(x => x.GetDocumentAnnotationHighlightedText(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(DocumentAnnotationHighlightedText);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);

            //Act
            var actual = _target.GetPreview(DocumentAnnotationHighlightedTextPreviewRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(addedDate, actual.AddedDate);
            Assert.IsNull(actual.Publisher);
            Assert.IsNull(actual.Title);
            Assert.IsNull(actual.DisplayCode);
            Assert.IsNull(actual.IsbnIssn);
        }

        #endregion

        #region Test Data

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
        /// Gets the solr result.
        /// </summary>
        /// <value>
        /// The solr result.
        /// </value>
        private static SolrResult SolrResult
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 2,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Source, new[] {"25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019"}),
                                new DocumentField(SearchIndex.SourceId, 11165),
                                new DocumentField(SearchIndex.DatePublication, new DateTime(2019, 02, 12, 00, 00, 00,DateTimeKind.Unspecified), typeof(DateTime?)),
                                new DocumentField(SearchIndex.Publisher, "Wolters Kluwer"),
                                new DocumentField(SearchIndex.SourceFc, "BOOK#1|550_Boeken|250_25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019"),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013152944"),
                                new DocumentField(SearchIndex.Authors, new[] {"Barkhuysen, T.", "Marseille, A.T.", "Peters, J.A.F.", "Schlössels, R.J.N.", "Ouden den, W."}),
                                new DocumentField(SearchIndex.TitleText, "25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019")
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the get document annotation highlighted texts.
        /// </summary>
        /// <value>
        /// The get document annotation highlighted texts.
        /// </value>
        private static DocumentAnnotationHighlightedText DocumentAnnotationHighlightedText => new DocumentAnnotationHighlightedText
        {
            Id = 1,
            UserId = 114978,
            SourceId = 11165,
            PageNumber = 37,
            HighlightedText = "Benthams ideale koepelgevangenis waarin een bewaker vanuit het centrum alziend toezicht houdt op de gevangenen",
            AnnotationId = "ff648eaf-010e-5910 - 7610 - 6fa144704fb8",
            AddedDate = new DateTime(2023, 08, 31, 0, 0, 0, DateTimeKind.Unspecified)
        };

        #endregion
    }
}
