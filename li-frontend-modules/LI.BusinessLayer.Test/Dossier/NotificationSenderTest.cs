using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using Template = LI.Core.Common.Constants.Template;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Notification sender test class
    /// </summary>
    [TestClass]
    public class NotificationSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The targets
        /// </summary>
        private INotificationSender _target;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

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
            _target = new NotificationSender(SubSiteCode.LegalIntelligence, _mockMailManager.Object)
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
        /// Scenario: Test is verifying a case when all specified users within the company get 
        /// notification mail of read access on shared dossier. 
        /// Expectation: Expected result should be send to all specified users. 
        /// </summary>
        [TestMethod]
        public void SendSharingAssignedNotificationEmailReadAccessTest()
        {
            //Arrange
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            var sendNotification = new SendSharingAssignedNotificationEmail
            {
                GlobalPlaceholders = EmailTemplateglobalPlaceholder,
                TemplatePlaceholders = TemplatePlaceholders,
                TemplateKey = Template.DossierSharingGranted,
                ReadAccessMailingList = new List<string> { "user1@abc.comx", "user2@abc.comx" }
            };
            sendNotification.GlobalPlaceholders.Add(Core.Common.Constants.Placeholder.AccessRights, "GlobalPlaceholders 3");

            //Act
            _target.SendSharingAssignedNotificationEmail(sendNotification, "user3@abc.comx");

            //Assert
            _mockMailManager.Verify();

        }

        /// <summary>
        /// Scenario: Test is verifying a case when all specified users within the company get 
        /// notification mail of write access on shared dossier. 
        /// Expectation: Expected result should be send to all specified users. 
        /// </summary>
        [TestMethod]
        public void SendSharingAssignedNotificationEmailForWriteAccessTest()
        {
            //Arrange
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            var sendNotification = new SendSharingAssignedNotificationEmail
            {
                GlobalPlaceholders = EmailTemplateglobalPlaceholder,
                TemplatePlaceholders = TemplatePlaceholders,
                TemplateKey = Template.DossierSharingGranted,
                WriteAccessMailingList = new List<string> { "user1@abc.comx", "user2@abc.comx" }
            };
            sendNotification.GlobalPlaceholders.Add(Core.Common.Constants.Placeholder.AccessRights, "GlobalPlaceholders 3");
            
            //Act
            _target.SendSharingAssignedNotificationEmail(sendNotification, "user3@abc.comx");

            //Assert
            _mockMailManager.Verify();
        }

        /// <summary>
        /// Scenario: Test is verifying a case when all specified users within the company get 
        /// notification mail of removing access on shared dossier. 
        /// Expectation: Expected result should be send to all specified users. 
        /// </summary>
        [TestMethod]
        public void SendSharingRemovedNotificationEmailTest()
        {
            //Arrange
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            var sendNotification = new SendSharingRemovedNotificationEmail
            {
                GlobalPlaceholders = EmailTemplateglobalPlaceholder,
                TemplatePlaceholders = TemplatePlaceholders,
                TemplateKey = Template.DossierSharingGranted,
                RemoveShareEmails = new List<string> { "user1@abc.comx", "user2@abc.comx" }
            };
            sendNotification.GlobalPlaceholders.Add(Core.Common.Constants.Placeholder.AccessRights, "GlobalPlaceholders 3");

            //Act
            _target.SendSharingRemovedNotificationEmail(sendNotification, "user3@abc.comx");

            //Assert
            _mockMailManager.Verify();
        }

        /// <summary>
        /// Scenario: Test is verifying a case when all 
        /// specified users outside the company get 
        /// notification mail of read access on shared dossier. 
        /// Expectation: Expected result should be send to all 
        /// specified users outside the company. 
        /// </summary>
        [TestMethod]
        public void SendExternalCompanyDossierSharingMailForAwaitedTest()
        {
            //Arrange
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            var externalCompanyDossier = new ExternalCompanyDossierSharing
            {
                GlobalPlaceholders = EmailTemplateglobalPlaceholder,
                DossierName = "Test Dossier-1",
                Owner = "User1",
                OwnerEmail = "user1@abc.comx",
                DossierId = 1,
                AdminEmail = new List<string> { "admin1@abc.comx" },
                SharedDossierEmails = new List<SharedDossierEmailInformation>
                {
                    new SharedDossierEmailInformation { ApprovalStatus = ExternalDossierSharingApprovalStatus.Awaited,AccessRights = SharingAccessType.Read,Email   = "user1@test.comx",RemoveOrAssign  = "A",UserId = 1},
                    new SharedDossierEmailInformation { ApprovalStatus = ExternalDossierSharingApprovalStatus.Awaited,AccessRights = SharingAccessType.Read,Email   = "user2@test.comx",RemoveOrAssign  = "A",UserId = 1},
                    new SharedDossierEmailInformation { ApprovalStatus = ExternalDossierSharingApprovalStatus.Awaited,AccessRights = SharingAccessType.Read,Email   = "user3@test.comx",RemoveOrAssign  = "A",UserId = 1}
                }
            };

            //Act
            var actual = _target.SendExternalCompanyDossierSharingMail(externalCompanyDossier);

            //Assert
            _mockMailManager.Verify();
            Assert.AreEqual(ResponseStatus.InvitationEmailsSentSuccessfully, actual);

        }

        /// <summary>
        /// Scenario: Test is verifying a case when all specified users get 
        /// notification mail of read access on shared dossier. 
        /// Expectation: Expected result should be send to all 
        /// specified users outside the company. 
        /// </summary>
        [TestMethod]
        public void SendExternalCompanyDossierSharingMailForAcceptedTest()
        {
            //Arrange
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            var externalCompanyDossier = new ExternalCompanyDossierSharing
            {
                GlobalPlaceholders = EmailTemplateglobalPlaceholder,
                DossierName = "Test Dossier-1",
                Owner = "User1",
                OwnerEmail = "user1@abc.comx",
                DossierId = 1,
                AdminEmail = new List<string> { "admin1@abc.comx" },
                SharedDossierEmails = new List<SharedDossierEmailInformation>
                {
                    new SharedDossierEmailInformation { ApprovalStatus = ExternalDossierSharingApprovalStatus.Accepted,AccessRights = SharingAccessType.Read,Email   = "user1@test.comx",RemoveOrAssign  = "A",UserId = 1},
                    new SharedDossierEmailInformation { ApprovalStatus = ExternalDossierSharingApprovalStatus.Accepted,AccessRights = SharingAccessType.Read,Email   = "user2@test.comx",RemoveOrAssign  = "A",UserId = 1},
                    new SharedDossierEmailInformation { ApprovalStatus = ExternalDossierSharingApprovalStatus.Accepted,AccessRights = SharingAccessType.Read,Email   = "user3@test.comx",RemoveOrAssign  = "A",UserId = 1}
                }
            };

            //Act
            var actual = _target.SendExternalCompanyDossierSharingMail(externalCompanyDossier);

            //Assert
            _mockMailManager.Verify();
            Assert.AreEqual(ResponseStatus.InvitationEmailsSentSuccessfully, actual);
        }

        /// <summary>
        /// Scenario: Test is verifying a case when remove access from shared dossier. 
        /// Expectation: Expected result should be same. 
        /// </summary>
        [TestMethod]
        public void SendRemoveWhitelistUserDomainMailTest()
        {
            //Arrange
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            var externalDossierWhitelist = new SendExternalDossierWhitelistRemoveData
            {
                GlobalPlaceholders = EmailTemplateglobalPlaceholder,
                DossierName = "Test Dossier-1",
                OwnerEmail = "user1@abc.comx",
                CompanyName = "Tested-Company",
                UserEmail = "user1@test.comx"
            };

            //Act
            var actual = _target.SendRemoveWhitelistUserDomainMail(externalDossierWhitelist);

            //Assert
            _mockMailManager.Verify();
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test is verifying a case when remove access from shared dossier. 
        /// Expectation: Expected result should be same. 
        /// </summary>
        [TestMethod]
        public void SendRemoveWhitelistUserDomainMailNullableTest()
        {
            //Arrange
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            //Act
            var actual = _target.SendRemoveWhitelistUserDomainMail(null);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test is verifying a case when user approvied the confirmation 
        /// of shared dossier. 
        /// Expectation: Mail should be send to the company admin. 
        /// </summary>
        [TestMethod]
        public void ApprovalNotificationMailTest()
        {
            //Arrange
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            var externalCompanyDossier = new ExternalCompanyDossierSharing
            {
                GlobalPlaceholders = EmailTemplateglobalPlaceholder,
                DossierName = "Test Dossier-1",
                Owner = "User1",
                OwnerEmail = "user1@abc.comx",
                DossierId = 1,
                AdminEmail = new List<string> { "admin1@abc.comx" }
            };

            //Act
            _target.ApprovalNotificationMail(externalCompanyDossier, "TestedUser-1", ExternalDossierSharingApprovalStatus.Rejected);

            //Assert
            _mockMailManager.Verify();
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the email templateglobal placeholder.
        /// </summary>
        /// <value>
        /// The email templateglobal placeholder.
        /// </value>
        private static Dictionary<string, string> EmailTemplateglobalPlaceholder
        {
            get
            {
                var globalPlaceholders = new Dictionary<string, string>
                {
                    {"test GlobalPlaceholders1", "GlobalPlaceholders 1"},
                    {"test GlobalPlaceholders2", "GlobalPlaceholders 2"}
                };
                return globalPlaceholders;
            }
        }

        /// <summary>
        /// Gets the template place holders.
        /// </summary>
        /// <value>
        /// The template place holders.
        /// </value>
        private static Dictionary<string, string> TemplatePlaceholders
        {
            get
            {
                return new Dictionary<string, string>
                    {
                        {"Name", "test"},
                        {"EmailAddress", "test@test.comx"},
                        {"SubjectText", "This is test"},
                        {"MessageText", "test message"},
                        {"FeedbackType", "Support"},
                        { Core.Common.Constants.Placeholder.AccessRights,"AcessRight" }
                    };
            }
        }

        #endregion

    }
}