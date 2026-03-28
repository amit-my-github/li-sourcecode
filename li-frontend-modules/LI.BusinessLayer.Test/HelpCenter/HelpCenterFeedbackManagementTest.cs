using LI.BusinessLayer.HelpCenter;
using LI.BusinessLayer.Integrations.Jira;
using LI.BusinessLayer.Integrations.MicrosoftTeams;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.HelpCenter;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.HelpCenter;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.HelpCenter
{
    /// <summary>
    /// HelpCenter Feedback Management Test Class
    /// </summary>
    [TestClass]
    public class HelpCenterFeedbackManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IFeedbackManagement _target;

        /// <summary>
        /// The mock steps repository
        /// </summary>
        private Mock<IHelpCenterFeedbackRepository> _mockFeedbackRepository;

        /// <summary>
        /// The mock jira manager
        /// </summary>
        private Mock<IJiraManager> _mockJiraManager;

        /// <summary>
        /// The mock help center subtopic repository
        /// </summary>
        private Mock<IHelpCenterSubtopicRepository> _mockHelpCenterSubtopicRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock microsoft teams client
        /// </summary>
        private Mock<IMicrosoftTeamsClient> _mockMicrosoftTeamsClient;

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
            _mockFeedbackRepository = new Mock<IHelpCenterFeedbackRepository>();
            _mockJiraManager = new Mock<IJiraManager>();
            _mockHelpCenterSubtopicRepository = new Mock<IHelpCenterSubtopicRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockMicrosoftTeamsClient = new Mock<IMicrosoftTeamsClient>();
            _target = new FeedbackManagement(SubSiteCode.LegalIntelligence, _mockFeedbackRepository.Object, _mockJiraManager.Object, _mockHelpCenterSubtopicRepository.Object, _mockAppUserRepository.Object, _mockMicrosoftTeamsClient.Object)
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

        #region Method

        /// <summary>
        /// Scenario: Test the method save feedback data.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void SaveHelpCenterFeedbackTest()
        {
            //Arrange

            const long id = 300;
            const long expectedStatus = 300;
            var feedback = new HelpCenterFeedback { SubtopicId = 101, FeedbackText = "Feedback test1", UserId = 1, IsHappy = true};
            _mockFeedbackRepository.Setup(x => x.Save(It.IsAny<Data.Entity.HelpCenterFeedback>())).Returns(id);
            _mockMicrosoftTeamsClient.Setup(x => x.PostMessage(It.IsAny<MicrosoftTeamsConfiguration>(), It.IsAny<MicrosoftTeamsMessage>())).Verifiable();

            //Act
            var actual = _target.Save(feedback);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
            Assert.AreEqual(expectedStatus, actual, "Status is not equal");
            _mockMicrosoftTeamsClient.Verify(x => x.PostMessage(It.IsAny<MicrosoftTeamsConfiguration>(), It.IsAny<MicrosoftTeamsMessage>()), Times.Once);

        }

        /// <summary>
        /// Saves the help center negative feedback test.
        /// </summary>
        [TestMethod]
        public void SaveHelpCenterNegativeFeedbackTest()
        {
            //Arrange
            const long id = 300;
            const long expectedStatus = 300;
            var feedback = new HelpCenterFeedback { SubtopicId = 101, FeedbackText = "Feedback test1", UserId = 1, IsHappy = false };
            _mockFeedbackRepository.Setup(x => x.Save(It.IsAny<Data.Entity.HelpCenterFeedback>())).Returns(id);
            _mockHelpCenterSubtopicRepository.Setup(x => x.GetSubtopic(It.IsAny<long>())).Returns(HelpCenterDetail);
            _mockAppUserRepository.Setup(x => x.GetUserDataById(It.IsAny<int>())).Returns(UserDetail);
            _mockJiraManager.Setup(x => x.CreateIssue(It.IsAny<JiraConfiguration>(), It.IsAny<JiraIssue>())).Verifiable();
            _mockMicrosoftTeamsClient.Setup(x=>x.PostMessage(It.IsAny<MicrosoftTeamsConfiguration>(), It.IsAny<MicrosoftTeamsMessage>())).Verifiable();
            

            //Act
            var actual = _target.Save(feedback);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
            Assert.AreEqual(expectedStatus, actual, "Status is not equal");
            _mockJiraManager.Verify(x => x.CreateIssue(It.IsAny<JiraConfiguration>(), It.IsAny<JiraIssue>()), Times.Once);
            _mockMicrosoftTeamsClient.Verify(x=>x.PostMessage(It.IsAny<MicrosoftTeamsConfiguration>(), It.IsAny<MicrosoftTeamsMessage>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test the method save feedback data to be null.
        /// Expectation: Result should not found.
        /// </summary>
        [TestMethod]
        public void SaveHelpCenterFeedbackNullTest()
        {
            //Arrange
            const long expectedStatus = 0;
            _mockFeedbackRepository.Setup(x => x.Save(It.IsAny<Data.Entity.HelpCenterFeedback>())).Returns(0);
            
            //Act
            var actual = _target.Save(null);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the help center detail.
        /// </summary>
        /// <value>
        /// The help center detail.
        /// </value>
        private static HelpCenterSubtopicDTO HelpCenterDetail
        {
            get
            {
                return new HelpCenterSubtopicDTO
                {
                    Title = "how to make a dossier",
                    TopicTitle = "Dossier"
                };
            }
        }

        /// <summary>
        /// Gets the user detail.
        /// </summary>
        /// <value>
        /// The user detail.
        /// </value>
        private static AppUserDTO UserDetail
        {
            get
            {
                return new AppUserDTO
                {
                    Email = "User@user.comx",
                    FullName = "UserName",
                    CompanyName = "UserCompany"
                };
            }
        }

        #endregion

    }
}