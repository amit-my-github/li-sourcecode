using LI.BusinessLayer.Library;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Repository.Library;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Library
{
    /// <summary>
    /// Library catalog document identifier updater test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LibraryCatalogDocumentIdUpdaterTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryCatalogDocumentIdUpdater _target;

        /// <summary>
        /// The mock library catalog repository
        /// </summary>
        private Mock<ILibraryCatalogRepository> _mockLibraryCatalogRepository;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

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
            _mockLibraryCatalogRepository = new Mock<ILibraryCatalogRepository>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _target = new LibraryCatalogDocumentIdUpdater(SubSiteCode.LegalIntelligence, _mockLibraryCatalogRepository.Object, _mockSolrSearcher.Object)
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
        /// Scenario: Test method to update library catalog document ids.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void UpdateLibraryCatalogDocumentIdsTest()
        {
            //Arrange
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalogIds(It.IsAny<int>())).Returns(new List<long> { 101, 102, 103 });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);
            _mockLibraryCatalogRepository.Setup(x => x.UpdateLibraryCatalogDocumentId(It.IsAny<long>(), It.IsAny<string>())).Verifiable();
            _mockLibraryCatalogRepository.Setup(x => x.GetCatalogIdsForUnprocessedCatalogs(It.IsAny<int>())).Returns(new List<long> { 103 });
            _mockLibraryCatalogRepository.Setup(x => x.DeleteUnprocessedCatalogDocuments(It.IsAny<ICollection<long>>())).Verifiable();

            //Act
            var actual = _target.UpdateLibraryCatalogDocumentIds(1);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockLibraryCatalogRepository.Verify(x => x.GetCompanyIdsForUnprocessedCatalogs(), Times.Never);
            _mockLibraryCatalogRepository.Verify(x => x.GetLibraryCatalogIds(It.IsAny<int>()), Times.Once());
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once());
            _mockLibraryCatalogRepository.Verify(x => x.UpdateLibraryCatalogDocumentId(It.IsAny<long>(), It.IsAny<string>()), Times.Exactly(2));
            _mockLibraryCatalogRepository.Verify(x => x.GetCatalogIdsForUnprocessedCatalogs(It.IsAny<int>()), Times.Once);
            _mockLibraryCatalogRepository.Verify(x => x.DeleteUnprocessedCatalogDocuments(It.IsAny<ICollection<long>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to update library catalog document ids when company id parameter is not passed.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void UpdateLibraryCatalogDocumentIdsWithoutCompanyParameterTest()
        {
            //Arrange
            _mockLibraryCatalogRepository.Setup(x => x.GetCompanyIdsForUnprocessedCatalogs()).Returns(new List<int> { 1, 2 });
            _mockLibraryCatalogRepository.SetupSequence(x => x.GetLibraryCatalogIds(It.IsAny<int>())).Returns(new List<long> { 101, 102 }).Returns(new List<long> { 103 });
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult).Returns((SolrResult)null);
            _mockLibraryCatalogRepository.Setup(x => x.UpdateLibraryCatalogDocumentId(It.IsAny<long>(), It.IsAny<string>())).Verifiable();
            _mockLibraryCatalogRepository.Setup(x => x.GetCatalogIdsForUnprocessedCatalogs(It.IsAny<int>())).Returns(new List<long> { 103 });
            _mockLibraryCatalogRepository.Setup(x => x.DeleteUnprocessedCatalogDocuments(It.IsAny<ICollection<long>>())).Verifiable();

            //Act
            var actual = _target.UpdateLibraryCatalogDocumentIds(0);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockLibraryCatalogRepository.Verify(x => x.GetCompanyIdsForUnprocessedCatalogs(), Times.Once);
            _mockLibraryCatalogRepository.Verify(x => x.GetLibraryCatalogIds(It.IsAny<int>()), Times.Exactly(2));
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Exactly(2));
            _mockLibraryCatalogRepository.Verify(x => x.UpdateLibraryCatalogDocumentId(It.IsAny<long>(), It.IsAny<string>()), Times.Exactly(2));
            _mockLibraryCatalogRepository.Verify(x => x.GetCatalogIdsForUnprocessedCatalogs(It.IsAny<int>()), Times.Exactly(2));
            _mockLibraryCatalogRepository.Verify(x => x.DeleteUnprocessedCatalogDocuments(It.IsAny<ICollection<long>>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test method to update library catalog document ids when no company found.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void UpdateLibraryCatalogDocumentIdsWhenNoCompanyFoundTest()
        {
            //Arrange
            _mockLibraryCatalogRepository.Setup(x => x.GetCompanyIdsForUnprocessedCatalogs()).Returns(new List<int>());

            //Act
            var actual = _target.UpdateLibraryCatalogDocumentIds(0);

            //Assert
            Assert.AreEqual(ResponseStatus.NoDataFound, actual);
            _mockLibraryCatalogRepository.Verify(x => x.GetCompanyIdsForUnprocessedCatalogs(), Times.Once);
            _mockLibraryCatalogRepository.Verify(x => x.GetLibraryCatalogIds(It.IsAny<int>()), Times.Never());
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never());
            _mockLibraryCatalogRepository.Verify(x => x.UpdateLibraryCatalogDocumentId(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
            _mockLibraryCatalogRepository.Verify(x => x.GetCatalogIdsForUnprocessedCatalogs(It.IsAny<int>()), Times.Never);
            _mockLibraryCatalogRepository.Verify(x => x.DeleteUnprocessedCatalogDocuments(It.IsAny<ICollection<long>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to update library catalog document ids when no document found.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void UpdateLibraryCatalogDocumentIdsWhenNoDocumentFoundTest()
        {
            //Arrange
            _mockLibraryCatalogRepository.Setup(x => x.GetCompanyIdsForUnprocessedCatalogs()).Returns(new List<int> { 1 });
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalogIds(It.IsAny<int>())).Returns(new List<long>());

            //Act
            var actual = _target.UpdateLibraryCatalogDocumentIds(0);

            //Assert
            Assert.AreEqual(ResponseStatus.NoDataFound, actual);
            _mockLibraryCatalogRepository.Verify(x => x.GetCompanyIdsForUnprocessedCatalogs(), Times.Once);
            _mockLibraryCatalogRepository.Verify(x => x.GetLibraryCatalogIds(It.IsAny<int>()), Times.Once());
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never());
            _mockLibraryCatalogRepository.Verify(x => x.UpdateLibraryCatalogDocumentId(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
            _mockLibraryCatalogRepository.Verify(x => x.GetCatalogIdsForUnprocessedCatalogs(It.IsAny<int>()), Times.Never);
            _mockLibraryCatalogRepository.Verify(x => x.DeleteUnprocessedCatalogDocuments(It.IsAny<ICollection<long>>()), Times.Never);
        }

        #endregion

        #region Test Data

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
                    NumberFound = 2,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "1"),
                                new DocumentField(SearchIndex.Url, "https://test.legalintelligence.com/catalogs/101")
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "2"),
                                new DocumentField(SearchIndex.Url, "https://test.legalintelligence.com/catalogs/102")
                            }
                        }
                    }
                };
            }
        }

        #endregion
    }
}