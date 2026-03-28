using LI.BusinessLayer.Report.AuditTrail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports.AuditTrail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.AuditTrail
{
    /// <summary>
    /// Exporter test class
    /// </summary>
    [TestClass]
    public class ExporterTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IExporter _target;

        /// <summary>
        /// The mock report provider
        /// </summary>
        private Mock<IReportProvider> _mockReportProvider;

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
            _mockReportProvider = new Mock<IReportProvider>();
            _mockReportProvider.SetupAllProperties();
            _target = new Exporter(SubSiteCode.LegalIntelligence, _mockReportProvider.Object)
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
        /// Scenario: Request to export.
        /// Expectation: The Export function should call GetAuditTrailsForExport from solr and convert data to excel file.
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            _mockReportProvider.Setup(x => x.GetAuditTrailsForExport(It.IsAny<AuditTrailRequest>())).Returns(AuditTrailResponseData);

            //Act
            var actual = _target.Export(AuditTrailRequestData);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the audit trail request data.
        /// </summary>
        /// <value>
        /// The audit trail request data.
        /// </value>
        private static AuditTrailRequest AuditTrailRequestData
        {
            get
            {
                var auditTrailRequest = new AuditTrailRequest {CompanyId = 1, StartDate = new DateTime(2015, 02, 05), 
                    EndDate = new DateTime(2016, 01, 02), SearchText = "", Rows = 30, StartOffset = 1};
                return auditTrailRequest;
            }
        }

        /// <summary>
        /// Gets the audit trail response data.
        /// </summary>
        /// <value>
        /// The audit trail response data.
        /// </value>
        private static AuditTrailResponse AuditTrailResponseData  
        {
            get
            {
                var auditTrails = new List<AuditTrailItem>();
                var auditTrail = new AuditTrailItem
                    {
                        AdminCompanyName = "M D Enterprice",
                        AdminName = "sagar shete",
                        ChangedMade = "Change company access to source: [Subsite]: PI [Publisher name]: Ars Aequi, [Publication title]: AAK - Ars Aequi KwartaalSignaal, [Access indicator]: access on, [Access excluded indicator]: access excluded off, [User default indicator]: user default on [Publisher name]: Ars Aequi, [Publication title]: Jurisprudentie Media- en Informatierecht - Juris. Media- en Informatierecht, [Access indicator]: access on, [Access excluded indicator]: access excluded off, [User default indicator]: user default on",
                        Timestamp = new DateTime(2016, 01, 02),
                    };
                auditTrails.Add(auditTrail);
                var auditTrailResponse = new AuditTrailResponse
                {
                    AuditTrails = auditTrails,
                    CompanyName = "Legal Intelligence",
                    Status = ResponseStatus.Success,
                };
                return auditTrailResponse;
            }
        }

        #endregion

    }
}
