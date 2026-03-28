using LI.BusinessLayer.Nps;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Nps;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Nps
{
    /// <summary>
    /// Nps campaign data processor test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    [TestClass]
    public class NpsCampaignDataProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INpsCampaignDataProcessor _target;

        /// <summary>
        /// The mock Nps campaign manager
        /// </summary>
        private Mock<INpsCampaignManager> _mockNpsCampaignManager;

        /// <summary>
        /// The mock Nps campaign statistic manager
        /// </summary>
        private Mock<INpsCampaignStatisticManager> _mockNpsCampaignStatisticManager;

        /// <summary>
        /// The mock feedback campaign provider
        /// </summary>
        private Mock<IFeedbackCampaignProvider> _mockFeedbackCampaignProvider;

        /// <summary>
        /// The mock feature access provider
        /// </summary>
        private Mock<IFeatureAccessProvider> _mockFeatureAccessProvider;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the content of the text.
        /// </summary>
        /// <value>
        /// The content of the text.
        /// </value>
        public TextContent TextContent { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockNpsCampaignManager = new Mock<INpsCampaignManager>();
            _mockNpsCampaignStatisticManager = new Mock<INpsCampaignStatisticManager>();
            _mockFeedbackCampaignProvider = new Mock<IFeedbackCampaignProvider>();
            _mockFeatureAccessProvider = new Mock<IFeatureAccessProvider>();
            _target = new NpsCampaignDataProcessor(SubSiteCode.LegalIntelligence, _mockNpsCampaignManager.Object, _mockNpsCampaignStatisticManager.Object, _mockFeedbackCampaignProvider.Object, _mockFeatureAccessProvider.Object) { UiCultureCode = CultureCode.DutchNetherlands };
        }

        /// <summary>
        ///  Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods


        /// <summary>
        /// Scenario: Test "SaveFeedbackCampaign" method for null Request.
        /// Expectation: SaveFeedbackCampaign method never call.
        /// </summary>
        [TestMethod]
        public void SaveFeedbackCampaignNullRequestTest()
        {
            //Act
            _target.SaveFeedbackCampaign(null);

            //Assert
            _mockNpsCampaignStatisticManager.Verify(x => x.AddNpsCampaignStatistic(It.IsAny<CompanyNetPromoterScoreData>()), Times.Never);
            _mockNpsCampaignManager.Verify(x => x.AddNpsCampaign(It.IsAny<CampaignData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "SaveFeedbackCampaign" method for save Nps feedback campaign.
        /// Expectation: SaveFeedbackCampaign method should be call once.
        /// </summary>
        [TestMethod]
        public void SaveFeedbackCampaignRequestTest()
        {
            //Arrange
            var request = NpsFeedbackRequest;
            request.SurveyDrivers.AddRange(new List<NpsFeedbackCampaignDriverMetadata>
            {
                new NpsFeedbackCampaignDriverMetadata
                {
                    Code = "ACTIVATION"
                },
                new NpsFeedbackCampaignDriverMetadata
                {
                    Code = "ACTIVATION_OTHERS",
                    Remarks = "This is test"
                }
            });
            _mockFeedbackCampaignProvider.Setup(x => x.GetFeedbackIdByCode(It.IsAny<string>())).Returns(1);
            _mockNpsCampaignStatisticManager.Setup(x => x.AddNpsCampaignStatistic(It.IsAny<CompanyNetPromoterScoreData>())).Verifiable();
            _mockNpsCampaignManager.Setup(x => x.AddNpsCampaign(It.IsAny<CampaignData>())).Verifiable();
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            //Act
            _target.SaveFeedbackCampaign(request);

            //Assert
            _mockNpsCampaignStatisticManager.Verify(x => x.AddNpsCampaignStatistic(It.IsAny<CompanyNetPromoterScoreData>()), Times.AtLeastOnce);
            _mockNpsCampaignManager.Verify(x => x.AddNpsCampaign(It.IsAny<CampaignData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "SaveFeedbackCampaign" method for save Nps feedback campaign with passives score.
        /// Expectation: SaveFeedbackCampaign method should be call once.
        /// </summary>
        [TestMethod]
        public void SaveFeedbackCampaignRequestWithPassivesTest()
        {
            //Arrange
            _mockFeedbackCampaignProvider.Setup(x => x.GetFeedbackIdByCode(It.IsAny<string>())).Returns(1);
            _mockNpsCampaignStatisticManager.Setup(x => x.AddNpsCampaignStatistic(It.IsAny<CompanyNetPromoterScoreData>())).Verifiable();
            _mockNpsCampaignManager.Setup(x => x.AddNpsCampaign(It.IsAny<CampaignData>())).Verifiable();
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            //Act
            _target.SaveFeedbackCampaign(NpsFeedbackRequestWithPassives);

            //Assert
            _mockNpsCampaignStatisticManager.Verify(x => x.AddNpsCampaignStatistic(It.IsAny<CompanyNetPromoterScoreData>()), Times.AtLeastOnce);
            _mockNpsCampaignManager.Verify(x => x.AddNpsCampaign(It.IsAny<CampaignData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "SaveFeedbackCampaign" method for save Nps feedback campaign with promoter score.
        /// Expectation: SaveFeedbackCampaign method should be call once.
        /// </summary>
        [TestMethod]
        public void SaveFeedbackCampaignRequestWithPromotersTest()
        {
            //Arrange
            _mockFeedbackCampaignProvider.Setup(x => x.GetFeedbackIdByCode(It.IsAny<string>())).Returns(1);
            _mockNpsCampaignStatisticManager.Setup(x => x.AddNpsCampaignStatistic(It.IsAny<CompanyNetPromoterScoreData>())).Verifiable();
            _mockNpsCampaignManager.Setup(x => x.AddNpsCampaign(It.IsAny<CampaignData>())).Verifiable();
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            //Act
            _target.SaveFeedbackCampaign(NpsFeedbackWithPromotersRequest);

            //Assert
            _mockNpsCampaignStatisticManager.Verify(x => x.AddNpsCampaignStatistic(It.IsAny<CompanyNetPromoterScoreData>()), Times.AtLeastOnce);
            _mockNpsCampaignManager.Verify(x => x.AddNpsCampaign(It.IsAny<CampaignData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "SaveFeedbackCampaign" method for save Nps feedback campaign with create jira issue.
        /// Expectation: SaveFeedbackCampaign method should be call once.
        /// </summary>
        [TestMethod]
        public void SaveFeedbackCampaignRequestForAllowContactTest()
        {
            //Arrange
            _mockFeedbackCampaignProvider.Setup(x => x.GetFeedbackIdByCode(It.IsAny<string>())).Returns(1);
            _mockNpsCampaignStatisticManager.Setup(x => x.AddNpsCampaignStatistic(It.IsAny<CompanyNetPromoterScoreData>())).Verifiable();
            _mockNpsCampaignManager.Setup(x => x.AddNpsCampaign(It.IsAny<CampaignData>())).Verifiable();
            _mockNpsCampaignManager.Setup(x => x.CreateJiraIssue(It.IsAny<List<CampaignData>>())).Verifiable();
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            //Act
            _target.SaveFeedbackCampaign(NpsFeedbackWithAllowContactRequest);

            //Assert
            _mockNpsCampaignStatisticManager.Verify(x => x.AddNpsCampaignStatistic(It.IsAny<CompanyNetPromoterScoreData>()), Times.AtLeastOnce);
            _mockNpsCampaignManager.Verify(x => x.AddNpsCampaign(It.IsAny<CampaignData>()), Times.AtLeastOnce);
            _mockNpsCampaignManager.Verify(x => x.CreateJiraIssue(It.IsAny<List<CampaignData>>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "SaveFeedbackCampaign" method for save the feedback campaign request with usage criteria triggered points of search with filter test.
        /// Expectation: SaveFeedbackCampaign method should be call once.
        /// </summary>
        [TestMethod]
        public void SaveFeedbackCampaignRequestWithUsageCriteriaTriggeredPointsOfSearchWithFilterTest()
        {
            //Arrange
            _mockFeedbackCampaignProvider.Setup(x => x.GetFeedbackIdByCode(It.IsAny<string>())).Returns(1);
            _mockNpsCampaignStatisticManager.Setup(x => x.AddNpsCampaignStatistic(It.IsAny<CompanyNetPromoterScoreData>())).Verifiable();
            _mockNpsCampaignManager.Setup(x => x.AddNpsCampaign(It.IsAny<CampaignData>())).Verifiable();
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            //Act
            _target.SaveFeedbackCampaign(NpsFeedbackWithSearchWithFilterRequest);

            //Assert
            _mockNpsCampaignStatisticManager.Verify(x => x.AddNpsCampaignStatistic(It.IsAny<CompanyNetPromoterScoreData>()), Times.AtLeastOnce);
            _mockNpsCampaignManager.Verify(x => x.AddNpsCampaign(It.IsAny<CampaignData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "SaveFeedbackCampaign" method for save the feedback campaign request with usage criteria triggered points of search without filter test.
        /// Expectation: SaveFeedbackCampaign method should be call once.
        /// </summary>
        [TestMethod]
        public void SaveFeedbackCampaignRequestWithUsageCriteriaTriggeredPointsOfSearchWithoutFilterTest()
        {
            //Arrange
            _mockFeedbackCampaignProvider.Setup(x => x.GetFeedbackIdByCode(It.IsAny<string>())).Returns(1);
            _mockNpsCampaignStatisticManager.Setup(x => x.AddNpsCampaignStatistic(It.IsAny<CompanyNetPromoterScoreData>())).Verifiable();
            _mockNpsCampaignManager.Setup(x => x.AddNpsCampaign(It.IsAny<CampaignData>())).Verifiable();
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            //Act
            _target.SaveFeedbackCampaign(NpsFeedbackWithSearchWithoutFilterRequest);

            //Assert
            _mockNpsCampaignStatisticManager.Verify(x => x.AddNpsCampaignStatistic(It.IsAny<CompanyNetPromoterScoreData>()), Times.AtLeastOnce);
            _mockNpsCampaignManager.Verify(x => x.AddNpsCampaign(It.IsAny<CampaignData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "SaveFeedbackCampaign" method for save the feedback campaign when NPS has triggered manually test.
        /// Expectation: SaveFeedbackCampaign method should be call once.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void SaveFeedbackCampaignWhenNpsHasTriggeredManuallyTest()
        {
            //Arrange
            _mockFeedbackCampaignProvider.Setup(x => x.GetFeedbackIdByCode(It.IsAny<string>())).Returns(1);
            _mockNpsCampaignStatisticManager.Setup(x => x.AddNpsCampaignStatistic(It.IsAny<CompanyNetPromoterScoreData>())).Verifiable();
            _mockNpsCampaignManager.Setup(x => x.AddNpsCampaign(It.IsAny<CampaignData>())).Verifiable();
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            //Act
            _target.SaveFeedbackCampaign(NpsFeedbackWithNpsHasTriggeredManuallyRequest);

            //Assert
            _mockNpsCampaignStatisticManager.Verify(x => x.AddNpsCampaignStatistic(It.IsAny<CompanyNetPromoterScoreData>()), Times.AtLeastOnce);
            _mockNpsCampaignManager.Verify(x => x.AddNpsCampaign(It.IsAny<CampaignData>()), Times.AtLeastOnce);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the NPS feedback request.
        /// </summary>
        /// <value>
        /// The NPS feedback request.
        /// </value>
        private static NpsFeedbackRequest NpsFeedbackRequest => new NpsFeedbackRequest
        {
            FeedbackCampaignCode = FeedbackCampaignCode.NPS,
            AddedDate = new DateTime(2021, 04, 06),
            CompanyId = 742,
            UserId = 1,
            Url = "https://localhost/liweb/search?q=druk&sort=RELEVANCE_DESC",
            Score = 6,
            Comment = "This is test comment",
            AllowContactToUser = false,
            Country = "nl",
            Language = "nl-NL",
            Remarks = "Good",
            Telephone = "123456789",
            EmailAddress = "test@comx.com"            
        };

        /// <summary>
        /// Gets the NPS feedback with promoters request.
        /// </summary>
        /// <value>
        /// The NPS feedback with promoters request.
        /// </value>
        private static NpsFeedbackRequest NpsFeedbackWithPromotersRequest => new NpsFeedbackRequest
        {
            FeedbackCampaignCode = FeedbackCampaignCode.NPS,
            AddedDate = new DateTime(2021, 04, 06),
            CompanyId = 742,
            UserId = 1,
            Url = "https://localhost/liweb/search?q=druk&sort=RELEVANCE_DESC",
            Score = 10,
            Comment = "This is test comment",
            AllowContactToUser = false,
            Country = "nl",
            Language = "nl-NL",
            TriggeredFrom = NpsTriggerType.Search
        };

        /// <summary>
        /// Sets the NPS feedback request with passives.
        /// </summary>
        /// <value>
        /// The NPS feedback request with passives.
        /// </value>
        private static NpsFeedbackRequest NpsFeedbackRequestWithPassives => new NpsFeedbackRequest
        {
            FeedbackCampaignCode = FeedbackCampaignCode.NPS,
            AddedDate = new DateTime(2021, 04, 06),
            CompanyId = 742,
            UserId = 1,
            Url = "https://localhost/liweb/search?q=druk&sort=RELEVANCE_DESC",
            Score = 8,
            Comment = "This is test comment",
            AllowContactToUser = false,
            Country = "nl",
            Language = "nl-NL",
            TriggeredFrom = NpsTriggerType.Search
        };

        /// <summary>
        /// Gets the NPS feedback with allow contact request.
        /// </summary>
        /// <value>
        /// The NPS feedback with allow contact request.
        /// </value>
        private static NpsFeedbackRequest NpsFeedbackWithAllowContactRequest => new NpsFeedbackRequest
        {
            FeedbackCampaignCode = FeedbackCampaignCode.NPS,
            AddedDate = new DateTime(2021, 04, 06),
            CompanyId = 742,
            UserId = 1,
            Url = "https://localhost/liweb/search?q=druk&sort=RELEVANCE_DESC",
            Score = 6,
            Comment = "This is test comment",
            AllowContactToUser = true,
            Country = "nl",
            Language = "nl-NL",
            TriggeredFrom = NpsTriggerType.Search,
            Remarks = "Good",
            Telephone = "123456789",
            EmailAddress = "test@comx.com"
        };

        /// <summary>
        /// Gets the NPS feedback with search with filter request.
        /// </summary>
        /// <value>
        /// The NPS feedback with search with filter request.
        /// </value>
        private static NpsFeedbackRequest NpsFeedbackWithSearchWithFilterRequest => new NpsFeedbackRequest
        {
            FeedbackCampaignCode = FeedbackCampaignCode.NPS,
            AddedDate = new DateTime(2022, 10, 04),
            CompanyId = 742,
            UserId = 1,
            Url = "https://localhost/liweb/search?q=druk&sort=RELEVANCE_DESC",
            Score = 10,
            Comment = "This is test comment",
            AllowContactToUser = false,
            Country = "nl",
            Language = "nl-NL",
            TriggeredFrom = NpsTriggerType.Search,
            UsageCriteriaTriggeredPoint = UsageCriteriaTriggeredPoint.SearchWithFilter,
            Remarks = "Good",
            Telephone = "123456789",
            EmailAddress = "test@comx.com"
        };

        /// <summary>
        /// Gets the NPS feedback with search without filter request.
        /// </summary>
        /// <value>
        /// The NPS feedback with search without filter request.
        /// </value>
        private static NpsFeedbackRequest NpsFeedbackWithSearchWithoutFilterRequest => new NpsFeedbackRequest
        {
            FeedbackCampaignCode = FeedbackCampaignCode.NPS,
            AddedDate = new DateTime(2022, 10, 04),
            CompanyId = 742,
            UserId = 1,
            Url = "https://localhost/liweb/search?q=druk&sort=RELEVANCE_DESC",
            Score = 10,
            Comment = "This is test comment",
            AllowContactToUser = false,
            Country = "nl",
            Language = "nl-NL",
            TriggeredFrom = NpsTriggerType.Search,
            UsageCriteriaTriggeredPoint = UsageCriteriaTriggeredPoint.SearchWithoutFilter
        };

        /// <summary>
        /// Gets the NPS feedback with NPS has triggered manually request.
        /// </summary>
        /// <value>
        /// The NPS feedback with NPS has triggered manually request.
        /// </value>
        private static NpsFeedbackRequest NpsFeedbackWithNpsHasTriggeredManuallyRequest => new NpsFeedbackRequest
        {
            FeedbackCampaignCode = FeedbackCampaignCode.NPS,
            AddedDate = new DateTime(2022, 10, 04),
            CompanyId = 742,
            UserId = 1,
            Url = "https://localhost/liweb/search?q=druk&sort=RELEVANCE_DESC",
            Score = 10,
            Comment = "This is test comment",
            AllowContactToUser = false,
            Country = "nl",
            Language = "nl-NL",
            TriggeredFrom = NpsTriggerType.Search,
            UsageCriteriaTriggeredPoint = UsageCriteriaTriggeredPoint.SearchWithFilter,
            UsageType = NpsUsageType.First
        };

        #endregion
    }
}
