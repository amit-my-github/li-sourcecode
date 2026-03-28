using LI.Core.Common.Constants.FileUpload;
using LI.Core.Extensions;
using LI.Core.FileUpload;
using LI.Core.FileUpload.Data;
using LI.Core.IO;
using LI.Core.IO.Data;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LI.Core.Test.FileUpload
{
    /// <summary>
    /// File uploader test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class FileUploaderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IFileUploader _target;

        /// <summary>
        /// The mock web dav request handler
        /// </summary>
        private Mock<IWebDavRequestHandler> _mockWebDavRequestHandler;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initialize the test.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockWebDavRequestHandler = new Mock<IWebDavRequestHandler>();
            _target = new FileUploader(_mockWebDavRequestHandler.Object);
        }

        /// <summary>
        /// Clean up the test.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method to test upload method.
        /// Expectation: Result should be match with expectations.
        /// </summary>
        [TestMethod]
        public void UploadTest()
        {
            //Arrange
            var webDavUploadFileResponse = Task<bool>.Factory.StartNew(() => true);
            _mockWebDavRequestHandler.Setup(x => x.UploadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<WebDavRequestData>(), It.IsAny<string>())).Returns(webDavUploadFileResponse);
            _mockWebDavRequestHandler.Setup(x => x.CreateDirectory(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Returns(webDavUploadFileResponse);

            //Act
            var actual = _target.Upload(Request);

            //Assert
            Assert.AreEqual("https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD/1/Catalog/3a079094-2de6-4f61-a6d5-ba6ba378e78d.pdf", actual);
            _mockWebDavRequestHandler.Verify(x => x.CreateDirectory(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()), Times.Exactly(2));
            _mockWebDavRequestHandler.Verify(x => x.UploadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<WebDavRequestData>(), It.IsAny<string>()), Times.Once);
        }

        #endregion

        #region Test Data  

        /// <summary>
        /// Gets the request.
        /// </summary>
        /// <value>
        /// The request.
        /// </value>
        private static FileUploadRequest Request
        {
            get
            {
                var request = new FileUploadRequest
                {
                    BasePath = "https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD/",
                    Data = Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw=="),
                    FileName = "3a079094-2de6-4f61-a6d5-ba6ba378e78d.pdf"
                };
                request.Directories.AddRange(new List<string> { "1", FileUploadBaseDirectory.Catalog });
                return request;
            }
        }

        #endregion
    }
}
