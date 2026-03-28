using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Export dossier report provider test class
    /// </summary>
    [TestClass]
    public class ExportExternalDossierReportProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IExportExternalDossierReportProvider _target;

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
            _target = new ExportExternalDossierReportProvider(SubSiteCode.LegalIntelligence)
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
            var reportHeader = new List<string> { "Dossier Name", "Owner", "Shared User Email", "Approval Status", "Shared User Company Name" };


            var actual = _target.Export(ReportResponse, reportHeader);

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
        private static ExternalDossierReportResponse ReportResponse
        {
            get
            {
                return new ExternalDossierReportResponse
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
        private static List<ExternalDossierReport> DossierReportList
        {
            get
            {
                var dossierReportList = new List<ExternalDossierReport>();
                var dossierReport = new ExternalDossierReport { Id = 101, Owner = "Test owner 1", DossierName = "Test Dossier 1", ApprovalStatus = ExternalDossierSharingApprovalStatus.Accepted, SharedUserEmail = "SharedUser1@xyz.comx", CompanyName = "Test Company 1" };
                dossierReportList.Add(dossierReport);
                dossierReport = new ExternalDossierReport { Id = 102, Owner = "Test owner 2", DossierName = "Test Dossier 2", ApprovalStatus = ExternalDossierSharingApprovalStatus.Accepted, SharedUserEmail = "SharedUser2@xyz.comx", CompanyName = "Test Company 1" };
                dossierReportList.Add(dossierReport);
                return dossierReportList;
            }
        }

        #endregion
    }
}