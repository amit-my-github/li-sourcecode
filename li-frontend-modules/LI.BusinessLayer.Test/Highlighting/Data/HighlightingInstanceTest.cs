using LI.BusinessLayer.Highlighting.Data;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Test.Highlighting.Data
{
    /// <summary>
    /// Highlighting instance test class
    /// </summary>
    [TestClass]
    public class HighlightingInstanceTest : TestBase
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
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario : Test PublisherSsoLinkMatchReplaceHandler method
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void PublisherSsoLinkMatchReplaceHandlerTest()
        {
            //Arrange
            var resultHtmlText = System.Text.Encoding.UTF8.GetString( HtmlProcessorTest.ReadDocument("LI.BusinessLayer.Test.TestResources.ReplaceUrlPublisherSSORelative.html"));
            const string documentOpenUrl = "https://localhost/LIWeb/documents";
            const string currentCompleteUrl = "http://cgb.nl";
            var highlightingData = new HighlightingData()
            {
                SourceDocumentUrl = currentCompleteUrl,
                IsPublisherSso = true
            };
            var highlightingInstance = new HighlightingInstance
            {
                HighlightingData = highlightingData,
                DocumentOpenUrl = documentOpenUrl
            };
            var expected = System.Text.Encoding.UTF8.GetString(HtmlProcessorTest.ReadDocument("LI.BusinessLayer.Test.TestResources.ReplaceUrlPublisherSSOLinkMatchReplace.html"));

            //Act
            var replaceDelegateAnchor = new MatchEvaluator(highlightingInstance.PublisherSsoLinkMatchReplaceHandler);
            var rx = new Regex("(?<prefix><a.*?href=[\"'])(?<url>.*?)(?<suffix>[\"'].*?>(?<name>.*?)</a>)", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Singleline, TimeSpan.FromSeconds(60));
            var actual = rx.Replace(resultHtmlText, replaceDelegateAnchor);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario : Test PublisherSsoLinkMatchReplaceHandler method with null Match
        /// Expectation: Result should be empty string. 
        /// </summary>
        [TestMethod]
        public void PublisherSsoLinkMatchReplaceHandlerWithNullTest()
        {
            //Arrange
            var highlightingInstance = new HighlightingInstance();
            var expected = string.Empty;

            //Act
            var actual = highlightingInstance.PublisherSsoLinkMatchReplaceHandler(null);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario : Test HighlightingMatchReplaceHandler method with null Match
        /// Expectation: Result should be empty string. 
        /// </summary>
        [TestMethod]
        public void HighlightingMatchReplaceHandlerWithNullTest()
        {
            //Arrange
            var highlightingInstance = new HighlightingInstance();
            var expected = string.Empty;

            //Act
            var actual = highlightingInstance.HighlightingMatchReplaceHandler(null);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario : Test HighlightingMatchReplaceHandler method
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void HighlightingMatchReplaceHandlerTest()
        {
            //Arrange
            const string html = "<p>This is test</p> &#147;Test&#148; final";
            var highlightingInstance = new HighlightingInstance();
            const string expected = "<p>This is test</p> &#147;Test&#148; final";

            //Act
            var handler = new MatchEvaluator(highlightingInstance.HighlightingMatchReplaceHandler);
            var rx = new Regex(HtmlRegex.HtmlBlock, RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.Compiled, TimeSpan.FromSeconds(60));
            var actual = rx.Replace(html, handler);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario : Test HighlightingMatchReplaceHandler method with special Space Char
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void HighlightingMatchReplaceHandlerWithSpecialSpaceCharTest()
        {
            //Arrange
            const string html = "<p>art.&#160;6:11</p>";
            var highlightingInstance = new HighlightingInstance();
            const string expected = "<p>art. 6:11</p>";

            //Act
            var handler = new MatchEvaluator(highlightingInstance.HighlightingMatchReplaceHandler);
            var rx = new Regex(HtmlRegex.HtmlBlock, RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.Compiled, TimeSpan.FromSeconds(60));
            var actual = rx.Replace(html, handler);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario : Test HighlightingMatchReplaceHandler method with comment
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void HighlightingMatchReplaceHandlerWithCommentTest()
        {
            //Arrange
            const string html = "<!--<meta name=\"OVERHEID.authority\" title=\"RIJKSOVERHEID.Organisatie\" content=\"Ministerie van Justitie en Veiligheid\"/>-->";
            var highlightingInstance = new HighlightingInstance();
            const string expected = "<!--<meta name=\"OVERHEID.authority\" title=\"RIJKSOVERHEID.Organisatie\" content=\"Ministerie van Justitie en Veiligheid\"/>-->";

            //Act
            var handler = new MatchEvaluator(highlightingInstance.HighlightingMatchReplaceHandler);
            var rx = new Regex(HtmlRegex.HtmlBlock, RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.Compiled, TimeSpan.FromSeconds(60));
            var actual = rx.Replace(html, handler);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
