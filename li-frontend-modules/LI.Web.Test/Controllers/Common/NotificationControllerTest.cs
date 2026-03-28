using LI.Core.Common.Constants.Messaging.Communication;
using LI.Model.BusinessModel.Messaging.Communication;
using LI.ServiceProxy.Messaging;
using LI.Web.Controllers.Common;
using LI.Web.Core.General;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Common
{
    /// <summary>
    /// Notification controller test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class NotificationControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private NotificationController _target;

        /// <summary>
        /// The mock notification service proxy
        /// </summary>
        private INotificationServiceProxy _mockNotificationServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockNotificationServiceProxy = MockRepository.GenerateMock<INotificationServiceProxy>();
            _target = new NotificationController
            {
                NotificationService = _mockNotificationServiceProxy
            };
            InitializeController(_target);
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
        /// Scenario: Test GetNotificationsByUser method
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetNotificationsByUserTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            _mockNotificationServiceProxy.Expect(x => x.GetNotificationsByUser(1)).Return(new List<NotificationDetail>
            {
                new NotificationDetail
                {
                    MessageType = MessageType.Default,
                    MessageText = "Test"
                }
            }).IgnoreArguments();

            //Act
            var actual = _target.GetNotificationsByUser() as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(1, ((List<NotificationDetail>)actual.Data).Count);
        }

        #endregion
    }
}