using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Search.SpecialFeature
{
    /// <summary>
    /// Parliament summary provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ParliamentSummaryProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IParliamentSummaryProvider _target;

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
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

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
            _mockSolrSearcher = MockSolrSearcher;
            _mockLogger = new Mock<ILogger>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _target = new ParliamentSummaryProvider(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object, _mockLogger.Object, _mockSubSiteInformation.Object, _mockAppUserRepository.Object)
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
        /// Scenario: Test Method for get the parliament summary infomation as per request.
        /// Expectation: Return ParliamentSummaryResponse with parliament summary and log for parliament summary.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetParliamentSummaryTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(GetSolrResultSet);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 742, Department = "IT", FunctionArea = "SSE" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.GetParliamentSummary(ParliamentSummaryRequest);

            //Assert
            Assert.AreEqual(ParliamentSummaryResponse.LawId, actual.LawId);
            Assert.AreEqual(ParliamentSummaryResponse.DocumentTitle, actual.DocumentTitle);
            Assert.AreEqual(ParliamentSummaryResponse.IssuingInstitution, actual.IssuingInstitution);
            Assert.AreEqual(ParliamentSummaryResponse.Synonyms, actual.Synonyms);
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test Method for the parliament summary with null request .
        /// Expectation: Result should be null  
        /// </summary>
        [TestMethod]
        public void GetParliamentSummaryWithNullRequestTest()
        {
            //Act
            var actual = _target.GetParliamentSummary(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test Method for the parliament summary with no document found in solr result.
        /// Expectation: Result should be null  
        /// </summary>
        [TestMethod]
        public void GetParliamentSummaryWithNoDocumentFoundTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 742, Department = "IT", FunctionArea = "SSE" });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());

            //Act
            var actual = _target.GetParliamentSummary(ParliamentSummaryRequest);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test Method for the parliament summary without company identifier.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetParliamentSummaryWithoutCompanyIdentifierTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 0 });

            //Act
            var actual = _target.GetParliamentSummary(ParliamentSummaryRequest);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the parliament summary request.
        /// </summary>
        /// <value>
        /// The parliament summary request.
        /// </value>
        private static ParliamentSummaryRequest ParliamentSummaryRequest => new ParliamentSummaryRequest
        {
            DocumentId = "20672507",
            UserId = 114978
        };
        
        /// <summary>
        /// Gets the parliament summary response.
        /// </summary>
        /// <value>
        /// The parliament summary response.
        /// </value>
        private static ParliamentSummaryResponse ParliamentSummaryResponse => new ParliamentSummaryResponse
        {
            DocumentTitle = "Burgerlijk Wetboek Boek 1 - Artikel 1",
            IssuingInstitution = "Veiligheid en Justitie",
            LawId = "BWBR0002656",
            Synonyms = "Burgerlijk Wetboek Boek 1 - Artikel 1",
        };

        /// <summary>
        /// Gets the get solr result set.
        /// </summary>
        /// <value>
        /// The get solr result set.
        /// </value>
        private static SolrResult GetSolrResultSet => new SolrResult
        {
            NumberFound = 1,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.LawId, "BWBR0002656"),
                        new DocumentField(SearchIndex.IssuingInstitution, "Veiligheid en Justitie"),
                        new DocumentField(SearchIndex.TitleText, "Burgerlijk Wetboek Boek 1 - Artikel 1")
                    }
                }
            }
        };

        #endregion

    }
}
