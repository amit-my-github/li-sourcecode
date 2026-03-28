using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using IAppUserRepository = LI.Data.Repository.User.IAppUserRepository;

namespace LI.BusinessLayer.Test.Search.Source
{
    /// <summary>
    /// Law area provider test class
    /// </summary>
    [TestClass]
    public class LawAreaProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private BusinessLayer.Search.Source.ILawAreaProvider _target;

        /// <summary>
        /// The searcher
        /// </summary>
        private ISolrIndexSearcher _solrIndexSearcher;

        /// <summary>
        /// The result parser
        /// </summary>
        private IResultParser _resultParser;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock feature access provider
        /// </summary>
        private Mock<IFeatureAccessProvider> _mockFeatureAccessProvider;

        /// <summary>
        /// The mock source information provider
        /// </summary>
        private Mock<ISourceProvider> _mockSourceProvider;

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
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockFeatureAccessProvider = new Mock<IFeatureAccessProvider>();
            _mockSourceProvider = new Mock<ISourceProvider>();
            _solrIndexSearcher = new SolrIndexSearcher(subSiteCode, MockSolrSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _resultParser = new ResultParser(subSiteCode, new NavigationParser(subSiteCode, _mockAppUserRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            }, _mockFeatureAccessProvider.Object, _mockSourceProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _target = new BusinessLayer.Search.Source.LawAreaProvider(subSiteCode, _resultParser, _solrIndexSearcher, _mockAccessCodeFilterProvider.Object, _mockSubSiteInformation.Object, _mockAppUserRepository.Object)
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
        /// Scenario: Test method for "GetLawAreas".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetLawAreasTest()
        {
            //Arrange
            var request = new SourceCategoryRequest
            {
                UserId = 11109
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LawAreaResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2 });

            //Act
            var actual = _target.GetLawAreas(request);

            //Assert
            Assert.AreEqual(4, actual.Navigation.Count);
        }

        /// <summary>
        /// Scenario: Test method for "GetLawAreas" with DutchBelgium.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetLawAreasWithDutchBelgiumTest()
        {
            //Arrange
            var request = new SourceCategoryRequest
            {
                UserId = 11109
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LawAreaResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2 });

            //Act
            _target.UiCultureCode = CultureCode.DutchBelgium;
            var actual = _target.GetLawAreas(request);
            _target.UiCultureCode = CultureCode.DutchNetherlands;

            //Assert
            Assert.AreEqual(4, actual.Navigation.Count);
        }

        /// <summary>
        /// Scenario: Test method for "GetLawAreas" for selected company
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetLawAreasForSelectedCompanyAccessTest()
        {
            //Arrange
            var request = new SourceCategoryRequest
            {
                UserId = 11109,
                CompanyId = 1,
                IsCompanyAccessRequested = true,
                SubSiteId = 1
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LawAreaResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByCompany(It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(new SiteInformationDTO { Code = SubSiteCode.LegalIntelligence });

            //Act
            var actual = _target.GetLawAreas(request);

            //Assert
            Assert.AreEqual(4, actual.Navigation.Count);
        }

        /// <summary>
        /// Scenario: Test method for "GetLawAreas" for zero result
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetLawAreasForZeroResultTest()
        {
            //Arrange
            var request = new SourceCategoryRequest
            {
                UserId = 11109
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()));
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2 });

            //Act
            var actual = _target.GetLawAreas(request);

            //Assert
            Assert.IsNull(actual.Navigation);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetLawAreasForNullRequestTest()
        {
            //Act
            var actual = _target.GetLawAreas(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to get law areas from documents including catalogs and not library books.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetLawAreasWithCatalogAndNotLibraryBooksTest()
        {
            //Arrange
            var request = new SourceCategoryRequest
            {
                UserId = 11109,
                IncludeCatalog = true,
                PreventLibraryBook = true
            };
            QueryBuilder queryBuilder = null;
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder query) =>
            {
                queryBuilder = query;
            }).Returns(LawAreaResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2 });

            //Act
            var actual = _target.GetLawAreas(request);

            //Assert
            Assert.AreEqual(4, actual.Navigation.Count);
            Assert.IsNotNull(queryBuilder);
            var queries = queryBuilder.FilterQueries.ToList();
            Assert.AreEqual(3, queries.Count);
            var actualAccessCodeQuery = QuerySerializer.Serialize(queries.ElementAt(0));
            Assert.IsNotNull(actualAccessCodeQuery);
            Assert.AreEqual("AccessCode:(\"_FREE_\")", actualAccessCodeQuery);
            var actualDocumentVisibilityQuery = QuerySerializer.Serialize(queries.ElementAt(1));
            Assert.IsNotNull(actualDocumentVisibilityQuery);
            Assert.AreEqual("((DocumentVisibility:(\"SOURCE\") AND NOT SourceType:(\"INTERNAL\")) OR DocumentVisibility:(\"CATALOGUS\"))", actualDocumentVisibilityQuery);
            var actualLibraryBooksExcludeQuery = QuerySerializer.Serialize(queries.ElementAt(2));
            Assert.IsNotNull(actualLibraryBooksExcludeQuery);
            Assert.AreEqual("NOT SourceType:(\"DIGIBIEB\")", actualLibraryBooksExcludeQuery);
        }

        /// <summary>
        /// Scenario: Test method to get law areas from documents including library books and not catalogs.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetLawAreasWithNotCatalogAndLibraryBooksTest()
        {
            //Arrange
            var request = new SourceCategoryRequest
            {
                UserId = 11109,
                IncludeCatalog = false,
                PreventLibraryBook = false
            };
            QueryBuilder queryBuilder = null;
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder query) =>
            {
                queryBuilder = query;
            }).Returns(LawAreaResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2 });

            //Act
            var actual = _target.GetLawAreas(request);

            //Assert
            Assert.AreEqual(4, actual.Navigation.Count);
            Assert.IsNotNull(queryBuilder);
            var queries = queryBuilder.FilterQueries.ToList();
            Assert.AreEqual(3, queries.Count);
            var actualAccessCodeQuery = QuerySerializer.Serialize(queries.ElementAt(0));
            Assert.IsNotNull(actualAccessCodeQuery);
            Assert.AreEqual("AccessCode:(\"_FREE_\")", actualAccessCodeQuery);
            var actualDocumentVisibilityQuery = QuerySerializer.Serialize(queries.ElementAt(1));
            Assert.IsNotNull(actualDocumentVisibilityQuery);
            Assert.AreEqual("DocumentVisibility:(\"SOURCE\")", actualDocumentVisibilityQuery);
            var actualExcludeSourceTypeQuery = QuerySerializer.Serialize(queries.ElementAt(2));
            Assert.IsNotNull(actualExcludeSourceTypeQuery);
            Assert.AreEqual("NOT SourceType:(\"INTERNAL\")", actualExcludeSourceTypeQuery);
        }

        /// <summary>
        /// Scenario: Test method to get law areas from documents including library books and catalogs.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetLawAreasWithCatalogAndLibraryBooksTest()
        {
            //Arrange
            var request = new SourceCategoryRequest
            {
                UserId = 11109,
                IncludeCatalog = true,
                PreventLibraryBook = false
            };
            QueryBuilder queryBuilder = null;
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder query) =>
            {
                queryBuilder = query;
            }).Returns(LawAreaResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2 });

            //Act
            var actual = _target.GetLawAreas(request);

            //Assert
            Assert.AreEqual(4, actual.Navigation.Count);
            Assert.IsNotNull(queryBuilder);
            var queries = queryBuilder.FilterQueries.ToList();
            Assert.AreEqual(2, queries.Count);
            var actualAccessCodeQuery = QuerySerializer.Serialize(queries.ElementAt(0));
            Assert.IsNotNull(actualAccessCodeQuery);
            Assert.AreEqual("AccessCode:(\"_FREE_\")", actualAccessCodeQuery);
            var actualDocumentVisibilityQuery = QuerySerializer.Serialize(queries.ElementAt(1));
            Assert.IsNotNull(actualDocumentVisibilityQuery);
            Assert.AreEqual("((DocumentVisibility:(\"SOURCE\") AND NOT SourceType:(\"INTERNAL\")) OR DocumentVisibility:(\"CATALOGUS\"))", actualDocumentVisibilityQuery);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Law area result test data.
        /// </summary>
        /// <returns>
        /// Returns Law areas
        /// </returns>
        public static SolrResult LawAreaResultTestData()
        {
            return new SolrResult
            {
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        "LawArea",
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("Arbeids/Sociaal Recht (o.m. BW 7.10)", 200),
                            new KeyValuePair<string, int>("Algemeen", 100),
                            new KeyValuePair<string, int>("Bouwrecht", 100),
                            new KeyValuePair<string, int>("Mededinging", 50)
                        }
                    }
                }
            };
        }

        #endregion

    }
}
