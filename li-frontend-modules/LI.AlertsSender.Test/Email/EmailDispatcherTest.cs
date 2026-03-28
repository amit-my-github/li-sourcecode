using LI.AlertsSender.Email;
using LI.AlertsSender.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.AlertsSender.Test.Email
{
    /// <summary>
    /// Email dispatcher test class
    /// </summary>
    [TestClass]
    public class EmailDispatcherTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>

        private IEmailDispatcher _target;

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
            _target = new EmailDispatcher
            {
                Logger = MockLogger.Object,
                Template = MockTemplate.Object,
                MailManager = MockMailManager.Object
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
        /// Scenario:
        /// Expectation:
        ///</summary>
        [TestMethod]
        public void NoEmailAddressExistTest()
        {
            //Arrange
            var toEmail = string.Empty;
            var ccEmail = string.Empty;
            var bccEmail = string.Empty;
            const string subject = "Daily Email Alert";
            const string siteCdoe = "LI";

            //Act
            var actual = _target.DispatchMail(toEmail, ccEmail, bccEmail, subject, string.Empty, siteCdoe, null, string.Empty, CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(false, actual, "Should be false");
        }


        /// <summary>
        /// Scenario: Test method for verifying a send mail. 
        /// Expectation: Expected result should be true.
        ///</summary>
        [TestMethod]
        public void SendEmailTest()
        {
            //Arrange
            const string toEmail = "amit.gupta@gatewaynintec.com";
            const string ccEmail = "hardik.kasundra@gatewaynintec.com";
            const string bccEmail = "jaimin.patel@gatewaynintec.com";
            const string subject = "Daily Email Alert";
            const string siteCode = "LI";
            MockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);

            //Act
            var actual = _target.DispatchMail(toEmail, ccEmail, bccEmail, subject, string.Empty, siteCode, null, string.Empty, CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(true, actual, "Should be false");
        }
        
        #endregion
    }
}
