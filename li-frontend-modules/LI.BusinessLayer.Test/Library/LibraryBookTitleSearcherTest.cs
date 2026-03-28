using LI.BusinessLayer.Search.Library;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Library;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Library
{
    /// <summary>
    /// Library book collection management test class
    /// </summary>
    [TestClass]
    public class LibraryBookTitleSearcherTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryBookTitleSearcher _target;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or set the test context 
        /// </summary>
        /// <value>
        ///The test context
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
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _target = new LibraryBookTitleSearcher(SubSiteCode.DefaultSubSiteCode, _mockSolrSearcher.Object)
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
        /// Scenario: Test method is verifying the retrieval of sourceId based on title
        /// Expectation: Result should not null and sourceId value should be same 
        /// </summary>
        [TestMethod]
        public void GetLibraryBookTitleIdsTest()
        {
            //Arrange
            var request = new LibraryBookTitleSearchRequest();
            request.Titles.Add("Circulair bouwen: knelpunten en oplossingen in het goederenrecht - druk: 1 - 2020");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);

            //Act
            var actual = _target.GetLibraryBookTitleIds(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count, "SourceId count should be same");
            Assert.AreEqual(100126, actual.ElementAt(0), "SourceId should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying the retrieval of sourceId based on isbn number 
        /// Expectation: Result should not null and sourceId value should be same 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void GetLibraryBookTitleIdsBasedOnIsbnTest()
        {
            //Arrange
            var request = new LibraryBookTitleSearchRequest
            {
                SearchText = "9789013150991"
            };
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);

            //Act
            var actual = _target.GetLibraryBookTitleIds(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count, "SourceId count should be same");
            Assert.AreEqual(100126, actual.ElementAt(0), "SourceId should be same");
        }
        
        /// <summary>
        /// Scenario: Test method is verifying the retrieval if sourceId based on isbn number 
        /// Expectation: Result should not null and sourceId value should be same 
        /// </summary>
        [TestMethod]
        public void GetLibraryBookTitleIdsBasedOnSearchTextTest()
        {
            //Arrange
            var request = new LibraryBookTitleSearchRequest
            {
                SearchText = "druk"
            };
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SearchSolrResult);

            //Act
            var actual = _target.GetLibraryBookTitleIds(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count, "SourceId count should be same");
            Assert.AreEqual(100126, actual.ElementAt(0), "SourceId should be same");
            Assert.AreEqual(100127, actual.ElementAt(1), "SourceId should be same");
            Assert.AreEqual(100128, actual.ElementAt(2), "SourceId should be same");
        }

        /// <summary>
        /// Scenario: Test method to get library book titles
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void GetLibraryBookTitlesTest()
        {
            //Arrange
            var request = new LibraryBookTitleSearchRequest();
            request.SourceIds.Add(100126);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibraryBookSolrResult);

            //Act
            var actual = _target.GetLibraryBookTitles(request, "Ars Aequi");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count, "SourceId count should be same");
            Assert.AreEqual(100126, actual.ElementAt(0).SourceId, "SourceId should be same");
            Assert.AreEqual("Mols, G.P.M.F.,Malherbe, V.", actual.ElementAt(0).Author, "Author should be same");
            Assert.AreEqual("9789013150568", actual.ElementAt(0).Isbn, "Isbn should be same");
            Assert.AreEqual("Ars Aequi", actual.ElementAt(0).Publisher, "Publisher should be same");
            Assert.AreEqual("Basisboek Socialezekerheidsrecht 2018 - druk: onbekend", actual.ElementAt(0).Source, "Source should be same");
        }

        /// <summary>
        /// Scenario: Test method to get library books
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void GetLibraryBooksTest()
        {
            //Arrange
            var request = new LibraryBookTitleSearchRequest();
            request.SourceIds.Add(100126);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibraryBookSolrResult);
            var filters = new List<ISolrQuery>
            {
                new SolrMultipleValueFieldQuery(SearchIndex.SourceId, "100126")
            };
            var facets = new List<ISolrFacet>
            {
                new SolrJsonFacet(DigibiebShopFilterType.PurchasedBooks, JsonFacetType.Query)
                {
                    QueryFacetParameters = new JsonQueryFacetParameters(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, "100126"))
                }
            };

            //Act
            var actual = _target.GetLibraryBooks(request, "Ars Aequi", filters, facets, false);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Documents.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the solr result.
        /// </summary>
        /// <value>
        /// The solr result.
        /// </value>
        private static SolrResult SolrResult =>
            new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 100126),
                        }
                    },
                }
            };
        
        private static SolrResult SearchSolrResult =>
            new SolrResult
            {
                NumberFound = 3,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 100126),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 100127),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 100128),
                        }
                    },
                }
            };

        /// <summary>
        /// Gets the solr result.
        /// </summary>
        /// <value>
        /// The solr result.
        /// </value>
        private static SolrResult LibraryBookSolrResult
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 1,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.SourceId, 100126),
                                new DocumentField(SearchIndex.Publisher, "Ars Aequi"),
                                new DocumentField(SearchIndex.Authors, new[] {"Mols, G.P.M.F.", "Malherbe, V."}),
                                new DocumentField(SearchIndex.Source, new[] {"Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150568"),
                                new DocumentField(SearchIndex.TitleText, "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend")
                            }
                        }
                    }
                };
            }
        }

        #endregion
    }
}
