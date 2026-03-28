using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Repository.Awareness;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Awareness box cleanup test class
    /// </summary>
    [TestClass]
    public class AwarenessBoxCleanupTest : TestBase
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

        /// <summary>
        /// The target
        /// </summary>
        private IAwarenessBoxCleanup _target;

        /// <summary>
        /// The mock solr indexer
        /// </summary>
        private Mock<ISolrIndexer> _mockSolrIndexer;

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
            _mockSolrIndexer = new Mock<ISolrIndexer>();
            _mockAwarenessSentRepository = new Mock<IAwarenessSentRepository>();
            _target = new AwarenessBoxCleanup(SubSiteCode.LegalIntelligence, _mockSolrIndexer.Object, _mockAwarenessSentRepository.Object)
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
            _target = null;
        }

        #endregion

        #region Methods
        
        /// <summary>
        /// Scenario: Method for verifying the cleanup operation from AwarenessBox based on userid. 
        /// Expectation: Expected RemoveByUserId method should be called 
        /// once for specific user and return the Http status. 
        ///</summary>
        [TestMethod]
        public void RemoveByUserIdTest()
        {
            //Arrange
            const HttpStatusCode expected = HttpStatusCode.OK;
            SolrMultipleCriteriaQuery actualQueries = null;
            _mockAwarenessSentRepository.Setup(x => x.GetUnsentViewIds(It.IsAny<AwarenessSentLookupRequest>())).Returns(new List<string> { "ef7f2080-01a6-4427-ac9b-502b6ea80387", "a0148bb3-552a-427a-b3b2-5e4df197d1bd" });
            _mockSolrIndexer.Setup(x => x.Delete(It.IsAny<SolrConfiguration>(), It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<ISolrQuery>>())).Callback((SolrConfiguration configuration, IEnumerable<string> ids, IEnumerable<ISolrQuery> queries) => { actualQueries = (SolrMultipleCriteriaQuery)queries.FirstOrDefault(); }).Returns(HttpStatusCode.OK);
            
            //Act
            var actual = _target.RemoveByUserId(11810);

            //Assert
            Assert.AreEqual(expected, actual);
            Assert.IsNotNull(actualQueries);
            Assert.AreEqual(3, actualQueries.Queries.Count());
            var actualViewIdQuery = (SolrMultipleValueFieldQuery)actualQueries.Queries.ElementAt(2);
            Assert.IsNotNull(actualViewIdQuery);
            Assert.AreEqual(AwarenessBoxIndex.ViewId, actualViewIdQuery.FieldName);
            Assert.AreEqual(2, actualViewIdQuery.FieldValues.Count());
            Assert.AreEqual(QueryOperator.Or, actualViewIdQuery.Operator);
            _mockAwarenessSentRepository.Verify(x => x.RemoveAwarenessSentByUserId(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Method for verifying the cleanup operation from AwarenessBox based on userid when revised alert mechanism is active and no unsent view id found. 
        /// Expectation: Expected RemoveByUserId method should be called once for specific user and return the Http status. 
        ///</summary>
        [TestMethod]
        public void RemoveByUserIdWhenUnsentViewIdNotFoundTest()
        {
            //Arrange
            const HttpStatusCode expected = HttpStatusCode.OK;
            _mockAwarenessSentRepository.Setup(x => x.GetUnsentViewIds(It.IsAny<AwarenessSentLookupRequest>())).Returns(new List<string>());

            //Act
            var actual = _target.RemoveByUserId(11810);

            //Assert
            Assert.AreEqual(expected, actual);
            _mockAwarenessSentRepository.Verify(x => x.GetUnsentViewIds(It.IsAny<AwarenessSentLookupRequest>()), Times.Once);
            _mockAwarenessSentRepository.Verify(x => x.RemoveAwarenessSentByUserId(It.IsAny<int>()), Times.Never);
            _mockSolrIndexer.Verify(x => x.Delete(It.IsAny<SolrConfiguration>(), It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<ISolrQuery>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Method for verifying the cleanup operation from AwarenessBox based on alertId. 
        /// Expectation: Expected RemoveByAlertId method should be called 
        /// once for specific alert and return the Http status. 
        ///</summary>
        [TestMethod]
        public void RemoveByAlertIdTest()
        {
            //Arrange
            const HttpStatusCode expected = HttpStatusCode.OK;
            SolrMultipleCriteriaQuery actualQueries = null;
            _mockAwarenessSentRepository.Setup(x => x.GetUnsentViewIds(It.IsAny<AwarenessSentLookupRequest>())).Returns(new List<string> { "ef7f2080-01a6-4427-ac9b-502b6ea80387", "a0148bb3-552a-427a-b3b2-5e4df197d1bd" });
            _mockSolrIndexer.Setup(x => x.Delete(It.IsAny<SolrConfiguration>(), It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<ISolrQuery>>())).Callback((SolrConfiguration configuration, IEnumerable<string> ids, IEnumerable<ISolrQuery> queries) => { actualQueries = (SolrMultipleCriteriaQuery)queries.FirstOrDefault(); }).Returns(HttpStatusCode.OK);

            //Act
            var actual = _target.RemoveByAlertId(12345, 11810, string.Empty);

            //Assert
            Assert.AreEqual(expected, actual);
            Assert.IsNotNull(actualQueries);
            Assert.AreEqual(4, actualQueries.Queries.Count());
            var actualViewIdQuery = (SolrMultipleValueFieldQuery)actualQueries.Queries.ElementAt(2);
            Assert.IsNotNull(actualViewIdQuery);
            Assert.AreEqual(AwarenessBoxIndex.ViewId, actualViewIdQuery.FieldName);
            Assert.AreEqual(2, actualViewIdQuery.FieldValues.Count());
            Assert.AreEqual(QueryOperator.Or, actualViewIdQuery.Operator);
            _mockAwarenessSentRepository.Verify(x => x.RemoveAwarenessSentByViewIds(It.IsAny<ICollection<string>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Method for verifying the cleanup operation from AwarenessBox based on alertId with source. 
        /// Expectation: Expected RemoveByAlertId method should be called 
        /// once for specific alert and return the Http status. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void RemoveByAlertIdWithSourceTest()
        {
            //Arrange
            const HttpStatusCode expected = HttpStatusCode.OK;
            SolrMultipleCriteriaQuery actualQueries = null;
            var viewIds = new List<string> {"ef7f2080-01a6-4427-ac9b-502b6ea80387", "a0148bb3-552a-427a-b3b2-5e4df197d1bd"};
            _mockAwarenessSentRepository.Setup(x => x.GetUnsentViewIds(It.IsAny<AwarenessSentLookupRequest>())).Returns(viewIds);
            _mockSolrIndexer.Setup(x => x.Delete(It.IsAny<SolrConfiguration>(), It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<ISolrQuery>>())).Callback((SolrConfiguration configuration, IEnumerable<string> ids, IEnumerable<ISolrQuery> queries) => { actualQueries = (SolrMultipleCriteriaQuery)queries.FirstOrDefault(); }).Returns(HttpStatusCode.OK);

            //Act
            var actual = _target.RemoveByAlertId(12345, 11810, "JA");

            //Assert
            Assert.AreEqual(expected, actual);
            Assert.IsNotNull(actualQueries);
            Assert.AreEqual(5, actualQueries.Queries.Count());
            var actualViewIdQuery = (SolrMultipleValueFieldQuery)actualQueries.Queries.ElementAt(2);
            Assert.IsNotNull(actualViewIdQuery);
            Assert.AreEqual(AwarenessBoxIndex.ViewId, actualViewIdQuery.FieldName);
            Assert.AreEqual(2, actualViewIdQuery.FieldValues.Count());
            Assert.AreEqual(QueryOperator.Or, actualViewIdQuery.Operator);
            var actualSourceQuery = (SolrFieldQuery)actualQueries.Queries.LastOrDefault();
            Assert.IsNotNull(actualSourceQuery);
            Assert.AreEqual(SearchIndex.Source, actualSourceQuery.FieldName);
            Assert.AreEqual("JA", actualSourceQuery.FieldValue);
            _mockAwarenessSentRepository.Verify(x => x.RemoveAwarenessSentByViewIds(viewIds), Times.Once);
        }

        /// <summary>
        /// Scenario: Method for verifying the cleanup operation from AwarenessBox based on alertId with revised alert mechanism when no records found of unsent view id. 
        /// Expectation: Expected RemoveByAlertId method should be called 
        /// once for specific alert and return the Http status. 
        ///</summary>
        [TestMethod]
        public void RemoveByAlertIdWhenNoUnsentViewIdFoundTest()
        {
            //Arrange
            const HttpStatusCode expected = HttpStatusCode.OK;
            _mockAwarenessSentRepository.Setup(x => x.GetUnsentViewIds(It.IsAny<AwarenessSentLookupRequest>())).Returns(new List<string>());

            //Act
            var actual = _target.RemoveByAlertId(12345, 11810, string.Empty);

            //Assert
            Assert.AreEqual(expected, actual);
            _mockAwarenessSentRepository.Verify(x => x.GetUnsentViewIds(It.IsAny<AwarenessSentLookupRequest>()), Times.Once);
            _mockAwarenessSentRepository.Verify(x => x.RemoveAwarenessSentByViewIds(It.IsAny<ICollection<string>>()), Times.Never);
            _mockSolrIndexer.Verify(x => x.Delete(It.IsAny<SolrConfiguration>(), It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<ISolrQuery>>()), Times.Never);
        }

        #endregion
        
    }
}
