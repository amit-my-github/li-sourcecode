using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Reports.Invoice;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Invoice report provider test class
    /// </summary>
    [TestClass]
    public class InvoiceReportProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IInvoiceReportProvider _target;

        /// <summary>
        /// The mock access rights detail repository
        /// </summary>
        private Mock<IAccessRightsDetailRepository> _mockAccessRightsDetailRepository;
        
        /// <summary>
        /// The mock invoice report provider
        /// </summary>
        private Mock<IExportInvoiceReportProvider> _mockExportInvoiceReportProvider;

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
            _mockExportInvoiceReportProvider=new Mock<IExportInvoiceReportProvider>();
            _target = new InvoiceReportProvider(SubSiteCode.LegalIntelligence, _mockAccessRightsDetailRepository.Object, _mockExportInvoiceReportProvider.Object)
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
        /// Scenario: Request to get invoices data with total count.
        /// Expectation: The GetInvoices function should call GetInvoiceReportData from repository and return invoices data with total count.
        /// </summary>
        [TestMethod]
        public void GetInvoiceReport()
        {
            //Arrange
            _mockAccessRightsDetailRepository.Setup(x => x.GetInvoiceReportData(It.IsAny<int>(), It.IsAny<int>())).Returns(InvoiceData);
            
            //Act
            var actual = _target.GetReport(1);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ReportResponse.Invoices.ElementAt(0).CompanyName, actual.Invoices.ElementAt(0).CompanyName);
            Assert.AreEqual(ReportResponse.Invoices.ElementAt(0).InvoicingMethod, actual.Invoices.ElementAt(0).InvoicingMethod);
            Assert.AreEqual(ReportResponse.Invoices.ElementAt(0).PublisherName, actual.Invoices.ElementAt(0).PublisherName);
            Assert.AreEqual(ReportResponse.TotalResult, actual.Invoices.Count);
        }

        /// <summary>
        /// Scenario: Request to export.
        /// Expectation: The Export function execute with product id and convert data to excel file.
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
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
                var data = new ReportResponse
                {
                    TotalResult = InvoiceReportList.Count
                };
                data.Invoices.AddRange(InvoiceReportList);
                return data;
            }
        }

        /// <summary>
        /// Gets the invoice report list.
        /// </summary>
        /// <value>
        /// The invoice report list.
        /// </value>
        private static List<InvoiceReportItem> InvoiceReportList
        {
            get
            {
                var invoiceReportList = new List<InvoiceReportItem>();
                var invoiceReport = new InvoiceReportItem { CompanyName = "12345TestAccount1", InvoicingMethod = "Jongbloed", PublisherName = "Ars Aequi" };
                invoiceReportList.Add(invoiceReport);
                var invoiceReport1 = new InvoiceReportItem { CompanyName = "12345TestAccount1", InvoicingMethod = "Berghauser Pont", PublisherName = "ChangedNow" };
                invoiceReportList.Add(invoiceReport1);
                return invoiceReportList;
            }
        }

        #endregion

    }
}
