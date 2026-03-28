using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.Models.Report
{
    /// <summary>
    /// Library book sales statistics data class
    /// </summary>
    public class LibraryBookSalesStatisticsData
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryBookSalesStatisticsData"/> class.
        /// </summary>
        public LibraryBookSalesStatisticsData()
        {
            LibraryBookSalesStatistics = new List<LibraryBookSalesStatistics>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the library book sales statistics.
        /// </summary>
        /// <value>
        /// The library book sales statistics.
        /// </value>
        public ICollection<LibraryBookSalesStatistics> LibraryBookSalesStatistics { get; private set; }

        /// <summary>
        /// Gets or sets the total records.
        /// </summary>
        /// <value>
        /// The total records.
        /// </value>
        public int TotalRecords { get; set; }

        #endregion
    }
}