using LI.BusinessLayer.Document;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Logger test class.
    /// </summary>
    [TestClass]
    public class LoggerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private Logger _target;

        /// <summary>
        /// The mock logeer
        /// </summary>
        private Mock<BusinessLayer.Logging.ILogger> _mockLog;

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
            _mockLog = new Mock<BusinessLayer.Logging.ILogger>();
            _target = new Logger(SubSiteCode.LegalIntelligence, _mockLog.Object)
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
         /// Scenario: Test app usage log.
         /// Expectation: Successfully app usage log will be added.
         /// </summary>
         [TestMethod]
        public void ApplicationUsageLogTest()
         {
             //Arrange
             _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

             //Act
             _target.ApplicationUsageLog(ApplicationUsageLog);

             //Assert
             _mockLog.Verify();
         }

        /// <summary>
        /// Gets the application usage log.
        /// </summary>
        /// <value>
        /// The application usage log.
        /// </value>
        private static ApplicationUsageLog ApplicationUsageLog
        {
            get
            {
                return new ApplicationUsageLog
                    {
                        UserId = 1,
                        EventId = 10,
                        Department = "Dep",
                        FunctionArea = "fun",
                        IsUserDataSet = true,
                        ChangesMadeByUserId = 10,
                        SubSiteId = 1,
                        CompanyId = 14
                    };
            }
        }

        #endregion
    }
}
