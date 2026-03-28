namespace LI.Model.BusinessModel.Reports.Invoice
{
    /// <summary>
    /// Invoice report item class
    /// </summary>
    public class InvoiceReportItem
    {
        #region Methods

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        public string PublisherName { get; set; }

        /// <summary>
        /// Gets or sets the invoicing method.
        /// </summary>
        /// <value>
        /// The invoicing method.
        /// </value>
        public string InvoicingMethod { get; set; }

        #endregion
    }
}
