using System.Collections.Generic;
using LI.Model.BusinessModel.Reports.AcademicBookshop;

namespace LI.Web.Areas.Administrator.Models.Report
{
    /// <summary>
    /// 
    /// </summary>
    public class BookshopReportResponse
    {

        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopReportResponse" /> class.
        /// </summary>
        public BookshopReportResponse()
        {
            Charts = new List<BookshopChartData>();
            PreviousYearChartData = new List<BookshopChartData>();
            Years = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the charts.
        /// </summary>
        /// <value>
        /// The charts.
        /// </value>
        public ICollection<BookshopChartData> Charts { get; private set; }

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        public ICollection<BookshopChartData> PreviousYearChartData { get; private set; }

        /// <summary>
        /// Gets or sets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        public ICollection<string> Years { get; private set; }

        #endregion

    }
}