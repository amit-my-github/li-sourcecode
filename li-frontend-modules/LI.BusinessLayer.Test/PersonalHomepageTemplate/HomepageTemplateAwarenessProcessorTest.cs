using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.PersonalHomepageTemplate;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template awareness processor test class
    /// </summary>
    [TestClass]
    public class HomepageTemplateAwarenessProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageTemplateAwarenessProcessor _target;

        /// <summary>
        /// The homepage template awareness repository mock
        /// </summary>
        private Mock<IHomepageTemplateAwarenessRepository> _mockHomepageTemplateAwarenessRepository;

        /// <summary>
        /// The homepage template awareness widget processor mock
        /// </summary>
        private Mock<IHomepageTemplateAwarenessWidgetProcessor> _mockHomepageTemplateAwarenessWidgetProcessor;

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
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockHomepageTemplateAwarenessRepository = new Mock<IHomepageTemplateAwarenessRepository>();
            _mockHomepageTemplateAwarenessRepository.SetupAllProperties();
            _mockHomepageTemplateAwarenessWidgetProcessor = new Mock<IHomepageTemplateAwarenessWidgetProcessor>();
            _mockHomepageTemplateAwarenessWidgetProcessor.SetupAllProperties();
            _target = new HomepageTemplateAwarenessProcessor(SubSiteCode.LegalIntelligence, _mockHomepageTemplateAwarenessRepository.Object, _mockHomepageTemplateAwarenessWidgetProcessor.Object)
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
        /// Scenario: User creates one template with awareness items and clicks on apply changes button.
        /// Expectation: Template data should be apply to related tables.
        /// </summary>
        [TestMethod]
        public void ApplyChangesForAwarenessTest()
        {
            //Arrange 
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.GetHomepageTemplateAwarenessList(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateAwarenesses);
            _mockHomepageTemplateAwarenessWidgetProcessor.Setup(x => x.ApplyChangesForAwarenessWidget(It.IsAny<List<HomepageTemplateAwarenessDTO>>(), It.IsAny<List<int>>(), It.IsAny<int>())).Verifiable();
            const int homepageTemplateId = 15;
            const int sharingType = 2502;

            //Act
            _target.ApplyChangesForAwareness(UserIdList, homepageTemplateId, sharingType, 1);

            //Assert
            _mockHomepageTemplateAwarenessWidgetProcessor.Verify();
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the homepage template awarenesses.
        /// </summary>
        /// <value>
        /// The homepage template awarenesses.
        /// </value>
        private static List<HomepageTemplateAwarenessDTO> HomepageTemplateAwarenesses
        {
            get
            {
                var homepageTemplateAwarenessResponse = new List<HomepageTemplateAwarenessDTO>();
                var homepageTemplateAwareness = new HomepageTemplateAwarenessDTO
                {
                    AwarenessId = 6104,
                    AwarenessType = AwarenessFixFilterType.Alert,
                    HomepageTemplateId = 13,
                    Id = 5,
                    AwarenessName = "CS: voorstel van wet (titel)"
                };
                homepageTemplateAwarenessResponse.Add(homepageTemplateAwareness);
                homepageTemplateAwareness = new HomepageTemplateAwarenessDTO
                {
                    AwarenessId = 6595,
                    AwarenessType = AwarenessFixFilterType.Alert,
                    HomepageTemplateId = 13,
                    Id = 6,
                    AwarenessName = "Dossier: Altmark"
                };
                homepageTemplateAwarenessResponse.Add(homepageTemplateAwareness);
                homepageTemplateAwareness = new HomepageTemplateAwarenessDTO
                {
                    AwarenessId = 6601,
                    AwarenessType = AwarenessFixFilterType.Alert,
                    HomepageTemplateId = 13,
                    Id = 7,
                    AwarenessName = "Alert with Recht"
                };
                homepageTemplateAwarenessResponse.Add(homepageTemplateAwareness);
                homepageTemplateAwareness = new HomepageTemplateAwarenessDTO
                {
                    AwarenessId = 495,
                    AwarenessType = AwarenessFixFilterType.CustomFilter,
                    HomepageTemplateId = 13,
                    Id = 17,
                    AwarenessName = "New sitewisePreselection profile"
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
