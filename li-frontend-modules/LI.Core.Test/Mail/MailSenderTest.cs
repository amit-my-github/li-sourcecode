using LI.Core.Extensions;
using LI.Core.Mail;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Globalization;
using System.IO;
using System.Net.Mail;

namespace LI.Core.Test.Mail
{
    /// <summary>
    /// Mail sender test class
    /// </summary>
    [TestClass]
    public class MailSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IMailSender _target;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _target = new MailSender();
            InitializeTest();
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
        /// Scenario: Test "Reset" method.
        /// Expectation: Actual output should be same as expected
        /// </summary>
        [TestMethod]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public void Reset()
        {
            //Arrange
            _target.FromAddress = new MailAddress("test@test.comx");
            _target.ToAddress.AddRange(new MailAddressCollection { "test@to.comx" });
            _target.Cc.AddRange(new MailAddressCollection { "test@cc.comx" });
            _target.Bcc.AddRange(new MailAddressCollection { "test@test1.comx,test@test2.comx" });
            _target.ReplyToAddress.AddRange(new MailAddressCollection { "test@replyto.comx" });
            _target.Subject = "this is subject";
            _target.MessageBody = "this is test mail";
            _target.IsHtmlBody = false;
            _target.MailAttachment.Add(new Attachment(new MemoryStream(new byte[] { 100, 32, 31, 24 }), "Test"));
            _target.SmtpUserName = "Username";
            _target.SmtpPassword = "Password";

            //Act
            _target.Reset();

            //Assert
            Assert.IsNull(_target.FromAddress);
            Assert.IsFalse(_target.ToAddress.HasItem());
            Assert.IsFalse(_target.Cc.HasItem());
            Assert.IsFalse(_target.Bcc.HasItem());
            Assert.IsFalse(_target.ReplyToAddress.HasItem());
            Assert.IsNull(_target.Subject);
            Assert.IsNull(_target.MessageBody);
            Assert.IsTrue(_target.IsHtmlBody);
            Assert.IsFalse(_target.MailAttachment.HasItem());
            Assert.IsNull(_target.SmtpUserName);
            Assert.IsNull(_target.SmtpPassword);
        }
        
        /// <summary>
        /// Scenario: Test fill mail data with valid data
        /// Expectation: Actual output should be same as expected
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void FillDataTest()
        {
            //Arrange
            _target.Reset();
            _target.FromAddress = new MailAddress("test@test.comx");
            _target.ToAddress.AddRange(new MailAddressCollection { "test@to.comx" });
            _target.Bcc.AddRange(new MailAddressCollection { "test@test1.comx,test@test2.comx" });
            _target.MailAttachment.Add(new Attachment(new MemoryStream(new byte[] { 100, 32, 31, 24 }), "Test"));
            _target.Cc.AddRange(new MailAddressCollection { "test@cc.comx" });
            _target.ReplyToAddress.AddRange(new MailAddressCollection { "test@replyto.comx" });
            _target.MessageBody = "this is test mail";
            _target.Subject = "this is subject";
            _target.IsHtmlBody = true;

            //Act
            var po = new PrivateObject(_target);
            var mailData = new MailMessage();
            po.Invoke("FillData", new object[] { mailData }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(mailData);
            Assert.AreEqual(_target.FromAddress, mailData.From, "From addresses are not equal");
            Assert.IsNotNull(mailData.To);
            Assert.IsNotNull(mailData.Bcc);
            Assert.IsNotNull(mailData.CC);
            Assert.IsNotNull(mailData.ReplyToList);
            Assert.IsNotNull(mailData.Attachments);
            Assert.AreEqual(_target.MessageBody, mailData.Body, "Message body are not equal");
            Assert.AreEqual(_target.Subject, mailData.Subject, "Subjects are not equal");
            Assert.AreEqual(_target.IsHtmlBody, mailData.IsBodyHtml, "Html body flags are not equal");
        }

        /// <summary>
        /// Scenario: Test fill mail data with null
        /// Expectation: Actual output should be same as expected
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void FillDataNullTest()
        {
            //Act
            var po = new PrivateObject(_target);
            var mailData = new MailMessage();
            po.Invoke("FillData", new object[] { mailData }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(mailData);
            Assert.IsNull(mailData.From);
            // ReSharper disable HeuristicUnreachableCode
            Assert.IsFalse(mailData.To.Count > 0);
            Assert.IsFalse(mailData.Bcc.Count > 0);
            Assert.IsFalse(mailData.CC.Count > 0);
            Assert.IsFalse(mailData.ReplyToList.Count > 0);
            Assert.IsFalse(mailData.Attachments.Count > 0);
            Assert.AreEqual(string.Empty, mailData.Body, "Message body are not equal");
            Assert.AreEqual(string.Empty, mailData.Subject, "Subjects are not equal");
            Assert.IsFalse(mailData.IsBodyHtml);
            // ReSharper restore HeuristicUnreachableCode
        }

        #endregion
    }
}
