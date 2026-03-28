using LI.AlertsSelector.Log;
using LI.AlertsSelector.Search;
using LI.AlertsSelector.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.AlertsSelector.Test
{
    /// <summary>
    /// Alert manger test class
    /// </summary>
    [TestClass]
    public class AlertProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The _target
        /// </summary>
        private AlertProcessor _target;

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
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new AlertProcessor
            {
                Logger = MockLogger.Object,
                SearchFactory = MockSearchFactory.Object,
                AwarenessLastSendDateProvider = MockAwarenessLastSendDateProvider.Object,
                AlertSelectorDossierManager = MockAlertSelectorDossierManager.Object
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
        /// Scenario: Method for verifying a condition when search info is null.  
        /// Expectation: Expected method call should be same.
        ///</summary>
        [TestMethod]
        public void SearchInfoForNullTest()
        {
            //Arrange
            var alertInfo = Common.TestData.GetNullableSearchInfo().Rows[0];

            //Act
            _target.ProcessAlert(alertInfo, Common.TestData.SubSiteInformation, null);

            //Assert
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce, "Method should be called at least once");
        }

        /// <summary>
        /// Scenario: Method for verifying common properties for search request properties. 
        /// Expectation: Expected properties should be same.
        ///</summary>
        [TestMethod]
        public void SearchRequestPropertiesTest()
        {
            //Arrange
            var lastCheckDate = new DateTime(2015, 04, 18, 14, 17, 04);
            var mockDefaultSearchManager = new Mock<ISearchManager>();
            mockDefaultSearchManager.SetupAllProperties();
            const string searchInfo = "<all><PBSelectedNodes><![CDATA[744, 36739|744,36708|175,36708|106]]>" +
                                      "</PBSelectedNodes><PBBron><![CDATA[ñAccountantspraktijkñRecht.nlñOverheid.nlñAccountantspraktijkñ]]>" +
                                      "</PBBron></all>";
            var alertInfo = Common.TestData.GetAlertForProcess(11810, searchInfo, SearchType.DocumentBrowserWithBron).Rows[0];
            MockSearchFactory.Setup(x => x.GetManager(It.IsAny<string>())).Returns(mockDefaultSearchManager.Object);

            //Act
            _target.ProcessAlert(alertInfo, Common.TestData.SubSiteInformation, lastCheckDate);

            //Assert
            Assert.AreEqual(SearchType.DocumentBrowserWithBron, mockDefaultSearchManager.Object.AlertInfo.SearchType);
            Assert.AreEqual(11810, mockDefaultSearchManager.Object.SearchRequest.UserId);
            Assert.AreEqual(500, mockDefaultSearchManager.Object.SearchRequest.Rows);
        }

        /// <summary>
        /// Scenario: Method for verifying SearchText property for search request. 
        /// Expectation: Expected SearchText property should be same.
        ///</summary>
        [TestMethod]
        public void SearchRequestSortPropertyTest()
        {
            //Arrange
            var lastCheckDate = new DateTime(2015, 04, 18, 14, 17, 04);
            var mockDefaultSearchManager = new Mock<ISearchManager>();
            mockDefaultSearchManager.SetupAllProperties();
            const string searchInfo = "<all><searchtext><![CDATA[Recht]]></searchtext><SortBy>score</SortBy><BreadCrumb><![CDATA[Alle resultaten > Nederland/Rechtspraak]]></BreadCrumb></all>";
            var processAlert = Common.TestData.GetAlertForProcess(11810, searchInfo, SearchType.Basic).Rows[0];
            MockSearchFactory.Setup(x => x.GetManager(It.IsAny<string>())).Returns(mockDefaultSearchManager.Object);

            //Act
            _target.ProcessAlert(processAlert, Common.TestData.SubSiteInformation, lastCheckDate);

            //Assert
            Assert.AreEqual("Recht", mockDefaultSearchManager.Object.AlertInfo.SearchInfo.SearchText);
        }

        /// <summary>
        /// Scenario: Method for verifying dossierId property for search request. 
        /// Expectation: Expected dossierId property should be same.
        ///</summary>
        [TestMethod]
        public void SearchRequestDossierIdPropertyTest()
        {
            //Arrange
            var lastCheckDate = new DateTime(2015, 04, 18, 14, 17, 04);
            var mockDefaultSearchManager = new Mock<ISearchManager>();
            mockDefaultSearchManager.SetupAllProperties();
            const string searchInfo = "<all><SearchText></SearchText><DossierID>538</DossierID><ExcludedTagIDs></ExcludedTagIDs><BreadCrumb><![CDATA[Alle resultaten > Nederland/Rechtspraak]]></BreadCrumb></all>";
            var processAlert = Common.TestData.GetAlertForProcess(11810, searchInfo, SearchType.Dossier).Rows[0];
            MockSearchFactory.Setup(x => x.GetManager(It.IsAny<string>())).Returns(mockDefaultSearchManager.Object);

            //Act
            _target.ProcessAlert(processAlert, Common.TestData.SubSiteInformation, lastCheckDate);

            //Assert
            Assert.AreEqual(538, mockDefaultSearchManager.Object.AlertInfo.SearchInfo.DossierId);
        }

        /// <summary>
        /// Scenario: Method for verifying a last check date. 
        /// Expectation: Expected last check date should be same.
        ///</summary>
        [TestMethod]
        public void LastCheckDateTest()
        {
            //Arrange
            var expectedLastCheckDate = new DateTime(2015, 04, 18, 14, 17, 04);
            var mockDefaultSearchManager = new Mock<ISearchManager>();
            mockDefaultSearchManager.SetupAllProperties();
            const string searchInfo = "<all><PublicationId>1045</PublicationId><SelectedCC><![CDATA[Tijds. v. Gezondheidsrecht (2014/05)]]></SelectedCC><SortBy>SearchNumber desc</SortBy><CCSorting>date</CCSorting><GroupFilters></GroupFilters></all>";
            var processAlert = Common.TestData.GetAlertForProcess(11810, searchInfo, SearchType.CurrentContent).Rows[0];
            MockSearchFactory.Setup(x => x.GetManager(It.IsAny<string>())).Returns(mockDefaultSearchManager.Object);
            MockAwarenessLastSendDateProvider.Setup(x => x.GetLastCheckDate(It.IsAny<int>())).Returns(expectedLastCheckDate);

            //Act
            _target.ProcessAlert(processAlert, Common.TestData.SubSiteInformation, null);

            //Assert
            Assert.AreEqual(expectedLastCheckDate, mockDefaultSearchManager.Object.SearchRequest.AlertSearch.LastCheckDate);
        }

        /// <summary>
        /// Scenario: Method for verifying a last alert check date when there is no alert notification sent then alert created date would be consider as last alert check date, based on which time-stamp query has been generated. 
        /// Expectation: Expected last alert check date should be same.
        ///</summary>
        [TestMethod]
        public void LastCheckDateFromDatabaseTest()
        {
            //Arrange
            var expectedlastCheckDate = new DateTime(2014, 12, 27, 15, 26, 26);
            var mockDefaultSearchManager = new Mock<ISearchManager>();
            mockDefaultSearchManager.SetupAllProperties();
            const string searchInfo = "<all><PublicationId>1045</PublicationId><SelectedCC><![CDATA[Tijds. v. Gezondheidsrecht (2014/05)]]></SelectedCC><SortBy>SearchNumber desc</SortBy><CCSorting>date</CCSorting><GroupFilters></GroupFilters></all>";
            var processAlert = Common.TestData.GetAlertForProcess(11810, searchInfo, SearchType.CurrentContent).Rows[0];
            MockSearchFactory.Setup(x => x.GetManager(It.IsAny<string>())).Returns(mockDefaultSearchManager.Object);
            MockAwarenessLastSendDateProvider.Setup(x => x.GetLastCheckDate(It.IsAny<int>())).Returns((DateTime?)null);

            //Act
            _target.ProcessAlert(processAlert, Common.TestData.SubSiteInformation, null);

            //Assert
            Assert.AreEqual(expectedlastCheckDate, mockDefaultSearchManager.Object.SearchRequest.AlertSearch.LastCheckDate, "Last check date should be same");
        }

        /// <summary>
        /// Scenario: Method for verifying dossierId property for search request. 
        /// Expectation: Expected dossierId property should be same.
        ///</summary>
        [TestMethod]
        public void SearchRequestDossierCollectionTest()
        {
            //Arrange
            var lastCheckDate = new DateTime(2015, 04, 18, 14, 17, 04);
            var mockDefaultSearchManager = new Mock<ISearchManager>();
            mockDefaultSearchManager.SetupAllProperties();
            const string searchInfo = "<all><SearchText></SearchText><DossierID>2612</DossierID><ClickedTagIDs></ClickedTagIDs><ExcludedTagIDs></ExcludedTagIDs><BreadCrumb><![CDATA[Alle dossiers > Collection-1]]></BreadCrumb></all>";
            var processAlert = Common.TestData.GetAlertForProcess(11810, searchInfo, SearchType.Dossier).Rows[0];
            MockSearchFactory.Setup(x => x.GetManager(It.IsAny<string>())).Returns(mockDefaultSearchManager.Object);
            MockAlertSelectorDossierManager.Setup(x => x.IsDossierTypeCollection(It.IsAny<long>())).Returns(true);

            //Act
            _target.ProcessAlert(processAlert, Common.TestData.SubSiteInformation, lastCheckDate);

            //Assert
            Assert.AreEqual(2612, mockDefaultSearchManager.Object.AlertInfo.SearchInfo.DossierId);
        }

        /// <summary>
        /// Scenario: Method for verifying dossier id when alert type is dossier and feature flag for dossier new search page is off.
        /// Expectation: Result should not be null and dossier id property is filled with required id.
        ///</summary>
        [TestMethod]
        public void SearchRequestDossierWhenNewSearchPageIsOffTest()
        {
            //Arrange
            var lastCheckDate = new DateTime(2015, 04, 18, 14, 17, 04);
            var mockDefaultSearchManager = new Mock<ISearchManager>();
            mockDefaultSearchManager.SetupAllProperties();
            const string searchInfo = "<all><SearchText></SearchText><DossierID>2612</DossierID><ClickedTagIDs></ClickedTagIDs><ExcludedTagIDs></ExcludedTagIDs><BreadCrumb><![CDATA[Alle dossiers > Collection-1]]></BreadCrumb></all>";
            var processAlert = Common.TestData.GetAlertForProcess(11810, searchInfo, SearchType.Dossier).Rows[0];
            MockSearchFactory.Setup(x => x.GetManager(It.IsAny<string>())).Returns(mockDefaultSearchManager.Object);
            MockAlertSelectorDossierManager.Setup(x => x.IsDossierTypeCollection(It.IsAny<long>())).Returns(false);

            //Act
            _target.ProcessAlert(processAlert, Common.TestData.SubSiteInformation, lastCheckDate);

            //Assert
            Assert.AreEqual(2612, mockDefaultSearchManager.Object.AlertInfo.SearchInfo.DossierId);
        }

        #endregion
    }
}
