using LI.BusinessLayer.AccessRights;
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

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// Book contract document provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class BookContractDocumentProviderTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private IBookContractDocumentProvider _target;
        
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
            _target = new BookContractDocumentProvider(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object)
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
        /// Expectation: Expected result should be match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ApplyBookContractTest()
        {
            //Arrange 
            var accessCodes = new List<string> { "DIGIBIEB_9789013150568", "DIGIBIEB_9789013150569", "DIGIBIEB_9789013150567" };
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);

            //Act
            var actual = _target.GetSolrDocuments(accessCodes);


            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the solr result.
        /// </summary>
        /// <value>
        /// The solr result.
        /// </value>
        private static SolrResult SolrResult =>
            new SolrResult
            {
                NumberFound = 3,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150568"}),
                            new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.BookPrice, 50.0f)
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150569"}),
                            new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 11"}),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.BookPrice, 50.0f)
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150567"}),
                            new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 12"}),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.BookPrice, 50.0f)
                        }
                    }
                }
            };

        #endregion
    }
}
