using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Awareness.SourceSearch;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.Search.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Awareness.SourceSearch;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Awareness.SourceSearch
{
    /// <summary>
    /// Alert data provider test class
    /// </summary>
    [TestClass]
    public class AlertDataProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertDataProvider _target;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock alert authorization
        /// </summary>
        private Mock<IAlertAuthorization> _mockAlertAuthorization;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock awareness widget manager
        /// </summary>
        private Mock<IAwarenessWidgetManager> _mockAwarenessWidgetManager;

        /// <summary>
        /// The mock feature access provider
        /// </summary>
        private Mock<IFeatureAccessProvider> _mockFeatureAccessProvider;

        /// <summary>
        /// The mock source information provider
        /// </summary>
        private Mock<ISourceProvider> _mockSourceProvider;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            const string subSiteCode = "LI";
            var searcher = new SolrIndexSearcher(subSiteCode, MockSolrSearcher.Object);
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _mockFeatureAccessProvider = new Mock<IFeatureAccessProvider>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockSourceProvider = new Mock<ISourceProvider>();
            var resultParser = new ResultParser(subSiteCode, new NavigationParser(subSiteCode, _mockAppUserRepository.Object), _mockFeatureAccessProvider.Object, _mockSourceProvider.Object);
            var sourceInformationProvider = new SourceInformationProvider(subSiteCode, searcher, resultParser, _mockAppUserRepository.Object, _mockAccessCodeFilterProvider.Object, _mockSolrSearcher.Object);
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockAlertAuthorization = new Mock<IAlertAuthorization>();
            _mockAwarenessWidgetManager = new Mock<IAwarenessWidgetManager>();
            _target = new AlertDataProvider(subSiteCode, _mockAlertRepository.Object, sourceInformationProvider, _mockAlertAuthorization.Object, _mockAwarenessWidgetManager.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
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
        /// Scenario: Test "GetSourceInformationTest" for "DocumentBrowserWithBron" search type.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bron")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourcesByAlertForDocumentBrowserWithBronTest()
        {
            //Arrange
            var request = new SourcesByAlertRequest
            {
                UserId = 11109,
                AlertId = 123
            };
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1 });
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SourceInformationProviderTest.ResultTestData());
            _mockAlertRepository.Setup(x => x.GetAlertDetails(request.AlertId)).Returns(new AlertDTO
            {
                UserID = 11109,
                SearchType = SearchType.DocumentBrowserWithBron,
                SearchInfo = "<all><PBSelectedNodes><![CDATA[36733|13,36733|10,36725|215,36725|1]]></PBSelectedNodes><PBBron><![CDATA[ñNJñNTERñJARñJGRñ]]></PBBron></all>"
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);

            //Act
            var actual = _target.GetSourcesByAlert(request);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(4, actual.Sources.Count);
        }

        /// <summary>
        /// Scenario: Test "GetSourceInformationTest" for "CurrentContent" search type.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourcesByAlertForCurrentContentTest()
        {
            //Arrange
            var request = new SourcesByAlertRequest
            {
                UserId = 11109,
                AlertId = 123
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SourceInformationProviderTest.ResultTestData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1 });
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAlertRepository.Setup(x => x.GetAlertDetails(request.AlertId)).Returns(new AlertDTO
            {
                UserID = 11109,
                SearchType = SearchType.CurrentContent,
                SearchInfo = "<all><PublicationId>1045,10</PublicationId><SelectedCC><![CDATA[Tijds. v. Gezondheidsrecht (2014/05)|Ned. Tijds. v. Europees Recht (2014/04)]]></SelectedCC><SortBy>SearchNumber desc</SortBy><CCSorting>date</CCSorting><GroupFilters><![CDATA[|1045,|10]]></GroupFilters></all>"
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);

            //Act
            var actual = _target.GetSourcesByAlert(request);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(4, actual.Sources.Count);
        }

        /// <summary>
        /// Scenario: Test "GetSourceInformationTest" for other than source alert check.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetSourcesByAlertWithDifferentSearchTypeTest()
        {
            //Arrange
            var request = new SourcesByAlertRequest
            {
                UserId = 11109,
                AlertId = 1245
            };
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1 });
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAlertRepository.Setup(x => x.GetAlertDetails(request.AlertId)).Returns(new AlertDTO
            {
                UserID = 11109,
                SearchType = SearchType.Basic
            });
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);

            //Act
            var actual = _target.GetSourcesByAlert(request);

            //Assert
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test "GetSourceInformationTest" with invalid access test
        /// Expectation: Method should send no access message.
        ///</summary>
        [TestMethod]
        public void GetSourcesByAlertForInvalidAccessTest()
        {
            //Arrange
            var request = new SourcesByAlertRequest
            {
                UserId = 11109,
                AlertId = 1234
            };
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1 });
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.GetSourcesByAlert(request);

            //Assert
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Gets the last view identifier test.
        /// </summary>
        [TestMethod]
        public void GetLastViewIdTest()
        {
            //Arrange
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAwarenessWidgetManager.Setup(x => x.GetLatestViewIdForAlert(It.IsAny<int>(), It.IsAny<int>())).Returns("270e424e-9cd7-46fd-aea6-9a7c95d3d276");

            //Act
            var actual = _target.GetLastViewId(11919,115309);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("270e424e-9cd7-46fd-aea6-9a7c95d3d276", actual.ViewId);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Gets the last view identifier no authorize test.
        /// </summary>
        [TestMethod]
        public void GetLastViewIdNoAuthorizeTest()
        {
            //Arrange
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.GetLastViewId(11919,115309);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Status);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        #endregion

    }
}
