using LI.Core.Common.Constants;
using LI.Core.Document;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Document
{
    /// <summary>
    /// Content type helper test class.
    /// </summary>
    [TestClass]
    public class ContentTypeHelperTest : TestBase
    {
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
        /// Scenario: Test "GetExtension" method with null value.
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetExtensionForNullTest()
        {
            //Act
            var actual = ContentTypeHelper.GetExtension(null);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test "GetExtension" method with pdf content type
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetExtensionForPdfContentTypeTest()
        {
            //Arrange
            const string expected = ".pdf";

            //Act
            var actual = ContentTypeHelper.GetExtension("application/pdf");

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetExtension" method with html content type
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetExtensionForHtmlContentTypeTest()
        {
            //Arrange
            const string expected = ".html";

            //Act
            var actual = ContentTypeHelper.GetExtension("text/html");

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetExtension" method with xml content type
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetExtensionForXmlContentTypeTest()
        {
            //Arrange
            const string expected = ".xml";

            //Act
            var actual = ContentTypeHelper.GetExtension("text/xml");

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetExtension" method with text content type
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetExtensionForTextContentTypeTest()
        {
            //Arrange
            const string expected = ".txt";

            //Act
            var actual = ContentTypeHelper.GetExtension("text/plain");

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetExtension" method with csv content type
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetExtensionForCsvContentTypeTest()
        {
            //Arrange
            const string expected = ".csv";

            //Act
            var actual = ContentTypeHelper.GetExtension("text/csv");

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetExtension" method with excel content type
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetExtensionForExcelContentTypeTest()
        {
            //Arrange
            const string expected = ".xls";

            //Act
            var actual = ContentTypeHelper.GetExtension("application/vnd.ms-excel");

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetExtension" method with xlsx content type
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetExtensionForExcelExtendedContentTypeTest()
        {
            //Arrange
            const string expected = ".xlsx";

            //Act
            var actual = ContentTypeHelper.GetExtension(ContentType.Excel);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetExtension" method with doc content type
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetExtensionForDocContentTypeTest()
        {
            //Arrange
            const string expected = ".doc";

            //Act
            var actual = ContentTypeHelper.GetExtension("application/msword");

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetExtension" method with docx content type
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetExtensionForDocumentExtendedContentTypeTest()
        {
            //Arrange
            const string expected = ".docx";

            //Act
            var actual = ContentTypeHelper.GetExtension("application/vnd.openxmlformats-officedocument.wordprocessingml.document");

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetExtension" method with ppt content type
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetExtensionForPowerPointContentTypeTest()
        {
            //Arrange
            const string expected = ".ppt";

            //Act
            var actual = ContentTypeHelper.GetExtension("application/vnd.ms-powerpoint");

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetExtension" method with pptx content type
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetExtensionForPowerPointExtendedContentTypeTest()
        {
            //Arrange
            const string expected = ".pptx";

            //Act
            var actual = ContentTypeHelper.GetExtension("application/vnd.openxmlformats-officedocument.presentationml.presentation");

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetExtension" method with rtf content type
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetExtensionForRtfContentTypeTest()
        {
            //Arrange
            const string expected = ".rtf";

            //Act
            var actual = ContentTypeHelper.GetExtension("application/rtf");

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
