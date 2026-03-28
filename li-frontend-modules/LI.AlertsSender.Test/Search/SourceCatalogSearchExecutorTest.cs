using LI.AlertsSender.Common;
using LI.AlertsSender.Log;
using LI.AlertsSender.Search;
using LI.AlertsSender.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Awareness;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Net;

namespace LI.AlertsSender.Test.Search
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
        private SourceCatalogSearchExecutor _target;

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
                AlertSenderSearcher = MockAlertSenderSearcher.Object,
                AlertSenderDocumentProvider = MockAlertSenderDocumentProvider.Object,
                Logger = MockLogger.Object,
                NonCombinedEmailProcessor = MockNonCombinedEmailProcessor.Object,
                AwarenessBoxCleanup = MockAwarenessBoxCleanup.Object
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
        /// Scenario:Test method is verifying a combined alert condition for library alert. 
        /// Expectation: Combined list should not be null.
        ///</summary>
        [TestMethod]
        public void CombinedAlertTest()
        {
            //Arrange
            _target.UserInfo = AppUserInfo;
            _target.IsCombined = true;
            _target.AlertInfo = SourceAndCatalogAlertInfo;

            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsCountForCombined(It.IsAny<AwarenessSentRequest>())).Returns(5);

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.AreEqual(1, combinedAlertInfo.Count, "Count should be same");
            Assert.AreEqual(5, combinedAlertInfo[0].NumberOfResults, "Count should be same");
        }

        /// <summary>
        /// Scenario:Test method is verifying a non combined process for library alert saved from new books. 
        /// Expectation: Method call should be same.
        ///</summary>
        [TestMethod]
        public void SourceAndCatalogAlertSearchTest()
        {
            //Arrange
            _target.UserInfo = AppUserInfo;
            _target.IsCombined = false;
            _target.AlertInfo = SourceAndCatalogAlertInfo;
            var responseData = new AwarenessBoxResponse { TotalResult = 5 };
            responseData.ResultDocuments.AddRange(SearchResultDocuments);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>())).Returns(responseData).Verifiable();
            MockAlertSenderSearcher.Setup(x => x.GetLatestAwarenessRunDateOfAlertType(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns((DateTime?)null);

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.AreEqual(0, combinedAlertInfo.Count, "List should not be contain any item");
            MockAlertSenderDocumentProvider.Verify(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>()), Times.Once, "Method call should be same.");
        }

        /// <summary>
        /// Scenario:Test method is verifying a condition when sort info is not presented in searchinfo alert object. 
        /// Expectation: Method call should be same.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SourceAndCatalogAlertSortParameterTest()
        {
            //Arrange
            _target.UserInfo = AppUserInfo;
            _target.IsCombined = false;
            SourceAndCatalogAlertInfo.SearchInfo.SortBy = string.Empty;
            _target.AlertInfo = SourceAndCatalogAlertInfo;
            var responseData = new AwarenessBoxResponse { TotalResult = 5 };
            responseData.ResultDocuments.AddRange(SearchResultDocuments);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>())).Returns(responseData).Verifiable();
            MockAlertSenderSearcher.Setup(x => x.GetLatestAwarenessRunDateOfAlertType(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns((DateTime?)null);

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.AreEqual(0, combinedAlertInfo.Count, "List should not be contain any item");
            MockAlertSenderDocumentProvider.Verify(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>()), Times.Once, "Method call should be same.");
        }

        /// <summary>
        /// Scenario:Test method is verifying a non combined process for library alert when no document is available. 
        /// Expectation: Method call should be same.
        ///</summary>
        [TestMethod]
        public void SourceAndCatalogAlertSearchNoResultTest()
        {
            //Arrange
            _target.UserInfo = AppUserInfo;
            _target.IsCombined = false;
            _target.AlertInfo = SourceAndCatalogAlertInfo;
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>())).Returns((AwarenessBoxResponse)null).Verifiable();
            MockAlertSenderSearcher.Setup(x => x.GetLatestAwarenessRunDateOfAlertType(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns((DateTime?)null);
            MockAwarenessBoxCleanup.Setup(x => x.RemoveByAlertId(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(HttpStatusCode.OK).Verifiable();

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.AreEqual(0, combinedAlertInfo.Count, "List should not be contain any item");
            MockAlertSenderDocumentProvider.Verify(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>()), Times.Once, "Method call should be same.");
            MockAwarenessBoxCleanup.Verify(x => x.RemoveByAlertId(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Once, "Method call should be same.");
        }

        /// <summary>
        /// Scenario:Test method is verifying a NoAlertToOwner condition. 
        /// Expectation: Alert process should be skip.
        ///</summary>
        [TestMethod]
        public void NoAlertSendToOwnerTest()
        {
            //Arrange
            _target.UserInfo = AppUserInfo;
            _target.IsCombined = false;
            _target.AlertInfo = SourceAndCatalogAlertInfo1;
            _target.AlertInfo.NoAlertToOwner = true;
            _target.AlertInfo.CopyTo = string.Empty;

            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Verifiable();

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.AreEqual(0, combinedAlertInfo.Count, "List should not be contain any item");
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce, "Method call should be same");
        }

        /// <summary>
        /// Scenario:Test method is verifying when no documents found which were added earlier in awareness-box.
        /// Expectation: Result should be match with all expectation.
        ///</summary>
        [TestMethod]
        public void SourceAndCatalogAlertSearchWhenNoDocumentsFoundWhichWereAddedEarlierTest()
        {
            //Arrange
            _target.UserInfo = AppUserInfo;
            _target.IsCombined = false;
            _target.AlertInfo = SourceAndCatalogAlertInfo;
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>())).Returns(new AwarenessBoxResponse { TotalResult = 0 });
            MockAwarenessBoxCleanup.Setup(x => x.RemoveByAlertId(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(HttpStatusCode.OK);

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.AreEqual(0, combinedAlertInfo.Count);
            MockAlertSenderDocumentProvider.Verify(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>()), Times.Once);
            MockAlertSenderSearcher.Verify(x => x.GetLatestAwarenessRunDateOfAlertType(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<string>>()), Times.Never);
            MockNonCombinedEmailProcessor.Verify(x => x.ProcessNonCombinedAlert(It.IsAny<EmailBuilderParameters>()), Times.Never);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce);
        }

        #endregion

        #region TestData


        /// <summary>
        /// Gets the source and catalog alert information.
        /// </summary>
        /// <value>
        /// The source and catalog alert information.
        /// </value>
        private static Alert SourceAndCatalogAlertInfo
        {
            get
            {
                var alertInfo = new Alert
                {
                    AlertId = 1,
                    UserId = 1,
                    Name = "LA-1",
                    CompanyId = 1,
                    DateCreated = new DateTime(2021, 01, 01, 00, 00, 00),
                    Email = "user1@li.comx",
                    SearchType = SearchType.SourceAndCatalog,
                    IsExternalPreSelectionProfileUsed = false,
                    FilterQueriesItem = new List<string> { "<filterqueries />" },
                    PastPreSelectionProfileData = string.Empty,
                    SearchInfo = new Model.BusinessModel.Awareness.AlertSearchInformation { SearchText = "*", SortBy = string.Empty },
                    CopyTo = string.Empty,
                    NoAlertToOwner = false,
                    CriteriaModifiedOn = null,
                    DateModified = null,
                    MarkDeleted = false,
                    SiteCode = "LI",
                    Frequency = "D",
                    SiteId = 1
                };
                return alertInfo;
            }
        }

        /// <summary>
        /// Gets the source and catalog alert information.
        /// </summary>
        /// <value>
        /// The source and catalog alert information.
        /// </value>
        private static Alert SourceAndCatalogAlertInfo1
        {
            get
            {
                var alertInfo = new Alert
                {
                    AlertId = 1,
                    UserId = 1,
                    Name = "LA-1",
                    CompanyId = 1,
                    DateCreated = new DateTime(2021, 01, 01, 00, 00, 00),
                    Email = "user1@li.comx",
                    SearchType = SearchType.SourceAndCatalog,
                    IsExternalPreSelectionProfileUsed = false,
                    FilterQueriesItem = new List<string> { "<filterqueries />" },
                    PastPreSelectionProfileData = string.Empty,
                    SearchInfo = new Model.BusinessModel.Awareness.AlertSearchInformation { SearchText = "*", SortBy = SourceSortOrder.Name },
                    CopyTo = string.Empty,
                    NoAlertToOwner = false,
                    CriteriaModifiedOn = null,
                    DateModified = null,
                    MarkDeleted = false,
                    SiteCode = "LI",
                    Frequency = "D",
                    SiteId = 1
                };
                return alertInfo;
            }
        }


        /// <summary>
        /// Gets the site information.
        /// </summary>
        /// <value>
        /// The site information.
        /// </value>
        private static AppUserDTO AppUserInfo
        {
            get
            {
                var appUserInfo = new AppUserDTO
                {
                    UserID = 1,
                    FullName = "User 1",
                    Email = "user1@li.comx",
                    CompID = 1,
                };
                return appUserInfo;
            }
        }

        /// <summary>
        /// Gets the search result documents.
        /// </summary>
        /// <value>
        /// The search result documents.
        /// </value>
        private static List<Model.BusinessModel.SearchV2.Document> SearchResultDocuments => new List<Model.BusinessModel.SearchV2.Document> {
            new Model.BusinessModel.SearchV2.Document { Id = "Source-1"},
            new Model.BusinessModel.SearchV2.Document { Id = "Source-10" },
            new Model.BusinessModel.SearchV2.Document { Id = "Source-100" },
            new Model.BusinessModel.SearchV2.Document { Id = "4266059" },
            new Model.BusinessModel.SearchV2.Document { Id = "4266060"},
        };

        #endregion
    }
}
