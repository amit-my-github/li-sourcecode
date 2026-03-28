using LI.BusinessLayer.Document.HighlightedAnnotation;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Query;
using LI.SolrClient.Search.Facet;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Search.Source
{
    /// <summary>
    /// Source list filter generator test class
    /// </summary>
    [TestClass]
    public class SourceListFilterGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISourceListFilterGenerator _target;

        /// <summary>
        /// The navigation request processor
        /// </summary>
        private INavigationRequestProcessor _navigationRequestProcessor;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock collection filter provider
        /// </summary>
        private Mock<ICollectionFilterProvider> _mockCollectionFilterProvider;

        /// <summary>
        /// The mock feature access provider
        /// </summary>
        private Mock<IFeatureAccessProvider> _mockFeatureAccessProvider;

        /// <summary>
        /// The mock document annotation highlighted text provider
        /// </summary>
        private Mock<IDocumentAnnotationHighlightedTextProvider> _mockDocumentAnnotationHighlightedTextProvider;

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
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockFeatureAccessProvider = new Mock<IFeatureAccessProvider>();
            _mockCollectionFilterProvider = new Mock<ICollectionFilterProvider>();
            _mockDocumentAnnotationHighlightedTextProvider = new Mock<IDocumentAnnotationHighlightedTextProvider>();
            _navigationRequestProcessor = new NavigationRequestProcessor(subSiteCode, new NavigationSelectionParser(subSiteCode, _mockAppUserRepository.Object, _mockCollectionFilterProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            }
                , _mockCollectionFilterProvider.Object, _mockFeatureAccessProvider.Object, _mockDocumentAnnotationHighlightedTextProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _target = new SourceListFilterGenerator(subSiteCode, _navigationRequestProcessor)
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
        /// Scenario: Test method for "Generate".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GenerateTest()
        {
            //Arrange
            var request = new SourceListRequest
            {
                StartOffset = 0,
                SearchText = "recht",
                SearchTextIndex = 0,
                SortBy = SourceSortOrder.PublicationDate,
                UserId = 114907
            };
            request.NavigationFilters.AddRange(new List<string>
            {
                "Publisher:Kluwer",
                "Source_HF:0|500_Naslagwerken$$0|600_Boeken"
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockCollectionFilterProvider.Setup(x => x.GenerateFacetQueryFilter(It.IsAny<int>(), It.IsAny<ICollection<long>>())).Returns(GetSolrFacetQuery());

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.AreEqual(4, actual.Count);
            Assert.AreEqual(2, _target.NavigationBreadcrumb.Count);
            Assert.AreEqual(5, _target.Facets.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Generate" with null.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GenerateWithNullTest()
        {
            //Act
            var actual = _target.Generate(null);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(0, _target.NavigationBreadcrumb.Count);
            Assert.AreEqual(0, _target.Facets.Count);
        }

        /// <summary>
        /// Scenario: Test "Generate" method for not logged in user.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GenerateForNotLoggedInUserTest()
        {
            //Arrange
            var request = new SourceListRequest
            {
                StartOffset = 0,
                SearchText = "recht",
                SearchTextIndex = 0,
                SortBy = SourceSortOrder.PublicationDate
            };
            request.NavigationFilters.AddRange(new List<string>
            {
                "Publisher:Kluwer",
                "Source_HF:0|500_Naslagwerken$$0|600_Boeken"
            });
            _mockCollectionFilterProvider.Setup(x => x.GenerateFacetQueryFilter(It.IsAny<int>(), It.IsAny<ICollection<long>>())).Returns(GetSolrFacetQuery());

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "Generate" method for advance search source list.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GenerateForAdvanceSearchSourceListTest()
        {
            //Arrange
            var request = new SourceListRequest
            {
                UserId = 1,
                IsAdvanceSearchPageCall = true,
                IncludeCatalog = false,
                IncludeLibraryBook = false
            };
            _mockCollectionFilterProvider.Setup(x => x.GenerateFacetQueryFilter(It.IsAny<int>(), It.IsAny<ICollection<long>>())).Returns<ICollection<ISolrFacet>>(null);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the solr facet queries.
        /// </summary>
        /// <returns>Returns solr queries.</returns>
        private static ICollection<ISolrFacet> GetSolrFacetQuery()
        {
            var documents = new[] { "145236", "145237" };
            var sourceFacetQuery = new SolrFacetQuery(new SolrMultipleValueFieldQuery(SearchIndex.Id, documents) { Operator = QueryOperator.Or }, "SOURCE_COLLECTION|4803|LEGI-7348-Bookshelf");
            sourceFacetQuery.ExcludedTags.Add(SolrTag.FieldCollapsing);
            return new List<ISolrFacet> { sourceFacetQuery };
        }

        #endregion

    }
}