using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Source;
using LI.Model.BusinessModel.Source;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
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
    /// Source option provider test Class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SourceOptionProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target of interface SourceOptionProvider
        /// </summary>
        private ISourceOptionProvider _target;

        /// <summary>
        /// The solr index searcher
        /// </summary>
        private ISolrIndexSearcher _solrIndexSearcher;

        /// <summary>
        /// The mock fallback status provider
        /// </summary>
        private Mock<IFallbackStatusProvider> _mockFallbackStatusProvider;

        /// <summary>
        /// The mock source option unit of work
        /// </summary>
        private Mock<ISourceOptionUnitOfWork> _mockSourceOptionUnitOfWork;
        
        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockFallbackStatusProvider = new Mock<IFallbackStatusProvider>();
            _mockSourceOptionUnitOfWork = new Mock<ISourceOptionUnitOfWork>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _solrIndexSearcher = new SolrIndexSearcher(SubSiteCode.LegalIntelligence, MockSolrSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockFallbackStatusProvider.SetupAllProperties();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _target = new SourceOptionProvider(SubSiteCode.LegalIntelligence, _solrIndexSearcher, _mockAccessCodeFilterProvider.Object, _mockFallbackStatusProvider.Object, _mockSubSiteInformation.Object, _mockSourceOptionUnitOfWork.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockFallbackStatusProvider.SetupGet(x => x.Sources).Returns(new List<string>());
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
        /// Scenario: Test the action/method when user pass object as null for source options not found.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetSourceOptionNullTest()
        {
            //Act
            var actual = _target.GetSourceOption(null);

            //Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Scenario: Test the action/method for the source option request invalid display code.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetSourceOptionForInvalidDisplayCodeTest()
        {
            //Arrange
            _mockSourceOptionUnitOfWork.Setup(x => x.DossierRepository.GetDocumentsAddedInDossier(It.IsAny<int>(), It.IsAny<List<string>>())).Returns((DataSet)null);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns<SolrResult>(null);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockSourceOptionUnitOfWork.Setup(x => x.HomepageLibraryCatalogRepository.GetHomepageCatalogs(It.IsAny<int>())).Returns(HomepageCatalog);

            //Act
            var actual = _target.GetSourceOption(SourceOptionRequestInvalidDisplayCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.SourceOptionResponseMetadata.Count);
        }

        /// <summary>
        /// Scenario: Test the action/method for check show alert link is on.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourceOptionForShowAlertLinkTest()
        {
            //Arrange
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForShowAlertLink());
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockSourceOptionUnitOfWork.Setup(x => x.HomepageBronnenRepository.GetHomepageBronnen(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageSourceResponses);
            _mockSourceOptionUnitOfWork.Setup(x => x.DossierRepository.GetDocumentsAddedInDossier(It.IsAny<int>(), It.IsAny<List<string>>())).Returns((DataSet)null);
            _mockSourceOptionUnitOfWork.Setup(x => x.CompanyRepository.GetKluwerStatus(It.IsAny<int>())).Returns(true);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockSourceOptionUnitOfWork.Setup(x => x.HomepageLibraryCatalogRepository.GetHomepageCatalogs(It.IsAny<int>())).Returns(HomepageCatalog);
            const int expectedSourceId = 28;

            //Act
            var actual = _target.GetSourceOption(SourceOptionRequestShowAlertLink);

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreEqual(1, actual.SourceOptionResponseMetadata.Count);
            var response = actual.SourceOptionResponseMetadata.First();
            Assert.AreEqual("DAR", response.DisplayCode);
            Assert.AreEqual("123154", response.DocumentId);
            Assert.AreEqual(expectedSourceId, response.SourceId);
            Assert.AreEqual(false, response.IsBook);
            Assert.AreEqual(false, response.IsFallbackOn);
            Assert.AreEqual(true, response.ShowAlertLink);
            Assert.AreEqual(false, response.IsSourceOnHomepage);
            Assert.AreEqual(false, response.IsSourceInBookshelf);
            Assert.AreEqual(false, response.IsCatalogOnHomepage);
        }

        /// <summary>
        /// Scenario: Test the action/method for check fallback is on.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourceOptionForFallbackOnTest()
        {
            //Arrange
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForFallbackOn());
            _mockSourceOptionUnitOfWork.Setup(x => x.CompanyRepository.GetKluwerStatus(SourceOptionRequestFallbackOn.CompanyId)).Returns(true);
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(true);
            _mockSourceOptionUnitOfWork.Setup(x => x.HomepageBronnenRepository.GetHomepageBronnen(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageSourceResponses);
            _mockSourceOptionUnitOfWork.Setup(x => x.DossierRepository.GetDocumentsAddedInDossier(It.IsAny<int>(), It.IsAny<List<string>>())).Returns((DataSet)null);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockSourceOptionUnitOfWork.Setup(x => x.HomepageLibraryCatalogRepository.GetHomepageCatalogs(It.IsAny<int>())).Returns(HomepageCatalog);
            const int expectedSourceId = 433;

            //Act
            var actual = _target.GetSourceOption(SourceOptionRequestFallbackOn);

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreEqual(1, actual.SourceOptionResponseMetadata.Count);
            var response = actual.SourceOptionResponseMetadata.First();
            Assert.AreEqual("EHRC", response.DisplayCode);
            Assert.AreEqual("12618101", response.DocumentId);
            Assert.AreEqual(expectedSourceId, response.SourceId);
            Assert.AreEqual(false, response.IsBook);
            Assert.AreEqual(true, response.IsFallbackOn);
            Assert.AreEqual(true, response.ShowAlertLink);
            Assert.AreEqual(false, response.IsSourceOnHomepage);
            Assert.AreEqual(false, response.IsSourceInBookshelf);
            Assert.AreEqual(false, response.IsCatalogOnHomepage);
        }

        /// <summary>
        /// Scenario: Test the action/method for check book is on.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourceOptionForBookTest()
        {
            //Arrange
            _mockSourceOptionUnitOfWork.Setup(x => x.CompanyRepository.GetKluwerStatus(SourceOptionRequestForBook.CompanyId)).Returns(true);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForBook());
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(true);
            _mockSourceOptionUnitOfWork.Setup(x => x.HomepageBronnenRepository.GetHomepageBronnen(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageSourceResponses);
            _mockSourceOptionUnitOfWork.Setup(x => x.DossierRepository.GetDocumentsAddedInDossier(It.IsAny<int>(), It.IsAny<List<string>>())).Returns((DataSet)null);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockSourceOptionUnitOfWork.Setup(x => x.HomepageLibraryCatalogRepository.GetHomepageCatalogs(It.IsAny<int>())).Returns(HomepageCatalog);
            const int expectedSourceId = 2368;

            //Act
            var actual = _target.GetSourceOption(SourceOptionRequestForBook);

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreEqual(1, actual.SourceOptionResponseMetadata.Count);
            var response = actual.SourceOptionResponseMetadata.First();
            Assert.AreEqual("Compendium erfrecht", response.DisplayCode);
            Assert.AreEqual("20356730", response.DocumentId);
            Assert.AreEqual(expectedSourceId, response.SourceId);
            Assert.AreEqual(true, response.IsBook);
            Assert.AreEqual(true, response.IsFallbackOn);
            Assert.AreEqual(true, response.ShowAlertLink);
            Assert.AreEqual(true, response.IsSourceOnHomepage);
            Assert.AreEqual(false, response.IsSourceInBookshelf);
            Assert.AreEqual(false, response.IsCatalogOnHomepage);
        }

        /// <summary>
        /// Scenario: Test the action/method for all flag.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourceOptionTest()
        {
            //Arrange
            _mockSourceOptionUnitOfWork.Setup(x => x.CompanyRepository.GetKluwerStatus(SourceOptionRequest.CompanyId)).Returns(true);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData());
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockSourceOptionUnitOfWork.Setup(x => x.HomepageBronnenRepository.GetHomepageBronnen(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageSourceResponses);
            _mockSourceOptionUnitOfWork.Setup(x => x.DossierRepository.GetDocumentsAddedInDossier(It.IsAny<int>(), It.IsAny<List<string>>())).Returns((DataSet)null);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockSourceOptionUnitOfWork.Setup(x => x.HomepageLibraryCatalogRepository.GetHomepageCatalogs(It.IsAny<int>())).Returns(HomepageCatalog);
            const int expectedSourceId = 110;

            //Act
            var actual = _target.GetSourceOption(SourceOptionRequest);

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreEqual(1, actual.SourceOptionResponseMetadata.Count);
            var response = actual.SourceOptionResponseMetadata.First();
            Assert.AreEqual("Asser Serie", response.DisplayCode);
            Assert.AreEqual("12315153", response.DocumentId);
            Assert.AreEqual(expectedSourceId, response.SourceId);
            Assert.AreEqual(false, response.IsBook);
            Assert.AreEqual(false, response.IsFallbackOn);
            Assert.AreEqual(false, response.ShowAlertLink);
            Assert.AreEqual(true, response.IsSourceOnHomepage);
            Assert.AreEqual(false, response.IsSourceInBookshelf);
            _mockSourceOptionUnitOfWork.Setup(x => x.HomepageLibraryCatalogRepository.GetHomepageCatalogs(It.IsAny<int>())).Returns(HomepageCatalog);
        }

        /// <summary>
        /// Scenario: Test the action/method for check show alert link is on for digibieb source.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourceOptionShowAlertLinkForDigibiebSourceTest()
        {
            //Arrange
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataShowAlertLinkForDigibiebSource());
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockSourceOptionUnitOfWork.Setup(x => x.HomepageBronnenRepository.GetHomepageBronnen(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageSourceResponses);
            _mockSourceOptionUnitOfWork.Setup(x => x.DossierRepository.GetDocumentsAddedInDossier(It.IsAny<int>(), It.IsAny<List<string>>())).Returns((DataSet)null);
            _mockSourceOptionUnitOfWork.Setup(x => x.DocumentBookmarkRepository.GetBookmarkCount(It.IsAny<int>(), It.IsAny<int>())).Returns(5);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockSourceOptionUnitOfWork.Setup(x => x.CompanyRepository.GetKluwerStatus(It.IsAny<int>())).Returns(true);
            _mockSourceOptionUnitOfWork.Setup(x => x.HomepageLibraryCatalogRepository.GetHomepageCatalogs(It.IsAny<int>())).Returns(HomepageCatalog);
            const int expectedSourceId = 28;

            //Act
            var actual = _target.GetSourceOption(SourceOptionRequestShowAlertLink);

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreEqual(1, actual.SourceOptionResponseMetadata.Count);
            var response = actual.SourceOptionResponseMetadata.First();
            Assert.AreEqual("DAR", response.DisplayCode);
            Assert.AreEqual("123154", response.DocumentId);
            Assert.AreEqual(expectedSourceId, response.SourceId);
            Assert.AreEqual(false, response.IsBook);
            Assert.AreEqual(false, response.IsFallbackOn);
            Assert.AreEqual(true, response.ShowAlertLink);
            Assert.AreEqual(false, response.IsSourceOnHomepage);
            Assert.AreEqual(false, response.IsSourceInBookshelf);
            Assert.AreEqual(true, response.HasBookmark);
        }

        /// <summary>
        /// Scenario: Test the action/method for check show alert link is on for digibieb source without bookmark.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourceOptionShowAlertLinkForDigibiebSourceWithoutBookmarkTest()
        {
            //Arrange
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataShowAlertLinkForDigibiebSource());
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockSourceOptionUnitOfWork.Setup(x => x.HomepageBronnenRepository.GetHomepageBronnen(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageSourceResponses);
            _mockSourceOptionUnitOfWork.Setup(x => x.DossierRepository.GetDocumentsAddedInDossier(It.IsAny<int>(), It.IsAny<List<string>>())).Returns((DataSet)null);
            _mockSourceOptionUnitOfWork.Setup(x => x.DocumentBookmarkRepository.GetBookmarkCount(It.IsAny<int>(), It.IsAny<int>())).Returns(null);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockSourceOptionUnitOfWork.Setup(x => x.CompanyRepository.GetKluwerStatus(It.IsAny<int>())).Returns(true);
            _mockSourceOptionUnitOfWork.Setup(x => x.HomepageLibraryCatalogRepository.GetHomepageCatalogs(It.IsAny<int>())).Returns(HomepageCatalog);
            const int expectedSourceId = 28;

            //Act
            var actual = _target.GetSourceOption(SourceOptionRequestShowAlertLink);

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreEqual(1, actual.SourceOptionResponseMetadata.Count);
            var response = actual.SourceOptionResponseMetadata.First();
            Assert.AreEqual("DAR", response.DisplayCode);
            Assert.AreEqual("123154", response.DocumentId);
            Assert.AreEqual(expectedSourceId, response.SourceId);
            Assert.AreEqual(false, response.IsBook);
            Assert.AreEqual(false, response.IsFallbackOn);
            Assert.AreEqual(true, response.ShowAlertLink);
            Assert.AreEqual(false, response.IsSourceOnHomepage);
            Assert.AreEqual(false, response.IsSourceInBookshelf);
            Assert.AreEqual(false, response.HasBookmark);
        }

        /// <summary>
        /// Gets .
        /// Scenario: Test the action/method for check the source is on book shelf for show filled book star.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourceOptionForIsSourceInBookshelfTest()
        {
            //Arrange
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForBook());
            _mockSourceOptionUnitOfWork.Setup(x => x.CompanyRepository.GetKluwerStatus(SourceOptionRequestForBook.CompanyId)).Returns(true);
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(true);
            _mockSourceOptionUnitOfWork.Setup(x => x.HomepageBronnenRepository.GetHomepageBronnen(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageSourceResponses);
            _mockSourceOptionUnitOfWork.Setup(x => x.DossierRepository.GetDocumentsAddedInDossier(It.IsAny<int>(), It.IsAny<List<string>>())).Returns(RelatedDossierDocuments);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockSourceOptionUnitOfWork.Setup(x => x.HomepageLibraryCatalogRepository.GetHomepageCatalogs(It.IsAny<int>())).Returns(HomepageCatalog);
            const int expectedSourceId = 2368;

            //Act
            var actual = _target.GetSourceOption(SourceOptionRequestForBook);

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreEqual(1, actual.SourceOptionResponseMetadata.Count);
            var response = actual.SourceOptionResponseMetadata.First();
            Assert.AreEqual("Compendium erfrecht", response.DisplayCode);
            Assert.AreEqual("20356730", response.DocumentId);
            Assert.AreEqual(expectedSourceId, response.SourceId);
            Assert.AreEqual(true, response.IsBook);
            Assert.AreEqual(true, response.IsFallbackOn);
            Assert.AreEqual(true, response.ShowAlertLink);
            Assert.AreEqual(true, response.IsSourceOnHomepage);
            Assert.AreEqual(true, response.IsSourceInBookshelf);
        }

        /// <summary>
        /// Scenario: Test the action/method for catalog document.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetSourceOptionForCatalogDocumentTest()
        {
            //Arrange
            var catalogDocumentRequest = new SourceOptionRequest {UserId = 114907};
            catalogDocumentRequest.SourceOptionRequestMetadata.Add(new SourceOptionRequestMetadata {DocumentId = "112524"});
            _mockSourceOptionUnitOfWork.Setup(x => x.DossierRepository.GetDocumentsAddedInDossier(It.IsAny<int>(), It.IsAny<List<string>>())).Returns(RelatedDossierDocuments);
            _mockSourceOptionUnitOfWork.Setup(x => x.HomepageLibraryCatalogRepository.GetHomepageCatalogs(It.IsAny<int>())).Returns(HomepageCatalog);

            //Act
            var actual = _target.GetSourceOption(catalogDocumentRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.SourceOptionResponseMetadata.Count);
            Assert.IsNotNull(actual.SourceOptionResponseMetadata.FirstOrDefault());
            Assert.AreEqual("112524",actual.SourceOptionResponseMetadata.First().DocumentId);
            Assert.IsTrue(actual.SourceOptionResponseMetadata.First().IsSourceInBookshelf);
            Assert.IsTrue(actual.SourceOptionResponseMetadata.First().IsCatalogOnHomepage);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the source option request show alert link.
        /// </summary>
        /// <value>
        /// The source option request show alert link.
        /// </value>
        private static SourceOptionRequest SourceOptionRequestShowAlertLink
        {
            get
            {
                var sourceOptionRequest = new SourceOptionRequest
                {
                    CompanyId = 2,
                    UserId = 1111
                };
                sourceOptionRequest.SourceOptionRequestMetadata.AddRange(new List<SourceOptionRequestMetadata>
                {
                    new SourceOptionRequestMetadata {DisplayCode = "DAR" ,DocumentId = "123154" }
                });
                return sourceOptionRequest;
            }
        }

        /// <summary>
        /// Results the test data for show alert link.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestDataForShowAlertLink()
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
                            new DocumentField(SearchIndex.SourceId, 28),
                            new DocumentField(SearchIndex.Id, "123154"),
                            new DocumentField(SearchIndex.TitleText, "Dossier Arbeid & Recht (DAR)"),
                            new DocumentField(SearchIndex.Source, new[] {"DAR"}),
                            new DocumentField(SearchIndex.Publisher, "Ars Aequi"),
                            new DocumentField(SearchIndex.SourceType, "JOURNAL"),
                            new DocumentField(SearchIndex.IssueNumber, "AA/2013/000013"),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2013, 12, 20, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.Url, "/search?fq=Source_HF:1|200_Tijdschriften|250_AA")
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Gets the source option request fallback on.
        /// </summary>
        /// <value>
        /// The source option request fallback on.
        /// </value>
        private static SourceOptionRequest SourceOptionRequestFallbackOn
        {
            get
            {
                var sourceOptionRequest = new SourceOptionRequest
                {
                    UserId = 1,
                    CompanyId = 2
                };
                sourceOptionRequest.SourceOptionRequestMetadata.AddRange(new List<SourceOptionRequestMetadata>
                {
                    new SourceOptionRequestMetadata {DisplayCode = "EHRC" ,DocumentId = "12618101" }
                });
                return sourceOptionRequest;
            }
        }

        /// <summary>
        /// Results the test data for fallback on.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestDataForFallbackOn()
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
                            new DocumentField(SearchIndex.SourceId, 433),
                            new DocumentField(SearchIndex.Id, "12618101"),
                            new DocumentField(SearchIndex.TitleText, "Eur. Human Rights Cases"),
                            new DocumentField(SearchIndex.Source, new[] {"EHRC"}),
                            new DocumentField(SearchIndex.Publisher, "SDU"),
                            new DocumentField(SearchIndex.SourceType, "JOURNAL"),
                            new DocumentField(SearchIndex.IssueNumber, "EHRC/2018/000008"),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2018, 07, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.Url, "/search?fq=Source_HF%3A1%7C200_Tijdschriften%7C250_EHRC")
                        }
                    }
                }
            };
        }

        
        /// <summary>
        /// Gets the source option request for book.
        /// </summary>
        /// <value>
        /// The source option request for book.
        /// </value>
        private static SourceOptionRequest SourceOptionRequestForBook
        {
            get
            {
                var sourceOptionRequest = new SourceOptionRequest
                {
                    UserId = 1,
                    CompanyId = 2
                };
                sourceOptionRequest.SourceOptionRequestMetadata.AddRange(new List<SourceOptionRequestMetadata>
                {
                    new SourceOptionRequestMetadata {DisplayCode = "Compendium erfrecht" ,DocumentId = "20356730" }
                });
                return sourceOptionRequest;
            }
        }

        /// <summary>
        /// Results the test data for book.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestDataForBook()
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
                            new DocumentField(SearchIndex.Id, "20356730"),
                            new DocumentField(SearchIndex.SourceId, 2368),
                            new DocumentField(SearchIndex.TitleText, "Compendium erfrecht"),
                            new DocumentField(SearchIndex.Source, new[] {"Compendium erfrecht"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.SourceType, "BOOK_KIOSK"),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2018, 07, 25, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.Url, "/search?fq=Source_HF%3A1%7C550_Boeken%7C250_Compendium%20erfrecht")
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Gets the source option request.
        /// </summary>
        /// <value>
        /// The source option request.
        /// </value>
        private static SourceOptionRequest SourceOptionRequest
        {
            get
            {
                var sourceOptionRequest = new SourceOptionRequest
                {
                    UserId = 1,
                    CompanyId = 2
                };
                sourceOptionRequest.SourceOptionRequestMetadata.AddRange(new List<SourceOptionRequestMetadata>
                {
                    new SourceOptionRequestMetadata {DisplayCode = "Asser Serie" ,DocumentId = "12315153" }
                });
                return sourceOptionRequest;
            }
        }

        /// <summary>
        /// Results the test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestData()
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
                            new DocumentField(SearchIndex.SourceId, 110),
                            new DocumentField(SearchIndex.Id, "12315153"),
                            new DocumentField(SearchIndex.TitleText, "Asser Serie"),
                            new DocumentField(SearchIndex.Source, new[] {"Asser Serie"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.SourceType, "NOT_INDEXED"),
                            new DocumentField(SearchIndex.Url, "/sources?fq=Source_HF:2|600_Boeken|250_Asser Serie|*"),
                            new DocumentField(SearchIndex.IssueNumber, "AA/2013/000013"),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2013, 12, 20, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Gets the source option request invalid display code.
        /// </summary>
        /// <value>
        /// The source option request invalid display code.
        /// </value>
        private static SourceOptionRequest SourceOptionRequestInvalidDisplayCode
        {
            get
            {
                var sourceOptionRequest = new SourceOptionRequest
                {
                    UserId = 1,
                    CompanyId = 2
                };
                sourceOptionRequest.SourceOptionRequestMetadata.AddRange(new List<SourceOptionRequestMetadata>
                {
                    new SourceOptionRequestMetadata
                    {
                        DocumentId = "01",DisplayCode ="MYTEST"
                    }
                });
                return sourceOptionRequest;
            }
        }

        /// <summary>
        /// Gets the homepage source responses.
        /// </summary>
        /// <value>
        /// The homepage source responses.
        /// </value>
        private static List<HomepageBronnenDTO> HomepageSourceResponses
        {
            get
            {
                const string modifyDate = "10/04/2016";
                return new List<HomepageBronnenDTO>
                    {
                        new HomepageBronnenDTO{TitleId = 110,IsPinned = true,ModifiedDate = Convert.ToDateTime(modifyDate, CultureInfo.InvariantCulture),IsDeleted = false},
                        new HomepageBronnenDTO{TitleId = 2368,IsPinned = true,ModifiedDate = Convert.ToDateTime(modifyDate, CultureInfo.InvariantCulture) } ,
                        new HomepageBronnenDTO{TitleId = 28,IsPinned = false,ModifiedDate = Convert.ToDateTime(modifyDate, CultureInfo.InvariantCulture) }
                    };
            }
        }

        /// <summary>
        /// Results the test data show alert link for digibieb source.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestDataShowAlertLinkForDigibiebSource()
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
                            new DocumentField(SearchIndex.SourceId, 28),
                            new DocumentField(SearchIndex.Id, "123154"),
                            new DocumentField(SearchIndex.TitleText, "Dossier Arbeid & Recht (DAR)"),
                            new DocumentField(SearchIndex.Source, new[] {"DAR"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.SourceType, "DIGIBIEB"),
                            new DocumentField(SearchIndex.IssueNumber, "AA/2013/000013"),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2013, 12, 20, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/documents/digibieb/Kluwer/9789013145939_De%20agentuurovereenkomst_2017.pdf")
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Gets the Related dossier documents.
        /// </summary>
        /// <returns>
        /// Returns related dossier documents of a particular user.
        /// </returns>
        private static DataSet RelatedDossierDocuments
        {
            get
            {
                var relatedDossier = new DataSet("RelatedDossierDocuments") { Locale = CultureInfo.InvariantCulture };
                var dossier = new DataTable("DocumentAddedInDossier") { Locale = CultureInfo.InvariantCulture };
                dossier.Columns.Add("DocumentID", typeof(string));
                var row = dossier.NewRow();
                row["DocumentID"] = "20356730";
                dossier.Rows.Add(row);
                row = dossier.NewRow();
                row["DocumentID"] = "112524";
                dossier.Rows.Add(row);
                relatedDossier.Tables.Add(dossier);

                return relatedDossier;

            }
        }

        /// <summary>
        /// Gets the homepage catalog.
        /// </summary>
        /// <value>
        /// The homepage catalog.
        /// </value>
        private static ICollection<HomepageLibraryCatalogDTO> HomepageCatalog => new List<HomepageLibraryCatalogDTO>
        {
            new HomepageLibraryCatalogDTO
            {
                DocumentId = "112524",
                IsDeleted = true,
                IsPinned = true
            }
        };

        #endregion
    }
}
