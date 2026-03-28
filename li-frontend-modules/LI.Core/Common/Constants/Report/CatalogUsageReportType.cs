namespace LI.Core.Common.Constants.Report
{
    /// <summary>
    /// Catalog usage report type
    /// </summary>
    public static class CatalogUsageReportType
    {
        /// <summary>
        /// The catalog document usage report
        /// </summary>
        public const string DocumentUsageReport = "CATALOG_DOCUMENT_USAGE_REPORT";

        /// <summary>
        /// The catalog check-in/out report
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "CheckOut")]
        public const string CheckInCheckOutReport = "CATALOG_CHECKIN_CHECKOUT_REPORT";

    }
}
