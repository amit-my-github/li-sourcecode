using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.HelpCenter;
using LI.Web.Controllers.Common;
using LI.Web.Core.General;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace LI.Web.Test.Controllers.Common
{
    /// <summary>
    /// Information Panel Controller Test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class InformationPanelControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private InformationPanelController _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "Controller is already disposed in MyTestCleanup method.")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new InformationPanelController
            {
                TopicService = MockTopicsServiceProxy,
                SubtopicService = MockSubtopicServiceProxy,
                LoggingService = MockLoggingServiceProxy,
                CompanyManagementService = MockCompanyManagementServiceProxy
            };
            InitializeController(_target);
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
        /// Scenario: Test method to test Get information panel details method.
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void GetInfoPanelDetailsTest()
        {
            //Arrange
            const string topic = InformationPanelTopic.Dossiers;
            SessionManager.CurrentUiCultureCode = CultureCode.DutchNetherlands;
            const int companyId = 832;
            var request = new SubtopicsRequest
            {
                TopicId = 2
            };
            MockTopicsServiceProxy.Expect(x => x.GetTopics(true)).Return(TopicDetail()).IgnoreArguments();
            MockSubtopicServiceProxy.Expect(x => x.GetSubtopicsByTopicId(request)).Return(SubtopicsListResponse()).IgnoreArguments();
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();
            MockCompanyManagementServiceProxy.Expect(x => x.GetHelpdeskEmail(companyId)).Return("test@comx.com").IgnoreArguments();
            
            //Act
            var actual = _target.GetInfoPanelDetails(topic);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
        }

        /// <summary>
        /// Scenario: Test method to test Get information panel details method when no sub topics.
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void GetInfoPanelDetailsWhenNoSubtopicsTest()
        {
            //Arrange
            const string topic = "";
            const int companyId = 832;
            MockTopicsServiceProxy.Expect(x => x.GetTopics(true)).Return(TopicDetail()).IgnoreArguments();
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();
            MockCompanyManagementServiceProxy.Expect(x => x.GetHelpdeskEmail(companyId)).Return("test@comx.com").IgnoreArguments();

            //Act
            var actual = _target.GetInfoPanelDetails(topic);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Topics the detail.
        /// </summary>
        /// <returns>
        /// Returns the topic detail.
        /// </returns>
        private static ICollection<TopicDetail> TopicDetail()
        {
            return new List<TopicDetail>
            {
                new TopicDetail
                {
                    CultureCode = CultureCode.DutchNetherlands,
                    Id = 6,
                    Icon = "Test",
                    Title = "DOSSIERS",
                    IsEnabled = true
                }
            };
        }

        /// <summary>
        /// Subtopics the list response.
        /// </summary>
        /// <returns>
        /// Returns the list of subtopics.
        /// </returns>
        private static SubtopicsListResponse SubtopicsListResponse()
        {
            var subtopicsListResponse = new SubtopicsListResponse();
            subtopicsListResponse.SubtopicsList.AddRange(new List<SubtopicDetail>
            {
                new SubtopicDetail
                {
                    Id = 1,
                    TopicId = 2,
                    Title = "DOSSIERS",
                    Icon = "Test"
                },
                new SubtopicDetail
                {
                    Id = 2,
                    TopicId = 2,
                    Title = "ALERTS",
                    Icon ="Test"
                }
            });
            return subtopicsListResponse;
        }

        #endregion
    }
}
