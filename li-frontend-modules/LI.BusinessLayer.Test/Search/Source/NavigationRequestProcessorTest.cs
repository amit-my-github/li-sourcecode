using LI.BusinessLayer.Document.HighlightedAnnotation;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.SolrClient.Query;
using LI.SolrClient.Search.Facet;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Search.Source
{
    /// <summary>
    /// Navigation request processor test class
    /// </summary>
    [TestClass]
    public class NavigationRequestProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INavigationRequestProcessor _target;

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
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCollectionFilterProvider = new Mock<ICollectionFilterProvider>();
            _mockFeatureAccessProvider = new Mock<IFeatureAccessProvider>();
            _mockDocumentAnnotationHighlightedTextProvider = new Mock<IDocumentAnnotationHighlightedTextProvider>();
            _target = new NavigationRequestProcessor("LI", new NavigationSelectionParser("LI", _mockAppUserRepository.Object, _mockCollectionFilterProvider.Object), _mockCollectionFilterProvider.Object, _mockFeatureAccessProvider.Object, _mockDocumentAnnotationHighlightedTextProvider.Object)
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
        /// Scenario: Test method for "Process".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ProcessTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            //Act
            _target.Process();

            //Assert
            Assert.AreEqual(0, _target.Filters.Count);
            Assert.AreEqual(0, _target.Breadcrumb.Count);
            Assert.AreEqual(4, _target.Facets.Count);

            Assert.AreEqual(SearchIndex.LawArea, ((SolrFacetField)((List<ISolrFacet>)_target.Facets)[0]).Field);
            Assert.AreEqual(SearchIndex.SourceHf, ((SolrFacetField)((List<ISolrFacet>)_target.Facets)[1]).Field);
            Assert.AreEqual(SearchIndex.Publisher, ((SolrFacetField)((List<ISolrFacet>)_target.Facets)[2]).Field);
            Assert.AreEqual(1, ((SolrFacetField)((List<ISolrFacet>)_target.Facets)[1]).Prefix.Count);
            Assert.AreEqual(true, ((SolrFacetField)((List<ISolrFacet>)_target.Facets)[1]).Prefix.Contains("0|"));
        }

        /// <summary>
        /// Scenario: Test method for "Process" with source highlight annotation test.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ProcessWithSourceHighlightAnnotationTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockCollectionFilterProvider.Setup(x => x.GenerateFacetQueryFilter(It.IsAny<int>(), It.IsAny<ICollection<long>>())).Returns(GetSolrFacetQuery());
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(It.IsAny<int>(), It.IsAny<string>())).Returns(true);
            _mockDocumentAnnotationHighlightedTextProvider.Setup(x => x.GetSourceIdsByUserId(It.IsAny<int>())).Returns(SourceIds);
            _target.UserId = 114907;

            //Act
            _target.Process();

            //Assert
            Assert.AreEqual(0, _target.Filters.Count);
            Assert.AreEqual(0, _target.Breadcrumb.Count);
            Assert.AreEqual(13, _target.Facets.Count);
            Assert.AreEqual(SearchIndex.LawArea, ((SolrFacetField)((List<ISolrFacet>)_target.Facets)[0]).Field);
            Assert.AreEqual(SearchIndex.SourceHf, ((SolrFacetField)((List<ISolrFacet>)_target.Facets)[1]).Field);
            Assert.AreEqual(SearchIndex.Publisher, ((SolrFacetField)((List<ISolrFacet>)_target.Facets)[2]).Field);
            Assert.IsTrue(((SolrFacetQuery)((List<ISolrFacet>)_target.Facets)[5]).Key.Contains("SOURCE_HIGHLIGHT_ANNOTATION|"));
            Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, "{0}|{1}", CustomNavigations.SourceHighlightAnnotation, "10704"), ((SolrFacetQuery)((List<ISolrFacet>)_target.Facets)[5]).Key);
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

        /// <summary>
        /// Gets the source ids.
        /// </summary>
        /// <value>
        /// The source ids.
        /// </value>
        private static ICollection<int> SourceIds => new List<int> { 10704, 11018, 11165, 11639, 11658, 14424, 100173, 106809 };

        #endregion
    }
}
