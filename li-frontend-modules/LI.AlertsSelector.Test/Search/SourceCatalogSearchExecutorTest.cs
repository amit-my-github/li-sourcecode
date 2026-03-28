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
using System.Linq;
using Document = LI.Model.BusinessModel.SearchV2.Document;

namespace LI.AlertsSelector.Test.Search
{

    /// <summary>
    /// Source Catalog Search Executor Test Class
    /// </summary>
    [TestClass]
    public class SourceCatalogSearchExecutorTest : TestBase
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
            _target = new SourceCatalogSearchExecutor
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
                    AlertId = 1,
                    LastCheckDate = new DateTime(2021, 01, 01, 00, 00, 00)
                }
            };
            _target.AlertInfo = AlertSearchInfo;
            _target.SubSiteCode = TestData.SiteInformation.Code;
            _target.SearchRequest = request;
            MockSearchExecutor.Setup(x => x.Execute(It.IsAny<SearchRequest>())).Returns(GetSearchResponse());
            MockAwarenessBoxManager.Setup(x => x.Update(It.IsAny<Alert>(), It.IsAny<ICollection<Document>>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>())).Callback((Alert alertInfo, ICollection<Document> finalDocuments, string source, string siteCode, bool isCollection) => { result = finalDocuments; });

            //Act
            _target.Process();

            //Assert
            Assert.AreEqual(2, result.Count, "Result document count should be same");
            Assert.AreEqual("source-27", result.ElementAt(0).Id, "Source ID should be same");
            Assert.AreEqual("source-28", result.ElementAt(1).Id, "Source ID should be same");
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
                    AlertId = 1,
                    LastCheckDate = new DateTime(2021, 01, 01, 00, 00, 00)
                }
            };
            _target.AlertInfo = AlertSearchInfo;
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
                    Timestamp = new DateTime(2021,01,01),
                    Id = "source-27"
                },
                new Document
                {
                    Timestamp = new DateTime(2021,01,01),
                    Id = "source-28"
                }
            });

            return response;
        }


        /// <summary>
        /// Gets the alert search information.
        /// </summary>
        /// <value>
        /// The alert search information.
        /// </value>
        private static Alert AlertSearchInfo
        {
            get
            {
                var alertInfo = new Alert
                {
                    AlertId = 1,
                    UserId = 11810,
                    Name = "Source-Catalog-Alert-1",
                    CompanyId = 2,
                    DateCreated = new DateTime(2014, 12, 20, 16, 21, 43),
                    Email = "amit.gupta@thegatewaydigital.com",
                    SearchType = SearchType.SourceAndCatalog,
                    IsExternalPreSelectionProfileUsed = false,
                    FilterQueriesItem = new List<string> { "Publisher:Kluwer" },
                    PastPreSelectionProfileData = string.Empty,
                    SearchInfo = new Model.BusinessModel.Awareness.AlertSearchInformation { SearchText = "recth", SortBy = SourceSortOrder.CurrentContent },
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
