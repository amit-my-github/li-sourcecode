using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using ILogger = LI.BusinessLayer.Search.TextSearch.ILogger;

namespace LI.BusinessLayer.Test.Search.TextSearch
{
    /// <summary>
    /// Logger test case.
    /// </summary>
    [TestClass]
    public class LoggerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILogger _target;

        /// <summary>
        /// The mock application usage logger
        /// </summary>
        private Mock<IAppUsageLogger> _mockAppUsageLogger;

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
            _mockAppUsageLogger = new Mock<IAppUsageLogger>();
            _target = new Logger("LI", _mockAppUsageLogger.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockAppUsageLogger.SetupGet(x => x.NavigationFilters).Returns(new List<string>());
            _mockAppUsageLogger.SetupGet(x => x.LawAreas).Returns(new List<string>());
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
        /// Scenario: Test the log usage function.
        /// Expectation: Call the application usage log function.
        /// </summary>
        [TestMethod]
        public void LogUsageTest()
        {
            //Arrange 
            _mockAppUsageLogger.Setup(x => x.LogUsage()).Verifiable();
            _target.NavigationFilters.Add("Source:AB");

            //Act
            _target.LogUsage();

            //Assert
            _mockAppUsageLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test LogResponse method.
        /// Expectation: LogResponse method should be called.
        /// </summary>
        [TestMethod]
        public void LogResponseTest()
        {
            //Arrange
            var result = new SolrResult
            {
                Header = new ResponseHeader
                {
                    RawOutput = "{\"params\":{\"userQuery\":\"gw\"}}"
                }
            };
            _mockAppUsageLogger.Setup(x => x.LogResponse(It.IsAny<SolrResult>())).Verifiable();
            
            //Act
            _target.LogResponse(result);

            //Assert
            _mockAppUsageLogger.Verify();
        }

        #endregion
    }
}
