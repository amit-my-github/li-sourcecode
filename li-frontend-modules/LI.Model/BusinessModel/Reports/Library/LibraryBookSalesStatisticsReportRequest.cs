namespace LI.Model.BusinessModel.Reports.Library
{
    /// <summary>
    /// Library book sales statistics report request class
    /// </summary>
    public class LibraryBookSalesStatisticsReportRequest : LibraryReportRequestModel
    {
        #region Properties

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

        #endregion
    }
}
