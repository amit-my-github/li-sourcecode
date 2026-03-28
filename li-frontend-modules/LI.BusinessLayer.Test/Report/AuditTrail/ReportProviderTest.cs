using LI.BusinessLayer.Company;
using LI.BusinessLayer.Report.AuditTrail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Company;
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
    /// Report provider test class
    /// </summary>
    [TestClass]
    public class ReportProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IReportProvider _target;

        /// <summary>
        /// The mock company management
        /// </summary>
        private Mock<ICompanyManagement> _mockCompanyManagement;

        /// <summary>
        /// The mock searcher
        /// </summary>
        private Mock<ISearcher> _mockSearcher;

        /// <summary>
        /// The mock company statistic repository
        /// </summary>
        private Mock<ICompanyStatisticsRepository> _mockCompanyStatisticRepository;

        /// <summary>
        /// The mock company detail
        /// </summary>
        private Mock<ICompanyDetail> _mockCompanyDetail;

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
            _mockCompanyManagement = new Mock<ICompanyManagement>();
            _mockCompanyManagement.SetupAllProperties();
            _mockSearcher = new Mock<ISearcher>();
            _mockSearcher.SetupAllProperties();
            _mockCompanyStatisticRepository = new Mock<ICompanyStatisticsRepository>();
            _mockCompanyStatisticRepository.SetupAllProperties();
            _mockCompanyDetail = new Mock<ICompanyDetail>();
            _mockCompanyDetail.SetupAllProperties();
            _target = new ReportProvider(SubSiteCode.LegalIntelligence, _mockSearcher.Object, _mockCompanyManagement.Object, _mockCompanyStatisticRepository.Object, _mockCompanyDetail.Object)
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
        /// Scenario: Test method for get report for requested parameters.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetReportTest()
        {
            //Arrange
            const string comapnyName = "Legal Intelligence";
            var request = new AuditTrailRequest
            {
                StartOffset = 0,
                CompanyId = 2,
                EndDate = new DateTime(2015, 06, 10),
                PageSize = 20,
                Rows = 30,
                StartDate = new DateTime(2015, 05, 23)
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());
            _mockSearcher.Setup(x => x.Search(It.IsAny<AuditTrailRequest>())).Returns(AuditTrailResultTestData);
            _mockCompanyManagement.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns(comapnyName);

            //Act
            var actual = _target.GetReport(request);

            //Assert
            Assert.AreEqual(comapnyName, actual.CompanyName);
            Assert.AreEqual(2, actual.AuditTrails.Count);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for get report for requested parameters.
        /// Expectation: Returns status as not found when no documents found for requested parameters. 
        ///</summary>
        [TestMethod]
        public void GetReportWithoutAnyDocumentTest()
        {
            var request = new AuditTrailRequest
            {
                StartOffset = 0,
                CompanyId = 2,
                EndDate = new DateTime(2015, 05, 01),
                PageSize = 20,
                Rows = 30,
                StartDate = new DateTime(2015, 05, 15)
            };
            //Arrange
            const string comapnyName = "Legal Intelligence";

            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());
            _mockSearcher.Setup(x => x.Search(It.IsAny<AuditTrailRequest>())).Returns(new SolrResult());
            _mockCompanyManagement.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns(comapnyName);

            //Act
            var actual = _target.GetReport(request);

            //Assert
            Assert.AreEqual(ResponseStatus.NotFound, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetReportForNullRequestTest()
        {
            //Act
            var actual = _target.GetReport(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for get audit trail report for export requested parameters.
        /// Expectation: Returns status as success with audit trails. 
        ///</summary>
        [TestMethod]
        public void GetAuditTrailsForExportTest()
        {
            //Arrange
            var request = new AuditTrailRequest
            {
                StartOffset = 0,
                CompanyId = 2,
                EndDate = new DateTime(2015, 06, 10),
                PageSize = 20,
                Rows = 30,
                StartDate = new DateTime(2015, 05, 23)
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());
            _mockSearcher.Setup(x => x.Search(It.IsAny<AuditTrailRequest>())).Returns(AuditTrailResultTestData);

            //Act
            var actual = _target.GetAuditTrailsForExport(request);

            //Assert
            Assert.AreEqual(6, actual.AuditTrails.Count);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for get audit trail report for export requested parameters.
        /// Expectation: Returns audit trails as per requested parameters. 
        ///</summary>
        [TestMethod]
        public void GetAuditTrailsForExportWithZeroResultTest()
        {
            //Arrange
            var request = new AuditTrailRequest
            {
                StartOffset = 0,
                CompanyId = 2,
                EndDate = new DateTime(2015, 05, 01),
                PageSize = 20,
                Rows = 30,
                StartDate = new DateTime(2015, 05, 15)
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());
            _mockSearcher.Setup(x => x.Search(It.IsAny<AuditTrailRequest>())).Returns(new SolrResult());

            //Act
            var actual = _target.GetAuditTrailsForExport(request);

            //Assert
            Assert.AreEqual(0, actual.AuditTrails.Count);
        }


        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetAuditTrailsForExportForNullRequestTest()
        {
            //Act
            var actual = _target.GetAuditTrailsForExport(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for get audit trail report chart.
        /// Expectation: Returns audit trails data. 
        ///</summary>
        [TestMethod]
        public void GetChartData()
        {
            //Arrange
            _mockCompanyDetail.Setup(x => x.GetCompanyContractDetails(It.IsAny<int>())).Returns(CompanyContractData);
            _mockCompanyStatisticRepository.Setup(x => x.GetCompanyStatistics(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(CompanyStatistics);

            //Act
            var actual = _target.GetChartData(1);

            //Assert
            Assert.AreEqual(AuditTrailOverviewChartResponse.Ranges.Count, actual.Ranges.Count);
            Assert.AreEqual(AuditTrailOverviewChartResponse.PaidUsers.Count, actual.PaidUsers.Count);
            Assert.AreEqual(AuditTrailOverviewChartResponse.MaxUsers.Count, actual.MaxUsers.Count);
            Assert.AreEqual(AuditTrailOverviewChartResponse.FreeUsers.Count, actual.FreeUsers.Count);
        }

        #endregion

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
                 NumberFound = 5,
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
                                  new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(AppUsageIndex.AdminName, "sagar shete"),
                                            new DocumentField(AppUsageIndex.CustomerCompanyId, "2"),
                                            new DocumentField(AppUsageIndex.ChangesMade, "Change company access to source: [Subsite]: PI [Publisher name]: Ars Aequi, [Publication title]: AAK - Ars Aequi KwartaalSignaal, [Access indicator]: access on, [Access excluded indicator]: access excluded off, [User default indicator]: user default on [Publisher name]: Ars Aequi, [Publication title]: Jurisprudentie Media- en Informatierecht - Juris. Media- en Informatierecht, [Access indicator]: access on, [Access excluded indicator]: access excluded off, [User default indicator]: user default on"),
                                            new DocumentField(AppUsageIndex.Timestamp, new DateTime(2016, 03, 02)),
                                            new DocumentField(AppUsageIndex.AdminCompanyName, "M D Enterprice")
                                        }
                                },

                        }
             };
        }

        /// <summary>
        /// Audits the trail overview chart response.
        /// </summary>
        /// <returns>
        /// Returns Audit trail overview chart response
        /// </returns>
        private static AuditTrailOverviewChartResponse AuditTrailOverviewChartResponse
        {
            get
            {
                var auditTrailRequest = new AuditTrailOverviewChartResponse
                {
                    FreeUsers = new List<int> { 1, 2 },
                    MaxUsers = new List<int> { 40, 2 },
                    PaidUsers = new List<int> { 8, 44 },
                    Ranges = new List<string> { "1-2010", "7-2010" },
                };
                return auditTrailRequest;
            }
        }

        /// <summary>
        /// Companies the contract data.
        /// </summary>
        /// <returns>
        /// Returns Company contract data
        /// </returns>
        public static CompanyContractData CompanyContractData()
        {
            return new CompanyContractData
                {
                    EndDate = new DateTime(2016, 03, 02),
                    StartDate = new DateTime(2011, 03, 02)
                };
        }

        /// <summary>
        /// Companies the statistics.
        /// </summary>
        /// <returns>
        /// Returns List
        /// </returns>
        public static List<CompanyStatisticsDTO> CompanyStatistics()
        {
            return new List<CompanyStatisticsDTO>
                {
                       new CompanyStatisticsDTO 
                                {
                                   Month = 1,
                                   MaxUsers = 40,
                                   TotalFreeUsers = 1,
                                   Year = 2010,
                                   TotalPaidUsers = 8,
                                },
                                 new CompanyStatisticsDTO
                                {
                                   Month = 7,
                                   MaxUsers = 4,
                                   TotalFreeUsers = 5,
                                   Year = 2010,
                                   TotalPaidUsers = 44,
                                },
                };
        }

        #endregion
    }
}