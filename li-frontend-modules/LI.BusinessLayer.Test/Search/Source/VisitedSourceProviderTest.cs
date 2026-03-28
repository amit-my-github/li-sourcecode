using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Source;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.Source
{
    /// <summary>
    /// Visited source list provider test class
    /// </summary>
    [TestClass]
    public class VisitedSourceProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IVisitedSourceProvider _target;
        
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
            const string subSiteCode = "LI";
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _target = new VisitedSourceProvider(subSiteCode, _mockSolrSearcher.Object)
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

        #region TestMethod

        /// <summary>
        /// Scenario: When user want to see the last visited sources but parameter passed are not valid
        /// Expectation: Result should be null
        ///</summary>
        [TestMethod]
        public void GetVisitedSourceByUserNullTest()
        {
            //Act
            var actual = _target.GetVisitedSourceByUser(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0,actual.Count);
        }
        
        /// <summary>
        /// Scenario: When user want to see the last visited sources
        /// Expectation: Result should not be null and Returns last visited sources
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetVisitedSourceByUserTest()
        {
            //Arrange
            const int userId = 11578;
            var visitedSourceRequest = new VisitedSourceRequest { UserId = userId };
            visitedSourceRequest.Sources.AddRange(new List<string> { "NJ", "GST", "EHRC", "AV", "AV&S", "AB", "DJ", "BNB" });
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(VisitedSources).Returns(SourcesDetail);

            //Act
            var actual = _target.GetVisitedSourceByUser(visitedSourceRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("GST", actual.ElementAt(0).Source);
            Assert.AreEqual(false, actual.ElementAt(0).IsNewDocumentAdded);
            Assert.AreEqual(null, actual.ElementAt(0).PublicationDate);
            Assert.AreEqual("EHRC", actual.ElementAt(1).Source);
            Assert.AreEqual(false, actual.ElementAt(1).IsNewDocumentAdded);
            Assert.AreEqual(null, actual.ElementAt(1).PublicationDate);
            Assert.AreEqual("AV", actual.ElementAt(2).Source);
            Assert.AreEqual(false, actual.ElementAt(2).IsNewDocumentAdded);
            Assert.AreEqual("NJ", actual.ElementAt(3).Source);
            Assert.AreEqual(false, actual.ElementAt(3).IsNewDocumentAdded);
            Assert.AreEqual("DJ", actual.ElementAt(4).Source);
            Assert.AreEqual(true, actual.ElementAt(4).IsNewDocumentAdded);
            Assert.AreEqual(DateTime.Now.Date, actual.ElementAt(4).PublicationDate);
            Assert.AreEqual("AB", actual.ElementAt(5).Source);
            Assert.AreEqual(false, actual.ElementAt(5).IsNewDocumentAdded);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the visited sources.
        /// </summary>
        /// <value>
        /// The visited sources.
        /// </value>
        private static SolrResult VisitedSources
        {
            get
            {
                return new SolrResult
                {
                    GroupedResults = new Dictionary<string, GroupedResult>
                    {
                        {
                            AppUsageIndex.VisitedSource, new GroupedResult
                            {
                                FlatResult = new Group
                                {
                                    Documents = new List<SolrDocument>
                                    {
                                        new SolrDocument
                                        {
                                            Fields = new List<DocumentField>
                                            {
                                                new DocumentField(AppUsageIndex.VisitedSource, "GST"),
                                                new DocumentField(SearchIndex.Timestamp, DateTime.Now)
                                            }
                                        },
                                        new SolrDocument
                                        {
                                            Fields = new List<DocumentField>
                                            {
                                                new DocumentField(AppUsageIndex.VisitedSource, "EHRC"),
                                                new DocumentField(SearchIndex.Timestamp, DateTime.Now)
                                            }
                                        },
                                        new SolrDocument
                                        {
                                            Fields = new List<DocumentField>
                                            {
                                                new DocumentField(AppUsageIndex.VisitedSource, "AV"),
                                                new DocumentField(SearchIndex.Timestamp, new DateTime(2018, 03, 12, 11, 32, 45))
                                            }
                                        },
                                        new SolrDocument
                                        {
                                            Fields = new List<DocumentField>
                                            {
                                                new DocumentField(AppUsageIndex.VisitedSource, "NJ"),
                                                new DocumentField(SearchIndex.Timestamp, DateTime.Now)
                                            }
                                        },
                                        new SolrDocument
                                        {
                                            Fields = new List<DocumentField>
                                            {
                                                new DocumentField(AppUsageIndex.VisitedSource, "DJ"),
                                                new DocumentField(SearchIndex.Timestamp, new DateTime(2018, 03, 12, 11, 32, 45))
                                            }
                                        },
                                        new SolrDocument
                                        {
                                            Fields = new List<DocumentField>
                                            {
                                                new DocumentField(AppUsageIndex.VisitedSource, "AB"),
                                                new DocumentField(SearchIndex.Timestamp, DateTime.Now)
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the sources detail.
        /// </summary>
        /// <value>
        /// The sources detail.
        /// </value>
        private static SolrResult SourcesDetail
        {
            get
            {
                return new SolrResult
                {
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Source, new[] {"GST"})
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Source, new[] {"EHRC"})
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Source, new[] {"AV"}),
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2018, 03, 12, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?))
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Source, new[] {"NJ"}),
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2018, 03, 12, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?))
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Source, new[] {"DJ"}),
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(DateTime.Now.Date, DateTimeKind.Utc), typeof(DateTime?))
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Source, new[] {"AB"}),
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(DateTime.Now.Date, DateTimeKind.Utc), typeof(DateTime?))
                            }
                        }
                    }
                };
            }
        }

        #endregion
    }
}
