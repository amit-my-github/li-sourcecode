namespace LI.Web.Areas.Administrator.Models.Report
{
    /// <summary>
    /// Library book sales statistics report request class
    /// </summary>
    public class LibraryBookSalesStatisticsReportRequest: LibraryReportModel
    {
        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }

        /// <summary>
        /// Gets or sets the size of the page.
        /// </summary>
        /// <value>
        /// The size of the page.
        /// </value>
        public int PageSize { get; set; }
    }
}