using LI.AlertsSelector.Log;
using LI.AlertsSelector.Search;
using LI.AlertsSelector.Test.TestConfiguration;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Source;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.SearchV2;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;

namespace LI.AlertsSelector.Test.Search
{
    /// <summary>
    /// 
    /// </summary>
    [TestClass]
    public class SourceSearchExecutorTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>
        private ISearchManager _target;

        /// <summary>
        /// The mock source list provider
        /// </summary>
        private Mock<ISourceListProvider> _mockSourceListProvider;

        /// <summary>
        /// The mock dossier collection handler
        /// </summary>
        private Mock<IDossierCollectionHandler> _mockDossierCollectionHandler;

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
            _mockSourceListProvider = new Mock<ISourceListProvider>();
            _mockSourceListProvider.SetupAllProperties();
            _mockDossierCollectionHandler = new Mock<IDossierCollectionHandler>();
            _mockDossierCollectionHandler.SetupAllProperties();
            _target = new SourceSearchExecutor
            {
                AwarenessBoxManager = MockAwarenessBoxManager.Object,
                Logger = MockLogger.Object,
                SourceListProvider = _mockSourceListProvider.Object,
                DossierCollectionHandler = _mockDossierCollectionHandler.Object,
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
        /// Expectation: Document result count should be same as expected.  
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CurrentContentSearchTest()
        {
            //Arrange
            ICollection<Document> result = new List<Document>();
            var expectedTimestamp = new DateTime(2016, 01, 01);
            _target.SearchRequest = new SearchRequest();
            _target.AlertInfo = Common.TestData.CurrentContentInfo;
            _target.SubSiteCode = Common.TestData.SiteInformation.Code;
            MockSearchExecutor.Setup(x => x.Execute(It.IsAny<SearchRequest>())).Returns(GetSearchResponse);
            MockAwarenessBoxManager.
                Setup(
                x => x.Update(It.IsAny<Alert>(), It.IsAny<ICollection<Document>>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>())
                ).Callback((Alert alertInfo, ICollection<Document> finalDocuments, string source, string siteCode, bool isCollection) =>
                {
                    result = finalDocuments;
                });
            _mockSourceListProvider.Setup(x => x.GetPublicationDisplayCodes(It.IsAny<List<int>>())).Returns(new List<string> { "TvGR" });

            //Act
            _target.Process();

            //Assert
            Assert.AreEqual(6, result.Count, "Result document count should be same");
            Assert.AreEqual(expectedTimestamp, result.ElementAt(0).Timestamp, "Resulted Timestamp should be same");
            Assert.AreEqual(expectedTimestamp, result.ElementAt(1).Timestamp, "Resulted Timestamp should be same");
        }

        /// <summary>
        /// Scenario: Test method for verifying an extracting of publication Ids and perform search operation.
        /// Expectation: Expected behavior should be calling a logger for 
        /// (log an entry related to "no new document found").   
        /// </summary>
        [TestMethod]
        public void CurrentContentSearchWithoutPublicationTitlesTest()
        {
            //Arrange
            _target.SearchRequest = new SearchRequest();
            _target.AlertInfo = Common.TestData.CurrentContentInfo;
            _target.SubSiteCode = Common.TestData.SiteInformation.Code;
            MockSearchExecutor.Setup(x => x.Execute(It.IsAny<SearchRequest>())).Returns(GetSearchResponse);
            _mockSourceListProvider.Setup(x => x.GetPublicationDisplayCodes(It.IsAny<List<int>>())).Returns(new List<string>());

            //Act
            _target.Process();

            //Assert
            MockLogger.Verify(x => x.Warning(It.IsAny<LogData>()), Times.AtLeastOnce, "Method Info called at least once when no result found");
            _mockSourceListProvider.Verify(x => x.GetPublicationDisplayCodes(It.IsAny<List<int>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying alert which doesn't contains any publication title id
        /// Expectation: Result should match with expectations
        /// </summary>
        [TestMethod]
        public void CurrentContentSearchWithInvalidPublicationTitleIdsTest()
        {
            //Arrange
            _target.SearchRequest = new SearchRequest();
            var alertInfo = Common.TestData.CurrentContentInfo;
            alertInfo.SearchInfo.PublicationId = null;
            _target.AlertInfo = alertInfo;
            _target.SubSiteCode = Common.TestData.SiteInformation.Code;
            MockSearchExecutor.Setup(x => x.Execute(It.IsAny<SearchRequest>())).Returns(GetSearchResponse);

            //Act
            _target.Process();

            //Assert
            MockLogger.Verify(x => x.Warning(It.IsAny<LogData>()), Times.AtLeastOnce, "Method Info called at least once when no result found");
            _mockSourceListProvider.Verify(x => x.GetPublicationDisplayCodes(It.IsAny<List<int>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for verifying a search process for source search type. 
        /// Expectation: Document result count should be same as expected.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SourceSearchTest()
        {
            //Arrange
            ICollection<Document> result = new List<Document>();
            _target.SearchRequest = new SearchRequest();
            _target.AlertInfo = SourceInfo;
            _target.SubSiteCode = Common.TestData.SiteInformation.Code;
            MockSearchExecutor.Setup(x => x.Execute(It.IsAny<SearchRequest>())).Returns(GetSearchResponse);
            MockAwarenessBoxManager.
                Setup(
                x => x.Update(It.IsAny<Alert>(), It.IsAny<ICollection<Document>>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>())
                ).Callback((Alert alertInfo, ICollection<Document> finalDocuments, string source, string siteCode, bool isCollection) =>
                {
                    result = finalDocuments;
                });
            _mockSourceListProvider.Setup(x => x.GetPublicationDisplayCodes(It.IsAny<List<int>>())).Returns(new List<string> { "JB", "JOM", "JOR", "Rechtspraak.nl", "Fisc.VST - Algemeen deel", "Asser (ad) Algemeen deel*" });

            //Act
            _target.Process();

            //Assert
            Assert.AreEqual(6, result.Count, "Result document count should be same");
        }

        /// <summary>
        /// Scenario: Test method when publication titles not supplied.
        /// Expectation: Expected behavior should be calling a logger for 
        /// (log an entry related to "no new document found").   
        /// </summary>
        [TestMethod]
        public void SourceSearchWithoutPublicationsTitlesTest()
        {
            //Arrange
            _target.SearchRequest = new SearchRequest();
            _target.AlertInfo = SourceInfo;
            _target.SubSiteCode = Common.TestData.SiteInformation.Code;
            MockSearchExecutor.Setup(x => x.Execute(It.IsAny<SearchRequest>())).Returns((SearchResponse)null);
            _mockSourceListProvider.Setup(x => x.GetPublicationDisplayCodes(It.IsAny<List<int>>())).Returns(new List<string>());

            //Act
            _target.Process();

            //Assert
            MockLogger.Verify(x => x.Warning(It.IsAny<LogData>()), Times.AtLeastOnce, "Method Info called at least once when no result found");
        }

        /// <summary>
        /// Scenario: Test method when publication titles not supplied.
        /// Expectation: Expected behavior should be calling a logger for 
        /// (log an entry related to exception which occur).   
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void SourceSearchWhenExceptionThrowsTest()
        {
            //Arrange
            _target.SearchRequest = new SearchRequest();
            var sourceInfo = SourceInfo;
            sourceInfo.SearchInfo.SourceSelectedNodes = "15";
            _target.AlertInfo = sourceInfo;
            _target.SubSiteCode = Common.TestData.SiteInformation.Code;
            MockSearchExecutor.Setup(x => x.Execute(It.IsAny<SearchRequest>())).Throws(new Exception());
            _mockSourceListProvider.Setup(x => x.GetPublicationDisplayCodes(It.IsAny<List<int>>())).Returns(new List<string> { "NJ" });

            //Act
            _target.Process();

            //Assert
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.AtLeastOnce, "Method Info called at least once when no result found");
        }

        /// <summary>
        /// Scenario: Test method for verifying a search process for collection search type. 
        /// Expectation: Document result count should be same as expected.
        ///</summary>
        [TestMethod]
        public void DossierCollectionSearchTest()
        {
            //Arrange
            ICollection<Document> result = new List<Document>();
            _target.SearchRequest = new SearchRequest();
            _target.AlertInfo = Common.TestData.DossierSearchInfo;
            _target.SubSiteCode = Common.TestData.SiteInformation.Code;
            MockSearchExecutor.Setup(x => x.Execute(It.IsAny<SearchRequest>())).Returns(GetSearchResponse);
            _mockDossierCollectionHandler.Setup(x => x.GetSources(It.IsAny<long>())).Returns(GetSources);
            MockAwarenessBoxManager.
                Setup(
                x => x.Update(It.IsAny<Alert>(), It.IsAny<ICollection<Document>>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>())
                ).Callback((Alert alertInfo, ICollection<Document> finalDocuments, string source, string siteCode, bool isCollection) =>
                {
                    result = finalDocuments;
                });

            //Act
            _target.Process();

            //Assert
            Assert.AreEqual(6, result.Count, "Result document count should be same");
        }

        /// <summary>
        /// Scenario: Test method for verifying a search process for collection search type with catalog document. 
        /// Expectation: Document result count should be same as expected.
        ///</summary>
        [TestMethod]
        public void DossierCollectionWithCatalogSearchTest()
        {
            //Arrange
            ICollection<Document> result = new List<Document>();
            _target.SearchRequest = new SearchRequest();
            _target.AlertInfo = Common.TestData.DossierSearchInfo;
            _target.SubSiteCode = Common.TestData.SiteInformation.Code;
            _mockDossierCollectionHandler.Setup(x => x.HasCatalogDocument(It.IsAny<long>())).Returns(true);
            MockSearchExecutor.Setup(x => x.Execute(It.IsAny<SearchRequest>())).Returns(GetSearchResponseOfCatalog);
            MockAwarenessBoxManager.
                Setup(
                    x => x.Update(It.IsAny<Alert>(), It.IsAny<ICollection<Document>>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>())
                ).Callback((Alert alertInfo, ICollection<Document> finalDocuments, string source, string siteCode, bool isCollection) =>
                {
                    result.AddRange(finalDocuments);
                });

            //Act
            _target.Process();

            //Assert
            Assert.AreEqual(2, result.Count, "Result document count should be same");
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the source information.
        /// </summary>
        /// <value>
        /// The source information.
        /// </value>
        public static Alert SourceInfo
        {
            get
            {
                var alertInfo = new Alert
                {
                    AlertId = 8109,
                    UserId = 11062,
                    Name = "alert pb multiple source",
                    CompanyId = 2,
                    DateCreated = new DateTime(2015, 04, 18, 14, 17, 04),
                    Email = "manish.solanki@gatewaynintec.com",
                    SearchType = Core.Common.Constants.SearchType.DocumentBrowserWithBron,
                    IsExternalPreSelectionProfileUsed = false,
                    FilterQueriesItem = null,
                    PastPreSelectionProfileData = string.Empty,
                    SearchInfo = new AlertSearchInformation { SourceSelectedNodes = "15,16,622,5|100,3|113_561,110_481,1A2,G-101,-101,null" },
                    CopyTo = null,
                    NoAlertToOwner = false,
                    CriteriaModifiedOn = null,
                    DateModified = null
                };
                return alertInfo;
            }
        }

        /// <summary>
        /// Gets the search response.
        /// </summary>
        /// <returns></returns>
        private static SearchResponse GetSearchResponse
        {
            get
            {
                var response = new SearchResponse
                {
                    Count = 6
                };
                response.Documents.AddRange(new List<Document>
                {
                    new Document
                    {
                        Timestamp = new DateTime(2016,01,01),
                        Sources = new List<string> {"JB"},
                        Id = "15954842"
                    },
                    new Document
                    {
                        Timestamp = new DateTime(2016,01,01),
                        Sources = new List<string> {"JOM"},
                        Id = "15954843"
                    },
                    new Document
                    {
                        Timestamp = new DateTime(2016,01,01),
                        Sources = new List<string> {"JOR"},
                        Id = "15954844"
                    },
                    new Document
                    {
                        Timestamp = new DateTime(2016,01,01),
                        Sources = new List<string> {"Rechtspraak.nl"},
                        Id = "15954845"
                    },
                    new Document
                    {
                        Timestamp = new DateTime(2016,01,01),
                        Sources = new List<string> {"Fisc.VST - Algemeen deel"},
                        Id = "15954846"
                    },
                    new Document
                    {
                        Timestamp = new DateTime(2016,01,01),
                        Sources = new List<string> {"Asser (ad) Algemeen deel*"},
                        Id = "15954847"
                    }
                });
                return response;
            }
        }

        /// <summary>
        /// Gets the search response.
        /// </summary>
        /// <value>
        /// The get search response of catalog.
        /// </value>
        private static SearchResponse GetSearchResponseOfCatalog
        {
            get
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
                        Id = "112524"
                    },
                    new Document
                    {
                        Timestamp = new DateTime(2016,01,01),
                        Id = "112526"
                    }
                });
                return response;
            }
        }

        /// <summary>
        /// Gets the get sources.
        /// </summary>
        /// <value>
        /// The get sources.
        /// </value>
        private static List<string> GetSources => new List<string> { "JB", "JOM", "JOR", "Rechtspraak.nl", "Fisc.VST - Algemeen deel", "Asser (ad) Algemeen deel*" };

        #endregion
    }
}
