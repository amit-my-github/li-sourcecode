using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.PersonalHomepage;
using LI.Model.BusinessModel.Source;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Source
{
    /// <summary>
    /// Visited source logger test class
    /// </summary>
    [TestClass]
    public class VisitedSourceLoggerTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private IVisitedSourceLogger _target;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock source information provider
        /// </summary>
        private Mock<ISourceInformationProvider> _mockSourceInformationProvider;

        /// <summary>
        /// The mock source widget repository
        /// </summary>
        private Mock<IHomepageBronnenRepository> _mockHomepageBronnenRepository;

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
            _mockLogger = new Mock<ILogger>();
            _mockSourceInformationProvider = new Mock<ISourceInformationProvider>();
            _mockSourceInformationProvider.SetupAllProperties();
            _mockSourceInformationProvider.Setup(x => x.Sources).Returns(new List<string>());
            _mockSourceInformationProvider.Setup(x => x.PublicationTitleIds).Returns(new List<int>());
            _mockHomepageBronnenRepository = new Mock<IHomepageBronnenRepository>();
            _mockHomepageBronnenRepository.SetupAllProperties();
            _target = new VisitedSourceLogger(SubSiteCode.LegalIntelligence, _mockLogger.Object)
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
        /// Scenario: Test method to add log for visited source.
        /// Expectation: The LogUsageForVisitedSource to log for visited source.
        /// </summary>
        [TestMethod]
        public void LogUsageForVisitedSourceTest()
        {
            //Arrange
            var visitedSourceLoggerRequest = new VisitedSourceLoggerRequest
            {
                UserId = 1,
                SiteId = 1
            };
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            visitedSourceLoggerRequest.Sources.AddRange(new List<string> { "NJ", "NJF" });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockSourceInformationProvider.Setup(x => x.GetSourceId()).Returns(1).Verifiable();
            
            //Act
            _target.LogUsageForVisitedSource(visitedSourceLoggerRequest);

            //Assert 
            Assert.AreEqual(2, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.VisitedSource, expectedApplicationUsageLog[0].EventId);
            Assert.AreEqual("NJ", expectedApplicationUsageLog[0].VisitedSource);
            Assert.AreEqual(EventType.VisitedSource, expectedApplicationUsageLog[1].EventId);
            Assert.AreEqual("NJF", expectedApplicationUsageLog[1].VisitedSource);
        }

        /// <summary>
        /// Scenario: Test method to add log for visited source with null requset value.
        /// Expectation: Should not call LogApplicationUsage method to log data.
        /// </summary>
        [TestMethod]
        public void LogUsageForVisitedSourceWithNullTest()
        {
            //Arrange
            var visitedSourceLoggerRequest = new VisitedSourceLoggerRequest
            {
                UserId = 1
            };
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            visitedSourceLoggerRequest.Sources.AddRange(new List<string> { "NJ", "NJF" });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });

            //Act
            _target.LogUsageForVisitedSource(null);

            //Assert
            Assert.AreEqual(0, expectedApplicationUsageLog.Count);
        }

        #endregion
    }
}
