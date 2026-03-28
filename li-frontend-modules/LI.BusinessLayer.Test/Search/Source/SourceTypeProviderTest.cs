using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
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
    /// Source type provider test class
    /// </summary>
    [TestClass]
    public class SourceTypeProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISourceTypeProvider _target;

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
        /// The mock source provider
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
            _target = new SourceTypeProvider(subSiteCode, _resultParser, _solrIndexSearcher, _mockAccessCodeFilterProvider.Object, _mockSubSiteInformation.Object, _mockAppUserRepository.Object)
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
        /// Scenario: Test method for "GetSourceTypes".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetSourceTypesTest()
        {
            //Arrange
            var request = new SourceCategoryRequest
            {
                UserId = 11109
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SourceTypeResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2 });

            //Act
            var actual = _target.GetSourceTypes(request);

            //Assert
            Assert.AreEqual(3, actual.Navigation.Count);
        }

        /// <summary>
        /// Scenario: Test method for "GetSourceTypes" with DutchBelgium.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetSourceTypesWithDutchBelgiumTest()
        {
            //Arrange
            var request = new SourceCategoryRequest
            {
                UserId = 11109
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SourceTypeResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2 });

            //Act
            _target.UiCultureCode = CultureCode.DutchBelgium;
            var actual = _target.GetSourceTypes(request);
            _target.UiCultureCode = CultureCode.DutchNetherlands;

            //Assert
            Assert.AreEqual(3, actual.Navigation.Count);
        }

        /// <summary>
        /// Scenario: Test method for "GetSourceTypes" for selected company
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetSourceTypesForSelectedCompanyAccessTest()
        {
            //Arrange
            var request = new SourceCategoryRequest
            {
                UserId = 11109,
                CompanyId = 1,
                IsCompanyAccessRequested = true,
                SubSiteId = 1
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SourceTypeResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByCompany(It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(new SiteInformationDTO { Code = SubSiteCode.LegalIntelligence });

            //Act
            var actual = _target.GetSourceTypes(request);

            //Assert
            Assert.AreEqual(3, actual.Navigation.Count);
        }

        /// <summary>
        /// Scenario: Test method for "GetSourceTypes" for zero result
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetSourceTypesForZeroResultTest()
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
            var actual = _target.GetSourceTypes(request);

            //Assert
            Assert.IsNull(actual.Navigation);
        }

        /// <summary>
        /// Scenario: Test method for verifying the sourceType
        /// Expectation: Result should be true for source type book. 
        ///</summary>
        [TestMethod]
        public void IsSourceTypeBookTest()
        {
            //Arrange
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Result);

            //Act
            var actual = _target.IsBook("Samenlevingsverbanden in de inkomstenbelasting en de schenk- en erfbelasting");

            //Assert
            Assert.AreEqual(true, actual);
        }
        /// <summary>
        /// Scenario: Test method for verifying the sourceType
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void SourceTypeTest()
        {
            //Arrange
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);

            //Act
            var actual = _target.IsBook("Samenlevingsverbanden in de inkomstenbelasting en de schenk- en erfbelasting");

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetSourceTypesForNullRequestTest()
        {
            //Act
            var actual = _target.GetSourceTypes(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to get source types from documents including catalogs and not library books.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetSourceTypesWithCatalogAndNotLibraryBooksTest()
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
            }).Returns(SourceTypeResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2 });

            //Act
            var actual = _target.GetSourceTypes(request);

            //Assert
            Assert.AreEqual(3, actual.Navigation.Count);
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
        /// Scenario: Test method to get source types from documents including library books and not catalogs.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetSourceTypesWithNotCatalogAndLibraryBooksTest()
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
            }).Returns(SourceTypeResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2 });

            //Act
            var actual = _target.GetSourceTypes(request);

            //Assert
            Assert.AreEqual(3, actual.Navigation.Count);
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
        /// Scenario: Test method to get source types from documents including library books and catalogs.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetSourceTypesWithCatalogAndLibraryBooksTest()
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
            }).Returns(SourceTypeResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2 });

            //Act
            var actual = _target.GetSourceTypes(request);

            //Assert
            Assert.AreEqual(3, actual.Navigation.Count);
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

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be false. 
        /// </summary>
        [TestMethod]
        public void IsSourceTypeBookForNullRequestTest()
        {
            //Act
            var actual = _target.IsBook(null);

            //Assert
            Assert.AreEqual(false, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Source type result test data.
        /// </summary>
        /// <returns>
        /// Returns SourceTypes
        /// </returns>
        public static SolrResult SourceTypeResultTestData()
        {
            return new SolrResult
            {
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        "Source_HF",
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("0|500_Naslagwerken", 200),
                            new KeyValuePair<string, int>("0|200_Tijdschriften", 150),
                            new KeyValuePair<string, int>("0|600_Boeken", 150)
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Documents the detail.
        /// </summary>
        /// <returns>
        /// Returns Document detail
        /// </returns>
        public static SolrResult Result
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
                                new DocumentField(SearchIndex.SourceType, SourceType.BookKiosk)
                            }
                        }
                    }
                };
            }
        }

        #endregion
    }
}
