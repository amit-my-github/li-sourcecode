using LI.BusinessLayer.Integrations.OpenAI;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Integrations.OpenAI
{
    /// <summary>
    /// Chat response parser tests class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ChatResponseParserTests : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IChatResponseParser _target;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _target = new ChatResponseParser(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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
        /// Scenario: Test "GetLawAreas" method.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void ExtractQueryTest()
        {
            // Arrange
            var text = GetText();
            var expected = @"(""McDonalds"" OR ""fastfood restaurant"") AND (""teveel alcohol"" OR ""overmatig alcoholgebruik"" OR ""alcoholmisbruik"" OR ""alcoholvergiftiging"" OR ""alcoholintoxicatie"") AND (""aansprakelijkheid"" OR ""schadevergoeding"" OR ""letselschade"" OR ""vergoeding"" OR ""verantwoordelijkheid"") AND (""horeca"" OR ""drank- en horecawet"" OR ""alcoholwetgeving"" OR ""alcoholbeleid"") AND (""sterk bier"" OR ""zwaar bier"" OR ""hoog alcoholpercentage"")";

            // Act 
            var actual = _target.ExtractQuery(text);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetLawAreas" method when query not found.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Integrations.OpenAI.IChatResponseParser.ExtractQuery(System.String)")]
        [TestMethod]
        public void ExtractQueryNotFoundTest()
        {
            // Arrange
            var text = "This is test";
            var expected = string.Empty;

            // Act 
            var actual = _target.ExtractQuery(text);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetLawAreas" method when invalid query.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Integrations.OpenAI.IChatResponseParser.ExtractQuery(System.String)")]
        [TestMethod]
        public void ExtractQueryInvalidQueryTest()
        {
            // Arrange
            var text = "This is test. (A OR)";
            var expected = string.Empty;

            // Act 
            var actual = _target.ExtractQuery(text);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ExtractLawAreas" method.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void ExtractLawAreasTest()
        {
            // Arrange
            var text = GetText();
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LawAreaResultData());

            // Act 
            var actual = _target.ExtractLawAreas(text);

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Count);
            Assert.AreEqual("Algemeen", actual.ElementAt(0));
            Assert.AreEqual("Letselschade", actual.ElementAt(1));
            Assert.AreEqual("Drank- en horecawet", actual.ElementAt(2));
            Assert.AreEqual("Consumentenrecht", actual.ElementAt(3));
        }

        /// <summary>
        /// Scenario: Test "ExtractLawAreas" method when law area not found.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Integrations.OpenAI.IChatResponseParser.ExtractLawAreas(System.String)")]
        [TestMethod]
        public void ExtractLawAreasNotFoundTest()
        {
            // Arrange
            var text = "This is test.";
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LawAreaResultData());

            // Act 
            var actual = _target.ExtractLawAreas(text);

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        #endregion

        #region Test data

        private static string GetText()
        {
            return @"Booleaanse zoekopdracht: 

(""McDonalds"" OR ""fastfood restaurant"") AND (""teveel alcohol"" OR ""overmatig alcoholgebruik"" OR ""alcoholmisbruik"" OR ""alcoholvergiftiging"" OR ""alcoholintoxicatie"") AND (""aansprakelijkheid"" OR ""schadevergoeding"" OR ""letselschade"" OR ""vergoeding"" OR ""verantwoordelijkheid"") AND (""horeca"" OR ""drank- en horecawet"" OR ""alcoholwetgeving"" OR ""alcoholbeleid"") AND (""sterk bier"" OR ""zwaar bier"" OR ""hoog alcoholpercentage"") 

Rechtsgebieden die van toepassing kunnen zijn: 

- Burgerlijk recht
- Letselschade
- Horecarecht
- Drank- en horecawet
- Aansprakelijkheidsrecht
- Verbintenissenrecht
- Algemene voorwaardenrecht
- Consumentenrecht
- Letselschade
- Contractenrecht
- Productaansprakelijkheid";
        }

        /// <summary>
        /// Law area result data.
        /// </summary>
        /// <returns>
        /// Returns Law areas
        /// </returns>
        private static SolrResult LawAreaResultData()
        {
            return new SolrResult
            {
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        SearchIndex.LawArea,
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("Letselschade", 200),
                            new KeyValuePair<string, int>("Drank- en horecawet", 100),
                            new KeyValuePair<string, int>("Consumentenrecht", 100),
                            new KeyValuePair<string, int>("Bouwrecht", 100)
                        }
                    }
                }
            };
        }

        #endregion
    }
}