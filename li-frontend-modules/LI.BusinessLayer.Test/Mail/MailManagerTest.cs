using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Mail;
using LI.Model.BusinessModel.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Mail;

namespace LI.BusinessLayer.Test.Mail
{
    /// <summary>
    /// Mail manager test class
    /// </summary>
    [TestClass]
    public class MailManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IMailManager _target;

        /// <summary>
        /// The mock template
        /// </summary>
        private Mock<ITemplate> _mockTemplate;

        /// <summary>
        /// The mock mailsender
        /// </summary>
        private Mock<IMailSender> _mockMailSender;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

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
            _mockTemplate = new Mock<ITemplate>();
            _mockTemplate.SetupAllProperties();
            _mockMailSender = new Mock<IMailSender>();
            _mockMailSender.SetupAllProperties();
            _mockMailSender.SetupGet(x => x.ToAddress).Returns(new MailAddressCollection());
            _mockMailSender.SetupGet(x => x.Cc).Returns(new MailAddressCollection());
            _mockMailSender.SetupGet(x => x.Bcc).Returns(new MailAddressCollection());
            _mockMailSender.SetupGet(x => x.ReplyToAddress).Returns(new MailAddressCollection());
            _mockLogger = new Mock<ILogger>();
            _mockLogger.SetupAllProperties();
            _target = new MailManager("LI", _mockTemplate.Object, _mockMailSender.Object, _mockLogger.Object)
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
        /// Scenario: Send mail test
        /// Expectation: The result should not be null and should return true
        /// </summary>
        [TestMethod]
        public void SendMailTest()
        {
            //Arrange 
            _mockMailSender.Setup(x => x.Send());
            _target.Subject = "This is testing";
            _target.TemplateText = "This is template text";
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.SendMail(MailData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual);
            _mockLogger.Verify(x=>x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);

        }

        /// <summary>
        /// Scenario: Send mail with invalid data test
        /// Expectation: The result should not be null and should return false
        /// </summary>
        [TestMethod]
        public void SendMailWithInvalidDataTest()
        {
            //Arrange 
            _mockMailSender.Setup(x => x.Send());
            _target.Subject = "This is testing";
            _target.TemplateText = "This is template text";

            //Act
            var actual = _target.SendMail(InvalidMailData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Send mail test throws exception
        /// Expectation: The result should not be null and should return false
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes", Justification = "Test the exception")]
        [TestMethod]
        public void SendMailThrowsExceptionTest()
        {
            //Arrange 
            _mockMailSender.Setup(x => x.Send()).Throws(new Exception());
            _target.Subject = "This is testing";
            _target.TemplateText = "This is template text";
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>()));

            //Act
            var actual = _target.SendMail(MailData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Send mail test with out failed recipients
        /// Expectation: The result should not be null, should return false and contain not failed recipients
        /// </summary>
        [TestMethod]
        public void SendMailWithoutFailedRecipientsTest()
        {
            //Arrange 
            _mockMailSender.Setup(x => x.Send());
            _target.Subject = "This is testing";
            _target.TemplateText = "This is template text";
            var failedRecipients = new List<string>();
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.SendMail(MailData, failedRecipients);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual);
            Assert.IsFalse(failedRecipients.Count > 0);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Send mail test with failed reciepients
        /// Expectation: The result should not be null, should return false and contain failed recipients
        /// </summary>
        [TestMethod]
        public void SendMailWithFailedRecipientsTest()
        {
            //Arrange 
            _mockMailSender.Setup(x => x.Send()).Throws(new SmtpFailedRecipientsException("Failed recipients", new SmtpFailedRecipientException(SmtpStatusCode.GeneralFailure, "test1@to.comx")));
            _target.Subject = "This is testing";
            _target.TemplateText = "This is template text";
            var failedRecipients = new List<string>();

            //Act
            var actual = _target.SendMail(MailData, failedRecipients);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual);
            Assert.IsTrue(failedRecipients.Count > 0);
        }

        /// <summary>
        /// Scenario: Send mail test with failed reciepient
        /// Expectation: The result should not be null, should return false and contain failed recipient
        /// </summary>
        [TestMethod]
        public void SendMailWithFailedRecipientTest()
        {
            //Arrange 
            _mockMailSender.Setup(x => x.Send()).Throws(new SmtpFailedRecipientException(SmtpStatusCode.GeneralFailure, "test1@to.comx"));
            _target.Subject = "This is testing";
            _target.TemplateText = "This is template text";
            var failedRecipient = new List<string>();
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>()));

            //Act
            var actual = _target.SendMail(MailData, failedRecipient);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual);
            Assert.IsTrue(failedRecipient.Count > 0);
        }

        /// <summary>
        /// Scenario: Send mail test throws general exception
        /// Expectation: The result should not be null, should return false and contain failed recipient
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes", Justification = "Test the exception")]
        [TestMethod]
        public void SendMailThrowGeneralExceptionTest()
        {
            //Arrange 
            _mockMailSender.Setup(x => x.Send()).Throws(new Exception());
            _target.Subject = "This is testing";
            _target.TemplateText = "This is template text";
            var failedRecipient = new List<string>();
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>()));

            //Act
            var actual = _target.SendMail(MailData, failedRecipient);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Set template test
        /// Expectation: The property should be filled with valid values
        /// </summary>
        [TestMethod]
        public void SetTemplateTest()
        {
            //Arrange 
            _mockTemplate.Setup(x => x.SetTemplate(It.IsAny<string>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<Dictionary<string, string>>())).Returns(new Tuple<string, string>("TemplateText", "Subject"));

            //Act
            _target.SetTemplate();

            //Assert
            Assert.AreEqual("Subject", _target.Subject, "Subjects are not equal");
            Assert.AreEqual("TemplateText", _target.TemplateText, "TemplateText are not equal");
        }
        
        #endregion

        #region TestData

        /// <summary>
        /// Gets the mail data.
        /// </summary>
        /// <value>
        /// The mail data.
        /// </value>
        public static MailData MailData
        {
            get
            {
                var mailData = new MailData
                {
                    FromEmail = "test@from.comx",
                    ToEmail = "test@to.comx,test1@to.comx",
                    Bcc = "test@bcc.comx",
                    Cc = "test@cc.comx",
                    FromName = "Test",
                    IsHtmlBody = true,
                    ReplyToEmail = "test@replyto.comx",
                    ReplyToName = "TestReply"
                };
                mailData.MailAttachment.Add(new Attachment(new MemoryStream(new byte[] { 100, 32, 31, 24 }), "Test"));
                return mailData;
            }
        }

        /// <summary>
        /// Gets the invalid mail data.
        /// </summary>
        /// <value>
        /// The invalid mail data.
        /// </value>
        public static MailData InvalidMailData
        {
            get
            {
                var mailData = new MailData
                {
                    FromEmail = "test@from.comx",
                    FromName = "Test",
                    IsHtmlBody = true,
                    ReplyToEmail = "test@replyto.comx",
                    ReplyToName = "TestReply"
                };
                mailData.MailAttachment.Add(new Attachment(new MemoryStream(new byte[] {100, 32, 31, 24}), "Test"));
                return mailData;
            }
        }
        #endregion
    }
}
