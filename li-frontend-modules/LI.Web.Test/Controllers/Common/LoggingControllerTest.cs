using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Logging;
using LI.ServiceProxy.Content;
using LI.Web.Controllers.Common;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Logging;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel.Logging;
using LI.Web.ViewModel.Logging.SearchSession;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Common
{
    /// <summary>
    /// Logging controller test class.
    /// </summary>
    [TestClass]
    public class LoggingControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private LoggingController _target;

        /// <summary>
        /// The mock website tour service proxy
        /// </summary>
        private IWebsiteTourServiceProxy _mockWebsiteTourServiceProxy;

        /// <summary>
        /// The mock search session log
        /// </summary>
        private ISearchSessionLog _mockSearchSessionLog;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockWebsiteTourServiceProxy = MockRepository.GenerateMock<IWebsiteTourServiceProxy>();
            _mockSearchSessionLog = MockRepository.GenerateMock<ISearchSessionLog>();
            _target = new LoggingController
            {
                LoggingService = MockLoggingServiceProxy,
                WebsiteTourService = _mockWebsiteTourServiceProxy,
                SearchSessionLog = _mockSearchSessionLog,
                NpsFeedbackCampaignManager = MockNpsFeedbackCampaignManager
            };
            InitializeController(_target);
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
        /// Scenario: Test LogStartTour method
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void LogStartTourTest()
        {
            //Arrange
            const string tourCode = WebsiteTourCode.MainPage;
            _mockWebsiteTourServiceProxy.Expect(x => x.StartWebsiteTour(new WebsiteTourVisitRequest())).IgnoreArguments();

            //Act
            var actual = _target.LogStartTour(tourCode) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test LogStartTour method with null code
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogStartTourWithNullCodeTest()
        {
            //Arrange
            _mockWebsiteTourServiceProxy.Expect(x => x.StartWebsiteTour(new WebsiteTourVisitRequest())).IgnoreArguments();

            //Act
            var actual = _target.LogStartTour(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test LogCompleteTour method
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void LogCompleteTourTest()
        {
            //Arrange
            const string tourCode = WebsiteTourCode.MainPage;
            _mockWebsiteTourServiceProxy.Expect(x => x.CompleteWebsiteTour(new WebsiteTourVisitRequest())).IgnoreArguments();

            //Act
            var actual = _target.LogCompleteTour(tourCode) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test LogCompleteTour method with null code
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogCompleteTourWithNullCodeTest()
        {
            //Arrange
            _mockWebsiteTourServiceProxy.Expect(x => x.CompleteWebsiteTour(new WebsiteTourVisitRequest())).IgnoreArguments();

            //Act
            var actual = _target.LogCompleteTour(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test SetTourReminder method
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void SetTourReminderTest()
        {
            //Arrange
            const string tourCode = WebsiteTourCode.MainPage;
            const bool remindMe = true;
            _mockWebsiteTourServiceProxy.Expect(x => x.SetTourReminder(new WebsiteTourVisitRequest())).IgnoreArguments();

            //Act
            var actual = _target.SetTourReminder(tourCode, remindMe) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test SetTourReminder method with null code
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void SetTourReminderWithNullCodeTest()
        {
            //Arrange
            _mockWebsiteTourServiceProxy.Expect(x => x.SetTourReminder(new WebsiteTourVisitRequest())).IgnoreArguments();

            //Act
            var actual = _target.SetTourReminder(null, false) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse((bool)actual.Data);
        }


        /// <summary>
        /// Scenario: Test LogUsageForSearchQuery method for search query search session.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void LogForSearchQuerySearchSessionTest()
        {
            //Arrange
            _mockSearchSessionLog.Expect(x => x.LogUsageForSearchQuery(SearchQueryViewModel)).IgnoreArguments();
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LogUsageForSearchQuery(SearchQueryViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue((bool)actual.Data);
            _mockSearchSessionLog.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test LogUsageForSearchQuery method for search session with empty search session identifier test.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogForSearchSessionWithEmptySearchSessionIdTest()
        {
            //Arrange
            var searchQuery = SearchQueryViewModel;
            searchQuery.SearchSessionId = "";
            _mockSearchSessionLog.Expect(x => x.LogUsageForSearchQuery(searchQuery)).IgnoreArguments();
            SessionManager.UserId = 1;


            //Act
            var actual = _target.LogUsageForSearchQuery(searchQuery) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test LogUsageForSearchQuery method for search session with empty search text test.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogForSearchSessionWithEmptySearchTextTest()
        {
            //Arrange
            var searchQuery = SearchQueryViewModel;
            searchQuery.SearchText = "";
            _mockSearchSessionLog.Expect(x => x.LogUsageForSearchQuery(searchQuery)).IgnoreArguments();
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LogUsageForSearchQuery(searchQuery) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test LogUsageForPagination method for pagination search session.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void LogForPaginationSearchSessionTest()
        {
            //Arrange
            _mockSearchSessionLog.Expect(x => x.LogUsageForPagination(PaginationViewModel)).IgnoreArguments();
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LogUsageForPagination(PaginationViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue((bool)actual.Data);
            _mockSearchSessionLog.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test LogUsageForPagination method for pagination search session with empty search session identifier test.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogForPaginationWithEmptySearchSessionIdTest()
        {
            //Arrange
            var paginationViewModel = PaginationViewModel;
            paginationViewModel.SearchSessionId = "";
            _mockSearchSessionLog.Expect(x => x.LogUsageForPagination(paginationViewModel)).IgnoreArguments();
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LogUsageForPagination(paginationViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test LogUsageForClick method for click on document search session.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void LogForClickSearchSessionTest()
        {
            //Arrange
            _mockSearchSessionLog.Expect(x => x.LogUsageForClick(ClickViewModel)).IgnoreArguments();
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LogUsageForClick(ClickViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue((bool)actual.Data);
            _mockSearchSessionLog.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test LogUsageForClick method for click on document search session with empty search session identifier test.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogForClickWithEmptySearchSessionIdTest()
        {
            //Arrange
            var clickViewModel = ClickViewModel;
            clickViewModel.SearchSessionId = "";
            _mockSearchSessionLog.Expect(x => x.LogUsageForClick(clickViewModel)).IgnoreArguments();
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LogUsageForClick(clickViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test LogUsageForClickDwellStart method for click dwell start search session.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void LogForClickDwellStartSearchSessionTest()
        {
            //Arrange
            _mockSearchSessionLog.Expect(x => x.LogUsageForClickDwellStart(ClickDwellStartViewModel)).IgnoreArguments();
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LogUsageForClickDwellStart(ClickDwellStartViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue((bool)actual.Data);
            _mockSearchSessionLog.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test LogUsageForClickDwellStart method for click dwell start search session with empty search session identifier test.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogForClickDwellStartWithEmptySearchSessionIdTest()
        {
            //Arrange
            var clickDwellStartViewModel = ClickDwellStartViewModel;
            clickDwellStartViewModel.SearchSessionId = "";
            _mockSearchSessionLog.Expect(x => x.LogUsageForClickDwellStart(clickDwellStartViewModel)).IgnoreArguments();
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LogUsageForClickDwellStart(clickDwellStartViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test LogUsageForClickDwellEnd method for click dwell end search session.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void LogForClickDwellEndSearchSessionTest()
        {
            //Arrange
            _mockSearchSessionLog.Expect(x => x.LogUsageForClickDwellEnd(ClickDwellEndViewModel)).IgnoreArguments();
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LogUsageForClickDwellEnd(ClickDwellEndViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue((bool)actual.Data);
            _mockSearchSessionLog.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test LogUsageForClickDwellEnd method for click dwell end search session with empty search session identifier test.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogForClickDwellEndWithEmptySearchSessionIdTest()
        {
            //Arrange
            var clickDwellEndViewModel = ClickDwellEndViewModel;
            clickDwellEndViewModel.SearchSessionId = "";
            _mockSearchSessionLog.Expect(x => x.LogUsageForClickDwellEnd(clickDwellEndViewModel)).IgnoreArguments();
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LogUsageForClickDwellEnd(clickDwellEndViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test LogUsageForFilter method for filter search session.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void LogForFilterSearchSessionTest()
        {
            //Arrange
            _mockSearchSessionLog.Expect(x => x.LogUsageForFilter(FilterViewModel)).IgnoreArguments();
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LogUsageForFilter(FilterViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue((bool)actual.Data);
            _mockSearchSessionLog.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test LogUsageForFilter method for filter search session with empty search session identifier test.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogForFilterWithEmptySearchSessionIdTest()
        {
            //Arrange
            var filterViewModel = FilterViewModel;
            filterViewModel.SearchSessionId = "";
            _mockSearchSessionLog.Expect(x => x.LogUsageForFilter(filterViewModel)).IgnoreArguments();
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LogUsageForFilter(filterViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test LogUsageForQueryReformulation method for query reformulation search session.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void LogForQueryReformulationSearchSessionTest()
        {
            //Arrange
            _mockSearchSessionLog.Expect(x => x.LogUsageForQueryReformulation(QueryReformulationViewModel, "1544a139-c773-4d65-9630-20b1ef7c67d5")).Return(true).IgnoreArguments();
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LogUsageForQueryReformulation(QueryReformulationViewModel, "1544a139-c773-4d65-9630-20b1ef7c67d5") as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue((bool)actual.Data);
            _mockSearchSessionLog.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test LogUsageForQueryReformulation method for query reformulation search session with empty search session identifier test.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogForQueryReformulationWithEmptySearchSessionIdTest()
        {
            //Arrange
            var queryReformulationViewModel = QueryReformulationViewModel;
            queryReformulationViewModel.SearchSessionId = "";
            _mockSearchSessionLog.Expect(x => x.LogUsageForQueryReformulation(queryReformulationViewModel, "1544a139-c773-4d65-9630-20b1ef7c67d5")).IgnoreArguments();
            SessionManager.UserId = 1;


            //Act
            var actual = _target.LogUsageForQueryReformulation(queryReformulationViewModel, "1544a139-c773-4d65-9630-20b1ef7c67d5") as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test LogUsageForQueryReformulation method for query reformulation search session with empty search text test.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogForQueryReformulationWithEmptySearchTextTest()
        {
            //Arrange
            var queryReformulationViewModel = QueryReformulationViewModel;
            queryReformulationViewModel.SearchText = "";
            _mockSearchSessionLog.Expect(x => x.LogUsageForQueryReformulation(queryReformulationViewModel, "1544a139-c773-4d65-9630-20b1ef7c67d5")).IgnoreArguments();
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LogUsageForQueryReformulation(queryReformulationViewModel, "1544a139-c773-4d65-9630-20b1ef7c67d5") as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test method when request is null.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogUsageForInterestingTermWithNullRequestTest()
        {
            //Act
            var actual = _target.LogUsageForInterestingTerm(null) as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method when request has invalid document identifier.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogUsageForInterestingTermWhenRequestHasEmptySearchTextTest()
        {
            var request = new InterestingTermUsageLogViewModel { DocumentId = string.Empty };

            //Act
            var actual = _target.LogUsageForInterestingTerm(request) as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method when request has invalid search text value.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogUsageForInterestingTermWhenRequestHasInvalidSearchTextTest()
        {
            var request = new InterestingTermUsageLogViewModel { DocumentId = "10000001", SearchType = Web.Core.General.WebConstants.SearchType.BasicSearch, SearchText = string.Empty, DocumentPosition = 1, ChangesMade = "nl" };

            //Act
            var actual = _target.LogUsageForInterestingTerm(request) as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method when request has invalid changes made text value.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogUsageForInterestingTermWhenRequestHasInvalidChangesMadeTest()
        {
            var request = new InterestingTermUsageLogViewModel { DocumentId = "10000001", SearchType = Web.Core.General.WebConstants.SearchType.BasicSearch, SearchText = "recht", DocumentPosition = 1, ChangesMade = string.Empty };

            //Act
            var actual = _target.LogUsageForInterestingTerm(request) as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method when more like this term use for regular search.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogUsageForInterestingTermWithSimpleSearchTest()
        {
            var request = new InterestingTermUsageLogViewModel { DocumentId = "10000001", SearchType = Web.Core.General.WebConstants.SearchType.BasicSearch, SearchText = "recht nl", DocumentPosition = 1, ChangesMade = "nl", SearchSessionId = "7409f391-43b5-4d0a-9408-fc56a4827d4a" };
            const long expectedSearchTypeId = LoggingSearchType.SimpleSearch;
            const string expectedSearchSessionId = "7409f391-43b5-4d0a-9408-fc56a4827d4a";
            long? actualSearchTypeId = null;
            string actualSearchSessionId = null;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).Callback(new Func<AppUsageLogRequest, bool>(logRequest =>
            {
                actualSearchTypeId = logRequest.SearchTypeId;
                actualSearchSessionId = logRequest.SearchSessionId;
                return true;
            }));
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LogUsageForInterestingTerm(request) as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
            Assert.AreEqual(expectedSearchTypeId, actualSearchTypeId);
            Assert.AreEqual(expectedSearchSessionId, actualSearchSessionId);
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method when more like this term use for comprehensive search.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogUsageForInterestingTermWithComprehensiveSearchTest()
        {
            var request = new InterestingTermUsageLogViewModel { DocumentId = "10000001", SearchType = Web.Core.General.WebConstants.SearchType.ComprehensiveSearch, SearchText = "recht nl", DocumentPosition = 1, ChangesMade = "nl" };
            const long expectedSearchTypeId = LoggingSearchType.ComprehensiveSearch;
            long? actualSearchTypeId = null;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).Callback(new Func<AppUsageLogRequest, bool>(logRequest => { actualSearchTypeId = logRequest.SearchTypeId; return true; }));
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LogUsageForInterestingTerm(request) as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
            Assert.AreEqual(expectedSearchTypeId, actualSearchTypeId);
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method when more like this term use for comprehensive search.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogUsageForInterestingTermWithDossierSearchTest()
        {
            var request = new InterestingTermUsageLogViewModel { DocumentId = "10000001", SearchType = Web.Core.General.WebConstants.SearchType.DossierSearch, SearchText = "recht nl", DocumentPosition = 1, ChangesMade = "nl" };
            const long expectedSearchTypeId = LoggingSearchType.SearchInDossier;
            long? actualSearchTypeId = null;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).Callback(new Func<AppUsageLogRequest, bool>(logRequest => { actualSearchTypeId = logRequest.SearchTypeId; return true; }));
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LogUsageForInterestingTerm(request) as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
            Assert.AreEqual(expectedSearchTypeId, actualSearchTypeId);
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method when more like this term use for parliament history search.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogUsageForInterestingTermWithParliamentHistorySearchTest()
        {
            var request = new InterestingTermUsageLogViewModel { DocumentId = "10000001", SearchType = Web.Core.General.WebConstants.SearchType.ParliamentHistorySearch, SearchText = "recht nl", DocumentPosition = 1, ChangesMade = "nl" };
            const long expectedSearchTypeId = LoggingSearchType.SearchInCrossReference;
            long? actualSearchTypeId = null;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).Callback(new Func<AppUsageLogRequest, bool>(logRequest => { actualSearchTypeId = logRequest.SearchTypeId; return true; }));
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LogUsageForInterestingTerm(request) as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
            Assert.AreEqual(expectedSearchTypeId, actualSearchTypeId);
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test LogUsageForQueryReformulation method for query reformulation search session with exising search session test.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogForQueryReformulationWithExistingSearchSessionTest()
        {
            //Arrange
            var queryReformulationViewModel = QueryReformulationViewModelWithExistingSearchSession;
            _mockSearchSessionLog.Expect(x => x.LogUsageForQueryReformulation(queryReformulationViewModel, "1544a139-c773-4d65-9630-20b1ef7c67d5")).Return(false).IgnoreArguments();
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LogUsageForQueryReformulation(queryReformulationViewModel, "1544a139-c773-4d65-9630-20b1ef7c67d5") as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test method when request is null.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogUsageForAutoCompleteWithNullRequestTest()
        {
            //Act
            var actual = _target.LogUsageForAutoComplete(null) as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method when request has empty searchtext.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogUsageForAutoCompleteWhenRequestHasEmptySearchTextTest()
        {
            //Arrange
            var request = new AutoCompleteUsageLogViewModel { AutoCompleteSearchText = string.Empty, AutoCompleteCategory = "Wet", AutoCompleteResultPosition = 2 };

            //Act
            var actual = _target.LogUsageForAutoComplete(request) as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method with the search text.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void LogUsageForAutoCompleteWithSearchTextTest()
        {
            //Arrange
            var request = new AutoCompleteUsageLogViewModel { AutoCompleteSearchText = "van pand", AutoCompleteCategory = "Wetsartikel", AutoCompleteResultPosition = 4, AutoCompletePreSearchText = "van" };
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 2;

            //Act
            var actual = _target.LogUsageForAutoComplete(request) as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method with the null category.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void LogUsageForAutoCompleteWithNullCategoryTest()
        {
            //Arrange
            var request = new AutoCompleteUsageLogViewModel { AutoCompleteSearchText = "van pand", AutoCompleteCategory = null, AutoCompleteResultPosition = 4, AutoCompletePreSearchText = "van" };
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 2;

            //Act
            var actual = _target.LogUsageForAutoComplete(request) as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test LogForFeedbackCampaignTriggered method for log when search session check if user meets usage criteria.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void LogForFeedbackCampaignTriggeredTest()
        {
            //Arrange 
            SessionManager.UserId = 114907;
            const string urlTriggered = "https://www.legalintelligence.com/search?q=Burgerlijk%20Wetboek%20Boek%201&sort=RELEVANCE_DESC";
            var trackingId = Guid.NewGuid().ToString();
            var npsFeedbackCampaignViewModel = new NpsFeedbackCampaignLogViewModel { UrlTriggered = urlTriggered, LogType = FeedbackCampaignCode.NPS, TriggeredFrom = NpsTriggerType.Search, TrackingId = trackingId };
            MockNpsFeedbackCampaignManager.Expect(x => x.LogForNpsFeedbackCampaignTriggered(npsFeedbackCampaignViewModel)).IgnoreArguments();

            //Act
            var actual = _target.LogForFeedbackCampaignTriggered(npsFeedbackCampaignViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue((bool)actual.Data);
            MockNpsFeedbackCampaignManager.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test LogForFeedbackCampaignTriggered method with null url
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogForFeedbackCampaignTriggeredWithNullTest()
        {
            //Act
            var actual = _target.LogForFeedbackCampaignTriggered(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test method for the user eligible under alert nps usage criteria.
        /// Expectation:  Result should be true.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void CheckUserEligibleForAlertNpsUsageCriteriaTest()
        {
            //Arrange 
            SessionManager.UserId = 1;
            MockNpsFeedbackCampaignManager.Expect(x => x.IsEligibleUnderUsageCriteria(1, FeedbackCampaignCode.NPS, NpsTriggerType.Alert)).Return(true);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(FeedbackCampaignCode.NPS, NpsTriggerType.Alert) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue((bool)actual.Data);
            MockNpsFeedbackCampaignManager.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for the user eligible under dossier nps usage criteria.
        /// Expectation:  Result should be true.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void CheckUserEligibleForDossierNpsUsageCriteriaTest()
        {
            //Arrange 
            SessionManager.UserId = 1;
            MockNpsFeedbackCampaignManager.Expect(x => x.IsEligibleUnderUsageCriteria(1, FeedbackCampaignCode.NPS, NpsTriggerType.Dossier)).Return(true);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(FeedbackCampaignCode.NPS, NpsTriggerType.Dossier) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue((bool)actual.Data);
            MockNpsFeedbackCampaignManager.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for the user eligible under search nps usage criteria.
        /// Expectation:  Result should be true.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void CheckUserEligibleForSearchNpsUsageCriteriaTest()
        {
            //Arrange 
            SessionManager.UserId = 1;
            MockNpsFeedbackCampaignManager.Expect(x => x.IsEligibleUnderUsageCriteria(1, FeedbackCampaignCode.NPS, NpsTriggerType.Search)).Return(true);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(FeedbackCampaignCode.NPS, NpsTriggerType.Search) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue((bool)actual.Data);
            MockNpsFeedbackCampaignManager.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for the user is not eligible under alert nps usage criteria because usage criteria has not satisfied.
        /// Expectation: Result should be false.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void CheckUserEligibleForAlertNpsUsageCriteriaWithFalseReturnTest()
        {
            //Arrange 
            SessionManager.UserId = 1;
            MockNpsFeedbackCampaignManager.Expect(x => x.IsEligibleUnderUsageCriteria(1, FeedbackCampaignCode.NPS, NpsTriggerType.Alert)).Return(false);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(FeedbackCampaignCode.NPS, NpsTriggerType.Alert) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse((bool)actual.Data);
            MockNpsFeedbackCampaignManager.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for the user is not eligible under dossier nps usage criteria because usage criteria has not satisfied.
        /// Expectation: Result should be false.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void CheckUserEligibleForDossierNpsUsageCriteriaWithFalseReturnTest()
        {
            //Arrange 
            SessionManager.UserId = 1;
            MockNpsFeedbackCampaignManager.Expect(x => x.IsEligibleUnderUsageCriteria(1, FeedbackCampaignCode.NPS, NpsTriggerType.Dossier)).Return(false);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(FeedbackCampaignCode.NPS, NpsTriggerType.Dossier) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse((bool)actual.Data);
            MockNpsFeedbackCampaignManager.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for the user is not eligible under search nps usage criteria because usage criteria has not satisfied.
        /// Expectation: Result should be false.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void CheckUserEligibleForSearchNpsUsageCriteriaWithFalseReturnTest()
        {
            //Arrange 
            SessionManager.UserId = 1;
            MockNpsFeedbackCampaignManager.Expect(x => x.IsEligibleUnderUsageCriteria(1, FeedbackCampaignCode.NPS, NpsTriggerType.Search)).Return(false);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(FeedbackCampaignCode.NPS, NpsTriggerType.Search) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse((bool)actual.Data);
            MockNpsFeedbackCampaignManager.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test "LogUsageForUserSatisfactionScore" method for log current search session score of user as perform the search page.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void LogUsageForUserSatisfactionScoreTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            _mockSearchSessionLog.Expect(x => x.LogUsageForUserSatisfactionScore(UserSatisfactionScoreViewModel)).IgnoreArguments();

            //Act
            var actual = _target.LogUsageForUserSatisfactionScore(UserSatisfactionScoreViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test LogUsageForUserSatisfactionScore method for user satisfaction search session score with empty search session identifier test.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogUsageForUserSatisfactionScoreWithEmptySearchSessionIdTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var satisfactionScore = UserSatisfactionScoreViewModel;
            satisfactionScore.SearchSessionId = "";
            _mockSearchSessionLog.Expect(x => x.LogUsageForUserSatisfactionScore(satisfactionScore)).IgnoreArguments();

            //Act
            var actual = _target.LogUsageForUserSatisfactionScore(satisfactionScore) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test LogUsageForUserSatisfactionScore method for user satisfaction search session score with Zero score test.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void LogUsageForUserSatisfactionScoreWithZeroScoreTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var satisfactionScore = UserSatisfactionScoreViewModel;
            satisfactionScore.SatisfactionScore = 0;
            _mockSearchSessionLog.Expect(x => x.LogUsageForUserSatisfactionScore(satisfactionScore)).IgnoreArguments();

            //Act
            var actual = _target.LogUsageForUserSatisfactionScore(satisfactionScore) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test method when search text is null.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogLexiconButtonClickWithNullSearchTextTest()
        {
            //Act
            var actual = _target.LogLexiconButtonClick(null) as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method with the search text.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void LogLexiconButtonClickWithSearchTextTest()
        {
            //Arrange
            var searchText = "Fiets";
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 2;

            //Act
            var actual = _target.LogLexiconButtonClick(searchText) as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: TTest method for LogRelevanceProfileButtonClick.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void LogRelevanceProfileButtonClickTest()
        {
            //Arrange
            var documentId = "1234";
            var searchText = "Fiets";
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 2;

            //Act
            var actual = _target.LogRelevanceProfileButtonClick(documentId, searchText) as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method for LogRelevanceProfileButtonClick when document id and search text is null.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogRelevanceProfileButtonClickWithNullSearchTextTest()
        {
            //Act
            var actual = _target.LogRelevanceProfileButtonClick(null, null) as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method for LogDecafInViewLinkClick.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void LogDecafInViewLinkClickTest()
        {
            //Arrange
            const string documentId = "1234";
            const string searchText = "ECLI:NL:RBMNE:2020:1221";
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 2;

            //Act
            var actual = _target.LogDecafInViewLinkClick(documentId, searchText) as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method for LogDecafInViewLinkClick when document id and search text is null.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogDecafInViewLinkClickWithNullSearchTextTest()
        {
            //Act
            var actual = _target.LogDecafInViewLinkClick(null, null) as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method to test log of search result page combine filter click operation.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void LogSearchResultPageCombineFiltersClickTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 2;

            //Act
            var actual = _target.LogCombineFiltersUsage(ResultPage.Search) as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method to test log of sources page combine filter click operation.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void LogSourcesPageCombineFiltersClickTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 2;

            //Act
            var actual = _target.LogCombineFiltersUsage(ResultPage.Source) as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method to test log of dossier results page combine filter click operation.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void LogDossierResultPageCombineFiltersClickTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 2;

            //Act
            var actual = _target.LogCombineFiltersUsage(ResultPage.Dossier) as JsonResult;

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the search session search query view model.
        /// </summary>
        /// <value>
        /// The search session search query view model.
        /// </value>
        private static SearchQueryViewModel SearchQueryViewModel => new SearchQueryViewModel
        {
            SearchSessionId = "30a1661a-143f-4f71-80a8-5143707f9c68",
            SearchText = "*",
            Timestamp = DateTime.Now
        };

        /// <summary>
        /// Gets the search session pagination view model.
        /// </summary>
        /// <value>
        /// The search session pagination view model.
        /// </value>
        private static PaginationViewModel PaginationViewModel => new PaginationViewModel
        {
            SearchSessionId = "30a1661a-143f-4f71-80a8-5143707f9c68",
            TotalResult = 20,
            PaginationCount = 10,
            Timestamp = null
        };

        /// <summary>
        /// Gets the search session filter view model.
        /// </summary>
        /// <value>
        /// The search session filter view model.
        /// </value>
        private static FilterViewModel FilterViewModel => new FilterViewModel
        {
            SearchSessionId = "30a1661a-143f-4f71-80a8-5143707f9c68",
            TotalResult = 20,
            Timestamp = null,
            IsRemoved = false
        };

        /// <summary>
        /// Gets the search session click view model.
        /// </summary>
        /// <value>
        /// The search session click view model.
        /// </value>
        private static ClickViewModel ClickViewModel => new ClickViewModel
        {
            SearchSessionId = "30a1661a-143f-4f71-80a8-5143707f9c68",
            DocumentId = "13219004",
            DocumentPosition = 20,
            Timestamp = null,
            TotalResult = 20
        };

        /// <summary>
        /// Gets the search session click dwell start view model.
        /// </summary>
        /// <value>
        /// The search session click dwell start view model.
        /// </value>
        private static ClickDwellStartViewModel ClickDwellStartViewModel => new ClickDwellStartViewModel
        {
            SearchSessionId = "30a1661a-143f-4f71-80a8-5143707f9c68",
            DwellId = "1544a139-c773-4d65-9630-20b1ef7c67d5",
            Timestamp = null
        };

        /// <summary>
        /// Gets the search session click dwell end view model.
        /// </summary>
        /// <value>
        /// The search session click dwell end view model.
        /// </value>
        private static ClickDwellEndViewModel ClickDwellEndViewModel => new ClickDwellEndViewModel
        {
            SearchSessionId = "30a1661a-143f-4f71-80a8-5143707f9c68",
            DwellId = "1544a139-c773-4d65-9630-20b1ef7c67d5",
            Duration = 10,
            Timestamp = null
        };

        /// <summary>
        /// Gets the search session query reformulation view model.
        /// </summary>
        /// <value>
        /// The search session query reformulation view model.
        /// </value>
        private static QueryReformulationViewModel QueryReformulationViewModel => new QueryReformulationViewModel
        {
            SearchSessionId = "30a1661a-143f-4f71-80a8-5143707f9c68",
            SearchText = "field",
            OldSearchText = "*",
            Difference = 0.0,
            Timestamp = null
        };

        /// <summary>
        /// Gets the query reformulation view model with existing search session.
        /// </summary>
        /// <value>
        /// The query reformulation view model with existing search session.
        /// </value>
        private static QueryReformulationViewModel QueryReformulationViewModelWithExistingSearchSession => new QueryReformulationViewModel
        {
            SearchSessionId = "30a1661a-143f-4f71-80a8-5143707f9c68",
            SearchText = "adviesrecht doorstart faillissement fiets",
            OldSearchText = "adviesrecht auto",
            Difference = 0.2,
            Timestamp = null
        };

        /// <summary>
        /// Gets the user satisfaction score view model.
        /// </summary>
        /// <value>
        /// The user satisfaction score view model.
        /// </value>
        private static UserSatisfactionScoreViewModel UserSatisfactionScoreViewModel => new UserSatisfactionScoreViewModel
        {
            SearchSessionId = "30a1661a-143f-4f71-80a8-5143707f9c68",
            SatisfactionScore = 100
        };

        #endregion
    }
}
