using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports.Invoice;
using LI.Web.Areas.Administrator.Controllers.Reports;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Invoice overview controller test class
    /// </summary>
    [TestClass]
    public class InvoiceOverviewControllerTest:TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private InvoiceOverviewController _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides information about and functionality for the current test run.
        ///</summary>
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
            _target = new InvoiceOverviewController
            {
                InvoiceOverviewService = MockInvoiceOverviewReportServiceProxy,
              
            };
            InitializeController(_target);
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Indexes the test.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test get invoices with valid start offset.
        /// Expectation: Result should return invoices and total number of invoices.
        /// </summary>
        [TestMethod]
        public void GetInvoicesTest()
        {
            //Arrange
            MockInvoiceOverviewReportServiceProxy.Expect(x=>x.GetInvoiceReport(1)).Return(ReportResponse).IgnoreArguments();

            //Act
             var actual = _target.GetInvoices(1) as JsonResult;

             //Assert
             Assert.IsNotNull(actual, "result should not be null");
             var invoiceReport = actual.Data as ReportResponse;
             Assert.IsNotNull(invoiceReport, "invoice list should not be null");
             Assert.AreEqual(invoiceReport.TotalResult, ReportResponse.Invoices.Count);
        }

        /// <summary>
        /// Scenario: Test Export method.
        /// Expectation: Result should return excel file.
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            var bytes = new byte[] { 1, 2, 3 };
            MockInvoiceOverviewReportServiceProxy.Expect(x => x.Export()).Return(bytes).IgnoreArguments();

            //Act
            var actual = _target.Export() as FileContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(Infrastructure.Results.ContentResult.GetContentType("EXCEL2007"), actual.ContentType);
            Assert.AreEqual(bytes, actual.FileContents);
        }

        #endregion

        #region TestData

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
