using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Test class for custom filter notification sender.
    /// </summary>
    [TestClass]
    public class CustomFilterNotificationSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICustomFilterNotificationSender _target;
        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock pre selection profiles repository
        /// </summary>
        private Mock<IPreSelectionProfilesRepository> _mockPreSelectionProfilesRepository;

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
            _mockPreSelectionProfilesRepository = new Mock<IPreSelectionProfilesRepository>();
            _mockMailManager = new Mock<IMailManager>();
            _mockMailManager.SetupAllProperties();
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _target = new CustomFilterNotificationSender(subSiteCode, _mockMailManager.Object, _mockPreSelectionProfilesRepository.Object)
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
        /// Scenario: When custom filter sharing is removed by owner then shared user should be intimated with mail.
        /// Expectation: Send mail function should be call.
        ///</summary>
        [TestMethod]
        public void MailtoSharedUsersTest()
        {
            //Arrange
            const string filterName = "Test";
            var actualEmail = OwnerInformation.Email;
            var sharedUserEmails = new Collection<string> { "test@gtl.comx", "xyz@gtl.comx" };
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterName(It.IsAny<int>())).Returns(filterName);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterOwnerInformation(It.IsAny<int>())).Returns(OwnerInformation);

            //Act
            _target.MailToSharedUsers(1, sharedUserEmails);

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Callback((MailData m) => { actualEmail = m.FromEmail; });
        }

        /// <summary>
        /// Scenario: When custom filter sharing is removed by owner then shared user should be empty cc email.
        /// Expectation: Send mail function should be call.
        ///</summary>
        [TestMethod]
        public void MailtoSharedUsersCcTest()
        {
            //Arrange
            const string filterName = "Test";
            var sharedUserEmails = new Collection<string> { "test@gtl.comx", "xyz@gtl.comx" };
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterName(It.IsAny<int>())).Returns(filterName);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterOwnerInformation(It.IsAny<int>())).Returns(OwnerInformationWithEmptyEmail);

            //Act
            _target.MailToSharedUsers(1, sharedUserEmails);

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Callback((MailData m) => { OwnerInformationWithEmptyEmail.Email = m.Cc; });
        }

        /// <summary>
        /// Scenario: When custom filter sharing is removed by owner then shared user should be intimated with mail for null data.
        /// Expectation: Send mail function should not be call.
        ///</summary>
        [TestMethod]
        public void MailtoSharedUsersWithNullTest()
        {
            //Arrange
            var sharedUserEmails = new Collection<string> { "test@gtl.comx", "xyz@gtl.comx" };
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterOwnerInformation(It.IsAny<int>())).Returns((AppUser)null);

            //Act
            _target.MailToSharedUsers(1, sharedUserEmails);

            //Assert
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When custom filter sharing is removed by owner mail with custom filter id 0
        /// Expectation: Send mail function should not be call
        /// </summary>
        [TestMethod]
        public void MailtoSharedUsersWithZeroCustomFilterIdIdTest()
        {
            //Arrange
            var sharedUserEmails = new Collection<string> { "test@gtl.comx", "xyz@gtl.comx" };
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            _target.MailToSharedUsers(0, sharedUserEmails);

            //Assert
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When custom filter sharing is removed notification by owner mail with custom filter
        /// Expectation: Send mail function should be call
        /// </summary>
        [TestMethod]
        public void SendSharingRemovedNotificationMailTest()
        {
            //Arrange
            const string sharedUserEmail = "test@gtl.comx";
            const string ownerName = "user1";
            const string profileName = "profile1";
            var customFilterEmailDetails = new List<CustomFilterEmailDetail>
            {
                new CustomFilterEmailDetail
                {
                    UserId = 1,
                    EmailAddress = "test1@testx.com",
                    Department = "IT",
                    AccessRight = SharingAccessType.Read,
                    IsRemove = false
                },
                new CustomFilterEmailDetail
                {
                    UserId = 1,
                    EmailAddress = "test2@testx.com",
                    Department = "IT",
                    AccessRight = SharingAccessType.Write,
                    IsRemove = false
                }
            };
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            _target.SendSharingRemovedNotificationMail(customFilterEmailDetails, ownerName, profileName, sharedUserEmail, EmailTemplateGlobalPlaceholder());

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: When custom filter sharing assign notification by owner mail with custom filter.
        /// Expectation: Send mail function should be call
        /// </summary>
        [TestMethod]
        public void SendSharingAssignedNotificationMailTest()
        {
            //Arrange
            const string sharedUserEmail = "test@gtl.comx";
            const string ownerName = "user1";
            const string profileName = "profile1";
            var customFilterEmailDetails = new List<CustomFilterEmailDetail>
            {
                new CustomFilterEmailDetail
                {
                    UserId = 1,
                    EmailAddress = "test1@testx.com",
                    Department = "IT",
                    AccessRight = SharingAccessType.Read,
                    IsRemove = false
                },
                new CustomFilterEmailDetail
                {
                    UserId = 1,
                    EmailAddress = "test2@testx.com",
                    Department = "IT",
                    AccessRight = SharingAccessType.Write,
                    IsRemove = false
                }
            };
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            _target.SendSharingAssignedNotificationMail(customFilterEmailDetails, ownerName, profileName, sharedUserEmail, EmailTemplateGlobalPlaceholder());

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(2));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Emails the template Global placeholder.
        /// </summary>
        /// <returns>
        /// Returns place holder dictionary
        /// </returns>
        private static Dictionary<string, string> EmailTemplateGlobalPlaceholder()
        {
            var globalPlaceholders = new Dictionary<string, string>
            {
                { Core.Common.Constants.Placeholder.GlobalLoggedInUserEmail, "GlobalPlaceholders 1"},
                {Core.Common.Constants.Placeholder.GlobalBasicImagePath, "GlobalPlaceholders 2"}
            };
            return globalPlaceholders;
        }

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

        #endregion
    }
}
