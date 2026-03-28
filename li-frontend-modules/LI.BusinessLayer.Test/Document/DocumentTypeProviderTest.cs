using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Document type provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class DocumentTypeProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDocumentTypeProvider _target;

        /// <summary>
        /// The mock access code provider
        /// </summary>
        private Mock<IAccessCodeProvider> _mockAccessCodeProvider;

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
            InitializeTest();            
            _mockAccessCodeProvider = new Mock<IAccessCodeProvider>();
            _target = new DocumentTypeProvider(SubSiteCode.LegalIntelligence, MockSolrSearcher.Object, _mockAccessCodeProvider.Object)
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

        #region Test methods

        /// <summary>
        /// Scenario: Test method get document type.
        /// Expectation: Result should not null and contains data of document type.
        /// </summary>
        [TestMethod]
        public void GetDocumentTypesTest()
        {
            //Arrange
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(InternalContentSourceHfResponseData);

            //Act
            var actual = _target.GetDocumentTypes(0, string.Empty);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(3, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method get document type with search text.
        /// Expectation: Result should not null and contains data of document type.
        /// </summary>
        [TestMethod]
        public void GetDocumentTypesWithSearchTextTest()
        {
            //Arrange
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(InternalContentSourceHfResponseData);

            //Act
            var actual = _target.GetDocumentTypes(0, "twe");

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method get document type.
        /// Expectation: Result should not null and contains data of document type.
        /// </summary>
        [TestMethod]
        public void GetDocumentTypesWithExcludedSource()
        {
            //Arrange
            const int companyId = 2;
            const string query = "twe";
            var excludedSources = new List<int> { 1422 };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(InternalContentSourceHfResponseData);
            _mockAccessCodeProvider.Setup(x => x.GetExcludedSourcesId()).Returns(excludedSources);

            //Act
            var actual = _target.GetDocumentTypes(companyId, query);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(1, actual.Count);

        }

        /// <summary>
        /// Scenario: Test method get document subtype.
        /// Expectation: Result should not null and contains data of document subtype.
        /// </summary>
        [TestMethod]
        public void GetDocumentSubtypesTest()
        {
            //Arrange
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(InternalContentTopicResponseData);

            //Act
            var actual = _target.GetDocumentSubtypes(0, string.Empty);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(3, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method get document subtype with search text.
        /// Expectation: Result should not null and contains data of document subtype.
        /// </summary>
        [TestMethod]
        public void GetDocumentSubtypesWithSearchTextTest()
        {
            //Arrange
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(InternalContentTopicResponseData);

            //Act
            var actual = _target.GetDocumentSubtypes(0, "kam");

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method get document sub type.
        /// Expectation: Result should not null and contains data of document type.
        /// </summary>
        [TestMethod]
        public void GetDocumentSubtypesWithExcludedSource()
        {
            //Arrange
            const int companyId = 2;
            const string query = "kam";

            var excludedSources = new List<int> { 1422 };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(InternalContentTopicResponseData);
            _mockAccessCodeProvider.Setup(x => x.GetExcludedSourcesId()).Returns(excludedSources);

            //Act
            var actual = _target.GetDocumentSubtypes(companyId, query);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(1, actual.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the internal content source hf response data.
        /// </summary>
        /// <value>
        /// The internal content source hf response data.
        /// </value>
        private static SolrResult InternalContentSourceHfResponseData => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        SearchIndex.SourceHf,
                        new JsonFacet
                        {
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket {Value = "2|100_Intern|250_Bestanden|250_Tweede Kamer", Count = 200},
                                new JsonFacetBucket {Value = "2|100_Intern|250_Bestanden|250_Dossier", Count = 150},
                                new JsonFacetBucket {Value = "2|100_Intern|250_Bestanden|250_Wetgeving", Count = 100}
                            }
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the internal content topic response data.
        /// </summary>
        /// <value>
        /// The internal content topic response data.
        /// </value>
        private static SolrResult InternalContentTopicResponseData
        {
            get
            {
                return new SolrResult
                {
                    FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                            {
                                {
                                    SearchIndex.Topic, new List<KeyValuePair<string, int>>
                                        {
                                            new KeyValuePair<string, int>("Wet", 5),
                                            new KeyValuePair<string, int>("Departementale Regelgeving", 8),
                                            new KeyValuePair<string, int>("Kamerstukken", 2)
                                        }
                                }
                            }
                };
            }
        }

        #endregion
    }
}
