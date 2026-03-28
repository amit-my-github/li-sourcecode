using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// External dossier notification sender test class
    /// </summary>
    [TestClass]
    public class ExternalDossierNotificationSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IExternalDossierNotificationSender _target;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock shared dossier repository
        /// </summary>
        private Mock<ISharedDossierRepository> _mockSharedDossierRepository;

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

            _mockSharedDossierRepository = new Mock<ISharedDossierRepository>();
            _mockMailManager = new Mock<IMailManager>();
            _target = new ExternalDossierNotificationSender(SubSiteCode.LegalIntelligence, _mockMailManager.Object, _mockSharedDossierRepository.Object)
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
        /// Scenario: Method verifying a test for sending a mail to those user whose status changed as approved.
        /// Expectation: Expected status of sendStatusChangeNotificationToUser should be true.
        /// </summary>
        [TestMethod]
        public void SendApprovedNotificationToUserTest()
        {
            //Arrange
            _mockSharedDossierRepository.Setup(x => x.GetApprovalNotificationDetail(It.IsAny<long>())).Returns(SharedDossierInfo);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);

            //Act
            var actual = _target.SendStatusChangeNotificationToUser(101, ExternalDossierSharingApprovalStatus.Accepted, null);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Method verifying a test for sending a mail to those user whose status changed as rejected
        /// Expectation: Mail should be send to user 
        /// </summary>
        [TestMethod]
        public void SendRejectedNotificationToUserTest()
        {
            //Arrange
            _mockSharedDossierRepository.Setup(x => x.GetApprovalNotificationDetail(It.IsAny<long>())).Returns(InvitationAcceptedUserInfo);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);

            //Act
            var actual = _target.SendStatusChangeNotificationToUser(101, ExternalDossierSharingApprovalStatus.Rejected, null);

            //Assert
            Assert.AreEqual(true, actual);

        }

        /// <summary>
        /// Scenario: Method verifying a test for sending a mail to those user whose status changed as rejected.
        /// Expectation: No mail send to user 
        /// </summary>
        [TestMethod]
        public void SendRejectedNotificationForUnacceptedUserTest()
        {
            //Arrange
            _mockSharedDossierRepository.Setup(x => x.GetApprovalNotificationDetail(It.IsAny<long>())).Returns(SharedDossierInfo);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(false);

            //Act
            var actual = _target.SendStatusChangeNotificationToUser(101, ExternalDossierSharingApprovalStatus.Rejected, null);

            //Assert
            Assert.AreEqual(false, actual);

        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the shared dossier information.
        /// </summary>
        /// <value>
        /// The shared dossier information.
        /// </value>
        private static SharedDossierDTO SharedDossierInfo
        {
            get
            {
                return new SharedDossierDTO
                    {
                        DossierID = 101,
                        UserID = 11810,
                        AccessRights = SharingAccessType.Write,
                        AddedFrom = DossierSharingAddedFromType.External,
                        IsInvitationAccepted = null,
                        EmailAddress = "shareduser@li.comx",
                        DossierName = "Tested Dossier",
                        OwnerEmailAddress = "owneruser@yxz.comx",
                        OwnerFullName = "Test user"

                    };

            }
        }

        /// <summary>
        /// Gets the invitation accepted user information.
        /// </summary>
        /// <value>
        /// The invitation accepted user information.
        /// </value>
        private static SharedDossierDTO InvitationAcceptedUserInfo
        {
            get
            {
                return new SharedDossierDTO
                {
                    DossierID = 101,
                    UserID = 11810,
                    AccessRights = SharingAccessType.Write,
                    AddedFrom = DossierSharingAddedFromType.External,
                    IsInvitationAccepted = true,
                    EmailAddress = "shareduser@li.comx",
                    DossierName = "Tested Dossier",
                    OwnerEmailAddress = "owneruser@yxz.comx",
                    OwnerFullName = "Test user"

                };

            }
        }

        #endregion

    }
}
