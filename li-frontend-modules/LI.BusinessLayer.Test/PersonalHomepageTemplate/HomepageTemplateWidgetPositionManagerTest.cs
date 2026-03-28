using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template widget position manager class
    /// </summary>
    [TestClass]
    public class HomepageTemplateWidgetPositionManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageTemplateWidgetPositionManager _target;

        /// <summary>
        /// The mock homepage template widget position repository
        /// </summary>
        private Mock<IHomepageTemplateWidgetPositionRepository> _mockHomepageTemplateWidgetPositionRepository;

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
            _mockHomepageTemplateRepository = new Mock<IHomepageTemplateRepository>();
            _mockHomepageTemplateRepository.SetupAllProperties();
            _target = new HomepageTemplateWidgetPositionManager(SubSiteCode.LegalIntelligence, _mockHomepageTemplateWidgetPositionRepository.Object, _mockHomepageTemplateRepository.Object)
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
        /// Scenario: When template load the configure light box than column layout template selected 
        /// Expectation: Result should be not be null and returns 2
        ///</summary>
        [TestMethod]
        public void GetHomepageLayoutByTemplateIdTwoColumnTest()
        {
            //Arrange
            const int templateId = 1;
            _mockHomepageTemplateRepository.Setup(x => x.IsThreeColumnLayoutOnPhpByTemplateId(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.GetHomepageLayoutColumnsByTemplateId(templateId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual);
        }

        /// <summary>
        /// Scenario: When template load the configure light box than column layout template selected 
        /// Expectation: Result should be not be null and returns 2
        ///</summary>
        [TestMethod]
        public void GetHomepageLayoutColumnsByTemplateIdTwoInvalidColumnTest()
        {
            //Arrange
            const int templateId = -1;
            _mockHomepageTemplateRepository.Setup(x => x.IsThreeColumnLayoutOnPhpByTemplateId(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.GetHomepageLayoutColumnsByTemplateId(templateId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual);
        }

        /// <summary>
        /// Scenario: When user load the personal homepage and widgets should be align according to user preference but passes zero as userId
        /// Expectation: Result should be null
        ///</summary>
        [TestMethod]
        public void GetHomepageWidgetsPositionByTemplateIdNullTest()
        {
            //Act
            var actual = _target.GetHomepageWidgetsPositionByTemplateId(0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: When user load the personal homepage template and widgets should be align according home page template
        /// Expectation: Result should be not be null and returns the default layout according to two columns layout
        ///</summary>
        [TestMethod]
        public void GetHomepageLayoutColumnsByTemplateIdTwoColumnDefaultLayoutTest()
        {
            //Arrange
            const int templateId = 1;
            _mockHomepageTemplateWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByTemplateId(It.IsAny<int>())).Returns((ICollection<HomepageTemplateWidgetPositionDTO>)null);
            _mockHomepageTemplateRepository.Setup(x => x.GetTemplatePreference(It.IsAny<int>())).Returns(GethomepageTemplate());

            //Act
            var actual = _target.GetHomepageWidgetsPositionByTemplateId(templateId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(11, actual.Count);
        }

        /// <summary>
        /// Scenario: When user load the personal homepage and widgets should be align according to user preference
        /// Expectation: Result should be not be null and returns the default layout as user saved by using configure lightbox
        ///</summary>
        [TestMethod]
        public void GetHomepageLayoutColumnsByTemplateIdTest()
        {
            //Arrange
            const int templateId = 1;
            var widgetsPositions = HomepageTemplateWidgetPositionDTOList;
            _mockHomepageTemplateWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByTemplateId(It.IsAny<int>())).Returns(widgetsPositions);
            _mockHomepageTemplateRepository.Setup(x => x.GetTemplatePreference(It.IsAny<int>())).Returns(GethomepageTemplate());

            //Act
            var actual = _target.GetHomepageWidgetsPositionByTemplateId(templateId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(11, actual.Count);
        }

        /// <summary>
        /// Scenario: When user want to save the positions of widget according to the user preference but passes null as argument
        /// Expectation: DeleteAllWidgetPositionByUserId and SaveWidgetsPosition should not be called
        ///</summary>
        [TestMethod]
        public void SaveWidgetsPositionNullTest()
        {
            //Act
            _target.SaveWidgetsPosition(null);

            //Assert
            _mockHomepageTemplateWidgetPositionRepository.Verify(x => x.DeleteAllWidgetPositionByTemplateId(It.IsAny<int>()), Times.Never);
            _mockHomepageTemplateWidgetPositionRepository.Verify(x => x.SaveWidgetsPosition(It.IsAny<int>(), It.IsAny<ICollection<TemplateWidgetPosition>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user want to save the positions of widget according to the user preference
        /// Expectation: DeleteAllWidgetPositionByUserId and SaveWidgetsPosition should be called once
        ///</summary>
        [TestMethod]
        public void SaveWidgetsPositionTest()
        {
            //Arrange
            var homepageWidgetsPosition = new List<HomepageTemplateWidgetPosition>
            {
                new HomepageTemplateWidgetPosition{WidgetName = HomepageWidget.LatestSearches, RowNumber = 1, ColumnNumber = 1},
                new HomepageTemplateWidgetPosition {WidgetName = HomepageWidget.Sources, RowNumber = 1, ColumnNumber = 2},
                new HomepageTemplateWidgetPosition {WidgetName = HomepageWidget.News, RowNumber = 1, ColumnNumber = 3},
                new HomepageTemplateWidgetPosition {WidgetName = HomepageWidget.Alerts, RowNumber = 2, ColumnNumber = 1},
                new HomepageTemplateWidgetPosition {WidgetName = HomepageWidget.Dossiers, RowNumber = 2, ColumnNumber = 2}
            };
            var configureWidgetsPositionRequest = new ConfigureTemplateWidgetsPositionRequest
            {
                TemplateId = 114754
            };
            configureWidgetsPositionRequest.HomepageTemplateWidgetsPosition.AddRange(homepageWidgetsPosition);

            //Act
            _target.SaveWidgetsPosition(configureWidgetsPositionRequest);

            //Assert
            _mockHomepageTemplateWidgetPositionRepository.Verify(x => x.DeleteAllWidgetPositionByTemplateId(It.IsAny<int>()), Times.Once);
            _mockHomepageTemplateWidgetPositionRepository.Verify(x => x.SaveWidgetsPosition(It.IsAny<int>(), It.IsAny<ICollection<TemplateWidgetPosition>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When template load the personal homepage and widgets should be align according to template preference
        /// Expectation: Result should be not be null and returns the default layout as template saved by using configure light-box
        ///</summary>
        [TestMethod]
        public void GetHomepageLayoutColumnsByTemplateTest()
        {
            //Arrange
            const int templateId = 1;
            var widgetsPositions = HomepageTemplateWidgetPositionDTOList;
            _mockHomepageTemplateWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByTemplateId(It.IsAny<int>())).Returns(widgetsPositions);
            _mockHomepageTemplateRepository.Setup(x => x.GetTemplatePreference(It.IsAny<int>())).Returns(GethomepageTemplate());

            //Act
            var actual = _target.GetHomepageWidgetsPositionByTemplateId(templateId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(11, actual.Count);
            Assert.AreEqual(HomepageWidget.Dossiers, actual.ElementAt(0).WidgetName);
            Assert.AreEqual(1, actual.ElementAt(0).RowNumber);
            Assert.AreEqual(1, actual.ElementAt(0).ColumnNumber);
        }

        /// <summary>
        /// Scenario: When template load the personal homepage and widgets should be align according to template preference when catalog widget should not be visible
        /// Expectation: Result should be not be null and returns the default layout as template saved by using configure light-box
        ///</summary>
        [TestMethod]
        public void GetHomepageLayoutColumnsByTemplateForNoCatalogWidgetTest()
        {
            //Arrange
            const int templateId = 1;
            var widgetsPositions = HomepageTemplateWidgetPositionDTOList;
            _mockHomepageTemplateWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByTemplateId(It.IsAny<int>())).Returns(widgetsPositions);
            _mockHomepageTemplateRepository.Setup(x => x.GetTemplatePreference(It.IsAny<int>())).Returns(GethomepageTemplate());

            //Act
            var actual = _target.GetHomepageWidgetsPositionByTemplateId(templateId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(11, actual.Count);
            Assert.AreNotEqual(HomepageWidget.LibraryCatalog, actual.ElementAt(0).WidgetName);
            Assert.AreEqual(1, actual.ElementAt(0).RowNumber);
            Assert.AreEqual(1, actual.ElementAt(0).ColumnNumber);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the homepage template.
        /// </summary>
        /// <returns>
        /// The homepage template.
        /// </returns>
        private static HomepageTemplate GethomepageTemplate()
        {
            return new HomepageTemplate
            {
                Id = 113724,
                TemplateName = "test",
                IsShowThreeColumnsOnPhp = false
            };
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
