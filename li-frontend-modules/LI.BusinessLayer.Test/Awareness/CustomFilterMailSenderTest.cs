using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Custom filter mail sender test
    /// </summary>
    [TestClass]
    public class CustomFilterMailSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICustomFilterMailSender _target;

        /// <summary>
        /// The mock pre selection profiles repository
        /// </summary>
        private Mock<IPreSelectionProfilesRepository> _mockPreSelectionProfilesRepository;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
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
            _mockPreSelectionProfilesRepository.SetupAllProperties();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAppUserRepository.SetupAllProperties();
            _mockMailManager = new Mock<IMailManager>();
            _mockMailManager.SetupAllProperties();
            _target = new CustomFilterMailSender("LI", _mockMailManager.Object , _mockAppUserRepository.Object ,_mockPreSelectionProfilesRepository.Object)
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

        #region Method

        /// <summary>
        /// Scenario: Test method send with old ownerid zero.
        /// Expectation: Verify send mail method should not execute.
        /// </summary>
        [TestMethod]
        public void SendWithOldOwnerIdZeroTest()
        {
            //Act
            _target.Send(0,1,1);

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method send with customFilterId zero.
        /// Expectation: Verify send mail method should not execute.
        /// </summary>
        [TestMethod]
        public void SendWithCustomFilterIdZeroTest()
        {
            //Act
            _target.Send(1, 0, 1);

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method send with new ownerid zero.
        /// Expectation: Verify send mail method should not execute.
        /// </summary>
        [TestMethod]
        public void SendWithNewOwnerIdZeroTest()
        {
            //Act
            _target.Send(1, 1, 0);

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method send.
        /// Expectation: Verify send mail method should be execute.
        /// </summary>
        [TestMethod]
        public void SendTest()
        {
            //Arrange
            MailData actualMailData = null;
            const string fromEmailName = "Legal Intelligence";
            const string fromEmailAddress = "noreply@legalintelligence.com";
            _mockAppUserRepository.SetupSequence(x => x.GetUserDetail(It.IsAny<int>())).Returns(new AppUserDTO {FullName = "OldUser", Email = "old@user.comx"}).Returns(new AppUserDTO {Email = "new@user.comx"});
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterName(It.IsAny<int>())).Returns("Test");
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Callback((MailData mailData) => { actualMailData = mailData; });
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.FromEmailName, It.IsAny<string>())).Returns(fromEmailName);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.NoReplyFromEmailAddress, It.IsAny<string>())).Returns(fromEmailAddress);

            //Act
            _target.Send(1, 1, 1);

            //Assert
            Assert.IsNotNull(actualMailData);
            Assert.AreEqual(fromEmailName, actualMailData.FromName);
            Assert.AreEqual(fromEmailAddress, actualMailData.FromEmail);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        #endregion
    }
}