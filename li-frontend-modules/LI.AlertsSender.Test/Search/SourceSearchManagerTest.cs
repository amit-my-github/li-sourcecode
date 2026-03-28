using LI.AlertsSender.Common;
using LI.AlertsSender.Log;
using LI.AlertsSender.Search;
using LI.AlertsSender.Test.TestConfiguration;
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
    /// Source search manager test class
    /// </summary>
    [TestClass]
    public class SourceSearchManagerTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>
        private SourceSearchManager _target;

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
            _target = new SourceSearchManager
            {
                Logger = MockLogger.Object,
                AlertSenderSearcher = MockAlertSenderSearcher.Object,
                NonCombinedEmailProcessor = MockNonCombinedEmailProcessor.Object,
                PublicationTitleCaching = MockPublicationTitleCaching.Object,
                AwarenessBoxCleanup = MockAwarenessBoxCleanup.Object,
                AlertSenderDocumentProvider = MockAlertSenderDocumentProvider.Object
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
        /// Scenario: Test method for verifying a search for every source. 
        /// Expectation: Expected result count should me same.
        ///</summary>
        [TestMethod]
        public void CombinedAlertWithSeparateSourceNotificationTest()
        {
            //Arrange
            _target.UserInfo = Common.TestData.AppUserInfo;
            _target.IsCombined = true;
            _target.AlertInfo = Common.TestData.SourceInfo;
            _target.AlertInfo.IsSeparateCc = true;
            MockAlertSenderSearcher.Setup(x => x.GetTitleInformationFromSolr(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string> { "NJ", "IER", "BNB" });
            var actualSources = new List<string>();
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsCountForCombined(It.IsAny<AwarenessSentRequest>())).Callback((AwarenessSentRequest request) =>
            {
                actualSources.Add(request.Source);
            }).Returns(10);

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.IsTrue(actualSources.Count == 3);
            Assert.AreEqual(3, combinedAlertInfo.Count, "Count should be same");
        }

        /// <summary>
        /// Scenario: Test method for verifying a search with all source at once based on separate source notification sets off. 
        /// Expectation: Expected result count should me same.
        ///</summary>
        [TestMethod]
        public void CombinedAlertWithoutSeparateSourceNotificationTest()
        {
            //Arrange
            _target.UserInfo = Common.TestData.AppUserInfo;
            _target.IsCombined = true;
            _target.AlertInfo = Common.TestData.SourceInfo;
            _target.AlertInfo.IsSeparateCc = false;
            string actualSource = null;
            MockAlertSenderSearcher.Setup(x => x.GetTitleInformationFromSolr(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string> { "NJ", "IER", "BNB" });
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsCountForCombined(It.IsAny<AwarenessSentRequest>())).Callback((AwarenessSentRequest request) =>
            {
                actualSource = request.Source;
            }).Returns(10);

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.IsNull(actualSource);
            Assert.AreEqual(1, combinedAlertInfo.Count, "Count should be same");
        }


        /// <summary>
        /// Scenario: Test method for verifying a NoAlertToOwner condition. 
        /// Expectation: Alert process should be skipped.
        ///</summary>
        [TestMethod]
        public void NoAlertSendToOwnerTest()
        {
            //Arrange
            _target.UserInfo = Common.TestData.AppUserInfo;
            _target.IsCombined = false;
            _target.AlertInfo = Common.TestData.SourceInfo;
            _target.AlertInfo.NoAlertToOwner = true;
            _target.AlertInfo.CopyTo = string.Empty;
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsCountForCombined(It.IsAny<AwarenessSentRequest>())).Returns(10);
            MockAlertSenderSearcher.Setup(x => x.GetTitleInformationFromSolr(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string> { "NJ", "IER", "BNB" });

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.IsNotNull(combinedAlertInfo, "Expected result should not be null.");
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce, "Method call should be same");
        }


        /// <summary>
        /// Scenario: Test method for verifying when no result document found in solr. 
        /// Expectation: Clean up operation should be performed.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void NoDocumentFoundTest()
        {
            //Arrange
            var expectedLastCheckDate = new DateTime(2015, 04, 18, 14, 17, 04);
            var responseData = new AwarenessBoxResponse();
            _target.UserInfo = Common.TestData.AppUserInfo;
            _target.AlertInfo = Common.TestData.SourceInfo;
            _target.AlertInfo.IsSeparateCc = true;
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsCountForCombined(It.IsAny<AwarenessSentRequest>())).Returns(10);
            MockAlertSenderSearcher.Setup(x => x.GetLatestAwarenessRunDateOfAlertType(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(expectedLastCheckDate);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>())).Returns(responseData);
            MockAlertSenderSearcher.Setup(x => x.GetTitleInformationFromSolr(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string> { "NJ", "IER", "BNB" });
            MockAwarenessBoxCleanup.Setup(x => x.RemoveByAlertId(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>())).Returns(HttpStatusCode.OK).Verifiable();

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.AreEqual(0, combinedAlertInfo.Count, "Combined list should not contain any item.");
            MockAwarenessBoxCleanup.Verify(x => x.RemoveByAlertId(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>()), Times.Exactly(3));
        }


        /// <summary>
        /// Scenario: Test method for verifying a non combined process with IsSeparateCc true. 
        /// Expectation: ProcessNonCombinedAlert method should be called.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void NonCombinedForSeparateCcTest()
        {
            //Arrange
            var expectedLastCheckDate = new DateTime(2015, 04, 18, 14, 17, 04);
            var responseData = new AwarenessBoxResponse { TotalResult = 7 };
            responseData.ResultDocuments.AddRange(Common.TestData.SearchResultDocuments);
            _target.UserInfo = Common.TestData.AppUserInfo;
            _target.AlertInfo = Common.TestData.SourceInfo;
            _target.AlertInfo.IsSeparateCc = true;

            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsCountForCombined(It.IsAny<AwarenessSentRequest>())).Returns(10);
            MockAlertSenderSearcher.Setup(x => x.GetLatestAwarenessRunDateOfAlertType(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(expectedLastCheckDate);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>())).Returns(responseData);
            MockAlertSenderSearcher.Setup(x => x.GetTitleInformationFromSolr(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string> { "NJ", "NJF", "BNB" });
            MockPublicationTitleCaching.Setup(x => x.GetPublicationTitle(It.IsAny<string>())).Returns(Common.TestData.PublicationTitle);

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.AreEqual(0, combinedAlertInfo.Count, "Combined list should not contain any item.");
            MockNonCombinedEmailProcessor.Verify(x => x.ProcessNonCombinedAlert(It.IsAny<EmailBuilderParameters>()), Times.Exactly(3));
        }


        /// <summary>
        /// Scenario: Test method for verifying a non combined process. 
        /// Expectation: ProcessNonCombinedAlert method should be called.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void NonCombinedTest()
        {
            //Arrange
            var expectedLastCheckDate = new DateTime(2015, 04, 18, 14, 17, 04);
            var responseData = new AwarenessBoxResponse { TotalResult = 7 };
            responseData.ResultDocuments.AddRange(Common.TestData.SearchResultDocuments);
            _target.UserInfo = Common.TestData.AppUserInfo;
            _target.AlertInfo = Common.TestData.SourceInfo;
            _target.AlertInfo.IsSeparateCc = false;
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsCountForCombined(It.IsAny<AwarenessSentRequest>())).Returns(10);
            MockAlertSenderSearcher.Setup(x => x.GetLatestAwarenessRunDateOfAlertType(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(expectedLastCheckDate);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>())).Returns(responseData);
            MockAlertSenderSearcher.Setup(x => x.GetTitleInformationFromSolr(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string> { "NJ", "NJF", "BNB" });
            MockPublicationTitleCaching.Setup(x => x.GetPublicationTitle(It.IsAny<string>())).Returns(Common.TestData.PublicationTitle);
            MockNonCombinedEmailProcessor.Setup(x => x.ProcessNonCombinedAlert(It.IsAny<EmailBuilderParameters>())).Verifiable();

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            MockNonCombinedEmailProcessor.Verify(x => x.ProcessNonCombinedAlert(It.IsAny<EmailBuilderParameters>()), Times.Exactly(1));
            Assert.AreEqual(0, combinedAlertInfo.Count, "Combined list should not contain any item.");
        }

        /// <summary>
        /// Scenario: Test method for verifying a non combined process and non separated copy per source. 
        /// Expectation: ProcessNonCombinedAlert method should be called and getting documents with sources.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void NonCombinedWithNonSeparateCcTest()
        {
            //Arrange
            AwarenessBoxRequest actualGetDocumentsForAwarenessItemRequest = null;
            var expectedLastCheckDate = new DateTime(2015, 04, 18, 14, 17, 04);
            var responseData = new AwarenessBoxResponse { TotalResult = 7 };
            responseData.ResultDocuments.AddRange(Common.TestData.SearchResultDocuments);
            _target.UserInfo = Common.TestData.AppUserInfo;
            _target.AlertInfo = Common.TestData.SourceInfo;
            _target.AlertInfo.IsSeparateCc = false;
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsCountForCombined(It.IsAny<AwarenessSentRequest>())).Returns(10);
            MockAlertSenderSearcher.Setup(x => x.GetLatestAwarenessRunDateOfAlertType(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(expectedLastCheckDate);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>())).Callback((AwarenessBoxRequest requestData) => { actualGetDocumentsForAwarenessItemRequest = requestData; }).Returns(responseData);
            MockAlertSenderSearcher.Setup(x => x.GetTitleInformationFromSolr(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string> { "NJ", "NJF", "BNB" });
            MockPublicationTitleCaching.Setup(x => x.GetPublicationTitle(It.IsAny<string>())).Returns(Common.TestData.PublicationTitle);
            MockNonCombinedEmailProcessor.Setup(x => x.ProcessNonCombinedAlert(It.IsAny<EmailBuilderParameters>())).Verifiable();

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.IsNotNull(actualGetDocumentsForAwarenessItemRequest);
            Assert.IsFalse(actualGetDocumentsForAwarenessItemRequest.Source.HasItem());
            MockNonCombinedEmailProcessor.Verify(x => x.ProcessNonCombinedAlert(It.IsAny<EmailBuilderParameters>()), Times.Exactly(1));
            Assert.AreEqual(0, combinedAlertInfo.Count, "Combined list should not contain any item.");
        }

        /// <summary>
        /// Scenario: Process non combined source search alert 
        /// only for exclusive users (copyTo). 
        /// Expectation: ProcessCombinedAlert method should be call.
        ///</summary>
        [TestMethod]
        public void NonCombinedExclusiveUsersTest()
        {
            //Arrange
            var responseData = new AwarenessBoxResponse { TotalResult = 7 };
            responseData.ResultDocuments.AddRange(Common.TestData.SearchResultDocuments);
            _target.UserInfo = Common.TestData.AppUserInfo;
            _target.IsCombined = false;
            _target.AlertInfo = Common.TestData.SourceInfo;
            _target.AlertInfo.NoAlertToOwner = true;
            _target.AlertInfo.CopyTo = "user1@testcompany.xyz";
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsCountForCombined(It.IsAny<AwarenessSentRequest>())).Returns(10);
            MockAlertSenderSearcher.Setup(x => x.GetTitleInformationFromSolr(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string> { "NJ", "IER", "BNB" });
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>())).Returns(responseData);

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.AreEqual(0, combinedAlertInfo.Count, "Expected list count is not same");
            MockNonCombinedEmailProcessor.Verify();
        }

        /// <summary>
        /// Scenario: Process combined source search alert 
        /// only for exclusive users (copyTo). 
        /// Expectation: Combined alert info count should be same.
        ///</summary>
        [TestMethod]
        public void CombinedExclusiveUsersTest()
        {
            //Arrange
            EmailBuilderParameters emailBuilderParameters = null;
            var responseData = new AwarenessBoxResponse { TotalResult = 7 };
            responseData.ResultDocuments.AddRange(Common.TestData.SearchResultDocuments);
            _target.UserInfo = Common.TestData.AppUserInfo;
            _target.IsCombined = true;
            _target.AlertInfo = Common.TestData.SourceInfo;
            _target.AlertInfo.IsSeparateCc = true;
            _target.AlertInfo.CopyTo = "user1@testcompany.xyz";
            MockAlertSenderSearcher.Setup(x => x.GetTitleInformationFromSolr(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string> { "NJ", "IER", "BNB" });
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsCountForCombined(It.IsAny<AwarenessSentRequest>())).Returns(10);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>())).Returns(responseData);
            MockNonCombinedEmailProcessor.Setup(x => x.ProcessNonCombinedAlert(It.IsAny<EmailBuilderParameters>())).Callback((EmailBuilderParameters parameters) => { emailBuilderParameters = parameters; });

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.IsNotNull(emailBuilderParameters);
            Assert.IsTrue(emailBuilderParameters.CopyToExclusive);
            Assert.IsTrue(emailBuilderParameters.SendToOwnerExclusive);
            Assert.AreEqual(3, combinedAlertInfo.Count, "Count should be same");
        }

        /// <summary>
        /// Scenario: Process combined source search alert with catalog document. 
        /// Expectation: Combined alert info count should be same.
        ///</summary>
        [TestMethod]
        public void CombinedWithCatalogDocumentsTest()
        {
            //Arrange
            var responseData = new AwarenessBoxResponse { TotalResult = 2 };
            responseData.ResultDocuments.AddRange(SearchResultCatalogDocuments);
            _target.UserInfo = Common.TestData.AppUserInfo;
            _target.IsCombined = true;
            _target.AlertInfo = Common.TestData.SourceInfo;
            _target.AlertInfo.CopyTo = "user1@testcompany.xyz";
            _target.IsCombined = true;
            _target.IsCollection = true;
            _target.IsCollectionHasCatalogDocument = true;
            MockAlertSenderSearcher.Setup(x => x.GetTitleInformationFromSolr(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string>());
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsCountForCombined(It.IsAny<AwarenessSentRequest>())).Returns(2);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>())).Returns(responseData);

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.AreEqual(1, combinedAlertInfo.Count, "Count should be same");
        }

        /// <summary>
        /// Scenario: Test method for verifying a NoAlertToOwner condition. 
        /// Expectation: Alert process should be skipped.
        ///</summary>
        [TestMethod]
        public void NonCombinedWithNoAlertSendToOwnerTest()
        {
            //Arrange
            var responseData = new AwarenessBoxResponse { TotalResult = 2 };
            responseData.ResultDocuments.AddRange(SearchResultCatalogDocuments);
            _target.UserInfo = Common.TestData.AppUserInfo;
            _target.IsCombined = false;
            _target.AlertInfo = Common.TestData.SourceInfo;
            _target.AlertInfo.NoAlertToOwner = true;
            _target.AlertInfo.CopyTo = "abc@li.comx";
            _target.IsCombined = true;
            _target.IsCollection = true;
            _target.IsCollectionHasCatalogDocument = true;
            MockNonCombinedEmailProcessor.Setup(x => x.ProcessNonCombinedAlert(It.IsAny<EmailBuilderParameters>())).Verifiable();
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsCountForCombined(It.IsAny<AwarenessSentRequest>())).Returns(2);
            MockAlertSenderSearcher.Setup(x => x.GetTitleInformationFromSolr(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string>());
            MockAlertSenderDocumentProvider.Setup(x => x.GetDocumentsForAwarenessItem(It.IsAny<AwarenessBoxRequest>())).Returns(responseData);

            //Act
            var combinedAlertInfo = _target.ProcessSearch();

            //Assert
            Assert.AreEqual(0, combinedAlertInfo.Count, "Expected result should not be null.");
            MockNonCombinedEmailProcessor.Verify(x => x.ProcessNonCombinedAlert(It.IsAny<EmailBuilderParameters>()), Times.Exactly(1));
            MockNonCombinedEmailProcessor.Verify();
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the search result catalog documents.
        /// </summary>
        /// <value>
        /// The search result catalog documents.
        /// </value>
        private static ICollection<Model.BusinessModel.SearchV2.Document> SearchResultCatalogDocuments => new List<Model.BusinessModel.SearchV2.Document> {
            new Model.BusinessModel.SearchV2.Document { Id = "7675130" },
            new Model.BusinessModel.SearchV2.Document { Id = "7650291" }
        };

        #endregion
    }
}
