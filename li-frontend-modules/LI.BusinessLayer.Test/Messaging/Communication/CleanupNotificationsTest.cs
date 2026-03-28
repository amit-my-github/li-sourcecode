using LI.BusinessLayer.Messaging.Communication;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Messaging.Communication;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Messaging.Communication
{
    /// <summary>
    /// Cleanup notifications test class
    /// </summary>
    [TestClass]
    public class CleanupNotificationsTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private CleanupNotifications _target;

        /// <summary>
        /// The mock notification repository
        /// </summary>
        private Mock<INotificationRepository> _mockNotificationRepository;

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
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockNotificationRepository = new Mock<INotificationRepository>();
            _target = new CleanupNotifications(SubSiteCode.LegalIntelligence, _mockNotificationRepository.Object)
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
        /// Scenario: Test method to verify Cleanup method.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void CleanupSuccessTest()
        {
            //Arrange
            _mockNotificationRepository.Setup(x => x.DeleteOldNotifications()).Verifiable();

            //Act
            _target.Cleanup();

            //Assert
            _mockNotificationRepository.Verify(x => x.DeleteOldNotifications(), Times.Once);
        }

        #endregion
    }
}
