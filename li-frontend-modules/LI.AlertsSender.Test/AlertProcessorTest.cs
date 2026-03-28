using LI.AlertsSender.Log;
using LI.AlertsSender.Search;
using LI.AlertsSender.Test.Common;
using LI.AlertsSender.Test.TestConfiguration;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Awareness;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Data;
using System.Globalization;

namespace LI.AlertsSender.Test
{
    /// <summary>
    /// Alert processor test class
    /// </summary>
    [TestClass]
    public class AlertProcessorTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>
        private AlertProcessor _target;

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
                AlertEligibility = MockAlertEligibility.Object,
                DossierCollectionHandler = MockDossierCollectionHandler.Object,
                SearchFactory = MockSearchFactory.Object,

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
        /// Scenario: Method for verifying a condition when required fields null.  
        /// Expectation: Expected method call should be same.
        ///</summary>
        [TestMethod]
        public void NullableSearchInfoTest()
        {
            //Arrange
            var alertInfo = GetNullableSearchInfo.Tables[0].Rows[0];

            //Act
            _target.ProcessAlert(true, TestData.AppUserInfo, alertInfo);

            //Assert
            MockLogger.Verify(x => x.Warning(It.IsAny<LogData>()), Times.AtLeastOnce, "Method should be called at least once");
        }

        /// <summary>
        /// Scenario: Method for verifying a result of dossier collection.  
        /// Expectation: Expected result should be same.
        ///</summary>
        [TestMethod]
        public void AlertProcessTest()
        {
            //Arrange
            var alertInfo = GetAlertForProcess.Tables[0].Rows[0];
            MockAlertEligibility.Setup(x => x.IsAlertEligible(It.IsAny<Alert>(), It.IsAny<AppUserDTO>(), It.IsAny<DateTime>())).Returns(true);
            var mockSourceSearch = new Mock<SourceSearchManager>();
            MockDossierCollectionHandler.Setup(x => x.IsDossierCollectionType(It.IsAny<long>())).Returns(true);
            MockSearchFactory.Setup(x => x.GetManager(It.IsAny<string>())).Returns(mockSourceSearch.Object);
            //Act
            var actual = _target.ProcessAlert(false, TestData.AppUserInfo, alertInfo);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the alert for process.
        /// </summary>
        /// <value>
        /// The get alert for process.
        /// </value>
        private static DataSet GetAlertForProcess
        {
            get
            {
                var alertInfo = new DataSet("AlertInfo") { Locale = CultureInfo.InvariantCulture };
                using (var alert = new DataTable("Alert"))
                {
                    alert.Locale = CultureInfo.InvariantCulture;
                    alert.Clear();
                    alert.Columns.Add("ID", typeof(int));
                    alert.Columns.Add("UserId", typeof(int));
                    alert.Columns.Add("Name", typeof(string));
                    alert.Columns.Add("Email", typeof(string));
                    alert.Columns.Add("SearchInfo", typeof(string));
                    alert.Columns.Add("SearchType", typeof(string));
                    alert.Columns.Add("IsExtendedSearch", typeof(bool));
                    alert.Columns.Add("SearchFilter", typeof(string));
                    alert.Columns.Add("FilterQueries", typeof(string));
                    alert.Columns.Add("CopyTo", typeof(string));
                    alert.Columns.Add("remarks", typeof(string));
                    alert.Columns.Add("CompID", typeof(int));
                    alert.Columns.Add("PastPreselectionProfileData", typeof(string));
                    alert.Columns.Add("IsExternalPreSelectionProfileUsed", typeof(bool));
                    alert.Columns.Add("NoAlertToOwner", typeof(bool));
                    alert.Columns.Add("Frequency", typeof(string));
                    alert.Columns.Add("Active", typeof(bool));
                    alert.Columns.Add("DateCreated", typeof(DateTime));
                    alert.Columns.Add("SaveDate", typeof(DateTime));
                    alert.Columns.Add("LastSearchDate", typeof(DateTime));
                    alert.Columns.Add("DateModified", typeof(DateTime));
                    alert.Columns.Add("CriteriaModifiedOn", typeof(DateTime));
                    alert.Rows.Add(1, 113885, "Alert-1", "amit.gupta@gatewaynintec.com",
                        "<all><SearchText></SearchText><DossierID>2612</DossierID><ClickedTagIDs></ClickedTagIDs><ExcludedTagIDs></ExcludedTagIDs><BreadCrumb><![CDATA[Alle dossiers > Collection-1]]></BreadCrumb></all>",
                        Core.Common.Constants.SearchType.Dossier, false, "Source:(\"Overheid.nl\" OR \"Recht.nl\" OR \"Accountantspraktijk\")", "<filterqueries></filterqueries>", "hardik.kasundra@gatewaynintec.com", "Tested", 2, "Tested", true, false, "N", true,
                        "2014-12-27 15:26:26.000", "2014-12-27 15:26:26.000", "2014-12-27 15:26:26.000", "2014-12-27 15:26:26.000", "2014-12-27 15:26:26.000");
                    alertInfo.Tables.Add(alert);
                }
                return alertInfo;
            }
        }

        /// <summary>
        /// Gets the get null-able search information.
        /// </summary>
        /// <value>
        /// The get null-able search information.
        /// </value>
        private static DataSet GetNullableSearchInfo
        {
            get
            {
                var alertInfo = new DataSet("AlertInfo") { Locale = CultureInfo.InvariantCulture };
                using (var alert = new DataTable("Alert"))
                {
                    alert.Locale = CultureInfo.InvariantCulture;
                    alert.Clear();
                    alert.Columns.Add("ID", typeof(string));
                    alert.Columns.Add("Name", typeof(string));
                    alert.Columns.Add("Email", typeof(string));
                    alert.Columns.Add("SearchInfo", typeof(string));
                    alert.Columns.Add("SearchType", typeof(string));
                    alert.Rows.Add(1, "Alert-1", "amit.gupta@gatewaynintec.com", null, Core.Common.Constants.SearchType.Basic);
                    alertInfo.Tables.Add(alert);
                }
                return alertInfo;
            }
        }

        #endregion
    }
}
