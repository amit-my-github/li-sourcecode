using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template source processor test class
    /// </summary>
    [TestClass]
    public class HomepageTemplateSourceProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageTemplateSourceProcessor _target;

        /// <summary>
        /// The homepage template source repository mock
        /// </summary>
        private Mock<IHomepageTemplateSourceRepository> _mockHomepageTemplateSourceRepository;

        /// <summary>
        /// The source widget repository mock
        /// </summary>
        private Mock<IHomepageBronnenRepository> _mockHomepageBronnenRepository;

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
            _mockHomepageTemplateSourceRepository = new Mock<IHomepageTemplateSourceRepository>();
            _mockHomepageTemplateSourceRepository.SetupAllProperties();
            _mockHomepageBronnenRepository = new Mock<IHomepageBronnenRepository>();
            _mockHomepageBronnenRepository.SetupAllProperties();
            _target = new HomepageTemplateSourceProcessor(SubSiteCode.LegalIntelligence, _mockHomepageTemplateSourceRepository.Object, _mockHomepageBronnenRepository.Object)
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
        /// Gets the homepage template source dto list.
        /// </summary>
        /// <value>
        /// The homepage template source dto list.
        /// </value>
        private static List<HomepageTemplateSourceDTO> HomepageTemplateSourceDtoList
        {
            get
            {
                var homepageTemplateSourceDtoResponse = new List<HomepageTemplateSourceDTO>();
                var homepageTemplateSourceDto = new HomepageTemplateSourceDTO
                {
                    SiteId = 1,
                    TitleId = 481
                };
                homepageTemplateSourceDtoResponse.Add(homepageTemplateSourceDto);
                homepageTemplateSourceDto = new HomepageTemplateSourceDTO
                {
                    SiteId = 1,
                    TitleId = 1
                };
                homepageTemplateSourceDtoResponse.Add(homepageTemplateSourceDto);
                homepageTemplateSourceDto = new HomepageTemplateSourceDTO
                {
                    SiteId = 2,
                    TitleId = 50
                };
                homepageTemplateSourceDtoResponse.Add(homepageTemplateSourceDto);
                return homepageTemplateSourceDtoResponse;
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
        /// Scenario: User creates one template with source items and clicks on apply changes button.
        /// Expectation: Template data should be apply to related tables.
        /// </summary>
        [TestMethod]
        public void ApplyChangesForSourceTest()
        {
            //Arrange
            _mockHomepageTemplateSourceRepository.Setup(x => x.GetHomepageTemplateSourceListByTemplateId(It.IsAny<int>())).Returns(HomepageTemplateSourceDtoList);
            _mockHomepageBronnenRepository.Setup(x => x.AddSourceOnHomepageFromTemplate(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            const int homepageTemplateId = 15;

            //Act
            _target.ApplyChangesForSource(UserIdList, homepageTemplateId);

            //Assert
            _mockHomepageBronnenRepository.Verify();
        }

        #endregion
    }
}
