using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Repository.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.PersonalHomepageTemplate
{
    /// <summary>
    /// HomepageTemplateLayoutProcessorTest class
    /// </summary>
    [TestClass]
    public class HomepageTemplateLayoutProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageTemplateLayoutProcessor _target;

        /// <summary>
        /// The mock homepage template widget position repository
        /// </summary>
        private Mock<IHomepageTemplateWidgetPositionRepository>_mockHomepageTemplateWidgetPositionRepository;

        /// <summary>
        /// The mock homepage widget position repository
        /// </summary>
        private Mock<IHomepageWidgetPositionRepository> _mockHomepageWidgetPositionRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock homepage template repository
        /// </summary>
        private Mock<IHomepageTemplateRepository> _mockHomepageTemplateRepository;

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
            _mockHomepageTemplateWidgetPositionRepository = new Mock<IHomepageTemplateWidgetPositionRepository>();
            _mockHomepageTemplateWidgetPositionRepository.SetupAllProperties();
            _mockHomepageWidgetPositionRepository = new Mock<IHomepageWidgetPositionRepository>();
            _mockHomepageWidgetPositionRepository.SetupAllProperties();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockUserPreferencesRepository.SetupAllProperties();
            _mockHomepageTemplateRepository = new Mock<IHomepageTemplateRepository>();
            _mockHomepageTemplateRepository.SetupAllProperties();
            _target = new HomepageTemplateLayoutProcessor(SubSiteCode.LegalIntelligence, _mockHomepageTemplateWidgetPositionRepository.Object, _mockHomepageWidgetPositionRepository.Object, _mockUserPreferencesRepository.Object, _mockHomepageTemplateRepository.Object)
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
        /// Applies the changes for layout test.
        /// </summary>
        [TestMethod]
        public void ApplyChangesForLayoutTest()
        {
            //Arrange 
            _mockHomepageTemplateRepository.Setup(x => x.IsThreeColumnLayoutOnPhpByTemplateId(It.IsAny<int>())).Returns(true);
            _mockHomepageTemplateWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByTemplateId(It.IsAny<int>())).Returns(HomepageTemplateWidgetPositionDTOList);
            const int homepageTemplateId = 15;
            const int sharingType = 2502;

            //Act
            _target.ApplyChangesForLayout(UserIdList, homepageTemplateId, sharingType, 1);

            //Assert
            _mockHomepageTemplateWidgetPositionRepository.Verify();
        }

        #endregion

        #region Test Data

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

        /// <summary>
        /// Gets the homepage template widget position dto list.
        /// </summary>
        /// <value>
        /// The homepage template widget position dto list.
        /// </value>
        private static ICollection<HomepageTemplateWidgetPositionDTO> HomepageTemplateWidgetPositionDTOList
        {
            get
            {
                return new List<HomepageTemplateWidgetPositionDTO>()
                {
                    new HomepageTemplateWidgetPositionDTO() {  TemplateId = 113724, RowNumber = 1, ColumnNumber = 1, Widget =  HomepageWidget.Dossiers},
                    new HomepageTemplateWidgetPositionDTO() {  TemplateId = 113724, RowNumber = 1, ColumnNumber = 2, Widget =  HomepageWidget.Sources},
                    new HomepageTemplateWidgetPositionDTO() {  TemplateId = 113724, RowNumber = 1, ColumnNumber = 3, Widget =  HomepageWidget.News},
                    new HomepageTemplateWidgetPositionDTO() {  TemplateId = 113724, RowNumber = 2, ColumnNumber = 1, Widget =  HomepageWidget.LatestSearches}
                };
            }
        }

        #endregion
    }
}
