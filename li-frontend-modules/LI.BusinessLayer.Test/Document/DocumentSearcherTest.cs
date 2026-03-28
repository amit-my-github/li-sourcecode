using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Documents;
using LI.SolrClient.Configuration;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Document searcher test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class DocumentSearcherTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDocumentSearcher _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        /// <summary>
        /// The mock navigation request processor
        /// </summary>
        private Mock<INavigationRequestProcessor> _mockNavigationRequestProcessor;

        /// <summary>
        /// The mock content API publisher access repository
        /// </summary>
        private Mock<IContentApiPublisherAccessRepository> _mockContentApiPublisherAccessRepository;

        /// <summary>
        /// The mock document metadata repository
        /// </summary>
        private Mock<IDocumentMetadataRepository> _mockDocumentMetadataRepository;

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
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _mockAppUserRepository = new Mock<IAppUserRepository>().SetupAllProperties();
            _mockNavigationRequestProcessor = new Mock<INavigationRequestProcessor>();
            _mockContentApiPublisherAccessRepository = new Mock<IContentApiPublisherAccessRepository>();
            _mockDocumentMetadataRepository = new Mock<IDocumentMetadataRepository>();
            var documentSearcherUnitOfWork = new DocumentSearcherUnitOfWork(_mockAppUserRepository.Object, _mockContentApiPublisherAccessRepository.Object, _mockDocumentMetadataRepository.Object);
            _target = new DocumentSearcher(subSiteCode, _mockAccessCodeFilterProvider.Object, MockSolrSearcher.Object, _mockNavigationRequestProcessor.Object, documentSearcherUnitOfWork)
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
        /// Scenario: Get modified content with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetModifiedContentWithNullRequestTest()
        {
            //Act
            var actual = _target.GetModifiedContent(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Get modified content without user identifier.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetModifiedContentWithoutUserIdentifierTest()
        {
            //Arrange
            var request = GetSearchDocumentRequest();
            request.UserId = 0;

            //Act
            var actual = _target.GetModifiedContent(request);

            //Assert
            Assert.IsNull(actual);
            _mockContentApiPublisherAccessRepository.Verify(x => x.GetPublisherAccessByUserId(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Get modified content without publisher access.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetModifiedContentWithoutPublisherAccessTest()
        {
            //Arrange
            var request = GetSearchDocumentRequest();
            _mockContentApiPublisherAccessRepository.Setup(x => x.GetPublisherAccessByUserId(It.IsAny<int>())).Returns(new List<string>());

            //Act
            var actual = _target.GetModifiedContent(request);

            //Assert
            Assert.IsNull(actual);
            _mockContentApiPublisherAccessRepository.Verify(x => x.GetPublisherAccessByUserId(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Get modified content without from date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetModifiedContentWithoutFromDateTest()
        {
            //Arrange
            var request = GetSearchDocumentRequest();
            request.FromDate = DateTime.MinValue;
            _mockContentApiPublisherAccessRepository.Setup(x => x.GetPublisherAccessByUserId(It.IsAny<int>())).Returns(new List<string> { "Kluwer", "Bju", "Diversen" });

            //Act
            var actual = _target.GetModifiedContent(request);

            //Assert
            Assert.IsNull(actual);
            _mockContentApiPublisherAccessRepository.Verify(x => x.GetPublisherAccessByUserId(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Get modified content without to date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetModifiedContentWithoutToDateTest()
        {
            //Arrange
            var request = GetSearchDocumentRequest();
            request.ToDate = DateTime.MinValue;
            _mockContentApiPublisherAccessRepository.Setup(x => x.GetPublisherAccessByUserId(It.IsAny<int>())).Returns(new List<string> { "Kluwer", "Bju", "Diversen" });

            //Act
            var actual = _target.GetModifiedContent(request);

            //Assert
            Assert.IsNull(actual);
            _mockContentApiPublisherAccessRepository.Verify(x => x.GetPublisherAccessByUserId(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Get modified content.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetModifiedContentTest()
        {
            //Arrange
            var request = GetSearchDocumentRequest();
            var expectedFromDateInUtcFormat = request.FromDate.ToUniversalTime().ToString(DateFormat.Utc, CultureInfo.InvariantCulture);
            var expectedToDateInUtcFormat = request.ToDate.ToUniversalTime().ToString(DateFormat.Utc, CultureInfo.InvariantCulture);
            QueryBuilder actualQueryBuilder = null;
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 729 });
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockNavigationRequestProcessor.Setup(x => x.Navigations).Returns(new List<string>());
            _mockNavigationRequestProcessor.Setup(x => x.Filters).Returns(new List<ISolrQuery> { new SolrMultipleValueFieldQuery(SearchIndex.Publisher, new List<string> { "Kluwer" }), new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Default) });
            _mockContentApiPublisherAccessRepository.Setup(x => x.GetPublisherAccessByUserId(It.IsAny<int>())).Returns(new List<string> { "Kluwer", "Bju", "Diversen" });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData).Callback((SolrConfiguration configuration, QueryBuilder query) => { actualQueryBuilder = query; });

            //Act
            var actual = _target.GetModifiedContent(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.OrderBy);
            var orderByDateModificationDescending = actualQueryBuilder.OrderBy.FirstOrDefault();
            Assert.IsNotNull(orderByDateModificationDescending);
            Assert.AreEqual(SearchIndex.DateModification, orderByDateModificationDescending.FieldName);
            Assert.AreEqual(SortingDirection.Desc, orderByDateModificationDescending.Order);
            Assert.AreEqual(6, actualQueryBuilder.FilterQueries.Count);
            var documentVisibilityFilter = actualQueryBuilder.FilterQueries.FirstOrDefault() as SolrFieldQuery;
            Assert.IsNotNull(documentVisibilityFilter);
            Assert.AreEqual(SearchIndex.DocumentVisibility, documentVisibilityFilter.FieldName);
            Assert.AreEqual(DocumentVisibility.Default, documentVisibilityFilter.FieldValue);
            var mainQuery = actualQueryBuilder.Query as SolrRangeQuery<SolrDate>;
            Assert.IsNotNull(mainQuery);
            Assert.AreEqual(SearchIndex.DateModification, mainQuery.FieldName);
            Assert.AreEqual(expectedFromDateInUtcFormat, mainQuery.From.ToString());
            Assert.AreEqual(expectedToDateInUtcFormat, mainQuery.To.ToString());
            Assert.AreEqual(51, actual.Count);
            Assert.AreEqual(2, actual.DocumentIds.Count);
        }

        /// <summary>
        /// Scenario: Get modified content to get only document counts.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetModifiedContentWithZeroRowsTest()
        {
            //Arrange
            var request = GetSearchDocumentRequest();
            request.Rows = 0;
            var result = ResultTestData();
            result.Documents.Clear();
            var expectedFromDateInUtcFormat = request.FromDate.ToUniversalTime().ToString(DateFormat.Utc, CultureInfo.InvariantCulture);
            var expectedToDateInUtcFormat = request.ToDate.ToUniversalTime().ToString(DateFormat.Utc, CultureInfo.InvariantCulture);
            QueryBuilder actualQueryBuilder = null;
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 729 });
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockNavigationRequestProcessor.Setup(x => x.Navigations).Returns(new List<string>());
            _mockNavigationRequestProcessor.Setup(x => x.Filters).Returns(new List<ISolrQuery> { new SolrMultipleValueFieldQuery(SearchIndex.Publisher, new List<string> { "Kluwer" }), new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Default) });
            _mockContentApiPublisherAccessRepository.Setup(x => x.GetPublisherAccessByUserId(It.IsAny<int>())).Returns(new List<string> { "Kluwer", "Bju", "Diversen" });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(result).Callback((SolrConfiguration configuration, QueryBuilder query) => { actualQueryBuilder = query; });

            //Act
            var actual = _target.GetModifiedContent(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.OrderBy);
            var orderByDateModificationDescending = actualQueryBuilder.OrderBy.FirstOrDefault();
            Assert.IsNotNull(orderByDateModificationDescending);
            Assert.AreEqual(SearchIndex.DateModification, orderByDateModificationDescending.FieldName);
            Assert.AreEqual(SortingDirection.Desc, orderByDateModificationDescending.Order);
            Assert.AreEqual(6, actualQueryBuilder.FilterQueries.Count);
            var documentVisibilityFilter = actualQueryBuilder.FilterQueries.FirstOrDefault() as SolrFieldQuery;
            Assert.IsNotNull(documentVisibilityFilter);
            Assert.AreEqual(SearchIndex.DocumentVisibility, documentVisibilityFilter.FieldName);
            Assert.AreEqual(DocumentVisibility.Default, documentVisibilityFilter.FieldValue);
            var mainQuery = actualQueryBuilder.Query as SolrRangeQuery<SolrDate>;
            Assert.IsNotNull(mainQuery);
            Assert.AreEqual(SearchIndex.DateModification, mainQuery.FieldName);
            Assert.AreEqual(expectedFromDateInUtcFormat, mainQuery.From.ToString());
            Assert.AreEqual(expectedToDateInUtcFormat, mainQuery.To.ToString());
            Assert.AreEqual(51, actual.Count);
            Assert.IsTrue(actual.DocumentIds.Count == 0);
        }

        /// <summary>
        /// Scenario: Get deleted content.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetDeletedContentTest()
        {
            //Arrange
            var request = new DeletedContentRequest { Start = 0, Rows = 4, FromDate = new DateTime(2010, 05, 01), ToDate = new DateTime(2013, 05, 30) };
            _mockDocumentMetadataRepository.Setup(x => x.GetDeletedDocuments(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetDeletedContent(request.Rows));

            //Act
            var actual = _target.GetDeletedContent(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(6, actual.Count);
            Assert.AreEqual(request.Rows, actual.DocumentIds.Count);
            _mockDocumentMetadataRepository.Verify(x => x.GetDeletedDocuments(It.IsAny<DateTime>(), It.IsAny<DateTime>(), 1, 4), Times.Once);
        }

        /// <summary>
        /// Scenario: Get deleted content with zero rows.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetDeletedContentWithZeroRowsTest()
        {
            //Arrange
            var request = new DeletedContentRequest { Start = 0, Rows = 0, FromDate = new DateTime(2010, 05, 01), ToDate = new DateTime(2013, 05, 30) };
            _mockDocumentMetadataRepository.Setup(x => x.GetDeletedDocuments(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetDeletedContent(request.Rows));


            //Act
            var actual = _target.GetDeletedContent(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(6, actual.Count);
            Assert.AreEqual(request.Rows, actual.DocumentIds.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the search document request.
        /// </summary>
        /// <returns>
        /// Returns Search document request
        /// </returns>
        private static ModifiedContentRequest GetSearchDocumentRequest()
        {
            var request = new ModifiedContentRequest { Start = 0, Rows = 2, FromDate = DateTime.Now.AddMonths(-1), ToDate = DateTime.Now, UserId = 114907 };
            request.FilterQueries.AddRange(new List<string> { "Publisher:Kluwer", "DocumentVisibility:DEFAULT" });
            return request;
        }

        /// <summary>
        /// Results the test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestData()
        {
            var result = new SolrResult
            {
                NumberFound = 51,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument{Fields = new List<DocumentField>{new DocumentField(SearchIndex.Id, "20000001")}},
                    new SolrDocument{Fields = new List<DocumentField>{new DocumentField(SearchIndex.Id, "20000002")}}
                }
            };
            return result;
        }

        /// <summary>
        /// Gets the content of the deleted.
        /// </summary>
        /// <returns>Returns deleted content</returns>
        private static DataSet GetDeletedContent(int rows)
        {
            var deletedContentDataSet = new DataSet("DeletedContent") { Locale = CultureInfo.InvariantCulture };
            deletedContentDataSet.Tables.Add(GetTotalDeletedContentResultDataTable());
            if (rows > 0)
            {
                deletedContentDataSet.Tables.Add(GetDeletedDocuments());
            }
            return deletedContentDataSet;
        }

        /// <summary>
        /// Gets the deleted documents.
        /// </summary>
        /// <returns>
        /// Returns Data table
        /// </returns>
        private static DataTable GetDeletedDocuments()
        {
            var deletedDocumentsDataTable = new DataTable("DeletedDocuments") { Locale = CultureInfo.InvariantCulture };
            deletedDocumentsDataTable.Columns.Add("DocumentId", typeof(long));
            deletedDocumentsDataTable.Rows.Add(1006);
            deletedDocumentsDataTable.Rows.Add(1005);
            deletedDocumentsDataTable.Rows.Add(1004);
            deletedDocumentsDataTable.Rows.Add(1003);
            return deletedDocumentsDataTable;
        }

        /// <summary>
        /// Gets the total deleted content result data table.
        /// </summary>
        /// <returns>
        /// Returns Data table
        /// </returns>
        private static DataTable GetTotalDeletedContentResultDataTable()
        {
            var totalResultTable = new DataTable("TotalResult") { Locale = CultureInfo.InvariantCulture };
            totalResultTable.Columns.Add("TotalCount", typeof(int));
            totalResultTable.Rows.Add(6);
            return totalResultTable;
        }

        #endregion

    }
}
