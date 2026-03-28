using LI.BusinessLayer.Document;
using LI.BusinessLayer.Library;
using LI.BusinessLayer.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.IO;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Library;
using LI.Model.BusinessModel.Source;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Source
{
    /// <summary>
    /// Thumbnail Provider Test Class
    /// </summary>
    [TestClass]
    public class ThumbnailProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IThumbnailProvider _target;

        /// <summary>
        /// The mock i local content provider
        /// </summary>
        private Mock<ILocalContentProvider> _mockLocalContentProvider;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock file wrapper
        /// </summary>
        private Mock<IFileWrapper> _mockFileWrapper;

        /// <summary>
        /// The mock library catalog provider
        /// </summary>
        private Mock<ILibraryCatalogProvider> _mockLibraryCatalogProvider;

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
            _mockFileWrapper = new Mock<IFileWrapper>();
            _mockLocalContentProvider = new Mock<ILocalContentProvider>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockLibraryCatalogProvider = new Mock<ILibraryCatalogProvider>();
            _target = new ThumbnailProvider(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object, _mockLocalContentProvider.Object, _mockFileWrapper.Object, _mockLibraryCatalogProvider.Object)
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
        /// Scenario: This test method is verifying the retrieval of catalog thumbnail. 
        /// Expectation: Expected content should not be null.
        /// </summary>
        [TestMethod]
        public void GetLibraryCatalogThumbnailTest()
        {
            //Arrange
            _mockLibraryCatalogProvider.Setup(x => x.GetLibraryCatalogCoverDetail("9283590", 1)).Returns(LibraryCatalogDetails);
            _mockFileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _mockFileWrapper.Setup(x => x.ReadAllBytes(It.IsAny<string>())).Returns(new byte[] { 1, 2, 3 });
            var request = new SourceThumbnailRequest { CompanyId = 1, DocumentType = ResultDocumentType.Catalog, DocumentId = "9283590" };

            //Act
            var actual = _target.GetSourceThumbnail(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("xyz.jpeg", actual.FileName);
            Assert.AreEqual(ContentType.Png, actual.ContentType);
            Assert.IsNotNull(actual.Content);
        }

        /// <summary>
        /// Scenario: This test method is verifying the retrieval of catalog thumbnail without company identifier (To display thumbnail image of library catalog in alert email). 
        /// Expectation: Expected content should not be null.
        /// </summary>
        [TestMethod]
        public void GetLibraryCatalogThumbnailWithoutCompanyIdTest()
        {
            //Arrange
            _mockLibraryCatalogProvider.Setup(x => x.GetLibraryCatalogCoverDetail("9283590", null)).Returns(LibraryCatalogDetails);
            _mockFileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _mockFileWrapper.Setup(x => x.ReadAllBytes(It.IsAny<string>())).Returns(new byte[] { 1, 2, 3 });
            var request = new SourceThumbnailRequest { CompanyId = null, DocumentType = ResultDocumentType.Catalog, DocumentId = "9283590" };

            //Act
            var actual = _target.GetSourceThumbnail(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("xyz.jpeg", actual.FileName);
            Assert.AreEqual(ContentType.Png, actual.ContentType);
            Assert.IsNotNull(actual.Content);
        }

        /// <summary>
        /// Scenario: This test method is verifying the retrieval of publisher thumbnail. 
        /// Expectation: Expected content should not be null.
        /// </summary>
        [TestMethod]
        public void GetPublisherThumbnailTest()
        {
            //Arrange
            _mockLibraryCatalogProvider.Setup(x => x.GetLibraryCatalogCoverDetail("9283590", 1)).Returns(LibraryCatalogDetails);
            _mockFileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(false);
            _mockFileWrapper.Setup(x => x.ReadAllBytes(It.IsAny<string>())).Returns(new byte[] { 1, 2, 3 });
            var request = new SourceThumbnailRequest { CompanyId = 1, DocumentType = ResultDocumentType.Catalog, DocumentId = "9283590" };

            //Act
            var actual = _target.GetSourceThumbnail(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentType.Gif, actual.ContentType);
            Assert.IsNotNull(actual.Content);
        }

        /// <summary>
        /// Scenario: This test method is verifying the retrieval of source thumbnail. 
        /// Expectation: Expected content should not be null.
        /// </summary>
        [TestMethod]
        public void GetSourceThumbnailByDocumentIdTest()
        {
            //Arrange
            _mockLocalContentProvider.Setup(x => x.GetDocumentContentByDocumentId("9283590")).Returns(DocumentContent);
            var request = new SourceThumbnailRequest { CompanyId = 1, DocumentType = ResultDocumentType.Source, DocumentId = "9283590" };

            //Act
            var actual = _target.GetSourceThumbnail(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentType.Jpeg, actual.ContentType);
            Assert.IsNotNull(actual.Content);
        }

        /// <summary>
        /// Scenario: This test method is verifying the retrieval of publisher thumbnail. 
        /// Expectation: Expected content should not be null.
        /// </summary>
        [TestMethod]
        public void GetPublisherThumbnailByDocumentIdTest()
        {
            //Arrange
            _mockLocalContentProvider.Setup(x => x.GetDocumentContentByDocumentId(string.Empty)).Returns((DocumentContent)null);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(PublisherName);
            _mockFileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _mockFileWrapper.Setup(x => x.ReadAllBytes(It.IsAny<string>())).Returns(new byte[] { 1, 2, 3 });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(PublisherName);
            var request = new SourceThumbnailRequest { CompanyId = 1, DocumentType = ResultDocumentType.Source, DocumentId = "9283590" };

            //Act
            var actual = _target.GetSourceThumbnail(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentType.Png, actual.ContentType);
            Assert.IsNotNull(actual.Content);
        }

        /// <summary>
        /// Scenario: This test method is verifying the retrieval of source thumbnail based on isbn number. 
        /// Expectation: Expected content should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        [TestMethod]
        public void GetSourceThumbnailByIsbnTest()
        {
            //Arrange
            _mockLocalContentProvider.Setup(x => x.GetDocumentContentByIsbn("9789012397162")).Returns(DocumentContent);
            var request = new SourceThumbnailRequest { CompanyId = 1, DocumentType = ResultDocumentType.Source, Isbn = "9789012397162" };

            //Act
            var actual = _target.GetSourceThumbnail(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentType.Jpeg, actual.ContentType);
            Assert.IsNotNull(actual.Content);
        }


        /// <summary>
        /// Scenario: This test method is verifying the retrieval of publisher thumbnail based on isbn number. 
        /// Expectation: Expected content should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        [TestMethod]
        public void GetPublisherThumbnailByIsbnTest()
        {
            //Arrange
            _mockLocalContentProvider.Setup(x => x.GetDocumentContentByIsbn(string.Empty)).Returns((DocumentContent)null);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(PublisherName);
            _mockFileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _mockFileWrapper.Setup(x => x.ReadAllBytes(It.IsAny<string>())).Returns(new byte[] { 1, 2, 3 });
            var request = new SourceThumbnailRequest { CompanyId = 1, DocumentType = ResultDocumentType.Source, Isbn = "9789012397162" };

            //Act
            var actual = _target.GetSourceThumbnail(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentType.Png, actual.ContentType);
            Assert.IsNotNull(actual.Content);
        }

        /// <summary>
        /// Scenario: This test method is verifying the retrieval of publisher thumbnail when exception is thrown. 
        /// Expectation: Expected content should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void GetSourceThumbnailExceptionHandlingTest()
        {
            //Arrange
            _mockLocalContentProvider.Setup(x => x.GetDocumentContentByDocumentId(It.IsAny<string>())).Throws(new Exception());
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(PublisherName);
            _mockFileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _mockFileWrapper.Setup(x => x.ReadAllBytes(It.IsAny<string>())).Returns(new byte[] { 1, 2, 3 });
            var request = new SourceThumbnailRequest { CompanyId = 1, DocumentType = ResultDocumentType.Source, DocumentId = "9283590" };

            //Act
            var actual = _target.GetSourceThumbnail(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentType.Png, actual.ContentType);
            Assert.IsNotNull(actual.Content);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        private static SolrResult PublisherName => new SolrResult
        {
            NumberFound = 1,
            Documents = new List<SolrDocument>
            {

                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Publisher, "SDU")
                    }
                }
            }
        };

        /// <summary>
        /// Gets the library catalog details.
        /// </summary>
        /// <value>
        /// The library catalog details.
        /// </value>
        private static LibraryCatalogDetail LibraryCatalogDetails =>
            new LibraryCatalogDetail
            {
                Publisher = "Kluwer",
                CoverImageFile = "xyz.jpeg"
            };

        /// <summary>
        /// Gets the content of the document.
        /// </summary>
        /// <value>
        /// The content of the document.
        /// </value>
        private static DocumentContent DocumentContent =>
            new DocumentContent
            {
                Content = new byte[] { 1, 2, 3 },
                ContentType = ContentType.Jpeg
            };


        #endregion
    }
}
