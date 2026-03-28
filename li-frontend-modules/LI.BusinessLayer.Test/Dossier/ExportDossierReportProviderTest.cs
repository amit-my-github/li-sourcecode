using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Export dossier report provider test class
    /// </summary>
    [TestClass]
    public class ExportDossierReportProviderTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IExportDossierReportProvider _target;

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
            _target = new ExportDossierReportProvider(SubSiteCode.LegalIntelligence)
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
        /// Scenario: Request to export with report response model.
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
                    Dossiers = DossierReportList,
                    TotalResult = DossierReportList.Count
                };
            }
        }

        /// <summary>
        /// Gets the dossier report list.
        /// </summary>
        /// <value>
        /// The dossier report list.
        /// </value>
        private static List<DossierReport> DossierReportList
        {
            get
            {
                var dossierReportList = new List<DossierReport>();
                var dossierReport = new DossierReport { Name = "test dossier 1", Owner = "test owner 1", TotalDocuments = 5, SharedUserCount = 3, LastChangedDate = DateTime.Now.AddDays(-5), SharingType = SharingTypes.Private.ToString(CultureInfo.InvariantCulture) };
                dossierReportList.Add(dossierReport);
                dossierReport = new DossierReport { Name = "test dossier 2", Owner = "test owner 2", TotalDocuments = 3, SharedUserCount = 0, LastChangedDate = DateTime.Now.AddDays(-2), SharingType = SharingTypes.Private.ToString(CultureInfo.InvariantCulture) };
                dossierReportList.Add(dossierReport);
                return dossierReportList;
            }
        }

        #endregion

    }
}
