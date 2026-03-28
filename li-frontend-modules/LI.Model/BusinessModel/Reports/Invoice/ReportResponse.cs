using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.Invoice
{
    /// <summary>
    /// Report response class
    /// </summary>
    public class ReportResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportResponse"/> class.
        /// </summary>
        public ReportResponse()
        {
            Invoices = new List<InvoiceReportItem>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

        /// <summary>
        /// Gets or sets the invoice data list.
        /// </summary>
        /// <value>
        /// The invoice data list.
        /// </value>
        public ICollection<InvoiceReportItem> Invoices { get; private set; }

        #endregion

    }
}
