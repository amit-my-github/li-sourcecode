using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using LI.Model.BusinessModel.Search.SourceSearch;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template source manager test class
    /// </summary>
    [TestClass]
    public class HomepageTemplateSourceManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageTemplateSourceManager _target;

        /// <summary>
        /// The mock homepage template source repository interface
        /// </summary>
        private Mock<IHomepageTemplateSourceRepository> _mockHomepageTemplateSourceRepository;

        /// <summary>
        /// The mock source information provider
        /// </summary>
        private Mock<ISourceInformationProvider> _mockSourceInformationProvider;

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
            _mockSourceInformationProvider = new Mock<ISourceInformationProvider>();
            _mockSourceInformationProvider.SetupAllProperties();
            _mockSourceInformationProvider.Setup(x => x.Sources).Returns(new List<string>());
            _mockSourceInformationProvider.Setup(x => x.PublicationTitleIds).Returns(new List<int>());
            _target = new HomepageTemplateSourceManager(SubSiteCode.LegalIntelligence, _mockHomepageTemplateSourceRepository.Object, _mockSourceInformationProvider.Object)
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
        /// Gets the homepage template source list.
        /// </summary>
        /// <value>
        /// The homepage template source list.
        /// </value>
        private static List<HomepageTemplateSourceDTO> HomepageTemplateSourceList
        {
            get
            {
                var homepageTemplateSourceResponse = new List<HomepageTemplateSourceDTO>();
                var homepageTemplateSource = new HomepageTemplateSourceDTO
                {
                    TitleId = 150,
                    SourceName = "NJ Feitenrechtspraak",
                    SiteId = 1,
                    SiteCode = "LI"
                };
                homepageTemplateSourceResponse.Add(homepageTemplateSource);
                homepageTemplateSource = new HomepageTemplateSourceDTO
                {
                    TitleId = 170,
                    SourceName = "Tijds. v. Ambtenarenrecht",
                    SiteId = 1,
                    SiteCode = "LI"
                };
                homepageTemplateSourceResponse.Add(homepageTemplateSource);
                return homepageTemplateSourceResponse;
            }
        }

        /// <summary>
        /// Gets the source items.
        /// </summary>
        /// <value>
        /// The source items.
        /// </value>
        private static List<SourceItem> SourceItems
        {
            get
            {
                var sourceItems = new List<SourceItem>();
                var sourceItem = new SourceItem
                {
                    Id = 150,
                    Title = "NJ Feitenrechtspraak",
                };
                sourceItems.Add(sourceItem);
                sourceItem = new SourceItem
                {
                    Id = 170,
                    Title = "Tijds. v. Ambtenarenrecht",
                };
                sourceItems.Add(sourceItem);
                return sourceItems;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: User wants to add source on personal home page template.
        /// Expectation: Selected data should add in Homepage template source table and response status should be Success.
        /// </summary>
        [TestMethod]
        public void AddHomepageTemplateSourceWithSuccessStatusTest()
        {
            //Arrange
            var requestData = new AddHomepageTemplateSourceRequest { HomepageTemplateId = 15, TitleId = 487, SiteId = 1 };
            _mockHomepageTemplateSourceRepository.Setup(x => x.GetSourceCountAddedOnHomepageTemplate(It.IsAny<int>())).Returns(5);
            _mockHomepageTemplateSourceRepository.Setup(x => x.IsSourceAlreadyExist(It.IsAny<HomepageTemplateSource>())).Returns(false);
            _mockHomepageTemplateSourceRepository.Setup(x => x.AddHomepageTemplateSource(null));
            const string expectedStatus = ResponseStatus.Success;

            //Act
            var actual = _target.AddHomepageTemplateSource(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: User wants to add source on personal home page template.
        /// Expectation: Response status should be MaxLimitReached.
        /// </summary>
        [TestMethod]
        public void AddHomepageTemplateSourceWithMaxLimitReachedStatusTest()
        {
            //Arrange 
            var requestData = new AddHomepageTemplateSourceRequest { HomepageTemplateId = 15, TitleId = 487, SiteId = 1 };
            _mockHomepageTemplateSourceRepository.Setup(x => x.GetSourceCountAddedOnHomepageTemplate(It.IsAny<int>())).Returns(25);
            const string expectedStatus = ResponseStatus.MaxLimitReached;

            //Act
            var actual = _target.AddHomepageTemplateSource(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: User wants to add source on personal home page template.
        /// Expectation: Response status should be SourceAlreadyExist.
        /// </summary>
        [TestMethod]
        public void AddHomepageTemplateSourceWithSourceAlreadyExistStatusTest()
        {
            //Arrange 
            var requestData = new AddHomepageTemplateSourceRequest { HomepageTemplateId = 15, TitleId = 487, SiteId = 1 };
            _mockHomepageTemplateSourceRepository.Setup(x => x.GetSourceCountAddedOnHomepageTemplate(It.IsAny<int>())).Returns(10);
            _mockHomepageTemplateSourceRepository.Setup(x => x.IsSourceAlreadyExist(It.IsAny<HomepageTemplateSource>())).Returns(true);
            const string expectedStatus = ResponseStatus.SourceAlreadyExist;

            //Act
            var actual = _target.AddHomepageTemplateSource(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void AddHomepageTemplateSourceForNullRequestTest()
        {
            //Act
            var actual = _target.AddHomepageTemplateSource(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: User clicks on delete icon on source in personal home page template.
        /// Expectation: Selected data should be remove from Homepage template source table and template page should not display selected item.
        /// </summary>
        [TestMethod]
        public void DeleteHomepageTemplateSourceTest()
        {
            //Arrange 
            var requestData = new DeleteHomepageTemplateSourceRequest { HomepageTemplateId = 15, TitleId = 487, SiteId = 1 };
            _mockHomepageTemplateSourceRepository.Setup(x => x.DeleteHomepageTemplateSource(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();

            //Act
            _target.DeleteHomepageTemplateSource(requestData);

            // Assert
            _mockHomepageTemplateSourceRepository.Verify(x => x.DeleteHomepageTemplateSource(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should be return.
        /// </summary>
        [TestMethod]
        public void DeleteHomepageTemplateSourceForNullRequestTest()
        {
            // Arrange 
            _mockHomepageTemplateSourceRepository.Setup(x => x.DeleteHomepageTemplateSource(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();

            // Act
            _target.DeleteHomepageTemplateSource(null);

            // Assert
            _mockHomepageTemplateSourceRepository.Verify(x => x.DeleteHomepageTemplateSource(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user clicks on source section in template, if data are exist then display added items .
        /// Expectation: List of homepage template source items should be display.
        /// </summary>
        [TestMethod]
        public void GetHomepageTemplateSourceListTest()
        {
            //Arrange 
            var expectedData = HomepageTemplateSourceList;
            _mockHomepageTemplateSourceRepository.Setup(x => x.GetTitlesInformation(It.IsAny<int>(), It.IsAny<int>())).Returns(expectedData);
            _mockSourceInformationProvider.Setup(x => x.GetSourceInformation()).Returns(SourceItems);
            const int homepageTemplateSourceId = 15;
            var requestData = new HomepageTemplateSourceRequest
            {
                HomepageTemplateId = homepageTemplateSourceId,
                CompanyId = 1
            };

            //Act
            var actual = _target.GetHomepageTemplateSourceList(requestData).ToList();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedData.Count, actual.Count);
            Assert.AreEqual(expectedData[0].TitleId, actual[0].TitleId);
            Assert.AreEqual(expectedData[0].SourceName, actual[0].SourceName);
            Assert.AreEqual(expectedData[0].SiteCode, actual[0].SiteCode);
            Assert.AreEqual(expectedData[1].TitleId, actual[1].TitleId);
            Assert.AreEqual(expectedData[1].SourceName, actual[1].SourceName);
            Assert.AreEqual(expectedData[1].SiteCode, actual[1].SiteCode);
        }

        /// <summary>
        /// Scenario: Test method with null keys test.
        /// Expectation: Result should be empty list.
        /// </summary>
        [TestMethod]
        public void GetHomepageTemplateSourceListForNullRequestTest()
        {
            //Act
            var actual = _target.GetHomepageTemplateSourceList(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        #endregion
    }
}