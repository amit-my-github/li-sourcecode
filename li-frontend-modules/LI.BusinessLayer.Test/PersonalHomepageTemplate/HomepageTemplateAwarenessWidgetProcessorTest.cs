using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.PersonalHomepage;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template awareness widget processor test class
    /// </summary>
    [TestClass]
    public class HomepageTemplateAwarenessWidgetProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageTemplateAwarenessWidgetProcessor _target;

        /// <summary>
        /// The mock homepage awareness repository
        /// </summary>
        private Mock<IHomepageAwarenessRepository> _mockHomepageAwarenessRepository;

        /// <summary>
        /// The Homepage template awareness management mock
        /// </summary>
        private Mock<IHomepageTemplateAwarenessManagement> _mockHomepageTemplateAwarenessManagement;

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
            _mockHomepageAwarenessRepository = new Mock<IHomepageAwarenessRepository>();
            _mockHomepageAwarenessRepository.SetupAllProperties();
            _mockHomepageTemplateAwarenessManagement = new Mock<IHomepageTemplateAwarenessManagement>();
            _mockHomepageTemplateAwarenessManagement.SetupAllProperties();
            _target = new HomepageTemplateAwarenessWidgetProcessor(SubSiteCode.LegalIntelligence, _mockHomepageAwarenessRepository.Object, _mockHomepageTemplateAwarenessManagement.Object)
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

        #region Test Data

        /// <summary>
        /// Gets the homepage template awareness dto list.
        /// </summary>
        /// <value>
        /// The homepage template awareness dto list.
        /// </value>
        private static List<HomepageTemplateAwarenessDTO> HomepageTemplateAwarenessDtoList
        {
            get
            {
                var homepageTemplateAwarenessDtoResponse = new List<HomepageTemplateAwarenessDTO>();
                var homepageTemplateAwarenessDto = new HomepageTemplateAwarenessDTO
                {
                    AwarenessId = 6104,
                    AwarenessType = AwarenessFixFilterType.Alert,
                    HomepageTemplateId = 13,
                    Id = 5,
                    AwarenessName = "CS: voorstel van wet (titel)"
                };
                homepageTemplateAwarenessDtoResponse.Add(homepageTemplateAwarenessDto);
                homepageTemplateAwarenessDto = new HomepageTemplateAwarenessDTO
                {
                    AwarenessId = 6595,
                    AwarenessType = AwarenessFixFilterType.Alert,
                    HomepageTemplateId = 13,
                    Id = 6,
                    AwarenessName = "Dossier: Altmark"
                };
                homepageTemplateAwarenessDtoResponse.Add(homepageTemplateAwarenessDto);
                homepageTemplateAwarenessDto = new HomepageTemplateAwarenessDTO
                {
                    AwarenessId = 6601,
                    AwarenessType = AwarenessFixFilterType.Alert,
                    HomepageTemplateId = 13,
                    Id = 7,
                    AwarenessName = "Alert with Recht"
                };
                homepageTemplateAwarenessDtoResponse.Add(homepageTemplateAwarenessDto);
                homepageTemplateAwarenessDto = new HomepageTemplateAwarenessDTO
                {
                    AwarenessId = 495,
                    AwarenessType = AwarenessFixFilterType.CustomFilter,
                    HomepageTemplateId = 13,
                    Id = 17,
                    AwarenessName = "New sitewisePreselection profile"
                };
                homepageTemplateAwarenessDtoResponse.Add(homepageTemplateAwarenessDto);
                return homepageTemplateAwarenessDtoResponse;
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

        #region Methods

        /// <summary>
        /// Scenario: User creates one template with awareness items and clicks on apply changes button but passes null as awareness items
        /// Expectation: ApplyChangesForAwareness should not be called
        /// </summary>
        [TestMethod]
        public void ApplyChangesForAwarenessWidgetNullTest()
        {
            //Act
            _target.ApplyChangesForAwarenessWidget(null, null, 0);

            //Assert
            _mockHomepageTemplateAwarenessManagement.Verify(x => x.ApplyChangesForAwareness(It.IsAny<HomepageTemplateAwarenessDTO>(), It.IsAny<ICollection<int>>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: User creates one template with awareness items and clicks on apply changes button.
        /// Expectation: Template data should be apply to related tables.
        /// </summary>
        [TestMethod]
        public void ApplyChangesForAwarenessWidgetTest()
        {
            //Arrange 
            _mockHomepageAwarenessRepository.Setup(x => x.AddAwarenessOnHomepageFromTemplate(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(UserIdList);
            _mockHomepageTemplateAwarenessManagement.Setup(x => x.ApplyChangesForAwareness(It.IsAny<HomepageTemplateAwarenessDTO>(), It.IsAny<ICollection<int>>(), It.IsAny<int>())).Verifiable();
            const int sharingType = 2502;

            //Act
            _target.ApplyChangesForAwarenessWidget(HomepageTemplateAwarenessDtoList, UserIdList, sharingType);

            //Assert
            _mockHomepageTemplateAwarenessManagement.Verify();
        }

        #endregion
    }
}
