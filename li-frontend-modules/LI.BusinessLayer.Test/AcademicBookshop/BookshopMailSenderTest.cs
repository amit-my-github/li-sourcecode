using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.AcademicBookshop.Data;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.AcademicBookshop
{
    /// <summary>
    /// Bookshop mail sender test class
    /// </summary>
    [TestClass]
    public class BookshopMailSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IBookshopMailSender _target;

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
            _mockMailManager.SetupAllProperties();
            _target = new BookshopMailSender(SubSiteCode.LegalIntelligence, _mockMailManager.Object)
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
        /// Scenario : Test method is verifying, is order confirmation mail send to users where user purchased non-discounted single book
        /// Expectation : Expected result should be same
        /// </summary>
        [TestMethod]
        public void SendOrderConfirmationMailWhenUserPurchasedNonDiscountedSingleBookTest()
        {
            //Arrange
            MailData mailData = null;
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Callback((MailData data) => { mailData = data; });


            //Act
            _target.SendOrderConfirmationMail(BookshopOrderDetailsWithSingleBook);

            //Assert
            Assert.IsNotNull(mailData);
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.IsTrue(string.Equals(Core.Common.Constants.Template.AcademicBookshopOrderConfirmation, _mockMailManager.Object.TemplateKey, StringComparison.OrdinalIgnoreCase));
            Assert.AreEqual(SingleBookTemplatePlaceholders.Count, _mockMailManager.Object.TemplatePlaceholders.Count);
            Assert.AreEqual(SingleBookTemplatePlaceholders.ElementAt(0), _mockMailManager.Object.TemplatePlaceholders.ElementAt(0));
            Assert.AreEqual(SingleBookTemplatePlaceholders.ElementAt(1), _mockMailManager.Object.TemplatePlaceholders.ElementAt(1));
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario : Test method is verifying, is order confirmation mail send to users
        /// Expectation : Expected result should be same
        /// </summary>
        [TestMethod]
        public void SendOrderConfirmationMailTest()
        {
            //Arrange
            MailData mailData = null;
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Callback((MailData data) => { mailData = data; });
            

            //Act
            _target.SendOrderConfirmationMail(BookshopOrderDetails);

            //Assert
            Assert.IsNotNull(mailData);
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.IsTrue(string.Equals(Core.Common.Constants.Template.AcademicBookshopOrderConfirmation, _mockMailManager.Object.TemplateKey, StringComparison.OrdinalIgnoreCase));
            Assert.AreEqual(TemplatePlaceholders.Count, _mockMailManager.Object.TemplatePlaceholders.Count);
            Assert.AreEqual(TemplatePlaceholders.ElementAt(0), _mockMailManager.Object.TemplatePlaceholders.ElementAt(0));
            Assert.AreEqual(TemplatePlaceholders.ElementAt(1), _mockMailManager.Object.TemplatePlaceholders.ElementAt(1));
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario : Send order confirmation mail method null test
        /// Expectation : Expected result should be null
        /// </summary>
        [TestMethod]
        public void SendOrderConfirmationMailNullTest()
        {
            //Arrange
            MailData mailData = null;
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Callback((MailData data) => { mailData = data; });

            //Act
            _target.SendOrderConfirmationMail(null);

            //Assert
            Assert.IsNull(mailData);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
        }

        /// <summary>
        /// Scenario : Test method is verifying, is payment confirmation mail send to users
        /// Expectation : Expected result should be same
        /// </summary>
        [TestMethod]
        public void SendPaymentConfirmationMailTest()
        {
            //Arrange
            MailData mailData = null;
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Callback((MailData data) => { mailData = data; });

            //Act
            _target.SendPaymentConfirmationMail(BookshopOrderDetails);

            //Assert
            Assert.IsNotNull(mailData);
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.IsTrue(string.Equals(Core.Common.Constants.Template.AcademicBookshopPaymentConfirmation, _mockMailManager.Object.TemplateKey, StringComparison.OrdinalIgnoreCase));
            Assert.AreEqual(TemplatePlaceholders.Count, _mockMailManager.Object.TemplatePlaceholders.Count);
            Assert.AreEqual(TemplatePlaceholders.ElementAt(0), _mockMailManager.Object.TemplatePlaceholders.ElementAt(0));
            Assert.AreEqual(TemplatePlaceholders.ElementAt(1), _mockMailManager.Object.TemplatePlaceholders.ElementAt(1));
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario : Test method is verifying, is payment failed mail send to users
        /// Expectation : Expected result should be same
        /// </summary>
        [TestMethod]
        public void SendPaymentFailedMailTest()
        {
            //Arrange
            MailData mailData = null;
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Callback((MailData data) => { mailData = data; });

            //Act
            _target.SendPaymentFailedEmail(BookshopOrderDetails);

            //Assert
            Assert.IsNotNull(mailData);
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.IsTrue(string.Equals(Core.Common.Constants.Template.AcademicBookshopOrderRevocation, _mockMailManager.Object.TemplateKey, StringComparison.OrdinalIgnoreCase));
            Assert.AreEqual(PaymentFailedTemplatePlaceHolders.Count, _mockMailManager.Object.TemplatePlaceholders.Count);
            Assert.AreEqual(PaymentFailedTemplatePlaceHolders.ElementAt(0), _mockMailManager.Object.TemplatePlaceholders.ElementAt(0));
            Assert.AreEqual(PaymentFailedTemplatePlaceHolders.ElementAt(1), _mockMailManager.Object.TemplatePlaceholders.ElementAt(1));
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario : Send payment confirmation mail method null test
        /// Expectation : Expected result should be null
        /// </summary>
        [TestMethod]
        public void SendPaymentConfirmationMailNullTest()
        {
            //Act
            _target.SendPaymentConfirmationMail(null);

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Send incomplete order mail when status returned as cancel or fail.
        /// Expectation: Result should match all expectations.
        /// </summary>
        [TestMethod]
        public void SendIncompleteOrderMailWithoutToEmailAddressTest()
        {
            //Act
            _target.SendIncompleteOrderMail(BookshopOrderDetailsWithoutToEmailAddress);

            //Assert
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Send incomplete order mail when status returned as cancel or fail.
        /// Expectation: Result should match all expectations.
        /// </summary>
        [TestMethod]
        public void SendIncompleteOrderMailTest()
        {
            //Arrange
            var actualToEmailAddress = string.Empty;
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Callback((MailData data) => { actualToEmailAddress = data?.ToEmail; });

            //Act
            _target.SendIncompleteOrderMail(BookshopOrderDetails);

            //Assert
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualToEmailAddress));
            Assert.AreEqual("admin@user.com", actualToEmailAddress);
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.IsTrue(string.Equals(Core.Common.Constants.Template.AcademicBookshopIncompleteOrderConfirmation, _mockMailManager.Object.TemplateKey, StringComparison.OrdinalIgnoreCase));
            Assert.AreEqual(3, _mockMailManager.Object.TemplatePlaceholders.Count);
            Assert.AreEqual(Core.Common.Constants.Placeholder.OrderNumber, _mockMailManager.Object.TemplatePlaceholders.ElementAt(1).Key);
            Assert.AreEqual("ABC123456", _mockMailManager.Object.TemplatePlaceholders.ElementAt(1).Value);
            Assert.AreEqual(Core.Common.Constants.Placeholder.OrderStatus, _mockMailManager.Object.TemplatePlaceholders.ElementAt(0).Key);
            Assert.AreEqual(PaymentGatewayStatus.Cancel, _mockMailManager.Object.TemplatePlaceholders.ElementAt(0).Value);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying mail to publisher - monthly sale report of Academic books as an attachment.
        /// Expectation: Expected result should be same.
        /// </summary>
        [TestMethod]
        public void SendReportToPublisherTest()
        {
            //Arrange
            const string publisherEmail = "test@li.comx";
            const string cultureCode = CultureCode.EnglishUnitedStates;
            const string fileName = "Academic_eBookshop_Monthly_BookOrder_Report_20220816_124350603.xlsx";
            const string ccEmailAddress = "admin@li.comx";
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.AdminOperationReportToEmailAddress, It.IsAny<string>(), It.IsAny<string>())).Returns(ccEmailAddress);

            //Act
            var actual = _target.SendBookOrderReport(publisherEmail, cultureCode, GetBytes, fileName, ccEmailAddress, Core.Common.Constants.Template.AcademicBookshopMonthlyBookOrderReport);

            //Assert
            Assert.IsTrue(actual);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the bookshop order details with single book.
        /// </summary>
        /// <value>
        /// The bookshop order details with single book.
        /// </value>
        private static BookshopOrderDetails BookshopOrderDetailsWithSingleBook
        {
            get
            {
                var bookshopOrderDetails = new BookshopOrderDetails
                {
                    Discount = 0,
                    OrderNumber = "ABC123456",
                    OrderTotal = 105.95m,
                    OrderCurrency = "€",
                    ToEmailAddress = "Abc@user.com"
                };
                bookshopOrderDetails.BookshopOrderItems.AddRange(new List<BookshopOrderItem>
                {
                    new BookshopOrderItem()
                    {
                        Authors = "Kluiver de, H.J",
                        ProductTitle = "100 jaar Handelsrecht - druk: onbekend - 2018",
                        Isbn = "9789462511958",
                        Publisher = "Paris",
                        RegularPrice = 97.2m,
                        RegularTotalPrice = 105.95m,
                        ActualPrice = 97.2m,
                        ActualTotalPrice = 105.95m,
                        DocumentId = "3124296"
                    }
                });
                return bookshopOrderDetails;
            }
        }

        /// <summary>
        /// Gets the bookshop order details.
        /// </summary>
        /// <value>
        /// The bookshop order details.
        /// </value>
        private static BookshopOrderDetails BookshopOrderDetails
        {
            get
            {
                var bookshopOrderDetails = new BookshopOrderDetails
                {
                    Discount = 8.74m,
                    OrderNumber = "ABC123456",
                    OrderTotal = 180.92m,
                    OrderCurrency = "€",
                    ToEmailAddress = "admin@user.com",
                    OrderStatus = PaymentGatewayStatus.Cancel
                };
                bookshopOrderDetails.BookshopOrderItems.AddRange(new List<BookshopOrderItem>
                {
                    new BookshopOrderItem()
                    {
                        Authors = "Kluiver de, H.J",
                        ProductTitle = "100 jaar Handelsrecht - druk: onbekend - 2018",
                        Isbn = "9789462511958",
                        Publisher = "Paris",
                        RegularPrice = 77.52m,
                        RegularTotalPrice = 84.50m,
                        ActualPrice = 73.64m,
                        ActualTotalPrice = 80.28m,
                        DocumentId = "3124296"
                    },
                    new BookshopOrderItem()
                    {
                        Authors = "Brood, P., Duinkerken, B., Geld van der, L.A.G.M., M.I.W.E., Schols, F.W.J.M., Schutz, R., Snijder-Kuipers, B., Graaf, N.G., Hillen-Muns, Velten van, A.A., Verstappen, L.C.A.",
                        ProductTitle = "175 jaar KNB - druk: onbekend - 2018",
                        Isbn = "9789012403320",
                        Publisher = "SDU",
                        RegularPrice = 97.2m,
                        RegularTotalPrice = 105.95m,
                        ActualPrice = 92.34m,
                        ActualTotalPrice = 100.65m,
                        DocumentId = "7925067"
                    }
                });
                return bookshopOrderDetails;
            }
        }

        /// <summary>
        /// Gets the payment failed template place holders.
        /// </summary>
        /// <value>
        /// The payment failed template place holders.
        /// </value>
        private static Dictionary<string, string> PaymentFailedTemplatePlaceHolders => new Dictionary<string, string>()
        {
            {Core.Common.Constants.Placeholder.OrderNumber, "ABC123456"},
            {
                        Core.Common.Constants.Placeholder.OrderDetails, "<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\"><tbody><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td width=\"50%\"></td><td width=\"5%\"></td><td width=\"15%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:right\">Bookshop_ExcludingTaxValueTitle</td><td width=\"30%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:right\">Bookshop_IncludingTaxValueTitle</td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td colspan=\"2\" width=\"50%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;vertical-align:top;line-height:16px;color:#333333;text-align:left;font-weight:bold\">100 jaar Handelsrecht - druk: onbekend - 2018</td><td width=\"15%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;text-decoration:line-through;color:#333333;text-align:right\">&#x20AC; 77,52</td><td width=\"30%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;text-decoration:line-through;line-height:16px;color:#333333;text-align:right;font-weight:bold\">&#x20AC; 84,50</td></tr><tr><td><table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\"><tbody><tr><td style=\"font-family:Arial, Helvetica, sans-serif;font-size:11px;line-height:16px;color:#333333;vertical-align:top;width:1%;text-align:left\">Author: </td><td style=\"font-family:Arial, Helvetica, sans-serif;font-size:11px;line-height:16px;color:#333333;vertical-align:top;width:49%;text-align:left\">Kluiver de, H.J</td></tr></tbody></table></td><td width=\"15%\"></td><td width=\"15%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;vertical-align:top;color:#333333;text-align:right\">&#x20AC; 73,64</td><td width=\"30%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;vertical-align:top;text-align:right;font-weight:bold\">&#x20AC; 80,28</td></tr><tr><td width=\"10%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:11px;line-height:16px;vertical-align:top;color:#333333;text-align:left\">Bookshop_IsbnTitle: 9789462511958</td><td width=\"15%\"></td></tr><tr><td width=\"5%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:11px;line-height:16px;vertical-align:top;color:#333333;text-align:left\">Uitgever: Paris</td><td width=\"10%\"></td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td colspan=\"2\" width=\"50%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;vertical-align:top;line-height:16px;color:#333333;text-align:left;font-weight:bold\">175 jaar KNB - druk: onbekend - 2018</td><td width=\"15%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;text-decoration:line-through;color:#333333;text-align:right\">&#x20AC; 97,20</td><td width=\"30%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;text-decoration:line-through;line-height:16px;color:#333333;text-align:right;font-weight:bold\">&#x20AC; 105,95</td></tr><tr><td><table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\"><tbody><tr><td style=\"font-family:Arial, Helvetica, sans-serif;font-size:11px;line-height:16px;color:#333333;vertical-align:top;width:1%;text-align:left\">Author: </td><td style=\"font-family:Arial, Helvetica, sans-serif;font-size:11px;line-height:16px;color:#333333;vertical-align:top;width:49%;text-align:left\">Brood, P., Duinkerken, B., Geld van der, L.A.G.M., M.I.W.E., Schols, F.W.J.M., Schutz, R., Snijder-Kuipers, B., Graaf, N.G., Hillen-Muns, Velten van, A.A., Verstappen, L.C.A.</td></tr></tbody></table></td><td width=\"15%\"></td><td width=\"15%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;vertical-align:top;color:#333333;text-align:right\">&#x20AC; 92,34</td><td width=\"30%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;vertical-align:top;text-align:right;font-weight:bold\">&#x20AC; 100,65</td></tr><tr><td width=\"10%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:11px;line-height:16px;vertical-align:top;color:#333333;text-align:left\">Bookshop_IsbnTitle: 9789012403320</td><td width=\"15%\"></td></tr><tr><td width=\"5%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:11px;line-height:16px;vertical-align:top;color:#333333;text-align:left\">Uitgever: SDU</td><td width=\"10%\"></td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td width=\"50%\"></td><td width=\"5%\"></td><td width=\"15%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:right\">Bookshop_DiscountTitle</td><td width=\"30%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:right;font-weight:bold\">&#x20AC; 8,74</td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td width=\"50%\"></td><td width=\"5%\"></td><td width=\"15%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:right\">Total</td><td width=\"30%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:right;font-weight:bold\">&#x20AC; 180,92</td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr></tbody></table>"
            }
        };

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
                    {Core.Common.Constants.Placeholder.OrderNumber, "ABC123456"},
                    {
                        Core.Common.Constants.Placeholder.OrderDetails, "<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\"><tbody><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td width=\"50%\"></td><td width=\"5%\"></td><td width=\"15%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:right\">Bookshop_ExcludingTaxValueTitle</td><td width=\"30%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:right\">Bookshop_IncludingTaxValueTitle</td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td colspan=\"2\" width=\"50%\"><a href=\"https://localhost/LIWeb//permalink?sourceId=3124296\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;vertical-align:top;line-height:16px;color:#000000;text-align:left;font-weight:bold;text-decoration:none;target:_blank\">100 jaar Handelsrecht - druk: onbekend - 2018</a></td><td width=\"15%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;text-decoration:line-through;color:#333333;text-align:right\">&#x20AC; 77,52</td><td width=\"30%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;text-decoration:line-through;line-height:16px;color:#333333;text-align:right;font-weight:bold\">&#x20AC; 84,50</td></tr><tr><td><table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\"><tbody><tr><td style=\"font-family:Arial, Helvetica, sans-serif;font-size:11px;line-height:16px;color:#333333;vertical-align:top;width:1%;text-align:left\">Author: </td><td style=\"font-family:Arial, Helvetica, sans-serif;font-size:11px;line-height:16px;color:#333333;vertical-align:top;width:49%;text-align:left\">Kluiver de, H.J</td></tr></tbody></table></td><td width=\"15%\"></td><td width=\"15%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;vertical-align:top;color:#333333;text-align:right\">&#x20AC; 73,64</td><td width=\"30%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;vertical-align:top;text-align:right;font-weight:bold\">&#x20AC; 80,28</td></tr><tr><td width=\"10%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:11px;line-height:16px;vertical-align:top;color:#333333;text-align:left\">Bookshop_IsbnTitle: 9789462511958</td><td width=\"15%\"></td></tr><tr><td width=\"5%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:11px;line-height:16px;vertical-align:top;color:#333333;text-align:left\">Uitgever: Paris</td><td width=\"10%\"></td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td colspan=\"2\" width=\"50%\"><a href=\"https://localhost/LIWeb//permalink?sourceId=7925067\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;vertical-align:top;line-height:16px;color:#000000;text-align:left;font-weight:bold;text-decoration:none;target:_blank\">175 jaar KNB - druk: onbekend - 2018</a></td><td width=\"15%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;text-decoration:line-through;color:#333333;text-align:right\">&#x20AC; 97,20</td><td width=\"30%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;text-decoration:line-through;line-height:16px;color:#333333;text-align:right;font-weight:bold\">&#x20AC; 105,95</td></tr><tr><td><table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\"><tbody><tr><td style=\"font-family:Arial, Helvetica, sans-serif;font-size:11px;line-height:16px;color:#333333;vertical-align:top;width:1%;text-align:left\">Author: </td><td style=\"font-family:Arial, Helvetica, sans-serif;font-size:11px;line-height:16px;color:#333333;vertical-align:top;width:49%;text-align:left\">Brood, P., Duinkerken, B., Geld van der, L.A.G.M., M.I.W.E., Schols, F.W.J.M., Schutz, R., Snijder-Kuipers, B., Graaf, N.G., Hillen-Muns, Velten van, A.A., Verstappen, L.C.A.</td></tr></tbody></table></td><td width=\"15%\"></td><td width=\"15%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;vertical-align:top;color:#333333;text-align:right\">&#x20AC; 92,34</td><td width=\"30%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;vertical-align:top;text-align:right;font-weight:bold\">&#x20AC; 100,65</td></tr><tr><td width=\"10%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:11px;line-height:16px;vertical-align:top;color:#333333;text-align:left\">Bookshop_IsbnTitle: 9789012403320</td><td width=\"15%\"></td></tr><tr><td width=\"5%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:11px;line-height:16px;vertical-align:top;color:#333333;text-align:left\">Uitgever: SDU</td><td width=\"10%\"></td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td width=\"50%\"></td><td width=\"5%\"></td><td width=\"15%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:right\">Bookshop_DiscountTitle</td><td width=\"30%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:right;font-weight:bold\">&#x20AC; 8,74</td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td width=\"50%\"></td><td width=\"5%\"></td><td width=\"15%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:right\">Total</td><td width=\"30%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:right;font-weight:bold\">&#x20AC; 180,92</td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr></tbody></table>"
                    }
                };
            }
        }

        /// <summary>
        /// Gets the single book template placeholders.
        /// </summary>
        /// <value>
        /// The single book template placeholders.
        /// </value>
        private static Dictionary<string, string> SingleBookTemplatePlaceholders =>
            new Dictionary<string, string>
            {
                {Core.Common.Constants.Placeholder.OrderNumber, "ABC123456"},
                {
                    Core.Common.Constants.Placeholder.OrderDetails, "<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\"><tbody><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td width=\"50%\"></td><td width=\"5%\"></td><td width=\"15%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:right\">Bookshop_ExcludingTaxValueTitle</td><td width=\"30%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:right\">Bookshop_IncludingTaxValueTitle</td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td colspan=\"2\" width=\"50%\"><a href=\"https://localhost/LIWeb//permalink?sourceId=3124296\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;vertical-align:top;line-height:16px;color:#000000;text-align:left;font-weight:bold;text-decoration:none;target:_blank\">100 jaar Handelsrecht - druk: onbekend - 2018</a></td><td width=\"15%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;vertical-align:top;color:#333333;text-align:right\">&#x20AC; 97,20</td><td width=\"30%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;vertical-align:top;text-align:right;font-weight:bold\">&#x20AC; 105,95</td></tr><tr><td><table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\"><tbody><tr><td style=\"font-family:Arial, Helvetica, sans-serif;font-size:11px;line-height:16px;color:#333333;vertical-align:top;width:1%;text-align:left\">Author: </td><td style=\"font-family:Arial, Helvetica, sans-serif;font-size:11px;line-height:16px;color:#333333;vertical-align:top;width:49%;text-align:left\">Kluiver de, H.J</td></tr></tbody></table></td><td width=\"15%\"></td></tr><tr><td width=\"10%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:11px;line-height:16px;vertical-align:top;color:#333333;text-align:left\">Bookshop_IsbnTitle: 9789462511958</td><td width=\"15%\"></td></tr><tr><td width=\"5%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:11px;line-height:16px;vertical-align:top;color:#333333;text-align:left\">Uitgever: Paris</td><td width=\"10%\"></td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td width=\"50%\"></td><td width=\"5%\"></td><td width=\"15%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:right\">Total</td><td width=\"30%\" style=\"vertical-align:top;font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:right;font-weight:bold\">&#x20AC; 105,95</td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr></tbody></table>"
                }
            };

        /// <summary>
        /// Gets the bookshop order details without to email address.
        /// </summary>
        /// <value>
        /// The bookshop order details without to email address.
        /// </value>
        private static BookshopOrderDetails BookshopOrderDetailsWithoutToEmailAddress
        {
            get
            {
                var bookshopOrderDetails = new BookshopOrderDetails
                {
                    Discount = 8.74m,
                    OrderNumber = "ABC123456",
                    OrderTotal = 180.92m,
                    OrderCurrency = "€"
                };
                bookshopOrderDetails.BookshopOrderItems.AddRange(new List<BookshopOrderItem>
                {
                    new BookshopOrderItem()
                    {
                        Authors = "Kluiver de, H.J",
                        ProductTitle = "100 jaar Handelsrecht - druk: onbekend - 2018",
                        Isbn = "9789462511958",
                        Publisher = "Paris",
                        RegularPrice = 77.52m,
                        RegularTotalPrice = 84.50m,
                        ActualPrice = 73.64m,
                        ActualTotalPrice = 80.28m,
                        DocumentId = "3124296"
                    },
                    new BookshopOrderItem()
                    {
                        Authors = "Brood, P., Duinkerken, B., Geld van der, L.A.G.M., M.I.W.E., Schols, F.W.J.M., Schutz, R., Snijder-Kuipers, B., Graaf, N.G., Hillen-Muns, Velten van, A.A., Verstappen, L.C.A.",
                        ProductTitle = "175 jaar KNB - druk: onbekend - 2018",
                        Isbn = "9789012403320",
                        Publisher = "SDU",
                        RegularPrice = 97.2m,
                        RegularTotalPrice = 105.95m,
                        ActualPrice = 92.34m,
                        ActualTotalPrice = 100.65m,
                        DocumentId = "7925067"
                    }
                });
                return bookshopOrderDetails;
            }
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
                const string bytes = "R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==";
                return Convert.FromBase64String(bytes);
            }
        }

        #endregion
    }
}