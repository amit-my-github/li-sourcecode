using LI.Model.BusinessModel.Reports.Invoice;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Interface for the invoice overview proxy.
    /// </summary>
    public interface IInvoiceOverviewServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the invoice report.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <returns>
        /// Returns Report response
        /// </returns>
        ReportResponse GetInvoiceReport(int startOffset);

        /// <summary>
        /// Exports invoices in bytes.
        /// </summary>
        /// <returns>
        /// Returns invoices in bytes.
        /// </returns>
        byte[] Export();

        #endregion
    }
}
