using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.PersonalHomepageTemplate;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template dossier processor test class
    /// </summary>
    [TestClass]
    public class HomepageTemplateDossierProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageTemplateDossierProcessor _target;

        /// <summary>
        /// The homepage template dossier repository mock
        /// </summary>
        private Mock<IHomepageTemplateDossierRepository> _mockHomepageTemplateDossierRepository;

        /// <summary>
        /// The homepage template dossier widget processor mock
        /// </summary>
        private Mock<IHomepageTemplateDossierWidgetProcessor> _mockIHomepageTemplateDossierWidgetProcessor;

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
            _mockHomepageTemplateDossierRepository = new Mock<IHomepageTemplateDossierRepository>();
            _mockHomepageTemplateDossierRepository.SetupAllProperties();
            _mockIHomepageTemplateDossierWidgetProcessor = new Mock<IHomepageTemplateDossierWidgetProcessor>();
            _mockIHomepageTemplateDossierWidgetProcessor.SetupAllProperties();
            _target = new HomepageTemplateDossierProcessor(SubSiteCode.LegalIntelligence, _mockHomepageTemplateDossierRepository.Object, _mockIHomepageTemplateDossierWidgetProcessor.Object)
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
        /// Gets the homepage template dossier dataset.
        /// </summary>
        /// <value>
        /// The homepage template dossier dataset.
        /// </value>
        private static DataSet HomepageTemplateDossierDataset
        {
            get
            {
                var homepageTemplateDossierMain = new DataSet("HomepageTemplateDossierMain") { Locale = CultureInfo.InvariantCulture };
                var homepageTemplateDossierSub = new DataTable("HomepageTemplateDossierSub") { Locale = CultureInfo.InvariantCulture };
                homepageTemplateDossierSub.Columns.Add("HomePageTemplateDossierId");
                homepageTemplateDossierSub.Columns.Add("SubDossierDocId");
                homepageTemplateDossierSub.Columns.Add("DossierId");
                homepageTemplateDossierSub.Columns.Add("Name");
                homepageTemplateDossierSub.Rows.Add(53, null, 554, "D120914_1");
                homepageTemplateDossierSub.Rows.Add(50, null, 538, "D120914_2");
                homepageTemplateDossierSub.Rows.Add(49, null, 1734, "D170914_7");
                homepageTemplateDossierSub.Rows.Add(52, null, 99, "Openbare Dossier");
                homepageTemplateDossierSub.Rows.Add(51, 45479, 1576, "Dosier Alert Search");
                homepageTemplateDossierSub.Rows.Add(54, null, 638, "All Uploaded Doc Only");
                homepageTemplateDossierMain.Tables.Add(homepageTemplateDossierSub);
                return homepageTemplateDossierMain;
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
        /// Scenario: User creates one template with dossier items and clicks on apply changes button.
        /// Expectation: Template data should be apply to related tables.
        /// </summary>
        [TestMethod]
        public void ApplyChangesForDossierTest()
        {
            //Arrange 
            _mockHomepageTemplateDossierRepository.Setup(x => x.GetHomepageTemplateDossierList(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateDossierDataset);
            _mockIHomepageTemplateDossierWidgetProcessor.Setup(x => x.ApplyChangesForDossierWidget(It.IsAny<DataSet>(), It.IsAny<List<int>>(), It.IsAny<int>())).Verifiable();
            const int homepageTemplateId = 15;
            const int sharingType = 2502;

            //Act
            _target.ApplyChangesForDossier(UserIdList, homepageTemplateId, sharingType, 1);

            //Assert
            _mockIHomepageTemplateDossierWidgetProcessor.Verify();
        }

        #endregion
    }
}
