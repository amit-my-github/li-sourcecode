using System;
using System.IO;
using System.Reflection;
using LI.BusinessLayer.Highlighting;
using LI.BusinessLayer.Highlighting.Data;
using LI.BusinessLayer.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LI.BusinessLayer.Test.Highlighting
{
    /// <summary>
    /// HTML processor test class
    /// </summary>
    [TestClass]
    public class HtmlProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The document open URL
        /// </summary>
        private const string DocumentOpenUrl = "https://localhost/LIWeb/documents";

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
        /// Scenario : Test ReplaceRelativeToAbsoluteUrl method
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ReplaceRelativeToAbsoluteUrlTest()
        {
            //Arrange
            var htmlText = System.Text.Encoding.UTF8.GetString(ReadDocument("LI.BusinessLayer.Test.TestResources.ReplaceUrlRijksoverheidRelative.html"));
            var currentCompleteUrl = "https://www.rijksoverheid.nl/documenten/kamerstukken/2021/08/31/bijlage-1-beantwoording-kamervragen-beleidsbesluit-toepassing-van-de-eigenwoningregeling-bij-partners";
            var highlightingData = new HighlightingData()
            {
                SourceDocumentUrl = currentCompleteUrl
            };
            var expected = System.Text.Encoding.UTF8.GetString(ReadDocument("LI.BusinessLayer.Test.TestResources.ReplaceUrlRijksoverheidAbsolute.html"));

            //Act
            var actual = HtmlProcessor.ReplaceRelativeToAbsoluteUrl(htmlText, currentCompleteUrl, highlightingData, DocumentOpenUrl);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario : Test ReplaceRelativeToAbsoluteUrl method with null htmlText
        /// Expectation: Result should be null. 
        /// </summary>
        [TestMethod]
        public void ReplaceRelativeToAbsoluteUrlWithNullTextTest()
        {
            //Arrange
            var currentCompleteUrl = "https://www.rijksoverheid.nl/documenten/kamerstukken/2021/08/31/bijlage-1-beantwoording-kamervragen-beleidsbesluit-toepassing-van-de-eigenwoningregeling-bij-partners/";
            var highlightingData = new HighlightingData()
            {
                SourceDocumentUrl = currentCompleteUrl
            };

            //Act
            var actual = HtmlProcessor.ReplaceRelativeToAbsoluteUrl(null, currentCompleteUrl, highlightingData, DocumentOpenUrl);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario : Test ReplaceRelativeToAbsoluteUrl method with htmlText as empty string
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ReplaceRelativeToAbsoluteUrlPublisherSsoTest()
        {
            //Arrange
            var htmlText = System.Text.Encoding.UTF8.GetString(ReadDocument("LI.BusinessLayer.Test.TestResources.ReplaceUrlPublisherSSORelative.html"));
            var currentCompleteUrl = "http://cgb.nl";
            var highlightingData = new HighlightingData()
            {
                SourceDocumentUrl = currentCompleteUrl,
                IsPublisherSso = true
            };
            var expected = System.Text.Encoding.UTF8.GetString(ReadDocument("LI.BusinessLayer.Test.TestResources.ReplaceUrlPublisherSSOAbsolute.html"));

            //Act
            var actual = HtmlProcessor.ReplaceRelativeToAbsoluteUrl(htmlText, currentCompleteUrl, highlightingData, DocumentOpenUrl);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario : Test ReplaceRelativeToAbsoluteUrl method for 'https://eur-lex.europa.eu' host
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ReplaceRelativeToAbsoluteUrlWithEuropaBaseHostTest()
        {
            //Arrange
            var htmlText = System.Text.Encoding.UTF8.GetString(ReadDocument("LI.BusinessLayer.Test.TestResources.ReplaceUrlEuropaBaseRelative.html"));
            var currentCompleteUrl = "https://eur-lex.europa.eu";
            var highlightingData = new HighlightingData()
            {
                SourceDocumentUrl = currentCompleteUrl
            };
            var expected = System.Text.Encoding.UTF8.GetString(ReadDocument("LI.BusinessLayer.Test.TestResources.ReplaceUrlEuropaBaseAbsolute.html"));

            //Act
            var actual = HtmlProcessor.ReplaceRelativeToAbsoluteUrl(htmlText, currentCompleteUrl, highlightingData, DocumentOpenUrl);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario : Test ReplaceRelativeToAbsoluteUrl method for 'https://eur-lex.europa.eu' host
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ReplaceRelativeToAbsoluteUrlWithEuropaHostTest()
        {
            //Arrange
            var htmlText = System.Text.Encoding.UTF8.GetString(ReadDocument("LI.BusinessLayer.Test.TestResources.ReplaceUrlEuropaRelative.html"));
            var currentCompleteUrl = "https://eur-lex.europa.eu";
            var highlightingData = new HighlightingData()
            {
                SourceDocumentUrl = currentCompleteUrl
            };
            var expected = System.Text.Encoding.UTF8.GetString(ReadDocument("LI.BusinessLayer.Test.TestResources.ReplaceUrlEuropaAbsolute.html"));

            //Act
            var actual = HtmlProcessor.ReplaceRelativeToAbsoluteUrl(htmlText, currentCompleteUrl, highlightingData, DocumentOpenUrl);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario : Test ReplaceRelativeToAbsoluteUrl method for 'http://www.afm.nl/' host
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Afm")]
        [TestMethod]
        public void ReplaceRelativeToAbsoluteUrlWithAfmHostTest()
        {
            //Arrange
            var htmlText = System.Text.Encoding.UTF8.GetString(ReadDocument("LI.BusinessLayer.Test.TestResources.ReplaceUrlAfmRelative.html"));
            var currentCompleteUrl = "http://www.afm.nl/";
            var highlightingData = new HighlightingData()
            {
                SourceDocumentUrl = currentCompleteUrl
            };
            var expected = System.Text.Encoding.UTF8.GetString(ReadDocument("LI.BusinessLayer.Test.TestResources.ReplaceUrlAfmAbsolute.html"));

            //Act
            var actual = HtmlProcessor.ReplaceRelativeToAbsoluteUrl(htmlText, currentCompleteUrl, highlightingData, DocumentOpenUrl);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario : Test ReplaceRelativeToAbsoluteUrl method for 'http://cgb.nl' host
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Cgb")]
        [TestMethod]
        public void ReplaceRelativeToAbsoluteUrlWithCgbHostTest()
        {
            //Arrange
            var htmlText = System.Text.Encoding.UTF8.GetString(ReadDocument("LI.BusinessLayer.Test.TestResources.ReplaceUrlCgbRelative.html"));
            var currentCompleteUrl = "http://cgb.nl";
            var highlightingData = new HighlightingData()
            {
                SourceDocumentUrl = currentCompleteUrl
            };
            var expected = System.Text.Encoding.UTF8.GetString(ReadDocument("LI.BusinessLayer.Test.TestResources.ReplaceUrlCgbAbsolute.html"));

            //Act
            var actual = HtmlProcessor.ReplaceRelativeToAbsoluteUrl(htmlText, currentCompleteUrl, highlightingData, DocumentOpenUrl);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario : Test ReplaceNewLinesWithSpace method
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ReplaceNewLinesWithSpaceTest()
        {
            //Arrange
            var inputText = System.Text.Encoding.UTF8.GetString(ReadDocument("LI.BusinessLayer.Test.TestResources.ReplaceNewLinesWithSpaceInput.html"));
            var expected = System.Text.Encoding.UTF8.GetString(ReadDocument("LI.BusinessLayer.Test.TestResources.ReplaceNewLinesWithSpaceOutput.html"));

            //Act
            var actual = HtmlProcessor.ReplaceNewLinesWithSpace(inputText);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario : Test RemoveHtml method
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void RemoveHtmlTest()
        {
            //Arrange
            var htmlText = System.Text.Encoding.UTF8.GetString(ReadDocument("LI.BusinessLayer.Test.TestResources.RemoveHtmlInput.html"));
            var expected = System.Text.Encoding.UTF8.GetString(ReadDocument("LI.BusinessLayer.Test.TestResources.RemoveHtmlOutput.html"));

            //Act
            var actual = HtmlProcessor.RemoveHtml(htmlText);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario : Test RemoveHtml method with null
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void RemoveHtmlWithNullTest()
        {
            //Arrange
            var expected = string.Empty;

            //Act
            var actual = HtmlProcessor.RemoveHtml(null);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Reads the document.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <returns>
        /// Returns content as Byte[] of the document.
        /// </returns>
        public static byte[] ReadDocument(string path)
        {
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(path))
            {
                if (stream != null)
                {
                    using (var ms = new MemoryStream())
                    {
                        stream.CopyTo(ms);
                        return ms.ToArray();
                    }
                }
            }
            return null;
        }

        #endregion
    }
}
