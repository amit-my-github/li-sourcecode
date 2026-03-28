using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports.Alert;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Export alert report provider test class
    /// </summary>
    [TestClass]
    public class ExportAlertReportProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IExportAlertReportProvider _target;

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

            _target = new ExportAlertReportProvider(SubSiteCode.LegalIntelligence)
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
        /// Scenario: Request to export with ReportRequest model.
        /// Expectation: The Export function execute with report response and convert data to excel file.
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Act
            var actual = _target.Export(ReportResponse);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the report response.
        /// </summary>
        /// <value>
        /// The report response.
        /// </value>
        private static ReportResponse ReportResponse
        {
            get
            {
                return new ReportResponse
                {
                    Alerts = AlertReportList,
                    TotalResult = AlertReportList.Count
                };
            }
        }

        /// <summary>
        /// Gets the alert report list.
        /// </summary>
        /// <value>
        /// The alert report list.
        /// </value>
        private static List<AlertReport> AlertReportList
        {
            get
            {
                var alertReportList = new List<AlertReport>();
                var alertReport = new AlertReport { Id = 101, UserId = 23, Name = "test alert 1", FullName = "test owner 1", DateCreated = new DateTime(2016, 1, 15, 1, 30, 0), SharingType = SharingTypes.Private.ToString(CultureInfo.InvariantCulture), TotalSharedDocuments = 2 };
                alertReportList.Add(alertReport);
                alertReport = new AlertReport { Id = 103, UserId = 34, Name = "test alert 2", FullName = "test owner 2", DateCreated = new DateTime(2015, 12, 20, 5, 0, 0), SharingType = SharingTypes.Group.ToString(CultureInfo.InvariantCulture), TotalSharedDocuments = 3 };
                alertReportList.Add(alertReport);
                return alertReportList;
            }
        }

        #endregion
    }
}
