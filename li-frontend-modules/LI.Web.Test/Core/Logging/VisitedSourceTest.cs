using LI.Core.Extensions;
using LI.Model.BusinessModel.Source;
using LI.Web.Core.Logging;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;

namespace LI.Web.Test.Core.Logging
{
    /// <summary>
    /// Visited source test class
    /// </summary>
    [TestClass]
    public class VisitedSourceTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private VisitedSource _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            _target = new VisitedSource
            {
                VisitedSourceLoggerService = MockVisitedSourceLoggerService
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
        /// Scenario: Test "LogUsageForVisitedSource" method to log visited source data.
        /// Expectation: LogUsageForVisitedSource service method should be call.
        /// </summary>
        [TestMethod]
        public void LogUsageForVisitedSourceTest()
        {
            //Arrange
            var visitedSourceLoggerRequest = new VisitedSourceLoggerRequest
            {
                UserId = 1
            };
            visitedSourceLoggerRequest.Sources.AddRange(new List<string> { "NJ", "NJF" });
            MockVisitedSourceLoggerService.Expect(x => x.LogUsageForVisitedSource(visitedSourceLoggerRequest)).IgnoreArguments();

            //Act
            _target.LogUsageForVisitedSource(new List<string> { "NJ", "NJF" });

            //Assert
            MockVisitedSourceLoggerService.VerifyAllExpectations();
        }

        #endregion
    }
}
