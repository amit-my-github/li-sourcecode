using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Export invoice report provider test class
    /// </summary>
    [TestClass]
    public class ExportInvoiceReportProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IExportInvoiceReportProvider _target;

        /// <summary>
        /// The mock access rights detail repository
        /// </summary>
        private Mock<IAccessRightsDetailRepository> _mockAccessRightsDetailRepository;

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
            _mockAccessRightsDetailRepository = new Mock<IAccessRightsDetailRepository>();
            _target = new ExportInvoiceReportProvider(SubSiteCode.LegalIntelligence, _mockAccessRightsDetailRepository.Object)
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
        /// Expectation: The Export function should call GetInvoiceReportData from repository and convert data to excel file.
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            _mockAccessRightsDetailRepository.Setup(x => x.GetInvoiceReportData(null, null)).Returns(InvoiceData);

            //Act
            var actual = _target.Export();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }
        #endregion

        #region Test Data

        /// <summary>
        /// Gets the invoice report data.
        /// </summary>
        /// <value>
        /// The invoice report data.
        /// </value>
        private static List<AccessRightDetailDTO> InvoiceData
        {
            get
            {
                var reportList = new List<AccessRightDetailDTO>();
                var invoiceDatalistItem = new AccessRightDetailDTO
                {
                    ID = 1,
                    CompID = 1,
                    InvoicingMethod = "Jongbloed",
                    CompanyName = "12345TestAccount1",
                    PublisherName = "Ars Aequi"
                };
                reportList.Add(invoiceDatalistItem);
                var invoiceDatalistItem1 = new AccessRightDetailDTO
                {
                    ID = 2,
                    CompID = 2,
                    InvoicingMethod = "Berghauser Pont",
                    CompanyName = "12345TestAccount1",
                    PublisherName = "ChangedNow"
                };
                reportList.Add(invoiceDatalistItem1);
                return reportList;
            }
        }
        
        #endregion

    }
}
