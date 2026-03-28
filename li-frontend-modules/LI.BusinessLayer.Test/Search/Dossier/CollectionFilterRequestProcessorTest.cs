using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Repository.Dossier;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Search.Dossier
{
    /// <summary>
    /// Collection filter request processor test class.
    /// </summary>
    [TestClass]
    public class CollectionFilterRequestProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICollectionFilterRequestProcessor _target;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _target = new CollectionFilterRequestProcessor(SubSiteCode.LegalIntelligence, _mockDossierRepository.Object, _mockDossierDocRepository.Object, _mockSolrSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// The test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method to process collection navigation filters. 
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ProcessCollectionFilterNullTest()
        {
            //Act
            _target.ProcessCollectionFilter(1, null);

            //Assert
            Assert.IsNotNull(_target.AppliedCollectionFilters);
            Assert.AreEqual(0, _target.AppliedCollectionFilters.Count);
            Assert.IsNull(_target.FilterQuery);
        }

        /// <summary>
        /// Scenario: Test method to process collection navigation filters. 
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ProcessCollectionFilterTest()
        {
            //Arrange
            var collectionFilterIds = new List<long> { 1, 2 };
            var documentIds = new List<string> { "1" };
            _mockDossierRepository.Setup(x => x.GetCollections(It.IsAny<int>(), It.IsAny<ICollection<long>>())).Returns(GetCollection);
            _mockDossierDocRepository.Setup(x => x.GetDocumentIds(It.IsAny<ICollection<long>>())).Returns(documentIds);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);

            //Act
            _target.ProcessCollectionFilter(1, collectionFilterIds);

            //Assert
            Assert.IsNotNull(_target.AppliedCollectionFilters);
            Assert.AreEqual(1, _target.AppliedCollectionFilters.Count);
            Assert.IsNotNull(_target.FilterQuery);
        }

        /// <summary>
        /// Scenario: Test method to process collection navigation filters with no data found. 
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ProcessCollectionFilterNoDocumentFoundTest()
        {
            //Arrange
            var collectionFilterIds = new List<long> { 1, 2 };
            _mockDossierRepository.Setup(x => x.GetCollections(It.IsAny<int>(), It.IsAny<ICollection<long>>())).Returns(GetCollection);
            _mockDossierDocRepository.Setup(x => x.GetDocumentIds(It.IsAny<ICollection<long>>())).Returns(new List<string>());

            //Act
            _target.ProcessCollectionFilter(1, collectionFilterIds);

            //Assert
            Assert.IsNotNull(_target.AppliedCollectionFilters);
            Assert.AreEqual(1, _target.AppliedCollectionFilters.Count);
            Assert.IsNotNull(_target.FilterQuery);
        }

        /// <summary>
        /// Scenario: Test method to process collection navigation filters. 
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ProcessCollectionFilterNoSourceFoundTest()
        {
            //Arrange
            var collectionFilterIds = new List<long> { 1, 2 };
            var documentIds = new List<string> { "1" };
            _mockDossierRepository.Setup(x => x.GetCollections(It.IsAny<int>(), It.IsAny<ICollection<long>>())).Returns(GetCollection);
            _mockDossierDocRepository.Setup(x => x.GetDocumentIds(It.IsAny<ICollection<long>>())).Returns(documentIds);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());

            //Act
            _target.ProcessCollectionFilter(1, collectionFilterIds);

            //Assert
            Assert.IsNotNull(_target.AppliedCollectionFilters);
            Assert.AreEqual(1, _target.AppliedCollectionFilters.Count);
            Assert.IsNotNull(_target.FilterQuery);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the collection.
        /// </summary>
        /// <returns>
        /// Returns Collection details
        /// </returns>
        private static DataSet GetCollection()
        {
            var dossiersDataSet = new DataSet
            {
                Locale = CultureInfo.InvariantCulture
            };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("Id", typeof(long));
            table.Columns.Add("Name", typeof(string));
            var row = table.NewRow();
            row["Id"] = 7895;
            row["Name"] = "DossierTesting";
            table.Rows.Add(row);
            dossiersDataSet.Tables.Add(table);
            return dossiersDataSet;
        }

        /// <summary>
        /// Gets the solr result.
        /// </summary>
        /// <value>
        /// The solr result.
        /// </value>
        private static SolrResult SolrResult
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
                                new DocumentField(SearchIndex.Source, new[] {"Sfeerovergangen in de winstsfeer - druk: 1 - 2022"})
                            }
                        }
                    }
                };
            }
        }

        #endregion
    }
}
