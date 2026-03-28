using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using LI.SolrClient.Query;
using LI.SolrClient.Search.Facet;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.Source
{
    /// <summary>
    /// Collection filter provider test class
    /// </summary>
    [TestClass]
    public class CollectionFilterProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICollectionFilterProvider _target;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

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
            _mockDossierRepository = new Mock<IDossierRepository>();
            _target = new CollectionFilterProvider("LI", _mockDossierRepository.Object)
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
        /// Scenario: Test GenerateFacetQueryFilter for null collection list
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GenerateFacetQueryFilterNullTest()
        {
            //Arrange
            
            _mockDossierRepository.Setup(x => x.GetUserCollections(123)).Returns((DataSet)null);

            //Act
            var actual = _target.GenerateFacetQueryFilter(123, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test GenerateFacetQueryFilter will all collection are filterd test
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GenerateFacetQueryFilterAllFilterAppliedTest()
        {
            //Arrange
            
            _mockDossierRepository.Setup(x => x.GetUserCollections(It.IsAny<int>())).Returns(GetUserCollection());

            //Act
            var actual = _target.GenerateFacetQueryFilter(1, new List<long> {11, 22, 33, 44});

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test GenerateFacetQueryFilter with valid data
        /// Expectation: Result should match with expected result.
        ///</summary>
        [TestMethod]
        public void GenerateFacetQueryFilterTest()
        {
            //Arrange
           _mockDossierRepository.Setup(x => x.GetUserCollections(It.IsAny<int>())).Returns(GetUserCollection());
            _mockDossierRepository.Setup(x => x.GetCollectionDetail(It.IsAny<ICollection<long>>())).Returns(GetUnfilteredCollectionDetail(new List<long> {11, 22}));

            //Act
            var actual = _target.GenerateFacetQueryFilter(1, new List<long> {33, 44}).ToList();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}", CustomNavigations.SourceCollection, "11", "Collection 1"), ((SolrFacetQuery)actual[0]).Key);
            Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}", CustomNavigations.SourceCollection, "22", "Collection 2"), ((SolrFacetQuery)actual[1]).Key);
            Assert.AreEqual(SearchIndex.Id, ((SolrMultipleValueFieldQuery)((SolrFacetQuery) actual[0]).Query).FieldName);
            Assert.AreEqual(2, ((SolrMultipleValueFieldQuery)((SolrFacetQuery)actual[0]).Query).FieldValues.Count());
            Assert.AreEqual("111", ((SolrMultipleValueFieldQuery) ((SolrFacetQuery) actual[0]).Query).FieldValues.First());
            Assert.AreEqual(1, ((SolrFacetQuery)actual[0]).ExcludedTags.Count);
            Assert.AreEqual(true, string.Equals(SolrTag.FieldCollapsing, ((SolrFacetQuery)actual[0]).ExcludedTags.First()));
        }

        /// <summary>
        /// Scenario: Test GenerateNavigationFilter with null collection id
        /// Expectation: Actual navigation filter should be null
        /// </summary>
        [TestMethod]
        public void GenerateNavigationFilterNullCollectionIdTest()
        {
            //Arrange 
            _mockDossierRepository.Setup(x => x.GetCollectionDetail(It.IsAny<ICollection<long>>())).Returns((ICollection<DossierDocDTO>) null);

            //Act
            var actual = _target.GenerateNavigationFilter(null);

            //Assert
            Assert.IsNull(actual);
            Assert.IsNotNull(_target.CollectionNames);
            Assert.AreEqual(0, _target.CollectionNames.Count);
        }

        /// <summary>
        /// Scenario: Test GenerateNavigationFilter with valid collection id
        /// Expectation: Actual navigation filter should be same as expected
        /// </summary>
        [TestMethod]
        public void GenerateNavigationFilterValidCollectionIdTest()
        {
            //Arrange 
            var collectionId = new List<long> {11, 22};
            _mockDossierRepository.Setup(x => x.GetCollectionDetail(It.IsAny<ICollection<long>>())).Returns(GetUnfilteredCollectionDetail(collectionId));
            
            //Act
            var actual = _target.GenerateNavigationFilter(collectionId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, ((SolrMultipleCriteriaQuery) actual).Queries.Count());
            Assert.AreEqual("(ID:(\"111\" OR \"112\") OR ID:(\"221\" OR \"222\"))", QuerySerializer.Serialize(actual));
            Assert.IsNotNull(_target.CollectionNames);
            Assert.AreEqual(2, _target.CollectionNames.Count);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the user collection.
        /// </summary>
        /// <returns>
        /// Returns user collection
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "Dataset and datatable does not contain unmanaged resources. Therefore there is no need to dispose")]
        private static DataSet GetUserCollection()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("Id", typeof(long));
            
            var row = table.NewRow();
            row["Id"] = 11;
            table.Rows.Add(row);

            row = table.NewRow();
            row["Id"] = 22;
            table.Rows.Add(row);

            row = table.NewRow();
            row["Id"] = 33;
            table.Rows.Add(row);

            row = table.NewRow();
            row["Id"] = 44;
            table.Rows.Add(row);

            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the all collection detail.
        /// </summary>
        /// <returns>
        /// Returns all collection detail
        /// </returns>
        private static IEnumerable<DossierDocDTO> GetAllCollectionDetail()
        {
            return new List<DossierDocDTO>
            {
                new DossierDocDTO {DossierID = 11, DossierName = "Collection 1", DocumentID = "111"},
                new DossierDocDTO {DossierID = 11, DossierName = "Collection 1", DocumentID = "112"},
                new DossierDocDTO {DossierID = 22, DossierName = "Collection 2", DocumentID = "221"},
                new DossierDocDTO {DossierID = 22, DossierName = "Collection 2", DocumentID = "222"},
                new DossierDocDTO {DossierID = 33, DossierName = "Collection 3", DocumentID = "331"},
                new DossierDocDTO {DossierID = 33, DossierName = "Collection 3", DocumentID = "332"},
                new DossierDocDTO {DossierID = 44, DossierName = "Collection 4", DocumentID = "441"},
                new DossierDocDTO {DossierID = 44, DossierName = "Collection 4", DocumentID = "442"}
            };
        }

        /// <summary>
        /// Gets the unfiltered collection detail.
        /// </summary>
        /// <param name="unfilteredCollectionId">The unfiltered collection identifier.</param>
        /// <returns>
        /// Returns collection detail
        /// </returns>
        private static ICollection<DossierDocDTO> GetUnfilteredCollectionDetail(ICollection<long> unfilteredCollectionId)
        {
            var allCollectionDetail = GetAllCollectionDetail();
            return allCollectionDetail.Where(item => unfilteredCollectionId.Contains(item.DossierID)).Select(item => item).ToList();
        }

        #endregion
    }
}
