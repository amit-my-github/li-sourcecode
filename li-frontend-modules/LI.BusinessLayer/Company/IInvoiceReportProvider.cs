using LI.Model.BusinessModel.Reports.Invoice;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the invoice report provider.
    /// </summary>
    public interface IInvoiceReportProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the invoice report.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <returns>
        /// Returns invoices. 
        /// </returns>
        ReportResponse GetReport(int startOffset);

        /// <summary>
        /// Exports invoices in bytes.
        /// </summary>
        /// <returns>
        /// Byte array of invoices.
        /// </returns>
        byte[] Export();
        
        #endregion
    }
}
