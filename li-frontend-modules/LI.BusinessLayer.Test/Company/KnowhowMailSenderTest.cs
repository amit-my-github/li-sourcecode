using LI.BusinessLayer.Company;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Knowhow mail sender test class
    /// </summary>
    [TestClass]
    public class KnowhowMailSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IKnowhowMailSender _target;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockMailManager = new Mock<IMailManager>();
            _target = new KnowhowMailSender("LI", _mockMailManager.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            InitializeTest();
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            _target = null;
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method to get the html of knowhow customer details
        /// Expectation: Result should not null and should return html of knowhow customer details
        /// </summary>
        [TestMethod]
        public void GetCustomerIntegrationDetailsHtmlTest()
        {
            //Arrange
            const string expectedHtml = @"<tr><td colspan=""3"" valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><hr style=""border-top:dotted 1px""></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td></tr><tr><td valign=""top"" width=""20%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left"">Name of the library system</td><td valign=""top"" width=""5%""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td><td valign=""top"" width=""75%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left""><strong>Bibis</strong></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td></tr><tr><td valign=""top"" width=""20%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left"">AccountName</td><td valign=""top"" width=""5%""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td><td valign=""top"" width=""75%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left""><strong>Account-1</strong></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td></tr><tr><td valign=""top"" width=""20%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left"">Account password</td><td valign=""top"" width=""5%""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td><td valign=""top"" width=""75%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left""><strong>xyz@-1</strong></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td></tr><tr><td valign=""top"" width=""20%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left"">Remotepath</td><td valign=""top"" width=""5%""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td><td valign=""top"" width=""75%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left""><strong>http://www.url1.comx</strong></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td></tr><tr><td colspan=""3"" valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><hr style=""border-top:dotted 1px""></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td></tr><tr><td valign=""top"" width=""20%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left"">Name of the library system</td><td valign=""top"" width=""5%""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td><td valign=""top"" width=""75%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left""><strong>File scanner</strong></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td></tr><tr><td valign=""top"" width=""20%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left"">AccountName</td><td valign=""top"" width=""5%""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td><td valign=""top"" width=""75%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left""><strong>Account-2</strong></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td></tr><tr><td valign=""top"" width=""20%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left"">Account password</td><td valign=""top"" width=""5%""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td><td valign=""top"" width=""75%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left""><strong>abc@-1</strong></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td></tr><tr><td valign=""top"" width=""20%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left"">Remotepath</td><td valign=""top"" width=""5%""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td><td valign=""top"" width=""75%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left""><strong>http://www.url2.comx</strong></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td></tr><tr><td colspan=""3"" valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><hr style=""border-top:dotted 1px""></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td></tr><tr><td valign=""top"" width=""20%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left"">Name of the library system</td><td valign=""top"" width=""5%""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td><td valign=""top"" width=""75%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left""><strong>CardBox</strong></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td></tr><tr><td valign=""top"" width=""20%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left"">AccountName</td><td valign=""top"" width=""5%""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td><td valign=""top"" width=""75%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left""><strong>Account-3</strong></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td></tr><tr><td valign=""top"" width=""20%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left"">Account password</td><td valign=""top"" width=""5%""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td><td valign=""top"" width=""75%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left""><strong>efg@-1</strong></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td></tr><tr><td valign=""top"" width=""20%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left"">Remotepath</td><td valign=""top"" width=""5%""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td><td valign=""top"" width=""75%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left""><strong>http://www.url3.comx</strong></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" alt="""" border=""0"" width=""20"" height=""1"" style=""display:block""></td></tr>";

            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("GetCustomerIntegrationDetailsHtml", new object[] { KnowhowTestData.GetCustomerIntegration }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedHtml, actual, "Customer integration html is not same");
        }

        /// <summary>
        /// Scenario: Test method to set mail details
        /// Expectation: Result should not null and should return mail details
        /// </summary>
        [TestMethod]
        public void SetMailDetailsTest()
        {
            //Arrange
            const string toEmail = "test@test.comx";
            const string expectedFromName = "Legal Intelligence - Dev";
            const string expectedFromEmail = "noreply@legalintelligence.com";

            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("SetMailDetails", new object[] { toEmail }, CultureInfo.InvariantCulture) as MailData;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFromName, actual.FromName, "Mail from name are not same");
            Assert.AreEqual(expectedFromEmail, actual.FromEmail, "Mail from email are not same");
            Assert.AreEqual(toEmail, actual.ToEmail, "Mail from email are not same");
            Assert.IsTrue(actual.IsHtmlBody);
        }

        /// <summary>
        /// Scenario: Test method to set template placeholder
        /// Expectation: Result should not null and should return mail details 
        /// </summary>
        [TestMethod]
        public void SetTemplatePlaceholderTest()
        {
            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("SetTemplatePlaceholder", new object[] { MailDetails }, CultureInfo.InvariantCulture) as Dictionary<string, string>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(MailDetails.ContactPersonEmail, actual[Core.Common.Constants.Placeholder.EmailAddress], "Contact person email are not same");
            Assert.AreEqual(MailDetails.ContactPersonName, actual[Core.Common.Constants.Placeholder.Name], "Contact person name are not same");
            Assert.AreEqual(MailDetails.ContactPersonTelephone, actual[Core.Common.Constants.Placeholder.Telephone], "Contact person telephone are not same");
            Assert.AreEqual(MailDetails.TechnicalPersonName, actual[Core.Common.Constants.Placeholder.TechnicalPerson], "Technical person name are not same");
            Assert.AreEqual(MailDetails.TechnicalPersonEmail, actual[Core.Common.Constants.Placeholder.TechnicalPersonEmail], "Technical person email are not same");
            Assert.AreEqual(MailDetails.TechnicalPersonTelephone, actual[Core.Common.Constants.Placeholder.TechnicalPersonTelephone], "Technical person telephone are not same");
            Assert.AreEqual(MailDetails.SyncProgramDownloadPath, actual[Core.Common.Constants.Placeholder.SyncProgramDownloadPath], "SyncProgramDownloadPath are not same");
            Assert.AreEqual(MailDetails.Note, actual[Core.Common.Constants.Placeholder.Note], "Note are not same");
            Assert.AreEqual(MailDetails.RegistrationCode, actual[Core.Common.Constants.Placeholder.RegistrationCode], "RegistrationCode are not same");
            Assert.AreEqual(MailDetails.RegistrationName, actual[Core.Common.Constants.Placeholder.RegistrationName], "RegistrationName are not same");
            Assert.IsNotNull(actual[Core.Common.Constants.Placeholder.KnowhowCustomerIntegrationDetails]);
        }

        /// <summary>
        /// Scenario: Test method to set template placeholder with technical details null
        /// Expectation: Result should not null and should return mail details with technical details with '-'
        /// </summary>
        [TestMethod]
        public void SetTemplatePlaceholderTechnicalDetailsNullTest()
        {
            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("SetTemplatePlaceholder", new object[] { MailDetailsWithoutTechnicalDetails }, CultureInfo.InvariantCulture) as Dictionary<string, string>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("-", actual[Core.Common.Constants.Placeholder.TechnicalPerson], "Technical person name are not same");
            Assert.AreEqual("-", actual[Core.Common.Constants.Placeholder.TechnicalPersonEmail], "Technical person email are not same");
            Assert.AreEqual("-", actual[Core.Common.Constants.Placeholder.TechnicalPersonTelephone], "Technical person telephone are not same");
            Assert.AreEqual(string.Empty, actual[Core.Common.Constants.Placeholder.KnowhowCustomerIntegrationDetails], "Knowhow integration html should be empty");
        }

        /// <summary>
        /// Scenario: Test method to send knowhow mail
        /// Expectation: Result should not null and should return response status success
        /// </summary>
        [TestMethod]
        public void SendKnowhowMailTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            var actualStatus = _target.SendKnowhowMail(MailDetails);

            //Assert
            Assert.IsNotNull(actualStatus);
            Assert.AreEqual(expectedStatus, actualStatus, "Status are not same");
            _mockMailManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method to send knowhow mail for Null request
        /// Expectation: Result should not null and should return response status Not Found
        /// </summary>
        [TestMethod]
        public void SendKnowhowMailForNullRequestTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NotFound;
            
            //Act
            var actualStatus = _target.SendKnowhowMail(null);

            //Assert
            Assert.IsNotNull(actualStatus);
            Assert.AreEqual(expectedStatus, actualStatus );
        }

        /// <summary>
        /// Scenario: Test method to send mail for registration code available limit
        /// Expectation: Send mail method should be called
        /// </summary>
        [TestMethod]
        public void RegistrationCodeAvailableLimitMailTest()
        {
            //Arrange
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            _target.RegistrationCodeAvailableLimitMail();
            _mockMailManager.Verify();
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the mail details.
        /// </summary>
        /// <value>
        /// The mail details.
        /// </value>
        private static KnowhowMailDetails MailDetails => new KnowhowMailDetails
        {
            ContactPersonEmail = "test@test.comx",
            ContactPersonName = "Test contact",
            ContactPersonTelephone = "1234568",
            KnowhowCustomerIntegrationData = KnowhowTestData.GetCustomerIntegration,
            Note = "This is test",
            RegistrationCode = "abcd-cdbd-dasd-erew",
            RegistrationName = "RegistrationA",
            SyncProgramDownloadPath = "www.aaaa.bbbb",
            TechnicalPersonEmail = "test@tech.comx",
            TechnicalPersonName = "Test tech",
            TechnicalPersonTelephone = "123456478"
        };

        /// <summary>
        /// Gets the mail details with null tecnical details.
        /// </summary>
        /// <value>
        /// The mail details  with null tecnical details..
        /// </value>
        private static KnowhowMailDetails MailDetailsWithoutTechnicalDetails => new KnowhowMailDetails
        {
            ContactPersonEmail = "test@test.comx",
            ContactPersonName = "Test contact",
            ContactPersonTelephone = "1234568",
            Note = "This is test",
            RegistrationCode = "abcd-cdbd-dasd-erew",
            RegistrationName = "RegistrationA",
            SyncProgramDownloadPath = "www.aaaa.bbbb"
        };

        #endregion
    }
}