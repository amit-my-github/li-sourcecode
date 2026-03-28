using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Search.Source
{
    /// <summary>
    /// Source provider test class
    /// </summary>
    [TestClass]
    public class SourceProviderTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private SourceProvider _target;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            InitializeTest();
            _target = new SourceProvider(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method to get solr documents.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourceDetailsTest()
        {
            //Arrange 
            var sourceIds = new List<int> { 10704, 11018, 11165, 11639, 11658, 14424, 100173, 106809 };
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);

            //Act
            var actual = _target.GetSourceDetails(sourceIds);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(8, actual.Count);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method when no document found in solr.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetSourceDetailsWhenNoDataFoundInSolrTest()
        {
            //Arrange 
            var sourceIds = new List<int> { 10704, 11018, 11165, 11639, 11658, 14424, 100173, 106809 };
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);

            //Act
            var actual = _target.GetSourceDetails(sourceIds);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.Count > 0);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "GetSourceIdBySource" method to get source id by source.
        /// Expectation: It should return source id.
        /// </summary>
        [TestMethod]
        public void GetSourceIdBySourceTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 11165)
                        }
                    }
                }
            });

            //Act
            var actual = _target.GetSourceIdBySource("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(11165, actual);
        }

        /// <summary>
        /// Scenario: Test "GetSourceIdBySource" method to get source id by source where no source found.
        /// Expectation: It should be null.
        /// </summary>
        [TestMethod]
        public void GetSourceIdBySourceWithNoRecordTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>()
            });

            //Act
            var actual = _target.GetSourceIdBySource("25 jaar Awb In eenheid en verscheidenheid");

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the solr result.
        /// </summary>
        /// <value>
        /// The solr result.
        /// </value>
        private static SolrResult SolrResult => new SolrResult 
        {
            NumberFound = 3,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.SourceId, 10704),
                        new DocumentField(SearchIndex.Source, new[] {"Verzekerd van toezicht - druk: 2 - 2010"})
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.SourceId, 11018),
                        new DocumentField(SearchIndex.Source, new[] {"Klantbelang Centraal - druk: 1 - 2012"})
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.SourceId, 11165),
                        new DocumentField(SearchIndex.Source, new[] {"25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019"})
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.SourceId, 11639),
                        new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"})
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.SourceId, 11658),
                        new DocumentField(SearchIndex.Source, new[] {"De Koning in het Nederlandse staatsrecht - druk: 1 - 2005"})
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.SourceId, 14424),
                        new DocumentField(SearchIndex.Source, new[] {"Uniform Aanbestedingsreglement (UAR) - druk: onbekend - 2002"})
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.SourceId, 100173),
                        new DocumentField(SearchIndex.Source, new[] {"2030: Het juridische instrumentarium voor mitigatie van klimaatverandering, energietransitie en adaptatie in Nederland - druk: 1 - 2020"})
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.SourceId, 106809),
                        new DocumentField(SearchIndex.Source, new[] {"Goederenrecht - druk: 7 - 2022"})
                    }
                }
            }
        };

        #endregion
    }
}
