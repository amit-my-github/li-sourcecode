using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template dossier widget processor test class
    /// </summary>
    [TestClass]
    public class HomepageTemplateDossierWidgetProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageTemplateDossierWidgetProcessor _target;

        /// <summary>
        /// The dossier home page repository mock
        /// </summary>
        private Mock<IHomepageDossierRepository> _mockHomepageDossierRepository;

        /// <summary>
        /// The shared dossier repository mock
        /// </summary>
        private Mock<ISharedDossierRepository> _mockSharedDossierRepository;

        /// <summary>
        /// The dossier repository mock
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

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
            _mockHomepageDossierRepository = new Mock<IHomepageDossierRepository>();
            _mockHomepageDossierRepository.SetupAllProperties();
            _mockSharedDossierRepository = new Mock<ISharedDossierRepository>();
            _mockSharedDossierRepository.SetupAllProperties();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierRepository.SetupAllProperties();
            _target = new HomepageTemplateDossierWidgetProcessor(SubSiteCode.LegalIntelligence, _mockHomepageDossierRepository.Object, _mockSharedDossierRepository.Object, _mockDossierRepository.Object)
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
                var response = new DataSet("HomepageTemplateDossierMain") { Locale = CultureInfo.InvariantCulture };
                var homepageTemplate = new DataTable("HomepageTemplateDossierSub") { Locale = CultureInfo.InvariantCulture };
                homepageTemplate.Columns.Add("HomePageTemplateDossierId");
                homepageTemplate.Columns.Add("SubDossierDocId");
                homepageTemplate.Columns.Add("DossierId");
                homepageTemplate.Columns.Add("Name");
                homepageTemplate.Rows.Add(53, null, 554, "D120914_1");
                homepageTemplate.Rows.Add(50, null, 538, "D120914_2");
                homepageTemplate.Rows.Add(49, null, 1734, "D170914_7");
                homepageTemplate.Rows.Add(52, null, 99, "Openbare Dossier");
                homepageTemplate.Rows.Add(51, 45479, 1576, "Dosier Alert Search");
                homepageTemplate.Rows.Add(54, null, 638, "All Uploaded Doc Only");
                response.Tables.Add(homepageTemplate);
                return response;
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
        public void ApplyChangesForDossierWidgetTest()
        {
            //Arrange 
            _mockHomepageDossierRepository.Setup(x => x.AddDossierOnHomepageFromTemplate(It.IsAny<List<int>>(), It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<int>())).Returns(UserIdList);
            _mockSharedDossierRepository.Setup(x => x.AddSharedDossierItem(It.IsAny<List<int>>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>())).Verifiable();
            _mockDossierRepository.Setup(x => x.UpdateDossierSharingType(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            const int sharingType = 2502;

            //Act
            _target.ApplyChangesForDossierWidget(HomepageTemplateDossierDataset, UserIdList, sharingType);

            //Assert
            _mockSharedDossierRepository.Verify();
            _mockDossierRepository.Verify();
        }

        /// <summary>
        /// Scenario: User creates one template with dossier items and clicks on apply changes button for null request.
        /// Expectation: Template data should not be apply to related tables.
        /// </summary>
        [TestMethod]
        public void ApplyChangesForDossierWidgetForNullRequestTest()
        {
            //Arrange 
            _mockHomepageDossierRepository.Setup(x => x.AddDossierOnHomepageFromTemplate(It.IsAny<List<int>>(), It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<int>())).Returns(UserIdList);
            const int sharingType = 2502;

            //Act
            _target.ApplyChangesForDossierWidget(null, UserIdList, sharingType);

            //Assert
            _mockHomepageDossierRepository.Verify(x => x.AddDossierOnHomepageFromTemplate(It.IsAny<List<int>>(), It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<int>()), Times.Never);
        }


        #endregion
    }
}
