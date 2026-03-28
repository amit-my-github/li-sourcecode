using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using Template = LI.BusinessLayer.Mail.Template;

namespace LI.BusinessLayer.Test.Mail
{
    /// <summary>
    /// Template test class
    /// </summary>
    [TestClass]
    public class TemplateTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ITemplate _target;

        /// <summary>
        /// The mock email template cache
        /// </summary>
        private Mock<IEmailTemplateCache> _mockEmailTemplateCache;

        /// <summary>
        /// The mock email placeholder cache
        /// </summary>
        private Mock<IEmailPlaceholderCache> _mockEmailPlaceholderCache;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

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
            _mockEmailTemplateCache = new Mock<IEmailTemplateCache>();
            _mockEmailPlaceholderCache = new Mock<IEmailPlaceholderCache>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockSubSiteInformation.SetupAllProperties();
            _target = new Template("LI", _mockEmailTemplateCache.Object, _mockEmailPlaceholderCache.Object, _mockSubSiteInformation.Object)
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
        /// Scenario: Set template for sending mail
        /// Expectation: The result should not be null. Template text and subject should be set as expected.
        /// </summary>
        [TestMethod]
        public void SetTemplateTest()
        {
            //Arrange 
            const string expectedSubject = "Support: This is test";
            const string expectedTemplateText = @"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.01 Transitional//EN"" """"http://www.w3.org/TR/html4/loose.dtd"">  <html>  <head>    <title></title>    <meta charset=""utf-8"" />    <style type=""text/css"">      @media (max-device-width: 800px) {        *, td, * td { -webkit-text-size-adjust: none !important; }      }        div, p, a, li, td, * { -webkit-text-size-adjust: none; }    </style>  </head>  <body topmargin=""0"" marginheight=""0"" leftmargin=""0"" marginwidth=""0"">    <table border=""0"" cellpadding=""0"" cellspacing=""0"" width=""100%"">      <tr>        <td bgcolor=""#cc0000"" style=""background: #cc0000"">          <!-- HEADER STARTS -->          <center>            <table width=""560"" border=""0"" cellspacing=""0"" cellpadding=""0"">              <tr>                <td valign=""top"" height=""15"" style=""height: 15px; font-size: 0; line-height: 0;"">                  <img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""15"" style=""display: block;"" alt="""" border=""0"" /></td>              </tr>              <tr>                <td valign=""middle"" height=""30"" colspan=""5"" style=""height: 30px; font-size: 0; line-height: 0;""><a href=""https://test.legalintelligence.com"" target=""_blank"">                  <img src=""https://localhost/LIWeb/Content/Images/top-logo-LI.png"" align=""top"" width=""26"" height=""29"" style=""display: block;"" alt="""" border=""0"" /></a></td>              </tr>              <tr>                <td valign=""top"" height=""15"" style=""height: 15px; font-size: 0; line-height: 0;"">                  <img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""15"" style=""display: block;"" alt="""" border=""0"" /></td>              </tr>            </table>          </center>          <!-- HEADER ENDS -->        </td>      </tr>      <tr>        <td valign=""top"">          <center>            <table width=""600"" border=""0"" cellspacing=""0"" cellpadding=""0"">              <tr>                <td valign=""top"" bgcolor=""#ffffff"" style=""background: #ffffff;"">                  <table width=""600"" border=""0"" cellspacing=""0"" cellpadding=""0"">                    <tr>                      <td valign=""top"" width=""20"">                        <img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""20"" height=""1"" style=""display: block;"" alt="""" border=""0"" /></td>                      <td valign=""top"">                        <!-- CONTENT STARTS -->                        <table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">                          <tr>                            <td valign=""top"" height=""40"" style=""height: 40px; font-size: 0; line-height: 0;"">                              <img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""40"" style=""display: block;"" alt="""" border=""0"" /></td>                          </tr>                          <tr>                            <td valign=""top"" style=""font-family: Arial, Helvetica, sans-serif; font-size: 15px; line-height: 19px; color: #333333; text-align: left;""><strong>Geachte Legal Intelligence gebruiker Test User,</strong></td>                          </tr>                          <tr>                            <td valign=""top"" height=""30"" style=""height: 30px; font-size: 0; line-height: 0;"">                              <img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""30"" style=""display: block;"" alt="""" border=""0"" /></td>                          </tr>                          <tr>                            <td valign=""top"">                              <!-- MAIL CONTENT STARTS -->                              <table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">                                <tr>                                  <td valign=""top"" style=""font-family: Arial, Helvetica, sans-serif; font-size: 12px; line-height: 17px; color: #333333; text-align: left;"">Wij hebben onderstaande vraag ontvangen en nemen hierover zo spoedig mogelijk contact met u op.</td>                                </tr>                                <tr>                                  <td valign=""top"" height=""17"" style=""height: 17px; font-size: 0; line-height: 0;"">                                    <img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""17"" style=""display: block;"" alt="""" border=""0"" /></td>                                </tr>                                <tr>                                  <td valign=""top"" bgcolor=""#f0f0f0"" style=""background: #f0f0f0;"">                                    <table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">                                      <tr>                                        <td valign=""top"" width=""20"">                                          <img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""20"" height=""1"" style=""display: block;"" alt="""" border=""0"" /></td>                                        <td valign=""top"" bgcolor=""#f0f0f0"" style=""background: #f0f0f0;"">                                          <table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">                                            <tr>                                              <td valign=""top"" height=""20"" style=""height: 20px; font-size: 0; line-height: 0;"">                                                <img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""20"" style=""display: block;"" alt="""" border=""0"" /></td>                                            </tr>                                            <tr>                                              <td valign=""top"" width=""20%"" style=""font-family: Arial, Helvetica, sans-serif; font-size: 12px; line-height: 16px; color: #333333; text-align: left;"">Onderwerp</td>                                              <td valign=""top"" width=""5%"">                                                <img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""20"" height=""1"" style=""display: block;"" alt="""" border=""0"" /></td>                                              <td valign=""top"" width=""75%"" style=""font-family: Arial, Helvetica, sans-serif; font-size: 12px; line-height: 16px; color: #333333; text-align: left;""><strong>This is test</strong></td>                                            </tr>                                            <tr>                                              <td valign=""top"" height=""20"" style=""height: 20px; font-size: 0; line-height: 0;"">                                                <img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""20"" style=""display: block;"" alt="""" border=""0"" /></td>                                            </tr>                                            <tr>                                              <td valign=""top"" width=""20%"" style=""font-family: Arial, Helvetica, sans-serif; font-size: 12px; line-height: 16px; color: #333333; text-align: left;"">Tekst</td>                                              <td valign=""top"" width=""5%"">                                                <img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""20"" height=""1"" style=""display: block;"" alt="""" border=""0"" /></td>                                              <td valign=""top"" width=""75%"" style=""font-family: Arial, Helvetica, sans-serif; font-size: 12px; line-height: 16px; color: #333333; text-align: left;""><strong>test message</strong></td>                                            </tr>                                            <tr>                                              <td valign=""top"" height=""20"" style=""height: 20px; font-size: 0; line-height: 0;"">                                                <img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""20"" style=""display: block;"" alt="""" border=""0"" /></td>                                            </tr>                                          </table>                                        </td>                                        <td valign=""top"" width=""20"">                                          <img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""20"" height=""1"" style=""display: block;"" alt="""" border=""0"" /></td>                                      </tr>                                    </table>                                  </td>                                </tr>                              </table>                              <!-- MAIL CONTENT ENDS -->                            </td>                          </tr>                          <tr>                            <td valign=""top"" height=""30"" style=""height: 30px; font-size: 0; line-height: 0;"">                              <img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""30"" style=""display: block;"" alt="""" border=""0"" /></td>                          </tr>                          <tr>               <td valign=""top"" style=""font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;"">Met vriendelijke groet,<br />   Het Legal Intelligence Team</td>              </tr>                <tr>               <td valign=""top"" height=""35"" style=""height:35px; font-size:0; line-height:0;""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""35"" style=""display:block;"" alt="""" border=""0"" /></td>              </tr>              <tr>               <td valign=""top"" style=""font-family: Arial, Helvetica, sans-serif; font-size:17px; line-height:21px; color:#9f9b8a; text-align:left;"">                <span style=""font-weight:bold; color:#cc0000;"">LEGAL</span>INTELLIGENCE               </td>              </tr>              <tr>               <td valign=""top"" height=""15"" style=""height:15px; font-size:0; line-height:0;""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""15"" style=""display:block;"" alt="""" border=""0"" /></td>              </tr>              <tr>               <td valign=""top"" style=""font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:17px; color:#333333; text-align:left;"">                Volg ons ook op <a href=""https://nl.linkedin.com/company/legal-intelligence"" style=""font-size:12px; color:#e31f27; text-decoration:none;"" target=""_blank"">LinkedIn</a> om op de hoogte te blijven van de laatste updates! <br /> <br /> Bij vragen, opmerkingen of suggesties horen wij graag van je! Je kunt contact opnemen via: <a href=""mailto:info@legalintelligence.com"" style=""font-size:12px; color:#e31f27; text-decoration:none;"">info@legalintelligence.com</a> <br /> <br /> Liever bellen? Wij zijn op werkdagen bereikbaar via:<br /> +31 (0)172 88 3600 <br /> <br /> <strong>Bezoekadres</strong><br /> Zuidpoolsingel 2<br /> 2408 ZE Alphen aan den Rijn<br /> <strong>Postadres</strong><br /> Postbus 4<br /> 2400 MA Alphen aan den Rijn               </td>              </tr>                           <tr>                            <td valign=""top"" height=""30"" style=""height: 30px; font-size: 0; line-height: 0;"">                              <img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""30"" style=""display: block;"" alt="""" border=""0"" /></td>                          </tr>                        </table>                        <!-- CONTENT ENDS -->                      </td>                      <td valign=""top"" width=""20"">                        <img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""20"" height=""1"" style=""display: block;"" alt="""" border=""0"" /></td>                    </tr>                   <tr>                      <td colspan=""3"" height=""1"" style=""height: 1px; border-top: 1px solid #f0f0f0;"">                        <img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""20"" height=""1"" style=""display: block;"" alt="""" border=""0"" /></td>                    </tr>                    <tr>                      <td valign=""top"" width=""20"">                        <img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""20"" height=""1"" style=""display: block;"" alt="""" border=""0"" /></td>                      <td valign=""top"">                        <!-- ADS STARTS -->                        <table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">              <tr>               <td valign=""top"" height=""40"" style=""height:40px; font-size:0; line-height:0;""><img src=""https://www.legalintelligence.com/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""40"" style=""display:block;"" alt="""" border=""0"" /></td>              </tr>              <tr>               <td valign=""top"" style=""font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;"">                <strong>Legal Intelligence voor iPad</strong> <br />                Download nu de gratis <a href=""http://www.lipad.nl"" style=""font-size:12px; color:#e31f27; text-decoration:none;"" target=""_blank"">Legal Intelligence</a> app voor de iPad.               </td>              </tr>             </table>             <!-- ADS ENDS -->                      </td>                      <td valign=""top"" width=""20"">                        <img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""20"" height=""1"" style=""display: block;"" alt="""" border=""0"" /></td>                    </tr>                  </table>                </td>              </tr>            </table>          </center>        </td>      </tr>      <tr>        <td valign=""top"" height=""20"" style=""height: 20px; font-size: 0; line-height: 0;"">          <img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""20"" style=""display: block;"" alt="""" border=""0"" /></td>      </tr>    </table>  </body>  </html>";
            const string templateKey = "Info_Feedback_User";
            _mockEmailPlaceholderCache.Setup(x => x.GetFixedPlaceholders(It.IsAny<int>(), It.IsAny<string>())).Returns(MailTestData.FixedPlaceholders);
            _mockEmailTemplateCache.Setup(x => x.GetTemplate(It.IsAny<string>(),It.IsAny<string>())).Returns(MailTestData.TemplateData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(Common.TestData.LegalIntelligenceSubSite);

            //Act
            var actual = _target.SetTemplate(templateKey, MailTestData.TemplatePlaceholders, MailTestData.GlobalPlaceholders);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedTemplateText, actual.Item1, "Template text of mail is not equal");
            Assert.AreEqual(expectedSubject, actual.Item2, "Subject of mail is not equal");
        }

        /// <summary>
        /// Scenario: Set template returns null when no template found
        /// Expectation: The result should be null.
        /// </summary>
        [TestMethod]
        public void SetTemplateNullTest()
        {
            //Arrange 
            const string templateKey = "Info_Feedback_User";

            //Act
            var actual = _target.SetTemplate(templateKey, MailTestData.TemplatePlaceholders, MailTestData.GlobalPlaceholders);

            //Assert
            Assert.IsNull(actual);
        }
        #endregion
    }
}