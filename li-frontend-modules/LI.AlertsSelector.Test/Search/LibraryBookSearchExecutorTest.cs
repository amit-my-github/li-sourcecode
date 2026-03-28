using LI.AlertsSelector.Common;
using LI.AlertsSelector.Log;
using LI.AlertsSelector.Search;
using LI.AlertsSelector.Test.Common;
using LI.AlertsSelector.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Document = LI.Model.BusinessModel.SearchV2.Document;

namespace LI.AlertsSelector.Test.Search
{

    /// <summary>
    /// Library book search executor test class
    /// </summary>
    [TestClass]
    public class LibraryBookSearchExecutorTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>
        private ISearchManager _target;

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
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new LibraryBookSearchExecutor
            {
                AwarenessBoxManager = MockAwarenessBoxManager.Object,
                Logger = MockLogger.Object,
                SearchExecutor = MockSearchExecutor.Object
            };
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            _target = null;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method for verifying search operation.   
        /// Expectation: Document count should be same.  
        ///</summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void PerformSearchTest()
        {
            //Arrange
            ICollection<Document> result = new List<Document>();
            var request = new SearchRequest
            {
                UserId = 11810,
                Rows = AlertsSelectorConfiguration.MaxSearchResults,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.Selector,
                    AlertId = 7423,
                    LastCheckDate = new DateTime(2016, 11, 20, 13, 34, 23)
                }
            };
            _target.AlertInfo = LibrarySearchInfo;
            _target.SubSiteCode = TestData.SiteInformation.Code;
            _target.SearchRequest = request;
            MockSearchExecutor.Setup(x => x.Execute(It.IsAny<SearchRequest>())).Returns(GetSearchResponse());
            MockAwarenessBoxManager.Setup(x => x.Update(It.IsAny<Alert>(), It.IsAny<ICollection<Document>>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>())).Callback((Alert alertInfo, ICollection<Document> finalDocuments, string source, string siteCode, bool isCollection) => { result = finalDocuments; });

            //Act
            _target.Process();

            //Assert
            Assert.AreEqual(2, result.Count, "Result document count should be same");
        }

        /// <summary>
        /// Scenario: Test method for verifying no search result found.
        /// Expectation: New document not found.   
        ///</summary>
        [TestMethod]
        public void NoResultTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11810,
                Rows = AlertsSelectorConfiguration.MaxSearchResults,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.Selector,
                    AlertId = 7423,
                    LastCheckDate = new DateTime(2016, 11, 20, 13, 34, 23)
                }
            };
            _target.AlertInfo = LibrarySearchInfo;
            _target.SubSiteCode = TestData.SiteInformation.Code;
            _target.SearchRequest = request;
            MockSearchExecutor.Setup(x => x.Execute(It.IsAny<SearchRequest>())).Returns((SearchResponse)null);

            //Act
            _target.Process();

            //Assert
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce, "Info method should be called at least once when no result found during basic search");
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the search response.
        /// </summary>
        /// <returns></returns>
        private static SearchResponse GetSearchResponse()
        {
            var response = new SearchResponse
            {
                Count = 2
            };
            response.Documents.AddRange(new List<Document>
            {
                new Document
                {
                    Timestamp = new DateTime(2016,01,01),
                    Sources = new List<string> {"Met recht bevlogen: liber amicorum mr. Eduard van Staden ten Brink - druk: 1 - 2017"},
                    Id = "18309466"
                },
                new Document
                {
                    Timestamp = new DateTime(2016,01,01),
                    Sources = new List<string> {"Hoofdstukken aanbestedingsrecht: een inleiding tot het verstrekken van overheidsopdrachten - druk: 2 - 2017"},
                    Id = "18309464"
                }
            });

            return response;
        }

        /// <summary>
        /// Gets the library search information.
        /// </summary>
        /// <value>
        /// The library search information.
        /// </value>
        private static Alert LibrarySearchInfo
        {
            get
            {
                var alertInfo = new Alert
                {
                    AlertId = 7423,
                    UserId = 11810,
                    Name = "Library-Alert-1",
                    CompanyId = 2,
                    DateCreated = new DateTime(2014, 12, 20, 16, 21, 43),
                    Email = "amit.gupta@gatewaynintec.com",
                    SearchType = SearchType.Library,
                    IsExternalPreSelectionProfileUsed = false,
                    FilterQueriesItem = new List<string> { "Source:(\"AB\" OR \"Eerste Kamer \\- Stenografische Verslagen\" OR \"NTFR\" OR \"Overheid.nl\" OR \"Parlando\" OR \"Pensioen Actief\" OR \"Rijksoverheid.nl\" OR \"Statengeneraaldigitaal.nl\" OR \"VN\")" },
                    PastPreSelectionProfileData = string.Empty,
                    SearchInfo = new Model.BusinessModel.Awareness.AlertSearchInformation { SearchText = "DRUK", SortBy = "score" },
                    CopyTo = string.Empty,
                    NoAlertToOwner = false,
                    CriteriaModifiedOn = null,
                    DateModified = null
                };
                return alertInfo;
            }
        }

        #endregion
    }
}
