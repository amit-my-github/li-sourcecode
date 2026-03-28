namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the export invoice report provider.
    /// </summary>
    public interface IExportInvoiceReportProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Exports invoices in bytes.
        /// </summary>
        /// <returns>
        /// Byte array of invoices
        /// </returns>
        byte[] Export();

        #endregion
    }
}
