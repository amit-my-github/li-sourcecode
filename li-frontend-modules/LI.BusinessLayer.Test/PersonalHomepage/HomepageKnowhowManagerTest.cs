using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using HomepageKnowhowFilter = LI.Data.Entity.HomepageKnowhowFilter;
using ILogger = LI.BusinessLayer.Logging.ILogger;

namespace LI.BusinessLayer.Test.PersonalHomepage
{
    /// <summary>
    /// Homepage knowhow manager test class.
    /// </summary>
    [TestClass]
    public class HomepageKnowhowManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageKnowhowManager _target;

        /// <summary>
        /// The mock for solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;
        
        /// <summary>
        /// The mock homepage knowhow filter repository
        /// </summary>
        private Mock<IHomepageKnowhowFilterRepository> _mockHomepageKnowhowFilterRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _mockHomepageKnowhowFilterRepository = new Mock<IHomepageKnowhowFilterRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockLogger = new Mock<ILogger>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _target = new HomepageKnowhowManager("LI", _mockSolrSearcher.Object, _mockCompanyRepository.Object, _mockAccessCodeFilterProvider.Object, _mockHomepageKnowhowFilterRepository.Object, _mockLogger.Object, _mockSubSiteInformation.Object, _mockAppUserRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            InitializeTest();
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test GetUserKnowhowFilters method with null request data
        /// Expectation: Response should be null.
        /// </summary>
        [TestMethod]
        public void GetUserKnowhowFiltersNullRequestTest()
        {
            //Act
            var actual = _target.GetUserKnowhowFilters(null);

            //Assert
            Assert.AreEqual(0, actual.Count);
            _mockCompanyRepository.Verify(x => x.DisplayKnowhowOnPhp(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When knowhow is set to off at company level.
        /// Expectation: Response should be null.
        /// </summary>
        [TestMethod]
        public void GetUserKnowhowFiltersWhenKnowhowIsOffTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockCompanyRepository.Setup(x => x.DisplayKnowhowOnPhp(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.GetUserKnowhowFilters(HomepageKnowhowFilterRequest);

            //Assert
            Assert.AreEqual(0, actual.Count);
            _mockHomepageKnowhowFilterRepository.Verify(x => x.GetHomepageFilters(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When there is no main filter or knowhow category found.
        /// Expectation: Response should be null.
        /// </summary>
        [TestMethod]
        public void GetUserKnowhowFiltersWhenNoFilterFoundTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockCompanyRepository.Setup(x => x.DisplayKnowhowOnPhp(It.IsAny<int>())).Returns(true);
            _mockHomepageKnowhowFilterRepository.Setup(x => x.GetHomepageFilters(It.IsAny<int>())).Returns(new List<HomepageKnowhowFilter>());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(AccessCode);
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());

            //Act
            var actual = _target.GetUserKnowhowFilters(HomepageKnowhowFilterRequest);

            //Assert
            Assert.AreEqual(0, actual.Count);
            _mockHomepageKnowhowFilterRepository.Verify(x => x.GetHomepageFilters(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user save knowhow filter for homepage knowhow widget.
        /// Expectation: Response should not be null and returns all filters with appropriate group.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetUserKnowhowFiltersTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockCompanyRepository.Setup(x => x.DisplayKnowhowOnPhp(It.IsAny<int>())).Returns(true);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(AccessCode);
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(KnowhowFilters);
            _mockHomepageKnowhowFilterRepository.Setup(x => x.GetHomepageFilters(It.IsAny<int>())).Returns(HomepageknowhowFilters);

            //Act
            var actual = _target.GetUserKnowhowFilters(HomepageKnowhowFilterRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("Bestanden", actual.ElementAt(0).Title);
            Assert.AreEqual("Source_HF:1|100_Intern|250_Bestanden", actual.ElementAt(0).Value);
            Assert.AreEqual(3, actual.ElementAt(0).Filters.Count);
            Assert.AreEqual("Notities", actual.ElementAt(1).Title);
            Assert.AreEqual("Source_HF:1|100_Intern|250_Notities", actual.ElementAt(1).Value);
            Assert.AreEqual(0, actual.ElementAt(1).Filters.Count);
            _mockHomepageKnowhowFilterRepository.Verify(x => x.GetHomepageFilters(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user save knowhow filter for homepage knowhow widget.
        /// Expectation: Response should not be null and returns all filters with appropriate group.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetUserKnowhowFiltersWhenCatalogDocumentPresentTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockCompanyRepository.Setup(x => x.DisplayKnowhowOnPhp(It.IsAny<int>())).Returns(true);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(AccessCode);
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(KnowhowFilters).Returns(LibraryCatalogKnowhowFilters);
            _mockHomepageKnowhowFilterRepository.Setup(x => x.GetHomepageFilters(It.IsAny<int>())).Returns(HomepageknowhowFilters);
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("MS Company");

            //Act
            var actual = _target.GetUserKnowhowFilters(HomepageKnowhowFilterRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
            Assert.AreEqual("Bestanden", actual.ElementAt(0).Title);
            Assert.AreEqual("Source_HF:1|100_Intern|250_Bestanden", actual.ElementAt(0).Value);
            Assert.AreEqual(3, actual.ElementAt(0).Filters.Count);
            var actualCatalogKnowhowFilter = actual.ElementAt(1);
            Assert.AreEqual(KnowhowFilterType.Catalog, actualCatalogKnowhowFilter.FilterType);
            Assert.AreEqual("Bibliotheek Catalogus MS Company", actualCatalogKnowhowFilter.Title);
            Assert.AreEqual("Source_HF:1|100_Intern|250_LI Bibliotheekcatalogus", actualCatalogKnowhowFilter.Value);
            Assert.AreEqual("Notities", actual.ElementAt(2).Title);
            Assert.AreEqual("Source_HF:1|100_Intern|250_Notities", actual.ElementAt(2).Value);
            _mockHomepageKnowhowFilterRepository.Verify(x => x.GetHomepageFilters(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user haven't saved any knowhow filter on php knowhow widget and main category exists.
        /// Expectation: Response should not be null and returns all the main filters by default.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetUserKnowhowFiltersWhenNoFiltersAreSavedTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockCompanyRepository.Setup(x => x.DisplayKnowhowOnPhp(It.IsAny<int>())).Returns(true);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(AccessCode);
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(KnowhowFilters);

            //Act
            var actual = _target.GetUserKnowhowFilters(HomepageKnowhowFilterRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("Bestanden", actual.ElementAt(0).Title);
            Assert.AreEqual("Source_HF:1|100_Intern|250_Bestanden", actual.ElementAt(0).Value);
            Assert.AreEqual(0, actual.ElementAt(0).Filters.Count);
            Assert.AreEqual("Notities", actual.ElementAt(1).Title);
            Assert.AreEqual("Source_HF:1|100_Intern|250_Notities", actual.ElementAt(1).Value);
            Assert.AreEqual(0, actual.ElementAt(1).Filters.Count);
            _mockHomepageKnowhowFilterRepository.Verify(x => x.GetHomepageFilters(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user want to add filters on personal homepage and open light-box but passes null as argument.
        /// Expectation: Response should be null.
        /// </summary>
        [TestMethod]
        public void GetKnowhowFiltersNullTest()
        {
            //Act
            var actual = _target.GetKnowhowFilters(null);

            //Assert
            Assert.AreEqual(0, actual.Count);
            _mockCompanyRepository.Verify(x => x.DisplayKnowhowOnPhp(It.IsAny<int>()), Times.Never);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user want to add filters on personal homepage and open light-box but knowhow flag is set to off at company level.
        /// Expectation: Response should be null.
        /// </summary>
        [TestMethod]
        public void GetKnowhowFiltersWhenKnowhowIsOffTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockCompanyRepository.Setup(x => x.DisplayKnowhowOnPhp(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.GetKnowhowFilters(HomepageKnowhowRequest);

            //Assert
            Assert.AreEqual(0, actual.Count);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user want to add filters on personal homepage and open light-box but no result found.
        /// Expectation: Response should be null.
        /// </summary>
        [TestMethod]
        public void GetKnowhowFilterWhenNoFilterFoundTest()
        {
            //Arrange
            var homepageKnowhowFilterSaveRequest = HomepageKnowhowFilterRequest;
            homepageKnowhowFilterSaveRequest.Filter = SearchIndex.SourceHf + NavigationSeparator.FieldValueSeparator + "2|100_Intern|250_Bestanden|250_Pdf";
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockCompanyRepository.Setup(x => x.DisplayKnowhowOnPhp(It.IsAny<int>())).Returns(true);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(AccessCode);
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());

            //Act
            var actual = _target.GetKnowhowFilters(homepageKnowhowFilterSaveRequest);

            //Assert
            Assert.AreEqual(0, actual.Count);
            _mockCompanyRepository.Verify(x => x.DisplayKnowhowOnPhp(It.IsAny<int>()), Times.Once);
            _mockAccessCodeFilterProvider.Verify(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user want to add filters on personal homepage and open light-box.
        /// Expectation: Response should not be null
        /// </summary>
        [TestMethod]
        public void GetKnowhowFilterTest()
        {
            //Arrange
            var homepageKnowhowFilterSaveRequest = HomepageKnowhowFilterRequest;
            homepageKnowhowFilterSaveRequest.Filter = SearchIndex.SourceHf + NavigationSeparator.FieldValueSeparator + "2|100_Intern|250_Bestanden|250_Pdf";
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockCompanyRepository.Setup(x => x.DisplayKnowhowOnPhp(It.IsAny<int>())).Returns(true);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(AccessCode);
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(KnowhowFilters);

            //Act
            var actual = _target.GetKnowhowFilters(homepageKnowhowFilterSaveRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            _mockCompanyRepository.Verify(x => x.DisplayKnowhowOnPhp(It.IsAny<int>()), Times.Once);
            _mockAccessCodeFilterProvider.Verify(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user want to No filters on personal homepage and open light-box.
        /// Expectation: Response should not be null
        /// </summary>
        [TestMethod]
        public void GetKnowhowNoFilterTest()
        {
            //Arrange
            var homepageKnowhowFilterSaveRequest = HomepageKnowhowRequest;
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockCompanyRepository.Setup(x => x.DisplayKnowhowOnPhp(It.IsAny<int>())).Returns(true);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(AccessCode);
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(KnowhowFilters);

            //Act
            var actual = _target.GetKnowhowFilters(homepageKnowhowFilterSaveRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            _mockAccessCodeFilterProvider.Verify(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>()));
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()));
        }

        /// <summary>
        /// Scenario: When user want to add filters and content of internal document on personal homepage and open light box.
        /// Expectation: Response should not be null
        /// </summary>
        [TestMethod]
        public void GetKnowhowFilterInternalContentTest()
        {
            //Arrange
            var homepageKnowhowFilterSaveRequest = HomepageKnowhowFilterContentRequest;
            homepageKnowhowFilterSaveRequest.Filter = SearchIndex.SourceHf + NavigationSeparator.FieldValueSeparator + "2|100_Intern|250_Bestanden|250_Pdf";
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockCompanyRepository.Setup(x => x.DisplayKnowhowOnPhp(It.IsAny<int>())).Returns(true);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(AccessCode);
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(KnowhowFilters);

            //Act
            var actual = _target.GetKnowhowFilters(homepageKnowhowFilterSaveRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            var data = actual as List<KnowhowNavigationGroup>;
            Assert.IsNotNull(data);
            Assert.AreEqual(KnowhowFilterType.InternalContent, data[0].FilterType);
            Assert.AreEqual(KnowhowFilterType.InternalContent, data[1].FilterType);
            _mockCompanyRepository.Verify(x => x.DisplayKnowhowOnPhp(It.IsAny<int>()), Times.Once);
            _mockAccessCodeFilterProvider.Verify(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user want to save filter but passes null as argument.
        /// Expectation: Response should be null
        /// </summary>
        [TestMethod]
        public void SaveFilterNullTest()
        {
            //Act
            var actual = _target.SaveFilter(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user want to save filter but filter already exist in the knowhow widget.
        /// Expectation: Response should not be null and return message i.e. ALREADY_EXIST
        /// </summary>
        [TestMethod]
        public void SaveFilterAlreadyExistTest()
        {
            //Arrange
            var homepageKnowhowFilterSaveRequest = HomepageKnowhowFilterRequest;
            homepageKnowhowFilterSaveRequest.Filter = "2|100_Intern|250_Bestanden|250_Pdf";
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockHomepageKnowhowFilterRepository.Setup(x => x.IsAlreadyExist(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<long>())).Returns(true);

            //Act
            var actual = _target.SaveFilter(homepageKnowhowFilterSaveRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AlreadyExist, actual);
            _mockHomepageKnowhowFilterRepository.Verify(x => x.Save(It.IsAny<HomepageKnowhowFilter>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user want to save filter but crosses maximum limit of knowhow filter per user.
        /// Expectation: Response should not be null and return message i.e. MAX_KNOWHOW_FILTERS_REACHED
        /// </summary>
        [TestMethod]
        public void SaveFilterMaxKnowhowFilterReachedTest()
        {
            //Arrange
            var homepageKnowhowFilterSaveRequest = HomepageKnowhowFilterRequest;
            homepageKnowhowFilterSaveRequest.Filter = "2|100_Intern|250_Bestanden|250_Pdf";
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockHomepageKnowhowFilterRepository.Setup(x => x.IsAlreadyExist(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<long>())).Returns(false);
            _mockHomepageKnowhowFilterRepository.Setup(x => x.GetFilterCountByUserId(It.IsAny<int>())).Returns(25);

            //Act
            var actual = _target.SaveFilter(homepageKnowhowFilterSaveRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.MaxKnowhowFilterReached, actual);
            _mockHomepageKnowhowFilterRepository.Verify(x => x.Save(It.IsAny<HomepageKnowhowFilter>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user want to save filter and filters is successfully saved.
        /// Expectation: Response should not be null and return message i.e. SUCCESS
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveFilterSuccessTest()
        {
            //Arrange
            var homepageKnowhowFilterSaveRequest = HomepageKnowhowFilterRequest;
            homepageKnowhowFilterSaveRequest.Filter = "2|100_Intern|250_Bestanden|250_Pdf";
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(AppUserDetail);
            _mockHomepageKnowhowFilterRepository.Setup(x => x.IsAlreadyExist(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<long>())).Returns(false);
            _mockHomepageKnowhowFilterRepository.Setup(x => x.GetFilterCountByUserId(It.IsAny<int>())).Returns(10);
            _mockHomepageKnowhowFilterRepository.Setup(x => x.Save(It.IsAny<HomepageKnowhowFilter>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            
            //Act
            var actual = _target.SaveFilter(homepageKnowhowFilterSaveRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.IsNotNull(expectedApplicationUsageLog);
            Assert.IsNotNull(expectedApplicationUsageLog.ElementAt(0).EventId);
            Assert.AreEqual(EventType.PhpAddNewItem, expectedApplicationUsageLog.ElementAt(0).EventId);
            _mockHomepageKnowhowFilterRepository.Verify(x => x.Save(It.IsAny<HomepageKnowhowFilter>()), Times.Once);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When new document added notification to the corresponding filter need to be shown but passes null as argument.
        /// Expectation: Response should be null.
        /// </summary>
        [TestMethod]
        public void GetNewlyAddedDocumentCountNullTest()
        {
            //Act
            var actual = _target.GetNewlyAddedDocumentCount(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When new document added notification to the corresponding filter need to be shown but no filter found.
        /// Expectation: Response should be null.
        /// </summary>
        [TestMethod]
        public void GetNewlyAddedDocumentCountWhenNoFilterFoundTest()
        {
            //Arrange
            var homepageKnowhowFilterRequest = HomepageKnowhowFilterRequest;
            homepageKnowhowFilterRequest.FilterId = 14;
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockHomepageKnowhowFilterRepository.Setup(x => x.GetFilter(It.IsAny<long>(), It.IsAny<int>())).Returns(null as HomepageKnowhowFilter);

            //Act
            var actual = _target.GetNewlyAddedDocumentCount(homepageKnowhowFilterRequest);

            //Assert
            Assert.IsNull(actual);
            _mockHomepageKnowhowFilterRepository.Verify(x => x.GetFilter(It.IsAny<long>(), It.IsAny<int>()), Times.Once);
            _mockAccessCodeFilterProvider.Verify(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When new document added notification to the corresponding filter need to be shown.
        /// Expectation: Response should be null.
        /// </summary>
        [TestMethod]
        public void GetNewlyAddedDocumentCountTest()
        {
            //Arrange
            var homepageKnowhowFilterRequest = HomepageKnowhowFilterRequest;
            homepageKnowhowFilterRequest.FilterId = 14;
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockHomepageKnowhowFilterRepository.Setup(x => x.GetFilter(It.IsAny<long>(), It.IsAny<int>())).Returns(HomepageKnowhowFilter);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(AccessCode);
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(KnowhowFiltersCount);

            //Act
            var actual = _target.GetNewlyAddedDocumentCount(homepageKnowhowFilterRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(actual.Count, KnowhowFiltersCount.NumberFound);
            _mockHomepageKnowhowFilterRepository.Verify(x => x.GetFilter(It.IsAny<long>(), It.IsAny<int>()), Times.Once);
            _mockAccessCodeFilterProvider.Verify(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user wants to delete filter from homepage knowhow widget but passes null as argument.
        /// Expectation: Result should not be null and returns false.
        /// </summary>
        [TestMethod]
        public void DeleteFilterNullTest()
        {
            //Act
            var actual = _target.DeleteFilter(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
            _mockHomepageKnowhowFilterRepository.Verify(x => x.DeleteByFilterId(It.IsAny<long>(), It.IsAny<int>()), Times.Never);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user wants to delete filter from homepage knowhow widget.
        /// Expectation: Result should not be null and returns true and log the required data.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void DeleteFilterTest()
        {
            //Arrange
            var homepageKnowhowFilterRequest = HomepageKnowhowFilterRequest;
            homepageKnowhowFilterRequest.FilterId = 14;
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(AppUserDetail);
            _mockHomepageKnowhowFilterRepository.Setup(x => x.DeleteByFilterId(It.IsAny<long>(), It.IsAny<int>())).Verifiable();
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.DeleteFilter(homepageKnowhowFilterRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
            Assert.IsNotNull(expectedApplicationUsageLog);
            Assert.IsNotNull(expectedApplicationUsageLog.ElementAt(0).EventId);
            Assert.AreEqual(EventType.PhpRemoveItem, expectedApplicationUsageLog.ElementAt(0).EventId);
            _mockHomepageKnowhowFilterRepository.Verify(x => x.DeleteByFilterId(It.IsAny<long>(), It.IsAny<int>()), Times.Once);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user click and visit the knowhow filter from homepage knowhow widget but passes null as argument.
        /// Expectation: Result should not be null and returns false.
        /// </summary>
        [TestMethod]
        public void UpdateVisitedDateNullTest()
        {
            //Act
            var actual = _target.UpdateVisitedDate(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
            _mockHomepageKnowhowFilterRepository.Verify(x => x.UpdateVisitedDate(It.IsAny<int>(), It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user click and visit the knowhow filter from homepage knowhow widget.
        /// Expectation: Result should not be null and returns true.
        /// </summary>
        [TestMethod]
        public void UpdateVisitedDateTest()
        {
            //Arrange
            var homepageKnowhowFilterRequest = HomepageKnowhowFilterRequest;
            homepageKnowhowFilterRequest.FilterId = 14;
            _mockHomepageKnowhowFilterRepository.Setup(x => x.UpdateVisitedDate(It.IsAny<int>(), It.IsAny<long>())).Verifiable();

            //Act
            var actual = _target.UpdateVisitedDate(homepageKnowhowFilterRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
            _mockHomepageKnowhowFilterRepository.Verify(x => x.UpdateVisitedDate(It.IsAny<int>(), It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user click on the preview of filter and total document count need to be shown in preview but passes null as argument.
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetTotalDocumentCountByFilterNullTest()
        {
            //Act
            var actual = _target.GetTotalDocumentCountByFilter(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user click on the preview of filter and total document count need to be shown in preview but passes invalid filter id.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetTotalDocumentCountByFilterWhenNoFilterFoundTest()
        {
            //Arrange
            var homepageKnowhowFilterRequest = HomepageKnowhowFilterRequest;
            homepageKnowhowFilterRequest.FilterId = 14;
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockHomepageKnowhowFilterRepository.Setup(x => x.GetFilter(It.IsAny<long>(), It.IsAny<int>())).Returns(null as HomepageKnowhowFilter);

            //Act
            var actual = _target.GetTotalDocumentCountByFilter(homepageKnowhowFilterRequest);

            //Arrange
            Assert.IsNull(actual);
            _mockHomepageKnowhowFilterRepository.Verify(x => x.GetFilter(It.IsAny<long>(), It.IsAny<int>()), Times.Once);
            _mockAccessCodeFilterProvider.Verify(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user click on the preview of filter and total document count need to be shown in preview.
        /// Expectation: Result should not be null and returns the total document count.
        /// </summary>
        [TestMethod]
        public void GetTotalDocumentCountByFilterTest()
        {
            //Arrange
            var homepageKnowhowFilterRequest = HomepageKnowhowFilterRequest;
            homepageKnowhowFilterRequest.FilterId = 14;
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockHomepageKnowhowFilterRepository.Setup(x => x.GetFilter(It.IsAny<long>(), It.IsAny<int>())).Returns(HomepageKnowhowFilter);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(AccessCode);
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(KnowhowFiltersCount);

            //Act
            var actual = _target.GetTotalDocumentCountByFilter(homepageKnowhowFilterRequest);

            //Arrange
            Assert.IsNotNull(actual);
            Assert.AreEqual(KnowhowFiltersCount.NumberFound, actual);
            _mockHomepageKnowhowFilterRepository.Verify(x => x.GetFilter(It.IsAny<long>(), It.IsAny<int>()), Times.Once);
            _mockAccessCodeFilterProvider.Verify(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user click on the preview of filter and total document count need to be shown in preview but gets zero company Id.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetTotalDocumentCountByFilterWithZeroCompanyIdTest()
        {
            //Arrange
            var homepageKnowhowFilterRequest = HomepageKnowhowFilterRequest;
            homepageKnowhowFilterRequest.FilterId = 14;
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(0);
            _mockHomepageKnowhowFilterRepository.Setup(x => x.GetFilter(It.IsAny<long>(), It.IsAny<int>())).Returns(HomepageKnowhowFilter);

            //Act
            var actual = _target.GetTotalDocumentCountByFilter(homepageKnowhowFilterRequest);

            //Arrange
            Assert.IsNull(actual);
        }

        #endregion

        #region Test data
        
        /// <summary>
        /// Gets the homepage knowhow filter content request.
        /// </summary>
        /// <value>
        /// The homepage knowhow filter content request.
        /// </value>
        private static HomepageKnowhowFilterRequest HomepageKnowhowFilterContentRequest
        {
            get
            {
                return new HomepageKnowhowFilterRequest
                {
                    Filter = "2|100_Intern|250_Bestanden|250_D",
                    FilterType = KnowhowFilterType.InternalContent
                };
            }
        }

        /// <summary>
        /// Gets the homepage knowhow filter request.
        /// </summary>
        /// <value>
        /// The homepage knowhow filter request.
        /// </value>
        private static HomepageKnowhowFilterRequest HomepageKnowhowFilterRequest
        {
            get
            {
                return new HomepageKnowhowFilterRequest
                {
                    UserId = 114754,
                    Filter = "2|100_Intern|250_Bestanden|250_D",
                    FilterType = KnowhowFilterType.InternalContent
                };
            }
        }
        
        /// <summary>
        /// Gets the homepage knowhow filter request.
        /// </summary>
        /// <value>
        /// The homepage knowhow filter request.
        /// </value>
        private static HomepageKnowhowFilterRequest HomepageKnowhowRequest
        {
            get
            {
                return new HomepageKnowhowFilterRequest
                {
                    UserId = 114754,
                    FilterType = null
                };
            }
        }

        /// <summary>
        /// Gets the homepage knowhow filters.
        /// </summary>
        /// <value>
        /// The homepage knowhow filters.
        /// </value>
        private static ICollection<HomepageKnowhowFilter> HomepageknowhowFilters
        {
            get
            {
                return new List<HomepageKnowhowFilter>
                {
                    new HomepageKnowhowFilter
                    {
                        Id = 1, Filter = "2|100_Intern|250_Bestanden|250_Pdf",FilterType = KnowhowFilterType.InternalContent
                    },
                    new HomepageKnowhowFilter
                    {
                        Id = 2, Filter = "2|100_Intern|250_Bestanden|250_D",FilterType = KnowhowFilterType.InternalContent
                    },
                    new HomepageKnowhowFilter
                    {
                        Id = 5, Filter = "1|100_Intern|250_Bestanden",FilterType = KnowhowFilterType.InternalContent
                    }
                };
            }
        }
        
        /// <summary>
        /// Homepages the knowhow filter.
        /// </summary>
        /// <returns></returns>
        private static HomepageKnowhowFilter HomepageKnowhowFilter
        {
            get
            {
                return new HomepageKnowhowFilter
                {
                    Id = 1,
                    Filter = "2|100_Intern|250_Bestanden|250_D",
                    DateVisited = new DateTime(2019, 02, 27),
                    DateAdded = new DateTime(2019, 02, 17)
                };
            }
        }

        /// <summary>
        /// Gets the knowhow filters.
        /// </summary>
        /// <value>
        /// The knowhow filters.
        /// </value>
        private static SolrResult KnowhowFilters => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 13,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Source_HF",
                        new JsonFacet
                        {
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket {Value = "1|100_Intern|250_Bestanden", Count = 5},
                                new JsonFacetBucket {Value = "1|100_Intern|250_Notities", Count = 8}
                            }
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the library catalog knowhow filters.
        /// </summary>
        /// <value>
        /// The library catalog knowhow filters.
        /// </value>
        private static SolrResult LibraryCatalogKnowhowFilters => new SolrResult
        {
            NumberFound = 35,
            JsonFacet = new JsonFacetResult
            {
                Count = 35,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Source_HF",
                        new JsonFacet
                        {
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket {Value = "1|100_Intern|250_LI Bibliotheekcatalogus", Count = 35}
                            }
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the access code.
        /// </summary>
        /// <value>
        /// The access code.
        /// </value>
        private static string AccessCode
        {
            get { return "AccessCode:(\"_FREE_\")"; }
        }

        /// <summary>
        /// Gets the knowhow filters count.
        /// </summary>
        /// <value>
        /// The knowhow filters count.
        /// </value>
        private static SolrResult KnowhowFiltersCount => new SolrResult
        {
            NumberFound = 10
        };

        /// <summary>
        /// Gets the application user detail.
        /// </summary>
        /// <value>
        /// The application user detail.
        /// </value>
        private static AppUserDTO AppUserDetail => new AppUserDTO { UserID = 1, FullName = "Test User", Email = "test.user@li.co.in", CompanyName = "test", CompID = 1 };

        #endregion
    }
}