using LI.AlertsSender.Common;
using LI.AlertsSender.Log;
using LI.AlertsSender.Search;
using LI.AlertsSender.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Awareness;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Net;

namespace LI.AlertsSender.Test.Search
{

    /// <summary>
    /// Default search manager test class
    /// </summary>
    [TestClass]
    public class DefaultSearchManagerTest : TestBase
    {

        #region Properties

        /// <summary>
        /// The _target
        /// </summary>
        private DefaultSearchManager _target;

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
            _target = new DefaultSearchManager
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
        /// Scenario:Test method for verifying a default search. 
        /// Expectation: Combined list should not be null.
        ///</summary>
        [TestMethod]
        public void CombinedAlertTest()
        {
            //Arrange
            _target.UserInfo = Common.TestData.AppUserInfo;
            _target.IsCombined = true;
            _target.AlertInfo = Common.TestData.BasicSearchInfo;

            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsCountForCombined(It.IsAny<AwarenessSentRequest>())).Returns(10);

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.AreEqual(1, combinedAlertInfo.Count, "Count should be same");
        }

        /// <summary>
        /// Scenario:Test method for verifying a NoAlertToOwner condition. 
        /// Expectation: Alert process should be skip.
        ///</summary>
        [TestMethod]
        public void NoAlertSendToOwnerTest()
        {
            //Arrange
            _target.UserInfo = Common.TestData.AppUserInfo;
            _target.IsCombined = false;
            _target.AlertInfo = Common.TestData.BasicSearchInfo;
            _target.AlertInfo.NoAlertToOwner = true;
            _target.AlertInfo.CopyTo = string.Empty;

            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsCountForCombined(It.IsAny<AwarenessSentRequest>())).Returns(10);

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.IsNotNull(combinedAlertInfo, "Expected result should not be null.");
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce, "Method call should be same");
        }

        /// <summary>
        /// Scenario:Test method for verifying when no result document found in solr. 
        /// Expectation: Clean up operation should be performe.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void NoDocumentFoundTest()
        {
            //Arrange
            var expectedlastCheckDate = new DateTime(2015, 04, 18, 14, 17, 04);
            var responseData = new AwarenessBoxResponse();
            _target.UserInfo = Common.TestData.AppUserInfo;
            _target.AlertInfo = Common.TestData.BasicSearchInfo;
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsCountForCombined(It.IsAny<AwarenessSentRequest>())).Returns(10);
            MockAlertSenderSearcher.Setup(x => x.GetLatestAwarenessRunDateOfAlertType(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(expectedlastCheckDate);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>())).Returns(responseData);
            MockAwarenessBoxCleanup.Setup(x => x.RemoveByAlertId(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(HttpStatusCode.OK);

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.IsNotNull(combinedAlertInfo, "Expected result should not be null.");
            Assert.AreEqual(0, combinedAlertInfo.Count, "Expected list count is not same.");
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce, "Document not found for alert - Cleanup operation has been performed for alert.");

        }

        /// <summary>
        /// Scenario:Test method for verifying a non combined process for basic search. 
        /// Expectation: ProcessNonCombinedAlert method should be call.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void NonCombinedForBasicTest()
        {
            //Arrange
            var expectedlastCheckDate = new DateTime(2015, 04, 18, 14, 17, 04);
            var responseData = new AwarenessBoxResponse { TotalResult = 7 };
            responseData.ResultDocuments.AddRange(Common.TestData.SearchResultDocuments);
            _target.UserInfo = Common.TestData.AppUserInfo;
            _target.AlertInfo = Common.TestData.BasicSearchInfo;

            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsCountForCombined(It.IsAny<AwarenessSentRequest>())).Returns(10);
            MockAlertSenderSearcher.Setup(x => x.GetLatestAwarenessRunDateOfAlertType(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(expectedlastCheckDate);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>())).Returns(responseData);


            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.AreEqual(0, combinedAlertInfo.Count, "Expected list count is not same");
            MockNonCombinedEmailProcessor.Verify();
        }

        /// <summary>
        /// Scenario:Test method for verifying a non combined process for dossier search. 
        /// Expectation: ProcessNonCombinedAlert method should be call.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void NonCombinedForDossierTest()
        {
            //Arrange
            var expectedlastCheckDate = new DateTime(2015, 04, 18, 14, 17, 04);
            var responseData = new AwarenessBoxResponse { TotalResult = 7 };
            responseData.ResultDocuments.AddRange(Common.TestData.SearchResultDocuments);
            _target.UserInfo = Common.TestData.AppUserInfo;
            _target.AlertInfo = Common.TestData.DossierSearchInfo;
            MockNonCombinedEmailProcessor.Setup(x => x.ProcessNonCombinedAlert(It.IsAny<EmailBuilderParameters>())).Verifiable();
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsCountForCombined(It.IsAny<AwarenessSentRequest>())).Returns(10);
            MockAlertSenderSearcher.Setup(x => x.GetLatestAwarenessRunDateOfAlertType(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(expectedlastCheckDate);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>())).Returns(responseData);

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.AreEqual(0, combinedAlertInfo.Count, "List should not be contain any item");
            MockNonCombinedEmailProcessor.Verify();
        }

        /// <summary>
        /// Scenario:Test method for verifying a non combined process for ParliamentHistory search. 
        /// Expectation: Method call should be same.
        ///</summary>
        [TestMethod]
        public void ParliamentHistoryTest()
        {
            //Arrange
            _target.UserInfo = Common.TestData.AppUserInfo;
            _target.IsCombined = false;
            _target.AlertInfo = ParliamentHistoryInfo;
            var responseData = new AwarenessBoxResponse { TotalResult = 7 };
            responseData.ResultDocuments.AddRange(Common.TestData.SearchResultDocuments);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>())).Returns(responseData).Verifiable();

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.AreEqual(0, combinedAlertInfo.Count, "List should not be contain any item");
            MockAlertSenderDocumentProvider.Verify(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>()), Times.Once, "Method call should be same.");
        }

        /// <summary>
        /// Scenario:Test method for verifying a non combined process for basic search and alert saved from new search page. 
        /// Expectation: Method call should be same.
        ///</summary>
        [TestMethod]
        public void BasicSearchForNewSearchTest()
        {
            //Arrange
            _target.UserInfo = Common.TestData.AppUserInfo;
            _target.IsCombined = false;
            _target.AlertInfo = BasicSearchInfo;
            var responseData = new AwarenessBoxResponse { TotalResult = 7 };
            responseData.ResultDocuments.AddRange(Common.TestData.SearchResultDocuments);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>())).Returns(responseData).Verifiable();

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.AreEqual(0, combinedAlertInfo.Count, "List should not be contain any item");
            MockAlertSenderDocumentProvider.Verify(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>()), Times.Once, "Method call should be same.");
        }

        /// <summary>
        /// Scenario: Process non combined basic search alert 
        /// only for exclusive users (copyTo). 
        /// Expectation: ProcessNonCombinedAlert method should be call.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void NonCombinedExclusiveUsersTest()
        {
            //Arrange
            var expectedlastCheckDate = new DateTime(2015, 04, 18, 14, 17, 04);
            var responseData = new AwarenessBoxResponse { TotalResult = 5 };
            responseData.ResultDocuments.AddRange(Common.TestData.SearchResultDocuments);
            _target.UserInfo = Common.TestData.AppUserInfo;
            _target.AlertInfo = Common.TestData.BasicSearchInfo;
            _target.AlertInfo.CopyTo = "user1@testcompany.xyz";
            _target.AlertInfo.NoAlertToOwner = true;
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsCountForCombined(It.IsAny<AwarenessSentRequest>())).Returns(10);
            MockAlertSenderSearcher.Setup(x => x.GetLatestAwarenessRunDateOfAlertType(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(expectedlastCheckDate);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>())).Returns(responseData);


            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.AreEqual(0, combinedAlertInfo.Count, "Expected list count is not same");
            MockNonCombinedEmailProcessor.Verify();
        }

        /// <summary>
        /// Scenario: Process combined basic search alert 
        /// only for exclusive users (copyTo). 
        /// Expectation: ProcessCombinedAlert method should be call.
        ///</summary>
        [TestMethod]
        public void CombinedExclusiveUsersTest()
        {
            //Arrange
            _target.UserInfo = Common.TestData.AppUserInfo;
            _target.IsCombined = true;
            _target.AlertInfo = Common.TestData.BasicSearchInfo;
            _target.AlertInfo.CopyTo = "user1@testcompany.xyz";
            var responseData = new AwarenessBoxResponse { TotalResult = 7 };
            responseData.ResultDocuments.AddRange(Common.TestData.SearchResultDocuments);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsCountForCombined(It.IsAny<AwarenessSentRequest>())).Returns(10);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>())).Returns(responseData);

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.AreEqual(1, combinedAlertInfo.Count, "Count should be same");
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the parliament history information.
        /// </summary>
        /// <value>
        /// The parliament history information.
        /// </value>
        private static Alert ParliamentHistoryInfo
        {
            get
            {
                var alertInfo = new Alert
                {
                    AlertId = 8103,
                    UserId = 11810,
                    Name = "Alert-ParliamentHistory",
                    CompanyId = 2,
                    DateCreated = new DateTime(2014, 01, 01, 11, 07, 41),
                    Email = "test@li.comx",
                    SearchType = SearchType.ParliamentHistory,
                    IsExternalPreSelectionProfileUsed = false,
                    FilterQueriesItem = null,
                    PastPreSelectionProfileData = string.Empty,
                    SearchInfo = new Model.BusinessModel.Awareness.AlertSearchInformation { DocumentId = "13745104", SpecialFeatureName = SpecialFeatureLinkType.LawHistory },
                    CopyTo = string.Empty,
                    NoAlertToOwner = false,
                    CriteriaModifiedOn = null,
                    DateModified = null,
                    MarkDeleted = false,
                    SiteCode = "LI",
                    Frequency = "D"
                };
                return alertInfo;
            }
        }

        /// <summary>
        /// Gets the basic search information.
        /// </summary>
        /// <value>
        /// The basic search information.
        /// </value>
        private static Alert BasicSearchInfo
        {
            get
            {
                var alertInfo = new Alert
                {
                    AlertId = 7423,
                    UserId = 11810,
                    Name = "Alert-20122014-MVC-1",
                    CompanyId = 2,
                    DateCreated = new DateTime(2014, 12, 20, 16, 21, 43),
                    Email = "test@li.comx",
                    SearchType = SearchType.Basic,
                    IsExternalPreSelectionProfileUsed = false,
                    FilterQueriesItem = new List<string> { "Source:(\"AB\" OR \"Eerste Kamer \\- Stenografische Verslagen\" OR \"NTFR\" OR \"Overheid.nl\" OR \"Parlando\" OR \"Pensioen Actief\" OR \"Rijksoverheid.nl\" OR \"Statengeneraaldigitaal.nl\" OR \"VN\")" },
                    PastPreSelectionProfileData = string.Empty,
                    SearchInfo = new Model.BusinessModel.Awareness.AlertSearchInformation { SearchText = "recht", SortBy = "score", Breadcrumb = "Alle resultaten > Persoonlijke filters : only meta filter > 2010-heden, 2000-2009, 1990-1999, 1980-1989, <1980, AB, Eerste Kamer - Stenografische Verslagen, NTFR, Overheid.nl, Parlando, Pensioen Actief, Rijksoverheid.nl, Statengeneraaldigitaal.nl, VN" },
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

        #endregion
    }

}
