using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template widget processor test class
    /// </summary>
    [TestClass]
    public class HomepageTemplateWidgetProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageTemplateWidgetProcessor _target;

        /// <summary>
        /// The homepage template awareness processor mock
        /// </summary>
        private Mock<IHomepageTemplateAwarenessProcessor> _mockHomepageTemplateAwarenessProcessor;

        /// <summary>
        /// The homepage template dossier processor mock
        /// </summary>
        private Mock<IHomepageTemplateDossierProcessor> _mockHomepageTemplateDossierProcessor;

        /// <summary>
        /// The homepage template source processor mock
        /// </summary>
        private Mock<IHomepageTemplateSourceProcessor> _mockHomepageTemplateSourceProcessor;

        /// <summary>
        /// The homepage template rss processor mock
        /// </summary>
        private Mock<IHomepageTemplateRssProcessor> _mocHomepageTemplateRssProcessor;

        /// <summary>
        /// The homepage template custom link processor mock
        /// </summary>
        private Mock<IHomepageTemplateCustomLinkProcessor> _mocHomepageTemplateCustomLinkProcessor;

        /// <summary>
        /// The moc homepage template layout processor
        /// </summary>
        private Mock<IHomepageTemplateLayoutProcessor> _mocHomepageTemplateLayoutProcessor;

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
            _mockHomepageTemplateAwarenessProcessor = new Mock<IHomepageTemplateAwarenessProcessor>();
            _mockHomepageTemplateAwarenessProcessor.SetupAllProperties();
            _mockHomepageTemplateDossierProcessor = new Mock<IHomepageTemplateDossierProcessor>();
            _mockHomepageTemplateDossierProcessor.SetupAllProperties();
            _mockHomepageTemplateSourceProcessor = new Mock<IHomepageTemplateSourceProcessor>();
            _mockHomepageTemplateSourceProcessor.SetupAllProperties();
            _mocHomepageTemplateRssProcessor = new Mock<IHomepageTemplateRssProcessor>();
            _mocHomepageTemplateRssProcessor.SetupAllProperties();
            _mocHomepageTemplateCustomLinkProcessor = new Mock<IHomepageTemplateCustomLinkProcessor>();
            _mocHomepageTemplateCustomLinkProcessor.SetupAllProperties();
            _mocHomepageTemplateLayoutProcessor = new Mock<IHomepageTemplateLayoutProcessor>();
            _mocHomepageTemplateLayoutProcessor.SetupAllProperties();
            _target = new HomepageTemplateWidgetProcessor(SubSiteCode.LegalIntelligence, _mockHomepageTemplateAwarenessProcessor.Object, _mockHomepageTemplateDossierProcessor.Object, _mockHomepageTemplateSourceProcessor.Object,_mocHomepageTemplateRssProcessor.Object,_mocHomepageTemplateCustomLinkProcessor.Object, _mocHomepageTemplateLayoutProcessor.Object)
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
        /// Scenario: User creates one template with different widget like awareness, dossier and source and clicks on apply changes button.
        /// Expectation: Template data should be apply to related tables.
        /// </summary>
        [TestMethod]
        public void ApplyHomepageTemplateWidgetChangesTest()
        {
            //Arrange 
            _mockHomepageTemplateAwarenessProcessor.Setup(x => x.ApplyChangesForAwareness(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockHomepageTemplateDossierProcessor.Setup(x => x.ApplyChangesForDossier(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockHomepageTemplateSourceProcessor.Setup(x => x.ApplyChangesForSource(It.IsAny<List<int>>(), It.IsAny<int>())).Verifiable();
            const int homepageTemplateId = 15;
            const int sharingType = 2502;

            //Act
            _target.ApplyHomepageTemplateWidgetChanges(UserIdList, homepageTemplateId, sharingType, 1);

            //Assert
            _mockHomepageTemplateAwarenessProcessor.Verify();
            _mockHomepageTemplateDossierProcessor.Verify();
            _mockHomepageTemplateSourceProcessor.Verify();
        }

        /// <summary>
        /// Scenario: User creates one template with layout and clicks on apply changes button.
        /// Expectation: Template data should be apply to related tables.
        /// </summary>
        [TestMethod]
        public void ApplyHomepageTemplateWidgetLayoutChangesTest()
        {
            //Arrange 
            _mocHomepageTemplateLayoutProcessor.Setup(x => x.ApplyChangesForLayout(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            const int homepageTemplateId = 15;
            const int sharingType = 2502;

            //Act
            _target.ApplyHomepageTemplateLayoutChanges(UserIdList, homepageTemplateId, sharingType, 1);

            //Assert
            _mocHomepageTemplateLayoutProcessor.Verify();
        }

        #endregion
    }
}
