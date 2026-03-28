using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Source;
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
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Search.Source
{
    /// <summary>
    /// Source And Catalog Alert Executor Test Class
    /// </summary>
    [TestClass]
    public class SourceAndCatalogAlertExecutorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISearchExecutor _target;

        /// <summary>
        /// The mock solr document parser
        /// </summary>
        private Mock<ISolrDocumentParser> _mockSolrDocumentParser;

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
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock book license repository
        /// </summary>
        private Mock<IBookLicenseRepository> _mockBookLicenseRepository;

        /// <summary>
        /// The mock source and catalog filter provider
        /// </summary>
        private Mock<ISourceAndCatalogAlertFilterProvider> _mockSourceAndCatalogFilterProvider;

        /// <summary>
        /// The mock i awareness sent provider
        /// </summary>
        private Mock<IAwarenessSentProvider> _mockIAwarenessSentProvider;

        /// <summary>
        /// The mock i source information provider
        /// </summary>
        private Mock<ISourceInformationProvider> _mockISourceInformationProvider;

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
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockSolrDocumentParser = new Mock<ISolrDocumentParser>();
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
            _mockSourceAndCatalogFilterProvider = new Mock<ISourceAndCatalogAlertFilterProvider>();
            _mockIAwarenessSentProvider = new Mock<IAwarenessSentProvider>();
            _mockISourceInformationProvider = new Mock<ISourceInformationProvider>();
            _mockUserLevelAccessRepository = new Mock<IUserLevelAccessRepository>();
            _alertExecutorUnitOfWork = new AlertExecutorUnitOfWork(_mockAlertRepository.Object, _mockAppUserRepository.Object, _mockSharedAlertRepository.Object, _mockUserPreferencesRepository.Object, _mockAppUserRoleRepository.Object, _mockAwarenessSentRepository.Object, _mockPublicationTitlesRepository.Object, _mockDossierRepository.Object, _mockBookLicenseRepository.Object, _mockCompanyAccessRepository.Object, _mockUserLevelAccessRepository.Object);
            _target = new SourceAndCatalogAlertExecutor(subSiteCode, _mockSolrSearcher.Object, _alertExecutorUnitOfWork, _mockSolrDocumentParser.Object, _mockSourceAndCatalogFilterProvider.Object, _mockIAwarenessSentProvider.Object, _mockISourceInformationProvider.Object)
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
        /// Scenario: This test method is verifying the outcome of source-and-catalog alert 
        /// Expectation: Expected result should contain source and catalog documents. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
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
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(SourceAndCatalogSolrResult);
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(SourceAndCatalogDocuments);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1, Department = "xyz", AlternativeUserID = "test1", IsEmailVerified = true, Email = "user1@li.comx", FunctionArea = "IT", FullName = "User1" });

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual("DRUK", request.SearchText);
            Assert.AreEqual(SourceSortOrder.CurrentContent, request.Sort);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(ShardSeparator.LoadBalance, actualQueryBuilder.ShardParameters.Separator);
            Assert.AreEqual(3, actualQueryBuilder.ShardParameters.Shards.Count);
        }

        /// <summary>
        /// Scenario: This test method is verifying the outcome of source-and-catalog alert 
        /// Expectation: Expected result should contain source and catalog documents. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void RecentlyAddedSourceTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var request = new SearchRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.Selector,
                    AlertId = 1,
                    LastCheckDate = new DateTime(2020, 12, 31, 00, 00, 00)
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(SourceAlertData);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(SourceAndCatalogSolrResult);
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(SourceAndCatalogDocuments);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1, Department = "xyz", AlternativeUserID = "test1", IsEmailVerified = true, Email = "user1@li.comx", FunctionArea = "IT", FullName = "User1" });
            _mockSourceAndCatalogFilterProvider.Setup(x => x.GetFilters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<Alert>(), It.IsAny<AlertSearch>())).Returns(GetSolrQuery());

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual(SourceSortOrder.PublicationDate, request.Sort);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(ShardSeparator.LoadBalance, actualQueryBuilder.ShardParameters.Separator);
            Assert.AreEqual(3, actualQueryBuilder.ShardParameters.Shards.Count);
        }

        /// <summary>
        /// Scenario: This test method is verifying the outcome of source-and-catalog alert 
        /// Expectation: Expected result should not contain any documents. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void NoResultFoundTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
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
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertsData);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(new SolrResult());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1, Department = "xyz", AlternativeUserID = "test1", IsEmailVerified = true, Email = "user1@li.comx", FunctionArea = "IT", FullName = "User1" });
            _mockSourceAndCatalogFilterProvider.Setup(x => x.GetFilters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<Alert>(), It.IsAny<AlertSearch>())).Returns(GetSolrQuery());

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(0, actual.Count);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(ShardSeparator.LoadBalance, actualQueryBuilder.ShardParameters.Separator);
            Assert.AreEqual(3, actualQueryBuilder.ShardParameters.Shards.Count);
        }

        #endregion

        #region Test Data


        /// <summary>
        /// Gets the source and catalog solr result.
        /// </summary>
        /// <value>
        /// The source and catalog solr result.
        /// </value>
        private static SolrResult SourceAndCatalogSolrResult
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
                                new DocumentField(SearchIndex.Id, "source-27"),
                                new DocumentField(SearchIndex.Timestamp, "2021-01-01T00:00:00.000Z")
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "source-28"),
                                new DocumentField(SearchIndex.Timestamp, "2021-01-01T00:00:00.000Z")
                            }
                        }
                    }
                };
            }
        }


        /// <summary>
        /// Gets the source and catalog documents.
        /// </summary>
        /// <value>
        /// The source and catalog documents.
        /// </value>
        private static ICollection<Model.BusinessModel.SearchV2.Document> SourceAndCatalogDocuments
        {
            get
            {
                var documents = new List<Model.BusinessModel.SearchV2.Document>
                {
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Timestamp = new DateTime(2021, 01, 01),
                        Id = "source-28"
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Timestamp = new DateTime(2021, 01, 01),
                        Id = "source-27"
                    }
                };
                return documents;
            }
        }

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
        /// Gets the alerts data.
        /// </summary>
        /// <value>
        /// The alerts data.
        /// </value>
        private static DataSet AlertsData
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
                alertRow["SearchInfo"] = $"<all><searchtext><![CDATA[]]></searchtext><SortBy>{SourceSortOrder.CurrentContent}</SortBy></all>";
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
        /// Gets the source alert data.
        /// </summary>
        /// <value>
        /// The source alert data.
        /// </value>
        private static DataSet SourceAlertData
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
                alertRow["Name"] = "Source-1";
                alertRow["Remarks"] = "Test remark";
                alertRow["SearchType"] = SearchType.SourceAndCatalog;
                alertRow["AlertsSent"] = "0";
                alertRow["SearchInfo"] = $"<all><searchtext><![CDATA[]]></searchtext><SortBy>{SourceSortOrder.PublicationDate}</SortBy></all>";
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