using LI.BusinessLayer.Report.AuditTrail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Reports.AuditTrail;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using ISearcher = LI.BusinessLayer.Report.AuditTrail.ISearcher;

namespace LI.BusinessLayer.Test.Report.AuditTrail
{
    /// <summary>
    /// Searcher test class
    /// </summary>
    [TestClass]
    public class SearcherTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISearcher _target;

        /// <summary>
        /// The filter generator
        /// </summary>
        private  Mock<IFilterGenerator> _mockFilterGenerator;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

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
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
           
            _mockFilterGenerator = new Mock<IFilterGenerator>();
            _mockFilterGenerator.SetupAllProperties();
            _mockFilterGenerator.SetupAllProperties();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _target = new Searcher(SubSiteCode.LegalIntelligence, MockSolrSearcher.Object, _mockFilterGenerator.Object, _mockAppUserRoleRepository.Object)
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

        /// <summary>
        /// Scenario: Test method for execute solr query with requested data.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExecuteTest()
        {
            //Arrange
            _target.Start = 0;
            _target.Rows = 30;
            _target.Fields = new[] { AppUsageIndex.AdminName, AppUsageIndex.CustomerCompanyId, AppUsageIndex.ChangesMade, AppUsageIndex.Timestamp, AppUsageIndex.AdminCompanyName };
            _target.OrderBy = new List<SortOrder>
                {
                   new SortOrder(AppUsageIndex.Timestamp, SortingDirection.Desc)
                };
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AuditTrailResultTestData);

            //Act
            var actual = _target.Search(AuditTrailRequestData);

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreNotEqual(null, actual.Documents);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void ExecuteSearchForNullRequestTest()
        {
            //Act
            var actual = _target.Search(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for execute solr query with requested data.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExecuteWithHistoryLogTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            _target.Start = 0;
            _target.Rows = 30;
            _target.Fields = new[] { AppUsageIndex.AdminName, AppUsageIndex.CustomerCompanyId, AppUsageIndex.ChangesMade, AppUsageIndex.Timestamp, AppUsageIndex.AdminCompanyName };
            _target.OrderBy = new List<SortOrder>
                {
                   new SortOrder(AppUsageIndex.Timestamp, SortingDirection.Desc)
                };
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(AuditTrailResultTestData).Verifiable();

            //Act
            var actual = _target.Search(AuditTrailRequestData);

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreNotEqual(null, actual.Documents);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(2, actualQueryBuilder.ShardParameters.Shards.Count);
            Assert.AreEqual(shardParameters, string.Join(",", actualQueryBuilder.ShardParameters));
            MockSolrSearcher.Verify();
            MockApplicationConfigurationManager.Verify();
        }

        #region TestData

        /// <summary>
        /// Audits the trail result test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult AuditTrailResultTestData()
        {
            return new SolrResult
                {
                    NumberFound = 500,
                    Documents = new List<SolrDocument>
                        {
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(AppUsageIndex.AdminName, "sagar shete"),
                                            new DocumentField(AppUsageIndex.CustomerCompanyId, "2"),
                                            new DocumentField(AppUsageIndex.ChangesMade, "Change company access to source: [Subsite]: PI [Publisher name]: Ars Aequi, [Publication title]: AAK - Ars Aequi KwartaalSignaal, [Access indicator]: access on, [Access excluded indicator]: access excluded off, [User default indicator]: user default on [Publisher name]: Ars Aequi, [Publication title]: Jurisprudentie Media- en Informatierecht - Juris. Media- en Informatierecht, [Access indicator]: access on, [Access excluded indicator]: access excluded off, [User default indicator]: user default on"),
                                            new DocumentField(AppUsageIndex.Timestamp, new DateTime(2016, 01, 02)),
                                            new DocumentField(AppUsageIndex.AdminCompanyName, "M D Enterprice")
                                        }
                                },
                        }
                };
        }

        /// <summary>
        /// Gets the audit trail request data.
        /// </summary>
        /// <value>
        /// The audit trail request data.
        /// </value>
        private static AuditTrailRequest AuditTrailRequestData
        {
            get
            {
                var auditTrailRequest = new AuditTrailRequest
                {
                    CompanyId = 1,
                    StartDate = new DateTime(2015, 02, 05),
                    EndDate = new DateTime(2016, 01, 02),
                    SearchText = "",
                    Rows = 30,
                    StartOffset = 1
                };
                return auditTrailRequest;
            }
        }

        #endregion
       
    }
}
