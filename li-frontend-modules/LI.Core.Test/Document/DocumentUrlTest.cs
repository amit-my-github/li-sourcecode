using LI.Core.Document;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Document
{
    /// <summary>
    /// Document URL test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class DocumentUrlTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private DocumentUrl _target;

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
            _target = new DocumentUrl();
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
        /// Scenario: Test "GetDocumentUrl" method
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetDocumentUrlFromPhpTest()
        {
            //Arrange
            _target.Url = "http://www.ndfr.nl";
            _target.OpenFrom = "naslag";
            _target.Publisher = "BJU";
            _target.Source = "BJU";
            _target.IsFromPhp = true;
            const string expected = "?srcfrm=naslag&publisher=BJU&source=BJU&isfromphp=1&url=http%3a%2f%2fwww.ndfr.nl";

            //Act
            var actual = _target.GetDocumentUrl();

            //Assert
            Assert.AreEqual(expected, actual, "Document URL is not equal.");
        }

        /// <summary>
        /// Scenario: Test "GetDocumentUrl" method
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetDocumentUrlWithAuthenticationTest()
        {
            //Arrange
            _target.Url = "http://www.ndfr.nl";
            _target.SearchText = "Legal";
            _target.SiteCode = "LI";
            _target.Authentication = "1";
            const string expected = "?url=http%3a%2f%2fwww.ndfr.nl&stext=Legal&scode=LI&auth=1";

            //Act
            var actual = _target.GetDocumentUrl();

            //Assert
            Assert.AreEqual(expected, actual, "Document URL is not equal.");
        }

        /// <summary>
        /// Scenario: Test "GetDocumentUrl" method without any document URL data
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetDocumentUrlEmptyStringTest()
        {
            //Act
            var actual = _target.GetDocumentUrl();

            //Assert
            Assert.AreEqual(string.Empty, actual, "Document URL is not equal.");
        }

        #endregion
    }
}
