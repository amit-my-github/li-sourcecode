using LI.BusinessLayer.Document;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Local content provider test class
    /// </summary>
    [TestClass]
    public class LocalContentProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILocalContentProvider _target;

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
        /// the test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _target = new LocalContentProvider(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// the test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: test the get document content.
        /// Expectation: returns null.
        /// </summary>
        [TestMethod]
        public void GetContentForNullDocumentIdTest()
        {
            //Act
            var actual = _target.GetContent(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: test the get document content.
        /// Expectation: returns null.
        /// </summary>
        [TestMethod]
        public void GetThumbnailImageForNullDocumentIdTest()
        {
            //Act
            var actual = _target.GetThumbnailImage(null, null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: test the get document content.
        /// Expectation: returns null.
        /// </summary>
        [TestMethod]
        public void GetThumbnailImageForNullSolrResultTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);

            //Act
            var actual = _target.GetThumbnailImage("1", null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: This test method is verifying the retrieval of image from BE service when passing isbn.
        /// Expectation: Expected result should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void GetThumbnailImageFromIsbnTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);

            //Act
            var actual = _target.GetThumbnailImage(null, "9789012390866");

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentVisibility" private method.
        /// Expectation: Result should not null and actual should match expectation.
        /// </summary>
        [TestMethod]
        public void GetDocumentVisibilityTest()
        {
            //Arrange
            string expected = DocumentVisibility.Image;
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ImageDocuments);

            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("GetDocumentVisibility", new object[] { "1" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetContentType" private method.
        /// Expectation: Result should not null and actual should match expectation.
        /// </summary>
        [TestMethod]
        public void GetContentTypeTest()
        {
            //Arrange
            const string expected = "application/pdf";

            //Act
            var po = new PrivateType(typeof(LocalContentProvider));
            var actual = po.InvokeStatic("GetContentType", new object[] { "application/pdf;utf-8" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual, "Content type is not equal");
        }

        /// <summary>
        /// Scenario: Test "GetContentType" private method.
        /// Expectation: Result should not null and actual should match expectation.
        /// </summary>
        [TestMethod]
        public void GetContentTypeForEmptyTest()
        {
            //Arrange
            string expected = string.Empty;

            //Act
            var po = new PrivateType(typeof(LocalContentProvider));
            var actual = po.InvokeStatic("GetContentType", new object[] { string.Empty }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual, "Content type is not equal");
        }

        /// <summary>
        /// Scenario: Test "GetQueryString" private method.
        /// Expectation: Result should not null and actual should match expectation.
        /// </summary>
        [TestMethod]
        public void GetQueryStringTest()
        {
            //Arrange
            const string expected = "?documentId=5476305&fragment=true&highlighting=true";

            //Act
            var po = new PrivateType(typeof(LocalContentProvider));
            var actual = po.InvokeStatic("GetQueryString", new object[] { "5476305", string.Empty, true, true }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetQueryString" private method.
        /// Expectation: Result should not null and actual should match expectation.
        /// </summary>
        [TestMethod]
        public void GetQueryStringWithUrlTest()
        {
            //Arrange
            const string expected = "?url=https%3a%2f%2fwetten.overheid.nl&fragment=true";

            //Act
            var po = new PrivateType(typeof(LocalContentProvider));
            var actual = po.InvokeStatic("GetQueryString", new object[] { string.Empty, "https://wetten.overheid.nl", true, false }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetQueryString" private method.
        /// Expectation: Result should not null and actual should match expectation.
        /// </summary>
        [TestMethod]
        public void GetQueryStringWithProtectedContentUrlTest()
        {
            //Arrange
            const string expected = "?publisher=SDU&extId=j-JV-2017-2";

            //Act
            var po = new PrivateType(typeof(LocalContentProvider));
            var actual = po.InvokeStatic("GetQueryString", new object[] { string.Empty, "http://www.legalintelligence.com/documents/local?publisher=SDU&extId=j-JV-2017-2", false, false }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the image documents.
        /// </summary>
        /// <value>
        /// The image documents.
        /// </value>
        private static SolrResult ImageDocuments => new SolrResult
        {
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Image})
                    }
                }
            }
        };

        #endregion
    }
}
