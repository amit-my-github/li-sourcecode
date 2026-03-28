using LI.BusinessLayer.Nps;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Data.Repository.Nps;
using LI.Model.BusinessModel.Content;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace LI.BusinessLayer.Test.Nps
{
    /// <summary>
    /// feedback campaign provider test class
    /// </summary>
    [TestClass]
    public class FeedbackCampaignProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IFeedbackCampaignProvider _target;

        /// <summary>
        /// The mock Nps campaign repository
        /// </summary>
        private Mock<IFeedbackCampaignRepository> _mockFeedbackCampaignRepository;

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
            _mockFeedbackCampaignRepository = new Mock<IFeedbackCampaignRepository>();
            _target = new FeedbackCampaignProvider(SubSiteCode.LegalIntelligence, _mockFeedbackCampaignRepository.Object) { UiCultureCode = CultureCode.DutchNetherlands };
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
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void GetFeedbackIdByCodeNullTest()
        {
            //Act
            var actual = _target.GetFeedbackIdByCode(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual);
        }

        /// <summary>
        /// Scenario: Test method for Gets the feedback identifier by code. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void GetFeedbackIdByCodeTest()
        {
            //Arrange
            _mockFeedbackCampaignRepository.Setup(x => x.GetIdByCode(It.IsAny<string>())).Returns(1);

            //Act
            var actual = _target.GetFeedbackIdByCode(FeedbackCampaignCode.NPS);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
        }

        #endregion        
    }
}
