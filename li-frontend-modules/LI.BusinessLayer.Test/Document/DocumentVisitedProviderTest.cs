using LI.BusinessLayer.Document;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Documents;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Document visited provider test class
    /// </summary>
    [TestClass]
    public class DocumentVisitedProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDocumentVisitedProvider _target;

        /// <summary>
        /// The mock solr search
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
            InitializeTest();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockSolrSearcher.SetupAllProperties();
            _target = new DocumentVisitedProvider(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object)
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
        /// Scenario: When user search for documents and and last visited document to be shown but arguments are invalid
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetVisitedDocumentsNullTest()
        {
            //Act
            var actual = _target.GetVisitedDocuments(null);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: When user search for documents
        /// Expectation: Result should not be null and return the list of documents visited
        /// </summary>
        [TestMethod]
        public void GetVisitedDocumentsTest()
        {
            //Arrange
            var documentVisitedRequest = new DocumentVisitedRequest { UserId = 1165 };
            documentVisitedRequest.Documents.AddRange(new List<string> { "15294107", "15594162", "15594168", "15594160", "15594169", "15594170", "15594180" });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(VisitedDocuments);

            //Act
            var actual = _target.GetVisitedDocuments(documentVisitedRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Count);
            var documents = (List<string>)actual;
            Assert.AreEqual("15294107", documents[0]);
            Assert.AreEqual("15594160", documents[1]);
            Assert.AreEqual("15594162", documents[2]);
            Assert.AreEqual("15594168", documents[3]);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the visited documents.
        /// </summary>
        /// <value>
        /// The visited documents.
        /// </value>
        private static SolrResult VisitedDocuments
        {
            get
            {
                return new SolrResult
                {
                    FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                    {
                        {
                            AppUsageIndex.DocumentId, new List<KeyValuePair<string, int>>
                            {
                                new KeyValuePair<string, int>("15294107", 5),
                                new KeyValuePair<string, int>("15594160", 1),
                                new KeyValuePair<string, int>("15594162", 2),
                                new KeyValuePair<string, int>("15594168", 2)
                            }
                        }
                    }
                };
            }
        }

        #endregion
    }
}
