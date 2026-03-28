using LI.BusinessLayer.Awareness;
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

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert replay class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AlertReplayTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertReplay _target;

        /// <summary>
        /// The mock solr searcher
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
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _target = new AlertReplay(subSiteCode, _mockSolrSearcher.Object)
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
        /// Scenario: Test method for verifying time created date based on viewId. 
        /// Expectation: Expected to get latest Awareness-box document time created date. 
        /// </summary>
        [TestMethod]
        public void GetLatestAwarenessBoxDocumentTimeCreatedTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var expectedDate = new DateTime(2016, 01, 01, 12, 10, 05);
            const string viewId = "e466e52a-1b03-4827-b729-ca75625b5c66";
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(AwarenessDateResult);

            //Act
            var actual = _target.GetLatestAwarenessBoxDocumentTimeCreated(viewId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.AreEqual(1, actualQueryBuilder.Fields.Count);
            Assert.AreEqual(AwarenessBoxIndex.TimeCreated, actualQueryBuilder.Fields.First());
            var actualTimeCreatedOrderBy = actualQueryBuilder.OrderBy.First();
            Assert.IsNotNull(actualTimeCreatedOrderBy);
            Assert.AreEqual(AwarenessBoxIndex.TimeCreated, actualTimeCreatedOrderBy.FieldName);
            Assert.AreEqual(SortingDirection.Desc, actualTimeCreatedOrderBy.Order);
            Assert.AreEqual(expectedDate, actual.Value);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable date. 
        /// Expectation: Expected result should be null. 
        /// </summary>
        [TestMethod]
        public void GetLatestAwarenessBoxDocumentTimeCreatedNullTest()
        {
            //Arrange
            const string viewId = "e466e52a-1b03-4827-b729-ca75625b5c66";
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns<SolrResult>(null);

            //Act
            var actual = _target.GetLatestAwarenessBoxDocumentTimeCreated(viewId);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for verifying time created date based on viewId. 
        /// Expectation: Awareness view time created date in awareness box should not be null. 
        /// </summary>
        [TestMethod]
        public void GetAwarenessTimeCreatedDateTest()
        {
            //Arrange
            var expectedTimeCreatedDate = new DateTime(2016, 01, 01, 12, 10, 05);
            var expectedTimeSentDate = new DateTime(2016, 01, 02, 10, 12, 05);
            const string viewId = "e466e52a-1b03-4827-b729-ca75625b5c66";
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AwarenessDateResult);

            //Act
            var actual = _target.GetAwarenessDetail(viewId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.TimeCreated);
            Assert.AreEqual(expectedTimeCreatedDate, actual.TimeCreated.Value);
            Assert.IsNotNull(actual.TimeSent);
            Assert.AreEqual(expectedTimeSentDate, actual.TimeSent.Value);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable date. 
        /// Expectation: Expected result should be null. 
        /// </summary>
        [TestMethod]
        public void GetAwarenessTimeCreatedDateNullTest()
        {
            //Arrange
            const string viewId = "e466e52a-1b03-4827-b729-ca75625b5c66";
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns<SolrResult>(null);

            //Act
            var actual = _target.GetAwarenessDetail(viewId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.TimeCreated);
            Assert.IsNull(actual.TimeSent);
        }

        /// <summary>
        /// Scenario: Test "GetAlertIdByViewId" method. 
        /// Expectation: Expected result should be 100. 
        /// </summary>
        [TestMethod]
        public void GetAlertIdByViewIdTest()
        {
            //Arrange
            const int expected = 100;
            const string viewId = "e466e52a-1b03-4827-b729-ca75625b5c66";
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AwarenessIdResult);

            //Act
            var actual = _target.GetAlertIdByViewId(viewId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual.Value);
        }

        /// <summary>
        /// Scenario: Test "GetAlertIdByViewId" method. 
        /// Expectation: Expected result should be null. 
        /// </summary>
        [TestMethod]
        public void GetAlertIdByViewIdWhenZeroResultFromSolrTest()
        {
            //Arrange
            const string viewId = "e466e52a-1b03-4827-b729-ca75625b5c66";
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());

            //Act
            var actual = _target.GetAlertIdByViewId(viewId);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to get sources by view identifier.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void GetSourcesByViewIdTest()
        {
            //Arrange
            const string viewId = "e466e52a-1b03-4827-b729-ca75625b5c66";
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Sources);

            //Act
            var actual = _target.GetSourcesByViewId(viewId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            var sources = (List<string>)actual;
            Assert.AreEqual("NJ", sources[0]);
            Assert.AreEqual("VN", sources[1]);
        }
        
        /// <summary>
        /// Scenario: Test method for get documents for dossier. 
        /// Expectation: Result should be match with expected result
        /// </summary>
        [TestMethod]
        public void GetDocumentsForDossierTest()
        {
            //Arrange
            const string viewId = "e466e52a-1b03-4827-b729-ca75625b5c66";
            const int userId = 1;
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData);

            //Act
            var actual = _target.GetDocumentsForDossier(userId, viewId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("12312608", actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test method for get documents for dossier but passes user id as zero.
        /// Expectation: Expected result should be Empty.
        ///  </summary>
        [TestMethod]
        public void GetDocumentsForDossierEmptyTest()
        {
            //Arrange
            const string viewId = "e466e52a-1b03-4827-b729-ca75625b5c66";
            const int userId = 0;
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns<SolrResult>(null);

            //Act
            var actual = _target.GetDocumentsForDossier(userId, viewId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Results the test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult ResultTestData()
        {
            var result = new SolrResult
            {
                NumberFound = 3,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(AwarenessBoxIndex.SpecialDocumentType, AwarenessSpecialDocumentType.Weblink),
                            new DocumentField(AwarenessBoxIndex.DocumentId, new[] {"12312606"})

                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(AwarenessBoxIndex.SpecialDocumentType, AwarenessSpecialDocumentType.Weblink),
                            new DocumentField(AwarenessBoxIndex.DocumentId, new[] {"12312607"})
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(AwarenessBoxIndex.DocumentId, new[] {"12312608"})
                        }
                    }
                }
            };
            return result;
        }


        /// <summary>
        /// Gets the awareness date result.
        /// </summary>
        /// <value>
        /// The awareness date result.
        /// </value>
        private static SolrResult AwarenessDateResult => new SolrResult
        {
            NumberFound = 1,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(AwarenessBoxIndex.TimeCreated, new DateTime(2016,01,01, 12,10,05)),
                        new DocumentField(AwarenessBoxIndex.TimeSent, new DateTime(2016,01,02, 10,12,05))

                    }
                }
            }
        };

        /// <summary>
        /// Gets the awareness identifier result.
        /// </summary>
        /// <value>
        /// The awareness identifier result.
        /// </value>
        private static SolrResult AwarenessIdResult => new SolrResult
        {
            NumberFound = 1,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(AwarenessBoxIndex.AwarenessId, 100)
                    }
                }
            }
        };

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        private static SolrResult Sources
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 2,
                    FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                    {
                            {
                                AwarenessBoxIndex.Source,
                                new List<KeyValuePair<string, int>>
                                    {
                                        new KeyValuePair<string, int>("NJ", 1),
                                        new KeyValuePair<string, int>("VN", 1)
                                    }
                            }
                    }
                };
            }
        }

        #endregion
    }
}