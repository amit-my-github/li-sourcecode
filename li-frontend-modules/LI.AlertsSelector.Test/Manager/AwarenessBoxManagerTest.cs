using LI.AlertsSelector.Log;
using LI.AlertsSelector.Test.TestConfiguration;
using LI.BusinessLayer.Awareness;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Awareness;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.AlertsSelector.Test.Manager
{
    /// <summary>
    /// Awareness box manager test class
    /// </summary>
    [TestClass]
    public class AwarenessBoxManagerTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>
        private IAwarenessBoxManager _target;

        /// <summary>
        /// The mock awareness sent provider
        /// </summary>
        private Mock<IAwarenessSentProvider> _mockAwarenessSentProvider;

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
            _mockAwarenessSentProvider = new Mock<IAwarenessSentProvider>();
            _target = new AwarenessBoxManager
            {
                AlertSelectorDossierManager = MockAlertSelectorDossierManager.Object,
                Awareness = MockAwareness.Object,
                AlertSelectorDocumentProvider = MockAlertSelectorDocumentProvider.Object,
                AlertSelectorUserProvider = MockAlertSelectorUserProvider.Object,
                AwarenessSentProvider = _mockAwarenessSentProvider.Object,
                Logger = MockLogger.Object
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
        /// Scenario: Method for verifying an entry in awareness box. 
        /// Expectation: Expected method call should be same.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateTest()
        {
            //Arrange
            var processed = new List<string> { "1", "2" };
            var sharedUsers = new List<int> { 11195, 11062 };
            var actualGeneratedViewIds = new List<string>();
            var actualDocuments = new List<Model.BusinessModel.SearchV2.Document>();
            MockAlertSelectorUserProvider.Setup(x => x.GetSubscribedSharedUsers(It.IsAny<int>())).Returns(sharedUsers);
            MockAlertSelectorDocumentProvider.Setup(x => x.GetProcessedDocument(It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(processed);
            MockAwareness.Setup(x => x.RemoveDuplicate(It.IsAny<int>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>(), It.IsAny<ICollection<string>>())).Returns(Common.TestData.DuplicateDocuments);
            MockAwareness.Setup(x => x.UpdateAwarenessBox(It.IsAny<AddAwarenessDocumentRequest>())).Callback((AddAwarenessDocumentRequest request) =>
            {
                actualDocuments.AddRange(request.Documents);
                actualGeneratedViewIds.Add(request.ViewId);
            });
            MockAlertSelectorDossierManager.Setup(x => x.FillDossierDocumentWithAlertDocument(It.IsAny<List<DossierHeaderAlertMappingDTO>>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>(), It.IsAny<int>(), It.IsAny<string>()));
            MockAlertSelectorDossierManager.Setup(x => x.GetDossierAlertMapping(It.IsAny<int>())).Returns(new List<DossierHeaderAlertMappingDTO> { new DossierHeaderAlertMappingDTO { ID = 185 } });
            var alert = Common.TestData.BasicSearchInfo;
            alert.ConnectedWithNewsletter = true;
            var viewIds = new List<string>
            {
                "f7132c41-429c-4f77-a95a-8ed5d6db71eb",
                "e61f43e4-2e26-4a63-af3d-1bba7cbfef37",
                "1a316b81-c716-4d51-b65c-7c59682216af"
            };
            _mockAwarenessSentProvider.SetupSequence(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>())).Returns(viewIds.ElementAt(0)).Returns(viewIds.ElementAt(1)).Returns(viewIds.ElementAt(2));
            var uniqueUsers = sharedUsers;
            uniqueUsers.Add(alert.UserId);
            var expectedCountOfGettingUnsentViewId = uniqueUsers.Distinct().Count();

            //Act
            _target.Update(alert, Common.TestData.SearchResultDocuments, null, Common.TestData.SiteInformation.Code, false);

            //Assert
            Assert.AreEqual(expectedCountOfGettingUnsentViewId, actualGeneratedViewIds.Distinct().ToList().Count);
            _mockAwarenessSentProvider.Verify(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>()), Times.Exactly(expectedCountOfGettingUnsentViewId));
            CollectionAssert.AreEqual(viewIds.ToArray(), actualGeneratedViewIds.ToArray());
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce, "Info method should be call once when no search result found during alert processing");
            Assert.AreEqual(new DateTime(2014, 09, 04, 06, 26, 30), actualDocuments.ElementAt(0).Timestamp, "Resulted Timestamp should be same");
            Assert.AreEqual(new DateTime(2014, 09, 04, 06, 26, 31), actualDocuments.ElementAt(1).Timestamp, "Resulted Timestamp should be same");
        }

        /// <summary>
        /// Scenario: Method for verifying an entry in awareness box when source alert is being set to send separate cc for each source. 
        /// Expectation: Expected method call should be same.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateForSourceBasedAlertWithIsSeparateSourceNotificationTest()
        {
            //Arrange
            const string displayCode = "JOR";
            var processed = new List<string> { "1", "2" };
            var actualDocuments = new List<Model.BusinessModel.SearchV2.Document>();
            MockAlertSelectorUserProvider.Setup(x => x.GetSubscribedSharedUsers(It.IsAny<int>())).Returns(new List<int>());
            MockAlertSelectorDocumentProvider.Setup(x => x.GetProcessedDocument(It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(processed);
            MockAwareness.Setup(x => x.RemoveDuplicate(It.IsAny<int>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>(), It.IsAny<ICollection<string>>())).Returns(Common.TestData.DuplicateDocuments);
            MockAwareness.Setup(x => x.UpdateAwarenessBox(It.IsAny<AddAwarenessDocumentRequest>())).Callback((AddAwarenessDocumentRequest request) => { actualDocuments.AddRange(request.Documents); });
            MockAlertSelectorDossierManager.Setup(x => x.FillDossierDocumentWithAlertDocument(It.IsAny<List<DossierHeaderAlertMappingDTO>>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>(), It.IsAny<int>(), It.IsAny<string>()));
            MockAlertSelectorDossierManager.Setup(x => x.GetDossierAlertMapping(It.IsAny<int>())).Returns(new List<DossierHeaderAlertMappingDTO> { new DossierHeaderAlertMappingDTO { ID = 185 } });
            var alert = Common.TestData.SourceSearchInfo;
            alert.IsSeparateCc = true;
            alert.ConnectedWithNewsletter = true;
            var viewIds = new List<string>
            {
                "f7132c41-429c-4f77-a95a-8ed5d6db71eb"
            };
            var actualSource = string.Empty;
            _mockAwarenessSentProvider.Setup(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>())).Callback((AwarenessSentRequest request) => { actualSource = request?.Source; }).Returns(viewIds.ElementAt(0));

            //Act
            _target.Update(alert, Common.TestData.SearchResultDocuments, displayCode, Common.TestData.SiteInformation.Code, false);

            //Assert
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualSource));
            Assert.AreEqual("JOR", actualSource);
            _mockAwarenessSentProvider.Verify(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>()), Times.Once);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce, "Info method should be call once when no search result found during alert processing");
            Assert.AreEqual(new DateTime(2014, 09, 04, 06, 26, 30), actualDocuments.ElementAt(0).Timestamp, "Resulted Timestamp should be same");
            Assert.AreEqual(new DateTime(2014, 09, 04, 06, 26, 31), actualDocuments.ElementAt(1).Timestamp, "Resulted Timestamp should be same");
        }

        /// <summary>
        /// Scenario: Method for verifying an entry in awareness box when source alert is being not set to send separate cc for each source.
        /// Expectation: Expected method call should be same.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateForSourceBasedAlertWithIsNotSeparateSourceNotificationTest()
        {
            //Arrange
            const string displayCode = "JOR";
            var processed = new List<string> { "1", "2" };
            var actualDocuments = new List<Model.BusinessModel.SearchV2.Document>();
            MockAlertSelectorUserProvider.Setup(x => x.GetSubscribedSharedUsers(It.IsAny<int>())).Returns(new List<int>());
            MockAlertSelectorDocumentProvider.Setup(x => x.GetProcessedDocument(It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(processed);
            MockAwareness.Setup(x => x.RemoveDuplicate(It.IsAny<int>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>(), It.IsAny<ICollection<string>>())).Returns(Common.TestData.DuplicateDocuments);
            MockAwareness.Setup(x => x.UpdateAwarenessBox(It.IsAny<AddAwarenessDocumentRequest>())).Callback((AddAwarenessDocumentRequest request) => { actualDocuments.AddRange(request.Documents); });
            MockAlertSelectorDossierManager.Setup(x => x.FillDossierDocumentWithAlertDocument(It.IsAny<List<DossierHeaderAlertMappingDTO>>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>(), It.IsAny<int>(), It.IsAny<string>()));
            MockAlertSelectorDossierManager.Setup(x => x.GetDossierAlertMapping(It.IsAny<int>())).Returns(new List<DossierHeaderAlertMappingDTO> { new DossierHeaderAlertMappingDTO { ID = 185 } });
            var alert = Common.TestData.SourceSearchInfo;
            alert.IsSeparateCc = false;
            alert.ConnectedWithNewsletter = true;
            var actualSource = string.Empty;
            _mockAwarenessSentProvider.Setup(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>())).Callback((AwarenessSentRequest request) => { actualSource = request?.Source; }).Returns("f7132c41-429c-4f77-a95a-8ed5d6db71eb");

            //Act
            _target.Update(alert, Common.TestData.SearchResultDocuments, displayCode, Common.TestData.SiteInformation.Code, false);

            //Assert
            Assert.IsNull(actualSource);
            _mockAwarenessSentProvider.Verify(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>()), Times.Once);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce, "Info method should be call once when no search result found during alert processing");
            Assert.AreEqual(new DateTime(2014, 09, 04, 06, 26, 30), actualDocuments.ElementAt(0).Timestamp, "Resulted Timestamp should be same");
            Assert.AreEqual(new DateTime(2014, 09, 04, 06, 26, 31), actualDocuments.ElementAt(1).Timestamp, "Resulted Timestamp should be same");
        }

        /// <summary>
        /// Scenario: Method for verifying an no alert to owner is set and alert is not connected with newsletter. So, skip entry in an awareness box. 
        /// Expectation: Expected method call should be same.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void NoAlertToOwnerTest()
        {
            //Arrange
            MockAlertSelectorUserProvider.Setup(x => x.GetSubscribedSharedUsers(It.IsAny<int>())).Returns(new List<int> { 11195, 11062 });
            MockAlertSelectorDossierManager.Setup(x => x.FillDossierDocumentWithAlertDocument(It.IsAny<List<DossierHeaderAlertMappingDTO>>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>(), It.IsAny<int>(), It.IsAny<string>()));
            MockAlertSelectorDossierManager.Setup(x => x.GetDossierAlertMapping(It.IsAny<int>())).Returns(new List<DossierHeaderAlertMappingDTO> { new DossierHeaderAlertMappingDTO { ID = 185 } });
            var alert = Common.TestData.BasicSearchInfo;
            alert.CopyTo = string.Empty;
            alert.NoAlertToOwner = true;
            alert.ConnectedWithNewsletter = false;
            var viewIds = new List<string>
            {
                "f7132c41-429c-4f77-a95a-8ed5d6db71eb",
                "e61f43e4-2e26-4a63-af3d-1bba7cbfef37"
            };
            _mockAwarenessSentProvider.SetupSequence(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>())).Returns(viewIds.ElementAt(0)).Returns(viewIds.ElementAt(1));

            //Act
            _target.Update(alert, Common.TestData.SearchResultDocuments, null, Common.TestData.SiteInformation.Code, false);

            //Assert
            _mockAwarenessSentProvider.Verify(x => x.GetUnsentViewIdOfAlert(It.Is<AwarenessSentRequest>(y => y.UserId == alert.UserId)), Times.Never);
            _mockAwarenessSentProvider.Verify(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>()), Times.Exactly(2));
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce, "Log Information method should be called when no subsite code exist");
        }

        /// <summary>
        /// Scenario: Method for verifying a log entry of new document not found. 
        /// Expectation: Expected method call should be same.
        ///</summary>
        [TestMethod]
        public void UpdateNewDocumentNotFoundTest()
        {
            //Arrange
            var alert = Common.TestData.BasicSearchInfo;
            alert.ConnectedWithNewsletter = true;
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>()));

            //Act
            _target.Update(alert, null, null, Common.TestData.SiteInformation.Code, false);

            //Assert

            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.Once, "Info method should be call once when no search result found during alert processing");

        }

        /// <summary>
        /// Scenario: Method for verifying a log entry, "new document not found", after removing duplicate entries. 
        /// Expectation: Expected method call should be same.
        ///</summary>
        [TestMethod]
        public void UpdateDuplicateDocumentFoundTest()
        {
            //Arrange
            var processed = new List<string> { "7675130", "27650291", "7668685", "7663982", "7664221" };
            MockAlertSelectorUserProvider.Setup(x => x.GetSubscribedSharedUsers(It.IsAny<int>())).Returns(new List<int>());
            MockAlertSelectorDocumentProvider.Setup(x => x.GetProcessedDocument(It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(processed);
            MockAwareness.Setup(x => x.RemoveDuplicate(It.IsAny<int>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>(), It.IsAny<ICollection<string>>())).Returns(new List<Model.BusinessModel.SearchV2.Document>());
            var alert = Common.TestData.BasicSearchInfo;
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>()));

            //Act
            _target.Update(alert, Common.TestData.SearchResultDocuments, null, Common.TestData.SiteInformation.Code, false);

            //Assert
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.Exactly(2), "Info method should be call once when no search result found during alert processing");

        }

        #endregion

    }
}
