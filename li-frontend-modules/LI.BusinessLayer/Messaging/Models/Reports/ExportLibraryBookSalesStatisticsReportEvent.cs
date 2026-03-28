namespace LI.BusinessLayer.Messaging.Models.Reports
{
    /// <summary>
    /// Export library book sales statistics report event.
    /// </summary>
    public class ExportLibraryBookSalesStatisticsReportEvent : ExportLibraryBookReportRequestEvent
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
