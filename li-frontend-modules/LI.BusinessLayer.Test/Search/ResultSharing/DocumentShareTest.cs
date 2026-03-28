using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Search.ResultSharing;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using EmailTemplate = LI.Model.BusinessModel.General.EmailTemplate;

namespace LI.BusinessLayer.Test.Search.ResultSharing
{
    /// <summary>
    /// Document share test class
    /// </summary>
    [TestClass]
    public class DocumentShareTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDocumentShare _target;

        /// <summary>
        /// The mock HTML generator
        /// </summary>
        private Mock<IHtmlGenerator> _mockHtmlGenerator;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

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
            _mockHtmlGenerator = new Mock<IHtmlGenerator>();
            _mockHtmlGenerator.SetupAllProperties();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAppUserRepository.SetupAllProperties();
            _mockMailManager = new Mock<IMailManager>();
            _mockMailManager.SetupAllProperties();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockSubSiteInformation.SetupAllProperties();
            _target = new DocumentShare("LI", _mockAppUserRepository.Object, _mockMailManager.Object, _mockSubSiteInformation.Object, _mockHtmlGenerator.Object)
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
        /// Scenario: Test the share method with valid data.
        /// Expectation: Result should not be empty and return generated html string. 
        ///</summary>
        [TestMethod]
        public void ShareTest()
        {
            //Arrange 
            _mockAppUserRepository.Setup(x => x.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser { FullName = "Test User", Email = "test@test.comx"});
            _mockAppUserRepository.Setup(x => x.GetAutoLogOnUserCount(It.IsAny<int>(), It.IsAny<string>())).Returns(1);
            _mockSubSiteInformation.Setup(x => x.GetSiteNameByCode(It.IsAny<string>())).Returns("Legal Intelligence");
            _mockHtmlGenerator.Setup(x => x.Generate(It.IsAny<DocumentShareData>())).Returns("<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\"><tr><td valign=\"top\" style=\"font-family:Verdana, Arial, sans-serif;font-size:16px;line-height:19px;color:#333333;text-align:left;width:10px;padding-right:10px\">1.</td><td valign=\"top\" style=\"font-family:Verdana, Arial, sans-serif;font-size:12px;line-height:19px;color:#333333;text-align:left\"><a href=\"https://localhost/LIWeb/documents/13216709\\?srcfrm=Dossiers&amp;t=PUo5Hg7zK7ohbFBvujXLv0G016JIvUVFQtYYYk1AU2oBISUeQ0n5Qgb0RSmwzy0vdOuWE1a+jG7flUqpzJgkuYIppuRNaa7x4dhmZLwoZPayWeW3JYjclFDshhG29HmWJoRvGCDexBce+AT7Ofvk3MVhkZPg2tDCCTUCpxkopW4+Q5kqd8hmZhvV1znrv0jf\" style=\"font-size:16px;color:#333333;text-decoration:none;target:_blank;font-weight:bold\">Test</a><br>This is test<br></td></tr><tr><td colspan=\"2\" valign=\"top\" height=\"10\" style=\"height:10px;font-size:0;line-height:0\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"1\" height=\"10\" style=\"display:block\" /></td></tr><tr><td valign=\"top\" style=\"font-family:Verdana, Arial, sans-serif;font-size:16px;line-height:19px;color:#333333;text-align:left;width:10px;padding-right:10px\">2.</td><td valign=\"top\" style=\"font-family:Verdana, Arial, sans-serif;font-size:12px;line-height:19px;color:#333333;text-align:left\"><a href=\"https://localhost/LIWeb/documents/10201255\\?srcfrm=Dossiers&amp;t=PUo5Hg7zK7ohbFBvujXLv0G016JIvUVFQtYYYk1AU2oBISUeQ0n5Qgb0RSmwzy0vdOuWE1a+jG7flUqpzJgkuYIppuRNaa7x4dhmZLwoZPayWeW3JYjclFDshhG29HmWJoRvGCDexBce+AT7Ofvk3MVhkZPg2tDCCTUCpxkopW4+Q5kqd8hmZhvV1znrv0jf\" style=\"font-size:16px;color:#333333;text-decoration:none;target:_blank;font-weight:bold\">Test</a><br>This is test<br></td></tr><tr><td colspan=\"2\" valign=\"top\" height=\"10\" style=\"height:10px;font-size:0;line-height:0\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"1\" height=\"10\" style=\"display:block\" /></td></tr></table>");
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetActiveUserIdByEmailAddress(It.IsAny<string>())).Returns(1);

            var emailSearchRequest = GetEmailSearchRequest;
            emailSearchRequest.Identity = "liadmin@li.com";
            emailSearchRequest.UserId = 1;

            //Act
            _target.Share(emailSearchRequest, ShareDocuments);

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(3));
        }

        /// <summary>
        /// Scenario: Test the share method with invalid data.
        /// Expectation: Result should not be empty and return generated html string. 
        ///</summary>
        [TestMethod]
        public void ShareWithInvalidDataTest()
        {
            //Arrange 
            _mockAppUserRepository.Setup(x => x.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser { FullName = "Test User", Email = "test@test.comx" });
            _mockAppUserRepository.Setup(x => x.GetAutoLogOnUserCount(It.IsAny<int>(), It.IsAny<string>())).Returns(0);
            _mockSubSiteInformation.Setup(x => x.GetSiteNameByCode(It.IsAny<string>())).Returns("Legal Intelligence");
            _mockHtmlGenerator.Setup(x => x.Generate(It.IsAny<DocumentShareData>())).Returns("<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\"><tr><td valign=\"top\" style=\"font-family:Verdana, Arial, sans-serif;font-size:16px;line-height:19px;color:#333333;text-align:left;width:10px;padding-right:10px\">1.</td><td valign=\"top\" style=\"font-family:Verdana, Arial, sans-serif;font-size:12px;line-height:19px;color:#333333;text-align:left\"><a href=\"https://localhost/LIWeb/documents/13216709\\?srcfrm=Dossiers&amp;t=PUo5Hg7zK7ohbFBvujXLv0G016JIvUVFQtYYYk1AU2oBISUeQ0n5Qgb0RSmwzy0vdOuWE1a+jG7flUqpzJgkuYIppuRNaa7x4dhmZLwoZPayWeW3JYjclFDshhG29HmWJoRvGCDexBce+AT7Ofvk3MVhkZPg2tDCCTUCpxkopW4+Q5kqd8hmZhvV1znrv0jf\" style=\"font-size:16px;color:#333333;text-decoration:none;target:_blank;font-weight:bold\">Test</a><br>This is test<br></td></tr><tr><td colspan=\"2\" valign=\"top\" height=\"10\" style=\"height:10px;font-size:0;line-height:0\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"1\" height=\"10\" style=\"display:block\" /></td></tr><tr><td valign=\"top\" style=\"font-family:Verdana, Arial, sans-serif;font-size:16px;line-height:19px;color:#333333;text-align:left;width:10px;padding-right:10px\">2.</td><td valign=\"top\" style=\"font-family:Verdana, Arial, sans-serif;font-size:12px;line-height:19px;color:#333333;text-align:left\"><a href=\"https://localhost/LIWeb/documents/10201255\\?srcfrm=Dossiers&amp;t=PUo5Hg7zK7ohbFBvujXLv0G016JIvUVFQtYYYk1AU2oBISUeQ0n5Qgb0RSmwzy0vdOuWE1a+jG7flUqpzJgkuYIppuRNaa7x4dhmZLwoZPayWeW3JYjclFDshhG29HmWJoRvGCDexBce+AT7Ofvk3MVhkZPg2tDCCTUCpxkopW4+Q5kqd8hmZhvV1znrv0jf\" style=\"font-size:16px;color:#333333;text-decoration:none;target:_blank;font-weight:bold\">Test</a><br>This is test<br></td></tr><tr><td colspan=\"2\" valign=\"top\" height=\"10\" style=\"height:10px;font-size:0;line-height:0\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"1\" height=\"10\" style=\"display:block\" /></td></tr></table>");
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetActiveUserIdByEmailAddress(It.IsAny<string>())).Returns(1);

            var emailSearchRequest = GetEmailSearchRequest;
            emailSearchRequest.UserId = 0;

            //Act
            _target.Share(emailSearchRequest, ShareDocuments);

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(3));
        }

        /// <summary>
        /// Scenario: Test get email subject for search result email.
        /// Expectation: Result should not be empty and return subject respected to dossier search. 
        ///</summary>
        [TestMethod]
        public void GetEmailSubjectForSearchTest()
        {
            //Arrange
            const string expectedSubject = "Search results from Legal Intelligence";
            _mockSubSiteInformation.Setup(x => x.GetSiteNameByCode(It.IsAny<string>())).Returns("Legal Intelligence");

            //Act
            var po = new PrivateObject(_target);
            var actualSubject = (string)po.Invoke("GetEmailSubject", new object[] { "", "basic search" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expectedSubject, actualSubject, "Subjects are not equal");
        }

        /// <summary>
        /// Scenario: Test get email subject for dossier search result email.
        /// Expectation: Result should not be empty and return subject respected to dossier search. 
        ///</summary>
        [TestMethod]
        public void GetEmailSubjectForDossierSearchTest()
        {
            //Arrange
            const string expectedSubject = "Dossier from Legal Intelligence";
            _mockSubSiteInformation.Setup(x => x.GetSiteNameByCode(It.IsAny<string>())).Returns("Legal Intelligence");

            //Act
            var po = new PrivateObject(_target);
            var actualSubject = (string)po.Invoke("GetEmailSubject", new object[] { "", "Dossiers" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expectedSubject, actualSubject, "Subjects are not equal");
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the email search result request.
        /// </summary>
        /// <value>
        /// The email search result request.
        /// </value>
        private static EmailSearchResultRequest GetEmailSearchRequest
        {
            get
            {
                var response = new EmailSearchResultRequest
                    {
                        CompanyThemePath = "https://localhost/LIWeb/Content/Themes/Red/Images/",
                        DocumentPlaceholder = Core.Common.Constants.Placeholder.EmailDocuments,
                        EmailTemplateData = new EmailTemplate(),
                        IsEmailToOwner = true,
                        SearchType = "basic search",
                        EmailSubject = "This is test",
                        EmailText = "hello, "+ Core.Common.Constants.Placeholder.EmailDocuments + " regards, test"
                };
                response.Recipients.AddRange(new List<string> { "test@test1.comx", "test@test2.comx" });
                return response;
            }
        }

        /// <summary>
        /// Gets the share documents.
        /// </summary>
        /// <value>
        /// The share documents.
        /// </value>
        private static List<Model.BusinessModel.SearchV2.Document> ShareDocuments
        {
            get
            {
                var response = new List<Model.BusinessModel.SearchV2.Document>
                    {
                        new Model.BusinessModel.SearchV2.Document
                            {
                                Id = "13216313",
                                Title = "Test",
                                Url = "documents/13216313?srcfrm=Dossiers"
                            },
                        new Model.BusinessModel.SearchV2.Document
                            {
                                Id = "13216310",
                                Title = "Test",
                                Url = "documents/13216310?srcfrm=Dossiers"
                            }
                    };
                return response;
            }
        }

        #endregion
    }
}