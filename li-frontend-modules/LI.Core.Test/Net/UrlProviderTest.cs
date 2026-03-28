using LI.Core.Net;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LI.Core.Test.Net
{
    /// <summary>
    /// Test class for Url provider
    /// </summary>
    [TestClass]
    public class UrlProviderTest : TestBase
    {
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
        /// Scenario: Test RemoveUrlBookmark without bookmark.
        /// Expectation: Result should not be null and returns url only and null bookmark.
        /// </summary>
        [TestMethod]
        public void RemoveBookmarkUrlWithoutBookmarkTest()
        {
            // Arrange
            const string urlValue = "http://www.Legalintelligence.com";
            const string expectedUrl = "http://www.Legalintelligence.com";

            // Act
            var actual = UrlProvider.RemoveUrlBookmark(urlValue);

            // Assert
            Assert.AreEqual(expectedUrl, actual.Url);
            Assert.IsNull(actual.Bookmark);
        }

        /// <summary>
        /// Scenario: Test RemoveUrlBookmark for encoded query string.
        /// Expectation: Result should not be null and returns bookmark and url for not null url with bookmark parameter.
        /// </summary>
        [TestMethod]
        public void RemoveBookmarkUrlWithEncodedQueryStringTest()
        {
            // Arrange
            const string url = "http://www.legalintelligence.com/Authors.aspx?q=User%231#ID=10";
            const string expectedBookmark = "#ID=10";
            const string expectedUrl = "http://www.legalintelligence.com/Authors.aspx?q=User%231";

            // Act
            var actual = UrlProvider.RemoveUrlBookmark(url);

            // Assert
            Assert.AreEqual(expectedBookmark, actual.Bookmark);
            Assert.AreEqual(expectedUrl, actual.Url);
        }

        /// <summary>
        /// Scenario: Test RemoveUrlBookmark for double bookmark.
        /// Expectation: Result should not be null and returns bookmark and url for not null url with double bookmark parameter.
        /// </summary>
        [TestMethod]
        public void RemoveBookmarkUrlDoubleBookmarkTest()
        {
            // Arrange
            const string url = "http://view.scws3.sdu.nl/cmt/SRV-N10008-#13#o-artikeltekst";
            const string expectedBookmark = "#13#o-artikeltekst";
            const string expectedUrl = "http://view.scws3.sdu.nl/cmt/SRV-N10008-";

            // Act
            var actual = UrlProvider.RemoveUrlBookmark(url);

            // Assert
            Assert.AreEqual(expectedBookmark, actual.Bookmark);
            Assert.AreEqual(expectedUrl, actual.Url);
        }

        /// <summary>
        /// Scenario: Test RemoveUrlBookmark for null value.
        /// Expectation: Result should be null and returns null bookmark and url.
        /// </summary>
        [TestMethod]
        public void RemoveBookmarkUrlNullDataTest()
        {
            // Act
            var actual = UrlProvider.RemoveUrlBookmark(null);

            // Assert
            Assert.IsNull(actual.Url);
            Assert.IsNull(actual.Bookmark);
        }

        /// <summary>
        /// Scenario: Test RemoveUrlBookmark.
        /// Expectation: Result should not be null and returns bookmark and url for not null value.
        /// </summary>
        [TestMethod]
        public void RemoveUrlBookmarkTest()
        {
            // Arrange
            const string url = "http://view.scws3.sdu.nl/cmt/SRV-N10008-13#o-artikeltekst";
            const string expectedBookmark = "#o-artikeltekst";
            const string expectedUrl = "http://view.scws3.sdu.nl/cmt/SRV-N10008-13";

            // Act
            var actual = UrlProvider.RemoveUrlBookmark(url);

            // Assert
            Assert.AreEqual(expectedBookmark, actual.Bookmark);
            Assert.AreEqual(expectedUrl, actual.Url);
        }

        #endregion
    }
}
