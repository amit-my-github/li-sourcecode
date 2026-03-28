using LI.AlertsSender.Common;
using LI.AlertsSender.Log;
using LI.AlertsSender.Test.TestConfiguration;
using LI.Data.Entity.DTO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Net;

namespace LI.AlertsSender.Test
{
    /// <summary>
    /// User processor test class
    /// </summary>
    [TestClass]
    public class UserProcessorTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>

        private IUserProcessor _target;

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
            _target = new UserProcessor
            {
                AlertSenderAlertProvider = MockAlertSenderAlertProvider.Object,
                Logger = MockLogger.Object,
                CompanySiteAccess = MockCompanySiteAccess.Object,
                CombinedAlertProcess = MockCombinedAlertProcessor.Object,
                AlertProcessor = MockAlertProcessor.Object,
                AwarenessBoxCleanup = MockAwarenessBoxCleanup.Object,
                AlertProvider = MockAlertProvider.Object,
                AlertSenderUserProvider = MockAlertSenderUserProvider.Object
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
        /// Scenario: Method for verifying a condition when user info is null.  
        /// Expectation: Expected method call should be same.
        ///</summary>
        [TestMethod]
        public void UserNotExistTest()
        {
            //Arrange
            GlobalSetting.DefaultSiteCode = "LI";
            MockAlertSenderUserProvider.Setup(x => x.GetUserDetailsForAlert(It.IsAny<int>())).Returns((AppUserDTO)null);
            MockAwarenessBoxCleanup.Setup(x => x.RemoveByUserId(It.IsAny<int>())).Returns(HttpStatusCode.OK);

            //Act
            _target.Process(11810, new List<int> { 6252, 6516 });

            //Assert
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce, "Method call should be same");
        }

        /// <summary>
        /// Scenario: Method for verifying a condition when company info is null.  
        /// Expectation: Expected method call should be same.
        ///</summary>
        [TestMethod]
        public void CompanyNotExistTest()
        {
            //Arrange
            GlobalSetting.DefaultSiteCode = "LI";
            MockAlertSenderUserProvider.Setup(x => x.GetUserDetailsForAlert(It.IsAny<int>())).Returns(Common.TestData.AppUserInfo);
            MockCompanySiteAccess.Setup(x => x.GetSiteAccess(It.IsAny<int>(), It.IsAny<string>())).Returns("LI");
            MockAlertSenderUserProvider.Setup(x => x.IsValidCompanyForAlertProcess(It.IsAny<int>())).Returns(false);
            MockAwarenessBoxCleanup.Setup(x => x.RemoveByUserId(It.IsAny<int>())).Returns(HttpStatusCode.OK);

            //Act
            _target.Process(11810, new List<int> { 6252, 6516 });

            //Assert
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce, "Method call should be same");
        }

        /// <summary>
        /// Scenario: Method for verifying a condition when no alert to be processed.  
        /// Expectation: Expected method call should be same.
        ///</summary>
        [TestMethod]
        public void NoAlertFoundTest()
        {
            //Arrange
            GlobalSetting.DefaultSiteCode = "LI";
            MockAlertSenderUserProvider.Setup(x => x.GetUserDetailsForAlert(It.IsAny<int>())).Returns(Common.TestData.AppUserInfo);
            MockCompanySiteAccess.Setup(x => x.GetSiteAccess(It.IsAny<int>(), It.IsAny<string>())).Returns("LI");
            MockAlertSenderUserProvider.Setup(x => x.IsValidCompanyForAlertProcess(It.IsAny<int>())).Returns(true);
            MockAlertSenderUserProvider.Setup(x => x.GetUserPreferenceForCombinedEmail(It.IsAny<int>())).Returns(true);
            MockAlertSenderAlertProvider.Setup(x => x.GetAwarenessIds(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(new List<int>());
            //Act
            _target.Process(11810, new List<int> { 6252, 6516 });

            //Assert
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce, "Method call should be same");
        }

        /// <summary>
        /// Scenario: Method for verifying a condition when no alert 
        /// to be processed for combined processing .  
        /// Expectation: Expected method call should be same.
        ///</summary>
        [TestMethod]
        public void NoAlertFoundForCombinedProcessingTest()
        {
            //Arrange
            CombinedProcessingCommonArrange();
            MockAlertProcessor.Setup(x => x.ProcessAlert(It.IsAny<bool>(), It.IsAny<AppUserDTO>(), It.IsAny<DataRow>())).Returns(new List<CombinedAlertInfo>());

            //Act
            _target.Process(11810, new List<int> { 6252, 6516 });

            //Assert
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce, "Method call should be same");
        }

        /// <summary>
        /// Scenario: Method for verifying combined alert processing.  
        /// Expectation: Expected method call should be same.
        ///</summary>
        [TestMethod]
        public void CombinedProcessingTest()
        {
            //Arrange
            CombinedProcessingCommonArrange();
            MockAlertProcessor.Setup(x => x.ProcessAlert(It.IsAny<bool>(), It.IsAny<AppUserDTO>(), It.IsAny<DataRow>())).Returns(Common.TestData.CombinedAlertItems);
            MockCombinedAlertProcessor.Setup(x => x.ProcessCombinedAlert(It.IsAny<int>(), It.IsAny<List<CombinedAlertInfo>>()));

            //Act
            _target.Process(11810, new List<int> { 6252, 6516 });

            //Assert
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce, "Method call should be same");
        }

        /// <summary>
        /// Scenario: Method for verifying non-combined alert processing.  
        /// Expectation: Expected method call should be same.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void NonCombinedProcessingTest()
        {
            //Arrange
            GlobalSetting.DefaultSiteCode = "LI";
            MockAlertSenderUserProvider.Setup(x => x.GetUserDetailsForAlert(It.IsAny<int>())).Returns(Common.TestData.AppUserInfo);
            MockAlertSenderUserProvider.Setup(x => x.IsValidCompanyForAlertProcess(It.IsAny<int>())).Returns(true);
            MockAlertSenderUserProvider.Setup(x => x.GetUserPreferenceForCombinedEmail(It.IsAny<int>())).Returns(false);
            MockAlertSenderAlertProvider.Setup(x => x.GetAwarenessIds(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(new List<int> { 6252, 6518 });
            MockAlertProvider.Setup(x => x.GetAlerts(It.IsAny<ICollection<int>>())).Returns(ProcessAlerts);

            //Act
            _target.Process(11810, new List<int> { 6252, 6516 });

            //Assert
            MockAlertProcessor.Verify(x => x.ProcessAlert(false, It.IsAny<AppUserDTO>(), It.IsAny<DataRow>()), Times.AtLeastOnce, "Method call should be same");
        }


        /// <summary>
        /// Scenario: Method for verifying an exception handling.  
        /// Expectation: Expected method call should be same.
        ///</summary>
        [TestMethod]
        public void ExceptionHandlingTest()
        {
            //Arrange
            MockAlertSenderUserProvider.Setup(x => x.GetUserDetailsForAlert(It.IsAny<int>())).Throws<Exception>();

            //Act
            _target.Process(11810, new List<int> { 6252, 6516 });

            //Assert
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Exactly(1), "Method call should be same when exception occur ");
        }

        /// <summary>
        /// Combined the processing common arrange.
        /// </summary>
        private void CombinedProcessingCommonArrange()
        {
            GlobalSetting.DefaultSiteCode = "LI";
            MockAlertSenderUserProvider.Setup(x => x.GetUserDetailsForAlert(It.IsAny<int>())).Returns(Common.TestData.AppUserInfo);
            MockAlertSenderUserProvider.Setup(x => x.IsValidCompanyForAlertProcess(It.IsAny<int>())).Returns(true);
            MockAlertSenderUserProvider.Setup(x => x.GetUserPreferenceForCombinedEmail(It.IsAny<int>())).Returns(true);
            MockAlertSenderAlertProvider.Setup(x => x.GetAwarenessIds(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(new List<int> { 6252, 6518 });
            MockAlertProvider.Setup(x => x.GetAlerts(It.IsAny<ICollection<int>>())).Returns(ProcessAlerts);
            MockCompanySiteAccess.Setup(x => x.GetSiteAccess(It.IsAny<int>(), It.IsAny<string>())).Returns("LI");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the process alerts.
        /// </summary>
        /// <value>
        /// The process alerts.
        /// </value>
        private static DataSet ProcessAlerts
        {
            get
            {
                var response = new DataSet("AlertData") { Locale = CultureInfo.InvariantCulture };
                using (var alert = new DataTable("Alert"))
                {
                    alert.Locale = CultureInfo.InvariantCulture;
                    alert.Columns.Add("ID", typeof(int));
                    alert.Columns.Add("SearchType", typeof(string));
                    alert.Columns.Add("SendAlertEmail", typeof(bool));
                    alert.Columns.Add("Name", typeof(string));
                    alert.Columns.Add("IsSeparateCC", typeof(bool));
                    alert.Columns.Add("SiteID", typeof(int));
                    alert.Columns.Add("SiteCode", typeof(string));
                    alert.Columns.Add("Frequency", typeof(string));
                    alert.Columns.Add("CopyTo", typeof(string));
                    alert.Columns.Add("NoAlertToOwner", typeof(bool));
                    alert.Columns.Add("AlertsSent", typeof(bool));
                    alert.Columns.Add("Remarks", typeof(string));
                    alert.Columns.Add("UserID", typeof(int));
                    alert.Columns.Add("Day", typeof(int));
                    alert.Columns.Add("SaveDate", typeof(DateTime));
                    alert.Columns.Add("MarkDeleted", typeof(bool));
                    alert.Columns.Add("FilterQueries", typeof(string));
                    alert.Columns.Add("SearchInfo", typeof(string));
                    alert.Rows.Add(6252, "basic search", true, "Alert-Rechrt", true, 1, "LI", "W", string.Empty, false, 1, string.Empty, 11810, 4, new DateTime(2014, 12, 29, 10, 30, 20), false, "<filterqueries><query><fq><![CDATA[Jurisdiction_HF:1|010_Nederland|010_Rechtspraak]]></fq></query></filterqueries>", "<all><searchtext><![CDATA[*]]></searchtext><SortBy>RELEVANCE_DESC</SortBy></all>");
                    response.Tables.Add(alert);
                }
                return response;
            }
        }

        #endregion
    }
}
