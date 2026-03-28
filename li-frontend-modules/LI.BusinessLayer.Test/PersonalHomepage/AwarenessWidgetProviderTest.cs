using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.SearchV2;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using SearchType = LI.Core.Common.Constants.SearchType;

namespace LI.BusinessLayer.Test.PersonalHomepage
{
    /// <summary>
    /// Awareness widget provider test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class AwarenessWidgetProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAwarenessWidgetProvider _target;

        /// <summary>
        /// The mock homepage awareness repository
        /// </summary>
        private Mock<IHomepageAwarenessRepository> _mockHomepageAwarenessRepository;

        /// <summary>
        /// The _mock alert authorization
        /// </summary>
        private Mock<IAlertAuthorization> _mockAlertAuthorization;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock alert search information parser
        /// </summary>
        private Mock<IAlertSearchInformationParser> _mockAlertSearchInformationParser;

        /// <summary>
        /// The awareness widget unit of work
        /// </summary>
        private IAwarenessWidgetUnitOfWork _awarenessWidgetUnitOfWork;

        /// <summary>
        /// The mock awareness sent repository
        /// </summary>
        private Mock<IAwarenessSentRepository> _mockAwarenessSentRepository;

        /// <summary>
        /// The mock awareness sent provider
        /// </summary>
        private Mock<IAwarenessSentProvider> _mockAwarenessSentProvider;

        /// <summary>
        /// The mock search executor
        /// </summary>
        private Mock<ISearchExecutor> _mockSearchExecutor;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock source list searcher
        /// </summary>
        private Mock<ISourceListSearcher> _mockSourceListSearcher;

        #endregion

        #region Properties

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
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAlertAuthorization = new Mock<IAlertAuthorization>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockAlertSearchInformationParser = new Mock<IAlertSearchInformationParser>();
            _mockAwarenessSentRepository = new Mock<IAwarenessSentRepository>();
            _mockHomepageAwarenessRepository = new Mock<IHomepageAwarenessRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _awarenessWidgetUnitOfWork = new AwarenessWidgetUnitOfWork(_mockHomepageAwarenessRepository.Object, _mockUserPreferencesRepository.Object, _mockAlertRepository.Object, _mockAwarenessSentRepository.Object, _mockDossierRepository.Object, _mockAppUserRepository.Object);
            _mockAwarenessSentProvider = new Mock<IAwarenessSentProvider>();
            _mockSourceListSearcher = new Mock<ISourceListSearcher>();
            _mockSearchExecutor = new Mock<ISearchExecutor>();
            _target = new AwarenessWidgetProvider(SubSiteCode.LegalIntelligence, _awarenessWidgetUnitOfWork, _mockAlertAuthorization.Object, _mockAlertSearchInformationParser.Object, _mockAwarenessSentProvider.Object, _mockSearchExecutor.Object, _mockSourceListSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };

        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Method is verifying the information of newly added documents in alert widgets.
        /// Expectation: Document count and document send date should be same.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetInformationOfNewlyAddedDocumentsTest()
        {
            //Arrange 
            var request = new AwarenessNewDocumentsRequest
            {
                UserId = 1,
                AlertId = 1
            };
            var awarenessSent = new AwarenessSentDTO
            {
                ViewId = "f7132c41-429c-4f77-a95a-8ed5d6db71eb"

            };
            var searchResponse = new SearchResponse
            {
                Count = 1
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailByAlertIdAndUserId(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertData);
            _mockAwarenessSentRepository.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns(awarenessSent);
            _mockAwarenessSentProvider.Setup(x => x.GetAwarenessLastTimeChecked(It.IsAny<string>())).Returns(new DateTime(2019, 01, 04).Date).Verifiable();
            _mockSearchExecutor.Setup(x => x.Execute(It.IsAny<SearchRequest>())).Returns(searchResponse);
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);

            //Act
            var actual = _target.GetInformationOfNewlyAddedDocuments(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(new DateTime(2019, 01, 04).Date, actual.NewDocumentsSinceDate.Date);
            Assert.AreEqual(1, actual.Count);
            _mockAwarenessSentProvider.Verify(x => x.GetAwarenessLastTimeChecked(It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test GetInformationOfNewlyAddedDocumentsWhenEmailOffTest method when email is off and LastSearchDate is null.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetInformationOfNewlyAddedDocumentsWhenEmailOffTest()
        {
            //Arrange 
            var request = new AwarenessNewDocumentsRequest
            {
                UserId = 1,
                AlertId = 1
            };
            var awarenessSent = new AwarenessSentDTO
            {
                ViewId = "f7132c41-429c-4f77-a95a-8ed5d6db71eb"

            };
            var searchResponse = new SearchResponse
            {
                Count = 1
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailByAlertIdAndUserId(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertDataWhenEmailOff);
            _mockAwarenessSentRepository.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns(awarenessSent);
            _mockAwarenessSentProvider.Setup(x => x.GetAwarenessLastTimeChecked(It.IsAny<string>())).Returns(new DateTime(2019, 01, 04).Date).Verifiable();
            _mockSearchExecutor.Setup(x => x.Execute(It.IsAny<SearchRequest>())).Returns(searchResponse);
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);

            //Act
            var actual = _target.GetInformationOfNewlyAddedDocuments(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(new DateTime(2019, 01, 02).Date, actual.NewDocumentsSinceDate.Date);
            Assert.AreEqual(1, actual.Count);
            _mockAwarenessSentProvider.Verify(x => x.GetAwarenessLastTimeChecked(It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test GetInformationOfNewlyAddedDocumentsWhenEmailOffAndCriteriaModifiedOnIsNullTest method when email is off, LastSearchDate is null and CriteriaModifiedOn is null.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetInformationOfNewlyAddedDocumentsWhenEmailOffAndCriteriaModifiedOnIsNullTest()
        {
            //Arrange 
            var request = new AwarenessNewDocumentsRequest
            {
                UserId = 1,
                AlertId = 1
            };
            var awarenessSent = new AwarenessSentDTO
            {
                ViewId = "f7132c41-429c-4f77-a95a-8ed5d6db71eb"

            };
            var searchResponse = new SearchResponse
            {
                Count = 1
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailByAlertIdAndUserId(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertDataWhenEmailOffAndCriteriaModifiedOnIsNull);
            _mockAwarenessSentRepository.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns(awarenessSent);
            _mockAwarenessSentProvider.Setup(x => x.GetAwarenessLastTimeChecked(It.IsAny<string>())).Returns(new DateTime(2019, 01, 04).Date).Verifiable();
            _mockSearchExecutor.Setup(x => x.Execute(It.IsAny<SearchRequest>())).Returns(searchResponse);
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);

            //Act
            var actual = _target.GetInformationOfNewlyAddedDocuments(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(new DateTime(2019, 01, 03).Date, actual.NewDocumentsSinceDate.Date);
            Assert.AreEqual(1, actual.Count);
            _mockAwarenessSentProvider.Verify(x => x.GetAwarenessLastTimeChecked(It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Method is verifying the information of newly added documents when notification off.
        /// Expectation: Document count and document send date should be same.
        /// </summary>
        [TestMethod]
        public void GetInformationSendNotificationOffTest()
        {
            //Arrange 
            var request = new AwarenessNewDocumentsRequest
            {
                UserId = 1,
                AlertId = 1
            };
            var awarenessSent = new AwarenessSentDTO
            {
                ViewId = "f7132c41-429c-4f77-a95a-8ed5d6db71eb"

            };
            var searchResponse = new SearchResponse
            {
                Count = 1
            };
            var alert = AlertData;
            alert.SendAlertEmail = false;
            _mockAlertRepository.Setup(x => x.GetAlertDetailByAlertIdAndUserId(It.IsAny<int>(), It.IsAny<int>())).Returns(alert);
            _mockAwarenessSentRepository.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns(awarenessSent);
            _mockSearchExecutor.Setup(x => x.Execute(It.IsAny<SearchRequest>())).Returns(searchResponse);
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            //Act
            var actual = _target.GetInformationOfNewlyAddedDocuments(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(new DateTime(2019, 01, 03).Date, actual.NewDocumentsSinceDate.Date);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Method is verifying unauthorized access to get the information of alert.
        /// Expectation: Response should be null.
        /// </summary>
        [TestMethod]
        public void GetInformationOfNewlyAddedDocumentsUnauthorizedTest()
        {
            //Arrange 
            var request = new AwarenessNewDocumentsRequest
            {
                UserId = 1,
                AlertId = 1
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertDetailByAlertIdAndUserId(It.IsAny<int>(), It.IsAny<int>())).Returns((AlertDTO)null);

            //Act
            var actual = _target.GetInformationOfNewlyAddedDocuments(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Method is verifying, retrieval of alert data when no alert found.
        /// Expectation: Response should be null.
        /// </summary>
        [TestMethod]
        public void NullableTest()
        {
            //Arrange 
            var request = new AwarenessNewDocumentsRequest
            {
                UserId = 1,
                AlertId = 1
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);

            //Act
            var actual = _target.GetInformationOfNewlyAddedDocuments(request);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the alert data.
        /// </summary>
        /// <value>
        /// The alert data.
        /// </value>
        private static AlertDTO AlertData => new AlertDTO
        {
            CriteriaModifiedOn = new DateTime(2019, 01, 02),
            DateCreated = new DateTime(2019, 01, 01),
            LastSearchDate = new DateTime(2019, 01, 03),
            SendAlertEmail = true,
            SearchType = SearchType.Basic,
            SearchInfo = "<all><searchtext><![CDATA[recht]]></searchtext><SortBy>RELEVANCE_DESC</SortBy></all>"
        };

        /// <summary>
        /// Gets the alert data when email off.
        /// </summary>
        /// <value>
        /// The alert data when email off.
        /// </value>
        private static AlertDTO AlertDataWhenEmailOff => new AlertDTO
        {
            CriteriaModifiedOn = new DateTime(2019, 01, 02),
            DateCreated = new DateTime(2019, 01, 01),
            LastSearchDate = null,
            SendAlertEmail = false,
            SearchType = SearchType.Basic,
            SearchInfo = "<all><searchtext><![CDATA[recht]]></searchtext><SortBy>RELEVANCE_DESC</SortBy></all>"
        };

        /// <summary>
        /// Gets the alert data when email off and criteria modified on is null.
        /// </summary>
        /// <value>
        /// The alert data when email off and criteria modified on is null.
        /// </value>
        private static AlertDTO AlertDataWhenEmailOffAndCriteriaModifiedOnIsNull => new AlertDTO
        {
            CriteriaModifiedOn = null,
            DateCreated = new DateTime(2019, 01, 03),
            LastSearchDate = null,
            SendAlertEmail = false,
            SearchType = SearchType.Basic,
            SearchInfo = "<all><searchtext><![CDATA[recht]]></searchtext><SortBy>RELEVANCE_DESC</SortBy></all>"
        };

        #endregion
    }
}