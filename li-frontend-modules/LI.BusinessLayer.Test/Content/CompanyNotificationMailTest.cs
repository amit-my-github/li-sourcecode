using LI.BusinessLayer.Company.Cleanup;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Model.BusinessModel.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Content
{
    /// <summary>
    /// Company email notification test class         
    /// </summary>
    [TestClass]
    public class CompanyNotificationMailTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The template
        /// </summary>
        private Mock<ITemplate> _template;

        /// <summary>
        /// The target
        /// </summary>
        private ICleanupNotification _target;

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
            _mockMailManager = new Mock<IMailManager>();
            _template = new Mock<ITemplate>();
            _target = new CleanupNotification(SubSiteCode.DefaultSubSiteCode, _mockMailManager.Object, _template.Object)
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
        /// Scenario: Test method to send company email notification.
        /// Expectation: Result should be true
        /// </summary>
        [TestMethod]
        public void SendCompanyNotificationTest()
        {
            //Arrange
            const string fileName = "test";
            var batchJobDetail = new BatchJob { ToRecipients = "admin@li.comx", CcRecipients = "admin@li.comx" };
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);

            //Act
            var actual = _target.SendCompanyCleanupNotification(FileByte, CleanupMode.Process, fileName, batchJobDetail);

            //Assert
            Assert.AreEqual(true, actual);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the file byte.
        /// </summary>
        /// <value>
        /// The file byte.
        /// </value>
        private static byte[] FileByte => Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==");

        #endregion
    }
}
