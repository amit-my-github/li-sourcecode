using LI.AlertsSelector.Common;
using LI.AlertsSelector.Log;
using LI.AlertsSelector.Test.TestConfiguration;
using LI.Model.BusinessModel.SubSite;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;


namespace LI.AlertsSelector.Test.Manager
{

    /// <summary>
    /// Alert manager test class
    /// </summary>
    [TestClass]
    public class AlertManagerTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>
        private IAlertManager _target;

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
            _target = new AlertManager
            {
                AlertProcessor = MockAlertProcessor.Object,
                AlertProvider = MockAlertProvider.Object,
                AwarenessBoxManager = MockAwareness.Object,
                SubSiteInformation = MockSubSiteInformation.Object,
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
        /// Scenario: Method for verifying a solr commit. 
        /// Expectation: Expected method call should be same.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SolrCommitTest()
        {
            //Arrange
            var allAlerts = new DataSet { Locale = CultureInfo.InvariantCulture };
            allAlerts.Tables.Add(Common.TestData.GetAlert());
            MockAlertProcessor.Setup(x => x.ProcessAlert(It.IsAny<DataRow>(), It.IsAny<SubSiteInformation>(), It.IsAny<DateTime?>()));
            MockSubSiteInformation.Setup(x => x.GetDefaultSite()).Returns(Common.TestData.SiteInformation);
            MockAlertProvider.Setup(x => x.GetAllAlerts(It.IsAny<ICollection<int>>(), It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(allAlerts);

            //Act
            _target.Process(new List<int> { 6252, 6516 }, new List<int> { 11810 }, DateTime.Now, false);

            //Assert
            MockAwareness.Verify(x => x.Commit(), Times.Once, "Method CommitAwarenessBoxResult should be called once");
        }

        /// <summary>
        /// Scenario: Method for all alerts from db that need to processed. 
        /// Expectation: Expected method call should be same.
        ///</summary>
        [TestMethod]
        public void LiSubSiteExistenceTest()
        {
            //Arrange
            MockSubSiteInformation.Setup(x => x.GetDefaultSite()).Returns(Common.TestData.SiteInformation);

            //Act
            _target.Process(new List<int> { 6252, 6516 }, new List<int> { 11810 }, DateTime.Now, false);

            //Assert
            Assert.AreEqual(Common.TestData.SiteInformation.Code, GlobalSetting.DefaultSiteCode);
        }

        /// <summary>
        /// Scenario: Method for verifying when no sub site exit. 
        /// Expectation: Expected method call (logger log an entry) should be same.
        ///</summary>
        [TestMethod]
        public void NonexistenceSubSiteTest()
        {
            //Arrange
            MockAlertProcessor.Setup(x => x.ProcessAlert(It.IsAny<DataRow>(), It.IsAny<SubSiteInformation>(), It.IsAny<DateTime?>()));
            MockSubSiteInformation.Setup(x => x.GetDefaultSite()).Returns(Common.TestData.SiteInformation);
            MockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(new List<SubSiteInformation>());

            //Act
            _target.Process(new List<int> { 6252, 6516 }, new List<int> { 11810 }, DateTime.Now, false);

            //Assert
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce, "Info method should be called when no sub site code exist");
        }

        #endregion
    }
}
