using LI.AlertsSender.Log;
using LI.AlertsSender.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.AlertsSender.Test
{
    /// <summary>
    /// Sender processor test class
    /// </summary>
    [TestClass]
    public class SenderProcessorTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>

        private ISenderProcessor _target;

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
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new SenderProcessor
            {
                SubSiteInformation = MockSubSiteInformation.Object,
                AlertSenderUserProvider = MockAlertSenderUserProvider.Object,
                Logger = MockLogger.Object,
                UserProcessor = MockUserProcessor.Object,
                AwarenessBoxManager = MockAwarenessBoxManager.Object,
                FeatureAccessProvider = MockFeatureAccessProvider.Object
            };
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            _target = null;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Method for verifying user specific processing.  
        /// Expectation: Expected method call should be same.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void InitiateSenderProcessTest()
        {
            //Arrange
            var users = new List<int> {11810, 11062, 11109};
            MockSubSiteInformation.Setup(x => x.GetDefaultSite()).Returns(Common.TestData.SiteInformation);
            MockAlertSenderUserProvider.Setup(x => x.GetUserIds(It.IsAny<List<int>>(), It.IsAny<List<int>>())).Returns(users);
            MockUserProcessor.Setup(x => x.Process(It.IsAny<int>(), It.IsAny<List<int>>()));
            MockAwarenessBoxManager.Setup(x => x.Commit());

            //Act
            _target.InitiateProcess(new List<int> { 6252, 6516 }, new List<int> { 11810 });

            //Assert
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce, "Method call should be same");
            MockUserProcessor.Verify(x => x.Process(It.IsAny<int>(), It.IsAny<List<int>>()), Times.Exactly(users.Count));
        }

        /// <summary>
        /// Scenario: Method for verifying a case when 
        /// a specific user has no alert mail pending.  
        /// Expectation: Expected method call should be same.
        ///</summary>
        [TestMethod]
        public void PendingAlertTest()
        {
            //Arrange

            MockSubSiteInformation.Setup(x => x.GetDefaultSite()).Returns(Common.TestData.SiteInformation);
            MockAlertSenderUserProvider.Setup(x => x.GetUserIds(It.IsAny<List<int>>(), It.IsAny<List<int>>())).Returns(new List<int>());
            MockUserProcessor.Setup(x => x.Process(It.IsAny<int>(), It.IsAny<List<int>>()));
            MockAwarenessBoxManager.Setup(x => x.Commit());

            //Act
            _target.InitiateProcess(new List<int> { 6252, 6516 }, new List<int> { 11810 });

            //Assert
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce, "Method call should be same");
        }
        
        #endregion
    }
}
