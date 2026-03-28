using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using Template = LI.Core.Common.Constants.Template;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Test class for alert notification sender.
    /// </summary>
    [TestClass]
    public class AlertNotificationSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertNotificationSender _target;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock shared alert repository
        /// </summary>
        private Mock<ISharedAlertRepository> _mockSharedAlertRepository;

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
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockSharedAlertRepository = new Mock<ISharedAlertRepository>();
            _mockMailManager = new Mock<IMailManager>();
            _mockMailManager.SetupAllProperties();
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _target = new AlertNotificationSender(subSiteCode, _mockMailManager.Object, _mockAlertRepository.Object, _mockSharedAlertRepository.Object)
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
        /// Scenario: When alert sharing is removed by owner then shared user should be intimated with mail.
        /// Expectation: Send mail function should be call.
        ///</summary>
        [TestMethod]
        public void MailtoSharedUsersTest()
        {
            //Arrange
            const string alertName = "Test";
            var requestData = new AlertEmailSubscriptionRequest
            {
                AlertId = 1
            };
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertNameById(It.IsAny<int>())).Returns(alertName);
            _mockAlertRepository.Setup(x => x.GetAlertOwnerInformation(It.IsAny<int>())).Returns(OwnerInformation);
            _mockSharedAlertRepository.Setup(x => x.GetAlertSharedUserEmails(It.IsAny<int>())).Returns(SharedUserEmails);

            //Act
            _target.MailToSharedUsers(requestData.AlertId);

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Callback((MailData m) => { BasicInformation.Email = m.FromEmail; });
        }

        /// <summary>
        /// Scenario: When alert sharing is removed by owner then shared user should be intimated with mail without owner email.
        /// Expectation: Send mail function should be call.
        ///</summary>
        [TestMethod]
        public void MailtoSharedUsersWithoutCcTest()
        {
            //Arrange
            const string alertName = "Test";
            var requestData = new AlertEmailSubscriptionRequest
            {
                AlertId = 1
            };
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertNameById(It.IsAny<int>())).Returns(alertName);
            _mockAlertRepository.Setup(x => x.GetAlertOwnerInformation(It.IsAny<int>())).Returns(OwnerInformationWithEmptyEmail);
            _mockSharedAlertRepository.Setup(x => x.GetAlertSharedUserEmails(It.IsAny<int>())).Returns(SharedUserEmails);

            //Act
            _target.MailToSharedUsers(requestData.AlertId);

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Callback((MailData m) => { OwnerInformationWithEmptyEmail.Email = m.FromEmail; });
        }

        /// <summary>
        /// Scenario: When alert sharing is removed by owner then shared user should be intimated with mail for null data.
        /// Expectation: Send mail function should not be call.
        ///</summary>
        [TestMethod]
        public void MailtoSharedUsersWithNullTest()
        {
            //Arrange
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertOwnerInformation(It.IsAny<int>())).Returns((AppUser)null);

            //Act
            _target.MailToSharedUsers(1);

            //Assert
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
        }


        /// <summary>
        /// Scenario: When alert sharing is removed by owner mail with alert id 0
        /// Expectation: Send mail function should not be call
        ///</summary>
        [TestMethod]
        public void MailtoSharedUsersWithZeroAlertIdTest()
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
                TemplateKey = Template.AlertSharingGranted
            };
            sendNotification.RemoveShareEmails.AddRange(new List<string> { "user1@abc.comx", "user2@abc.comx" });
            sendNotification.GlobalPlaceholders.AddRange(EmailTemplateglobalPlaceholder);
            sendNotification.TemplatePlaceholders.AddRange(TemplatePlaceholders);
            sendNotification.GlobalPlaceholders.Add(Core.Common.Constants.Placeholder.AccessRights, "GlobalPlaceholders 3");

            //Act
            _target.SendSharingRemovedNotificationEmail(sendNotification, "user3@abc.comx");

            //Assert
            _mockMailManager.Verify();
        }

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
                TemplateKey = Template.DossierSharingGranted
            };
            sendNotification.ReadAccessMailingList.AddRange(new List<string> { "user1@abc.comx", "user2@abc.comx" });
            sendNotification.GlobalPlaceholders.AddRange(EmailTemplateglobalPlaceholder);
            sendNotification.TemplatePlaceholders.AddRange(TemplatePlaceholders);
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
                TemplateKey = Template.DossierSharingGranted
            };
            sendNotification.WriteAccessMailingList.AddRange(new List<string> { "user1@abc.comx", "user2@abc.comx" });
            sendNotification.GlobalPlaceholders.AddRange(EmailTemplateglobalPlaceholder);
            sendNotification.TemplatePlaceholders.AddRange(TemplatePlaceholders);
            sendNotification.GlobalPlaceholders.Add(Core.Common.Constants.Placeholder.AccessRights, "GlobalPlaceholders 3");

            //Act
            _target.SendSharingAssignedNotificationEmail(sendNotification, "user3@abc.comx");

            //Assert
            _mockMailManager.Verify();
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the basic information.
        /// </summary>
        /// <value>
        /// The basic information.
        /// </value>
        public static AppUserDTO BasicInformation => new AppUserDTO { UserID = 1, FullName = "Abc", Email = "abc@gtl.comx", CompanyName = "test", CompID = 526, IsEmailVerified = true, AlternativeUserID = "test@test.com" };

        /// <summary>
        /// Gets the owner information.
        /// </summary>
        /// <value>
        /// The owner information.
        /// </value>
        private static AppUser OwnerInformation
        {
            get
            {
                var ownerInformation = new AppUser
                {
                    Email = "owner@gtl.comx",
                    FullName = "Dummy"
                };
                return ownerInformation;
            }
        }

        /// <summary>
        /// Gets the owner information with empty email.
        /// </summary>
        /// <value>
        /// The owner information with empty email.
        /// </value>
        private static AppUser OwnerInformationWithEmptyEmail
        {
            get
            {
                var ownerInformation = new AppUser
                {
                    Email = "",
                    FullName = "Dummy"
                };
                return ownerInformation;
            }
        }

        /// <summary>
        /// Gets the shared user emails.
        /// </summary>
        /// <value>
        /// The shared user emails.
        /// </value>
        private static ICollection<string> SharedUserEmails => new List<string>
        {
            "abc@gtl.comx","xyz@gtl.comx"
        };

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
