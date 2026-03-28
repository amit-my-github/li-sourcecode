using LI.Core.Extensions;
using LI.Web.Core.General;
using LI.Web.Core.Logging;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel.Logging.SearchSession;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;

namespace LI.Web.Test.Core.Logging
{
    /// <summary>
    /// Search session log test class 
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SearchSessionLogTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private SearchSessionLog _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            _target = new SearchSessionLog
            {
                LoggingService = MockLoggingServiceProxy
            };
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
        /// Scenario: Test method for null request
        /// Expectation: Result should noting.
        /// </summary>
        [TestMethod]
        public void RegisterUserForNullRequestTest()
        {
            //Act
            _target.LogUsageForSearchQuery(null);

            //Assert
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for search session of query search test..
        /// Expectation: The LogUsageForSearchQuery function should call get Logs for search session of query search event.
        /// </summary>
        [TestMethod]
        public void LogForQuerySearchTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            //Act
            _target.LogUsageForSearchQuery(SearchQueryViewModel);

            //Assert 
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should noting.
        /// </summary>
        [TestMethod]
        public void ClickForNullRequestTest()
        {
            //Act
            _target.LogUsageForClick(null);

            //Assert 
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for search session of click on document test.
        /// Expectation: The LogUsageForClick function should call get Logs for search session of click event.
        /// </summary>
        [TestMethod]
        public void LogForClickOnDocumentTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            //Act
            _target.LogUsageForClick(ClickViewModel);

            //Assert 
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should noting.
        /// </summary>
        [TestMethod]
        public void ClickDwellStartForNullRequestTest()
        {
            //Act
            _target.LogUsageForClickDwellStart(null);

            //Assert 
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for search session of click dwell start test.
        /// Expectation: The LogUsageForClickDwellStart function should call get Logs for search session of click dwell start event.
        /// </summary>
        [TestMethod]
        public void LogForClickDwellStartTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            //Act
            _target.LogUsageForClickDwellStart(ClickDwellStartViewModel);

            //Assert 
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should noting.
        /// </summary>
        [TestMethod]
        public void ClickDwellEndForNullRequestTest()
        {
            //Act
            _target.LogUsageForClickDwellEnd(null);

            //Assert 
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for search session of click dwell end test..
        /// Expectation: The LogUsageForClickDwellEnd function should call get Logs for search session of click dwell end event.
        /// </summary>
        [TestMethod]
        public void LogForClickDwellEndTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            //Act
            _target.LogUsageForClickDwellEnd(ClickDwellEndViewModel);

            //Assert 
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should noting.
        /// </summary>
        [TestMethod]
        public void PaginationForNullRequestTest()
        {
            //Act
            _target.LogUsageForPagination(null);

            //Assert 
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for search session of pagination test..
        /// Expectation: The LogUsageForPagination function should call get Logs for search session of pagination event.
        /// </summary>
        [TestMethod]
        public void LogUsageForPaginationTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            //Act
            _target.LogUsageForPagination(PaginationViewModel);

            //Assert 
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should noting.
        /// </summary>
        [TestMethod]
        public void FilterForNullRequestTest()
        {
            //Act
            _target.LogUsageForFilter(null);

            //Assert 
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for search session of filter test..
        /// Expectation: The LogUsageForFilter function should call get Logs for search session of filter event.
        /// </summary>
        [TestMethod]
        public void LogForFilterTest()
        {
            //Arrange
            var filterViewModel = FilterViewModel;
            filterViewModel.Filters.AddRange(new List<string>
            {
                "Rechtspraak.nl, www.domjur.nl, Recht.nl"
            });
            SessionManager.UserId = 1;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            //Act
            _target.LogUsageForFilter(filterViewModel);

            //Assert 
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should noting.
        /// </summary>
        [TestMethod]
        public void QueryReformulationForNullRequestTest()
        {
            //Act
            _target.LogUsageForQueryReformulation(null, "");

            //Assert 
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test "LogUsageForSearchSession" method to log search session query reformulation.
        /// Expectation: LogUsageForSearchSession service method should be call.
        /// </summary>
        [TestMethod]
        public void LogUsageForQueryReformulationTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            //Act
            var actual = _target.LogUsageForQueryReformulation(QueryReformulationViewModel, "1c500351-dbc0-4095-8a72-244930ed89b7");

            //Assert 
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual);
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test "LogUsageForSearchSession" method to log search session query reformulation with jaccard distance. 
        /// Expectation: LogUsageForSearchSession service method should be call.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jaccard")]
        [TestMethod]
        public void LogUsageForJaccardDistanceTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            //Act
            var actual = _target.LogUsageForQueryReformulation(QueryReformulationForJaccardDistanceViewModel, "1c500351-dbc0-4095-8a72-244930ed89b7");

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual);
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for Logs the usage for user satisfaction score test.
        /// Expectation: The LogUsageForUserSatisfactionScore function should call get Logs for search session score event.
        /// </summary>
        [TestMethod]
        public void LogUsageForUserSatisfactionScoreTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            //Act
            _target.LogUsageForUserSatisfactionScore(UserSatisfactionScoreViewModel);

            //Assert
            MockLoggingServiceProxy.VerifyAllExpectations();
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
            Timestamp = DateTime.Now,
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
            Timestamp = DateTime.Now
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
            Timestamp = DateTime.Now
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
            Duration = 50,
            Timestamp = DateTime.Now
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
            SearchText = "moord",
            OldSearchText = "dood",
            Difference = 0,
            Timestamp = DateTime.Now
        };

        /// <summary>
        /// Gets the search session query reformulation for jaccard distance view model.
        /// </summary>
        /// <value>
        /// The search session query reformulation for jaccard distance view model.
        /// </value>
        private static QueryReformulationViewModel QueryReformulationForJaccardDistanceViewModel => new QueryReformulationViewModel
        {
            SearchSessionId = "30a1661a-143f-4f71-80a8-5143707f9c68",
            SearchText = "adviesrecht doorstart",
            OldSearchText = "adviesrecht doorstart faillissement",
            Difference = 0.67,
            Timestamp = DateTime.Now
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
