using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Documents;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using ILogger = LI.BusinessLayer.Document.ILogger;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Document view logger test class
    /// </summary>
    [TestClass]
    public class DocumentViewLoggerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private DocumentViewLogger _target;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock logger 
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockLogger = new Mock<ILogger>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _target = new DocumentViewLogger(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object, _mockLogger.Object, _mockSubSiteInformation.Object, _mockAccessCodeFilterProvider.Object, _mockAppUserRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// The test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods


        /// <summary>
        /// Scenario: Test "DocumentViewLogUsage" method
        /// Expectation: Logging with correct EventId should happen
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void DocumentViewLogUsageTest()
        {
            //Arrange
            var request = new DocumentViewLoggerRequest
            {
                UserId = 1,
                DocumentId = "109909"
            };
            var usageLog = new ApplicationUsageLog();
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1 });
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByCompany(It.IsAny<int>())).Returns("Source:(\"Bouwrecht in kort bestek - druk: 9 - 2016\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.ApplicationUsageLog(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { usageLog = logData; });

            //Act
            _target.DocumentViewLogUsage(request);

            //Assert
            Assert.AreEqual(EventType.DocumentAccessed, usageLog.EventId);
        }

        /// <summary>
        /// Scenario: Test "DocumentViewLogUsage" method when UserId is not available (ex, login session timed out)
        /// Expectation: Logging should not happen
        /// </summary>
        [TestMethod]
        public void DocumentViewLogUsageWithoutUserIdTest()
        {
            //Arrange
            var request = new DocumentViewLoggerRequest
            {
                UserId = 0,
                DocumentId = "109909"
            };

            //Act
            _target.DocumentViewLogUsage(request);

            //Assert
            _mockLogger.Verify(logger => logger.ApplicationUsageLog(It.IsAny<ApplicationUsageLog>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "OpenLibraryBookUsageTest" method for open log while open first time
        /// Expectation: Logging with correct EventId should happen
        /// </summary>
        [TestMethod]
        public void OpenLibraryBookUsageTest()
        {
            //Arrange
            var request = new DocumentViewLoggerRequest
            {
                UserId = 1,
                DocumentId = "109909",
                IsLibraryBookOpenEvent = true
            };
            var usageLog = new ApplicationUsageLog();
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1 });
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByCompany(It.IsAny<int>())).Returns("Source:(\"Bouwrecht in kort bestek - druk: 9 - 2016\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockLogger.Setup(x => x.ApplicationUsageLog(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { usageLog = logData; });
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 1,
                UserID = 7184,
                FunctionArea = "Development",
                Department = "Software"
            });

            //Act
            _target.DocumentViewLogUsage(request);

            //Assert
            Assert.AreEqual(EventType.OpenLibraryBook, usageLog.EventId);
        }

        /// <summary>
        /// Scenario: Test "OpenLibraryBookUsageTest" method for open library Book Chapter log while open first time  
        /// Expectation: Logging with correct EventId should happen
        /// </summary>
        [TestMethod]
        public void OpenLibraryBookChapterUsageTest()
        {
            //Arrange
            var request = new DocumentViewLoggerRequest
            {
                UserId = 1,
                DocumentId = "109909",
                IsLibraryBookOpenEvent = true,
                IsLibraryDocumentOpenFromChapter = true
            };
            var usageLog = new ApplicationUsageLog();
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1 });
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByCompany(It.IsAny<int>())).Returns("Source:(\"Bouwrecht in kort bestek - druk: 9 - 2016\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockLogger.Setup(x => x.ApplicationUsageLog(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { usageLog = logData; });
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 1,
                UserID = 7184,
                FunctionArea = "Development",
                Department = "Software"
            });

            //Act
            _target.DocumentViewLogUsage(request);

            //Assert
            Assert.AreEqual(EventType.OpenLibraryBook, usageLog.EventId);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the solr result.
        /// </summary>
        /// <value>
        /// The solr result.
        /// </value>
        private static SolrResult SolrResult => new SolrResult
        {
            NumberFound = 1,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "109909"),
                        new DocumentField(SearchIndex.Url, "https://web.tst.legalintelligence.com/documents/digibieb/Uitgever_IBR_QA/9789463150149/9789463150149.pdf"),
                        new DocumentField(SearchIndex.Source, new[] {"Bouwrecht in kort bestek - druk: 9 - 2016"}),
                        new DocumentField(SearchIndex.Publisher, "IBR"),
                        new DocumentField(SearchIndex.SourceType, "DIGIBIEB"),
                        new DocumentField(SearchIndex.IsbnIssn, "9789013123456")
                    }
                }
            }
        };

        #endregion
    }
}