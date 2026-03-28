using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Mail
{
    /// <summary>
    /// The email template management test class.
    /// </summary>
    [TestClass]
    public class EmailTemplateManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target.
        /// </summary>
        private IEmailTemplateManagement _target;

        /// <summary>
        /// The mock email template repository
        /// </summary>
        private Mock<IEmailTemplateRepository> _mockEmailTemplateRepository;

        /// <summary>
        /// The mock email place holder repository
        /// </summary>
        private Mock<IEmailPlaceholderRepository> _mockEmailPlaceholderRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock email template
        /// </summary>
        private Mock<ITemplate> _mockTemplate;

        /// <summary>
        /// The mock email template cache
        /// </summary>
        private Mock<IEmailTemplateCache> _mockEmailTemplateCache;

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
            _mockEmailTemplateRepository = new Mock<IEmailTemplateRepository>();
            _mockEmailTemplateRepository.SetupAllProperties();
            _mockEmailPlaceholderRepository = new Mock<IEmailPlaceholderRepository>();
            _mockEmailPlaceholderRepository.SetupAllProperties();
            _mockTemplate = new Mock<ITemplate>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();            
            _mockEmailTemplateCache = new Mock<IEmailTemplateCache>();
            _target = new EmailTemplateManagement("LI", _mockEmailTemplateRepository.Object, _mockEmailPlaceholderRepository.Object, _mockSubSiteInformation.Object, _mockTemplate.Object, _mockEmailTemplateCache.Object)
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
        /// Scenario: Test method get email template response.
        /// Expectation: Result should not null and email template response.
        /// </summary>
        [TestMethod]
        public void GetEmailTemplatesTest()
        {
            //Arrange
            const string emailTemplateValue = "<title></title><meta charset='utf-8' <table border='0' cellpadding='0' cellspacing='0' width='100%'><tbody><tr><td bgcolor='#cc0000' style='background: #cc0000'><center></td><td bgcolor='#cc0000' style='background: #cc0000'><center></td><td><a href='https://test.legalintelligence.com' target='_blank'><img align='top' alt='' </td></tr> />";
            _mockEmailTemplateRepository.Setup(x => x.GetEmailTemplate(It.IsAny<int>())).Returns(EmailTemplateDto);

            //Act
            var actual = _target.GetEmailTemplate(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Id);
            Assert.AreEqual("abc test", actual.Name);
            Assert.AreEqual(emailTemplateValue, actual.Value);
            Assert.AreEqual("new test", actual.Description);
        }

        /// <summary>
        /// Scenario: Test method get email template process response.
        /// Expectation: Result should not null and email template response.
        /// </summary>
        [TestMethod]
        public void GetEmailTemplatesProcessTest()
        {
            //Arrange
            _mockEmailTemplateRepository.Setup(x => x.GetEmailTemplate(It.IsAny<int>())).Returns(EmailTemplateDto);
            _mockEmailPlaceholderRepository.Setup(x => x.GetFixedPlaceholder(It.IsAny<int>(), It.IsAny<string>())).Returns(FixedPlaceholders);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockTemplate.Setup(x => x.ProcessTemplate(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ICollection<EmailPlaceholderDTO>>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<Dictionary<string, string>>())).Returns(new Tuple<string, string>(EmailTemplateDto.Value, null));

            //Act
            var actual = _target.ProcessEmailTemplate(1);

            //Assert
            Assert.IsNotNull(actual);
        }
        #endregion

        #region Test Data

        /// <summary>
        /// Gets the email template data.
        /// </summary>
        /// <value>
        /// The email template data.
        /// </value>
        private static EmailTemplateDTO EmailTemplateDto
        {
            get
            {
                return new EmailTemplateDTO
                {
                    ID = 1,
                    Name = "abc test",
                    Value = "<title></title><meta charset='utf-8' <table border='0' cellpadding='0' cellspacing='0' width='100%'><tbody><tr><td bgcolor='#cc0000' style='background: #cc0000'><center></td><td bgcolor='#cc0000' style='background: #cc0000'><center></td><td><a href='https://test.legalintelligence.com' target='_blank'><img align='top' alt='' </td></tr> />",
                    Description = "new test"
                };
            }
        }

        /// <summary>
        /// Gets the fixed placeholders.
        /// </summary>
        /// <value>
        /// The fixed placeholders.
        /// </value>
        private static List<EmailPlaceholderDTO> FixedPlaceholders
        {
            get
            {
                return new List<EmailPlaceholderDTO>
                    {
                       new EmailPlaceholderDTO { Name = "ADVERTISE", Value = @"<table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">              <tr>               <td valign=""top"" height=""40"" style=""height:40px; font-size:0; line-height:0;""><img src=""https://www.legalintelligence.com/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""40"" style=""display:block;"" alt="""" border=""0"" /></td>              </tr>              <tr>               <td valign=""top"" style=""font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;"">                <strong>Legal Intelligence voor iPad</strong> <br />                Download nu de gratis <a href=""http://www.lipad.nl"" style=""font-size:12px; color:#e31f27; text-decoration:none;"" target=""_blank"">Legal Intelligence</a> app voor de iPad.               </td>              </tr>             </table>" }, 
                       new EmailPlaceholderDTO { Name = "HOME_URL", Value ="https://test.legalintelligence.com" }, 
                       new EmailPlaceholderDTO { Name = "LOGO", Value = @"<span style=""font-weight:bold; color:#cc0000;"">LEGAL</span>INTELLIGENCE" }, 
                       new EmailPlaceholderDTO { Name = "SIGNATURE", Value = @"<tr>               <td valign=""top"" style=""font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;"">Met vriendelijke groet,</td>              </tr>                <tr>               <td valign=""top"" height=""35"" style=""height:35px; font-size:0; line-height:0;""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""35"" style=""display:block;"" alt="""" border=""0"" /></td>              </tr>              <tr>               <td valign=""top"" style=""font-family: Arial, Helvetica, sans-serif; font-size:17px; line-height:21px; color:#9f9b8a; text-align:left;"">                <span style=""font-weight:bold; color:#cc0000;"">LEGAL</span>INTELLIGENCE               </td>              </tr>              <tr>               <td valign=""top"" height=""15"" style=""height:15px; font-size:0; line-height:0;""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""15"" style=""display:block;"" alt="""" border=""0"" /></td>              </tr>              <tr>               <td valign=""top"" style=""font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:17px; color:#333333; text-align:left;"">                Gebouw De Witte Keizer<br />                Vissersdijk 219<br />                3011 GW Rotterdam<br />                 <a href=""https://www.legalintelligence.com/"" style=""font-size:12px; color:#e31f27; text-decoration:none;"" target=""_blank"">legalintelligence.com</a>               </td>              </tr>" },
                       new EmailPlaceholderDTO { Name = "SITE_NAME", Value = "Legal Intelligence"},
                       new EmailPlaceholderDTO { Name = "SITE_COLOR", Value = "#cc0000"},
                       new EmailPlaceholderDTO { Name = "SITE_USERGREETING", Value = "Geachte Legal Intelligence gebruiker"},
                       new EmailPlaceholderDTO { Name = "SITE_ANONYMOUSGREETING", Value = "Geachte heer/mevrouw"},
                       new EmailPlaceholderDTO { Name = "SITE_HELPLINK", Value = @"<a style=""text-decoration:none; color:#cc0000"" href=""https://www.legalintelligence.com/Files/handleidingLI2.pdf"" target=""_blank"">deze handleiding</a>"},
                       new EmailPlaceholderDTO { Name = "INFO_MAIL", Value = "info@legalintelligence.com"},
                       new EmailPlaceholderDTO { Name = "REGARDS", Value = @"Met vriendelijke groet,<br />   Het Legal Intelligence Team"},
                       new EmailPlaceholderDTO { Name = "COMPANY_ADDRESS", Value = @"Volg ons ook op <a href=""mailto:https://www.linkedin.com/company/legal-intelligence"" style=""font-size:12px; color:#e31f27; text-decoration:none;"" target=""_blank"">LinkedIn</a> om op de hoogte te blijven van de laatste updates!<br /><br />Bij vragen, opmerkingen of suggesties horen wij graag van je! Je kunt contact opnemen via: <a href=""mailto:info@legalintelligence.com"" style=""font-size:12px; color:#e31f27; text-decoration:none;"" target=""_blank"">info@legalintelligence.com</a><br /><br />Liever bellen? Wij zijn op werkdagen bereikbaar via:<br />+31 (0)172 88 3600<br /><br /><strong>Bezoekadres</strong><br />Zuidpoolsingel 2<br />2408 ZE Alphen aan den Rijn<br /><strong>Postadres</strong><br />Postbus 4<br />2400 MA Alphen aan den Rijn"},
                       new EmailPlaceholderDTO { Name = "SITE_LOGO", Value = "LI"},
                       new EmailPlaceholderDTO { Name = "IMAGE_PATH", Value = "https://localhost/LIWeb/Content/Images/"}
                    };
            }
        }


        #endregion
    }
}
