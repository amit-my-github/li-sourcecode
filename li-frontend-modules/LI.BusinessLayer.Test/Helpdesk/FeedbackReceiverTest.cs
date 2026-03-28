using LI.BusinessLayer.Helpdesk;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Helpdesk
{
    /// <summary>
    /// Feedback Receiver Test Class.
    /// </summary>
    [TestClass]
    public class FeedbackReceiverTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IFeedbackReceiver _target;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        #endregion

        #region Properties

        /// <summary>
        /// The test context
        /// </summary>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test  attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockMailManager = new Mock<IMailManager>();
            _target = new FeedbackReceiver(SubSiteCode.DefaultSubSiteCode, _mockCompanyRepository.Object, _mockSubSiteInformation.Object, _mockMailManager.Object)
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
        /// Scenario:User sends the feedback,Admin will receive mail about user feedback,mail is received by specific mail address set by admin.
        /// Expectation: Send mail function should be call.
        /// </summary>
        [TestMethod]
        public void SendFeedbackTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(GetSiteInformation());
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanySettings(It.IsAny<int>())).Returns(GetCompany());

            //Act
            _target.SendFeedback(GetFeedback());

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario:User sends feedback which will be received by Admin and help desk person if assigned to company.
        /// Expectation: Send mail function should be call.
        /// </summary>
        [TestMethod]
        public void SendFeedbackWhenHelpdeskIsDisableTest()
        {
            //Arrange
            var companyWithoutHelpdesk = GetCompany();
            companyWithoutHelpdesk.IsHelpdesk = false;
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(GetSiteInformation());
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanySettings(It.IsAny<int>())).Returns(companyWithoutHelpdesk);

            //Act
            _target.SendFeedback(GetFeedback());

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario:User sends feedback which will be received by Admin and help desk person if assigned to company.
        /// Expectation: Send mail function should be call.
        /// </summary>
        [TestMethod]
        public void SendFeedbackWhenHelpdeskWithoutNonHtmlEmailIsDisableTest()
        {
            //Arrange
            var helpdeskWithoutNonHtmlEmail = GetCompany();
            helpdeskWithoutNonHtmlEmail.SendNonHtmlHelpdeskEmail = false;
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(GetSiteInformation());
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanySettings(It.IsAny<int>())).Returns(helpdeskWithoutNonHtmlEmail);

            //Act
            _target.SendFeedback(GetFeedback());

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario:User sends feedback with null company id.
        /// Expectation:Send mail function should be call.
        /// </summary>
        [TestMethod]
        public void SendFeedbackWithNullCompanyId()
        {
            //Arrange
            var nullCompanyId = GetFeedback();
            nullCompanyId.CompanyId = null;
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(GetSiteInformation());
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            _target.SendFeedback(nullCompanyId);

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(2));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the company information.
        /// </summary>
        /// <returns>Returns the company settings details.</returns>
        private static CompanyDTO GetCompany()
        {
            return new CompanyDTO { IsHelpdesk = true, SendNonHtmlHelpdeskEmail = true, HelpdeskEmail = "z@lix.com", FeedbackText = "Hello we will reach to you immediately." };
        }

        /// <summary>
        /// Gets the site information.
        /// </summary>
        /// <returns>Returns company site code.</returns>
        private static SiteInformationDTO GetSiteInformation()
        {
            return new SiteInformationDTO
            {
                Code = "LI"
            };
        }

        /// <summary>
        /// Gets the feedback.
        /// </summary>
        /// <returns>Returns user feedback details.</returns>
        private static Feedback GetFeedback()
        {
            return new Feedback
            {
                Name = "xyz",
                Email = "z@lix.com",
                Subject = "Helpdesk",
                Message = "Helpdesk is not working",
                FeedbackType = "Ask",
                CompanyId = 746,
            };
        }

        #endregion
    }
}
