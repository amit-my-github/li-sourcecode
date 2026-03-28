using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template awareness management test class
    /// </summary>
    [TestClass]
    public class HomepageTemplateAwarenessManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageTemplateAwarenessManagement _target;

        /// <summary>
        /// The alert repository mock
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The shared alert repository mock
        /// </summary>
        private Mock<ISharedAlertRepository> _mockSharedAlertRepository;

        /// <summary>
        /// The preselection profiles repository mock
        /// </summary>
        private Mock<IPreSelectionProfilesRepository> _mockPreSelectionProfilesRepository;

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
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockAlertRepository.SetupAllProperties();
            _mockSharedAlertRepository = new Mock<ISharedAlertRepository>();
            _mockSharedAlertRepository.SetupAllProperties();
            _mockPreSelectionProfilesRepository = new Mock<IPreSelectionProfilesRepository>();
            _mockPreSelectionProfilesRepository.SetupAllProperties();
            _target = new HomepageTemplateAwarenessManagement(SubSiteCode.LegalIntelligence, _mockAlertRepository.Object, _mockSharedAlertRepository.Object, _mockPreSelectionProfilesRepository.Object)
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
        /// Gets the homepage template awareness dto with awareness type custom filter.
        /// </summary>
        /// <value>
        /// The homepage template awareness dto with awareness type custom filter.
        /// </value>
        private static HomepageTemplateAwarenessDTO HomepageTemplateAwarenessDtoWithAwarenessTypeCustomFilter
        {
            get
            {
                var homepageTemplateAwarenessDto = new HomepageTemplateAwarenessDTO
                {
                    AwarenessId = 495,
                    AwarenessType = AwarenessFixFilterType.CustomFilter,
                    HomepageTemplateId = 13,
                    Id = 17,
                    AwarenessName = "New sitewisePreselection profile"
                };
                return homepageTemplateAwarenessDto;
            }
        }

        /// <summary>
        /// Gets the homepage template awareness dto with awareness type alert.
        /// </summary>
        /// <value>
        /// The homepage template awareness dto with awareness type alert.
        /// </value>
        private static HomepageTemplateAwarenessDTO HomepageTemplateAwarenessDtoWithAwarenessTypeAlert
        {
            get
            {
                var homepageTemplateAwarenessDto = new HomepageTemplateAwarenessDTO
                {
                    AwarenessId = 6104,
                    AwarenessType = AwarenessFixFilterType.Alert,
                    HomepageTemplateId = 13,
                    Id = 5,
                    AwarenessName = "CS: voorstel van wet (titel)"
                };
                return homepageTemplateAwarenessDto;
            }
        }

        /// <summary>
        /// Gets the user identifier list.
        /// </summary>
        /// <value>
        /// The user identifier list.
        /// </value>
        private static ICollection<int> UserIdList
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
        /// Scenario: User creates one template with awareness type customfilter and clicks on apply changes button.
        /// Expectation: Template data should be apply to related tables.
        /// </summary>
        [TestMethod]
        public void ApplyChangesForAwarenessTypeCustomFilterTest()
        {
            //Arrange 
            _mockSharedAlertRepository.Setup(x => x.AddCustomFilterOnSharePreSelectionProfiles(It.IsAny<ICollection<int>>(), It.IsAny<int>())).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.UpdateCustomFilterSharingType(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            const int sharingType = 2502;

            //Act
            _target.ApplyChangesForAwareness(HomepageTemplateAwarenessDtoWithAwarenessTypeCustomFilter, UserIdList, sharingType);

            //Assert
            _mockSharedAlertRepository.Verify();
            _mockAlertRepository.Verify();
        }


        /// <summary>
        /// Scenario: User creates one template with awareness type alert and clicks on apply changes button.
        /// Expectation: Template data should be apply to related tables.
        /// </summary>
        [TestMethod]
        public void ApplyChangesForAwarenessTypeAlertTest()
        {
            //Arrange 
            _mockSharedAlertRepository.Setup(x => x.AddAwarenessOnSharedAlert(It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Verifiable();
            _mockAlertRepository.Setup(x => x.UpdateAwarenessSharingType(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            const int sharingType = 2502;

            //Act
            _target.ApplyChangesForAwareness(HomepageTemplateAwarenessDtoWithAwarenessTypeAlert, UserIdList, sharingType);

            //Assert
            _mockSharedAlertRepository.Verify();
            _mockAlertRepository.Verify();
        }

        #endregion
    }
}
