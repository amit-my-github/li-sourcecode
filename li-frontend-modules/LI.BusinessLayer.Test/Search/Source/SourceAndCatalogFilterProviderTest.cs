using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Query;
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
    /// Source And Catalog Filter Provider Test Class
    /// </summary>
    [TestClass]
    public class SourceAndCatalogFilterProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISourceAndCatalogAlertFilterProvider _target;

        /// <summary>
        /// The alert executor unit of work
        /// </summary>
        private IAlertExecutorUnitOfWork _alertExecutorUnitOfWork;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock shared alert repository
        /// </summary>
        private Mock<ISharedAlertRepository> _mockSharedAlertRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock awareness sent repository
        /// </summary>
        private Mock<IAwarenessSentRepository> _mockAwarenessSentRepository;

        /// <summary>
        /// The mock publication titles repository
        /// </summary>
        private Mock<IPublicationTitlesRepository> _mockPublicationTitlesRepository;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock company access repository
        /// </summary>
        private Mock<ICompanyAccessRepository> _mockCompanyAccessRepository;

        /// <summary>
        /// The mock book license repository
        /// </summary>
        private Mock<IBookLicenseRepository> _mockBookLicenseRepository;

        /// <summary>
        /// The mock awareness sent provider
        /// </summary>
        private Mock<IAwarenessSentProvider> _mockAwarenessSentProvider;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        /// <summary>
        /// The mock source list filter generator
        /// </summary>
        private Mock<ISourceListFilterGenerator> _mockSourceListFilterGenerator;

        /// <summary>
        /// The mock user level access repository
        /// </summary>
        private Mock<IUserLevelAccessRepository> _mockUserLevelAccessRepository;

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
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockSharedAlertRepository = new Mock<ISharedAlertRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockAwarenessSentRepository = new Mock<IAwarenessSentRepository>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockPublicationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockUserLevelAccessRepository = new Mock<IUserLevelAccessRepository>();
            _alertExecutorUnitOfWork = new AlertExecutorUnitOfWork(_mockAlertRepository.Object, _mockAppUserRepository.Object, _mockSharedAlertRepository.Object, _mockUserPreferencesRepository.Object, _mockAppUserRoleRepository.Object, _mockAwarenessSentRepository.Object, _mockPublicationTitlesRepository.Object, _mockDossierRepository.Object, _mockBookLicenseRepository.Object, _mockCompanyAccessRepository.Object, _mockUserLevelAccessRepository.Object);
            _mockAwarenessSentProvider = new Mock<IAwarenessSentProvider>();
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _mockSourceListFilterGenerator = new Mock<ISourceListFilterGenerator>();
            _target = new SourceAndCatalogAlertFilterProvider(subSiteCode, _alertExecutorUnitOfWork, _mockAwarenessSentProvider.Object, _mockAccessCodeFilterProvider.Object, _mockSourceListFilterGenerator.Object)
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
        /// Scenario: This test method is verifying solr filters. 
        /// Expectation: Expected result should contain solr filters. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSolrFilterTest()
        {
            //Arrange
            var alert = new Alert
            {
                UserId = 1,
                Name = "Alert-1",
                Email = "user1@user.comx"
            };

            var request = new SearchRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.Selector,
                    AlertId = 1,
                    LastCheckDate = new DateTime(2021, 01, 01, 00, 00, 00)
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertsData);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1, Department = "xyz", AlternativeUserID = "test1", IsEmailVerified = true, Email = "user1@li.comx", FunctionArea = "IT", FullName = "User1" });
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(@"AccessCode:('_FREE_')+AND+Source:('ACM')");
            _mockAwarenessSentProvider.Setup(x => x.GetLastDocumentAddedDate(It.IsAny<int>())).Returns(new DateTime(2021, 03, 01, 00, 00, 00));
            _mockCompanyAccessRepository.Setup(x => x.GetRecentlyAddedAccessCodesByCompany(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>())).Returns(new List<string> { "XYZ", "WFB" });
            _mockUserLevelAccessRepository.Setup(x => x.GetRecentlyAddedAccessCodes(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>())).Returns(new List<string> { "DIGIBIEB_9789013163704", "DIGIBIEB_9789013166606" });
            _mockSourceListFilterGenerator.Setup(x => x.Generate(It.IsAny<SourceListRequest>())).Returns(GetSolrQuery);
            var expectedRecentlyAddedAccessCodes = new[] { "XYZ", "WFB", "DIGIBIEB_9789013163704", "DIGIBIEB_9789013166606" };

            //Act
            var actual = _target.GetFilters(1, 1, alert, request.AlertSearch);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Count, "Item count should be same");
            var noCacheQuery = actual.ElementAt(3) as SolrNoCacheQuery;
            Assert.IsNotNull(noCacheQuery);
            var multipleCriteriaQuery = noCacheQuery.Query as SolrMultipleCriteriaQuery;
            Assert.IsNotNull(multipleCriteriaQuery);
            Assert.AreEqual(QueryOperator.Or, multipleCriteriaQuery.Operator);
            Assert.IsNotNull(multipleCriteriaQuery.Queries);
            Assert.AreEqual(2, multipleCriteriaQuery.Queries.Count());
            var recentlyAddedAccessCodeFilterQuery = multipleCriteriaQuery.Queries.ElementAt(1) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(recentlyAddedAccessCodeFilterQuery);
            Assert.AreEqual(SearchIndex.AccessCode, recentlyAddedAccessCodeFilterQuery.FieldName);
            CollectionAssert.AreEqual(expectedRecentlyAddedAccessCodes, recentlyAddedAccessCodeFilterQuery.FieldValues.ToArray());
        }

        /// <summary>
        /// Scenario: This test method is for getting filters for execution mode new. 
        /// Expectation: Expected result should contain solr filters. 
        ///</summary>
        [TestMethod]
        public void GetFiltersForNewExecutionModeTest()
        {
            //Arrange
            var alert = new Alert
            {
                UserId = 1,
                Name = "Alert-1",
                Email = "user1@user.comx",
                LastSearchDate = new DateTime(2021, 01, 01, 00, 00, 00)
            };
            var request = new AlertSearch
            {
                AlertId = 1,
                ExecutionMode = AwarenessExecutionMode.New,
                LastSearchDate = new DateTime(2021, 01, 01, 00, 00, 00),
                IsCallFromPhp = true
            };
            const string expectedFq2 = "{!cache=false}DateAdd:[2021-01-01T00:00:00.000Z TO *]";

            //Act
            var actual = _target.GetFilters(alert, request, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
            var filterQuery2 = QuerySerializer.Serialize(actual.ElementAt(2));
            Assert.AreEqual(expectedFq2, filterQuery2);
        }

        /// <summary>
        /// Scenario: This test method is for getting filters for execution mode new since last alert sent. 
        /// Expectation: Expected result should contain solr filters. 
        ///</summary>
        [TestMethod]
        public void GetFiltersTest()
        {
            //Arrange
            var alert = new Alert
            {
                UserId = 1,
                Name = "Alert-1",
                Email = "user1@user.comx",
                LastSearchDate = new DateTime(2021, 01, 01, 00, 00, 00)
            };
            var request = new AlertSearch
            {
                AlertId = 1,
                ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                LastSearchDate = new DateTime(2021, 01, 01, 00, 00, 00),
                IsCallFromPhp = true
            };

            //Act
            var actual = _target.GetFilters(alert, request, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Count);
            var filterQuery1 = QuerySerializer.Serialize(actual.ElementAt(2));
            Assert.IsNotNull(filterQuery1);
        }

        /// <summary>
        /// Scenario: This test method is for getting filters for execution mode new since last alert sent. 
        /// Expectation: Expected result should contain solr filters. 
        ///</summary>
        [TestMethod]
        public void AddFiltersForExecutionModeNewSinceLastAlertSentTest()
        {
            //Arrange
            var alert = new Alert
            {
                UserId = 1,
                Name = "Alert-1",
                Email = "user1@user.comx",
                LastSearchDate = new DateTime(2021, 01, 01, 00, 00, 00)
            };
            var request = new AlertSearch
            {
                AlertId = 1,
                ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                IsCallFromPhp = true
            };
            _mockAwarenessSentProvider.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns(new AwarenessSentDTO { ViewId = "5e53a88a-1960-4d1d-b5fb-ae715c973c1a", TimeSent = DateTime.Now });
            _mockAwarenessSentProvider.Setup(x => x.GetAwarenessLastTimeChecked(It.IsAny<string>())).Returns(DateTime.Now);

            //Act
            var actual = _target.GetFilters(alert, request, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Count);
            var filterQuery1 = QuerySerializer.Serialize(actual.ElementAt(2));
            Assert.IsNotNull(filterQuery1);
        }

        /// <summary>
        /// Scenario: This test method is for getting filters for execution mode days. 
        /// Expectation: Expected result should contain solr filters. 
        ///</summary>
        [TestMethod]
        public void GetFiltersForDaysExecutionModeTest()
        {
            //Arrange
            var alert = new Alert
            {
                UserId = 1,
                Name = "Alert-1",
                Email = "user1@user.comx",
                LastSearchDate = new DateTime(2021, 01, 01, 00, 00, 00)
            };
            var request = new AlertSearch
            {
                AlertId = 1,
                ExecutionMode = AwarenessExecutionMode.Days,
                LastSearchDate = new DateTime(2021, 01, 01, 00, 00, 00),
                Days = 7
            };

            //Act
            var actual = _target.GetFilters(alert, request, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            var filterQuery = QuerySerializer.Serialize(actual.ElementAt(1));
            Assert.IsNotNull(filterQuery);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the get alerts data.
        /// </summary>
        /// <value>
        /// The get alerts data.
        /// </value>
        private static DataSet GetAlertsData
        {
            get
            {
                var data = new DataSet("AlertDataSet")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var alertTable = new DataTable("AlertDataTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                alertTable.Columns.Add("Id", typeof(int));
                alertTable.Columns.Add("UserID", typeof(int));
                alertTable.Columns.Add("Name", typeof(string));
                alertTable.Columns.Add("Remarks", typeof(string));
                alertTable.Columns.Add("SearchType", typeof(string));
                alertTable.Columns.Add("AlertsSent", typeof(int));
                alertTable.Columns.Add("SearchInfo", typeof(string));
                alertTable.Columns.Add("FilterQueries", typeof(string));
                alertTable.Columns.Add("DateCreated", typeof(DateTime));
                alertTable.Columns.Add("SiteID", typeof(int));
                alertTable.Columns.Add("Frequency", typeof(string));
                alertTable.Columns.Add("LastSearchDate", typeof(DateTime));
                var alertRow = alertTable.NewRow();
                alertRow["Id"] = "1";
                alertRow["UserID"] = 11109;
                alertRow["Name"] = "Test Alert";
                alertRow["Remarks"] = "Test remark";
                alertRow["SearchType"] = SearchType.SourceAndCatalog;
                alertRow["AlertsSent"] = "0";
                alertRow["SearchInfo"] = $"<all><searchtext><![CDATA[DRUK]]></searchtext><SortBy>{SourceSortOrder.CurrentContent}</SortBy></all>";
                alertRow["FilterQueries"] = "<filterqueries><query><fq><![CDATA[Publisher:Kluwer]]></fq></query></filterqueries>";
                alertRow["DateCreated"] = "2020-11-30 00:00:00.000";
                alertRow["SiteID"] = 1;
                alertRow["Frequency"] = AlertFrequency.Daily;
                alertRow["LastSearchDate"] = DBNull.Value;
                alertTable.Rows.Add(alertRow);
                data.Tables.Add(alertTable);
                return data;
            }
        }

        /// <summary>
        /// Gets the solr query.
        /// </summary>
        /// <returns>
        /// Returns solr filters query 
        /// </returns>
        private static ICollection<ISolrQuery> GetSolrQuery()
        {
            var filterQueries = new List<ISolrQuery>
            {
                new SolrMultipleValueFieldQuery(SearchIndex.DocumentVisibility, new[]{DocumentVisibility.Source, DocumentVisibility.Catalog}),
                new SolrNotQuery(new SolrMultipleValueFieldQuery(SearchIndex.Source, ExcludedSources.Sources) { Operator = QueryOperator.Or })
            };
            return filterQueries;
        }

        #endregion
    }
}