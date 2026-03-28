using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Source;
using LI.Web.Controllers.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Common
{
    /// <summary>
    /// Thumbnail controller test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ThumbnailControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ThumbnailController _target;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new ThumbnailController
            {
                LocalContentProviderService = MockLocalContentProviderServiceProxy,
                FileWrapper = MockFileWrapper,
                ThumbnailProviderServiceProxy = MockThumbnailProviderServiceProxy
            };
            InitializeController(_target);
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
        /// Scenario: Test method to get document thumbnail content.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            string isbn = string.Empty;
            var documentId = "11372637";
            MockLocalContentProviderServiceProxy.Expect(x => x.GetThumbnailImage(documentId, isbn)).IgnoreArguments().Return(DocumentContent);

            //Act
            var actual = _target.Index(documentId, isbn, false, string.Empty) as FileContentResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("image/png", actual.ContentType);
        }

        /// <summary>
        /// Scenario: Test method to get document thumbnail content with null content.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void IndexWithNullContentTest()
        {
            //Arrange
            string isbn = string.Empty;
            var documentId = "11372637";
            MockLocalContentProviderServiceProxy.Expect(x => x.GetThumbnailImage(documentId, isbn)).IgnoreArguments().Return(null);
            MockFileWrapper.Expect(x => x.ReadAllBytes(string.Empty)).Return(new byte[] { }).IgnoreArguments();

            //Act
            var actual = _target.Index(documentId, isbn, false, string.Empty) as FileContentResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("image/gif", actual.ContentType);
        }

        /// <summary>
        /// Scenario: Test method to get document thumbnail content when document id is null.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void IndexWithNullDocumentIdTest()
        {
            //Arrange
            MockFileWrapper.Expect(x => x.ReadAllBytes(string.Empty)).Return(new byte[] { }).IgnoreArguments();

            //Act
            var actual = _target.Index(null, null, false, string.Empty) as FileContentResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("image/gif", actual.ContentType);
        }

        /// <summary>
        /// Scenario: Test method to get document thumbnail content when 404 not found.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void IndexWithExceptionTest()
        {
            //Arrange
            string isbn = string.Empty;
            var documentId = "11372637";
            var exception = new WebException("This is error", new WebException("404", WebExceptionStatus.ProtocolError));

            MockLocalContentProviderServiceProxy.Expect(x => x.GetThumbnailImage(documentId, isbn)).Throw(exception);
            MockFileWrapper.Expect(x => x.ReadAllBytes(string.Empty)).Return(new byte[] { }).IgnoreArguments();

            //Act
            var actual = _target.Index(documentId, isbn, false, string.Empty) as FileContentResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("image/gif", actual.ContentType);
        }

        /// <summary>
        /// Scenario: Test method to get document thumbnail content.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void IndexBase64Test()
        {
            //Arrange
            string isbn = string.Empty;
            var documentId = "11372637";
            MockLocalContentProviderServiceProxy.Expect(x => x.GetThumbnailImage(documentId, isbn)).IgnoreArguments().Return(DocumentContent);

            //Act
            var actual = _target.Index(documentId, isbn, true, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: This test method is verifying the zoom in feature when user click thumbnail image.
        /// Expectation: Expected isbn should be same as passed to action method.
        /// </summary>
        [TestMethod]
        public void LoadBookCoverImageTest()
        {
            //Arrange
            string isbn = "9789089747419";

            //Act
            var actual = _target.LoadBookCoverImage(string.Empty, isbn, string.Empty) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Model);
            var model = (Model.SourceThumbnailRequest)actual.Model;
            Assert.AreEqual(isbn, model.Isbn, "Isbn should be same");
        }

        /// <summary>
        /// Scenario: This test method is verifying the retrieval of thumbnail of catalog document.
        /// Expectation: Expected the document content is not null.
        /// </summary>
        [TestMethod]
        public void CatalogThumbnailTest()
        {
            //Arrange
            var request = new SourceThumbnailRequest();
            var documentId = "11372637";
            MockThumbnailProviderServiceProxy.Expect(x => x.GetSourceThumbnail(request)).IgnoreArguments().Return(CatalogThumbnail);
            MockFileWrapper.Expect(x => x.Exists(string.Empty)).IgnoreArguments().Return(true);
            MockFileWrapper.Expect(x => x.ReadAllBytes(string.Empty)).IgnoreArguments().Return(DefaultBytes);

            //Act
            var actual = _target.Index(documentId, string.Empty, null, ResultDocumentType.Catalog);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: This test method is verifying the retrieval of thumbnail of source document.
        /// Expectation: Expected the document content is not null.
        /// </summary>
        [TestMethod]
        public void SourceThumbnailTest()
        {
            //Arrange
            var request = new SourceThumbnailRequest();
            const string isbn = "9789070094263";
            MockThumbnailProviderServiceProxy.Expect(x => x.GetSourceThumbnail(request)).IgnoreArguments().Return(SourceThumbnail);
            MockFileWrapper.Expect(x => x.Exists(string.Empty)).IgnoreArguments().Return(true);

            //Act
            var actual = _target.Index(string.Empty, isbn, null, ResultDocumentType.Source);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: This test method is verifying the retrieval of default thumbnail.
        /// Expectation: Expected action .
        /// </summary>
        [TestMethod]
        public void NoImageThumbnailTest()
        {
            //Arrange
            var request = new SourceThumbnailRequest();
            var bytes = new byte[] { 1, 2, 3 };
            const string isbn = "9789070094263";
            MockThumbnailProviderServiceProxy.Expect(x => x.GetSourceThumbnail(request)).IgnoreArguments().Return(null);
            MockFileWrapper.Expect(x => x.ReadAllBytes(string.Empty)).IgnoreArguments().Return(bytes);


            //Act
            var actual = _target.Index(string.Empty, isbn, null, ResultDocumentType.Source) as FileContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(Infrastructure.Results.ContentResult.GetContentType("GIF"), actual.ContentType);
            Assert.AreEqual(bytes, actual.FileContents);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the content of the document.
        /// </summary>
        /// <value>
        /// The content of the document.
        /// </value>
        private static DocumentContent DocumentContent => new DocumentContent
        {
            ContentType = ContentType.Png,
            Content = new byte[] { 100, 32, 31, 24 }
        };

        /// <summary>
        /// Gets the catalog thumbnail.
        /// </summary>
        /// <value>
        /// The catalog thumbnail.
        /// </value>
        private static DocumentContent CatalogThumbnail => new DocumentContent
        {
            ContentType = ContentType.Jpeg,
            Content = new byte[] { 100, 32, 31, 24 },
            FileName = "xyz.jpeg"
        };

        /// <summary>
        /// Gets the source thumbnail.
        /// </summary>
        /// <value>
        /// The source thumbnail.
        /// </value>
        private static DocumentContent SourceThumbnail => new DocumentContent
        {
            ContentType = ContentType.Png,
            Content = new byte[] { 100, 32, 31, 24 },
            FileName = "xyz.png"
        };

        /// <summary>
        /// Gets the default bytes.
        /// </summary>
        /// <value>
        /// The default bytes.
        /// </value>
        private static byte[] DefaultBytes => new byte[] { 100, 32, 31, 24 };

        #endregion
    }
}
