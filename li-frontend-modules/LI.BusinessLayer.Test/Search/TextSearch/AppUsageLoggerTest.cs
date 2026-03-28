using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.User;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.TextSearch
{
    /// <summary>
    /// App usage logger test class.
    /// </summary>
    [TestClass]
    public class AppUsageLoggerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAppUsageLogger _target;

        /// <summary>
        /// The _mock recent search management
        /// </summary>
        private Mock<IRecentSearchManagement> _mockRecentSearchManagement;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<BusinessLayer.Logging.ILogger> _mockLog;

        /// <summary>
        /// The mock subsite information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock breadcrumb text generator
        /// </summary>
        private Mock<IBreadcrumbTextGenerator> _mockBreadcrumbTextGenerator;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockRecentSearchManagement = new Mock<IRecentSearchManagement>();
            _mockLog = new Mock<BusinessLayer.Logging.ILogger>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockBreadcrumbTextGenerator = new Mock<IBreadcrumbTextGenerator>();
            _target = new AppUsageLogger("LI", _mockRecentSearchManagement.Object, _mockLog.Object, _mockSubSiteInformation.Object, _mockBreadcrumbTextGenerator.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockBreadcrumbTextGenerator.SetupGet(x => x.Filters).Returns(new List<string>());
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
        /// Scenario: Test the log usage function when search action perform.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void LogUsageForSearchActionTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockRecentSearchManagement.Setup(x => x.InsertRecentSearch(It.IsAny<RecentSearch>(), It.IsAny<int>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _target.UserData = UserData;
            _target.UserId = 2;
            _target.SearchText = "*";
            _target.SearchAction = SearchAction.Search;
            _target.SearchType = SearchType.Basic;
            _target.NavigationFilters.Clear();
            _target.TotalResult = 2145;
            _target.ResponseTime = 1234;

            //Act
            _target.LogUsage();

            //Assert
            Assert.AreEqual(3, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.SearchText, expectedApplicationUsageLog[0].EventId);
            Assert.AreEqual(EventType.SearchData, expectedApplicationUsageLog[1].EventId);
            Assert.AreEqual(EventType.PerformSearch, expectedApplicationUsageLog[2].EventId);
            Assert.AreEqual("<AllSearchText><SearchText><Text><![CDATA[*]]></Text><TitleText></TitleText><NotText></NotText><AuthorText></AuthorText><Count>2145</Count></SearchText></AllSearchText>", expectedApplicationUsageLog[0].ChangesMade);
            Assert.AreEqual("<SearchOptions><SelectedOptions><SearchText>Y</SearchText></SelectedOptions></SearchOptions>", expectedApplicationUsageLog[1].ChangesMade);
            Assert.AreEqual(null, expectedApplicationUsageLog[2].ChangesMade);
            
        }

        /// <summary>
        /// Scenario: Test LogUsage for advance search.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void LogUsageForAdvanceSearchTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockRecentSearchManagement.Setup(x => x.InsertRecentSearch(It.IsAny<RecentSearch>(), It.IsAny<int>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _target.UserData = UserData;
            _target.UserId = 2;
            _target.SearchText = "*";
            _target.SearchAction = SearchAction.Search;
            _target.SearchType = SearchType.Comprehensive;
            _target.NavigationFilters.Clear();
            _target.TotalResult = 2145;
            _target.ResponseTime = 1234;
            _target.AdvanceSearch = new AdvanceSearch
            {
                TitleSearchText = "recht",
                AuthorSearchText = "van",
                NotSearchText = "auto",
                IsBooleanWildcardSearch = true,
                QueryOperator = "OR",
                DateFilterField = AdvanceSearchDateFilter.PublicationDate,
                DateFilterStartValue = new DateTime(2017, 4, 1, 0, 0, 0, DateTimeKind.Unspecified)
            };

            //Act
            _target.LogUsage();

            //Assert
            Assert.AreEqual(3, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.SearchText, expectedApplicationUsageLog[0].EventId);
            Assert.AreEqual("<AllSearchText><SearchText><Text><![CDATA[*]]></Text><TitleText><![CDATA[recht]]></TitleText><NotText><![CDATA[auto]]></NotText><AuthorText><![CDATA[van]]></AuthorText><Count>2145</Count></SearchText></AllSearchText>", expectedApplicationUsageLog[0].ChangesMade);
            Assert.AreEqual(EventType.SearchData, expectedApplicationUsageLog[1].EventId);
            Assert.AreEqual("<SearchOptions><SelectedOptions><SearchText>Y</SearchText><TitleText>Y</TitleText><AuthorText>Y</AuthorText><NotText>Y</NotText><AdvanceFilter></AdvanceFilter><Extended>Y</Extended><Thesaurus>BOOLEAN_WILDCARD</Thesaurus><PublicationDate>Y</PublicationDate></SelectedOptions></SearchOptions>", expectedApplicationUsageLog[1].ChangesMade);
        }

        /// <summary>
        /// Scenario: Test LogUsage for advance search with EnactmentDate.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void LogUsageForAdvanceSearchWithEnactmentDateTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockRecentSearchManagement.Setup(x => x.InsertRecentSearch(It.IsAny<RecentSearch>(), It.IsAny<int>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _target.UserData = UserData;
            _target.UserId = 2;
            _target.SearchText = "*";
            _target.SearchAction = SearchAction.Search;
            _target.SearchType = SearchType.Comprehensive;
            _target.NavigationFilters.Clear();
            _target.TotalResult = 2145;
            _target.ResponseTime = 1234;
            _target.AdvanceSearch = new AdvanceSearch
            {
                NotSearchText = "auto",
                DateFilterField = AdvanceSearchDateFilter.EnactmentDate,
                DateFilterEndValue = new DateTime(2017, 4, 1, 0, 0, 0, DateTimeKind.Unspecified)
            };

            //Act
            _target.LogUsage();

            //Assert
            Assert.AreEqual(3, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.SearchText, expectedApplicationUsageLog[0].EventId);
            Assert.AreEqual("<AllSearchText><SearchText><Text><![CDATA[*]]></Text><TitleText></TitleText><NotText><![CDATA[auto]]></NotText><AuthorText></AuthorText><Count>2145</Count></SearchText></AllSearchText>", expectedApplicationUsageLog[0].ChangesMade);
            Assert.AreEqual(EventType.SearchData, expectedApplicationUsageLog[1].EventId);
            Assert.AreEqual("<SearchOptions><SelectedOptions><SearchText>Y</SearchText><TitleText></TitleText><AuthorText></AuthorText><NotText>Y</NotText><AdvanceFilter></AdvanceFilter><Extended></Extended><Thesaurus>MET_THESAURUS</Thesaurus><EnactmentDate>Y</EnactmentDate></SelectedOptions></SearchOptions>", expectedApplicationUsageLog[1].ChangesMade);
        }

        /// <summary>
        /// Scenario: Test LogUsage for advance search with DateAdded.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void LogUsageForAdvanceSearchWithDateAddedTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockRecentSearchManagement.Setup(x => x.InsertRecentSearch(It.IsAny<RecentSearch>(), It.IsAny<int>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _target.UserData = UserData;
            _target.UserId = 2;
            _target.SearchText = "*";
            _target.SearchAction = SearchAction.Search;
            _target.SearchType = SearchType.Comprehensive;
            _target.NavigationFilters.Clear();
            _target.TotalResult = 2145;
            _target.ResponseTime = 1234;
            _target.AdvanceSearch = new AdvanceSearch
            {
                TitleSearchText = "recht",
                DateFilterField = AdvanceSearchDateFilter.DateAdded,
                DateFilterStartValue = new DateTime(2017, 4, 1, 0, 0, 0, DateTimeKind.Unspecified)
            };

            //Act
            _target.LogUsage();

            //Assert
            Assert.AreEqual(3, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.SearchText, expectedApplicationUsageLog[0].EventId);
            Assert.AreEqual("<AllSearchText><SearchText><Text><![CDATA[*]]></Text><TitleText><![CDATA[recht]]></TitleText><NotText></NotText><AuthorText></AuthorText><Count>2145</Count></SearchText></AllSearchText>", expectedApplicationUsageLog[0].ChangesMade);
            Assert.AreEqual(EventType.SearchData, expectedApplicationUsageLog[1].EventId);
            Assert.AreEqual("<SearchOptions><SelectedOptions><SearchText>Y</SearchText><TitleText>Y</TitleText><AuthorText></AuthorText><NotText></NotText><AdvanceFilter></AdvanceFilter><Extended></Extended><Thesaurus>MET_THESAURUS</Thesaurus><DatumToegevoegdAanLI>Y</DatumToegevoegdAanLI></SelectedOptions></SearchOptions>", expectedApplicationUsageLog[1].ChangesMade);
        }

        /// <summary>
        /// Scenario: Test the log usage function when perform search from result action perform.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void LogUsageForPerformSearchFromResultPageActionTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockRecentSearchManagement.Setup(x => x.InsertRecentSearch(It.IsAny<RecentSearch>(), It.IsAny<int>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _target.UserData = UserData;
            _target.UserId = 2;
            _target.SearchText = "abc";
            _target.SearchAction = SearchAction.PerformSearchFromResultPage;
            _target.SearchType = SearchType.Basic;
            _target.NavigationFilters.Clear();
            _target.TotalResult = 2145;
            _target.ResponseTime = 1234;

            //Act
            _target.LogUsage();

            //Assert
            Assert.AreEqual(3, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.SearchTextModified, expectedApplicationUsageLog[0].EventId);
            Assert.AreEqual("<AllSearchText><SearchText><Text><![CDATA[abc]]></Text><TitleText></TitleText><NotText></NotText><AuthorText></AuthorText><Count>2145</Count></SearchText></AllSearchText>", expectedApplicationUsageLog[0].ChangesMade);
        }

        /// <summary>
        /// Scenario: Test the log usage function when perform search from result action.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void LogUsageForPerformSearchFromResultPageParliamentHistoryActionTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockRecentSearchManagement.Setup(x => x.InsertRecentSearch(It.IsAny<RecentSearch>(), It.IsAny<int>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _target.UserData = UserData;
            _target.UserId = 2;
            _target.SearchText = "abc";
            _target.SearchType = SearchType.ParliamentHistory;
            _target.SearchAction = SearchAction.PerformSearchFromResultPage;
            _target.NavigationFilters.Clear();
            _target.TotalResult = 2145;
            _target.ResponseTime = 1234;

            //Act
            _target.LogUsage();

            //Assert
            Assert.AreEqual(3, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.SearchTextModified, expectedApplicationUsageLog[0].EventId);
            Assert.AreEqual(EventType.SearchData, expectedApplicationUsageLog[1].EventId);
            Assert.AreEqual(EventType.PerformSearch, expectedApplicationUsageLog[2].EventId);
        }

        /// <summary>
        /// Scenario: Test the log usage function when simple navigation action perform.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void LogUsageForSimpleNavigationActionTest()
        {
            //Arrange 
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockRecentSearchManagement.Setup(x => x.InsertRecentSearch(It.IsAny<RecentSearch>(), It.IsAny<int>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockBreadcrumbTextGenerator.Setup(x => x.GetBreadcrumbText()).Returns("Nederland/Rechtspraak");
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _target.UserData = UserData;
            _target.UserId = 5;
            _target.SearchText = "*";
            _target.SearchAction = SearchAction.SimpleNavigation;
            _target.SearchType = SearchType.Basic;
            _target.NavigationFilters.Clear();
            _target.NavigationFilters.AddRange(NavigationFilters);
            _target.TotalResult = 3000;
            _target.ResponseTime = 1234;

            //Act
            _target.LogUsage();

            //Assert
            Assert.AreEqual(2, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.SearchData, expectedApplicationUsageLog[0].EventId);
            Assert.AreEqual((int)LoggingSearchType.RefineSearchAfterBasicSearch, expectedApplicationUsageLog[0].SearchTypeId);
            Assert.AreEqual("Nederland/Rechtspraak", expectedApplicationUsageLog[0].ChangesMade);
            
        }

        /// <summary>
        /// Scenario: Test the log usage function when advance navigation action perform.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void LogUsageForAdvanceNavigationActionTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockRecentSearchManagement.Setup(x => x.InsertRecentSearch(It.IsAny<RecentSearch>(), It.IsAny<int>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockBreadcrumbTextGenerator.Setup(x => x.GetBreadcrumbText()).Returns("Nederland/Rechtspraak");
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _target.UserData = UserData;
            _target.UserId = 5;
            _target.SearchText = "abc";
            _target.SearchAction = SearchAction.AdvanceNavigation;
            _target.SearchType = SearchType.Basic;
            _target.NavigationFilters.Clear();
            _target.NavigationFilters.AddRange(NavigationFilters);
            _target.TotalResult = 3000;
            _target.ResponseTime = 1234;

            //Act
            _target.LogUsage();

            //Assert
            Assert.AreEqual(2, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.SearchData, expectedApplicationUsageLog[0].EventId);
            Assert.AreEqual((int)LoggingSearchType.RefineSearchAfterTextSearchAdvanced, expectedApplicationUsageLog[0].SearchTypeId);
            Assert.AreEqual("Nederland/Rechtspraak", expectedApplicationUsageLog[0].ChangesMade);
        }

        /// <summary>
        /// Scenario: Test the log usage function when remove navigation action perform.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void LogUsageForRemoveNavigationActionTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockRecentSearchManagement.Setup(x => x.InsertRecentSearch(It.IsAny<RecentSearch>(), It.IsAny<int>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockBreadcrumbTextGenerator.Setup(x => x.GetBreadcrumbText()).Returns("Nederland/Rechtspraak");
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _target.UserData = UserData;
            _target.UserId = 5;
            _target.SearchText = "abc";
            _target.SearchAction = SearchAction.RemoveNavigation;
            _target.SearchType = SearchType.Basic;
            _target.NavigationFilters.Clear();
            _target.NavigationFilters.AddRange(NavigationFilters);
            _target.TotalResult = 3000;
            _target.ResponseTime = 1234;

            //Act
            _target.LogUsage();

            //Assert
            Assert.AreEqual(2, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.SearchData, expectedApplicationUsageLog[0].EventId);
            Assert.AreEqual((int)LoggingSearchType.RefineSearchAfterBasicSearch, expectedApplicationUsageLog[0].SearchTypeId);
            Assert.AreEqual("Nederland/Rechtspraak", expectedApplicationUsageLog[0].ChangesMade);
        }

        /// <summary>
        /// Scenario: Test the log usage function when search action perform from API.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void LogUsageForSearchActionFromApiTest()
        {
            //Arrange
            var actualApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockRecentSearchManagement.Setup(x => x.InsertRecentSearch(It.IsAny<RecentSearch>(), It.IsAny<int>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { actualApplicationUsageLog.Add(logData); });
            _target.UserData = UserData;
            _target.UserId = 2;
            _target.SearchText = "*";
            _target.SearchAction = SearchAction.Search;
            _target.SearchType = SearchType.Basic;
            _target.ApplicationName = Application.Api;
            _target.NavigationFilters.Clear();
            _target.TotalResult = 2145;
            _target.ResponseTime = 1234;

            //Act
            _target.LogUsage();

            //Assert
            Assert.AreEqual(2, actualApplicationUsageLog.Count);
            Assert.AreEqual(EventType.SearchTextFromApi, actualApplicationUsageLog.FirstOrDefault()?.EventId);
            Assert.AreEqual(EventType.SearchDataFromApi, actualApplicationUsageLog.LastOrDefault()?.EventId);
            Assert.AreEqual("<AllSearchText><SearchText><Text><![CDATA[*]]></Text><TitleText></TitleText><NotText></NotText><AuthorText></AuthorText><Count>2145</Count></SearchText></AllSearchText>", actualApplicationUsageLog.FirstOrDefault()?.ChangesMade);
            Assert.AreEqual("<SearchOptions><SelectedOptions><SearchText>Y</SearchText></SelectedOptions></SearchOptions>", actualApplicationUsageLog.LastOrDefault()?.ChangesMade);
        }

        /// <summary>
        /// Scenario: Test the log usage function when search action perform from API.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void LogUsageForSearchActionFromApiWithAllowSearchTextLoggingTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockRecentSearchManagement.Setup(x => x.InsertRecentSearch(It.IsAny<RecentSearch>(), It.IsAny<int>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _target.UserData = UserData;
            _target.UserId = 2;
            _target.SearchText = "*";
            _target.SearchAction = SearchAction.Search;
            _target.SearchType = SearchType.Basic;
            _target.ApplicationName = Application.Api;
            _target.NavigationFilters.Clear();
            _target.TotalResult = 2145;
            _target.ResponseTime = 1234;

            //Act
            _target.LogUsage();

            //Assert
            Assert.AreEqual(2, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.SearchTextFromApi, expectedApplicationUsageLog[0].EventId);
            Assert.AreEqual(EventType.SearchDataFromApi, expectedApplicationUsageLog[1].EventId);
            Assert.AreEqual("<AllSearchText><SearchText><Text><![CDATA[*]]></Text><TitleText></TitleText><NotText></NotText><AuthorText></AuthorText><Count>2145</Count></SearchText></AllSearchText>", expectedApplicationUsageLog[0].ChangesMade);
        }

        /// <summary>
        /// Scenario: Test the log usage function when simple navigation action perform from Api.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void LogUsageForSimpleNavigationActionFromApiTest()
        {
            //Arrange 
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockRecentSearchManagement.Setup(x => x.InsertRecentSearch(It.IsAny<RecentSearch>(), It.IsAny<int>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockBreadcrumbTextGenerator.Setup(x => x.GetBreadcrumbText()).Returns("Nederland/Rechtspraak");
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _target.UserData = UserData;
            _target.UserId = 5;
            _target.SearchText = "*";
            _target.SearchAction = SearchAction.SimpleNavigation;
            _target.SearchType = SearchType.Basic;
            _target.ApplicationName = Application.Api;
            _target.NavigationFilters.Clear();
            _target.NavigationFilters.AddRange(NavigationFilters);
            _target.TotalResult = 3000;
            _target.ResponseTime = 1234;

            //Act
            _target.LogUsage();

            //Assert
            Assert.AreEqual(1, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.SearchDataFromApi, expectedApplicationUsageLog[0].EventId);
            Assert.AreEqual((int)LoggingSearchType.RefineSearchAfterBasicSearch, expectedApplicationUsageLog[0].SearchTypeId);
            Assert.AreEqual("Nederland/Rechtspraak", expectedApplicationUsageLog[0].ChangesMade);
        }

        /// <summary>
        /// Scenario: Test the log usage function when perform search action.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void LogUsageForSearchActionAndParliamentHistorySearchTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockRecentSearchManagement.Setup(x => x.InsertRecentSearch(It.IsAny<RecentSearch>(), It.IsAny<int>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _target.UserData = UserData;
            _target.UserId = 2;
            _target.SearchText = "abc";
            _target.SearchType = SearchType.ParliamentHistory;
            _target.SearchAction = SearchAction.Search;
            _target.NavigationFilters.Clear();
            _target.TotalResult = 2145;
            _target.ResponseTime = 1234;
            _target.DocumentId = "5435352";
            _target.SpecialFeatureName = SpecialFeatureLinkType.LawHistory;

            //Act
            _target.LogUsage();

            //Assert
            Assert.AreEqual(3, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.SearchText, expectedApplicationUsageLog[0].EventId);
            Assert.AreEqual(EventType.CrossReferenceQuery, expectedApplicationUsageLog[1].EventId);
            Assert.AreEqual("<SpecialFeatureSearch><DocumentId><![CDATA[5435352]]></DocumentId><SpecialFeatureName>LAW_HISTORY</SpecialFeatureName></SpecialFeatureSearch>", expectedApplicationUsageLog[1].ChangesMade);
            Assert.AreEqual(EventType.PerformSearch, expectedApplicationUsageLog[2].EventId);
        }

        /// <summary>
        /// Scenario: Test the log usage function when perform search action.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void LogUsageForSearchActionAndParliamentHistorySearchWithSpecialFeatureTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockRecentSearchManagement.Setup(x => x.InsertRecentSearch(It.IsAny<RecentSearch>(), It.IsAny<int>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _target.UserData = UserData;
            _target.UserId = 2;
            _target.SearchText = "abc";
            _target.SearchType = SearchType.ParliamentHistory;
            _target.SearchAction = SearchAction.Search;
            _target.NavigationFilters.Clear();
            _target.TotalResult = 2145;
            _target.ResponseTime = 1234;
            _target.DocumentId = "5435352";
            _target.SpecialFeatureName = "LAW_HISTORY";

            //Act
            _target.LogUsage();

            //Assert
            Assert.AreEqual(3, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.SearchText, expectedApplicationUsageLog[0].EventId);
            Assert.AreEqual(EventType.CrossReferenceQuery, expectedApplicationUsageLog[1].EventId);
            Assert.AreEqual("<SpecialFeatureSearch><DocumentId><![CDATA[5435352]]></DocumentId><SpecialFeatureName>LAW_HISTORY</SpecialFeatureName></SpecialFeatureSearch>", expectedApplicationUsageLog[1].ChangesMade);
            Assert.AreEqual(EventType.PerformSearch, expectedApplicationUsageLog[2].EventId);
        }

        /// <summary>
        /// Scenario: Test the log usage function when cross reference search performed with search text via search endpoint.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void LogUsageWhenCrossReferenceSearchPerformedViaApiTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockRecentSearchManagement.Setup(x => x.InsertRecentSearch(It.IsAny<RecentSearch>(), It.IsAny<int>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _target.UserData = UserData;
            _target.UserId = 2;
            _target.SearchText = "abc";
            _target.SearchType = SearchType.ParliamentHistory;
            _target.SearchAction = SearchAction.Search;
            _target.NavigationFilters.Clear();
            _target.TotalResult = 2145;
            _target.ResponseTime = 1234;
            _target.DocumentId = "5435352";
            _target.SpecialFeatureName = "LAW_HISTORY";
            _target.ApplicationName = Application.Api;

            //Act
            _target.LogUsage();

            //Assert
            Assert.AreEqual(2, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.SearchTextFromApi, expectedApplicationUsageLog[0].EventId);
            Assert.AreEqual(EventType.SearchDataFromApi, expectedApplicationUsageLog[1].EventId);
            Assert.AreEqual((int)LoggingSearchType.SearchInCrossReference, expectedApplicationUsageLog[1].SearchTypeId);
        }

        /// <summary>
        /// Scenario: Test the log usage function when perform search action.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bron")]
        [TestMethod]
        public void LogUsageForSearchActionAndDocumentBrowserWithBronSearchTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockRecentSearchManagement.Setup(x => x.InsertRecentSearch(It.IsAny<RecentSearch>(), It.IsAny<int>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _target.UserData = UserData;
            _target.UserId = 2;
            _target.SearchType = SearchType.DocumentBrowserWithBron;
            _target.SearchAction = SearchAction.Search;
            _target.NavigationFilters.Clear();
            _target.TotalResult = 2145;
            _target.ResponseTime = 1234;

            //Act
            _target.LogUsage();

            //Assert
            Assert.AreEqual(2, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.OpenDocumentBrowserWithSourceSelection, expectedApplicationUsageLog[0].EventId);
            Assert.AreEqual(EventType.PerformSearch, expectedApplicationUsageLog[1].EventId);
        }

        /// <summary>
        /// Scenario: Test LogResponse method.
        /// Expectation: Result should be same as expected. 
        /// </summary>
        [TestMethod]
        public void LogResponseTest()
        {
            //Arrange
            ApplicationUsageLog applicationUsageLog = null;
            var searchRequestId = Guid.NewGuid().ToString();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { applicationUsageLog = logData; });
            _target.UserData = UserData;
            _target.UserId = 2;
            _target.SearchRequestId = searchRequestId;
            var result = new SolrResult
            {
                NumberFound = 2,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "739454")
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "734949")
                        }
                    }
                }
            };

            //Act
            _target.LogResponse(result);

            //Assert
            Assert.IsNotNull(applicationUsageLog);
            Assert.AreEqual(EventType.SearchResponse, applicationUsageLog.EventId);
            Assert.AreEqual(searchRequestId, applicationUsageLog.RunId);
            Assert.AreEqual("739454 734949", applicationUsageLog.DocumentIds);
        }

        /// <summary>
        /// Scenario: Test LogResponse method with null response header.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void LogResponseWithNullTest()
        {
            //Arrange
            ApplicationUsageLog applicationUsageLog = null;
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { applicationUsageLog = logData; });
            _target.UserData = UserData;
            _target.UserId = 2;
            
            //Act
            _target.LogResponse(null);

            //Assert
            Assert.IsNull(applicationUsageLog);
        }

        /// <summary>
        /// Scenario: Test LogUsage for query assistant search.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void LogUsageForQueryAssistantSearchTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _target.UserData = UserData;
            _target.UserId = 2;
            _target.SearchText = "(\"recht\" OR \"auto\")";
            _target.SearchAction = SearchAction.Search;
            _target.SearchType = SearchType.QueryAssistantSearch;
            _target.NavigationFilters.Clear();
            _target.TotalResult = 2145;
            _target.ResponseTime = 1234;
            _target.SearchRequestId = "7c8b365e-85c4-41aa-8991-38208f671e54";
            _target.LawAreas.AddRange(new[] { "Burgerlijk recht", "Verbintenissenrecht" });

            //Act
            _target.LogUsage();

            //Assert
            Assert.AreEqual(3, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.SearchText, expectedApplicationUsageLog[0].EventId);
            Assert.AreEqual("<AllSearchText><SearchText><Text><![CDATA[(\"recht\" OR \"auto\")]]></Text><TitleText></TitleText><NotText></NotText><AuthorText></AuthorText><Count>2145</Count></SearchText></AllSearchText>", expectedApplicationUsageLog[0].ChangesMade);
            Assert.AreEqual(EventType.SearchData, expectedApplicationUsageLog[1].EventId);
            Assert.AreEqual((int?)LoggingSearchType.QueryAssistantSearch, expectedApplicationUsageLog[1].SearchTypeId);
            Assert.AreEqual("<SearchOptions><SelectedOptions><SearchText>Y</SearchText></SelectedOptions></SearchOptions>", expectedApplicationUsageLog[1].ChangesMade);
        }

        /// <summary>
        /// Scenario: Test LogUsage for parallel precedents search.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void LogUsageForParallelPrecedentsSearchTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _target.UserData = UserData;
            _target.UserId = 2;
            _target.SearchAction = SearchAction.Search;
            _target.SearchType = SearchType.Basic;
            _target.NavigationFilters.Clear();
            _target.TotalResult = 2145;
            _target.ResponseTime = 1234;
            _target.SearchRequestId = "7c8b365e-85c4-41aa-8991-38208f671e54";
            _target.SimilarCaseSearch = new SimilarCaseSearch { SourceDocumentId = "453462" };
            _target.SimilarCaseSearch.ChunkIds.Add("134242411414");

            //Act
            _target.LogUsage();

            //Assert
            Assert.AreEqual(3, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.SearchText, expectedApplicationUsageLog[0].EventId);
            Assert.AreEqual(EventType.SearchData, expectedApplicationUsageLog[1].EventId);
            Assert.AreEqual((int?)LoggingSearchType.ParallelPrecedentsSearch, expectedApplicationUsageLog[1].SearchTypeId);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the user data.
        /// </summary>
        /// <value>
        /// The user data.
        /// </value>
        private static AppUserDTO UserData => new AppUserDTO
        {
            CompID = 1,
            Department = "had",
            FunctionArea = "as"
        };

        /// <summary>
        /// Gets the navigation filters.
        /// </summary>
        /// <value>
        /// The navigation filters.
        /// </value>
        private static ICollection<string> NavigationFilters => new List<string>
        {
            "Nederland/Rechtspraak", "Bestuursrecht"
        };

        #endregion
    }
}
