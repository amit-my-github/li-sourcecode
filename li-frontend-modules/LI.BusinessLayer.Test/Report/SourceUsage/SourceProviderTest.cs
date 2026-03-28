using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.SourceUsage
{
    /// <summary>
    /// Source Provider test class.
    /// </summary>
    [TestClass]
    public class SourceProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private SourceProvider _target;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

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
            _mockSolrSearcher.SetupAllProperties();
            _target = new SourceProvider("LI", _mockSolrSearcher.Object)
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
        /// Scenario: Test get sources data
        /// Expectation: Response will be not null.
        /// </summary>
        [TestMethod]
        public void GetSourcesTest()
        {
            //Arrange
            const string publisherName = "Kluwer";
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(GetSources());

            //Act
            var actual = _target.GetSources(publisherName, 1);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test get sources data
        /// Expectation: Response will be null.
        /// </summary>
        [TestMethod]
        public void GetSourcesEmptyTest()
        {
            //Arrange
            const string publisherName = "Kluwer";
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()));

            //Act
            var actual = _target.GetSources(publisherName, 1);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test get sources associated which has specific source type and public source.
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void GetSourcesBySourceTypePublicSourcesTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(GetBookSourceTypePublicSources());

            //Act
            var actual = _target.GetSources(new List<string> {"BOOK"}, 1, ReportTestData.PublicAccessCodes);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(9, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get sources associated with access codes
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void GetSourcesByAccessCodesTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(GetPublicSources());

            //Act
            var actual = _target.GetSources(null, 1, ReportTestData.PublicAccessCodes);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(10, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method GetSources when zero record found.
        /// Expectation: Response should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetSourcesWithZeroRecordTest()
        {
            //Arrange
            const string publisherName = "Kluwer";
            var solrResult = new SolrResult
            {
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        "Source", new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("", 1)
                        }
                    }
                }
            };
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(solrResult);

            //Act
            var actual = _target.GetSources(publisherName, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <returns>
        /// The sources.
        /// </returns>
        private static SolrResult GetSources()
        {
            return new SolrResult
            {
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                    {
                        {
                            "Source", new List<KeyValuePair<string, int>>
                            {
                                new KeyValuePair<string, int>("ABkort", 52),
                                new KeyValuePair<string, int>("ARO", 83),
                                new KeyValuePair<string, int>("AB",20)
                            }
                        }
                    }
            };
        }

        /// <summary>
        /// Gets the book source type public sources.
        /// </summary>
        /// <returns>The sources.</returns>
        private static SolrResult GetBookSourceTypePublicSources()
        {
            return new SolrResult
            {
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        "Source", new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("Afscheid van de klassieke procedure? (NJV Preadviezen 2017)",1),
                            new KeyValuePair<string, int>("Handboek Internationaal Jeugdrecht",1),
                            new KeyValuePair<string, int>("Homo Digitalis (NJV Preadviezen 2016)",1),
                            new KeyValuePair<string, int>("Kostenverhaal Bodemsanering",1),
                            new KeyValuePair<string, int>("Leidraad voor juridische auteurs - 9e druk, 2019",1),
                            new KeyValuePair<string, int>("Oriëntatiepunten voor straftoemeting en overige LOVS-afspraken",1),
                            new KeyValuePair<string, int>("PG Awb Digitaal",1),
                            new KeyValuePair<string, int>("Testtitel voor special feature zonder content",1),
                            new KeyValuePair<string, int>("test voor special feature geen content",1)
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Gets the public sources.
        /// </summary>
        /// <returns>The sources.</returns>
        private static SolrResult GetPublicSources()
        {
            return new SolrResult
            {
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        "Source", new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("Blog - Kluwer Trademark Blog", 1),
                            new KeyValuePair<string, int>("IE-Forum.nl", 1),
                            new KeyValuePair<string, int>("IT en Recht", 1),
                            new KeyValuePair<string, int>("Openbaar Ministerie", 1),
                            new KeyValuePair<string, int>("Overheid.nl", 1),
                            new KeyValuePair<string, int>("Rechtspraak.nl", 1),
                            new KeyValuePair<string, int>("Reclameboek.nl", 1),
                            new KeyValuePair<string, int>("Rijksoverheid.nl", 1),
                            new KeyValuePair<string, int>("Tuchtrecht.nl", 1),
                            new KeyValuePair<string, int>("wetten.nl", 1)
                        }
                    }
                }
            };
        }
        
        #endregion
    }
}
