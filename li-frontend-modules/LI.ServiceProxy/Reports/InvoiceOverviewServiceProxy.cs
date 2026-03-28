using System.Collections.Generic;
using System.Globalization;
using ReportResponse = LI.Model.BusinessModel.Reports.Invoice.ReportResponse;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Invoice overview proxy class
    /// </summary>
    public class InvoiceOverviewServiceProxy : ServiceProxyBase, IInvoiceOverviewServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="InvoiceOverviewServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public InvoiceOverviewServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/InvoiceOverview/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the invoice report.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <returns>
        /// Returns invoices
        /// </returns>
        public ReportResponse GetInvoiceReport(int startOffset)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"startOffset", startOffset.ToString(CultureInfo.InvariantCulture)},
                };
            return GetRequest<ReportResponse>("GetInvoices", queryParam);
        }

        /// <summary>
        /// Exports invoices in bytes.
        /// </summary>
        /// <returns>returns invoices in bytes</returns>
        public byte[] Export()
        {
            return GetRequest<byte[]>("Export", null);
        }

        #endregion
    }
}
