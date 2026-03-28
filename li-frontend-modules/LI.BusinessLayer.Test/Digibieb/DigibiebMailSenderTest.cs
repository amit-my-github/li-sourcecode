using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using EmailTemplate = LI.Model.BusinessModel.General.EmailTemplate;
using Placeholder = LI.Core.Common.Constants.Placeholder;

namespace LI.BusinessLayer.Test.Digibieb
{

    /// <summary>
    /// Digibieb mail sender test class
    /// </summary>
    [TestClass]
    public class DigibiebMailSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDigibiebMailSender _target;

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
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockMailManager = new Mock<IMailManager>();
            _target = new DigibiebMailSender(SubSiteCode.LegalIntelligence, _mockMailManager.Object)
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
        /// Scenario: Test method is verifying, mail to customer(Book shop admin).
        /// Expectation: Expected result should be same.
        /// </summary>
        [TestMethod]
        public void SendMailtoCustomerTest()
        {
            //Arrange
            const string bookShopAdminEmail = "admin@li.comx";
            const string publisherName = "Kluwer";
            var digibiebBook = new DigibiebBookEmail
            {
                License = 5,
                Author = "Bartman, S.M.",
                BookPrice = new decimal(45.28),
                Isbn= "9789013136265",
                Source = "Van het concern - druk: 1 - 2016",
                Publisher = "kluwer",
                Reference = "REF-KLUWER-DLA1"
            };
            var emailTemplateData = new EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() };
            _mockMailManager.Setup(x=>x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();

            //Act
            _target.SendMailtoCustomer(bookShopAdminEmail, digibiebBook, emailTemplateData, publisherName);

            //Assert
            _mockMailManager.Verify(x=>x.SendMail(It.IsAny<MailData>()),Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying, mail to publisher.
        /// Expectation: Expected result should be same.
        /// </summary>
        [TestMethod]
        public void SendMailtoPublisherTest()
        {
            //Arrange
            const string publisherEmail = "admin@li.comx";
            var digibiebBook = new DigibiebBookEmail
            {
                License = 5,
                Author = "Bartman, S.M.",
                BookPrice =new decimal(45.28),
                Isbn = "9789013136265",
                Source = "Van het concern - druk: 1 - 2016",
                Publisher = "kluwer",
                Reference = "REF-KLUWER-DLA1",
                City = "City-1",
                Postcode = "1235456",
                Email = "user-1@abc.comx",
                UserName = "user-1"
            };
            var emailTemplateData = new EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() };
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();

            //Act
            _target.SendMailtoPublisher(publisherEmail, digibiebBook, emailTemplateData);

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying, mail to publisher (monthly sale report as attachment).
        /// Expectation: Expected result should be same.
        /// </summary>
        [TestMethod]
        public void SendReportToPublisherTest()
        {
            //Arrange
            var publisherEmail = "admin@li.comx";
            var cultureCode = CultureCode.EnglishUnitedStates;
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();

            //Act
            _target.SendReportToPublisher(publisherEmail, cultureCode, GetBytes);

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying, mail to customer.
        /// Expectation: Expected result should be same.
        /// </summary>
        [TestMethod]
        public void SendMailtoCustomersTest()
        {
            //Arrange
            var publisherEmail = "admin@li.comx";
            const string bookShopAdminEmail = "admin@li.comx";
            const string publisherName = "Kluwer";
            var digibiebBook = new DigibiebBookEmail
            {
                License = 5,
                Author = "Bartman, S.M.",
                BookPrice = new decimal(45.28),
                Isbn = "9789013136265",
                Source = "Van het concern - druk: 1 - 2016",
                Publisher = "kluwer",
                Reference = "REF-KLUWER-DLA1"
            };
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();
            var emailTemplateData = new EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() };
            
            //Act
            _target.SendMailtoCustomer(bookShopAdminEmail, digibiebBook, emailTemplateData, publisherName);

            digibiebBook.CompanyName = "Company-1";
            digibiebBook.City = "City-1";
            digibiebBook.Postcode = "1235456";
            digibiebBook.UserName = "user-1";
            _target.SendMailtoPublisher(publisherEmail, digibiebBook, emailTemplateData);
            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
        }


        #endregion

        #region Test Data

        /// <summary>
        /// Emails the template Global placeholder.
        /// </summary>
        /// <returns>
        /// Returns Dictionary
        /// </returns>
        private static Dictionary<string, string> EmailTemplateGlobalPlaceholder()
        {
            var globalPlaceholders = new Dictionary<string, string>
            {
                {Placeholder.GlobalLoggedInUserEmail, "admin@li.comx"},
                {Placeholder.GlobalBasicImagePath, "http://www.legalintelligence.com/Content/Images/"}
            };
            return globalPlaceholders;
        }

        /// <summary>
        /// Gets the get bytes.
        /// </summary>
        /// <value>
        /// The get bytes.
        /// </value>
        private static byte[] GetBytes
        {
            get
            {
                const string someScenario = "R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==";
                return Convert.FromBase64String(someScenario);
            }
        }

        #endregion

    }
}
