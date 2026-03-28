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
    /// Homepage template Custom Link processor test class
    /// </summary>
    [TestClass]
    public  class HomepageTemplateCustomLinkProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageTemplateCustomLinkProcessor _target;

        /// <summary>
        /// Homepage template custom link repository
        /// </summary>
        private  Mock<IHomepageTemplateCustomLinkRepository> _mockHomepageTemplateCustomLinkRepository;

        /// <summary>
        /// Source widget repository
        /// </summary>
        private  Mock<IHomepageCustomLinkRepository> _mockHomepageCustomLinkRepository;

        #endregion
        
        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockHomepageTemplateCustomLinkRepository = new Mock<IHomepageTemplateCustomLinkRepository>();
            _mockHomepageTemplateCustomLinkRepository.SetupAllProperties();
            _mockHomepageCustomLinkRepository = new Mock<IHomepageCustomLinkRepository>();
            _mockHomepageCustomLinkRepository.SetupAllProperties();
            _target = new HomepageTemplateCustomLinkProcessor(SubSiteCode.LegalIntelligence, _mockHomepageTemplateCustomLinkRepository.Object, _mockHomepageCustomLinkRepository.Object)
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
        /// Scenario: User creates one template with custom link items and clicks on apply changes button.
        /// Expectation: Template data should be apply to related tables.
        /// </summary>
        [TestMethod]
        public void ApplyChangesForCustomLinkTest()
        {
            //Arrange 
            _mockHomepageTemplateCustomLinkRepository.Setup(x => x.GetCustomLinks(It.IsAny<int>())).Returns(HomepageTemplateCustomLink);
            const int homepageTemplateId = 15;

            //Act
            _target.ApplyChangesForCustomLink(UserIdList, homepageTemplateId);

            //Assert
            _mockHomepageCustomLinkRepository.Verify();
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the homepage template custom link.
        /// </summary>
        /// <value>
        /// The homepage template custom link.
        /// </value>
        private static List<HomepageTemplateCustomLinkDTO> HomepageTemplateCustomLink
        {
            get
            {
                var homepageTemplateAwarenessResponse = new List<HomepageTemplateCustomLinkDTO>();
                var homepageTemplateAwareness = new HomepageTemplateCustomLinkDTO
                {
                    Url = "https://forum.test.com",
                    HomepageTemplateId = 13,
                    Id = 5,
                    Name = "Test1"
                };
                homepageTemplateAwarenessResponse.Add(homepageTemplateAwareness);
                homepageTemplateAwareness = new HomepageTemplateCustomLinkDTO
                {
                    Url = "https://forum.tes2t.com",
                    HomepageTemplateId = 14,
                    Id = 10,
                    Name = "Test2"
                };
                homepageTemplateAwarenessResponse.Add(homepageTemplateAwareness);
                return homepageTemplateAwarenessResponse;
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
