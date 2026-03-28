using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.Model.BusinessModel.Source;
using LI.SolrClient.Query;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ILogger = LI.BusinessLayer.Logging.ILogger;

namespace LI.BusinessLayer.Test.PersonalHomepage
{
    /// <summary>
    /// Source widget manager test class
    /// </summary>
    [TestClass]
    public class SourceWidgetManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISourceWidgetManager _target;

        /// <summary>
        /// The mock source widget repository
        /// </summary>
        private Mock<IHomepageBronnenRepository> _mockHomepageBronnenRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock source information provider
        /// </summary>
        private Mock<ISourceInformationProvider> _mockSourceInformationProvider;

        /// <summary>
        /// The mock document count provider
        /// </summary>
        private Mock<IDocumentCountProvider> _mockDocumentCountProvider;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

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

        #region Test Data

        /// <summary>
        /// Gets the homepage bronnen request.
        /// </summary>
        /// <value>
        /// The homepage bronnen request.
        /// </value>
        private static HomepageBronnen HomepageBronnenRequest
        {
            get
            {
                var homepageBronnen = new HomepageBronnen
                {
                    UserId = 11741,
                    TitleId = 100,
                    SiteId = 1
                };
                return homepageBronnen;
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
                    DisplayCode = "NJ"
                };
                sourceItems.Add(sourceItem);
                sourceItem = new SourceItem
                {
                    Id = 170,
                    Title = "Tijds. v. Ambtenarenrecht",
                    DisplayCode = "Tijds"
                };
                sourceItems.Add(sourceItem);
                return sourceItems;
            }
        }

        /// <summary>
        /// Gets the title identifier list.
        /// </summary>
        /// <value>
        /// The title identifier list.
        /// </value>
        private static List<HomepageBronnenDTO> HomepageSourceResponses
        {
            get
            {
                const string modifyDate = "10/04/2016";
                return new List<HomepageBronnenDTO>
                    {
                        new HomepageBronnenDTO{TitleId = 150,IsPinned = true,ModifiedDate = Convert.ToDateTime(modifyDate, CultureInfo.InvariantCulture),IsDeleted = false},
                        new HomepageBronnenDTO{TitleId = 170,IsPinned = true,ModifiedDate = Convert.ToDateTime(modifyDate, CultureInfo.InvariantCulture)}
                    };
            }
        }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockHomepageBronnenRepository = new Mock<IHomepageBronnenRepository>();
            _mockHomepageBronnenRepository.SetupAllProperties();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockSubSiteInformation.SetupAllProperties();
            _mockSourceInformationProvider = new Mock<ISourceInformationProvider>();
            _mockSourceInformationProvider.SetupAllProperties();
            _mockSourceInformationProvider.Setup(x => x.Sources).Returns(new List<string>());
            _mockSourceInformationProvider.Setup(x => x.PublicationTitleIds).Returns(new List<int>());
            _mockSourceInformationProvider.Setup(x => x.FilterQueries).Returns(new List<ISolrQuery>());
            _mockDocumentCountProvider = new Mock<IDocumentCountProvider>();
            _mockDocumentCountProvider.SetupAllProperties();
            _mockLogger = new Mock<ILogger>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCompanyRepository.SetupAllProperties();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAppUserRepository.SetupAllProperties();
            var sourceWidgetUnitOfWork = new SourceWidgetUnitOfWork(_mockHomepageBronnenRepository.Object, _mockCompanyRepository.Object, _mockUserPreferencesRepository.Object, _mockAppUserRepository.Object);
            _target = new SourceWidgetManager(SubSiteCode.LegalIntelligence, _mockSubSiteInformation.Object, _mockSourceInformationProvider.Object, _mockDocumentCountProvider.Object, _mockLogger.Object, sourceWidgetUnitOfWork)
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
        /// Scenario: User wants to add source on personal home page. This method checks user has already added maximum source which he has allowed or not.
        /// Expectation: The result should return succss as status.
        /// </summary>
        [TestMethod]
        public void CheckMaxLimitStatusToAddSourceOnHomepageTest()
        {
            //Arrange 
            _mockHomepageBronnenRepository.Setup(x => x.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(9);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(TestData.LegalIntelligenceSubSite);
            const int userId = 11741;
            const string expectedStatus = ResponseStatus.Success;

            //Act
            var actual = _target.CheckMaxLimitStatusToAddSourceOnHomepage(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: User wants to add source on personal home page. This method checks user has already added maximum source which he has allowed or not.
        /// Expectation: The result should return max limit reached as status.
        /// </summary>
        [TestMethod]
        public void CheckMaxLimitStatusToAddSourceOnHomepageWithMaxLimitReachedStatusTest()
        {
            //Arrange 
            _mockHomepageBronnenRepository.Setup(x => x.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(ConfigurationParameter.MaxPinnedSourcesOnHomepage);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(TestData.LegalIntelligenceSubSite);
            const int userId = 11741;
            const string expectedStatus = ResponseStatus.MaxLimitReached;

            //Act
            var actual = _target.CheckMaxLimitStatusToAddSourceOnHomepage(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: User wants to add source on personal home page and check that this source is exist or not.
        /// Expectation: The result should return false.
        /// </summary>
        [TestMethod]
        public void IsSourceAllReadyExistTest()
        {
            //Arrange 
            _mockHomepageBronnenRepository.Setup(x => x.CheckSourcesAlreadyExist(It.IsAny<int>(), It.IsAny<int[]>(), It.IsAny<int>())).Returns(new int[] { });
            const int userId = 11741;
            int[] sourceId = new int[] { 1428 };
            const int siteId = 2;

            //Act
            var actual = _target.CheckSourcesAlreadyExist(userId, sourceId, siteId);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: User wants to add source on personal home page and check that this source is exist or not.
        /// Expectation: The result should return true.
        /// </summary>
        [TestMethod]
        public void IsSourceAllReadyExistValidTest()
        {
            //Arrange 
            int[] expectedResult = new int[] { 142 };
            _mockHomepageBronnenRepository.Setup(x => x.CheckSourcesAlreadyExist(It.IsAny<int>(), It.IsAny<int[]>(), It.IsAny<int>())).Returns(expectedResult);
            const int userId = 117;
            int[] sourceId = new int[] { 142 };
            const int siteId = 1;

            //Act
            var actual = _target.CheckSourcesAlreadyExist(userId, sourceId, siteId);

            //Assert
            Assert.AreEqual(expectedResult, actual);
        }

        /// <summary>
        /// Scenario: User wants to add source on personal home page.
        /// Expectation: Selected data should add in homepage bronnen table.
        /// </summary>
        [TestMethod]
        public void AddSourceOnHomepageTest()
        {
            //Arrange
            _mockHomepageBronnenRepository.Setup(x => x.AddSourceOnHomepage(It.IsAny<HomepageBronnen>())).Verifiable();

            //Act
            _target.AddSourceOnHomepage(HomepageBronnenRequest);

            //Assert
            _mockHomepageBronnenRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for "GetHomepageSources".
        /// Expectation: Result should be same as expected for new home page.
        /// </summary>
        [TestMethod]
        public void GetHomepageSourcesTestForHomepage()
        {
            //Arrange
            const int companyId = 32;
            var response = SourceItems;
            _mockHomepageBronnenRepository.Setup(x => x.GetHomepageBronnen(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageSourceResponses);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockSourceInformationProvider.Setup(x => x.GetSourceInformation()).Returns(response);
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(companyId);
            _mockHomepageBronnenRepository.Setup(x => x.RemoveUnusedUnpinnedSourceItems(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageSourceIds);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            var request = new HomepageSourceListRequest
            {
                UserId = 11109,
                SiteId = 1
            };

            //Act
            _target.UiCultureCode = CultureCode.DutchBelgium;
            var actual = _target.GetHomepageSources(request);
            _target.UiCultureCode = CultureCode.DutchNetherlands;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(response.Count, actual.Count);
        }

        /// <summary>
        /// Scenario: User can changed the pinned status of source on personal home page.
        /// Expectation: Status of source should not be null.
        /// </summary>
        [TestMethod]
        public void ChangePinnedSourceStatusOfPersonalHomepageTest()
        {
            //Arrange 
            _mockHomepageBronnenRepository.Setup(x => x.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(2);
            _mockHomepageBronnenRepository.Setup(x => x.GetUnpinnedAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(2);
            _mockHomepageBronnenRepository.Setup(x => x.ChangePinnedSourceStatusOfPersonalHomepage(It.IsAny<HomepageBronnen>(), It.IsAny<int>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));

            //Act
            var actual = _target.ChangePinnedSourceStatusOfPersonalHomepage(PinnedSourceFromHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: User can changed the pinned status of source on personal home page.
        /// Expectation: Status of source should not be null.
        /// </summary>
        [TestMethod]
        public void ChangeUnpinnedSourceStatusOfPersonalHomepageTest()
        {
            //Arrange 
            _mockHomepageBronnenRepository.Setup(x => x.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(2);
            _mockHomepageBronnenRepository.Setup(x => x.GetUnpinnedAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(2);
            _mockHomepageBronnenRepository.Setup(x => x.ChangePinnedSourceStatusOfPersonalHomepage(It.IsAny<HomepageBronnen>(), It.IsAny<int>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));

            //Act
            var actual = _target.ChangePinnedSourceStatusOfPersonalHomepage(UnpinnedSourceFromHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Source on personal home page max limit reached test.
        /// Expectation: Status of source should not be null.
        /// </summary>
        [TestMethod]
        public void SourceStatusOfPersonalHomepageMaximumLimitReachedTest()
        {
            //Arrange 
            _mockHomepageBronnenRepository.Setup(x => x.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(50);
            _mockHomepageBronnenRepository.Setup(x => x.GetUnpinnedAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(2);
            _mockHomepageBronnenRepository.Setup(x => x.ChangePinnedSourceStatusOfPersonalHomepage(It.IsAny<HomepageBronnen>(), It.IsAny<int>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));

            //Act
            var actual = _target.ChangePinnedSourceStatusOfPersonalHomepage(UnpinnedSourceFromHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test add unpinned source which is opened.
        /// Expectation: Selected data should added in homepage source table.
        /// </summary>
        [TestMethod]
        public void AddUnpinnedSourceOnHomepageTest()
        {
            //Arrange 
            var addUnpinnedSourceRequest = new AddUnpinnedSourceRequest { UserId = 11741, Source = "NJ", SiteId = 1 };
            _mockHomepageBronnenRepository.Setup(x => x.IsUnpinnedBronnenDeleted(It.IsAny<HomepageBronnen>())).Returns(false).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.AddSourceOnHomepage(It.IsAny<HomepageBronnen>())).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.GetUnpinnedAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(ConfigurationParameter.MaxUnpinnedSourcesOnHomepage - 1).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.IsSourceAlreadyExistBySiteId(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(TestData.LegalIntelligenceSubSite);
            _mockSourceInformationProvider.Setup(x => x.GetSourceId()).Returns(1);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetCompanyIdByUserId(It.IsAny<int>())).Returns(1).Verifiable();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            _target.AddUnpinnedSourceOnHomepage(addUnpinnedSourceRequest);

            //Assert
            _mockHomepageBronnenRepository.Verify();
            _mockAppUserRepository.Verify(x => x.GetCompanyIdByUserId(It.IsAny<int>()), Times.Once());
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test add unpinned source which is opened.
        /// Expectation: Selected data should added in homepage source table.
        /// </summary>
        [TestMethod]
        public void AddUnpinnedSourceOnHomepageWithoutSourceIdTest()
        {
            //Arrange 
            var addUnpinnedSourceRequest = new AddUnpinnedSourceRequest { UserId = 11741, Source = "NJ", SiteId = 1 };
            _mockHomepageBronnenRepository.Setup(x => x.IsUnpinnedBronnenDeleted(It.IsAny<HomepageBronnen>())).Returns(false).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.AddSourceOnHomepage(It.IsAny<HomepageBronnen>())).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.GetUnpinnedAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(4).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.IsSourceAlreadyExistBySiteId(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(TestData.LegalIntelligenceSubSite);
            _mockSourceInformationProvider.Setup(x => x.GetSourceId()).Returns(0);

            //Act
            _target.AddUnpinnedSourceOnHomepage(addUnpinnedSourceRequest);

            // Assert
            _mockHomepageBronnenRepository.Verify(x => x.IsUnpinnedBronnenDeleted(It.IsAny<HomepageBronnen>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test AddUnpinnedSourceOnHomepage when ShowSuggestion is off
        /// Expectation: Source should not be added in Php
        /// </summary>
        [TestMethod]
        public void AddUnpinnedSourceOnHomepageWhenShowSuggestionOffTest()
        {
            //Arrange 
            var addUnpinnedSourceRequest = new AddUnpinnedSourceRequest { UserId = 11741, Source = "NJ", SiteId = 1 };
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);
            _mockSourceInformationProvider.Setup(x => x.GetSourceId()).Verifiable();

            //Act
            _target.AddUnpinnedSourceOnHomepage(addUnpinnedSourceRequest);

            //Assert
            _mockSourceInformationProvider.Verify(x => x.GetSourceId(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test AddUnpinnedSourceOnHomepage null test
        /// Expectation: Source should not be added in Php
        /// </summary>
        [TestMethod]
        public void AddUnpinnedSourceOnHomepageNullTest()
        {
            //Arrange 
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);
            _mockSourceInformationProvider.Setup(x => x.GetSourceId()).Verifiable();

            //Act
            _target.AddUnpinnedSourceOnHomepage(null);

            //Assert
            _mockSourceInformationProvider.Verify(x => x.GetSourceId(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test AddUnpinnedSourceOnHomepage title test
        /// Expectation: Source should not be added in Php
        /// </summary>
        [TestMethod]
        public void AddUnpinnedSourceOnHomepageTitleTest()
        {
            //Arrange
            var addUnpinnedSourceRequest = new AddUnpinnedSourceRequest { UserId = 11741, Source = "NJ", SiteId = 1 };
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockSourceInformationProvider.Setup(x => x.GetSourceId()).Verifiable();
            _mockSourceInformationProvider.Setup(x => x.GetSourceId()).Returns(0);

            //Act
            _target.AddUnpinnedSourceOnHomepage(addUnpinnedSourceRequest);

            //Assert
            _mockSourceInformationProvider.Verify(x => x.GetSourceId());
        }

        /// <summary>
        /// Scenario: Test add unpinned source.
        /// Expectation: Selected data should added in homepage source table.
        /// </summary>
        [TestMethod]
        public void AddUnpinnedSourceTest()
        {
            //Arrange 
            var homepageSource = new HomepageBronnen { UserId = 11741, TitleId = 100, SiteId = 1 };
            _mockHomepageBronnenRepository.Setup(x => x.IsUnpinnedBronnenDeleted(It.IsAny<HomepageBronnen>())).Returns(false).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.AddSourceOnHomepage(It.IsAny<HomepageBronnen>())).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.GetUnpinnedAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(ConfigurationParameter.MaxUnpinnedSourcesOnHomepage - 1).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.IsSourceAlreadyExistBySiteId(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(TestData.LegalIntelligenceSubSite);
            _mockAppUserRepository.Setup(x => x.GetCompanyIdByUserId(It.IsAny<int>())).Returns(1).Verifiable();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            _target.AddUnpinnedSource(homepageSource);

            //Assert
            _mockHomepageBronnenRepository.Verify();
            _mockAppUserRepository.Verify(x => x.GetCompanyIdByUserId(It.IsAny<int>()), Times.Once());
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test add unpinned source when source is deleted true in database.
        /// Expectation: Selected source data should not be add/updated in homepage source table.
        /// </summary>
        [TestMethod]
        public void AddUnpinnedSourceIsDeletedTest()
        {
            //Arrange 
            var homepageSource = new HomepageBronnen { UserId = 11741, TitleId = 100, SiteId = 1 };
            _mockHomepageBronnenRepository.Setup(x => x.IsUnpinnedBronnenDeleted(It.IsAny<HomepageBronnen>())).Returns(true).Verifiable();

            //Act
            _target.AddUnpinnedSource(homepageSource);

            //Assert
            _mockHomepageBronnenRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test update unpinned source when maximum unpinned source added
        /// Expectation: Selected data should update in homepage source table.
        /// </summary>
        [TestMethod]
        public void UpdateUnpinnedSourceWhenMaximumUnpinnedSourceAddedTest()
        {
            //Arrange 
            var homepageSource = new HomepageBronnen { UserId = 11741, TitleId = 100, SiteId = 1 };
            _mockHomepageBronnenRepository.Setup(x => x.IsUnpinnedBronnenDeleted(It.IsAny<HomepageBronnen>())).Returns(false).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.UpdateUnpinnedItem(It.IsAny<HomepageBronnen>(), It.IsAny<int>())).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.GetUnpinnedAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(5).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.IsSourceAlreadyExistBySiteId(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(TestData.LegalIntelligenceSubSite);

            //Act
            _target.AddUnpinnedSource(homepageSource);

            //Assert
            _mockHomepageBronnenRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test add unpinned source when source already exist
        /// Expectation: Selected source date should updated in homepage source table.
        /// </summary>
        [TestMethod]
        public void AddUnpinnedSourceWhenSourceAlreadyExistTest()
        {
            //Arrange 
            var homepageSource = new HomepageBronnen { UserId = 11741, TitleId = 100, SiteId = 1 };
            _mockHomepageBronnenRepository.Setup(x => x.IsUnpinnedBronnenDeleted(It.IsAny<HomepageBronnen>())).Returns(false).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.UpdateSource(It.IsAny<HomepageBronnen>())).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.IsSourceAlreadyExistBySiteId(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(true).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(TestData.LegalIntelligenceSubSite);

            //Act
            _target.AddUnpinnedSource(homepageSource);

            //Assert
            _mockHomepageBronnenRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test add source successfully
        /// Expectation: Selected source date should updated in homepage source table and gives success status.
        /// </summary>
        [TestMethod]
        public void SaveSourceOnHomepageTest()
        {
            //Arrange 
            var homepageSourceRequest = new HomepageSourceRequest { UserId = 11741, TitleIds = new[] { 100 }, CompanyId = 1546, IsPinned = true, IsDeleted = false };
            _mockHomepageBronnenRepository.Setup(x => x.CheckSourcesAlreadyExist(It.IsAny<int>(), It.IsAny<int[]>(), It.IsAny<int>())).Returns<int[]>(null).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(ConfigurationParameter.MaxPinnedSourcesOnHomepage - 5).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(TestData.LegalIntelligenceSubSite);

            //Act
            var actual = _target.SaveSourceOnHomepage(homepageSourceRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockHomepageBronnenRepository.Verify(x => x.AddSourceOnHomepage(It.IsAny<HomepageBronnen>()), Times.Once);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test for is add sources after reached max limit source
        /// Expectation: Gives status should be reached max limit for add source in homepage.
        /// </summary>
        [TestMethod]
        public void IsAddSourcesOnHomepageMaxLimitTest()
        {
            //Arrange 
            var homepageSourceRequest = new HomepageSourceRequest { UserId = 11741, TitleIds = new[] { 150, 170 }, CompanyId = 1546, IsPinned = true, IsDeleted = false };
            _mockHomepageBronnenRepository.Setup(x => x.CheckSourcesAlreadyExist(It.IsAny<int>(), It.IsAny<int[]>(), It.IsAny<int>())).Returns<int[]>(null).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(ConfigurationParameter.MaxPinnedSourcesOnHomepage + 5).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(TestData.LegalIntelligenceSubSite);

            //Act
            var actual = _target.CheckSourcesAddOnHomepage(homepageSourceRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.MaxLimitReached, actual.Status);
            _mockSourceInformationProvider.Verify(x => x.GetSourceInformation(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test for  is add sources  which is already added in homepage
        /// Expectation: Gives status should be sources is already added in homepage.
        /// </summary>
        [TestMethod]
        public void IsAddSourcesOnHomepageAlreadyExistTest()
        {
            //Arrange 
            var homepageSourceRequest = new HomepageSourceRequest { UserId = 11741, TitleIds = new[] { 150, 170 }, CompanyId = 1546, IsPinned = true, IsDeleted = false };
            _mockHomepageBronnenRepository.Setup(x => x.CheckSourcesAlreadyExist(It.IsAny<int>(), It.IsAny<int[]>(), It.IsAny<int>())).Returns(new[] { 150, 170 }).Verifiable();
            _mockSourceInformationProvider.Setup(x => x.GetSourceInformation()).Returns(SourceItems);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(TestData.LegalIntelligenceSubSite);

            //Act
            var actual = _target.CheckSourcesAddOnHomepage(homepageSourceRequest);

            //Assert
            Assert.AreEqual(2, actual.IsAddSourceOnHomepages.Count);
            Assert.AreEqual(ResponseStatus.SourceAlreadyExist, actual.IsAddSourceOnHomepages.ElementAt(0).Status);
            Assert.AreEqual(ResponseStatus.SourceAlreadyExist, actual.IsAddSourceOnHomepages.ElementAt(1).Status);
        }

        /// <summary>
        /// Scenario: Test  is add sources successfully
        /// Expectation: Selected sources are validate for add successfully and gives confirm status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void IsAddSourcesOnHomepageTest()
        {
            //Arrange 
            var homepageSourceRequest = new HomepageSourceRequest { UserId = 11741, TitleIds = new[] { 150, 170 }, CompanyId = 1546, IsPinned = true, IsDeleted = false };
            _mockHomepageBronnenRepository.Setup(x => x.CheckSourcesAlreadyExist(It.IsAny<int>(), It.IsAny<int[]>(), It.IsAny<int>())).Returns<int[]>(null).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(ConfigurationParameter.MaxPinnedSourcesOnHomepage - 5).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(TestData.LegalIntelligenceSubSite);
            _mockSourceInformationProvider.Setup(x => x.GetSourceInformation()).Returns(SourceItems);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);

            //Act
            var actual = _target.CheckSourcesAddOnHomepage(homepageSourceRequest);

            //Assert
            Assert.AreEqual(2, actual.IsAddSourceOnHomepages.Count);
            Assert.AreEqual(ResponseStatus.Confirm, actual.IsAddSourceOnHomepages.ElementAt(0).Status);
            Assert.AreEqual(ResponseStatus.Confirm, actual.IsAddSourceOnHomepages.ElementAt(1).Status);
        }

        /// <summary>
        /// Scenario: Test for Add after reached max limit source
        /// Expectation: Gives status should be reached max limit for add source in homepage.
        /// </summary>
        [TestMethod]
        public void SaveSourceOnHomepageMaxLimitTest()
        {
            //Arrange 
            var homepageSourceRequest = new HomepageSourceRequest { UserId = 11741, TitleIds = new[] { 100 }, CompanyId = 1546, IsPinned = true, IsDeleted = false };
            _mockHomepageBronnenRepository.Setup(x => x.CheckSourcesAlreadyExist(It.IsAny<int>(), It.IsAny<int[]>(), It.IsAny<int>())).Returns<int[]>(null).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(ConfigurationParameter.MaxPinnedSourcesOnHomepage + 5).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(TestData.LegalIntelligenceSubSite);

            //Act
            var actual = _target.SaveSourceOnHomepage(homepageSourceRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.MaxLimitReached, actual);
        }

        /// <summary>
        /// Scenario: Test for Add source which is already added in homepage
        /// Expectation: Gives status should be source is already added in homepage.
        /// </summary>
        [TestMethod]
        public void SaveSourceOnHomepageAlreadyExistTest()
        {
            //Arrange 
            var homepageSourceRequest = new HomepageSourceRequest { UserId = 11741, TitleIds = new[] { 100 }, CompanyId = 1546, IsPinned = true, IsDeleted = false };
            _mockHomepageBronnenRepository.Setup(x => x.CheckSourcesAlreadyExist(It.IsAny<int>(), It.IsAny<int[]>(), It.IsAny<int>())).Returns(new[] { 100 }).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(TestData.LegalIntelligenceSubSite);

            //Act
            var actual = _target.SaveSourceOnHomepage(homepageSourceRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.SourceAlreadyExist, actual);
        }

        /// <summary>
        /// Scenario: Test for Add source which is invalid (SourceId=0)
        /// Expectation: Response status should be equal to invalid status.
        /// </summary>
        [TestMethod]
        public void SaveSourceOnHomepageInvalidSourceTest()
        {
            //Arrange 
            var homepageSourceRequest = new HomepageSourceRequest { UserId = 11741, TitleIds = new[] { 0 }, CompanyId = 1546, IsPinned = true, IsDeleted = false };
            _mockHomepageBronnenRepository.Setup(x => x.CheckSourcesAlreadyExist(It.IsAny<int>(), It.IsAny<int[]>(), It.IsAny<int>())).Returns(new List<int>()).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(TestData.LegalIntelligenceSubSite);

            //Act
            var actual = _target.SaveSourceOnHomepage(homepageSourceRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.InvalidSourceId, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetHomepageSources" without php suggestion.
        /// Expectation: Result should be same as expected unpinned item will not display as per php suggestion is off.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetHomepageSourcesWithoutPhpSuggestionTest()
        {
            //Arrange
            const int companyId = 32;
            var homepageSourceIds = new List<int> { 3102, 3103 };
            var response = SourceItems;
            _mockHomepageBronnenRepository.Setup(x => x.GetHomepageBronnen(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageSourceResponses);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);
            _mockSourceInformationProvider.Setup(x => x.GetSourceInformation()).Returns(response);
            _mockDocumentCountProvider.Setup(x => x.GetCountBySourcesForHomepage(It.IsAny<SourceListCountRequest>())).Returns(20);
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(companyId);
            _mockHomepageBronnenRepository.Setup(x => x.RemoveUnusedUnpinnedSourceItems(It.IsAny<int>(), It.IsAny<int>())).Returns(homepageSourceIds);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));
            var request = new HomepageSourceListRequest
            {
                UserId = 11109,
                SiteId = 1
            };

            //Act
            var actual = _target.GetHomepageSources(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(response.Count, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method with null keys test.
        /// Expectation: Result should be empty list.
        /// </summary>
        [TestMethod]
        public void GetHomepageSourcesForNullRequestTest()
        {
            //Act
            var actual = _target.GetHomepageSources(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void CheckSourcesAddOnHomepageNullRequestTest()
        {
            //Act
            var actual = _target.CheckSourcesAddOnHomepage(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should return Invalid.
        /// </summary>
        [TestMethod]
        public void SaveSourceOnHomepageNullRequestTest()
        {
            //Act
            var actual = _target.SaveSourceOnHomepage(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should not null and not found.
        /// </summary>
        [TestMethod]
        public void ChangePinnedSourceStatusOfPersonalHomepageForNullRequestTest()
        {
            //Act
            var actual = _target.ChangePinnedSourceStatusOfPersonalHomepage(null);

            //Assert
            Assert.AreEqual(ResponseStatus.NotFound, actual);
        }

        /// <summary>
        /// Scenario: When user want to remove source from homepage source widget but passes null as argument.
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void RemoveSelectedSourceFromHomepageNullTest()
        {
            //Act
            var actual = _target.RemoveSelectedSourceFromHomepage(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user want to remove source from homepage source widget.
        /// Expectation: Result should not be null and return success.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void RemoveSelectedSourceFromHomepageTest()
        {
            //Arrange
            var removeSourceFromHomepageRequest = new RemoveSourceFromHomepageRequest
            {
                SourceId = 147,
                UserId = 114754
            };
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(AppUser);
            _mockHomepageBronnenRepository.Setup(x => x.GetHomepagePinnedSourceId(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(1);
            _mockHomepageBronnenRepository.Setup(x => x.ChangePinnedSourceStatusOfPersonalHomepage(It.IsAny<HomepageBronnen>(), It.IsAny<int>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });

            //Act
            var actual = _target.RemoveSelectedSourceFromHomepage(removeSourceFromHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(1, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.PhpRemoveItem, expectedApplicationUsageLog[0].EventId);
            Assert.AreEqual("<phpdetails><itemtype>Source</itemtype><itemid>147</itemid></phpdetails>", expectedApplicationUsageLog[0].ChangesMade);
        }

        /// <summary>
        /// Scenario: When user want to remove source from homepage source widget but no pinned source is found.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void RemoveSelectedSourceFromHomepageNotFoundTest()
        {
            //Arrange
            var removeSourceFromHomepageRequest = new RemoveSourceFromHomepageRequest
            {
                SourceId = 147,
                UserId = 114754
            };
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(AppUser);
            _mockHomepageBronnenRepository.Setup(x => x.GetHomepagePinnedSourceId(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(0);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.RemoveSelectedSourceFromHomepage(removeSourceFromHomepageRequest);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Updates the last search date of source.
        /// </summary>
        [TestMethod]
        public void UpdateLastSearchDateTest()
        {
            //Arrange
            var visitedSourceUpdateRequest = new VisitedSourceUpdateRequest
            {
                SiteId = 1,
                UserId = 114754
            };
            visitedSourceUpdateRequest.Sources.Add("AB");
            _mockSourceInformationProvider.Setup(x => x.UserId).Returns(114743);
            _mockSourceInformationProvider.Setup(x => x.Sources).Returns(new List<string>());
            _mockSourceInformationProvider.Setup(x => x.PreventAccessCodeFilter).Returns(true);
            _mockSourceInformationProvider.Setup(x => x.GetSourceId()).Returns(1).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.UpdateLastSearchDateOfSource(It.IsAny<HomepageBronnen>())).Verifiable();

            //Act
            _target.UpdateLastSearchDate(visitedSourceUpdateRequest);

            //Assert
            _mockSourceInformationProvider.Verify(x => x.GetSourceId(), Times.Once);
            _mockHomepageBronnenRepository.Verify(x => x.UpdateLastSearchDateOfSource(It.IsAny<HomepageBronnen>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method GetNewSourceDocumentsCount to get the count of new source documents.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetNewSourceDocumentsCountTest()
        {
            //Arrange
            var documentRequest = new SourceNewDocumentsRequest
            {
                UserId = 1123,
                TitleId = 141,
                DisplayCode = "Rechtspraak.nl"
            };
            _mockHomepageBronnenRepository.Setup(x => x.GetLastSearchDate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new DateTime(2021, 01, 01, 00, 00, 00, DateTimeKind.Unspecified));
            _mockAppUserRepository.Setup(x => x.GetLastLogOnDate(It.IsAny<int>())).Returns(new DateTime(2021, 01, 11, 00, 00, 00, DateTimeKind.Unspecified));
            _mockDocumentCountProvider.Setup(x => x.GetCountBySourcesForHomepage(It.IsAny<SourceListCountRequest>())).Returns(20);

            //Act
            var actual = _target.GetNewSourceDocumentsCount(documentRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(20, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method GetNewSourceDocumentsCount for null request.
        /// Expectation: Result should be not null.
        /// </summary>
        [TestMethod]
        public void GetNewSourceDocumentsCountNullTest()
        {
            //Act
            var actual = _target.GetNewSourceDocumentsCount(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method GetNewSourceDocumentsCount when display code is null.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetNewSourceDocumentsCountWhenDisplayCodeNullTest()
        {
            //Arrange
            var documentRequest = new SourceNewDocumentsRequest
            {
                UserId = 1123,
                TitleId = 141
            };

            //Act
            var actual = _target.GetNewSourceDocumentsCount(documentRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockHomepageBronnenRepository.Verify(x => x.GetLastSearchDate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetLastLogOnDate(It.IsAny<int>()), Times.Never);
            _mockDocumentCountProvider.Verify(x => x.GetCountBySourcesForHomepage(It.IsAny<SourceListCountRequest>()), Times.Never);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the pinned source from homepage request.
        /// </summary>
        /// <value>
        /// The pinned source from homepage request.
        /// </value>
        private static PinnedUnpinnedSourceFromHomepageRequest PinnedSourceFromHomepageRequest
        {
            get
            {
                return new PinnedUnpinnedSourceFromHomepageRequest
                {

                    IsPinned = true,
                    CompanyId = 1,
                    Department = "New",
                    FunctionArea = "aa",
                    HomepageSourceId = 1,
                    UserId = 1
                };
            }
        }

        /// <summary>
        /// Gets the pinned unpinned source from homepage request.
        /// </summary>
        /// <value>
        /// The pinned unpinned source from homepage request.
        /// </value>
        private static PinnedUnpinnedSourceFromHomepageRequest UnpinnedSourceFromHomepageRequest
        {
            get
            {
                return new PinnedUnpinnedSourceFromHomepageRequest
                {
                    IsPinned = false,
                    CompanyId = 1,
                    Department = "New",
                    FunctionArea = "aa",
                    HomepageSourceId = 1,
                    UserId = 1
                };
            }
        }

        /// <summary>
        /// Gets the homepage source ids.
        /// </summary>
        /// <value>
        /// The homepage source ids.
        /// </value>
        private static ICollection<int> HomepageSourceIds => new List<int>();

        /// <summary>
        /// Gets or sets the application user.
        /// </summary>
        /// <value>
        /// The application user.
        /// </value>
        private static AppUserDTO AppUser
        {
            get
            {
                return new AppUserDTO
                {
                    Email = "user1@li.com",
                    FunctionArea = "Coding",
                    Department = "IT",
                    FullName = "User1",
                    CompID = 1
                };
            }
        }

        #endregion
    }
}