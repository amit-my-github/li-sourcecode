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
    /// Homepage template widget limit validation test class
    /// </summary>
    [TestClass]
    public class HomepageTemplateWidgetLimitValidationTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageTemplateWidgetLimitValidation _target;

        /// <summary>
        /// The mock homepage awareness repository
        /// </summary>
        private Mock<IHomepageAwarenessRepository> _mockHomepageAwarenessRepository;

        /// <summary>
        /// The mock dossier home page repository
        /// </summary>
        private Mock<IHomepageDossierRepository> _mockHomepageDossierRepository;

        /// <summary>
        /// The mock homepage bronnen repository
        /// </summary>
        private Mock<IHomepageBronnenRepository> _mockHomepageBronnenRepository;

        /// <summary>
        /// The mock homepage template source repository
        /// </summary>
        private Mock<IHomepageTemplateSourceRepository> _mockHomepageTemplateSourceRepository;

        /// <summary>
        /// The mock custom link repository
        /// </summary>
        private Mock<IHomepageCustomLinkRepository> _mockCustomLinkRepository;

        /// <summary>
        /// The mock homepage RSS feed repository
        /// </summary>
        private Mock<IHomepageRssFeedRepository> _mockHomepageRssFeedRepository;

        /// <summary>
        /// The mock homepage library catalog repository
        /// </summary>
        private Mock<IHomepageLibraryCatalogRepository> _mockHomepageLibraryCatalogRepository;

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
            _mockHomepageDossierRepository = new Mock<IHomepageDossierRepository>();
            _mockHomepageDossierRepository.SetupAllProperties();
            _mockHomepageBronnenRepository = new Mock<IHomepageBronnenRepository>();
            _mockHomepageBronnenRepository.SetupAllProperties();
            _mockHomepageTemplateSourceRepository = new Mock<IHomepageTemplateSourceRepository>();
            _mockHomepageTemplateSourceRepository.SetupAllProperties();
            _mockCustomLinkRepository = new Mock<IHomepageCustomLinkRepository>();
            _mockCustomLinkRepository.SetupAllProperties();
            _mockHomepageRssFeedRepository = new Mock<IHomepageRssFeedRepository>();
            _mockHomepageRssFeedRepository.SetupAllProperties();
            _mockHomepageLibraryCatalogRepository = new Mock<IHomepageLibraryCatalogRepository>();
            _mockHomepageLibraryCatalogRepository.SetupAllProperties();
            _target = new HomepageTemplateWidgetLimitValidation(SubSiteCode.LegalIntelligence, _mockHomepageAwarenessRepository.Object, _mockHomepageDossierRepository.Object, _mockHomepageTemplateSourceRepository.Object, _mockCustomLinkRepository.Object, _mockHomepageBronnenRepository.Object, _mockHomepageRssFeedRepository.Object, _mockHomepageLibraryCatalogRepository.Object)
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
        /// Scenario: Check the dossier,custom link,rss,Bronnen,alert,custom filter isMaximumLimitReached test.
        /// Expectation: If anyone reached maximum limit then its true return otherwise false return.
        /// </summary>
        [TestMethod]
        public void IsMaximumLimitReachedTest()
        {
            //Arrange
            const int maximumLimit = 40;
            const int homepageTemplateId = 235;
            const int companyId = 725;
            _mockHomepageDossierRepository.Setup(x => x.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(maximumLimit);
            _mockHomepageTemplateSourceRepository.Setup(x => x.GetHomepageTemplateSourceListByTemplateId(It.IsAny<int>())).Returns(HomepageTemplateSources);
            _mockHomepageBronnenRepository.Setup(x => x.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(maximumLimit);
            _mockCustomLinkRepository.Setup(x => x.GetCountByUserId(It.IsAny<int>())).Returns(maximumLimit);
            _mockHomepageRssFeedRepository.Setup(x => x.GetRssFeedsCount(It.IsAny<int>())).Returns(maximumLimit);

            //Act
            var actual = _target.IsMaximumLimitReached(Users, homepageTemplateId, SharingTypes.Company, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Check the dossier isMaximumLimitReached test.
        /// Expectation: If dossier reached maximum limit then its true return otherwise false return.
        /// </summary>
        [TestMethod]
        public void IsMaximumLimitReachedDossierTest()
        {
            //Arrange
            const int maximumLimit = 5;
            const int maximumLimitDossier = 45;
            const int homepageTemplateId = 235;
            const int companyId = 725;
            _mockHomepageDossierRepository.Setup(x => x.GetDossierOnHomepageCount(It.IsAny<int>())).Returns(maximumLimitDossier);
            _mockHomepageTemplateSourceRepository.Setup(x => x.GetHomepageTemplateSourceListByTemplateId(It.IsAny<int>())).Returns(HomepageTemplateSources);
            _mockHomepageBronnenRepository.Setup(x => x.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(maximumLimit);
            _mockCustomLinkRepository.Setup(x => x.GetCountByUserId(It.IsAny<int>())).Returns(maximumLimit);
            _mockHomepageRssFeedRepository.Setup(x => x.GetRssFeedsCount(It.IsAny<int>())).Returns(maximumLimit);

            //Act
            var actual = _target.IsMaximumLimitReached(Users, homepageTemplateId, SharingTypes.Company, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Check the awareness isMaximumLimitReached test.
        /// Expectation: If awareness reached maximum limit then its true return otherwise false return.
        /// </summary>
        [TestMethod]
        public void IsMaximumLimitReachedAwarenessTest()
        {
            //Arrange
            const int maximumLimit = 5;
            const int maximumLimitAwareness = 45;
            const int homepageTemplateId = 235;
            const int companyId = 725;
            _mockHomepageAwarenessRepository.Setup(x => x.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(maximumLimitAwareness);
            _mockHomepageDossierRepository.Setup(x => x.GetDossierOnHomepageCount(It.IsAny<int>())).Returns(maximumLimit);
            _mockHomepageTemplateSourceRepository.Setup(x => x.GetHomepageTemplateSourceListByTemplateId(It.IsAny<int>())).Returns(HomepageTemplateSources);
            _mockHomepageBronnenRepository.Setup(x => x.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(maximumLimit);
            _mockCustomLinkRepository.Setup(x => x.GetCountByUserId(It.IsAny<int>())).Returns(maximumLimit);
            _mockHomepageRssFeedRepository.Setup(x => x.GetRssFeedsCount(It.IsAny<int>())).Returns(maximumLimit);

            //Act
            var actual = _target.IsMaximumLimitReached(Users, homepageTemplateId, SharingTypes.Company, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Check the custom filter isMaximumLimitReached test.
        /// Expectation: If custom filter reached maximum limit then its true return otherwise false return.
        /// </summary>
        [TestMethod]
        public void IsMaximumLimitReachedCustomFilterTest()
        {
            //Arrange
            const int maximumLimit = 5;
            const int maximumLimitAwareness = 45;
            const int homepageTemplateId = 235;
            const int companyId = 725;
            _mockHomepageAwarenessRepository.Setup(x => x.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(maximumLimit);
            _mockHomepageAwarenessRepository.Setup(x => x.GetCustomFiltersCountForUser(It.IsAny<int>())).Returns(maximumLimitAwareness);
            _mockHomepageDossierRepository.Setup(x => x.GetDossierOnHomepageCount(It.IsAny<int>())).Returns(maximumLimit);
            _mockHomepageTemplateSourceRepository.Setup(x => x.GetHomepageTemplateSourceListByTemplateId(It.IsAny<int>())).Returns(HomepageTemplateSources);
            _mockHomepageBronnenRepository.Setup(x => x.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(maximumLimit);
            _mockCustomLinkRepository.Setup(x => x.GetCountByUserId(It.IsAny<int>())).Returns(maximumLimit);
            _mockHomepageRssFeedRepository.Setup(x => x.GetRssFeedsCount(It.IsAny<int>())).Returns(maximumLimit);

            //Act
            var actual = _target.IsMaximumLimitReached(Users, homepageTemplateId, SharingTypes.Company, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Check the source isMaximumLimitReached test.
        /// Expectation: If source reached maximum limit then its true return otherwise false return.
        /// </summary>
        [TestMethod]
        public void IsMaximumLimitReachedSourceTest()
        {
            //Arrange
            const int maximumLimit = 5;
            const int maximumLimitSource = 45;
            const int homepageTemplateId = 235;
            const int companyId = 725;
            _mockHomepageDossierRepository.Setup(x => x.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(maximumLimit);
            _mockHomepageTemplateSourceRepository.Setup(x => x.GetHomepageTemplateSourceListByTemplateId(It.IsAny<int>())).Returns(HomepageTemplateSources);
            _mockHomepageBronnenRepository.Setup(x => x.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(maximumLimitSource);
            _mockCustomLinkRepository.Setup(x => x.GetCountByUserId(It.IsAny<int>())).Returns(maximumLimit);
            _mockHomepageRssFeedRepository.Setup(x => x.GetRssFeedsCount(It.IsAny<int>())).Returns(maximumLimit);

            //Act
            var actual = _target.IsMaximumLimitReached(Users, homepageTemplateId, SharingTypes.Company, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Check the customLink isMaximumLimitReached test.
        /// Expectation: If customLink reached maximum limit then its true return otherwise false return.
        /// </summary>
        [TestMethod]
        public void IsMaximumLimitReachedCustomLinkTest()
        {
            //Arrange
            const int maximumLimit = 5;
            const int maximumLimitCustomLink = 102;
            const int homepageTemplateId = 235;
            const int companyId = 725;
            _mockHomepageDossierRepository.Setup(x => x.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(maximumLimit);
            _mockHomepageTemplateSourceRepository.Setup(x => x.GetHomepageTemplateSourceListByTemplateId(It.IsAny<int>())).Returns(HomepageTemplateSources);
            _mockHomepageBronnenRepository.Setup(x => x.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(maximumLimit);
            _mockCustomLinkRepository.Setup(x => x.GetCountByUserId(It.IsAny<int>())).Returns(maximumLimitCustomLink);
            _mockHomepageRssFeedRepository.Setup(x => x.GetRssFeedsCount(It.IsAny<int>())).Returns(maximumLimit);

            //Act
            var actual = _target.IsMaximumLimitReached(Users, homepageTemplateId, SharingTypes.Company, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Check the rss feed isMaximumLimitReached test.
        /// Expectation: If rss feed reached maximum limit then its true return otherwise false return.
        /// </summary>
        [TestMethod]
        public void IsMaximumLimitReachedRssFeedTest()
        {
            //Arrange
            const int maximumLimit = 5;
            const int maximumLimitRssFeed = 45;
            const int homepageTemplateId = 235;
            const int companyId = 725;
            _mockHomepageDossierRepository.Setup(x => x.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(maximumLimit);
            _mockHomepageTemplateSourceRepository.Setup(x => x.GetHomepageTemplateSourceListByTemplateId(It.IsAny<int>())).Returns(HomepageTemplateSources);
            _mockHomepageBronnenRepository.Setup(x => x.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(maximumLimit);
            _mockCustomLinkRepository.Setup(x => x.GetCountByUserId(It.IsAny<int>())).Returns(maximumLimit);
            _mockHomepageRssFeedRepository.Setup(x => x.GetRssFeedsCount(It.IsAny<int>())).Returns(maximumLimitRssFeed);

            //Act
            var actual = _target.IsMaximumLimitReached(Users, homepageTemplateId, SharingTypes.Company, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Check the user list null test.
        /// Expectation: If rss feed reached maximum limit then its true return otherwise false return.
        /// </summary>
        [TestMethod]
        public void IsMaximumLimitReachedUserListNullTest()
        {
            //Arrange
            const int maximumLimit = 5;
            const int maximumLimitRssFeed = 45;
            const int homepageTemplateId = 235;
            const int companyId = 725;
            _mockHomepageDossierRepository.Setup(x => x.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(maximumLimit);
            _mockHomepageTemplateSourceRepository.Setup(x => x.GetHomepageTemplateSourceListByTemplateId(It.IsAny<int>())).Returns(HomepageTemplateSources);
            _mockHomepageBronnenRepository.Setup(x => x.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(maximumLimit);
            _mockCustomLinkRepository.Setup(x => x.GetCountByUserId(It.IsAny<int>())).Returns(maximumLimit);
            _mockHomepageRssFeedRepository.Setup(x => x.GetRssFeedsCount(It.IsAny<int>())).Returns(maximumLimitRssFeed);

            //Act
            var actual = _target.IsMaximumLimitReached(null, homepageTemplateId, SharingTypes.Company, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the user identifier list.
        /// </summary>
        /// <value>
        /// The user identifier list.
        /// </value>
        private static ICollection<int> Users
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
        /// Gets the homepage template sources.
        /// </summary>
        /// <value>
        /// The homepage template sources.
        /// </value>
        private static ICollection<HomepageTemplateSourceDTO> HomepageTemplateSources
        {
            get
            {
                var homepageTemplateSourceResponse = new List<HomepageTemplateSourceDTO>();
                var data1 = new HomepageTemplateSourceDTO
                {
                    SiteId = 1,
                    HomepageTemplateId = 556,
                    SourceName = "test"
                };
                homepageTemplateSourceResponse.Add(data1);
                var data2 = new HomepageTemplateSourceDTO
                {
                    SiteId = 2,
                    HomepageTemplateId = 536,
                    SourceName = "test2"
                };
                homepageTemplateSourceResponse.Add(data2);
                return homepageTemplateSourceResponse;
            }
        }

        #endregion
    }
}
