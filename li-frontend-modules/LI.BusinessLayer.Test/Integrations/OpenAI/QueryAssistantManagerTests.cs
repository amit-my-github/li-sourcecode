using LI.BusinessLayer.Integrations.OpenAI;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.OpenAI;
using LI.Model.BusinessModel.Search.QueryAssistant;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Integrations.OpenAI
{
    /// <summary>
    /// Query assistant manager tests class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class QueryAssistantManagerTests : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IQueryAssistantManager _target;

        /// <summary>
        /// The mock query assistant service
        /// </summary>
        private Mock<IQueryAssistantService> _mockQueryAssistantService;

        /// <summary>
        /// The mock chat response parser
        /// </summary>
        private Mock<IChatResponseParser> _mockChatResponseParser;

        /// <summary>
        /// The mock query assistant configuration repository
        /// </summary>
        private Mock<IQueryAssistantConfigurationRepository> _mockQueryAssistantConfigurationRepository;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<BusinessLayer.Logging.ILogger> _mockLog;

        /// <summary>
        /// The mock subsite information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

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
            _mockQueryAssistantService = new Mock<IQueryAssistantService>();
            _mockChatResponseParser = new Mock<IChatResponseParser>();
            _mockQueryAssistantConfigurationRepository = new Mock<IQueryAssistantConfigurationRepository>();
            _mockLog = new Mock<BusinessLayer.Logging.ILogger>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _target = new QueryAssistantManager(SubSiteCode.LegalIntelligence, _mockQueryAssistantService.Object, _mockChatResponseParser.Object, _mockLog.Object, _mockSubSiteInformation.Object, _mockQueryAssistantConfigurationRepository.Object)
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
        /// Scenario: Test "GetQuery" method.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Search.QueryAssistant.QueryAssistantRequest.set_Text(System.String)")]
        [TestMethod]
        public void GetQueryTest()
        {
            // Arrange
            var request = new QueryAssistantRequest { Text = "text", UserId = 1 };
            _mockQueryAssistantConfigurationRepository.Setup(x => x.GetActiveConfiguration()).Returns(GetQueryAssistantConfiguration());
            var output = Common.TestResourceHelper.GetFileData("QueryAssistantResponse.json");
            _mockQueryAssistantService.Setup(x => x.GetChatCompletions(It.IsAny<string>())).Returns(output);
            var query = @"(""McDonalds"" OR ""fastfood restaurant"") AND (""teveel alcohol"" OR ""overmatig alcoholgebruik"" OR ""alcoholintoxicatie"") AND (""aansprakelijkheid"" OR ""schadevergoeding"" OR ""letselschade"") AND (""horeca"" OR ""vergunning"" OR ""alcoholwetgeving"")";
            _mockChatResponseParser.Setup(x => x.ExtractQuery(It.IsAny<string>())).Returns(query);
            _mockChatResponseParser.Setup(x => x.ExtractLawAreas(It.IsAny<string>())).Returns(new List<string> { "Burgerlijk recht", "Verbintenissenrecht" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            ApplicationUsageLog applicationUsageLog = null;
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { applicationUsageLog = logData; });

            // Act
            var actual = _target.GetQuery(request);

            // Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.SessionId);
            Assert.AreEqual(query, actual.Query);
            Assert.IsNotNull(actual.LawAreas);
            Assert.AreEqual(2, actual.LawAreas.Count);
            Assert.IsNotNull(applicationUsageLog);
            Assert.AreEqual(EventType.QueryAssistantGenerateQuery, applicationUsageLog.EventId);
        }

        /// <summary>
        /// Scenario: Test "GetQuery" method with empty text.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetQueryWithEmptyTextTest()
        {
            // Arrange
            var request = new QueryAssistantRequest { Text = "", UserId = 1 };

            // Act
            var actual = _target.GetQuery(request);

            // Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.SessionId);
            Assert.IsNull(actual.Query);
            Assert.IsNotNull(actual.LawAreas);
            Assert.AreEqual(0, actual.LawAreas.Count);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the query assistant configuration.
        /// </summary>
        /// <returns>
        /// Returns Query assistant configuration
        /// </returns>
        private static QueryAssistantConfiguration GetQueryAssistantConfiguration()
        {
            return new QueryAssistantConfiguration { Id = 1, ModelName = "gpt-35-turbo", Temperature = 0.1f, TopP = 0.25f, SystemContent = "test", AssistantContent = "test", MaxTokens = 1500, FrequencyPenalty = 0, PresencePenalty = 0, IsActive = true, CreatedOn = DateTime.Now };
        }

        #endregion
    }
}