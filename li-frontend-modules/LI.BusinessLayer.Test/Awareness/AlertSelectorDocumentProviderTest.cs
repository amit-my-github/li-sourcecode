using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert selector document provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AlertSelectorDocumentProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertSelectorDocumentProvider _target;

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
            _target = new AlertSelectorDocumentProvider("LI", _mockSolrSearcher.Object)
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
        /// Scenario: Method to get proceed documents from solr.
        /// Expectation: Expected result should not be null. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetProcessedDocumentTest()
        {
            //Arrange 
            ISolrQuery actualMainQuery = null;
            var actualFilterQueries = new List<ISolrQuery>();
            var documents = GetDossierDocuments();
            const int alertId = 11585;
            const int userId = 114907;
            var expectedDocuments = documents.Select(x => x.Id).ToArray();
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration config, QueryBuilder queryBuilder) =>
            {
                actualMainQuery = queryBuilder.Query;
                actualFilterQueries.AddRange(queryBuilder.FilterQueries);
            }).Returns(ResultProcessedDocuments);

            //Act
            var actual = _target.GetProcessedDocument(documents, alertId, userId);

            //Assert
            Assert.IsNotNull(actual);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            Assert.IsNotNull(actualMainQuery);
            var actualSolrMultipleCriteriaQuery = (SolrMultipleCriteriaQuery)actualMainQuery;
            Assert.AreEqual(1, actualSolrMultipleCriteriaQuery.Queries.Count());
            Assert.AreEqual(QueryOperator.And, actualSolrMultipleCriteriaQuery.Operator);

            var actualMultipleSolrQuery = (SolrMultipleCriteriaQuery)actualSolrMultipleCriteriaQuery.Queries.First();
            Assert.AreEqual(4, actualMultipleSolrQuery.Queries.Count());
            Assert.AreEqual(QueryOperator.And, actualMultipleSolrQuery.Operator);
            var actualDocumentSolrQuery = (SolrMultipleValueFieldQuery)actualMultipleSolrQuery.Queries.First();
            Assert.AreEqual(5, actualDocumentSolrQuery.FieldValues.Count());
            Assert.AreEqual(QueryOperator.Or, actualDocumentSolrQuery.Operator);
            CollectionAssert.AreEqual(expectedDocuments, actualDocumentSolrQuery.FieldValues.ToArray());

            var actualAlertSolrQuery = (SolrFieldQuery)actualMultipleSolrQuery.Queries.ElementAt(2);
            Assert.AreEqual(AwarenessBoxIndex.AwarenessId, actualAlertSolrQuery.FieldName);
            Assert.AreEqual(alertId, Convert.ToInt32(actualAlertSolrQuery.FieldValue, CultureInfo.InvariantCulture));

            var actualUserSlrQuery = (SolrFieldQuery)actualMultipleSolrQuery.Queries.ElementAt(3);
            Assert.AreEqual(AwarenessBoxIndex.UserId, actualUserSlrQuery.FieldName);
            Assert.AreEqual(userId, Convert.ToInt32(actualUserSlrQuery.FieldValue, CultureInfo.InvariantCulture));

            Assert.AreEqual(1, actualFilterQueries.Count);
            var actualFilterQuery = (SolrFieldQuery)actualFilterQueries.First();
            Assert.AreEqual(AwarenessBoxIndex.AwarenessType, actualFilterQuery.FieldName);
            Assert.AreEqual("Alert", actualFilterQuery.FieldValue);
        }

        /// <summary>
        /// Scenario: Method to get proceed documents from solr when applied invalid alertid.
        /// Expectation: Expected result should be null. 
        /// </summary>
        [TestMethod]
        public void GetProcessedDocumentWithInvalidAlertIdTest()
        {
            //Arrange 
            var documents = new List<Model.BusinessModel.SearchV2.Document>
            {
                new Model.BusinessModel.SearchV2.Document
                {
                    Id = "18081620"
                },
                new Model.BusinessModel.SearchV2.Document
                {
                    Id = "18081621"
                }
            };

            //Act
            var actual = _target.GetProcessedDocument(documents, 0, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0,actual.Count,"Document count should be same");
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the result processed documents.
        /// </summary>
        /// <value>
        /// The result processed documents.
        /// </value>
        private static SolrResult ResultProcessedDocuments => new SolrResult
        {
            NumberFound = 5,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(AwarenessBoxIndex.DocumentId, new[] {"18081620"})
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(AwarenessBoxIndex.DocumentId, new[] {"18081621"})
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(AwarenessBoxIndex.DocumentId, new[] {"18081622"})
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(AwarenessBoxIndex.DocumentId, new[] {"18081623"})
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(AwarenessBoxIndex.DocumentId, new[] {"18081624"})
                    }
                }

            }
        };
        
        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <returns>Returns documents.</returns>
        private static ICollection<Model.BusinessModel.SearchV2.Document> GetDossierDocuments()
        {
            return new List<Model.BusinessModel.SearchV2.Document>
            {
                new Model.BusinessModel.SearchV2.Document
                {
                    Id = "18081620"
                },
                new Model.BusinessModel.SearchV2.Document
                {
                    Id = "18081621"
                },
                new Model.BusinessModel.SearchV2.Document
                {
                    Id = "18081622"
                },
                new Model.BusinessModel.SearchV2.Document
                {
                    Id = "18081623"
                },
                new Model.BusinessModel.SearchV2.Document
                {
                    Id = "18081624"
                }
            };
        }

        #endregion

    }
}
