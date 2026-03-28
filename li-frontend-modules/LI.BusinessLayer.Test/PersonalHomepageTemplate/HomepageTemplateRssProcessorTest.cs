using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Entity.DTO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template rss processor test class
    /// </summary>
    [TestClass]
    public class HomepageTemplateRssProcessorTest:TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageTemplateRssProcessor _target;

        /// <summary>
        /// The homepage template rss repository mock
        /// </summary>
        private Mock<IHomepageTemplateRssRepository> _mockHomepageTemplateRssRepository;

        /// <summary>
        /// The homepage template rss widget processor mock
        /// </summary>
        private Mock<IHomepageRssFeedRepository> _mockHomepageRssFeedRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockHomepageTemplateRssRepository = new Mock<IHomepageTemplateRssRepository>();
            _mockHomepageTemplateRssRepository.SetupAllProperties();
            _mockHomepageRssFeedRepository = new Mock<IHomepageRssFeedRepository>();
            _mockHomepageRssFeedRepository.SetupAllProperties();
            _target = new HomepageTemplateRssProcessor(SubSiteCode.LegalIntelligence, _mockHomepageTemplateRssRepository.Object, _mockHomepageRssFeedRepository.Object)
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
        /// Scenario: User creates one template with rss items and clicks on apply changes button.
        /// Expectation: Template data should be apply to related tables.
        /// </summary>
        [TestMethod]
        public void ApplyChangesForAwarenessTest()
        {
            //Arrange 
            _mockHomepageTemplateRssRepository.Setup(x => x.GetRssFeedsByTemplateId(It.IsAny<int>())).Returns(HomepageTemplateRss);
            const int homepageTemplateId = 15;

            //Act
            _target.ApplyChangesForRss(UserIdList, homepageTemplateId);

            //Assert
            _mockHomepageTemplateRssRepository.Verify();
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the homepage template rss.
        /// </summary>
        /// <value>
        /// The homepage template rss.
        /// </value>
        private static List<HomepageTemplateRssFeedDTO> HomepageTemplateRss
        {
            get
            {
                var homepageTemplateRssResponse = new List<HomepageTemplateRssFeedDTO>();
                var homepageTemplatesRss = new HomepageTemplateRssFeedDTO
                {
                    Id = 6104,
                    HomepageTemplateId = 13,
                    Name = "CS: voorstel van wet (titel)",
                    FeedUrl = ""
                };
                homepageTemplateRssResponse.Add(homepageTemplatesRss);
                var homepageTemplatsRss = new HomepageTemplateRssFeedDTO
                {
                    Id = 6104,
                    HomepageTemplateId = 13,
                    Name = "CS: voorstel van wet (titel)",
                    FeedUrl = ""
                };
                homepageTemplateRssResponse.Add(homepageTemplatsRss);
                return homepageTemplateRssResponse;
            }
        }

        /// <summary>
        /// Gets the user identifier list.
        /// </summary>
        /// <value>
        /// The user identifier list.
        /// </value>
        private static List<int> UserIdList
        {
            get
            {
                var response = new List<int>
                    {
                        11741,
                        1,
                        2,
                        11109,
                        14985
                    };
                return response;
            }
        }

        #endregion
    }
}
