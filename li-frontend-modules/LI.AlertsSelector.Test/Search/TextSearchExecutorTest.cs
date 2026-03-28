using LI.AlertsSelector.Common;
using LI.AlertsSelector.Log;
using LI.AlertsSelector.Search;
using LI.AlertsSelector.Test.TestConfiguration;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.AlertsSelector.Test.Search
{

    /// <summary>
    /// Text search executor test class
    /// </summary>
    [TestClass]
    public class TextSearchExecutorTest : TestBase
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
            _target = new TextSearchExecutor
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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void PerformSearchTest()
        {
            //Arrange
            ICollection<Model.BusinessModel.SearchV2.Document> result = new List<Model.BusinessModel.SearchV2.Document>();
            var request = new SearchRequest
            {
                UserId = 11810,
                Rows = AlertsSelectorConfiguration.MaxSearchResults,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = Core.Common.Constants.AwarenessExecutionMode.Selector,
                    AlertId = 7423,
                    LastCheckDate = new DateTime(2016, 11, 20, 13, 34, 23, DateTimeKind.Unspecified)
                }
            };
            _target.AlertInfo = Common.TestData.BasicSearchInfo;
            _target.SubSiteCode = Common.TestData.SiteInformation.Code;
            _target.SearchRequest = request;
            MockSearchExecutor.Setup(x => x.Execute(It.IsAny<SearchRequest>())).Returns(GetSearchResponse());
            MockAwarenessBoxManager.Setup(x => x.Update(It.IsAny<Model.BusinessModel.Awareness.Alert>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>())).Callback((Model.BusinessModel.Awareness.Alert alertInfo, ICollection<Model.BusinessModel.SearchV2.Document> finalDocuments, string source, string siteCode, bool isCollection) => { result = finalDocuments; });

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
                    ExecutionMode = Core.Common.Constants.AwarenessExecutionMode.Selector,
                    AlertId = 7423,
                    LastCheckDate = new DateTime(2016, 11, 20, 13, 34, 23, DateTimeKind.Unspecified)
                }
            };
            _target.AlertInfo = Common.TestData.BasicSearchInfo;
            _target.SubSiteCode = Common.TestData.SiteInformation.Code;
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
            response.Documents.AddRange(new List<Model.BusinessModel.SearchV2.Document>
            {
                new Model.BusinessModel.SearchV2.Document
                {
                    Timestamp = new DateTime(2016, 01, 01, 00, 00, 00, DateTimeKind.Unspecified),
                    Sources = new List<string> {"Lokale bekendmakingen"},
                    Id = "15954842"
                },
                new Model.BusinessModel.SearchV2.Document
                {
                    Timestamp = new DateTime(2016, 01, 01, 00, 00, 00, DateTimeKind.Unspecified),
                    Sources = new List<string> {"Lokale bekendmakingen"},
                    Id = "15954843"
                }
            });

            return response;
        }
        #endregion
    }
}
