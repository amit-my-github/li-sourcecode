using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Repository.Awareness;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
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
    /// Alert sender searcher test class
    /// </summary>
    [TestClass]
    public class AlertSenderSearcherTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertSenderSearcher _target;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock awareness sent repository
        /// </summary>
        private Mock<IAwarenessSentRepository> _mockAwarenessSentRepository;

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
            _mockAwarenessSentRepository = new Mock<IAwarenessSentRepository>();
            _target = new AlertSenderSearcher(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object, _mockAwarenessSentRepository.Object)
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
        /// Scenario: Method for verifying the latest awareness run date. 
        /// Expectation: Expected latest alert run date for specific alert should not be null.
        /// </summary>
        [TestMethod]
        public void GetLatestAwarenessRunDateOfAlertTypeTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LatestAwarenessRunDate);

            //Act
            var actual = _target.GetLatestAwarenessRunDateOfAlertType(1, 1, new List<string> { "NJ" });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(new DateTime(2016, 01, 01), actual);
        }

        /// <summary>
        /// Scenario: Method to get title information from solr. 
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetTitleInformationFromSolrTest()
        {
            //Arrange
            ICollection<ISolrQuery> actualFilterQueries = null;
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualFilterQueries = queryBuilder.FilterQueries; }).Returns(TitleInformation);
            _mockAwarenessSentRepository.Setup(x => x.GetUnsentViewIds(It.IsAny<AwarenessSentLookupRequest>())).Returns(new List<string> { "50c8b232-7e09-4c32-b017-410f8f0d5114", "0cce2560-19d3-4edf-9c22-949549d2342b" });

            //Act
            var actual = _target.GetTitleInformationFromSolr(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("NJ", actual.ElementAt(0));
            Assert.AreEqual("IER", actual.ElementAt(1));
            Assert.IsNotNull(actualFilterQueries);
            Assert.AreEqual(2, actualFilterQueries.Count);
            var actualViewIdQuery = (SolrMultipleValueFieldQuery)actualFilterQueries.ElementAt(1);
            Assert.IsNotNull(actualViewIdQuery);
            Assert.AreEqual(AwarenessBoxIndex.ViewId, actualViewIdQuery.FieldName);
            Assert.AreEqual(2, actualViewIdQuery.FieldValues.Count());
            Assert.AreEqual(QueryOperator.Or, actualViewIdQuery.Operator);
        }

        /// <summary>
        /// Scenario: Method to get title information from solr when revised alert mechanism is active. 
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetTitleInformationFromSolrForDossierCollectionWhichHasCatalogDocumentsTest()
        {
            //Arrange
            ICollection<ISolrQuery> actualFilterQueries = null;
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualFilterQueries = queryBuilder.FilterQueries; }).Returns(TitleInformation);
            const string catalogDocumentsViewId = "d9d1fc8f-8a9f-4906-93be-651431330d4f";
            _mockAwarenessSentRepository.Setup(x => x.GetUnsentViewIds(It.IsAny<AwarenessSentLookupRequest>())).Returns(new List<string> {"50c8b232-7e09-4c32-b017-410f8f0d5114", "0cce2560-19d3-4edf-9c22-949549d2342b", catalogDocumentsViewId });

            //Act
            var actual = _target.GetTitleInformationFromSolr(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("NJ", actual.ElementAt(0));
            Assert.AreEqual("IER", actual.ElementAt(1));
            Assert.IsNotNull(actualFilterQueries);
            Assert.AreEqual(2, actualFilterQueries.Count);
            var actualViewIdQuery = (SolrMultipleValueFieldQuery)actualFilterQueries.ElementAt(1);
            Assert.IsNotNull(actualViewIdQuery);
            Assert.AreEqual(AwarenessBoxIndex.ViewId, actualViewIdQuery.FieldName);
            Assert.AreEqual(3, actualViewIdQuery.FieldValues.Count());
            Assert.AreEqual(QueryOperator.Or, actualViewIdQuery.Operator);
        }

        #endregion

        #region TestData
        
        /// <summary>
        /// Gets the latest awareness run date.
        /// </summary>
        /// <value>
        /// The latest awareness run date.
        /// </value>
        private static SolrResult LatestAwarenessRunDate => new SolrResult
        {
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(AwarenessBoxIndex.TimeCreated, new DateTime(2016,01,01))
                    }
                }
            }
        };

        /// <summary>
        /// Gets the title information.
        /// </summary>
        /// <value>
        /// The title information.
        /// </value>
        private static SolrResult TitleInformation => new SolrResult
        {
            NumberFound = 4,
            FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
            {
                {
                    AwarenessBoxIndex.Source,
                    new List<KeyValuePair<string, int>>
                    {
                        new KeyValuePair<string, int>("NJ", 1),
                        new KeyValuePair<string, int>("IER", 1)
                    }
                }
            }
        };

        #endregion
    }
}