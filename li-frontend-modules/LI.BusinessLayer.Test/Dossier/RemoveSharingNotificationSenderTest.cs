using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Test class for remove sharing notification sender
    /// </summary>
    [TestClass]
    public class RemoveSharingNotificationSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IRemoveSharingNotificationSender _target;

        /// <summary>
        /// The mock remove sharing notification helper
        /// </summary>
        private Mock<IRemoveSharingNotificationHelper> _mockRemoveSharingNotificationHelper;

        /// <summary>
        /// The mockdossier permalink
        /// </summary>
        private Mock<IDossierPermalink> _mockdossierPermalink;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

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
            _mockRemoveSharingNotificationHelper = new Mock<IRemoveSharingNotificationHelper>();
            _mockRemoveSharingNotificationHelper.SetupAllProperties();
            _mockdossierPermalink = new Mock<IDossierPermalink>();
            _mockdossierPermalink.SetupAllProperties();
            _mockMailManager = new Mock<IMailManager>();
            _mockMailManager.SetupAllProperties();
            _target = new RemoveSharingNotificationSender("LI", _mockRemoveSharingNotificationHelper.Object, _mockMailManager.Object, _mockdossierPermalink.Object)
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
        /// Scenario: When dossier sharing is removed by owner mail with dossierid 0
        /// Expectation: Send mail function should not be call
        ///</summary>
        [TestMethod]
        public void MailtoSharedUsersWithDossierIdZeroTest()
        {
            //Arrange
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            _target.MailToSharedUsers(0);

            //Assert
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When dossier sharing is removed by owner then shared user should be intimated with mail
        /// Expectation: Send mail function should be call
        ///</summary>
        [TestMethod]
        public void MailtoSharedUsersTest()
        {
            //Arrange
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockRemoveSharingNotificationHelper.Setup(x => x.GetDataForMailToSharedUsers(It.IsAny<long>())).Returns(NotificationData);

            //Act
            _target.MailToSharedUsers(1);

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: When dossier sharing is removed by owner then shared user should be intimated with mail for null data
        /// Expectation: Send mail function should not be call
        ///</summary>
        [TestMethod]
        public void MailtoSharedUsersWithNullTest()
        {
            //Arrange
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockRemoveSharingNotificationHelper.Setup(x => x.GetDataForMailToSharedUsers(It.IsAny<long>())).Returns((RemoveSharingNotificationData) null);

            //Act
            _target.MailToSharedUsers(1);

            //Assert
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the notification data.
        /// </summary>
        /// <value>
        /// The notification data.
        /// </value>
        private static RemoveSharingNotificationData NotificationData
        {
            get
            {
                return new RemoveSharingNotificationData
                    {
                        DossierName = "Test",
                        OwnerEmail = "test@owner.comx",
                        OwnerName = "Test owner",
                        SharedUserEmail = "test@shared.comx",
                        SharedUserName = "Test shared",
                        SharedUserList = new List<string> { "test@shared1.comx", "test@shared1.comx" }
                    };
            }
        }

        #endregion
    }
}