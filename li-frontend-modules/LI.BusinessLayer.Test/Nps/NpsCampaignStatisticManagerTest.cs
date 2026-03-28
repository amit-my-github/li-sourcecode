using LI.BusinessLayer.Nps;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Data.Entity;
using LI.Data.Repository.Nps;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Nps;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Nps
{
    /// <summary>
    /// Nps campaign statistic manager test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    [TestClass]
    public class NpsCampaignStatisticManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INpsCampaignStatisticManager _target;

        /// <summary>
        /// The mock Nps campaign statistic repository
        /// </summary>
        private Mock<INpsFeedbackCampaignStatisticRepository> _mockNpsCampaignStatisticRepository;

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
            _mockNpsCampaignStatisticRepository = new Mock<INpsFeedbackCampaignStatisticRepository>();
            _target = new NpsCampaignStatisticManager(SubSiteCode.LegalIntelligence, _mockNpsCampaignStatisticRepository.Object) { UiCultureCode = CultureCode.DutchNetherlands };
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
        /// Scenario: Test "DeleteFromCampaignDate" method to delete Nps campaign statistic records from campaign date.
        /// Expectation: The delete Nps campaign statistic records.
        /// </summary>
        [TestMethod]
        public void DeleteFromCampaignDateTest()
        {
            //Arrange
            var campaignDate = new DateTime(2019, 2, 25);
            _mockNpsCampaignStatisticRepository.Setup(x => x.DeleteFromCampaignDate(It.IsAny<DateTime>(), It.IsAny<int?>(), It.IsAny<string>())).Verifiable();

            //Act
            _target.DeleteFromCampaignDate(campaignDate, 1);

            //Assert
            _mockNpsCampaignStatisticRepository.Verify(x => x.DeleteFromCampaignDate(It.IsAny<DateTime>(), It.IsAny<int?>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "AddNpsCampaignStatistic" method to add Nps campaign statistic record to database.
        /// Expectation: The add Nps campaign statistic record.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void AddNpsCampaignStatisticTest()
        {
            //Arrange
            var npsCampaignStatistic = new CompanyNetPromoterScoreData { FeedbackCampaignId = 1, CompanyId = 742, Detractors = 0, Impressions = 13, Passives = 0, Promoters = 1, Responses = 1, Score = 100, CampaignDate = new DateTime(2021, 04, 06), TriggeredFrom = NpsTriggerType.Search };
            _mockNpsCampaignStatisticRepository.Setup(x => x.AddNpsCampaignStatistic(It.IsAny<NpsFeedbackCampaignStatistic>())).Verifiable();

            //Act
            _target.AddNpsCampaignStatistic(npsCampaignStatistic);

            //Assert
            _mockNpsCampaignStatisticRepository.Verify(x => x.AddNpsCampaignStatistic(It.IsAny<NpsFeedbackCampaignStatistic>()), Times.Once);
        }

        #endregion
    }
}
